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

    private ObservableCollection<BuildingAccessRequestDto> _zahtevi;
    public ObservableCollection<BuildingAccessRequestDto> Zahtevi
    {
        get => _zahtevi;
        set
        {
            _zahtevi = value;
            OnPropertyChanged(nameof(Zahtevi));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public MyRequestsPage()
    {
        InitializeComponent();

        HomeWindow parentWindow = System.Windows.Application.Current.Windows
            .OfType<HomeWindow>().FirstOrDefault()
            ?? throw new InvalidOperationException("HomeWindow nije otvoren.");

        _userId = parentWindow._userId;
        _accessRequestService = App.ServiceProvider.GetRequiredService<IBuildingAccessRequestService>();

        UcitajZahteve();
    }

    private void UcitajZahteve()
    {
        try
        {
            List<BuildingAccessRequestDto> zahtevi = _accessRequestService.GetRequestsForResident(_userId);
            Zahtevi = new ObservableCollection<BuildingAccessRequestDto>(zahtevi);

            // Povezi sa CollectionViewSource
            if (this.Resources["ZahteviViewSource"] is CollectionViewSource cvs)
            {
                cvs.Source = Zahtevi;
            }

            TxtNemaZahteva.Visibility = Zahtevi.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri učitavanju zahteva: {ex.Message}",
                "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // Filter — poziva CollectionViewSource.Filter event
    private void FilterZahteva(object sender, FilterEventArgs e)
    {
        if (e.Item is not BuildingAccessRequestDto zahtev)
            return;

        if (FilterComboBox?.SelectedItem is not ComboBoxItem selected)
        {
            e.Accepted = true;
            return;
        }

        string filterStr = selected.Content?.ToString() ?? "Sve";
        e.Accepted = filterStr == "Sve"
                     || zahtev.Status.Equals(filterStr, StringComparison.OrdinalIgnoreCase);
    }

    private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (this.Resources["ZahteviViewSource"] is CollectionViewSource cvs)
            cvs.View?.Refresh();
    }

    private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (this.Resources["ZahteviViewSource"] is CollectionViewSource cvs && cvs.View != null)
        {
            string sortStr = (SortComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString()
                             ?? "Najnoviji prvo";

            cvs.View.SortDescriptions.Clear();
            cvs.View.SortDescriptions.Add(new SortDescription("CreatedAt",
                sortStr == "Najnoviji prvo"
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending));
        }
    }

    private void BtnOtkazi_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not BuildingAccessRequestDto zahtev)
            return;

        MessageBoxResult potvrda = MessageBox.Show(
            $"Da li sigurno želite da otkažete zahtev za zgradu na adresi {zahtev.Street} {zahtev.StreetNumber}?",
            "Potvrda otkazivanja",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (potvrda != MessageBoxResult.Yes)
            return;

        try
        {
            _accessRequestService.CancelRequest(zahtev.Id);

            // Uklanjamo iz kolekcije (UI se osvezi automatski jer je ObservableCollection)
            Zahtevi.Remove(zahtev);
            TxtNemaZahteva.Visibility = Zahtevi.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri otkazivanju zahteva: {ex.Message}",
                "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
