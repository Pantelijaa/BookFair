using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    /// <summary>
    /// ViewModel za video plejer tutorijala.
    /// Drži prezentaciono stanje (naslov, breadcrumb, titlovi, play/pause label).
    /// Direktan rad sa MediaElement, DispatcherTimer i progressFill ostaje u
    /// code-behind-u jer zahteva referencu na konkretne WPF kontrole.
    /// </summary>
    public class TutorialPlayerViewModel : ViewModelBase
    {
        // ── Statički podaci tutorijala ───────────────────────────────────────

        public static readonly (string Title, string FileName, string Breadcrumb)[] Tutorials =
        {
            ("Tutorijal 1: Pridruživanje kvartu",    "tutorial1.mp4", " / Tutorijal 1"),
            ("Tutorijal 2: Događaji i volontiranje", "tutorial2.mp4", " / Tutorijal 2"),
            ("Tutorijal 3: Donacije i budžet",       "tutorial3.mp4", " / Tutorijal 3"),
        };

        public int TutorialId { get; }

        // ── Prezentaciono stanje ─────────────────────────────────────────────

        private string _title = string.Empty;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private string _breadcrumbCurrent = string.Empty;
        public string BreadcrumbCurrent
        {
            get => _breadcrumbCurrent;
            set => SetProperty(ref _breadcrumbCurrent, value);
        }

        private string _timeText = "0:00 / 0:00";
        public string TimeText
        {
            get => _timeText;
            set => SetProperty(ref _timeText, value);
        }

        private string _playPauseLabel = "▶  Pusti";
        public string PlayPauseLabel
        {
            get => _playPauseLabel;
            set => SetProperty(ref _playPauseLabel, value);
        }

        private string _captionsLabel = "CC  Titlovi: Uključeni";
        public string CaptionsLabel
        {
            get => _captionsLabel;
            set => SetProperty(ref _captionsLabel, value);
        }

        private bool _captionsVisible = true;
        public bool CaptionsVisible
        {
            get => _captionsVisible;
            set => SetProperty(ref _captionsVisible, value);
        }

        private bool _controlsEnabled = false;
        public bool ControlsEnabled
        {
            get => _controlsEnabled;
            set => SetProperty(ref _controlsEnabled, value);
        }

        private string _videoStatusText = "Učitavanje videa...";
        public string VideoStatusText
        {
            get => _videoStatusText;
            set => SetProperty(ref _videoStatusText, value);
        }

        private string _videoSubtitleText = "Glasovna naracija + titlovi uvek dostupni";
        public string VideoSubtitleText
        {
            get => _videoSubtitleText;
            set => SetProperty(ref _videoSubtitleText, value);
        }

        private bool _placeholderVisible = true;
        public bool PlaceholderVisible
        {
            get => _placeholderVisible;
            set => SetProperty(ref _placeholderVisible, value);
        }

        private string _playIcon = "▶";
        public string PlayIcon
        {
            get => _playIcon;
            set => SetProperty(ref _playIcon, value);
        }

        // ── Navigacioni događaji (code-behind → NavigationService) ───────────

        public event Action? BackToListRequested;
        public event Action? GoToHelpRequested;
        public event Action? GoToTutorialsRequested;

        public System.Windows.Input.ICommand BackToListCommand { get; }
        public System.Windows.Input.ICommand GoToHelpCommand { get; }
        public System.Windows.Input.ICommand GoToTutorialsCommand { get; }

        // ── Constructor ──────────────────────────────────────────────────────

        public TutorialPlayerViewModel(int tutorialId)
        {
            TutorialId = tutorialId;

            BackToListCommand = new RelayCommand(_ => BackToListRequested?.Invoke());
            GoToHelpCommand = new RelayCommand(_ => GoToHelpRequested?.Invoke());
            GoToTutorialsCommand = new RelayCommand(_ => GoToTutorialsRequested?.Invoke());

            InitFromTutorialId();
        }

        private void InitFromTutorialId()
        {
            int idx = Math.Clamp(TutorialId - 1, 0, Tutorials.Length - 1);
            Title = Tutorials[idx].Title;
            BreadcrumbCurrent = Tutorials[idx].Breadcrumb;
        }

        // ── Metode koje poziva code-behind ───────────────────────────────────

        public string GetVideoFileName()
        {
            int idx = Math.Clamp(TutorialId - 1, 0, Tutorials.Length - 1);
            return Tutorials[idx].FileName;
        }

        public void OnVideoNotFound(string fileName)
        {
            PlayIcon = "⚠";
            VideoStatusText = $"Video fajl '{fileName}' nije pronađen.";
            VideoSubtitleText = "Postavi fajl u folder Videos/ pored aplikacije.";
            ControlsEnabled = false;
            PlaceholderVisible = true;
        }

        public void OnVideoLoaded(string totalTime)
        {
            PlaceholderVisible = false;
            ControlsEnabled = true;
            PlayPauseLabel = "⏸  Pauza";
            TimeText = $"0:00 / {totalTime}";
        }

        public void OnVideoEnded()
        {
            PlayPauseLabel = "▶  Pusti ponovo";
            TimeText = "0:00 / " + TimeText.Split('/').LastOrDefault()?.Trim();
        }

        public void OnVideoFailed(string errorMessage)
        {
            PlayIcon = "⚠";
            VideoStatusText = "Greška pri učitavanju videa.";
            VideoSubtitleText = errorMessage;
            ControlsEnabled = false;
        }

        public void OnPlayingChanged(bool isPlaying)
        {
            PlayPauseLabel = isPlaying ? "⏸  Pauza" : "▶  Pusti";
        }

        public void OnTimeUpdated(string currentTime, string totalTime)
        {
            TimeText = $"{currentTime} / {totalTime}";
        }

        public void ToggleCaptions()
        {
            CaptionsVisible = !CaptionsVisible;
            CaptionsLabel = CaptionsVisible ? "CC  Titlovi: Uključeni" : "CC  Titlovi: Isključeni";
        }
    }
}
