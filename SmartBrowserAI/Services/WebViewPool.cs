using Microsoft.Web.WebView2.Wpf;
using Microsoft.Web.WebView2.Core;
using SmartBrowserAI.Models;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// High-performance WebView connection pool implementation
    /// </summary>
    public class WebViewPool : IWebViewPool, IDisposable
    {
        private readonly ILoggingService _loggingService;
        private readonly ConcurrentQueue<PooledWebView> _availableWebViews;
        private readonly ConcurrentDictionary<string, PooledWebView> _inUseWebViews;
        private readonly ConcurrentDictionary<string, PooledWebView> _preloadedWebViews;
        private readonly System.Timers.Timer _cleanupTimer;
        private readonly SemaphoreSlim _initializationSemaphore;

        private WebViewPoolSettings _settings;
        private CoreWebView2Environment? _environment;
        private WebViewPoolStatistics _statistics;
        private bool _isInitialized;
        private bool _disposed;

        public event EventHandler<WebView2>? WebViewReady;
        public event EventHandler<WebViewPoolStatistics>? PoolStatisticsChanged;

        public WebViewPool(ILoggingService loggingService)
        {
            _loggingService = loggingService;
            _availableWebViews = new ConcurrentQueue<PooledWebView>();
            _inUseWebViews = new ConcurrentDictionary<string, PooledWebView>();
            _preloadedWebViews = new ConcurrentDictionary<string, PooledWebView>();
            _initializationSemaphore = new SemaphoreSlim(1, 1);
            _statistics = new WebViewPoolStatistics();
            _settings = WebViewPoolSettings.Default;

            // Setup cleanup timer
            _cleanupTimer = new System.Timers.Timer(TimeSpan.FromMinutes(5));
            _cleanupTimer.Elapsed += OnCleanupTimerElapsed;
            _cleanupTimer.AutoReset = true;
        }

        public async Task InitializeAsync(WebViewPoolSettings settings)
        {
            if (_isInitialized)
                throw new InvalidOperationException("WebView pool is already initialized");

            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            try
            {
                // Create WebView2 environment
                var userDataFolder = _settings.UserDataFolder ?? 
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), 
                                "SmartBrowserAI", "WebViewPool");
                
                // Try use fixed WebView2 runtime next to the app for portability
                var exeDir = AppContext.BaseDirectory;
                string? browserExecutableFolder = null;
                var fixed1 = Path.Combine(exeDir, "WebView2Runtime");
                var fixed2 = Path.Combine(exeDir, "Assets", "WebView2Runtime");
                if (Directory.Exists(fixed1)) browserExecutableFolder = fixed1;
                else if (Directory.Exists(fixed2)) browserExecutableFolder = fixed2;
                
                Directory.CreateDirectory(userDataFolder);
                _environment = await CoreWebView2Environment.CreateAsync(browserExecutableFolder, userDataFolder);

                // Initialize minimum pool size
                await InitializeMinimumPoolAsync();

                // Start cleanup timer
                _cleanupTimer.Start();

                _isInitialized = true;
                _loggingService.LogInfo($"WebView pool initialized with {_settings.MinPoolSize} WebViews");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to initialize WebView pool", ex);
                throw;
            }
        }

        public async Task<WebView2?> GetWebViewAsync(AIEngine engine)
        {
            if (!_isInitialized || _environment == null)
                throw new InvalidOperationException("WebView pool not initialized");

            var stopwatch = Stopwatch.StartNew();

            try
            {
                _statistics.TotalRequests++;

                // Check for preloaded WebView for this engine
                if (_preloadedWebViews.TryRemove(engine.Id, out var preloadedWebView))
                {
                    _statistics.CacheHits++;
                    _inUseWebViews.TryAdd(preloadedWebView.Id, preloadedWebView);
                    
                    _loggingService.LogInfo($"Retrieved preloaded WebView for {engine.Name}");
                    UpdateStatistics();
                    return preloadedWebView.WebView;
                }

                // Try to get from available pool
                if (_availableWebViews.TryDequeue(out var pooledWebView))
                {
                    _statistics.CacheHits++;
                    pooledWebView.LastUsed = DateTime.Now;
                    pooledWebView.EngineId = engine.Id;
                    _inUseWebViews.TryAdd(pooledWebView.Id, pooledWebView);

                    _loggingService.LogInfo($"Retrieved pooled WebView for {engine.Name}");
                    UpdateStatistics();
                    return pooledWebView.WebView;
                }

                // Create new WebView if under max pool size
                if (GetTotalWebViewCount() < _settings.MaxPoolSize)
                {
                    var newWebView = await CreateWebViewAsync(engine.Id);
                    if (newWebView != null)
                    {
                        _inUseWebViews.TryAdd(newWebView.Id, newWebView);
                        _loggingService.LogInfo($"Created new WebView for {engine.Name}");
                        UpdateStatistics();
                        return newWebView.WebView;
                    }
                }

                _loggingService.LogWarning($"No WebView available for {engine.Name}");
                return null;
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to get WebView for {engine.Name}", ex);
                return null;
            }
            finally
            {
                stopwatch.Stop();
                UpdateAverageInitializationTime(stopwatch.ElapsedMilliseconds);
            }
        }

        public async Task ReturnWebViewAsync(WebView2 webView, AIEngine engine)
        {
            if (webView == null) return;

            try
            {
                var pooledWebView = _inUseWebViews.Values.FirstOrDefault(pv => pv.WebView == webView);
                if (pooledWebView != null)
                {
                    _inUseWebViews.TryRemove(pooledWebView.Id, out _);
                    
                    if (_settings.EnableRecycling && !_disposed)
                    {
                        // Reset WebView state for reuse
                        await ResetWebViewAsync(pooledWebView);
                        
                        // Return to available pool
                        pooledWebView.LastUsed = DateTime.Now;
                        pooledWebView.EngineId = null;
                        _availableWebViews.Enqueue(pooledWebView);
                        
                        _loggingService.LogInfo($"Returned WebView to pool from {engine.Name}");
                    }
                    else
                    {
                        // Dispose if recycling is disabled
                        await DisposeWebViewAsync(pooledWebView);
                        _loggingService.LogInfo($"Disposed WebView from {engine.Name}");
                    }

                    UpdateStatistics();
                }
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to return WebView from {engine.Name}", ex);
            }
        }

        public async Task PreloadWebViewsAsync(IEnumerable<AIEngine> engines)
        {
            if (!_settings.EnablePreloading) return;

            var enginesToPreload = engines.Take(_settings.PreloadCount).ToList();
            var preloadTasks = enginesToPreload.Select(async engine =>
            {
                if (!_preloadedWebViews.ContainsKey(engine.Id))
                {
                    try
                    {
                        var webView = await CreateWebViewAsync(engine.Id);
                        if (webView != null)
                        {
                            _preloadedWebViews.TryAdd(engine.Id, webView);
                            _loggingService.LogInfo($"Preloaded WebView for {engine.Name}");
                        }
                    }
                    catch (Exception ex)
                    {
                        _loggingService.LogError($"Failed to preload WebView for {engine.Name}", ex);
                    }
                }
            });

            await Task.WhenAll(preloadTasks);
            UpdateStatistics();
        }

        public WebViewPoolStatistics GetStatistics()
        {
            UpdateStatistics();
            return _statistics;
        }

        public async Task CleanupAsync()
        {
            try
            {
                var cleanupTasks = new List<Task>();
                var cutoffTime = DateTime.Now - _settings.MaxIdleTime;

                // Cleanup available WebViews
                var webViewsToRemove = new List<PooledWebView>();
                while (_availableWebViews.TryDequeue(out var webView))
                {
                    if (webView.LastUsed < cutoffTime)
                    {
                        cleanupTasks.Add(DisposeWebViewAsync(webView));
                    }
                    else
                    {
                        webViewsToRemove.Add(webView);
                    }
                }

                // Re-enqueue non-expired WebViews
                foreach (var webView in webViewsToRemove)
                {
                    _availableWebViews.Enqueue(webView);
                }

                // Cleanup preloaded WebViews
                var expiredPreloaded = _preloadedWebViews.Where(kvp => kvp.Value.LastUsed < cutoffTime).ToList();
                foreach (var kvp in expiredPreloaded)
                {
                    if (_preloadedWebViews.TryRemove(kvp.Key, out var webView))
                    {
                        cleanupTasks.Add(DisposeWebViewAsync(webView));
                    }
                }

                await Task.WhenAll(cleanupTasks);
                
                _statistics.LastCleanup = DateTime.Now;
                UpdateStatistics();
                
                _loggingService.LogInfo($"WebView pool cleanup completed, disposed {cleanupTasks.Count} WebViews");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to cleanup WebView pool", ex);
            }
        }

        private async Task InitializeMinimumPoolAsync()
        {
            var initializationTasks = Enumerable.Range(0, _settings.MinPoolSize)
                .Select(async _ =>
                {
                    var webView = await CreateWebViewAsync(null);
                    if (webView != null)
                    {
                        _availableWebViews.Enqueue(webView);
                    }
                });

            await Task.WhenAll(initializationTasks);
        }

        private async Task<PooledWebView?> CreateWebViewAsync(string? engineId)
        {
            if (_environment == null) return null;

            await _initializationSemaphore.WaitAsync();
            try
            {
                var webView = new WebView2();
                var pooledWebView = new PooledWebView
                {
                    Id = Guid.NewGuid().ToString(),
                    WebView = webView,
                    Created = DateTime.Now,
                    LastUsed = DateTime.Now,
                    EngineId = engineId
                };

                // Initialize WebView with timeout
                using var cts = new CancellationTokenSource(_settings.InitializationTimeout);
                await webView.EnsureCoreWebView2Async(_environment);

                // Configure WebView for optimal performance
                ConfigureWebView(webView);

                WebViewReady?.Invoke(this, webView);
                return pooledWebView;
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to create WebView", ex);
                return null;
            }
            finally
            {
                _initializationSemaphore.Release();
            }
        }

        private void ConfigureWebView(WebView2 webView)
        {
            if (webView.CoreWebView2 == null) return;

            try
            {
                var settings = webView.CoreWebView2.Settings;
                settings.IsWebMessageEnabled = true;
                settings.AreDefaultScriptDialogsEnabled = true;
                settings.IsGeneralAutofillEnabled = true;
                settings.AreHostObjectsAllowed = false;
                settings.AreDevToolsEnabled = false;
                settings.IsPasswordAutosaveEnabled = true;
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to configure WebView", ex);
            }
        }

        private async Task ResetWebViewAsync(PooledWebView pooledWebView)
        {
            try
            {
                if (pooledWebView.WebView.CoreWebView2 != null)
                {
                    // Clear browsing data for clean state
                    await pooledWebView.WebView.CoreWebView2.CallDevToolsProtocolMethodAsync(
                        "Network.clearBrowserCache", "{}");

                    // Navigate to blank page
                    pooledWebView.WebView.CoreWebView2.Navigate("about:blank");
                }
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to reset WebView", ex);
            }
        }

        private async Task DisposeWebViewAsync(PooledWebView pooledWebView)
        {
            try
            {
                pooledWebView.WebView?.Dispose();
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to dispose WebView", ex);
            }
        }

        private int GetTotalWebViewCount()
        {
            return _availableWebViews.Count + _inUseWebViews.Count + _preloadedWebViews.Count;
        }

        private void UpdateStatistics()
        {
            _statistics.TotalWebViews = GetTotalWebViewCount();
            _statistics.AvailableWebViews = _availableWebViews.Count;
            _statistics.InUseWebViews = _inUseWebViews.Count;
            _statistics.PreloadedWebViews = _preloadedWebViews.Count;

            // Calculate memory usage (simplified)
            _statistics.TotalMemoryUsageMB = _statistics.TotalWebViews * 50; // Rough estimate

            // Calculate average idle time
            var allWebViews = _availableWebViews.Concat(_preloadedWebViews.Values);
            if (allWebViews.Any())
            {
                var averageIdleMs = allWebViews.Average(wv => (DateTime.Now - wv.LastUsed).TotalMilliseconds);
                _statistics.AverageIdleTime = TimeSpan.FromMilliseconds(averageIdleMs);
            }

            PoolStatisticsChanged?.Invoke(this, _statistics);
        }

        private void UpdateAverageInitializationTime(double elapsedMs)
        {
            // Simple moving average
            _statistics.AverageInitializationTimeMs =
                (_statistics.AverageInitializationTimeMs + elapsedMs) / 2;
        }

        private void OnCleanupTimerElapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            _ = Task.Run(CleanupAsync);
        }

        public async Task DisposeAsync()
        {
            if (_disposed) return;

            _cleanupTimer?.Stop();
            _cleanupTimer?.Dispose();

            // Dispose all WebViews
            var disposeTasks = new List<Task>();

            while (_availableWebViews.TryDequeue(out var webView))
            {
                disposeTasks.Add(DisposeWebViewAsync(webView));
            }

            foreach (var webView in _inUseWebViews.Values)
            {
                disposeTasks.Add(DisposeWebViewAsync(webView));
            }

            foreach (var webView in _preloadedWebViews.Values)
            {
                disposeTasks.Add(DisposeWebViewAsync(webView));
            }

            await Task.WhenAll(disposeTasks);

            _inUseWebViews.Clear();
            _preloadedWebViews.Clear();

            _initializationSemaphore?.Dispose();
            _disposed = true;

            _loggingService.LogInfo("WebView pool disposed");
        }

        public void Dispose()
        {
            _ = Task.Run(DisposeAsync);
        }
    }

    /// <summary>
    /// Represents a pooled WebView instance
    /// </summary>
    internal class PooledWebView
    {
        public string Id { get; set; } = string.Empty;
        public WebView2 WebView { get; set; } = null!;
        public DateTime Created { get; set; }
        public DateTime LastUsed { get; set; }
        public string? EngineId { get; set; }
        public long MemoryUsage { get; set; }
    }
}
