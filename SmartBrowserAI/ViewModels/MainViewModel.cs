using CommunityToolkit.Mvvm.Input;
using SmartBrowserAI.Models;
using SmartBrowserAI.Services;

namespace SmartBrowserAI.ViewModels
{
    /// <summary>
    /// Main view model that coordinates all other view models
    /// </summary>
    public partial class MainViewModel : BaseViewModel
    {
        private readonly IEngineService _engineService;
        private readonly ILoggingService _loggingService;
        private readonly ISettingsService _settingsService;
        
        private AppSettings _settings = new();
        private bool _isSidebarOpen = true;
        private AIEngine? _selectedEngine;

        public MainViewModel(
            IEngineService engineService,
            ILoggingService loggingService,
            ISettingsService settingsService,
            SidebarViewModel sidebarViewModel,
            WebViewViewModel webViewViewModel)
        {
            _engineService = engineService;
            _loggingService = loggingService;
            _settingsService = settingsService;
            
            SidebarViewModel = sidebarViewModel;
            WebViewViewModel = webViewViewModel;
            
            Title = "Smart Browser AI";
            
            // Initialize commands
            ToggleSidebarCommand = new RelayCommand(ToggleSidebar);
            RefreshCommand = new RelayCommand(RefreshCurrentEngine);
            OpenExternalCommand = new RelayCommand(OpenInExternalBrowser);
            ExitCommand = new RelayCommand(ExitApplication);
            
            // Subscribe to sidebar events
            SidebarViewModel.EngineSelected += OnEngineSelected;
        }

        /// <summary>
        /// Sidebar view model
        /// </summary>
        public SidebarViewModel SidebarViewModel { get; }

        /// <summary>
        /// WebView view model
        /// </summary>
        public WebViewViewModel WebViewViewModel { get; }

        /// <summary>
        /// Application settings
        /// </summary>
        public AppSettings Settings
        {
            get => _settings;
            set => SetProperty(ref _settings, value);
        }

        /// <summary>
        /// Whether the sidebar is open
        /// </summary>
        public bool IsSidebarOpen
        {
            get => _isSidebarOpen;
            set
            {
                if (SetProperty(ref _isSidebarOpen, value))
                {
                    Settings.IsSidebarOpen = value;
                    _ = SaveSettingsAsync();
                }
            }
        }

        /// <summary>
        /// Currently selected engine
        /// </summary>
        public AIEngine? SelectedEngine
        {
            get => _selectedEngine;
            set => SetProperty(ref _selectedEngine, value);
        }

        /// <summary>
        /// Command to toggle sidebar visibility
        /// </summary>
        public IRelayCommand ToggleSidebarCommand { get; }

        /// <summary>
        /// Command to refresh current engine
        /// </summary>
        public IRelayCommand RefreshCommand { get; }

        /// <summary>
        /// Command to open in external browser
        /// </summary>
        public IRelayCommand OpenExternalCommand { get; }

        /// <summary>
        /// Command to exit application
        /// </summary>
        public IRelayCommand ExitCommand { get; }

        public override async Task InitializeAsync()
        {
            try
            {
                IsBusy = true;
                
                // Load settings
                Settings = await _settingsService.LoadSettingsAsync();
                IsSidebarOpen = Settings.IsSidebarOpen;
                
                // Initialize child view models
                await SidebarViewModel.InitializeAsync();
                await WebViewViewModel.InitializeAsync();
                
                _loggingService.LogInfo("Main view model initialized successfully");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to initialize main view model", ex);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void OnEngineSelected(object? sender, AIEngine engine)
        {
            SelectedEngine = engine;
            WebViewViewModel.SelectedEngine = engine;
            
            Settings.SelectedEngineId = engine.Id;
            _ = SaveSettingsAsync();
            
            _loggingService.LogInfo($"Engine selected: {engine.Name}");
        }

        private void ToggleSidebar()
        {
            IsSidebarOpen = !IsSidebarOpen;
            _loggingService.LogInfo($"Sidebar toggled: {(IsSidebarOpen ? "Open" : "Closed")}");
        }

        private void RefreshCurrentEngine()
        {
            if (SelectedEngine != null)
            {
                _loggingService.LogInfo($"Refreshing engine: {SelectedEngine.Name}");
                WebViewViewModel.LaunchEngineCommand.Execute(null);
            }
        }

        private void OpenInExternalBrowser()
        {
            if (SelectedEngine != null)
            {
                WebViewViewModel.OpenExternalCommand.Execute(null);
            }
        }

        private void ExitApplication()
        {
            _loggingService.LogInfo("Application exit requested");
            System.Windows.Application.Current.Shutdown();
        }

        private async Task SaveSettingsAsync()
        {
            try
            {
                await _settingsService.SaveSettingsAsync(Settings);
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to save settings", ex);
            }
        }

        public override void Cleanup()
        {
            // Unsubscribe from events
            SidebarViewModel.EngineSelected -= OnEngineSelected;
            
            // Save settings before cleanup
            _ = SaveSettingsAsync();
            
            // Cleanup child view models
            SidebarViewModel.Cleanup();
            WebViewViewModel.Cleanup();
            
            _loggingService.LogInfo("Main view model cleaned up");
        }
    }
}
