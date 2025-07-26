namespace SmartBrowserAI.Models
{
    /// <summary>
    /// Configuration settings for session caching behavior
    /// </summary>
    public class SessionCacheSettings
    {
        /// <summary>
        /// Maximum number of sessions to keep in memory cache
        /// </summary>
        public int MaxCachedSessions { get; set; } = 5;

        /// <summary>
        /// Maximum age in minutes before a session is considered stale
        /// </summary>
        public int MaxSessionAgeMinutes { get; set; } = 30;

        /// <summary>
        /// Maximum memory usage per session in MB before cleanup
        /// </summary>
        public long MaxMemoryPerSessionMB { get; set; } = 100;

        /// <summary>
        /// Total maximum memory usage for all sessions in MB
        /// </summary>
        public long MaxTotalMemoryMB { get; set; } = 500;

        /// <summary>
        /// Whether to automatically save sessions to disk
        /// </summary>
        public bool AutoSaveToDisk { get; set; } = true;

        /// <summary>
        /// Interval in minutes for automatic session cleanup
        /// </summary>
        public int CleanupIntervalMinutes { get; set; } = 10;

        /// <summary>
        /// Whether to preload frequently used engines
        /// </summary>
        public bool EnablePreloading { get; set; } = true;

        /// <summary>
        /// Number of most frequently used engines to preload
        /// </summary>
        public int PreloadCount { get; set; } = 3;

        /// <summary>
        /// Whether to compress session data when saving to disk
        /// </summary>
        public bool CompressSessionData { get; set; } = true;

        /// <summary>
        /// Whether to enable session state restoration on app restart
        /// </summary>
        public bool EnableSessionRestore { get; set; } = true;

        /// <summary>
        /// Minimum priority score for a session to be kept in cache
        /// </summary>
        public int MinimumPriorityScore { get; set; } = 2;

        /// <summary>
        /// Whether to log session management operations
        /// </summary>
        public bool EnableLogging { get; set; } = true;

        /// <summary>
        /// Default settings instance
        /// </summary>
        public static SessionCacheSettings Default => new();

        /// <summary>
        /// Performance optimized settings for low-end devices
        /// </summary>
        public static SessionCacheSettings LowMemory => new()
        {
            MaxCachedSessions = 3,
            MaxSessionAgeMinutes = 15,
            MaxMemoryPerSessionMB = 50,
            MaxTotalMemoryMB = 200,
            CleanupIntervalMinutes = 5,
            EnablePreloading = false,
            PreloadCount = 1,
            CompressSessionData = true
        };

        /// <summary>
        /// High performance settings for powerful devices
        /// </summary>
        public static SessionCacheSettings HighPerformance => new()
        {
            MaxCachedSessions = 10,
            MaxSessionAgeMinutes = 60,
            MaxMemoryPerSessionMB = 200,
            MaxTotalMemoryMB = 1000,
            CleanupIntervalMinutes = 15,
            EnablePreloading = true,
            PreloadCount = 5,
            CompressSessionData = false
        };

        /// <summary>
        /// Validate settings and apply constraints
        /// </summary>
        public void Validate()
        {
            MaxCachedSessions = Math.Max(1, Math.Min(MaxCachedSessions, 20));
            MaxSessionAgeMinutes = Math.Max(5, Math.Min(MaxSessionAgeMinutes, 120));
            MaxMemoryPerSessionMB = Math.Max(10, Math.Min(MaxMemoryPerSessionMB, 500));
            MaxTotalMemoryMB = Math.Max(50, Math.Min(MaxTotalMemoryMB, 2000));
            CleanupIntervalMinutes = Math.Max(1, Math.Min(CleanupIntervalMinutes, 60));
            PreloadCount = Math.Max(0, Math.Min(PreloadCount, MaxCachedSessions));
            MinimumPriorityScore = Math.Max(0, Math.Min(MinimumPriorityScore, 20));
        }

        /// <summary>
        /// Create a copy of these settings
        /// </summary>
        public SessionCacheSettings Clone()
        {
            return new SessionCacheSettings
            {
                MaxCachedSessions = MaxCachedSessions,
                MaxSessionAgeMinutes = MaxSessionAgeMinutes,
                MaxMemoryPerSessionMB = MaxMemoryPerSessionMB,
                MaxTotalMemoryMB = MaxTotalMemoryMB,
                AutoSaveToDisk = AutoSaveToDisk,
                CleanupIntervalMinutes = CleanupIntervalMinutes,
                EnablePreloading = EnablePreloading,
                PreloadCount = PreloadCount,
                CompressSessionData = CompressSessionData,
                EnableSessionRestore = EnableSessionRestore,
                MinimumPriorityScore = MinimumPriorityScore,
                EnableLogging = EnableLogging
            };
        }
    }
}
