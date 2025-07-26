using SmartBrowserAI.Models;
using System.IO.MemoryMappedFiles;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Interface for ultra-fast memory-mapped session storage
    /// </summary>
    public interface IMemoryMappedStorage
    {
        /// <summary>
        /// Event fired when storage statistics change
        /// </summary>
        event EventHandler<MemoryMappedStorageStatistics>? StatisticsChanged;

        /// <summary>
        /// Initialize the memory-mapped storage
        /// </summary>
        Task InitializeAsync(MemoryMappedStorageSettings settings);

        /// <summary>
        /// Store a session state with ultra-fast access
        /// </summary>
        Task<bool> StoreSessionAsync(string key, WebViewSessionState session);

        /// <summary>
        /// Retrieve a session state with ultra-fast access
        /// </summary>
        Task<WebViewSessionState?> RetrieveSessionAsync(string key);

        /// <summary>
        /// Check if a session exists in storage
        /// </summary>
        Task<bool> ExistsAsync(string key);

        /// <summary>
        /// Remove a session from storage
        /// </summary>
        Task<bool> RemoveSessionAsync(string key);

        /// <summary>
        /// Get all stored session keys
        /// </summary>
        Task<IEnumerable<string>> GetAllKeysAsync();

        /// <summary>
        /// Get storage statistics
        /// </summary>
        MemoryMappedStorageStatistics GetStatistics();

        /// <summary>
        /// Compact storage to reclaim space
        /// </summary>
        Task CompactAsync();

        /// <summary>
        /// Flush all pending writes to disk
        /// </summary>
        Task FlushAsync();

        /// <summary>
        /// Clear all stored sessions
        /// </summary>
        Task ClearAsync();

        /// <summary>
        /// Dispose resources
        /// </summary>
        Task DisposeAsync();
    }

    /// <summary>
    /// Settings for memory-mapped storage configuration
    /// </summary>
    public class MemoryMappedStorageSettings
    {
        /// <summary>
        /// Initial size of memory-mapped file in MB
        /// </summary>
        public long InitialSizeMB { get; set; } = 50;

        /// <summary>
        /// Maximum size of memory-mapped file in MB
        /// </summary>
        public long MaxSizeMB { get; set; } = 200;

        /// <summary>
        /// Growth increment when expanding storage in MB
        /// </summary>
        public long GrowthIncrementMB { get; set; } = 25;

        /// <summary>
        /// Whether to enable automatic compaction
        /// </summary>
        public bool EnableAutoCompaction { get; set; } = true;

        /// <summary>
        /// Compaction threshold (percentage of fragmented space)
        /// </summary>
        public double CompactionThreshold { get; set; } = 0.3;

        /// <summary>
        /// Flush interval for pending writes
        /// </summary>
        public TimeSpan FlushInterval { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Whether to enable data compression
        /// </summary>
        public bool EnableCompression { get; set; } = true;

        /// <summary>
        /// Whether to enable data encryption
        /// </summary>
        public bool EnableEncryption { get; set; } = false;

        /// <summary>
        /// Storage file path
        /// </summary>
        public string? StorageFilePath { get; set; }

        /// <summary>
        /// Memory-mapped file name
        /// </summary>
        public string MemoryMappedFileName { get; set; } = "SmartBrowserAI_SessionStorage";

        /// <summary>
        /// Default settings
        /// </summary>
        public static MemoryMappedStorageSettings Default => new();

        /// <summary>
        /// High performance settings
        /// </summary>
        public static MemoryMappedStorageSettings HighPerformance => new()
        {
            InitialSizeMB = 100,
            MaxSizeMB = 500,
            GrowthIncrementMB = 50,
            EnableAutoCompaction = true,
            CompactionThreshold = 0.2,
            FlushInterval = TimeSpan.FromSeconds(15),
            EnableCompression = false // Disable for speed
        };

        /// <summary>
        /// Low memory settings
        /// </summary>
        public static MemoryMappedStorageSettings LowMemory => new()
        {
            InitialSizeMB = 20,
            MaxSizeMB = 100,
            GrowthIncrementMB = 10,
            EnableAutoCompaction = true,
            CompactionThreshold = 0.4,
            FlushInterval = TimeSpan.FromMinutes(2),
            EnableCompression = true
        };
    }

    /// <summary>
    /// Statistics for memory-mapped storage monitoring
    /// </summary>
    public class MemoryMappedStorageStatistics
    {
        public long TotalSizeBytes { get; set; }
        public long UsedSizeBytes { get; set; }
        public long FreeSizeBytes => TotalSizeBytes - UsedSizeBytes;
        public double UsagePercentage => TotalSizeBytes > 0 ? (double)UsedSizeBytes / TotalSizeBytes : 0;
        public int TotalSessions { get; set; }
        public int ActiveSessions { get; set; }
        public int DeletedSessions { get; set; }
        public double FragmentationPercentage { get; set; }
        public DateTime LastCompaction { get; set; }
        public DateTime LastFlush { get; set; }
        public long TotalReads { get; set; }
        public long TotalWrites { get; set; }
        public TimeSpan AverageReadTime { get; set; }
        public TimeSpan AverageWriteTime { get; set; }
        public long CacheHits { get; set; }
        public long CacheMisses { get; set; }
        public double CacheHitRatio => (CacheHits + CacheMisses) > 0 ? (double)CacheHits / (CacheHits + CacheMisses) : 0;
    }

    /// <summary>
    /// Represents a stored session entry in memory-mapped storage
    /// </summary>
    internal class StoredSessionEntry
    {
        public string Key { get; set; } = string.Empty;
        public byte[] Data { get; set; } = Array.Empty<byte>();
        public DateTime Created { get; set; }
        public DateTime LastAccessed { get; set; }
        public long Offset { get; set; }
        public int Size { get; set; }
        public bool IsDeleted { get; set; }
        public uint Checksum { get; set; }
    }

    /// <summary>
    /// Header structure for memory-mapped file
    /// </summary>
    internal class StorageHeader
    {
        public const uint MagicNumber = 0x53424149; // "SBAI"
        public uint Magic { get; set; } = MagicNumber;
        public int Version { get; set; } = 1;
        public long TotalSize { get; set; }
        public long UsedSize { get; set; }
        public int EntryCount { get; set; }
        public long IndexOffset { get; set; }
        public long DataOffset { get; set; }
        public DateTime Created { get; set; }
        public DateTime LastModified { get; set; }
        public uint HeaderChecksum { get; set; }
    }
}
