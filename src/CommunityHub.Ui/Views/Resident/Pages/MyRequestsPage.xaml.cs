using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Resident.Pages;

public partial class MyRequestsPage : Page, INotifyPropertyChanged
{
    private readonly IBuildingAccessRequestService _accessRequestService;
    private readonly long _userId;


    private ObservableCollection<BuildingAccessRequestDto> _requests = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    public MyRequestsPage()
    {
        InitializeComponent();
        _userId = GetUserIdFromParentWindow();
        _accessRequestService = App.ServiceProvider.GetRequiredService<IBuildingAccessRequestService>();
        LoadRequests();
    }

    private static long GetUserIdFromParentWindow()
    {
        HomeWindow parent = System.Windows.Application.Current.Windows
            .OfType<HomeWindow>().FirstOrDefault()
            ?? throw new InvalidOperationException("HomeWindow nije otvoren.");
        return parent._userId;
    }

    private void LoadRequests()
    {
        try
        {
            var requests = _accessRequestService.GetRequestsForResident(_userId);
            _requests = new ObservableCollection<BuildingAccessRequestDto>(requests);
            BindRequestsToViewSource();
            UpdateEmptyPlaceholder();
        }
        catch (Exception ex)
        {
            ShowError($"Greška pri učitavanju zahteva: {ex.Message}");
        }
    }


    private void BindRequestsToViewSource()
    {
        if (this.Resources["RequestsViewSource"] is CollectionViewSource cvs)
            cvs.Source = _requests;
    }

    private void UpdateEmptyPlaceholder()
        => NoRequestsText.Visibility = _requests.Count == 0
            ? Visibility.Visible : Visibility.Collapsed;

    private void FilterRequests(object sender, FilterEventArgs e)
    {
        if (e.Item is not BuildingAccessRequestDto request) return;
        string filterTag = GetSelectedStatusTag();
        e.Accepted = string.IsNullOrEmpty(filterTag)
                     || request.Status.Equals(filterTag, StringComparison.OrdinalIgnoreCase);
    }

    private string GetSelectedStatusTag()
        => (StatusFilterComboBox?.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? string.Empty;

    private void StatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        => RefreshView();

    private void RefreshView()
    {
        if (this.Resources["RequestsViewSource"] is CollectionViewSource cvs)
            cvs.View?.Refresh();
    }

    private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (this.Resources["RequestsViewSource"] is not CollectionViewSource cvs
            || cvs.View == null) return;

        string selected = (SortComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString()
                          ?? "Najnoviji prvo";
        ListSortDirection direction = selected == "Najnoviji prvo"
            ? ListSortDirection.Descending : ListSortDirection.Ascending;

        cvs.View.SortDescriptions.Clear();
        cvs.View.SortDescriptions.Add(new SortDescription("CreatedAt", direction));
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        // Apply current filters and sorting to the view
        RefreshView();
    }

    // "Novi zahtev" – navigates to BuildingSearchPage
    private void NewRequestButton_Click(object sender, RoutedEventArgs e)
    {
        var homeWindow = System.Windows.Application.Current.Windows
            .OfType<HomeWindow>().FirstOrDefault();
        homeWindow?.navframe.Navigate(
            new Uri("/Views/Resident/Pages/BuildingSearchPage.xaml", UriKind.Relative));
    }


    private void CancelRequestButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not BuildingAccessRequestDto request) return;
        if (!UserConfirmedCancellation(request)) return;
        ExecuteCancellation(request);
    }

    private static bool UserConfirmedCancellation(BuildingAccessRequestDto request)
    {
        MessageBoxResult answer = MessageBox.Show(
            $"Otkazati zahtev za zgradu {request.Street} {request.StreetNumber}?",
            "Potvrda otkazivanja", MessageBoxButton.YesNo, MessageBoxImage.Question);
        return answer == MessageBoxResult.Yes;
    }

    private void ExecuteCancellation(BuildingAccessRequestDto request)
    {
        try
        {
            _accessRequestService.CancelRequest(request.Id);
            _requests.Remove(request);
            UpdateEmptyPlaceholder();
        }
        catch (Exception ex)
        {
            ShowError($"Greška pri otkazivanju: {ex.Message}");
        }
    }
    private static void ShowError(string message)
        => MessageBox.Show(message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
}