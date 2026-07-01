using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.Views.Manager.Controls
{
    public partial class ToastControl : UserControl
    {
        public event EventHandler? Dismissed;

        private DispatcherTimerWrapper? _countdown;

        public ToastControl(string message, double durationSeconds, ToastKind kind)
        {
            InitializeComponent();

            MessageTextBlock.Text = message;
            ApplyKindColors(kind);

            Loaded += (_, _) => Begin(durationSeconds);
        }

        private void ApplyKindColors(ToastKind kind)
        {
            string brushKey = kind switch
            {
                ToastKind.Error => "DangerBrush",
                ToastKind.Warning => "WarningBrush",
                ToastKind.Success => "SuccessBrush",
                ToastKind.Info => "InfoBrush",
                _ => "DangerBrush"
            };

            var brush = (System.Windows.Media.Brush)FindResource(brushKey);
            KindDot.Fill = brush;
            ProgressBarFill.Background = brush;
        }

        private void Begin(double durationSeconds)
        {
            var fadeIn = (Storyboard)FindResource("FadeInStoryboard");
            fadeIn.Begin(this);

            RootBorder.SizeChanged += RootBorder_SizeChanged;

            _countdown = new DispatcherTimerWrapper(TimeSpan.FromSeconds(durationSeconds), Dismiss);
            _countdown.Start();
        }

        private void RootBorder_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            RootBorder.SizeChanged -= RootBorder_SizeChanged;

            double trackWidth = ((FrameworkElement)ProgressBarFill.Parent).ActualWidth;
            if (trackWidth <= 0) return;

            var anim = new DoubleAnimation
            {
                From = trackWidth,
                To = 0,
                Duration = _countdown?.Remaining ?? TimeSpan.FromSeconds(3),
                FillBehavior = FillBehavior.HoldEnd
            };
            ProgressBarFill.BeginAnimation(WidthProperty, anim);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Dismiss();
        }

        public void Dismiss()
        {
            _countdown?.Stop();

            var fadeOut = (Storyboard)FindResource("FadeOutStoryboard");
            fadeOut.Completed += (_, _) => Dismissed?.Invoke(this, EventArgs.Empty);
            Dispatcher.Invoke(() => fadeOut.Begin(this));
        }
    }

    internal class DispatcherTimerWrapper
    {
        private readonly System.Windows.Threading.DispatcherTimer _timer;
        private readonly Action _onElapsed;
        public TimeSpan Remaining { get; }

        public DispatcherTimerWrapper(TimeSpan duration, Action onElapsed)
        {
            Remaining = duration;
            _onElapsed = onElapsed;
            _timer = new System.Windows.Threading.DispatcherTimer { Interval = duration };
            _timer.Tick += (_, _) =>
            {
                _timer.Stop();
                _onElapsed();
            };
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();
    }
}
