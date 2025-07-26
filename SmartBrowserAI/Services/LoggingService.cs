using System.Collections.Concurrent;
using System.Diagnostics;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Service implementation for logging
    /// </summary>
    public class LoggingService : ILoggingService
    {
        private readonly ConcurrentQueue<string> _logEntries = new();
        private readonly int _maxLogEntries = 1000;

        public void LogInfo(string message)
        {
            var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] {message}";
            AddLogEntry(logEntry);
            Debug.WriteLine(logEntry);
        }

        public void LogWarning(string message)
        {
            var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [WARN] {message}";
            AddLogEntry(logEntry);
            Debug.WriteLine(logEntry);
        }

        public void LogError(string message, Exception? exception = null)
        {
            var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [ERROR] {message}";
            if (exception != null)
            {
                logEntry += $" | Exception: {exception.Message}";
                if (exception.StackTrace != null)
                {
                    logEntry += $" | StackTrace: {exception.StackTrace}";
                }
            }
            AddLogEntry(logEntry);
            Debug.WriteLine(logEntry);
        }

        public void LogDebug(string message)
        {
            var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [DEBUG] {message}";
            AddLogEntry(logEntry);
            Debug.WriteLine(logEntry);
        }

        public Task<List<string>> GetLogEntriesAsync()
        {
            var entries = _logEntries.ToList();
            return Task.FromResult(entries);
        }

        public Task ClearLogsAsync()
        {
            _logEntries.Clear();
            return Task.CompletedTask;
        }

        private void AddLogEntry(string logEntry)
        {
            _logEntries.Enqueue(logEntry);

            // Keep only the latest entries
            while (_logEntries.Count > _maxLogEntries)
            {
                _logEntries.TryDequeue(out _);
            }
        }
    }
}
