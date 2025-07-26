using SmartBrowserAI.Models;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Service interface for managing application settings
    /// </summary>
    public interface ISettingsService
    {
        /// <summary>
        /// Load application settings
        /// </summary>
        /// <returns>Application settings</returns>
        Task<AppSettings> LoadSettingsAsync();

        /// <summary>
        /// Save application settings
        /// </summary>
        /// <param name="settings">Settings to save</param>
        Task SaveSettingsAsync(AppSettings settings);

        /// <summary>
        /// Reset settings to default values
        /// </summary>
        Task ResetSettingsAsync();

        /// <summary>
        /// Get settings file path
        /// </summary>
        /// <returns>Path to settings file</returns>
        string GetSettingsFilePath();
    }
}
