namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Service interface for logging
    /// </summary>
    public interface ILoggingService
    {
        /// <summary>
        /// Log information message
        /// </summary>
        /// <param name="message">Message to log</param>
        void LogInfo(string message);

        /// <summary>
        /// Log warning message
        /// </summary>
        /// <param name="message">Message to log</param>
        void LogWarning(string message);

        /// <summary>
        /// Log error message
        /// </summary>
        /// <param name="message">Message to log</param>
        /// <param name="exception">Optional exception</param>
        void LogError(string message, Exception? exception = null);

        /// <summary>
        /// Log debug message
        /// </summary>
        /// <param name="message">Message to log</param>
        void LogDebug(string message);

        /// <summary>
        /// Get all log entries
        /// </summary>
        /// <returns>List of log entries</returns>
        Task<List<string>> GetLogEntriesAsync();

        /// <summary>
        /// Clear all log entries
        /// </summary>
        Task ClearLogsAsync();
    }
}
