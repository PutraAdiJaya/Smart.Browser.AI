using Microsoft.Web.WebView2.Wpf;
using Microsoft.Web.WebView2.Core;
using SmartBrowserAI.Models;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Interface for WebView connection pooling to reduce initialization overhead
    /// </summary>
    public interface IWebViewPool
    {
        /// <summary>
        /// Event fired when a WebView is ready for use
        /// </summary>
        event EventHandler<WebView2>? WebViewReady;

        /// <summary>
        /// Event fired when pool statistics change
        /// </summary>
        event EventHandler<WebViewPoolStatistics>? PoolStatisticsChanged;

        /// <summary>
        /// Initialize the WebView pool
        /// </summary>
        Task InitializeAsync(WebViewPoolSettings settings);

        /// <summary>
        /// Get a WebView from the pool for the specified engine
        /// </summary>
        Task<WebView2?> GetWebViewAsync(AIEngine engine);

        /// <summary>
        /// Return a WebView to the pool
        /// </summary>
        Task ReturnWebViewAsync(WebView2 webView, AIEngine engine);

        /// <summary>
        /// Preload WebViews for specific engines
        /// </summary>
        Task PreloadWebViewsAsync(IEnumerable<AIEngine> engines);

        /// <summary>
        /// Get current pool statistics
        /// </summary>
        WebViewPoolStatistics GetStatistics();

        /// <summary>
        /// Cleanup unused WebViews
        /// </summary>
        Task CleanupAsync();

        /// <summary>
        /// Dispose all resources
        /// </summary>
        Task DisposeAsync();
    }

    /// <summary>
    /// Settings for WebView pool configuration
    /// </summary>
    public class WebViewPoolSettings
    {
        /// <summary>
        /// Maximum number of WebViews to keep in pool
        /// </summary>
        public int MaxPoolSize { get; set; } = 5;

        /// <summary>
        /// Minimum number of WebViews to keep ready
        /// </summary>
        public int MinPoolSize { get; set; } = 2;

        /// <summary>
        /// Maximum idle time before WebView is disposed
        /// </summary>
        public TimeSpan MaxIdleTime { get; set; } = TimeSpan.FromMinutes(10);

        /// <summary>
        /// Whether to enable WebView preloading
        /// </summary>
        public bool EnablePreloading { get; set; } = true;

        /// <summary>
        /// Number of WebViews to preload
        /// </summary>
        public int PreloadCount { get; set; } = 3;

        /// <summary>
        /// WebView initialization timeout
        /// </summary>
        public TimeSpan InitializationTimeout { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Whether to enable WebView recycling
        /// </summary>
        public bool EnableRecycling { get; set; } = true;

        /// <summary>
        /// User data folder for WebView instances
        /// </summary>
        public string? UserDataFolder { get; set; }

        /// <summary>
        /// Default settings
        /// </summary>
        public static WebViewPoolSettings Default => new();

        /// <summary>
        /// High performance settings
        /// </summary>
        public static WebViewPoolSettings HighPerformance => new()
        {
            MaxPoolSize = 8,
            MinPoolSize = 3,
            MaxIdleTime = TimeSpan.FromMinutes(15),
            EnablePreloading = true,
            PreloadCount = 5,
            EnableRecycling = true
        };

        /// <summary>
        /// Low memory settings
        /// </summary>
        public static WebViewPoolSettings LowMemory => new()
        {
            MaxPoolSize = 3,
            MinPoolSize = 1,
            MaxIdleTime = TimeSpan.FromMinutes(5),
            EnablePreloading = false,
            PreloadCount = 1,
            EnableRecycling = true
        };
    }

    /// <summary>
    /// Statistics for WebView pool monitoring
    /// </summary>
    public class WebViewPoolStatistics
    {
        public int TotalWebViews { get; set; }
        public int AvailableWebViews { get; set; }
        public int InUseWebViews { get; set; }
        public int PreloadedWebViews { get; set; }
        public long TotalMemoryUsageMB { get; set; }
        public double AverageInitializationTimeMs { get; set; }
        public int TotalRequests { get; set; }
        public int CacheHits { get; set; }
        public double CacheHitRatio => TotalRequests > 0 ? (double)CacheHits / TotalRequests : 0;
        public DateTime LastCleanup { get; set; }
        public TimeSpan AverageIdleTime { get; set; }
    }
}
