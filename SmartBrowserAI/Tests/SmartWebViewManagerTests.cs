using SmartBrowserAI.Models;
using SmartBrowserAI.Services;
using System.Diagnostics;

namespace SmartBrowserAI.Tests
{
    /// <summary>
    /// Simple test class for SmartWebViewManager functionality
    /// </summary>
    public static class SmartWebViewManagerTests
    {
        /// <summary>
        /// Run all tests for SmartWebViewManager
        /// </summary>
        public static async Task RunAllTestsAsync()
        {
            Console.WriteLine("🧪 Starting SmartWebViewManager Tests...\n");

            try
            {
                await TestSessionStateCreation();
                await TestSessionPersistence();
                await TestMemoryManagement();
                await TestCacheSettings();
                await TestRefreshTypes();
                
                Console.WriteLine("✅ All tests completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Test failed: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        private static async Task TestSessionStateCreation()
        {
            Console.WriteLine("🔍 Testing Session State Creation...");

            var session = new WebViewSessionState
            {
                EngineId = "test-engine",
                CurrentUrl = "https://example.com",
                PageTitle = "Test Page",
                LastAccessed = DateTime.Now
            };

            // Test properties
            Assert(session.EngineId == "test-engine", "EngineId should be set correctly");
            Assert(session.CurrentUrl == "https://example.com", "CurrentUrl should be set correctly");
            Assert(session.PageTitle == "Test Page", "PageTitle should be set correctly");
            Assert(!session.IsStale, "New session should not be stale");
            Assert(session.Priority > 0, "New session should have positive priority");

            // Test methods
            session.Touch();
            Assert(session.LastAccessed > DateTime.Now.AddSeconds(-1), "Touch should update LastAccessed");

            var clone = session.Clone();
            Assert(clone.EngineId == session.EngineId, "Clone should have same EngineId");
            Assert(clone.CurrentUrl == session.CurrentUrl, "Clone should have same CurrentUrl");

            session.Reset();
            Assert(string.IsNullOrEmpty(session.CurrentUrl), "Reset should clear CurrentUrl");
            Assert(!session.IsLoaded, "Reset should set IsLoaded to false");

            Console.WriteLine("✅ Session State Creation tests passed\n");
        }

        private static async Task TestSessionPersistence()
        {
            Console.WriteLine("🔍 Testing Session Persistence...");

            var loggingService = new LoggingService();
            var persistenceService = new SessionPersistenceService(loggingService, false); // No compression for testing

            var testSession = new WebViewSessionState
            {
                EngineId = "test-persistence",
                CurrentUrl = "https://test.com",
                PageTitle = "Persistence Test",
                LastAccessed = DateTime.Now,
                IsLoaded = true
            };

            // Test save
            await persistenceService.SaveSessionAsync(testSession);
            Assert(await persistenceService.SessionExistsAsync("test-persistence"), "Session should exist after save");

            // Test load
            var loadedSession = await persistenceService.LoadSessionAsync("test-persistence");
            Assert(loadedSession != null, "Loaded session should not be null");
            Assert(loadedSession.EngineId == "test-persistence", "Loaded session should have correct EngineId");
            Assert(loadedSession.CurrentUrl == "https://test.com", "Loaded session should have correct URL");

            // Test delete
            await persistenceService.DeleteSessionAsync("test-persistence");
            Assert(!await persistenceService.SessionExistsAsync("test-persistence"), "Session should not exist after delete");

            Console.WriteLine("✅ Session Persistence tests passed\n");
        }

        private static async Task TestMemoryManagement()
        {
            Console.WriteLine("🔍 Testing Memory Management...");

            var settings = SessionCacheSettings.LowMemory; // Use low memory settings for testing
            settings.MaxCachedSessions = 3;
            settings.MaxSessionAgeMinutes = 1; // Very short for testing

            // Test settings validation
            settings.Validate();
            Assert(settings.MaxCachedSessions >= 1, "MaxCachedSessions should be at least 1");
            Assert(settings.MaxSessionAgeMinutes >= 5, "MaxSessionAgeMinutes should be at least 5 after validation");

            // Test different performance profiles
            var lowMemory = SessionCacheSettings.LowMemory;
            var highPerf = SessionCacheSettings.HighPerformance;
            
            Assert(lowMemory.MaxCachedSessions < highPerf.MaxCachedSessions, "Low memory should have fewer cached sessions");
            Assert(lowMemory.MaxMemoryPerSessionMB < highPerf.MaxMemoryPerSessionMB, "Low memory should have lower memory limit");

            Console.WriteLine("✅ Memory Management tests passed\n");
        }

        private static async Task TestCacheSettings()
        {
            Console.WriteLine("🔍 Testing Cache Settings...");

            var defaultSettings = SessionCacheSettings.Default;
            var clone = defaultSettings.Clone();

            Assert(clone.MaxCachedSessions == defaultSettings.MaxCachedSessions, "Clone should have same MaxCachedSessions");
            Assert(clone.AutoSaveToDisk == defaultSettings.AutoSaveToDisk, "Clone should have same AutoSaveToDisk");
            Assert(clone.EnablePreloading == defaultSettings.EnablePreloading, "Clone should have same EnablePreloading");

            // Test validation with extreme values
            var extremeSettings = new SessionCacheSettings
            {
                MaxCachedSessions = 100, // Too high
                MaxSessionAgeMinutes = 1, // Too low
                MaxMemoryPerSessionMB = 1000, // Too high
                PreloadCount = 50 // Too high
            };

            extremeSettings.Validate();
            Assert(extremeSettings.MaxCachedSessions <= 20, "MaxCachedSessions should be capped at 20");
            Assert(extremeSettings.MaxSessionAgeMinutes >= 5, "MaxSessionAgeMinutes should be at least 5");
            Assert(extremeSettings.MaxMemoryPerSessionMB <= 500, "MaxMemoryPerSessionMB should be capped at 500");

            Console.WriteLine("✅ Cache Settings tests passed\n");
        }

        private static async Task TestRefreshTypes()
        {
            Console.WriteLine("🔍 Testing Refresh Types...");

            // Test enum extensions
            Assert(RefreshType.Reload.GetDisplayName() == "Reload Page", "Reload should have correct display name");
            Assert(RefreshType.HardRefresh.GetIcon() == "⚡", "HardRefresh should have correct icon");
            Assert(RefreshType.HardRefresh.RequiresCacheClear(), "HardRefresh should require cache clear");
            Assert(RefreshType.ResetToOriginal.ShouldNavigateToOriginal(), "ResetToOriginal should navigate to original");
            Assert(!RefreshType.Reload.RequiresCacheClear(), "Reload should not require cache clear");

            // Test all refresh types have descriptions
            foreach (RefreshType refreshType in Enum.GetValues<RefreshType>())
            {
                var description = refreshType.GetDescription();
                Assert(!string.IsNullOrEmpty(description), $"RefreshType {refreshType} should have description");
                
                var displayName = refreshType.GetDisplayName();
                Assert(!string.IsNullOrEmpty(displayName), $"RefreshType {refreshType} should have display name");
                
                var icon = refreshType.GetIcon();
                Assert(!string.IsNullOrEmpty(icon), $"RefreshType {refreshType} should have icon");
            }

            Console.WriteLine("✅ Refresh Types tests passed\n");
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception($"Assertion failed: {message}");
            }
        }

        /// <summary>
        /// Performance test for session operations
        /// </summary>
        public static async Task RunPerformanceTestsAsync()
        {
            Console.WriteLine("⚡ Starting Performance Tests...\n");

            var loggingService = new LoggingService();
            var persistenceService = new SessionPersistenceService(loggingService, true); // With compression

            var stopwatch = Stopwatch.StartNew();

            // Test creating many sessions
            var sessions = new List<WebViewSessionState>();
            for (int i = 0; i < 100; i++)
            {
                sessions.Add(new WebViewSessionState
                {
                    EngineId = $"perf-test-{i}",
                    CurrentUrl = $"https://example{i}.com",
                    PageTitle = $"Performance Test {i}",
                    LastAccessed = DateTime.Now.AddMinutes(-i)
                });
            }

            stopwatch.Stop();
            Console.WriteLine($"✅ Created 100 sessions in {stopwatch.ElapsedMilliseconds}ms");

            // Test saving sessions
            stopwatch.Restart();
            var saveTasks = sessions.Select(s => persistenceService.SaveSessionAsync(s));
            await Task.WhenAll(saveTasks);
            stopwatch.Stop();
            Console.WriteLine($"✅ Saved 100 sessions in {stopwatch.ElapsedMilliseconds}ms");

            // Test loading sessions
            stopwatch.Restart();
            var loadTasks = sessions.Select(s => persistenceService.LoadSessionAsync(s.EngineId));
            var loadedSessions = await Task.WhenAll(loadTasks);
            stopwatch.Stop();
            Console.WriteLine($"✅ Loaded 100 sessions in {stopwatch.ElapsedMilliseconds}ms");

            // Test cleanup
            stopwatch.Restart();
            var deleteTasks = sessions.Select(s => persistenceService.DeleteSessionAsync(s.EngineId));
            await Task.WhenAll(deleteTasks);
            stopwatch.Stop();
            Console.WriteLine($"✅ Deleted 100 sessions in {stopwatch.ElapsedMilliseconds}ms");

            Console.WriteLine("\n⚡ Performance tests completed!");
        }
    }
}
