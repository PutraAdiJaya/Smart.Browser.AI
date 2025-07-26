using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using SmartBrowserAI.Models;

namespace SmartBrowserAI.Controls
{
    /// <summary>
    /// Comprehensive visual feedback manager for professional user experience
    /// </summary>
    public class VisualFeedbackManager
    {
        private readonly ModernLoadingIndicator _loadingIndicator;
        private readonly SmoothTransitionContainer _transitionContainer;
        private readonly TextBlock _statusText;
        private readonly FrameworkElement _mainContainer;
        private readonly Dictionary<string, VisualFeedbackState> _feedbackStates;

        public event EventHandler<VisualFeedbackEventArgs>? FeedbackStateChanged;

        public VisualFeedbackManager(
            ModernLoadingIndicator loadingIndicator,
            SmoothTransitionContainer transitionContainer,
            TextBlock statusText,
            FrameworkElement mainContainer)
        {
            _loadingIndicator = loadingIndicator;
            _transitionContainer = transitionContainer;
            _statusText = statusText;
            _mainContainer = mainContainer;
            _feedbackStates = new Dictionary<string, VisualFeedbackState>();
        }

        /// <summary>
        /// Show engine switching feedback with professional animations
        /// </summary>
        public async Task ShowEngineSwitchingAsync(AIEngine fromEngine, AIEngine toEngine)
        {
            var feedbackState = new VisualFeedbackState
            {
                Type = VisualFeedbackType.EngineSwitching,
                Message = $"Switching from {fromEngine?.Name ?? "Unknown"} to {toEngine.Name}",
                Progress = 0,
                IsIndeterminate = true
            };

            await ShowFeedbackAsync("engine_switch", feedbackState);

            // Animate transition with professional effects
            var transitionTypes = new[]
            {
                TransitionAnimationType.Fade,
                TransitionAnimationType.Scale,
                TransitionAnimationType.Slide
            };

            var selectedTransition = transitionTypes[new Random().Next(transitionTypes.Length)];
            _transitionContainer.TransitionType = selectedTransition;

            // Show loading with engine-specific animation
            var loadingTypes = new[]
            {
                LoadingAnimationType.Spinner,
                LoadingAnimationType.Pulse,
                LoadingAnimationType.Dots
            };

            var selectedLoading = loadingTypes[new Random().Next(loadingTypes.Length)];
            _loadingIndicator.LoadingType = selectedLoading;
            _loadingIndicator.SetEngineInfo(toEngine.Name, toEngine.Url, "Switching engines...");
            _loadingIndicator.IsLoading = true;

            // Update status with smooth animation
            await AnimateStatusTextAsync($"Switching to {toEngine.Name}...");
        }

        /// <summary>
        /// Show engine loading feedback with progress tracking
        /// </summary>
        public async Task ShowEngineLoadingAsync(AIEngine engine, double progress = 0)
        {
            var feedbackState = new VisualFeedbackState
            {
                Type = VisualFeedbackType.EngineLoading,
                Message = $"Loading {engine.Name}",
                Progress = progress,
                IsIndeterminate = progress <= 0
            };

            await ShowFeedbackAsync("engine_loading", feedbackState);

            _loadingIndicator.LoadingType = LoadingAnimationType.ProgressBar;
            _loadingIndicator.SetEngineInfo(engine.Name, engine.Url, "Loading AI engine...");
            _loadingIndicator.SetProgress(progress, $"Loading {engine.Name}...");
            _loadingIndicator.IsLoading = true;

            await AnimateStatusTextAsync($"Loading {engine.Name}...");
        }

        /// <summary>
        /// Show connection success feedback
        /// </summary>
        public async Task ShowConnectionSuccessAsync(AIEngine engine)
        {
            var feedbackState = new VisualFeedbackState
            {
                Type = VisualFeedbackType.Success,
                Message = $"Successfully connected to {engine.Name}",
                Progress = 100,
                IsIndeterminate = false
            };

            await ShowFeedbackAsync("connection_success", feedbackState);

            _loadingIndicator.ShowSuccess($"Connected to {engine.Name}");
            await AnimateStatusTextAsync($"🔥 Joss Mase 🧠 @[Engine AI] ✨ @[Claude] with ❤️ 🔥");

            // Auto-hide after success animation
            await Task.Delay(1500);
            await HideFeedbackAsync("connection_success");
        }

        /// <summary>
        /// Show connection error feedback
        /// </summary>
        public async Task ShowConnectionErrorAsync(AIEngine engine, string errorMessage)
        {
            var feedbackState = new VisualFeedbackState
            {
                Type = VisualFeedbackType.Error,
                Message = $"Failed to connect to {engine.Name}: {errorMessage}",
                Progress = 0,
                IsIndeterminate = false
            };

            await ShowFeedbackAsync("connection_error", feedbackState);

            _loadingIndicator.ShowError($"Connection failed: {errorMessage}");
            await AnimateStatusTextAsync($"Error loading {engine.Name}");
        }

