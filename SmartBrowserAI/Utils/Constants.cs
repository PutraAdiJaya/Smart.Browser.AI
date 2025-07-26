namespace SmartBrowserAI.Utils
{
    /// <summary>
    /// Application constants
    /// </summary>
    public static class Constants
    {
        public const string AppName = "Smart Browser AI";
        public const string AppVersion = "1.0.0";
        public const string AppDescription = "AI-powered browser with 30+ AI engines integration";
        
        public const string SettingsFileName = "settings.json";
        public const string LogFileName = "app.log";
        
        public const int MaxLogEntries = 1000;
        public const int DefaultRefreshInterval = 30;
        
        public const string DefaultUserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 SmartBrowserAI/1.0";
        
        public const string DefaultEngineId = "chatgpt";
        
        // Window settings
        public const double DefaultWindowWidth = 1200;
        public const double DefaultWindowHeight = 800;
        public const double MinWindowWidth = 800;
        public const double MinWindowHeight = 600;
        
        // Sidebar settings
        public const double SidebarWidth = 300;
        public const double MinSidebarWidth = 250;
        public const double MaxSidebarWidth = 400;
        
        // Animation durations (in milliseconds)
        public const int ShortAnimationDuration = 200;
        public const int MediumAnimationDuration = 300;
        public const int LongAnimationDuration = 500;
        
        // Network settings
        public const int NetworkTimeoutSeconds = 5;
        public const int MaxRetryAttempts = 3;
    }
}
