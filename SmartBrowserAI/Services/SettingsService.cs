using Newtonsoft.Json;
using SmartBrowserAI.Models;
using System.IO;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Service implementation for managing application settings
    /// </summary>
    public class SettingsService : ISettingsService
    {
        private readonly string _settingsFilePath;
        private readonly ILoggingService _loggingService;

        public SettingsService(ILoggingService loggingService)
        {
            _loggingService = loggingService;
            
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appDataPath, "SmartBrowserAI");
            
            if (!Directory.Exists(appFolder))
            {
                Directory.CreateDirectory(appFolder);
            }
            
            _settingsFilePath = Path.Combine(appFolder, "settings.json");
        }

        public async Task<AppSettings> LoadSettingsAsync()
        {
            try
            {
                if (!File.Exists(_settingsFilePath))
                {
                    _loggingService.LogInfo("Settings file not found, creating default settings");
                    var defaultSettings = new AppSettings();
                    await SaveSettingsAsync(defaultSettings);
                    return defaultSettings;
                }

                var json = await File.ReadAllTextAsync(_settingsFilePath);
                var settings = JsonConvert.DeserializeObject<AppSettings>(json);
                
                if (settings == null)
                {
                    _loggingService.LogWarning("Failed to deserialize settings, using defaults");
                    return new AppSettings();
                }

                _loggingService.LogInfo("Settings loaded successfully");
                return settings;
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to load settings", ex);
                return new AppSettings();
            }
        }

        public async Task SaveSettingsAsync(AppSettings settings)
        {
            try
            {
                var json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                await File.WriteAllTextAsync(_settingsFilePath, json);
                _loggingService.LogInfo("Settings saved successfully");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to save settings", ex);
            }
        }

        public async Task ResetSettingsAsync()
        {
            try
            {
                if (File.Exists(_settingsFilePath))
                {
                    File.Delete(_settingsFilePath);
                }

                var defaultSettings = new AppSettings();
                await SaveSettingsAsync(defaultSettings);
                _loggingService.LogInfo("Settings reset to defaults");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to reset settings", ex);
            }
        }

        public string GetSettingsFilePath()
        {
            return _settingsFilePath;
        }
    }
}
