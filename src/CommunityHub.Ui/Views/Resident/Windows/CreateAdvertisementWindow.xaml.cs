using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CommunityHub.Ui.Views.Resident.Windows
{
    /// <summary>
    /// Interaction logic for CreateAdvertisementWindow.xaml
    /// </summary>
    public partial class CreateAdvertisementWindow : Window
    {
        private readonly IAdvertisementService _service;
        private readonly ICurrentUserSession _session;
        private readonly long _buildingId;

        // Matching oglasi koji se prikazuju nakon kreiranja
        public List<AdvertisementDto> MatchingAds { get; private set; } = new();

        public CreateAdvertisementWindow(IAdvertisementService service, ICurrentUserSession session, long buildingId)
        {
            InitializeComponent();
            _service = service;
            _session = session;
            _buildingId = buildingId;
        }
        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                var dto = BuildDto();
                long newId = _service.Create(dto);
                MatchingAds = _service.GetMatchingForAd(newId);

                ShowMatchingAdsResult();
                DialogResult = true;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private CreateAdvertisementDto BuildDto() => new()
        {
            ResidentId = _session.UserId,
            BuildingId = _buildingId,
            Description = TxtDescription.Text.Trim(),
            StartDate = DateOnly.FromDateTime(DpStartDate.SelectedDate!.Value).ToString("yyyy-MM-dd"),
            EndDate = DateOnly.FromDateTime(DpEndDate.SelectedDate!.Value).ToString("yyyy-MM-dd"),
            Category = (CmbCategory.SelectedItem as string)!,
            Type = (CmbType.SelectedItem as string)!
        };

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(TxtDescription.Text))
            {
                MessageBox.Show("Unesite opis oglasa.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (DpStartDate.SelectedDate == null || DpEndDate.SelectedDate == null)
            {
                MessageBox.Show("Odaberite datume.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }
        private void ShowMatchingAdsResult()
        {
            string msg = MatchingAds.Count > 0
                ? $"Oglas je kreiran!\n\nPronadjeno {MatchingAds.Count} podudarnih oglasa u zgradi."
                : "Oglas je kreiran! Trenutno nema podudarnih oglasa.";

            MessageBox.Show(msg, "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;
    }
}

