using System.Windows;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Resident.Windows;

public partial class SubmitRequestWindow : Window
{
    private readonly long _userId;
    private readonly long _buildingId;
    private readonly IBuildingAccessRequestService _accessRequestService;
    private readonly IBuildingMembershipService _membershipService;

    public SubmitRequestWindow(
        long userId,
        long buildingId,
        BuildingDto zgrada,
        IBuildingMembershipService membershipService)
    {
        InitializeComponent();

        _userId = userId;
        _buildingId = buildingId;
        _membershipService = membershipService;
        _accessRequestService = App.ServiceProvider.GetRequiredService<IBuildingAccessRequestService>();

        PrikaziInfoOZgradi(zgrada);
    }

    private void PrikaziInfoOZgradi(BuildingDto zgrada)
    {
        TxtAdresaZgrade.Text = $"{zgrada.Street} {zgrada.StreetNumber}";
        TxtLokacijaZgrade.Text = $"{zgrada.NeighborhoodName} — {zgrada.CityName}, {zgrada.CountryName}";
        TxtDetaljiZgrade.Text = $"Spratova: {zgrada.NumberOfFloors}  |  Stanova: {zgrada.TotalApartments}";
    }

    private void TxtBrojStana_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {

        PanelUpozorenje.Visibility = Visibility.Collapsed;
        TxtGreska.Visibility = Visibility.Collapsed;
        BtnPotvrdi.IsEnabled = false;

        string unos = TxtBrojStana.Text.Trim();

        if (string.IsNullOrEmpty(unos))
            return;

        if (!int.TryParse(unos, out int brojStana) || brojStana <= 0)
        {
            TxtGreska.Text = "Unesite validan broj stana (pozitivan ceo broj).";
            TxtGreska.Visibility = Visibility.Visible;
            return;
        }

        try
        {
            bool zauzet = _membershipService.IsApartmentOccupied(_buildingId, brojStana);
            if (zauzet)
            {
                PanelUpozorenje.Visibility = Visibility.Visible;
            }
        }
        catch
        {

        }


        BtnPotvrdi.IsEnabled = true;
    }

    private void BtnPotvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(TxtBrojStana.Text.Trim(), out int brojStana) || brojStana <= 0)
        {
            MessageBox.Show("Unesite validan broj stana.", "Nevalidan unos",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            _accessRequestService.CreateRequest(_userId, _buildingId, brojStana);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri podnošenju zahteva: {ex.Message}",
                "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnOtkazi_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}