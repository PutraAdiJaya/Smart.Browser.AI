using CommunityToolkit.Mvvm.Input;
using SmartBrowserAI.Models;
using SmartBrowserAI.Services;
using System.Diagnostics;

namespace SmartBrowserAI.ViewModels
{
    /// <summary>
    /// View model for WebView container
    /// </summary>
    public partial class WebViewViewModel : BaseViewModel
    {
        private readonly ILoggingService _loggingService;
        
        private AIEngine? _selectedEngine;
        private string _currentUrl = string.Empty;
        private bool _isLoading;
        private bool _hasError;
        private string _errorMessage = string.Empty;
        private string _loadingMessage = "Loading...";
        private bool _isWebViewVisible;
        private bool _isWelcomeVisible = true;

        public WebViewViewModel(ILoggingService loggingService)
        {
            _loggingService = loggingService;
            Title = "WebView Container";
            
            LaunchEngineCommand = new RelayCommand(LaunchEngine, () => CanLaunchEngine);
            RetryCommand = new RelayCommand(RetryNavigation);
            OpenExternalCommand = new RelayCommand(OpenInExternalBrowser);
        }

        /// <summary>
        /// Currently selected AI engine
        /// </summary>
        public AIEngine? SelectedEngine
        {
            get => _selectedEngine;
            set
            {
                if (SetProperty(ref _selectedEngine, value))
                {
                    OnPropertyChanged(nameof(CanLaunchEngine));
                    LaunchEngineCommand.NotifyCanExecuteChanged();
                }
            }
        }

        /// <summary>
        /// Current URL being displayed
        /// </summary>
        public string CurrentUrl
        {
            get => _currentUrl;
            set => SetProperty(ref _currentUrl, value);
        }

        /// <summary>
        /// Whether WebView is currently loading
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        /// <summary>
        /// Whether there's an error
        /// </summary>
        public bool HasError
        {
            get => _hasError;
            set => SetProperty(ref _hasError, value);
        }

        /// <summary>
        /// Error message to display
        /// </summary>
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        /// <summary>
        /// Loading message to display
        /// </summary>
        public string LoadingMessage
        {
            get => _loadingMessage;
            set => SetProperty(ref _loadingMessage, value);
        }

        /// <summary>
        /// Whether WebView is visible
        /// </summary>
        public bool IsWebViewVisible
        {
            get => _isWebViewVisible;
            set => SetProperty(ref _isWebViewVisible, value);
        }

        /// <summary>
        /// Whether welcome screen is visible
        /// </summary>
        public bool IsWelcomeVisible
        {
            get => _isWelcomeVisible;
            set => SetProperty(ref _isWelcomeVisible, value);
        }

        /// <summary>
        /// Command to launch the selected engine
        /// </summary>
        public IRelayCommand LaunchEngineCommand { get; }

        /// <summary>
        /// Command to retry navigation
        /// </summary>
        public IRelayCommand RetryCommand { get; }

        /// <summary>
        /// Command to open in external browser
        /// </summary>
        public IRelayCommand OpenExternalCommand { get; }

        /// <summary>
        /// Whether the engine can be launched
        /// </summary>
        public bool CanLaunchEngine => SelectedEngine != null && !string.IsNullOrEmpty(SelectedEngine.Url);

        private void LaunchEngine()
        {
            if (SelectedEngine == null) return;

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = SelectedEngine.Url,
                    UseShellExecute = true
                });

                _loggingService.LogInfo($"Launched {SelectedEngine.Name} in external browser");
                
                // Hide welcome screen and show success message
                IsWelcomeVisible = false;
                IsWebViewVisible = false;
                IsLoading = false;
                HasError = false;
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to launch {SelectedEngine.Name}", ex);
                HasError = true;
                ErrorMessage = $"Failed to launch {SelectedEngine.Name}. Please try again.";
                IsWelcomeVisible = false;
                IsWebViewVisible = false;
            }
        }

        private void RetryNavigation()
        {
            if (SelectedEngine != null)
            {
                HasError = false;
                ErrorMessage = string.Empty;
                LaunchEngine();
            }
        }

        private void OpenInExternalBrowser()
        {
            LaunchEngine();
        }

        /// <summary>
        /// Navigate to a specific URL
        /// </summary>
        /// <param name="url">URL to navigate to</param>
        public void NavigateToUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;

            CurrentUrl = url;
            IsLoading = true;
            HasError = false;
            IsWelcomeVisible = false;
            LoadingMessage = $"Loading {url}...";

            _loggingService.LogInfo($"Navigating to: {url}");
        }

        /// <summary>
        /// Handle navigation completed
        /// </summary>
        /// <param name="success">Whether navigation was successful</param>
        /// <param name="errorMessage">Error message if navigation failed</param>
        public void OnNavigationCompleted(bool success, string? errorMessage = null)
        {
            IsLoading = false;

            if (success)
            {
                HasError = false;
                IsWebViewVisible = true;
                IsWelcomeVisible = false;
                _loggingService.LogInfo("Navigation completed successfully");
            }
            else
            {
                HasError = true;
                ErrorMessage = errorMessage ?? "Failed to load the website";
                IsWebViewVisible = false;
                IsWelcomeVisible = false;
                _loggingService.LogError($"Navigation failed: {ErrorMessage}");
            }
        }
    }
}
