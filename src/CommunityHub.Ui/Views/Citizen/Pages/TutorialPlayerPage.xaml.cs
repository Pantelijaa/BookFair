using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class TutorialPlayerPage : Page
    {
        private readonly int _tutorialId;
        private bool _isPlaying = false;
        private bool _captionsOn = true;
        private bool _mediaLoaded = false;
        private readonly DispatcherTimer _progressTimer;

        private static readonly (string Title, string FileName, string Breadcrumb)[] _tutorials =
        {
            ("Tutorijal 1: Pridruživanje kvartu",    "tutorial1.mp4", " / Tutorijal 1"),
            ("Tutorijal 2: Događaji i volontiranje", "tutorial2.mp4", " / Tutorijal 2"),
            ("Tutorijal 3: Donacije i budžet",       "tutorial3.mp4", " / Tutorijal 3"),
        };

        public TutorialPlayerPage(int tutorialId)
        {
            InitializeComponent();
            _tutorialId = tutorialId;

            _progressTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            _progressTimer.Tick += ProgressTimer_Tick;

            Loaded += (_, _) => LoadTutorialVideo();
            Unloaded += (_, _) => StopAndCleanup();
        }

        // ── Učitavanje videa ─────────────────────────────────────────────────

        private void LoadTutorialVideo()
        {
            int idx = Math.Clamp(_tutorialId - 1, 0, _tutorials.Length - 1);
            var (title, fileName, breadcrumb) = _tutorials[idx];

            txtTitle.Text = title;
            txtBreadcrumbCurrent.Text = breadcrumb;
            txtTime.Text = "0:00 / 0:00";

            string? videoPath = ResolveVideoPath(fileName);

            if (videoPath == null)
            {
                pnlPlaceholder.Visibility = Visibility.Visible;
                txtPlayIcon.Text = "⚠";
                txtVideoStatus.Text = $"Video fajl '{fileName}' nije pronađen.";
                txtVideoSubtitle.Text = "Postavi fajl u folder Videos/ pored aplikacije.";
                btnPlayPause.IsEnabled = false;
                btnRewind.IsEnabled = false;
                btnForward.IsEnabled = false;
                return;
            }

            btnPlayPause.IsEnabled = true;
            btnRewind.IsEnabled = true;
            btnForward.IsEnabled = true;

            mediaPlayer.Source = new Uri(videoPath, UriKind.Absolute);
            mediaPlayer.Position = TimeSpan.Zero;
            mediaPlayer.Volume = 1.0;
        }

        /// <summary>
        /// Traži video fajl u nekoliko verovatnih lokacija (bin/Debug, source folder
        /// projekta) - ista logika kao kod slika kvartova.
        /// </summary>
        private static string? ResolveVideoPath(string fileName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var kandidati = new[]
            {
                Path.GetFullPath(Path.Combine(baseDir, "Videos", fileName)),
                Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "Videos", fileName)),
                Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "..", "Videos", fileName)),
            };

            return kandidati.FirstOrDefault(File.Exists);
        }

        private void mediaPlayer_MediaOpened(object sender, RoutedEventArgs e)
        {
            _mediaLoaded = true;
            pnlPlaceholder.Visibility = Visibility.Collapsed;

            if (mediaPlayer.NaturalDuration.HasTimeSpan)
                txtTime.Text = $"0:00 / {FormatTime(mediaPlayer.NaturalDuration.TimeSpan)}";

            // Auto-play kad se video učita
            mediaPlayer.Play();
            _isPlaying = true;
            btnPlayPause.Content = "⏸  Pauza";
            _progressTimer.Start();
        }

        private void mediaPlayer_MediaEnded(object sender, RoutedEventArgs e)
        {
            _progressTimer.Stop();
            _isPlaying = false;
            btnPlayPause.Content = "▶  Pusti ponovo";
            mediaPlayer.Position = TimeSpan.Zero;
            progressFill.Width = 0;
        }

        private void mediaPlayer_MediaFailed(object sender, ExceptionRoutedEventArgs e)
        {
            pnlPlaceholder.Visibility = Visibility.Visible;
            txtPlayIcon.Text = "⚠";
            txtVideoStatus.Text = "Greška pri učitavanju videa.";
            txtVideoSubtitle.Text = e.ErrorException?.Message ?? "Nepoznata greška";
            btnPlayPause.IsEnabled = false;
        }

        private void ProgressTimer_Tick(object? sender, EventArgs e)
        {
            if (!_mediaLoaded || !mediaPlayer.NaturalDuration.HasTimeSpan) return;

            var total = mediaPlayer.NaturalDuration.TimeSpan;
            var current = mediaPlayer.Position;

            txtTime.Text = $"{FormatTime(current)} / {FormatTime(total)}";

            double fraction = total.TotalSeconds > 0 ? current.TotalSeconds / total.TotalSeconds : 0;
            // Roditeljski Border za progress je fiksne širine preko Grid.Column="0" — koristimo
            // procentualnu transformaciju preko ActualWidth roditelja.
            if (progressFill.Parent is Border parentBorder)
                progressFill.Width = parentBorder.ActualWidth * fraction;
        }

        private static string FormatTime(TimeSpan t) => $"{(int)t.TotalMinutes}:{t.Seconds:D2}";

        // ── Kontrole plejera ─────────────────────────────────────────────────

        private void btnPlayPause_Click(object sender, RoutedEventArgs e)
        {
            if (!_mediaLoaded) return;

            _isPlaying = !_isPlaying;
            if (_isPlaying)
            {
                mediaPlayer.Play();
                btnPlayPause.Content = "⏸  Pauza";
                _progressTimer.Start();
            }
            else
            {
                mediaPlayer.Pause();
                btnPlayPause.Content = "▶  Pusti";
                _progressTimer.Stop();
            }
        }

        private void btnRewind_Click(object sender, RoutedEventArgs e)
        {
            if (!_mediaLoaded) return;
            var newPos = mediaPlayer.Position - TimeSpan.FromSeconds(10);
            mediaPlayer.Position = newPos < TimeSpan.Zero ? TimeSpan.Zero : newPos;
        }

        private void btnForward_Click(object sender, RoutedEventArgs e)
        {
            if (!_mediaLoaded) return;
            var newPos = mediaPlayer.Position + TimeSpan.FromSeconds(10);
            if (mediaPlayer.NaturalDuration.HasTimeSpan && newPos > mediaPlayer.NaturalDuration.TimeSpan)
                newPos = mediaPlayer.NaturalDuration.TimeSpan;
            mediaPlayer.Position = newPos;
        }

        private void btnCaptions_Click(object sender, RoutedEventArgs e)
        {
            _captionsOn = !_captionsOn;
            btnCaptions.Content = _captionsOn ? "CC  Titlovi: Uključeni" : "CC  Titlovi: Isključeni";
            pnlCaptions.Visibility = _captionsOn ? Visibility.Visible : Visibility.Collapsed;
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

        // ── Čišćenje ─────────────────────────────────────────────────────────

        private void StopAndCleanup()
        {
            _progressTimer.Stop();
            try
            {
                mediaPlayer.Stop();
                mediaPlayer.Close();
            }
            catch { /* MediaElement može baciti ako fajl nikad nije učitan */ }
        }

        // ── Navigacija ───────────────────────────────────────────────────────

        private void btnBackToList_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new TutorialListPage());
        }

        private void lnkHelp_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new HelpPage());
        }

        private void lnkTutorials_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new TutorialListPage());
        }
    }
}
