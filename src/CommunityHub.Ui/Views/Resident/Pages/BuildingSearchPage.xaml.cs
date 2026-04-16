using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CommunityHub.Ui.Views.Resident.Pages
{
    public partial class BuildingSearchPage : Page
    {
        private readonly IBuildingService _buildingService;
        private readonly IBuildingMembershipService _buildingMembershipService;
        private readonly long _userId;

        public BuildingSearchPage()
        {
            InitializeComponent();

            HomeWindow parentWindow = System.Windows.Application.Current.Windows
                .OfType<HomeWindow>().FirstOrDefault()
                ?? throw new InvalidOperationException("HomeWindow nije otvoren.");

            _userId = parentWindow._userId;
            _buildingService = App.ServiceProvider.GetRequiredService<IBuildingService>();
            _buildingMembershipService = App.ServiceProvider.GetRequiredService<IBuildingMembershipService>();

            // Inicijalno ucitaj sve zgrade bez filtera
            PrikaziZgrade(null, null, null, null);
        }

        private void BtnPretrazi_Click(object sender, RoutedEventArgs e)
        {
            string? adresa = string.IsNullOrWhiteSpace(TxtAdresa.Text) ? null : TxtAdresa.Text.Trim();
            string? naselje = string.IsNullOrWhiteSpace(TxtNaselje.Text) ? null : TxtNaselje.Text.Trim();
            string? grad = string.IsNullOrWhiteSpace(TxtGrad.Text) ? null : TxtGrad.Text.Trim();
            string? drzava = string.IsNullOrWhiteSpace(TxtDrzava.Text) ? null : TxtDrzava.Text.Trim();

            PrikaziZgrade(adresa, naselje, grad, drzava);
        }

        private void PrikaziZgrade(string? adresa, string? naselje, string? grad, string? drzava)
        {
            try
            {
                List<BuildingDto> zgrade = _buildingService.GetAll(adresa, naselje, grad, drzava);

                ListaZgrada.ItemsSource = zgrade;

                bool nemaRezultata = zgrade.Count == 0;
                TxtNemaRezultata.Visibility = nemaRezultata ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju zgrada: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnPodneziZahtev_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is BuildingDto zgrada)
            {
                Windows.SubmitRequestWindow prozor = new Windows.SubmitRequestWindow(
                    _userId, zgrada.Id, zgrada, _buildingMembershipService);

                bool? rezultat = prozor.ShowDialog();

                // Ako je zahtev uspesno podnet, osvezi listu (opciono)
                if (rezultat == true)
                {
                    MessageBox.Show("Zahtev je uspešno podnet!", "Uspeh",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
    
}
}
