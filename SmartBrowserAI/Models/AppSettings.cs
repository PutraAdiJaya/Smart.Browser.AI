using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SmartBrowserAI.Models
{
    /// <summary>
    /// Application settings model
    /// </summary>
    public class AppSettings : INotifyPropertyChanged
    {
        private string _selectedEngineId = "chatgpt";
        private bool _isSidebarOpen = true;
        private bool _isDarkTheme = true;
        private double _windowWidth = 1200;
        private double _windowHeight = 800;
        private bool _isMaximized = true;
        private bool _enableLogging = true;
        private bool _autoRefresh = false;
        private int _refreshInterval = 30;
        private string _userAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 SmartBrowserAI/1.0";

        /// <summary>
        /// ID of the currently selected engine
        /// </summary>
        public string SelectedEngineId
        {
            get => _selectedEngineId;
            set => SetProperty(ref _selectedEngineId, value);
        }

        /// <summary>
        /// Whether the sidebar is open
        /// </summary>
        public bool IsSidebarOpen
        {
            get => _isSidebarOpen;
            set => SetProperty(ref _isSidebarOpen, value);
        }

        /// <summary>
        /// Whether dark theme is enabled
        /// </summary>
        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set => SetProperty(ref _isDarkTheme, value);
        }

        /// <summary>
        /// Window width
        /// </summary>
        public double WindowWidth
        {
            get => _windowWidth;
            set => SetProperty(ref _windowWidth, value);
        }

        /// <summary>
        /// Window height
        /// </summary>
        public double WindowHeight
        {
            get => _windowHeight;
            set => SetProperty(ref _windowHeight, value);
        }

        /// <summary>
        /// Whether window is maximized
        /// </summary>
        public bool IsMaximized
        {
            get => _isMaximized;
            set => SetProperty(ref _isMaximized, value);
        }

        /// <summary>
        /// Whether logging is enabled
        /// </summary>
        public bool EnableLogging
        {
            get => _enableLogging;
            set => SetProperty(ref _enableLogging, value);
        }

        /// <summary>
        /// Whether auto refresh is enabled
        /// </summary>
        public bool AutoRefresh
        {
            get => _autoRefresh;
            set => SetProperty(ref _autoRefresh, value);
        }

        /// <summary>
        /// Auto refresh interval in seconds
        /// </summary>
        public int RefreshInterval
        {
            get => _refreshInterval;
            set => SetProperty(ref _refreshInterval, value);
        }

        /// <summary>
        /// Custom user agent string
        /// </summary>
        public string UserAgent
        {
            get => _userAgent;
            set => SetProperty(ref _userAgent, value);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
