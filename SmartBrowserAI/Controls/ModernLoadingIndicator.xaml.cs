using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace SmartBrowserAI.Controls
{
    /// <summary>
    /// Modern loading indicator with multiple animation styles
    /// </summary>
    public partial class ModernLoadingIndicator : UserControl
    {
        public static readonly DependencyProperty LoadingTypeProperty =
            DependencyProperty.Register("LoadingType", typeof(LoadingAnimationType), typeof(ModernLoadingIndicator),
                new PropertyMetadata(LoadingAnimationType.Spinner, OnLoadingTypeChanged));

        public static readonly DependencyProperty LoadingTextProperty =
            DependencyProperty.Register("LoadingText", typeof(string), typeof(ModernLoadingIndicator),
                new PropertyMetadata("Loading AI Engine...", OnLoadingTextChanged));

        public static readonly DependencyProperty LoadingSubTextProperty =
            DependencyProperty.Register("LoadingSubText", typeof(string), typeof(ModernLoadingIndicator),
                new PropertyMetadata("Preparing your AI experience...", OnLoadingSubTextChanged));

        public static readonly DependencyProperty LoadingUrlProperty =
            DependencyProperty.Register("LoadingUrl", typeof(string), typeof(ModernLoadingIndicator),
                new PropertyMetadata("https://chatgpt.com", OnLoadingUrlChanged));

        public static readonly DependencyProperty IsLoadingProperty =
            DependencyProperty.Register("IsLoading", typeof(bool), typeof(ModernLoadingIndicator),
                new PropertyMetadata(false, OnIsLoadingChanged));

        private Storyboard? _currentAnimation;

        public LoadingAnimationType LoadingType
        {
            get => (LoadingAnimationType)GetValue(LoadingTypeProperty);
            set => SetValue(LoadingTypeProperty, value);
        }

        public string LoadingText
        {
            get => (string)GetValue(LoadingTextProperty);
            set => SetValue(LoadingTextProperty, value);
        }

        public string LoadingSubText
        {
            get => (string)GetValue(LoadingSubTextProperty);
            set => SetValue(LoadingSubTextProperty, value);
        }

        public string LoadingUrl
        {
            get => (string)GetValue(LoadingUrlProperty);
            set => SetValue(LoadingUrlProperty, value);
        }

        public bool IsLoading
        {
            get => (bool)GetValue(IsLoadingProperty);
            set => SetValue(IsLoadingProperty, value);
        }

        public ModernLoadingIndicator()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            UpdateLoadingAnimation();
        }

        private static void OnLoadingTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ModernLoadingIndicator indicator)
            {
                indicator.UpdateLoadingAnimation();
            }
        }

        private static void OnLoadingTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // Property change is handled by binding
        }

        private static void OnLoadingSubTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // Property change is handled by binding
        }

        private static void OnLoadingUrlChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // Property change is handled by binding
        }

        private static void OnIsLoadingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ModernLoadingIndicator indicator)
            {
                if ((bool)e.NewValue)
                {
                    indicator.StartLoading();
                }
                else
                {
                    indicator.StopLoading();
                }
            }
        }

        private void UpdateLoadingAnimation()
        {
            if (!IsLoaded) return;

            // Hide all containers
            SpinnerContainer.Visibility = Visibility.Collapsed;
            PulseContainer.Visibility = Visibility.Collapsed;
            DotsContainer.Visibility = Visibility.Collapsed;
            ProgressContainer.Visibility = Visibility.Collapsed;
            SkeletonContainer.Visibility = Visibility.Collapsed;

            // Stop current animation
            _currentAnimation?.Stop();

            // Show and start appropriate animation
            switch (LoadingType)
            {
                case LoadingAnimationType.Spinner:
                    SpinnerContainer.Visibility = Visibility.Visible;
                    _currentAnimation = (Storyboard)Resources["SpinAnimation"];
                    break;

                case LoadingAnimationType.Pulse:
                    PulseContainer.Visibility = Visibility.Visible;
                    _currentAnimation = (Storyboard)Resources["PulseAnimation"];
                    break;

                case LoadingAnimationType.Dots:
                    DotsContainer.Visibility = Visibility.Visible;
                    _currentAnimation = (Storyboard)Resources["DotsAnimation"];
                    break;

                case LoadingAnimationType.ProgressBar:
                    ProgressContainer.Visibility = Visibility.Visible;
                    _currentAnimation = (Storyboard)Resources["ProgressAnimation"];
                    break;

                case LoadingAnimationType.Skeleton:
                    SkeletonContainer.Visibility = Visibility.Visible;
                    // Skeleton doesn't need continuous animation
                    break;
            }

            if (IsLoading && _currentAnimation != null)
            {
                _currentAnimation.Begin();
            }
        }

        public void StartLoading()
        {
            IsLoading = true;
            Visibility = Visibility.Visible;

            // Set icon to loading state
            UpdateIconForState(IconState.Loading);

            // Start entrance animation
            var fadeIn = (Storyboard)Resources["FadeInAnimation"];
            var slideIn = (Storyboard)Resources["SlideInAnimation"];

            fadeIn.Begin(this);
            slideIn.Begin(this);

            // Start customized icon animations
            UpdateIconAnimation();

            // Start loading animation
            if (_currentAnimation != null)
            {
                _currentAnimation.Begin();
            }
        }

        public void StopLoading()
        {
            IsLoading = false;

            // Stop animations
            _currentAnimation?.Stop();

            // Stop icon animations
            var iconFloat = (Storyboard)Resources["IconFloatAnimation"];
            var iconGlow = (Storyboard)Resources["IconGlowAnimation"];
            iconFloat?.Stop();
            iconGlow?.Stop();

            // Fade out
            var fadeOut = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            fadeOut.Completed += (s, e) =>
            {
                Visibility = Visibility.Collapsed;
            };

            BeginAnimation(OpacityProperty, fadeOut);
        }

        public void SetEngineInfo(string engineName, string engineUrl, string? customMessage = null)
        {
            LoadingText = $"Loading {engineName}...";
            LoadingSubText = customMessage ?? "Preparing your AI experience...";
            LoadingUrl = engineUrl;
        }

        public void SetProgress(double progress, string? statusMessage = null)
        {
            if (LoadingType == LoadingAnimationType.ProgressBar)
            {
                // Update progress bar (simplified implementation)
                if (statusMessage != null)
                {
                    LoadingSubText = statusMessage;
                }
            }
        }

        public void ShowError(string errorMessage)
        {
            LoadingText = "Connection Error";
            LoadingSubText = errorMessage;
            LoadingType = LoadingAnimationType.Pulse;
            
            // Change color to indicate error
            if (PulseEllipse != null)
            {
                PulseEllipse.Fill = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(255, 107, 107));
            }
        }

        public void ShowSuccess(string successMessage)
        {
            LoadingText = "Connected Successfully";
            LoadingSubText = successMessage;

            // Change icon to success state
            UpdateIconForState(IconState.Success);

            // Show success briefly then hide
            Task.Delay(1500).ContinueWith(_ =>
            {
                Dispatcher.Invoke(() => StopLoading());
            });
        }

        public void UpdateIconForState(IconState state)
        {
            if (LoadingIcon == null) return;

            var iconBorder = LoadingIcon as Border;
            if (iconBorder == null) return;

            switch (state)
            {
                case IconState.Loading:
                    // Use Aurora Gradient for loading state
                    iconBorder.Background = (Brush)FindResource("AuroraGradientBrush");
                    break;
                case IconState.Success:
                    // Create success gradient
                    var successGradient = new LinearGradientBrush();
                    successGradient.GradientStops.Add(new GradientStop(Color.FromRgb(76, 175, 80), 0.0));
                    successGradient.GradientStops.Add(new GradientStop(Color.FromRgb(139, 195, 74), 0.5));
                    successGradient.GradientStops.Add(new GradientStop(Color.FromRgb(76, 175, 80), 1.0));
                    iconBorder.Background = successGradient;
                    break;
                case IconState.Error:
                    // Create error gradient
                    var errorGradient = new LinearGradientBrush();
                    errorGradient.GradientStops.Add(new GradientStop(Color.FromRgb(244, 67, 54), 0.0));
                    errorGradient.GradientStops.Add(new GradientStop(Color.FromRgb(255, 87, 34), 0.5));
                    errorGradient.GradientStops.Add(new GradientStop(Color.FromRgb(244, 67, 54), 1.0));
                    iconBorder.Background = errorGradient;
                    break;
            }
        }

        private void UpdateIconAnimation()
        {
            // Customize icon animation based on loading type
            var iconFloat = (Storyboard)Resources["IconFloatAnimation"];
            var iconGlow = (Storyboard)Resources["IconGlowAnimation"];

            switch (LoadingType)
            {
                case LoadingAnimationType.Spinner:
                case LoadingAnimationType.Pulse:
                    // More active floating for dynamic animations
                    iconFloat?.Begin();
                    iconGlow?.Begin();
                    break;
                case LoadingAnimationType.ProgressBar:
                case LoadingAnimationType.Skeleton:
                    // Subtle glow only for static animations
                    iconGlow?.Begin();
                    break;
                case LoadingAnimationType.Dots:
                    // Sync with dots animation
                    iconFloat?.Begin();
                    break;
            }
        }
    }

    /// <summary>
    /// Types of loading animations available
    /// </summary>
    public enum LoadingAnimationType
    {
        Spinner,
        Pulse,
        Dots,
        ProgressBar,
        Skeleton
    }

    /// <summary>
    /// States for the loading icon
    /// </summary>
    public enum IconState
    {
        Loading,
        Success,
        Error
    }
}
