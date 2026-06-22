using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using CommunityHub.Ui.ViewModels.Citizen;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class TutorialPlayerPage : Page
    {
        private readonly TutorialPlayerViewModel _vm;

        // Media state stays here — requires direct WPF control references
        private bool _isPlaying = false;
        private bool _mediaLoaded = false;
        private readonly DispatcherTimer _progressTimer;

        public TutorialPlayerPage(int tutorialId)
        {
            InitializeComponent();

            _vm = new TutorialPlayerViewModel(tutorialId);
            DataContext = _vm;

            _vm.BackToListRequested += () => NavigationService?.Navigate(new TutorialListPage());
            _vm.GoToHelpRequested += () => NavigationService?.Navigate(new HelpPage());
            _vm.GoToTutorialsRequested += () => NavigationService?.Navigate(new TutorialListPage());

            _progressTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            _progressTimer.Tick += ProgressTimer_Tick;

            Loaded += (_, _) => LoadTutorialVideo();
            Unloaded += (_, _) => StopAndCleanup();
        }

        // ── Ucitavanje videa ─────────────────────────────────────────────────

        private void LoadTutorialVideo()
        {
            string fileName = _vm.GetVideoFileName();
            string? videoPath = ResolveVideoPath(fileName);

            if (videoPath == null)
            {
                _vm.OnVideoNotFound(fileName);
                return;
            }

            mediaPlayer.Source = new Uri(videoPath, UriKind.Absolute);
            mediaPlayer.Position = TimeSpan.Zero;
            mediaPlayer.Volume = 1.0;

            // ← OVO JE KLJUČNO: LoadedBehavior=Manual ne pokreće učitavanje
            // dok ne pozovemo Play() ili Pause() eksplicitno.
            // MediaOpened event se okida tek NAKON ovog poziva.
            mediaPlayer.Play();
            // Odmah pauziramo jer ne želimo da video krene bez korisnika
            // (MediaOpened handler će ga ponovo pustiti)
            // ALI: ne pauziramo ovde jer MediaOpened vec poziva Play()
        }

        private static string? ResolveVideoPath(string fileName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var candidates = new[]
            {
        Path.GetFullPath(Path.Combine(baseDir, "Videos", fileName)),
        Path.GetFullPath(Path.Combine(baseDir, "..", "Videos", fileName)),
        Path.GetFullPath(Path.Combine(baseDir, "..", "..", "Videos", fileName)),
        Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "Videos", fileName)),
        Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "Videos", fileName)),
        Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "..", "Videos", fileName)),
    };
            return candidates.FirstOrDefault(File.Exists);
        }

        // ── MediaElement event handlers (moraju ostati u code-behind) ────────

        private void mediaPlayer_MediaOpened(object sender, RoutedEventArgs e)
        {
            _mediaLoaded = true;
            string total = mediaPlayer.NaturalDuration.HasTimeSpan
                ? FormatTime(mediaPlayer.NaturalDuration.TimeSpan)
                : "0:00";

            _vm.OnVideoLoaded(total);

            mediaPlayer.Play();
            _isPlaying = true;
            _progressTimer.Start();
        }

        private void mediaPlayer_MediaEnded(object sender, RoutedEventArgs e)
        {
            _progressTimer.Stop();
            _isPlaying = false;
            _vm.OnVideoEnded();
            mediaPlayer.Position = TimeSpan.Zero;
            progressFill.Width = 0;
        }

        private void mediaPlayer_MediaFailed(object sender, ExceptionRoutedEventArgs e)
        {
            _vm.OnVideoFailed(e.ErrorException?.Message ?? "Nepoznata greska");
        }

        private void ProgressTimer_Tick(object? sender, EventArgs e)
        {
            if (!_mediaLoaded || !mediaPlayer.NaturalDuration.HasTimeSpan) return;

            var total = mediaPlayer.NaturalDuration.TimeSpan;
            var current = mediaPlayer.Position;

            _vm.OnTimeUpdated(FormatTime(current), FormatTime(total));

            double fraction = total.TotalSeconds > 0
                ? current.TotalSeconds / total.TotalSeconds : 0;

            if (progressFill.Parent is Border parentBorder)
                progressFill.Width = parentBorder.ActualWidth * fraction;
        }

        private static string FormatTime(TimeSpan t) =>
            $"{(int)t.TotalMinutes}:{t.Seconds:D2}";

        // ── Kontrole plejera ─────────────────────────────────────────────────

        private void btnPlayPause_Click(object sender, RoutedEventArgs e)
        {
            if (!_mediaLoaded) return;
            _isPlaying = !_isPlaying;
            if (_isPlaying) { mediaPlayer.Play(); _progressTimer.Start(); }
            else { mediaPlayer.Pause(); _progressTimer.Stop(); }
            _vm.OnPlayingChanged(_isPlaying);
        }

        private void btnRewind_Click(object sender, RoutedEventArgs e)
        {
            if (!_mediaLoaded) return;
            var pos = mediaPlayer.Position - TimeSpan.FromSeconds(10);
            mediaPlayer.Position = pos < TimeSpan.Zero ? TimeSpan.Zero : pos;
        }

        private void btnForward_Click(object sender, RoutedEventArgs e)
        {
            if (!_mediaLoaded) return;
            var pos = mediaPlayer.Position + TimeSpan.FromSeconds(10);
            if (mediaPlayer.NaturalDuration.HasTimeSpan && pos > mediaPlayer.NaturalDuration.TimeSpan)
                pos = mediaPlayer.NaturalDuration.TimeSpan;
            mediaPlayer.Position = pos;
        }

        private void btnCaptions_Click(object sender, RoutedEventArgs e)
        {
            _vm.ToggleCaptions();
        }

        private void btnFullscreen_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is { } window)
            {
                if (window.WindowState != WindowState.Maximized)
                {
                    window.WindowStyle = WindowStyle.None;
                    window.WindowState = WindowState.Maximized;
                }
                else
                {
                    window.WindowStyle = WindowStyle.SingleBorderWindow;
                    window.WindowState = WindowState.Normal;
                }
            }
        }

        // ── Ciscenje ─────────────────────────────────────────────────────────

        private void StopAndCleanup()
        {
            _progressTimer.Stop();
            try { mediaPlayer.Stop(); mediaPlayer.Close(); }
            catch { /* MediaElement moze baciti ako fajl nikad nije ucitan */ }
        }
    }
}
