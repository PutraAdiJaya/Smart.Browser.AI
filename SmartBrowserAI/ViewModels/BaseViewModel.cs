using CommunityToolkit.Mvvm.ComponentModel;

namespace SmartBrowserAI.ViewModels
{
    /// <summary>
    /// Base view model class with common functionality
    /// </summary>
    public abstract class BaseViewModel : ObservableObject
    {
        private bool _isBusy;
        private string _title = string.Empty;

        /// <summary>
        /// Indicates if the view model is busy performing an operation
        /// </summary>
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        /// <summary>
        /// Title for the view model
        /// </summary>
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        /// <summary>
        /// Initialize the view model
        /// </summary>
        public virtual Task InitializeAsync()
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Cleanup resources when view model is disposed
        /// </summary>
        public virtual void Cleanup()
        {
            // Override in derived classes if needed
        }
    }
}
