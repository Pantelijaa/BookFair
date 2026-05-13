using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Resident.Pages;

public partial class BuildingSearchPage : Page
{
    private readonly IBuildingService _buildingService;
    private readonly IBuildingMembershipService _membershipService;
    private readonly long _userId;

    public  BuildingSearchPage()
    {
        InitializeComponent();
        _userId = GetUserIdFromParentWindow();
        _buildingService = App.ServiceProvider.GetRequiredService<IBuildingService>();
        _membershipService = App.ServiceProvider.GetRequiredService<IBuildingMembershipService>();
        LoadAllBuildings();
    }

    private static long GetUserIdFromParentWindow()
    {
        HomeWindow parent = System.Windows.Application.Current.Windows
            .OfType<HomeWindow>().FirstOrDefault()
            ?? throw new InvalidOperationException("HomeWindow nije otvoren.");
        return parent._userId;
    }

    private void LoadAllBuildings()
        => DisplayBuildings(null, null, null, null);


    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        string? address = ToNullIfEmpty(TxtAddress.Text);
        string? neighborhood = ToNullIfEmpty(TxtNeighborhood.Text);
        string? city = ToNullIfEmpty(TxtCity.Text);
        string? country = ToNullIfEmpty(TxtCountry.Text);
        DisplayBuildings(address, neighborhood, city, country);
    }

    private void DisplayBuildings(string? address, string? neighborhood,
                                  string? city, string? country)
    {
        try
        {
            List<BuildingDto> buildings = _buildingService.GetAll(address, neighborhood, city, country);
            BuildingList.ItemsSource = buildings;
            UpdateNoResultsVisibility(buildings.Count == 0);
        }
        catch (Exception ex)
        {
            ShowError($"Greška pri učitavanju zgrada: {ex.Message}");
        }
    }

    private void UpdateNoResultsVisibility(bool noResults)
        => NoResultsText.Visibility = noResults ? Visibility.Visible : Visibility.Collapsed;

    private void SubmitRequestButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not BuildingDto building) return;
        OpenSubmitRequestDialog(building);
    }

    private void OpenSubmitRequestDialog(BuildingDto building)
    {
        Windows.SubmitRequestWindow dialog = new(_userId, building.Id, building, _membershipService)
        {
            Owner = Window.GetWindow(this)
        };
        bool? result = dialog.ShowDialog();
        if (result == true)
            ShowInfo("Zahtev je uspešno podnet!");
    }

    private static string? ToNullIfEmpty(string text)
        => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static void ShowError(string message)
        => MessageBox.Show(message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);

    private static void ShowInfo(string message)
        => MessageBox.Show(message, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
}