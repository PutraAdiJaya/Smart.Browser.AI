using SmartBrowserAI.Models;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Interface for persisting WebView session states
    /// </summary>
    public interface ISessionPersistenceService
    {
        /// <summary>
        /// Save a session state to persistent storage
        /// </summary>
        /// <param name="session">Session state to save</param>
        Task SaveSessionAsync(WebViewSessionState session);

        /// <summary>
        /// Load a session state from persistent storage
        /// </summary>
        /// <param name="engineId">ID of the engine to load session for</param>
        /// <returns>Session state if found, null otherwise</returns>
        Task<WebViewSessionState?> LoadSessionAsync(string engineId);

        /// <summary>
        /// Load all session states from persistent storage
        /// </summary>
        /// <returns>List of all persisted session states</returns>
        Task<List<WebViewSessionState>> LoadAllSessionsAsync();

        /// <summary>
        /// Delete a session state from persistent storage
        /// </summary>
        /// <param name="engineId">ID of the engine to delete session for</param>
        Task DeleteSessionAsync(string engineId);

        /// <summary>
        /// Delete all session states from persistent storage
        /// </summary>
        Task DeleteAllSessionsAsync();

        /// <summary>
        /// Check if a session exists in persistent storage
        /// </summary>
        /// <param name="engineId">ID of the engine to check</param>
        /// <returns>True if session exists, false otherwise</returns>
        Task<bool> SessionExistsAsync(string engineId);

        /// <summary>
        /// Get the size of persistent storage in bytes
        /// </summary>
        /// <returns>Storage size in bytes</returns>
        Task<long> GetStorageSizeAsync();

        /// <summary>
        /// Cleanup old or invalid session files
        /// </summary>
        /// <param name="maxAge">Maximum age of sessions to keep</param>
        Task CleanupOldSessionsAsync(TimeSpan maxAge);

        /// <summary>
        /// Export sessions to a backup file
        /// </summary>
        /// <param name="backupPath">Path to save backup file</param>
        Task ExportSessionsAsync(string backupPath);

        /// <summary>
        /// Import sessions from a backup file
        /// </summary>
        /// <param name="backupPath">Path to backup file</param>
        Task ImportSessionsAsync(string backupPath);

        /// <summary>
        /// Get statistics about persisted sessions
        /// </summary>
        /// <returns>Dictionary containing storage statistics</returns>
        Task<Dictionary<string, object>> GetStorageStatisticsAsync();
    }
}
