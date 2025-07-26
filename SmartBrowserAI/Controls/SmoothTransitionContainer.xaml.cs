using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Media;

namespace SmartBrowserAI.Controls
{
    /// <summary>
    /// Container for smooth transition animations between content changes
    /// </summary>
    public partial class SmoothTransitionContainer : UserControl
    {
        public static readonly DependencyProperty TransitionContentProperty =
            DependencyProperty.Register("TransitionContent", typeof(object), typeof(SmoothTransitionContainer),
                new PropertyMetadata(null, OnTransitionContentChanged));

        public static readonly DependencyProperty TransitionTypeProperty =
            DependencyProperty.Register("TransitionType", typeof(TransitionAnimationType), typeof(SmoothTransitionContainer),
                new PropertyMetadata(TransitionAnimationType.Fade));

        public static readonly DependencyProperty TransitionDurationProperty =
            DependencyProperty.Register("TransitionDuration", typeof(TimeSpan), typeof(SmoothTransitionContainer),
                new PropertyMetadata(TimeSpan.FromMilliseconds(500)));

        private bool _isTransitioning;
        private object? _pendingContent;

        public object TransitionContent
        {
            get => GetValue(TransitionContentProperty);
            set => SetValue(TransitionContentProperty, value);
        }

        public TransitionAnimationType TransitionType
        {
            get => (TransitionAnimationType)GetValue(TransitionTypeProperty);
            set => SetValue(TransitionTypeProperty, value);
        }

        public TimeSpan TransitionDuration
        {
            get => (TimeSpan)GetValue(TransitionDurationProperty);
            set => SetValue(TransitionDurationProperty, value);
        }

        public event EventHandler<TransitionEventArgs>? TransitionStarted;
        public event EventHandler<TransitionEventArgs>? TransitionCompleted;

        public SmoothTransitionContainer()
        {
            InitializeComponent();
        }

        private static void OnTransitionContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SmoothTransitionContainer container)
            {
                container.HandleContentChange(e.NewValue);
            }
        }

        private async void HandleContentChange(object newContent)
        {
            if (_isTransitioning)
            {
                _pendingContent = newContent;
                return;
            }

            if (ContentPresenter.Content == null)
            {
                // First time content - no transition needed
                ContentPresenter.Content = newContent;
                return;
            }

            await PerformTransitionAsync(newContent);
        }

        private async Task PerformTransitionAsync(object newContent)
        {
            _isTransitioning = true;

            try
            {
                // Fire transition started event
                TransitionStarted?.Invoke(this, new TransitionEventArgs
                {
                    TransitionType = TransitionType,
                    OldContent = ContentPresenter.Content,
                    NewContent = newContent
                });

                // Perform exit animation
                await PlayExitAnimationAsync();

                // Change content
                ContentPresenter.Content = newContent;

                // Perform enter animation
                await PlayEnterAnimationAsync();

                // Fire transition completed event
                TransitionCompleted?.Invoke(this, new TransitionEventArgs
                {
                    TransitionType = TransitionType,
                    OldContent = null,
                    NewContent = newContent
                });
            }
            finally
            {
                _isTransitioning = false;

                // Handle pending content if any
                if (_pendingContent != null)
                {
                    var pending = _pendingContent;
                    _pendingContent = null;
                    await PerformTransitionAsync(pending);
                }
            }
        }

        private async Task PlayExitAnimationAsync()
        {
            var storyboard = GetExitStoryboard();
            if (storyboard == null) return;

            var tcs = new TaskCompletionSource<bool>();
            storyboard.Completed += (s, e) => tcs.SetResult(true);
            storyboard.Begin(TransitionContainer);

            await tcs.Task;
        }

        private async Task PlayEnterAnimationAsync()
        {
            var storyboard = GetEnterStoryboard();
            if (storyboard == null) return;

            var tcs = new TaskCompletionSource<bool>();
            storyboard.Completed += (s, e) => tcs.SetResult(true);
            storyboard.Begin(TransitionContainer);

            await tcs.Task;
        }

        private Storyboard? GetExitStoryboard()
        {
            return TransitionType switch
            {
                TransitionAnimationType.Slide => (Storyboard)Resources["SlideOutLeft"],
                TransitionAnimationType.Fade => (Storyboard)Resources["FadeOut"],
                TransitionAnimationType.Scale => (Storyboard)Resources["ScaleOut"],
                TransitionAnimationType.Flip => (Storyboard)Resources["FlipOut"],
                TransitionAnimationType.Blur => (Storyboard)Resources["BlurOut"],
                _ => (Storyboard)Resources["FadeOut"]
            };
        }

        private Storyboard? GetEnterStoryboard()
        {
            return TransitionType switch
            {
                TransitionAnimationType.Slide => (Storyboard)Resources["SlideInRight"],
                TransitionAnimationType.Fade => (Storyboard)Resources["FadeIn"],
                TransitionAnimationType.Scale => (Storyboard)Resources["ScaleIn"],
                TransitionAnimationType.Flip => (Storyboard)Resources["FlipIn"],
                TransitionAnimationType.Blur => (Storyboard)Resources["BlurIn"],
                _ => (Storyboard)Resources["FadeIn"]
            };
        }

        public async Task TransitionToContentAsync(object content, TransitionAnimationType? transitionType = null)
        {
            if (transitionType.HasValue)
            {
                TransitionType = transitionType.Value;
            }

            TransitionContent = content;
        }

        public void SetTransitionOverlay(bool visible, double opacity = 0.3)
        {
            if (visible)
            {
                var fadeIn = new DoubleAnimation
                {
                    To = opacity,
                    Duration = TimeSpan.FromMilliseconds(200),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                TransitionOverlay.BeginAnimation(OpacityProperty, fadeIn);
            }
            else
            {
                var fadeOut = new DoubleAnimation
                {
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(200),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
                };
                TransitionOverlay.BeginAnimation(OpacityProperty, fadeOut);
            }
        }

        public void ResetTransforms()
        {
            var transformGroup = (TransformGroup)TransitionContainer.RenderTransform;
            var scaleTransform = (ScaleTransform)transformGroup.Children[0];
            var translateTransform = (TranslateTransform)transformGroup.Children[1];
            var rotateTransform = (RotateTransform)transformGroup.Children[2];

            scaleTransform.ScaleX = 1;
            scaleTransform.ScaleY = 1;
            translateTransform.X = 0;
            translateTransform.Y = 0;
            rotateTransform.Angle = 0;

            TransitionContainer.Opacity = 1;
            BlurEffect.Radius = 0;
        }
    }

    /// <summary>
    /// Types of transition animations
    /// </summary>
    public enum TransitionAnimationType
    {
        Fade,
        Slide,
        Scale,
        Flip,
        Blur
    }

    /// <summary>
    /// Event args for transition events
    /// </summary>
    public class TransitionEventArgs : EventArgs
    {
        public TransitionAnimationType TransitionType { get; set; }
        public object? OldContent { get; set; }
        public object? NewContent { get; set; }
    }
}
