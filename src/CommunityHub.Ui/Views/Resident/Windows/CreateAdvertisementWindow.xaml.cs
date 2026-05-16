using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using System;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Resident.Windows
{
    // Spec 2.3: Kreiranje oglasa na oglasnoj tabli.
    // Nakon kreiranja, sistem automatski pretražuje podudarajuće oglase i prikazuje ih stanaru.
    public partial class CreateAdvertisementWindow : Window
    {
        private readonly IAdvertisementService _advertisementService;
        private readonly ICurrentUserSession _session;
        private readonly long _buildingId;

        public CreateAdvertisementWindow(IAdvertisementService advertisementService,
            ICurrentUserSession session, long buildingId)
        {
            InitializeComponent();
            _advertisementService = advertisementService;
            _session = session;
            _buildingId = buildingId;

            CmbType.SelectedIndex = 0;
            CmbCategory.SelectedIndex = 0;
            DpStartDate.SelectedDate = DateTime.Today;
            DpEndDate.SelectedDate = DateTime.Today.AddDays(7);
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsFormValid())
                return;

            try
            {
                var dto = BuildCreateDto();
                long newAdId = _advertisementService.Create(dto);

                // Spec 2.3: Sistem automatski pretražuje podudarajuće oglase
                var matchingAds = _advertisementService.GetMatchingForAd(newAdId);
                ShowCreationResult(matchingAds.Count);

                DialogResult = true;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;

        private bool IsFormValid()
        {
            if (string.IsNullOrWhiteSpace(TxtDescription.Text))
            {
                MessageBox.Show("Unesite opis oglasa.", "Validacija",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (DpStartDate.SelectedDate == null || DpEndDate.SelectedDate == null)
            {
                MessageBox.Show("Odaberite datume oglasa.", "Validacija",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (DpEndDate.SelectedDate < DpStartDate.SelectedDate)
            {
                MessageBox.Show("Krajnji datum mora biti nakon početnog.", "Validacija",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private CreateAdvertisementDto BuildCreateDto()
        {
            string typeTag = ((ComboBoxItem)CmbType.SelectedItem).Tag?.ToString() ?? "Offering";
            string categoryTag = ((ComboBoxItem)CmbCategory.SelectedItem).Tag?.ToString() ?? "Other";

            return new CreateAdvertisementDto
            {
                ResidentId = _session.UserId,
                BuildingId = _buildingId,
                Description = TxtDescription.Text.Trim(),
                StartDate = DateOnly.FromDateTime(DpStartDate.SelectedDate!.Value).ToString("yyyy-MM-dd"),
                EndDate = DateOnly.FromDateTime(DpEndDate.SelectedDate!.Value).ToString("yyyy-MM-dd"),
                Category = categoryTag,
                Type = typeTag
            };
        }

        private void ShowCreationResult(int matchCount)
        {
            string message = matchCount > 0
                ? $"Oglas je kreiran!\n\nPronadjeno {matchCount} podudarnih oglasa u ovoj zgradi. " +
                  $"Možete zakazati pomoć klikom na '📅 Zakaži pomoć'."
                : "Oglas je kreiran!\nTrenutno nema podudarnih oglasa u ovoj zgradi.";

            MessageBox.Show(message, "Oglas kreiran", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}