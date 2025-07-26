using CommunityToolkit.Mvvm.Input;
using SmartBrowserAI.Models;
using SmartBrowserAI.Services;
using System.Collections.ObjectModel;

namespace SmartBrowserAI.ViewModels
{
    /// <summary>
    /// View model for the sidebar
    /// </summary>
    public partial class SidebarViewModel : BaseViewModel
    {
        private readonly IEngineService _engineService;
        private readonly ILoggingService _loggingService;
        
        private ObservableCollection<AIEngine> _engines = new();
        private ObservableCollection<AIEngine> _filteredEngines = new();
        private string _searchQuery = string.Empty;
        private AIEngine? _selectedEngine;

        public SidebarViewModel(IEngineService engineService, ILoggingService loggingService)
        {
            _engineService = engineService;
            _loggingService = loggingService;
            Title = "AI Engines";
            
            SelectEngineCommand = new RelayCommand<AIEngine>(SelectEngine);
            ClearSearchCommand = new RelayCommand(ClearSearch);
        }

        /// <summary>
        /// All available engines
        /// </summary>
        public ObservableCollection<AIEngine> Engines
        {
            get => _engines;
            set => SetProperty(ref _engines, value);
        }

        /// <summary>
        /// Filtered engines based on search query
        /// </summary>
        public ObservableCollection<AIEngine> FilteredEngines
        {
            get => _filteredEngines;
            set => SetProperty(ref _filteredEngines, value);
        }

        /// <summary>
        /// Search query for filtering engines
        /// </summary>
        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                if (SetProperty(ref _searchQuery, value))
                {
                    FilterEngines();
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
        /// Command to select an engine
        /// </summary>
        public IRelayCommand<AIEngine> SelectEngineCommand { get; }

        /// <summary>
        /// Command to clear search
        /// </summary>
        public IRelayCommand ClearSearchCommand { get; }

        /// <summary>
        /// Event fired when an engine is selected
        /// </summary>
        public event EventHandler<AIEngine>? EngineSelected;

        public override async Task InitializeAsync()
        {
            await LoadEnginesAsync();
        }

        private async Task LoadEnginesAsync()
        {
            try
            {
                IsBusy = true;
                var engines = await _engineService.GetEnginesAsync();
                
                Engines.Clear();
                foreach (var engine in engines)
                {
                    Engines.Add(engine);
                }

                FilterEngines();
                
                // Select ChatGPT by default
                var defaultEngine = Engines.FirstOrDefault(e => e.Id == "chatgpt");
                if (defaultEngine != null)
                {
                    SelectEngine(defaultEngine);
                }

                _loggingService.LogInfo($"Loaded {engines.Count} AI engines");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to load engines", ex);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void SelectEngine(AIEngine? engine)
        {
            if (engine == null) return;

            // Deselect previous engine
            if (SelectedEngine != null)
            {
                SelectedEngine.IsSelected = false;
            }

            // Select new engine
            SelectedEngine = engine;
            engine.IsSelected = true;

            _loggingService.LogInfo($"Selected engine: {engine.Name}");
            EngineSelected?.Invoke(this, engine);
        }

        private void FilterEngines()
        {
            FilteredEngines.Clear();

            if (string.IsNullOrWhiteSpace(SearchQuery))
            {
                foreach (var engine in Engines)
                {
                    FilteredEngines.Add(engine);
                }
            }
            else
            {
                var filtered = Engines.Where(e =>
                    e.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
                    e.Description.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase)
                ).ToList();

                foreach (var engine in filtered)
                {
                    FilteredEngines.Add(engine);
                }
            }
        }

        private void ClearSearch()
        {
            SearchQuery = string.Empty;
        }

        /// <summary>
        /// Get engines by category
        /// </summary>
        /// <param name="category">Engine category</param>
        /// <returns>Engines in the category</returns>
        public async Task<List<AIEngine>> GetEnginesByCategoryAsync(EngineCategory category)
        {
            return await _engineService.GetEnginesByCategoryAsync(category);
        }

        /// <summary>
        /// Refresh engines list
        /// </summary>
        public async Task RefreshEnginesAsync()
        {
            await LoadEnginesAsync();
        }
    }
}