        /// <summary>
        /// Show session restoration feedback
        /// </summary>
        public async Task ShowSessionRestorationAsync(AIEngine engine)
        {
            var feedbackState = new VisualFeedbackState
            {
                Type = VisualFeedbackType.SessionRestoration,
                Message = $"Restoring session for {engine.Name}",
                Progress = 0,
                IsIndeterminate = true
            };

            await ShowFeedbackAsync("session_restore", feedbackState);

            _loadingIndicator.LoadingType = LoadingAnimationType.Skeleton;
            _loadingIndicator.SetEngineInfo(engine.Name, engine.Url, "Restoring your session...");
            _loadingIndicator.IsLoading = true;

            await AnimateStatusTextAsync($"Restoring {engine.Name} session...");
        }

        /// <summary>
        /// Show preloading feedback
        /// </summary>
        public async Task ShowPreloadingAsync(IEnumerable<AIEngine> engines)
        {
            var engineNames = string.Join(", ", engines.Select(e => e.Name));
            var feedbackState = new VisualFeedbackState
            {
                Type = VisualFeedbackType.Preloading,
                Message = $"Preloading engines: {engineNames}",
                Progress = 0,
                IsIndeterminate = true
            };

            await ShowFeedbackAsync("preloading", feedbackState);

            _loadingIndicator.LoadingType = LoadingAnimationType.Dots;
            _loadingIndicator.LoadingText = "Preloading Engines";
            _loadingIndicator.LoadingSubText = $"Preparing {engines.Count()} engines for faster access...";
            _loadingIndicator.IsLoading = true;

            await AnimateStatusTextAsync("Preloading engines...");

            // Auto-hide after preloading
            await Task.Delay(2000);
            await HideFeedbackAsync("preloading");
        }

        /// <summary>
        /// Update progress for ongoing operations
        /// </summary>
        public async Task UpdateProgressAsync(string operationId, double progress, string? statusMessage = null)
        {
            if (_feedbackStates.TryGetValue(operationId, out var state))
            {
                state.Progress = progress;
                if (statusMessage != null)
                {
                    state.Message = statusMessage;
                }

                _loadingIndicator.SetProgress(progress, statusMessage);
                
                if (statusMessage != null)
                {
                    await AnimateStatusTextAsync(statusMessage);
                }

                FeedbackStateChanged?.Invoke(this, new VisualFeedbackEventArgs
                {
                    OperationId = operationId,
                    State = state
                });
            }
        }

        /// <summary>
        /// Hide specific feedback
        /// </summary>
        public async Task HideFeedbackAsync(string operationId)
        {
            if (_feedbackStates.ContainsKey(operationId))
            {
                _feedbackStates.Remove(operationId);
                
                if (_feedbackStates.Count == 0)
                {
                    _loadingIndicator.IsLoading = false;
                    await AnimateStatusTextAsync("Ready");
                }

                FeedbackStateChanged?.Invoke(this, new VisualFeedbackEventArgs
                {
                    OperationId = operationId,
                    State = null
                });
            }
        }

        /// <summary>
        /// Hide all feedback
        /// </summary>
        public async Task HideAllFeedbackAsync()
        {
            _feedbackStates.Clear();
            _loadingIndicator.IsLoading = false;
            await AnimateStatusTextAsync("🔥 Joss Mase 🧠 @[Engine AI] ✨ @[Claude] with ❤️ 🔥");
        }

        /// <summary>
        /// Show custom feedback with specified parameters
        /// </summary>
        public async Task ShowCustomFeedbackAsync(string operationId, VisualFeedbackState state)
        {
            await ShowFeedbackAsync(operationId, state);
        }

        private async Task ShowFeedbackAsync(string operationId, VisualFeedbackState state)
        {
            _feedbackStates[operationId] = state;

            FeedbackStateChanged?.Invoke(this, new VisualFeedbackEventArgs
            {
                OperationId = operationId,
                State = state
            });
        }

        private async Task AnimateStatusTextAsync(string newText)
        {
            // Fade out current text
            var fadeOut = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(150),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            var tcs = new TaskCompletionSource<bool>();
            fadeOut.Completed += (s, e) =>
            {
                _statusText.Text = newText;
                
                // Fade in new text
                var fadeIn = new DoubleAnimation
                {
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(200),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                fadeIn.Completed += (s2, e2) => tcs.SetResult(true);
                _statusText.BeginAnimation(UIElement.OpacityProperty, fadeIn);
            };

            _statusText.BeginAnimation(UIElement.OpacityProperty, fadeOut);
            await tcs.Task;
        }

        /// <summary>
        /// Get current feedback states
        /// </summary>
        public IReadOnlyDictionary<string, VisualFeedbackState> GetCurrentStates()
        {
            return _feedbackStates.AsReadOnly();
        }
    }

    /// <summary>
    /// Types of visual feedback
    /// </summary>
    public enum VisualFeedbackType
    {
        EngineSwitching,
        EngineLoading,
        SessionRestoration,
        Preloading,
        Success,
        Error,
        Warning,
        Info
    }

    /// <summary>
    /// State of visual feedback
    /// </summary>
    public class VisualFeedbackState
    {
        public VisualFeedbackType Type { get; set; }
        public string Message { get; set; } = string.Empty;
        public double Progress { get; set; }
        public bool IsIndeterminate { get; set; }
        public DateTime StartTime { get; set; } = DateTime.Now;
        public TimeSpan? EstimatedDuration { get; set; }
    }

    /// <summary>
    /// Event args for visual feedback events
    /// </summary>
    public class VisualFeedbackEventArgs : EventArgs
    {
        public string OperationId { get; set; } = string.Empty;
        public VisualFeedbackState? State { get; set; }
    }
}
