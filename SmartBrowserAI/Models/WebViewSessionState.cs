using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SmartBrowserAI.Models
{
    /// <summary>
    /// Represents the state of a WebView session for an AI engine
    /// </summary>
    public class WebViewSessionState : INotifyPropertyChanged
    {
        private string _engineId = string.Empty;
        private string _currentUrl = string.Empty;
        private string _pageTitle = string.Empty;
        private string _navigationHistory = string.Empty;
        private DateTime _lastAccessed = DateTime.Now;
        private bool _canGoBack = false;
        private bool _canGoForward = false;
        private string _scrollPosition = "0,0";
        private Dictionary<string, string> _customData = new();
        private bool _isLoaded = false;
        private string _userAgent = string.Empty;
        private long _memoryUsage = 0;

        /// <summary>
        /// ID of the AI engine this session belongs to
        /// </summary>
        public string EngineId
        {
            get => _engineId;
            set => SetProperty(ref _engineId, value);
        }

        /// <summary>
        /// Current URL of the session
        /// </summary>
        public string CurrentUrl
        {
            get => _currentUrl;
            set => SetProperty(ref _currentUrl, value);
        }

        /// <summary>
        /// Title of the current page
        /// </summary>
        public string PageTitle
        {
            get => _pageTitle;
            set => SetProperty(ref _pageTitle, value);
        }

        /// <summary>
        /// Serialized navigation history
        /// </summary>
        public string NavigationHistory
        {
            get => _navigationHistory;
            set => SetProperty(ref _navigationHistory, value);
        }

        /// <summary>
        /// Last time this session was accessed
        /// </summary>
        public DateTime LastAccessed
        {
            get => _lastAccessed;
            set => SetProperty(ref _lastAccessed, value);
        }

        /// <summary>
        /// Whether the session can navigate back
        /// </summary>
        public bool CanGoBack
        {
            get => _canGoBack;
            set => SetProperty(ref _canGoBack, value);
        }

        /// <summary>
        /// Whether the session can navigate forward
        /// </summary>
        public bool CanGoForward
        {
            get => _canGoForward;
            set => SetProperty(ref _canGoForward, value);
        }

        /// <summary>
        /// Scroll position as "x,y" coordinates
        /// </summary>
        public string ScrollPosition
        {
            get => _scrollPosition;
            set => SetProperty(ref _scrollPosition, value);
        }

        /// <summary>
        /// Custom data dictionary for additional session information
        /// </summary>
        public Dictionary<string, string> CustomData
        {
            get => _customData;
            set => SetProperty(ref _customData, value);
        }

        /// <summary>
        /// Whether the session has been fully loaded
        /// </summary>
        public bool IsLoaded
        {
            get => _isLoaded;
            set => SetProperty(ref _isLoaded, value);
        }

        /// <summary>
        /// User agent string used for this session
        /// </summary>
        public string UserAgent
        {
            get => _userAgent;
            set => SetProperty(ref _userAgent, value);
        }

        /// <summary>
        /// Estimated memory usage in bytes
        /// </summary>
        public long MemoryUsage
        {
            get => _memoryUsage;
            set => SetProperty(ref _memoryUsage, value);
        }

        /// <summary>
        /// Age of the session in minutes
        /// </summary>
        public double AgeInMinutes => (DateTime.Now - LastAccessed).TotalMinutes;

        /// <summary>
        /// Whether this session is considered stale (older than 30 minutes)
        /// </summary>
        public bool IsStale => AgeInMinutes > 30;

        /// <summary>
        /// Priority score for session caching (higher = more important to keep)
        /// </summary>
        public int Priority
        {
            get
            {
                var score = 0;
                
                // Recently accessed sessions get higher priority
                if (AgeInMinutes < 5) score += 10;
                else if (AgeInMinutes < 15) score += 5;
                else if (AgeInMinutes < 30) score += 2;
                
                // Loaded sessions get priority
                if (IsLoaded) score += 5;
                
                // Sessions with navigation history get priority
                if (CanGoBack || CanGoForward) score += 3;
                
                // Sessions with custom data get priority
                if (CustomData.Count > 0) score += 2;
                
                return score;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>
        /// Update the last accessed time to now
        /// </summary>
        public void Touch()
        {
            LastAccessed = DateTime.Now;
        }

        /// <summary>
        /// Create a deep copy of this session state
        /// </summary>
        public WebViewSessionState Clone()
        {
            return new WebViewSessionState
            {
                EngineId = EngineId,
                CurrentUrl = CurrentUrl,
                PageTitle = PageTitle,
                NavigationHistory = NavigationHistory,
                LastAccessed = LastAccessed,
                CanGoBack = CanGoBack,
                CanGoForward = CanGoForward,
                ScrollPosition = ScrollPosition,
                CustomData = new Dictionary<string, string>(CustomData),
                IsLoaded = IsLoaded,
                UserAgent = UserAgent,
                MemoryUsage = MemoryUsage
            };
        }

        /// <summary>
        /// Reset session to initial state
        /// </summary>
        public void Reset()
        {
            CurrentUrl = string.Empty;
            PageTitle = string.Empty;
            NavigationHistory = string.Empty;
            CanGoBack = false;
            CanGoForward = false;
            ScrollPosition = "0,0";
            CustomData.Clear();
            IsLoaded = false;
            MemoryUsage = 0;
            Touch();
        }
    }
}
