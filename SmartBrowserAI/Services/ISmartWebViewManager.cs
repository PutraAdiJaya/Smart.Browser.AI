using SmartBrowserAI.Models;
using Microsoft.Web.WebView2.Wpf;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Interface for smart WebView session management
    /// </summary>
    public interface ISmartWebViewManager
    {
        /// <summary>
        /// Event fired when engine switching starts
        /// </summary>
        event EventHandler<AIEngine>? EngineSwitchStarted;

        /// <summary>
        /// Event fired when engine switching completes
        /// </summary>
        event EventHandler<AIEngine>? EngineSwitchCompleted;

        /// <summary>
        /// Event fired when session state changes
        /// </summary>
        event EventHandler<WebViewSessionState>? SessionStateChanged;

        /// <summary>
        /// Event fired when memory cleanup occurs
        /// </summary>
        event EventHandler<string>? MemoryCleanupPerformed;

        /// <summary>
        /// Currently active engine
        /// </summary>
        AIEngine? CurrentEngine { get; }

        /// <summary>
        /// Currently active session state
        /// </summary>
        WebViewSessionState? CurrentSession { get; }

        /// <summary>
        /// Whether the manager is currently switching engines
        /// </summary>
        bool IsSwitching { get; }

        /// <summary>
        /// Total number of cached sessions
        /// </summary>
        int CachedSessionCount { get; }

        /// <summary>
        /// Total memory usage of all sessions in MB
        /// </summary>
        long TotalMemoryUsageMB { get; }

        /// <summary>
        /// Initialize the manager with WebView2 control
        /// </summary>
        Task InitializeAsync(WebView2 webView, SessionCacheSettings? settings = null);

        /// <summary>
        /// Switch to a different AI engine
        /// </summary>
        Task<bool> SwitchToEngineAsync(AIEngine engine);

        /// <summary>
        /// Refresh current engine with specified refresh type
        /// </summary>
        Task RefreshCurrentEngineAsync(RefreshType refreshType = RefreshType.Reload);

        /// <summary>
        /// Save current session state
        /// </summary>
        Task SaveCurrentSessionAsync();

        /// <summary>
        /// Restore session for specific engine
        /// </summary>
        Task<bool> RestoreSessionAsync(string engineId);

        /// <summary>
        /// Get session state for specific engine
        /// </summary>
        WebViewSessionState? GetSessionState(string engineId);

        /// <summary>
        /// Clear session state for specific engine (immediate)
        /// </summary>
        void ClearSessionState(string engineId);

        /// <summary>
        /// Clear all session states (immediate)
        /// </summary>
        void ClearAllSessions();

        /// <summary>
        /// Clear sessions that have invalid URLs compared to current engine URLs
        /// </summary>
        void ClearSessionsWithInvalidUrls(List<AIEngine> engines);

        /// <summary>
        /// Get all cached session states
        /// </summary>
        IReadOnlyDictionary<string, WebViewSessionState> GetAllSessions();

        /// <summary>
        /// Clear session for specific engine
        /// </summary>
        Task ClearSessionAsync(string engineId);

        /// <summary>
        /// Clear all sessions
        /// </summary>
        Task ClearAllSessionsAsync();

        /// <summary>
        /// Perform memory cleanup
        /// </summary>
        Task PerformMemoryCleanupAsync();

        /// <summary>
        /// Preload frequently used engines
        /// </summary>
        Task PreloadEnginesAsync(IEnumerable<AIEngine> engines);

        /// <summary>
        /// Update cache settings
        /// </summary>
        void UpdateSettings(SessionCacheSettings settings);

        /// <summary>
        /// Get cache statistics
        /// </summary>
        Dictionary<string, object> GetCacheStatistics();

        /// <summary>
        /// Dispose resources
        /// </summary>
        Task DisposeAsync();
    }
}
