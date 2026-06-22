using System.Windows.Input;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    public class HelpViewModel : ViewModelBase
    {
        private readonly ITooltipHelpService _tooltipHelpService;

        // ── Help topics ──────────────────────────────────────────────────────

        public static readonly (string Title, string Body)[] Topics =
        {
            (
                "Pridruživanje kvartu",
                "1. Idite na \"Pretraga kvartova\" u glavnoj navigaciji.\n" +
                "2. Unesite naziv kvarta, ulicu ili odaberite grad.\n" +
                "3. Kliknite na kvart u listi rezultata da vidite detalje.\n" +
                "4. Kliknite dugme \"Podnesi zahtev za pristup\".\n" +
                "5. Sistem automatski proverava da li vaša adresa pripada tom kvartu.\n" +
                "6. Pratite status zahteva na stranici \"Moji zahtevi\"."
            ),
            (
                "Organizacija događaja",
                "1. Idite na \"Događaji\" u navigaciji.\n" +
                "2. Kliknite dugme \"Novi događaj\".\n" +
                "3. Unesite naziv, opis, datum (koristite birač datuma), trajanje i minimalni broj volontera.\n" +
                "4. Dodajte potrebne stvari klikom na \"+\" dugme.\n" +
                "5. Kliknite \"Sačuvaj\" — događaj se kreira i vidljiv je svim članovima kvarta.\n\n" +
                "Napomena: Organizovani događaji povećavaju vaš nivo poverenja u kvartu."
            ),
            (
                "Volontiranje",
                "1. Na stranici \"Događaji\" pronađite događaj za koji se želite prijaviti.\n" +
                "2. Kliknite na događaj pa odaberite stavke koje ćete doneti.\n" +
                "3. Kliknite \"Prijavi se kao volonter\".\n" +
                "4. Na dan događaja koordinator potvrđuje vaše prisustvo.\n" +
                "5. Potvrđena volontiranja se beleže u \"Evidenciji poverenja\"."
            ),
            (
                "Glasanje za termin sastanka",
                "1. Idite na \"Sastanci\" u navigaciji.\n" +
                "2. Vidite listu predloženih sastanaka vašeg kvarta.\n" +
                "3. Kliknite na sastanak pa odaberite termine koji vam odgovaraju.\n" +
                "4. Kliknite \"Glasaj\" — vaš glas je zabeležen.\n" +
                "5. Koordinator zakazuje sastanak u terminu sa najviše glasova."
            ),
            (
                "Gradski objekti",
                "1. Idite na \"Gradski objekti\" u navigaciji.\n" +
                "2. Vidite listu gradskih objekata dostupnih za posetu.\n" +
                "3. Kliknite na objekat da vidite detalje i mesečnu statistiku poseta.\n" +
                "4. Glasajte za objekte koje biste voleli da vaš kvart poseti."
            ),
            (
                "Donacije i budžet",
                "1. Idite na \"Donacije\" u navigaciji.\n" +
                "2. Unesite iznos donacije i opcioni komentar.\n" +
                "3. Kliknite \"Uplati donaciju\" — iznos se dodaje budžetu kvarta.\n" +
                "4. U sekciji \"Budžet kvarta\" možete videti ukupni budžet i istoriju troškova.\n\n" +
                "Napomena: Donacije su anonimne prema ostalim članovima kvarta."
            ),
            (
                "PDF izveštaji",
                "1. Idite na \"Događaji\" i kliknite na završeni događaj.\n" +
                "2. Kliknite dugme \"Generiši PDF izveštaj\".\n" +
                "3. Odaberite period za koji želite izveštaj.\n" +
                "4. PDF se automatski generiše i otvara za štampanje ili čuvanje."
            ),
        };

        // ── Selected topic ───────────────────────────────────────────────────

        private int _selectedTopicIndex = 0;
        public int SelectedTopicIndex
        {
            get => _selectedTopicIndex;
            set
            {
                if (SetProperty(ref _selectedTopicIndex, value))
                {
                    OnPropertyChanged(nameof(SelectedTitle));
                    OnPropertyChanged(nameof(SelectedBody));
                }
            }
        }

        public string SelectedTitle =>
            _selectedTopicIndex >= 0 && _selectedTopicIndex < Topics.Length
                ? Topics[_selectedTopicIndex].Title
                : "Odaberite temu sa liste";

        public string SelectedBody =>
            _selectedTopicIndex >= 0 && _selectedTopicIndex < Topics.Length
                ? Topics[_selectedTopicIndex].Body
                : "Kliknite na neku od tema sa liste sa leve strane da vidite detaljno uputstvo.";

        // ── Tooltip pomoć ────────────────────────────────────────────────────

        private string _tooltipStatusText = string.Empty;
        public string TooltipStatusText
        {
            get => _tooltipStatusText;
            private set => SetProperty(ref _tooltipStatusText, value);
        }

        private string _tooltipToggleLabel = string.Empty;
        public string TooltipToggleLabel
        {
            get => _tooltipToggleLabel;
            private set => SetProperty(ref _tooltipToggleLabel, value);
        }

        // ── Commands ─────────────────────────────────────────────────────────

        public ICommand ToggleTooltipsCommand { get; }

        // NavigationService lives in the View, so navigation actions are
        // raised as events that the code-behind subscribes to.
        public event Action? GoToTutorialsRequested;
        public event Action? RunWizardRequested;

        public ICommand GoToTutorialsCommand { get; }
        public ICommand RunWizardCommand { get; }

        // ── Constructor ──────────────────────────────────────────────────────

        public HelpViewModel(ITooltipHelpService tooltipHelpService)
        {
            _tooltipHelpService = tooltipHelpService;
            _tooltipHelpService.Changed += (_, _) => RefreshTooltipState();

            ToggleTooltipsCommand = new RelayCommand(_ =>
            {
                _tooltipHelpService.Toggle();
                // RefreshTooltipState is called via Changed event
            });

            GoToTutorialsCommand = new RelayCommand(_ => GoToTutorialsRequested?.Invoke());
            RunWizardCommand = new RelayCommand(_ => RunWizardRequested?.Invoke());

            RefreshTooltipState();
        }

        private void RefreshTooltipState()
        {
            if (_tooltipHelpService.IsEnabled)
            {
                TooltipStatusText = "Status: Uključena — oznake ❓ se prikazuju pored kontrola.";
                TooltipToggleLabel = "Isključi tooltipe";
            }
            else
            {
                TooltipStatusText = "Status: Isključena — oznake ❓ su skrivene.";
                TooltipToggleLabel = "Uključi tooltipe";
            }
        }
    }
}
