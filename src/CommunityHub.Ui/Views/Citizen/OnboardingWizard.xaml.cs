using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media;

namespace CommunityHub.Ui.Views.Citizen
{
    /// <summary>
    /// Vodič kroz aplikaciju u 5 koraka - prikazuje se automatski pri prvom
    /// pokretanju (Ekran 24 wireframe-a) i može se ponovo otvoriti preko
    /// dugmeta "Pomoć" u glavnom meniju.
    /// </summary>
    public partial class OnboardingWizard : Window
    {
        private record Step(string Title, string Description, string Icon);

        private readonly List<Step> _steps = new()
        {
            new Step(
                "Vaša stranica kvarta",
                "Na stranici \"Pretraga kvartova\" možete pregledati sve kvartove, vidite njihov opis, ulice, lokaciju i slike. Odaberite kvart sa liste i podnesite zahtev za pristup.",
                "🏘"),
            new Step(
                "Događaji u kvartu",
                "Na stranici \"Događaji\" možete vidite sve događaje vašeg kvarta, organizovati novi događaj (npr. čišćenje parka) i prijaviti se kao volonter.",
                "📅"),
            new Step(
                "Evidencija poverenja",
                "Na stranici \"Evidencija poverenja\" pratite koliko ste događaja organizovali i na koliko ste volontirali. Ovo određuje vaš nivo poverenja u kvartu.",
                "⭐"),
            new Step(
                "Sastanci i glasanje",
                "Na stranici \"Sastanci\" možete vidite predložene termine sastanaka kvarta i glasati za datum koji vama najviše odgovara.",
                "🗳"),
            new Step(
                "Donacije i gradski objekti",
                "Na stranici \"Donacije\" možete uplatiti donaciju za vaš kvart i pratiti potrošnju budžeta. Na stranici \"Gradski objekti\" glasate za objekte koje bi vaš kvart voleo da poseti.",
                "🏛")
        };

        private int _currentStep = 0;

        /// <summary>
        /// True ako je korisnik kliknuo "Preskoči vodič" ili završio sve korake -
        /// signal pozivajućem kodu da upiše flag i ne prikazuje wizard ponovo.
        /// </summary>
        public bool Completed { get; private set; }

        public OnboardingWizard()
        {
            InitializeComponent();
            ShowStep(0);
        }

        private void ShowStep(int index)
        {
            _currentStep = index;
            var step = _steps[index];

            txtStepCounter.Text = $"Korak {index + 1} od {_steps.Count}";
            txtTitle.Text = step.Title;
            txtDescription.Text = step.Description;
            txtIcon.Text = step.Icon;

            UpdateDots(index);

            btnBackStep.IsEnabled = index > 0;
            btnNextStep.Content = index == _steps.Count - 1 ? "Završi ✓" : "Sledeće ▶";
        }

        private void UpdateDots(int activeIndex)
        {
            var dots = new[] { dot1, dot2, dot3, dot4, dot5 };
            for (int i = 0; i < dots.Length; i++)
            {
                dots[i].Fill = i == activeIndex
                    ? new SolidColorBrush(Color.FromRgb(0x1A, 0x23, 0x7E))   // aktivan korak
                    : (i < activeIndex
                        ? new SolidColorBrush(Color.FromRgb(0x90, 0xA4, 0xAE)) // odrađen korak
                        : new SolidColorBrush(Color.FromRgb(0xCF, 0xD8, 0xDC))); // budući korak
            }
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentStep < _steps.Count - 1)
            {
                ShowStep(_currentStep + 1);
            }
            else
            {
                // Završen poslednji korak
                Completed = true;
                Close();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentStep > 0)
                ShowStep(_currentStep - 1);
        }

        private void SkipButton_Click(object sender, RoutedEventArgs e)
        {
            Completed = true;
            Close();
        }

        // ── Praćenje da li je vodič već prikazan korisniku ─────────────────────

        private static string FlagFilePath =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "CommunityHub", "wizard_seen.flag");

        public static bool HasBeenShown()
        {
            try
            {
                return File.Exists(FlagFilePath);
            }
            catch
            {
                return false;
            }
        }

        public static void MarkAsShown()
        {
            try
            {
                var dir = Path.GetDirectoryName(FlagFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                File.WriteAllText(FlagFilePath, DateTime.Now.ToString("o"));
            }
            catch
            {
                // Ignoriši - ako ne može da se upiše flag, wizard će se
                // jednostavno prikazati ponovo pri sledećem pokretanju.
            }
        }
    }
}
