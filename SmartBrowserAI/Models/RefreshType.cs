namespace SmartBrowserAI.Models
{
    /// <summary>
    /// Defines different types of refresh operations for WebView
    /// </summary>
    public enum RefreshType
    {
        /// <summary>
        /// Standard page reload - refreshes current page content
        /// </summary>
        Reload,

        /// <summary>
        /// Navigate back to the engine's original URL
        /// </summary>
        ResetToOriginal,

        /// <summary>
        /// Hard refresh - clears cache and reloads
        /// </summary>
        HardRefresh,

        /// <summary>
        /// Soft refresh - only reloads if page has errors
        /// </summary>
        SoftRefresh,

        /// <summary>
        /// Force refresh - ignores cache and forces reload
        /// </summary>
        ForceRefresh
    }

    /// <summary>
    /// Extension methods for RefreshType enum
    /// </summary>
    public static class RefreshTypeExtensions
    {
        /// <summary>
        /// Get display name for refresh type
        /// </summary>
        public static string GetDisplayName(this RefreshType refreshType)
        {
            return refreshType switch
            {
                RefreshType.Reload => "Reload Page",
                RefreshType.ResetToOriginal => "Reset to Home",
                RefreshType.HardRefresh => "Hard Refresh",
                RefreshType.SoftRefresh => "Soft Refresh",
                RefreshType.ForceRefresh => "Force Refresh",
                _ => "Unknown"
            };
        }

        /// <summary>
        /// Get description for refresh type
        /// </summary>
        public static string GetDescription(this RefreshType refreshType)
        {
            return refreshType switch
            {
                RefreshType.Reload => "Refreshes the current page",
                RefreshType.ResetToOriginal => "Returns to the engine's main URL",
                RefreshType.HardRefresh => "Clears cache and reloads the page",
                RefreshType.SoftRefresh => "Reloads only if there are errors",
                RefreshType.ForceRefresh => "Forces a complete reload ignoring cache",
                _ => "Unknown refresh type"
            };
        }

        /// <summary>
        /// Get icon for refresh type
        /// </summary>
        public static string GetIcon(this RefreshType refreshType)
        {
            return refreshType switch
            {
                RefreshType.Reload => "🔄",
                RefreshType.ResetToOriginal => "🏠",
                RefreshType.HardRefresh => "⚡",
                RefreshType.SoftRefresh => "🔃",
                RefreshType.ForceRefresh => "💪",
                _ => "❓"
            };
        }

        /// <summary>
        /// Check if refresh type requires cache clearing
        /// </summary>
        public static bool RequiresCacheClear(this RefreshType refreshType)
        {
            return refreshType == RefreshType.HardRefresh || refreshType == RefreshType.ForceRefresh;
        }

        /// <summary>
        /// Check if refresh type should navigate to original URL
        /// </summary>
        public static bool ShouldNavigateToOriginal(this RefreshType refreshType)
        {
            return refreshType == RefreshType.ResetToOriginal;
        }
    }
}
