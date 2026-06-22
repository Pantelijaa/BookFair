using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class HelpPage : Page
    {
        private readonly ITooltipHelpService _tooltipHelpService;

        private static readonly (string Title, string Body)[] _topics =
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

        public HelpPage()
        {
            InitializeComponent();
            _tooltipHelpService = App.ServiceProvider.GetRequiredService<ITooltipHelpService>();
            UpdateTooltipUI();

            // Selektuj prvu temu automatski
            lstTopics.SelectedIndex = 0;
        }

        private void lstTopics_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstTopics.SelectedItem is ListBoxItem item &&
                item.Tag is string tagStr &&
                int.TryParse(tagStr, out int idx) &&
                idx >= 0 && idx < _topics.Length)
            {
                txtHelpTitle.Text = _topics[idx].Title;
                txtHelpBody.Text = _topics[idx].Body;
            }
        }

        private void UpdateTooltipUI()
        {
            if (_tooltipHelpService.IsEnabled)
            {
                txtTooltipStatus.Text = "Status: Uključena — oznake ❓ se prikazuju pored kontrola.";
                btnToggleTooltips.Content = "Isključi tooltipe";
            }
            else
            {
                txtTooltipStatus.Text = "Status: Isključena — oznake ❓ su skrivene.";
                btnToggleTooltips.Content = "Uključi tooltipe";
            }
        }

        private void btnToggleTooltips_Click(object sender, RoutedEventArgs e)
        {
            _tooltipHelpService.Toggle();
            UpdateTooltipUI();
        }

        private void btnGoToTutorials_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new TutorialListPage());
        }

        private void btnRunWizard_Click(object sender, RoutedEventArgs e)
        {
            // Pronađi parent Window i pokreni wizard
            if (Window.GetWindow(this) is CommunityHub.Ui.Views.Citizen.HomeWindow hw)
            {
                hw.ShowOnboardingWizardPublic();
            }
        }
    }
}
