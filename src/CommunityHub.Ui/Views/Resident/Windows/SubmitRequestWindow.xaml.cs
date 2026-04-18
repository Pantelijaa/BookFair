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
        BuildingDto building,
        IBuildingMembershipService membershipService)
    {
        InitializeComponent();
        _userId = userId;
        _buildingId = buildingId;
        _membershipService = membershipService;
        _accessRequestService = App.ServiceProvider.GetRequiredService<IBuildingAccessRequestService>();
        DisplayBuildingInfo(building);
    }

    private void DisplayBuildingInfo(BuildingDto building)
    {
        BuildingAddressText.Text = $"{building.Street} {building.StreetNumber}";
        BuildingLocationText.Text = $"{building.NeighborhoodName} — {building.CityName}, {building.CountryName}";
        BuildingDetailsText.Text = $"Spratova: {building.NumberOfFloors}  |  Stanova: {building.TotalApartments}";
    }

    private void ApartmentNumberTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        ResetValidationMessages();
        ConfirmButton.IsEnabled = false;

        if (!TryParseApartmentNumber(out int apartmentNumber)) return;

        CheckApartmentOccupancy(apartmentNumber);
        ConfirmButton.IsEnabled = true;
    }

    private void ResetValidationMessages()
    {
        OccupiedWarningPanel.Visibility = Visibility.Collapsed;
        ValidationErrorText.Visibility = Visibility.Collapsed;
    }

    private bool TryParseApartmentNumber(out int apartmentNumber)
    {
        apartmentNumber = 0;
        string input = ApartmentNumberTextBox.Text.Trim();
        bool valid = !string.IsNullOrEmpty(input)
                       && int.TryParse(input, out apartmentNumber)
                       && apartmentNumber > 0;

        if (!valid && !string.IsNullOrEmpty(input))
            ShowValidationError("Unesite validan broj stana (pozitivan ceo broj).");

        if (!valid) apartmentNumber = 0;
        return valid;
    }

    private void CheckApartmentOccupancy(int apartmentNumber)
    {
        try
        {
            bool occupied = _membershipService.IsApartmentOccupied(_buildingId, apartmentNumber);
            if (occupied)
                OccupiedWarningPanel.Visibility = Visibility.Visible;
        }
        catch { /* Nastavljamo bez upozorenja ako provjera ne uspije */ }
    }

    private void ShowValidationError(string message)
    {
        ValidationErrorText.Text = message;
        ValidationErrorText.Visibility = Visibility.Visible;
    }


    private void ConfirmButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryParseApartmentNumber(out int apartmentNumber)) return;
        SubmitRequest(apartmentNumber);
    }

    private void SubmitRequest(int apartmentNumber)
    {
        try
        {
            _accessRequestService.CreateRequest(_userId, _buildingId, apartmentNumber);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri podnošenju zahteva: {ex.Message}",
                "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}