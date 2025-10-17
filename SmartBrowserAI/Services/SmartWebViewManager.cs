using SmartBrowserAI.Models;
using Microsoft.Web.WebView2.Wpf;
using Microsoft.Web.WebView2.Core;
using System.Collections.Concurrent;
using System.Timers;
using Newtonsoft.Json;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Smart WebView session manager implementation
    /// </summary>
    public class SmartWebViewManager : ISmartWebViewManager, IDisposable
    {
        private readonly ILoggingService _loggingService;
        private readonly ISessionPersistenceService _persistenceService;
        private readonly ConcurrentDictionary<string, WebViewSessionState> _sessions;
        private readonly System.Timers.Timer _cleanupTimer;
        private readonly System.Timers.Timer _autoSaveTimer;
        private readonly SemaphoreSlim _switchingSemaphore;

        private WebView2? _webView;
        private SessionCacheSettings _settings;
        private AIEngine? _currentEngine;
        private WebViewSessionState? _currentSession;
        private bool _isSwitching;
        private bool _isInitialized;
        private bool _disposed;

        public event EventHandler<AIEngine>? EngineSwitchStarted;
        public event EventHandler<AIEngine>? EngineSwitchCompleted;
        public event EventHandler<WebViewSessionState>? SessionStateChanged;
        public event EventHandler<string>? MemoryCleanupPerformed;

        public AIEngine? CurrentEngine => _currentEngine;
        public WebViewSessionState? CurrentSession => _currentSession;
        public bool IsSwitching => _isSwitching;
        public int CachedSessionCount => _sessions.Count;
        public long TotalMemoryUsageMB => _sessions.Values.Sum(s => s.MemoryUsage) / (1024 * 1024);

        public SmartWebViewManager(
            ILoggingService loggingService,
            ISessionPersistenceService persistenceService)
        {
            _loggingService = loggingService;
            _persistenceService = persistenceService;
            _sessions = new ConcurrentDictionary<string, WebViewSessionState>();
            _switchingSemaphore = new SemaphoreSlim(1, 1);
            _settings = SessionCacheSettings.Default;

            // Setup cleanup timer
            _cleanupTimer = new System.Timers.Timer(TimeSpan.FromMinutes(_settings.CleanupIntervalMinutes));
            _cleanupTimer.Elapsed += OnCleanupTimerElapsed;
            _cleanupTimer.AutoReset = true;

            // Setup auto-save timer
            _autoSaveTimer = new System.Timers.Timer(TimeSpan.FromMinutes(2)); // Auto-save every 2 minutes
            _autoSaveTimer.Elapsed += OnAutoSaveTimerElapsed;
            _autoSaveTimer.AutoReset = true;
        }

        public async Task InitializeAsync(WebView2 webView, SessionCacheSettings? settings = null)
        {
            if (_isInitialized)
                throw new InvalidOperationException("Manager is already initialized");

            _webView = webView ?? throw new ArgumentNullException(nameof(webView));
            _settings = settings ?? SessionCacheSettings.Default;
            _settings.Validate();

            // Setup WebView event handlers
            SetupWebViewEventHandlers();

            // Load persisted sessions if enabled
            if (_settings.EnableSessionRestore)
            {
                await LoadPersistedSessionsAsync();
            }

            // Start timers
            _cleanupTimer.Interval = TimeSpan.FromMinutes(_settings.CleanupIntervalMinutes).TotalMilliseconds;
            _cleanupTimer.Start();

            if (_settings.AutoSaveToDisk)
            {
                _autoSaveTimer.Start();
            }

            _isInitialized = true;
            _loggingService.LogInfo("SmartWebViewManager initialized successfully");
        }

        public async Task<bool> SwitchToEngineAsync(AIEngine engine)
        {
            if (!_isInitialized || _webView == null)
                throw new InvalidOperationException("Manager not initialized");

            if (engine == null)
                throw new ArgumentNullException(nameof(engine));

            // Check if already on this engine
            if (_currentEngine?.Id == engine.Id)
            {
                _loggingService.LogInfo($"Already on engine {engine.Name}, skipping switch");
                return true;
            }

            await _switchingSemaphore.WaitAsync();
            try
            {
                _isSwitching = true;
                EngineSwitchStarted?.Invoke(this, engine);

                // Save current session if exists (non-blocking)
                if (_currentEngine != null && _currentSession != null)
                {
                    await SaveCurrentSessionFastAsync();
                }

                // Check if we have a cached session for the target engine
                var targetSession = GetSessionState(engine.Id);
                if (targetSession != null)
                {
                    // Always restore from cache to preserve auto restore mechanism
                    await RestoreSessionFromStateAsync(targetSession);
                    _loggingService.LogInfo($"Restored cached session for {engine.Name}");

                    // Post-restore URL correction - check and correct URL after restore
                    await PerformPostRestoreUrlCorrectionAsync(targetSession, engine);
                }
                else
                {
                    // Create new session
                    await CreateNewSessionAsync(engine);
                    _loggingService.LogInfo($"Created new session for {engine.Name}");
                }

                _currentEngine = engine;
                EngineSwitchCompleted?.Invoke(this, engine);
                return true;
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to switch to engine {engine.Name}", ex);
                return false;
            }
            finally
            {
                _isSwitching = false;
                _switchingSemaphore.Release();
            }
        }

        public async Task RefreshCurrentEngineAsync(RefreshType refreshType = RefreshType.Reload)
        {
            if (_webView?.CoreWebView2 == null || _currentEngine == null)
                return;

            try
            {
                _loggingService.LogInfo($"Refreshing {_currentEngine.Name} with {refreshType}");

                switch (refreshType)
                {
                    case RefreshType.Reload:
                        _webView.CoreWebView2.Reload();
                        break;

                    case RefreshType.ResetToOriginal:
                        _webView.CoreWebView2.Navigate(_currentEngine.Url);
                        if (_currentSession != null)
                        {
                            _currentSession.Reset();
                            _currentSession.CurrentUrl = _currentEngine.Url;
                        }
                        break;

                    case RefreshType.HardRefresh:
                        await ClearCacheAsync();
                        _webView.CoreWebView2.Navigate(_currentEngine.Url);
                        break;

                    case RefreshType.SoftRefresh:
                        // Only refresh if there are errors or page is not loaded
                        if (_currentSession?.IsLoaded == false)
                        {
                            _webView.CoreWebView2.Reload();
                        }
                        break;

                    case RefreshType.ForceRefresh:
                        await ClearCacheAsync();
                        _webView.CoreWebView2.Reload();
                        break;
                }

                if (_currentSession != null)
                {
                    _currentSession.Touch();
                    SessionStateChanged?.Invoke(this, _currentSession);
                }
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to refresh engine {_currentEngine.Name}", ex);
            }
        }

        public async Task SaveCurrentSessionAsync()
        {
            if (_webView?.CoreWebView2 == null || _currentEngine == null || _currentSession == null)
                return;

            try
            {
                // Update session state from WebView
                await UpdateSessionStateFromWebViewAsync(_currentSession);

                // Cache the session
                _sessions.AddOrUpdate(_currentEngine.Id, _currentSession, (key, oldValue) => _currentSession);

                // Persist to disk if enabled
                if (_settings.AutoSaveToDisk)
                {
                    await _persistenceService.SaveSessionAsync(_currentSession);
                }

                _loggingService.LogInfo($"Saved session for {_currentEngine.Name}");
                SessionStateChanged?.Invoke(this, _currentSession);
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to save session for {_currentEngine.Name}", ex);
            }
        }

        /// <summary>
        /// Fast session save for switching - only updates cache, defers disk I/O
        /// </summary>
        private async Task SaveCurrentSessionFastAsync()
        {
            if (_webView?.CoreWebView2 == null || _currentEngine == null || _currentSession == null)
                return;

            try
            {
                // Fast synchronous updates only
                _currentSession.CurrentUrl = _webView.CoreWebView2.Source;
                _currentSession.PageTitle = _webView.CoreWebView2.DocumentTitle;
                _currentSession.CanGoBack = _webView.CoreWebView2.CanGoBack;
                _currentSession.CanGoForward = _webView.CoreWebView2.CanGoForward;
                _currentSession.Touch();

                // Cache the session immediately
                _sessions.AddOrUpdate(_currentEngine.Id, _currentSession, (key, oldValue) => _currentSession);

                // Defer disk I/O to background
                if (_settings.AutoSaveToDisk)
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await _persistenceService.SaveSessionAsync(_currentSession);
                        }
                        catch (Exception ex)
                        {
                            _loggingService.LogError($"Background save failed for {_currentEngine.Name}", ex);
                        }
                    });
                }

                SessionStateChanged?.Invoke(this, _currentSession);
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to fast save session for {_currentEngine.Name}", ex);
            }
        }

        public async Task<bool> RestoreSessionAsync(string engineId)
        {
            var session = GetSessionState(engineId);
            if (session == null)
            {
                // Try to load from persistence
                session = await _persistenceService.LoadSessionAsync(engineId);
                if (session != null)
                {
                    _sessions.TryAdd(engineId, session);
                }
            }

            if (session != null)
            {
                await RestoreSessionFromStateAsync(session);
                return true;
            }

            return false;
        }

        public WebViewSessionState? GetSessionState(string engineId)
        {
            _sessions.TryGetValue(engineId, out var session);
            return session;
        }

        public void ClearSessionState(string engineId)
        {
            if (_sessions.TryRemove(engineId, out var session))
            {
                _loggingService.LogInfo($"Cleared session state for engine: {engineId}");
            }
        }

        public void ClearAllSessions()
        {
            var count = _sessions.Count;
            _sessions.Clear();
            _loggingService.LogInfo($"Cleared all {count} session states");
        }

        public void ClearSessionsWithInvalidUrls(List<AIEngine> engines)
        {
            var clearedCount = 0;
            foreach (var engine in engines)
            {
                if (_sessions.TryGetValue(engine.Id, out var session))
                {
                    var sessionBaseUrl = GetBaseUrl(session.CurrentUrl);
                    var engineBaseUrl = GetBaseUrl(engine.Url);

                    if (!string.IsNullOrEmpty(sessionBaseUrl) && !string.IsNullOrEmpty(engineBaseUrl) &&
                        !string.Equals(sessionBaseUrl, engineBaseUrl, StringComparison.OrdinalIgnoreCase))
                    {
                        _sessions.TryRemove(engine.Id, out _);
                        clearedCount++;
                        _loggingService.LogInfo($"Cleared invalid session for {engine.Name}. Had: {session.CurrentUrl}, Expected: {engine.Url}");
                    }
                }
            }

            if (clearedCount > 0)
            {
                _loggingService.LogInfo($"Cleared {clearedCount} sessions with invalid URLs");
            }
        }

        public IReadOnlyDictionary<string, WebViewSessionState> GetAllSessions()
        {
            return _sessions.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }

        public async Task ClearSessionAsync(string engineId)
        {
            if (_sessions.TryRemove(engineId, out var session))
            {
                await _persistenceService.DeleteSessionAsync(engineId);
                _loggingService.LogInfo($"Cleared session for engine {engineId}");
            }
        }

        public async Task ClearAllSessionsAsync()
        {
            var engineIds = _sessions.Keys.ToList();
            _sessions.Clear();

            foreach (var engineId in engineIds)
            {
                await _persistenceService.DeleteSessionAsync(engineId);
            }

            _loggingService.LogInfo("Cleared all sessions");
        }

        public async Task PerformMemoryCleanupAsync()
        {
            var cleanedCount = 0;
            var totalMemoryBefore = TotalMemoryUsageMB;

            // Remove stale sessions
            var staleSessions = _sessions.Where(kvp => kvp.Value.IsStale).ToList();
            foreach (var staleSession in staleSessions)
            {
                if (_sessions.TryRemove(staleSession.Key, out _))
                {
                    cleanedCount++;
                }
            }

            // Remove low priority sessions if over limit
            if (_sessions.Count > _settings.MaxCachedSessions)
            {
                var lowPrioritySessions = _sessions
                    .Where(kvp => kvp.Value.Priority < _settings.MinimumPriorityScore)
                    .OrderBy(kvp => kvp.Value.Priority)
                    .Take(_sessions.Count - _settings.MaxCachedSessions)
                    .ToList();

                foreach (var lowPrioritySession in lowPrioritySessions)
                {
                    if (_sessions.TryRemove(lowPrioritySession.Key, out _))
                    {
                        cleanedCount++;
                    }
                }
            }

            var totalMemoryAfter = TotalMemoryUsageMB;
            var memoryFreed = totalMemoryBefore - totalMemoryAfter;

            _loggingService.LogInfo($"Memory cleanup completed: {cleanedCount} sessions removed, {memoryFreed}MB freed");
            MemoryCleanupPerformed?.Invoke(this, $"Cleaned {cleanedCount} sessions, freed {memoryFreed}MB");
        }

        public async Task PreloadEnginesAsync(IEnumerable<AIEngine> engines)
        {
            if (!_settings.EnablePreloading) return;

            var enginesToPreload = engines.Take(_settings.PreloadCount).ToList();
            var preloadedCount = 0;

            // Use parallel processing for faster preloading
            var preloadTasks = enginesToPreload.Select(async engine =>
            {
                if (!_sessions.ContainsKey(engine.Id))
                {
                    try
                    {
                        // Try to load from persistence first
                        var existingSession = await _persistenceService.LoadSessionAsync(engine.Id);
                        if (existingSession != null && !existingSession.IsStale)
                        {
                            _sessions.TryAdd(engine.Id, existingSession);
                            Interlocked.Increment(ref preloadedCount);
                            return;
                        }

                        // Create new lightweight session
                        var session = new WebViewSessionState
                        {
                            EngineId = engine.Id,
                            CurrentUrl = engine.Url,
                            LastAccessed = DateTime.Now.AddMinutes(-2), // Mark as slightly old but not stale
                            IsLoaded = false // Not actually loaded yet
                        };

                        if (_sessions.TryAdd(engine.Id, session))
                        {
                            Interlocked.Increment(ref preloadedCount);
                        }
                    }
                    catch (Exception ex)
                    {
                        _loggingService.LogError($"Failed to preload engine {engine.Name}", ex);
                    }
                }
            });

            await Task.WhenAll(preloadTasks);

            if (preloadedCount > 0)
            {
                _loggingService.LogInfo($"Preloaded {preloadedCount} engines");
            }
        }

        public void UpdateSettings(SessionCacheSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _settings.Validate();

            // Update cleanup timer interval
            _cleanupTimer.Interval = TimeSpan.FromMinutes(_settings.CleanupIntervalMinutes).TotalMilliseconds;

            _loggingService.LogInfo("Session cache settings updated");
        }

        public Dictionary<string, object> GetCacheStatistics()
        {
            return new Dictionary<string, object>
            {
                ["TotalSessions"] = _sessions.Count,
                ["TotalMemoryMB"] = TotalMemoryUsageMB,
                ["ActiveSessions"] = _sessions.Count(s => !s.Value.IsStale),
                ["StaleSessions"] = _sessions.Count(s => s.Value.IsStale),
                ["AverageSessionAge"] = _sessions.Values.Any() ? _sessions.Values.Average(s => s.AgeInMinutes) : 0,
                ["HighPrioritySessions"] = _sessions.Count(s => s.Value.Priority >= _settings.MinimumPriorityScore),
                ["LoadedSessions"] = _sessions.Count(s => s.Value.IsLoaded),
                ["CurrentEngine"] = _currentEngine?.Name ?? "None",
                ["IsSwitching"] = _isSwitching,
                ["CacheSettings"] = new
                {
                    _settings.MaxCachedSessions,
                    _settings.MaxSessionAgeMinutes,
                    _settings.MaxMemoryPerSessionMB,
                    _settings.EnablePreloading
                }
            };
        }

        private async Task LoadPersistedSessionsAsync()
        {
            try
            {
                var persistedSessions = await _persistenceService.LoadAllSessionsAsync();
                foreach (var session in persistedSessions)
                {
                    if (!session.IsStale && session.Priority >= _settings.MinimumPriorityScore)
                    {
                        _sessions.TryAdd(session.EngineId, session);
                    }
                }

                _loggingService.LogInfo($"Loaded {persistedSessions.Count} persisted sessions");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to load persisted sessions", ex);
            }
        }

        private async Task CreateNewSessionAsync(AIEngine engine)
        {
            _currentSession = new WebViewSessionState
            {
                EngineId = engine.Id,
                CurrentUrl = engine.Url,
                LastAccessed = DateTime.Now,
                UserAgent = _settings.ToString() // Placeholder for user agent
            };

            if (_webView?.CoreWebView2 != null)
            {
                // Log navigation for debugging
                _loggingService.LogInfo($"Creating new session for {engine.Name} - navigating to: {engine.Url}");
                _webView.CoreWebView2.Navigate(engine.Url);
            }

            _sessions.TryAdd(engine.Id, _currentSession);
        }

        private async Task RestoreSessionFromStateAsync(WebViewSessionState session)
        {
            _currentSession = session;
            session.Touch();

            if (_webView?.CoreWebView2 != null && !string.IsNullOrEmpty(session.CurrentUrl))
            {
                // Restore session with original URL to preserve auto restore mechanism
                _loggingService.LogInfo($"Restoring session for {session.EngineId} - navigating to: {session.CurrentUrl}");
                _webView.CoreWebView2.Navigate(session.CurrentUrl);
            }
        }

        private async Task PerformPostRestoreUrlCorrectionAsync(WebViewSessionState session, AIEngine engine)
        {
            if (_webView?.CoreWebView2 == null || string.IsNullOrEmpty(engine.Url)) return;

            try
            {
                // Check if session URL matches engine URL
                var sessionBaseUrl = GetBaseUrl(session.CurrentUrl);
                var engineBaseUrl = GetBaseUrl(engine.Url);

                if (!string.IsNullOrEmpty(sessionBaseUrl) && !string.IsNullOrEmpty(engineBaseUrl) &&
                    !string.Equals(sessionBaseUrl, engineBaseUrl, StringComparison.OrdinalIgnoreCase))
                {
                    _loggingService.LogInfo($"Post-restore URL correction needed for {engine.Name}. Session: {session.CurrentUrl}, Engine: {engine.Url}");

                    // Wait a bit for the restore navigation to start
                    await Task.Delay(100);

                    // Navigate to correct URL while preserving session state
                    _webView.CoreWebView2.Navigate(engine.Url);

                    // Update session URL for future use
                    session.CurrentUrl = engine.Url;

                    _loggingService.LogInfo($"URL corrected for {engine.Name} - now navigating to: {engine.Url}");
                }
                else
                {
                    _loggingService.LogInfo($"No URL correction needed for {engine.Name} - URLs match");
                }
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to perform post-restore URL correction for {engine.Name}", ex);
            }
        }

        private string GetBaseUrl(string? url)
        {
            if (string.IsNullOrEmpty(url)) return string.Empty;

            try
            {
                var uri = new Uri(url);
                return $"{uri.Scheme}://{uri.Host}";
            }
            catch
            {
                return url;
            }
        }

        private async Task UpdateSessionStateFromWebViewAsync(WebViewSessionState session)
        {
            if (_webView?.CoreWebView2 == null) return;

            try
            {
                // Fast synchronous updates
                session.CurrentUrl = _webView.CoreWebView2.Source;
                session.PageTitle = _webView.CoreWebView2.DocumentTitle;
                session.CanGoBack = _webView.CoreWebView2.CanGoBack;
                session.CanGoForward = _webView.CoreWebView2.CanGoForward;
                session.Touch();

                // Defer expensive operations to background
                _ = Task.Run(async () =>
                {
                    try
                    {
                        // Get scroll position asynchronously
                        var scrollScript = "JSON.stringify({x: window.scrollX, y: window.scrollY})";
                        var scrollResult = await _webView.CoreWebView2.ExecuteScriptAsync(scrollScript);
                        if (!string.IsNullOrEmpty(scrollResult))
                        {
                            var scrollData = JsonConvert.DeserializeObject<dynamic>(scrollResult.Trim('"'));
                            session.ScrollPosition = $"{scrollData?.x},{scrollData?.y}";
                        }

                        // Estimate memory usage (simplified)
                        session.MemoryUsage = session.CurrentUrl.Length * 1024;
                    }
                    catch (Exception ex)
                    {
                        _loggingService.LogError("Failed to update session scroll position", ex);
                    }
                });
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to update session state from WebView", ex);
            }
        }

        private async Task ClearCacheAsync()
        {
            if (_webView?.CoreWebView2 == null) return;

            try
            {
                await _webView.CoreWebView2.CallDevToolsProtocolMethodAsync("Network.clearBrowserCache", "{}");
                _loggingService.LogInfo("Browser cache cleared");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to clear browser cache", ex);
            }
        }

        private void SetupWebViewEventHandlers()
        {
            if (_webView?.CoreWebView2 == null) return;

            _webView.CoreWebView2.NavigationStarting += OnNavigationStarting;
            _webView.CoreWebView2.NavigationCompleted += OnNavigationCompleted;
            _webView.CoreWebView2.DocumentTitleChanged += OnDocumentTitleChanged;

            // Add URL monitoring for post-navigation correction
            _webView.CoreWebView2.NavigationCompleted += OnNavigationCompletedUrlMonitor;
        }

        private void OnNavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
        {
            if (_currentSession != null)
            {
                _currentSession.CurrentUrl = e.Uri;
                _currentSession.Touch();
            }
        }

        private void OnNavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (_currentSession != null)
            {
                _currentSession.IsLoaded = e.IsSuccess;
                _currentSession.Touch();

                // Fire event immediately for UI responsiveness
                SessionStateChanged?.Invoke(this, _currentSession);

                // Defer heavy operations to background
                if (e.IsSuccess)
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            // Update navigation state
                            if (_webView?.CoreWebView2 != null)
                            {
                                _currentSession.CanGoBack = _webView.CoreWebView2.CanGoBack;
                                _currentSession.CanGoForward = _webView.CoreWebView2.CanGoForward;
                            }

                            // Auto-save if enabled
                            if (_settings.AutoSaveToDisk)
                            {
                                await SaveCurrentSessionFastAsync();
                            }
                        }
                        catch (Exception ex)
                        {
                            _loggingService.LogError("Failed to process navigation completion", ex);
                        }
                    });
                }
            }
        }

        private void OnDocumentTitleChanged(object? sender, object e)
        {
            if (_currentSession != null && _webView?.CoreWebView2 != null)
            {
                _currentSession.PageTitle = _webView.CoreWebView2.DocumentTitle;
                _currentSession.Touch();
            }
        }

        private async void OnNavigationCompletedUrlMonitor(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (!e.IsSuccess || _currentSession == null || _currentEngine == null) return;

            try
            {
                var currentUrl = _webView?.CoreWebView2?.Source;
                if (string.IsNullOrEmpty(currentUrl)) return;

                // Check if navigated URL matches expected engine URL
                var currentBaseUrl = GetBaseUrl(currentUrl);
                var expectedBaseUrl = GetBaseUrl(_currentEngine.Url);

                if (!string.IsNullOrEmpty(expectedBaseUrl) &&
                    !string.Equals(currentBaseUrl, expectedBaseUrl, StringComparison.OrdinalIgnoreCase))
                {
                    _loggingService.LogInfo($"URL mismatch detected after navigation. Current: {currentUrl}, Expected: {_currentEngine.Url}. Performing correction...");

                    // Small delay to avoid navigation conflicts
                    await Task.Delay(500);

                    // Navigate to correct URL
                    _webView.CoreWebView2.Navigate(_currentEngine.Url);

                    // Update session URL
                    _currentSession.CurrentUrl = _currentEngine.Url;

                    _loggingService.LogInfo($"URL corrected to: {_currentEngine.Url}");
                }
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to monitor and correct URL after navigation", ex);
            }
        }

        private void OnCleanupTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            _ = Task.Run(PerformMemoryCleanupAsync);
        }

        private void OnAutoSaveTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            _ = Task.Run(AutoSaveAllSessionsAsync);
        }

        private async Task AutoSaveAllSessionsAsync()
        {
            if (!_settings.AutoSaveToDisk) return;

            try
            {
                var savedCount = 0;
                var sessionsToSave = _sessions.Values.Where(s => !s.IsStale).ToList();

                foreach (var session in sessionsToSave)
                {
                    try
                    {
                        await _persistenceService.SaveSessionAsync(session);
                        savedCount++;
                    }
                    catch (Exception ex)
                    {
                        _loggingService.LogError($"Failed to auto-save session {session.EngineId}", ex);
                    }
                }

                if (savedCount > 0)
                {
                    _loggingService.LogInfo($"Auto-saved {savedCount} sessions");
                }
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to perform auto-save", ex);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;

            _cleanupTimer?.Stop();
            _cleanupTimer?.Dispose();
            _autoSaveTimer?.Stop();
            _autoSaveTimer?.Dispose();
            _switchingSemaphore?.Dispose();
            _disposed = true;
        }

        public async Task DisposeAsync()
        {
            if (_disposed) return;

            // Save current session before disposing
            if (_currentSession != null)
            {
                await SaveCurrentSessionAsync();
            }

            Dispose();
        }
    }
}
