using SmartBrowserAI.Models;
using Newtonsoft.Json;
using System.IO;
using System.IO.Compression;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// JSON-based implementation of session persistence service
    /// </summary>
    public class SessionPersistenceService : ISessionPersistenceService
    {
        private readonly ILoggingService _loggingService;
        private readonly string _sessionsDirectory;
        private readonly bool _enableCompression;
        private readonly SemaphoreSlim _fileLock;

        private const string SessionFileExtension = ".session";
        private const string BackupFileExtension = ".backup";

        public SessionPersistenceService(ILoggingService loggingService, bool enableCompression = true)
        {
            _loggingService = loggingService;
            _enableCompression = enableCompression;
            _fileLock = new SemaphoreSlim(1, 1);

            // Create sessions directory
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appDataPath, "SmartBrowserAI");
            _sessionsDirectory = Path.Combine(appFolder, "Sessions");

            if (!Directory.Exists(_sessionsDirectory))
            {
                Directory.CreateDirectory(_sessionsDirectory);
            }
        }

        public async Task SaveSessionAsync(WebViewSessionState session)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            if (string.IsNullOrEmpty(session.EngineId)) throw new ArgumentException("EngineId cannot be empty");

            await _fileLock.WaitAsync();
            try
            {
                var filePath = GetSessionFilePath(session.EngineId);
                var json = JsonConvert.SerializeObject(session, Formatting.Indented);

                if (_enableCompression)
                {
                    await SaveCompressedAsync(filePath, json);
                }
                else
                {
                    await File.WriteAllTextAsync(filePath, json);
                }

                _loggingService.LogInfo($"Saved session for engine {session.EngineId}");
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to save session for engine {session.EngineId}", ex);
                throw;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task<WebViewSessionState?> LoadSessionAsync(string engineId)
        {
            if (string.IsNullOrEmpty(engineId)) throw new ArgumentException("EngineId cannot be empty");

            await _fileLock.WaitAsync();
            try
            {
                var filePath = GetSessionFilePath(engineId);
                if (!File.Exists(filePath))
                {
                    return null;
                }

                string json;
                if (_enableCompression)
                {
                    json = await LoadCompressedAsync(filePath);
                }
                else
                {
                    json = await File.ReadAllTextAsync(filePath);
                }

                var session = JsonConvert.DeserializeObject<WebViewSessionState>(json);
                if (session != null)
                {
                    _loggingService.LogInfo($"Loaded session for engine {engineId}");
                }

                return session;
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to load session for engine {engineId}", ex);
                return null;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task<List<WebViewSessionState>> LoadAllSessionsAsync()
        {
            var sessions = new List<WebViewSessionState>();

            await _fileLock.WaitAsync();
            try
            {
                var sessionFiles = Directory.GetFiles(_sessionsDirectory, $"*{SessionFileExtension}");
                
                foreach (var filePath in sessionFiles)
                {
                    try
                    {
                        string json;
                        if (_enableCompression)
                        {
                            json = await LoadCompressedAsync(filePath);
                        }
                        else
                        {
                            json = await File.ReadAllTextAsync(filePath);
                        }

                        var session = JsonConvert.DeserializeObject<WebViewSessionState>(json);
                        if (session != null)
                        {
                            sessions.Add(session);
                        }
                    }
                    catch (Exception ex)
                    {
                        _loggingService.LogError($"Failed to load session from {filePath}", ex);
                        // Continue loading other sessions
                    }
                }

                _loggingService.LogInfo($"Loaded {sessions.Count} sessions from storage");
                return sessions;
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to load all sessions", ex);
                return sessions;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task DeleteSessionAsync(string engineId)
        {
            if (string.IsNullOrEmpty(engineId)) throw new ArgumentException("EngineId cannot be empty");

            await _fileLock.WaitAsync();
            try
            {
                var filePath = GetSessionFilePath(engineId);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    _loggingService.LogInfo($"Deleted session for engine {engineId}");
                }
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to delete session for engine {engineId}", ex);
                throw;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task DeleteAllSessionsAsync()
        {
            await _fileLock.WaitAsync();
            try
            {
                var sessionFiles = Directory.GetFiles(_sessionsDirectory, $"*{SessionFileExtension}");
                var deletedCount = 0;

                foreach (var filePath in sessionFiles)
                {
                    try
                    {
                        File.Delete(filePath);
                        deletedCount++;
                    }
                    catch (Exception ex)
                    {
                        _loggingService.LogError($"Failed to delete session file {filePath}", ex);
                    }
                }

                _loggingService.LogInfo($"Deleted {deletedCount} session files");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to delete all sessions", ex);
                throw;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task<bool> SessionExistsAsync(string engineId)
        {
            if (string.IsNullOrEmpty(engineId)) return false;

            await _fileLock.WaitAsync();
            try
            {
                var filePath = GetSessionFilePath(engineId);
                return File.Exists(filePath);
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task<long> GetStorageSizeAsync()
        {
            await _fileLock.WaitAsync();
            try
            {
                var sessionFiles = Directory.GetFiles(_sessionsDirectory, $"*{SessionFileExtension}");
                return sessionFiles.Sum(file => new FileInfo(file).Length);
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to calculate storage size", ex);
                return 0;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task CleanupOldSessionsAsync(TimeSpan maxAge)
        {
            await _fileLock.WaitAsync();
            try
            {
                var sessionFiles = Directory.GetFiles(_sessionsDirectory, $"*{SessionFileExtension}");
                var cutoffTime = DateTime.Now - maxAge;
                var deletedCount = 0;

                foreach (var filePath in sessionFiles)
                {
                    try
                    {
                        var fileInfo = new FileInfo(filePath);
                        if (fileInfo.LastWriteTime < cutoffTime)
                        {
                            File.Delete(filePath);
                            deletedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        _loggingService.LogError($"Failed to cleanup session file {filePath}", ex);
                    }
                }

                _loggingService.LogInfo($"Cleaned up {deletedCount} old session files");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to cleanup old sessions", ex);
                throw;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task ExportSessionsAsync(string backupPath)
        {
            if (string.IsNullOrEmpty(backupPath)) throw new ArgumentException("Backup path cannot be empty");

            await _fileLock.WaitAsync();
            try
            {
                var sessions = await LoadAllSessionsAsync();
                var json = JsonConvert.SerializeObject(sessions, Formatting.Indented);
                
                await File.WriteAllTextAsync(backupPath, json);
                _loggingService.LogInfo($"Exported {sessions.Count} sessions to {backupPath}");
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to export sessions to {backupPath}", ex);
                throw;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task ImportSessionsAsync(string backupPath)
        {
            if (string.IsNullOrEmpty(backupPath)) throw new ArgumentException("Backup path cannot be empty");
            if (!File.Exists(backupPath)) throw new FileNotFoundException("Backup file not found");

            await _fileLock.WaitAsync();
            try
            {
                var json = await File.ReadAllTextAsync(backupPath);
                var sessions = JsonConvert.DeserializeObject<List<WebViewSessionState>>(json);

                if (sessions != null)
                {
                    foreach (var session in sessions)
                    {
                        await SaveSessionAsync(session);
                    }

                    _loggingService.LogInfo($"Imported {sessions.Count} sessions from {backupPath}");
                }
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to import sessions from {backupPath}", ex);
                throw;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task<Dictionary<string, object>> GetStorageStatisticsAsync()
        {
            await _fileLock.WaitAsync();
            try
            {
                var sessionFiles = Directory.GetFiles(_sessionsDirectory, $"*{SessionFileExtension}");
                var totalSize = sessionFiles.Sum(file => new FileInfo(file).Length);
                var sessions = await LoadAllSessionsAsync();

                return new Dictionary<string, object>
                {
                    ["TotalFiles"] = sessionFiles.Length,
                    ["TotalSizeBytes"] = totalSize,
                    ["TotalSizeMB"] = totalSize / (1024.0 * 1024.0),
                    ["ValidSessions"] = sessions.Count,
                    ["AverageFileSizeBytes"] = sessionFiles.Length > 0 ? totalSize / sessionFiles.Length : 0,
                    ["StorageDirectory"] = _sessionsDirectory,
                    ["CompressionEnabled"] = _enableCompression,
                    ["OldestSession"] = sessions.Any() ? sessions.Min(s => s.LastAccessed) : (DateTime?)null,
                    ["NewestSession"] = sessions.Any() ? sessions.Max(s => s.LastAccessed) : (DateTime?)null
                };
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to get storage statistics", ex);
                return new Dictionary<string, object>();
            }
            finally
            {
                _fileLock.Release();
            }
        }

        private string GetSessionFilePath(string engineId)
        {
            var safeEngineId = string.Join("_", engineId.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(_sessionsDirectory, $"{safeEngineId}{SessionFileExtension}");
        }

        private async Task SaveCompressedAsync(string filePath, string content)
        {
            using var fileStream = new FileStream(filePath, FileMode.Create);
            using var gzipStream = new GZipStream(fileStream, CompressionMode.Compress);
            using var writer = new StreamWriter(gzipStream);
            await writer.WriteAsync(content);
        }

        private async Task<string> LoadCompressedAsync(string filePath)
        {
            using var fileStream = new FileStream(filePath, FileMode.Open);
            using var gzipStream = new GZipStream(fileStream, CompressionMode.Decompress);
            using var reader = new StreamReader(gzipStream);
            return await reader.ReadToEndAsync();
        }

        public void Dispose()
        {
            _fileLock?.Dispose();
        }
    }
}
