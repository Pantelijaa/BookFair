using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;

namespace CommunityHub.Ui.Views.Servicer;

public partial class ServiceRegistrationWindow : Window
{
    private readonly long _serviceProviderId;
    private readonly ICountryService _countryService;
    private readonly IServiceService _serviceService;
    private readonly ObservableCollection<string> _priceDisplayItems;
    private readonly ObservableCollection<string> _imageDisplayItems;
    private readonly List<PriceDto> _prices;
    private readonly List<string> _imagePaths;
    private readonly List<CountryDto> _countries;

    public ServiceRegistrationWindow(long serviceProviderId)
    {
        InitializeComponent();
        _serviceProviderId = serviceProviderId;
        _countryService = App.ServiceProvider.GetRequiredService<ICountryService>();
        _serviceService = App.ServiceProvider.GetRequiredService<IServiceService>();
        _priceDisplayItems = new ObservableCollection<string>();
        _imageDisplayItems = new ObservableCollection<string>();
        _prices = new List<PriceDto>();
        _imagePaths = new List<string>();
        _countries = _countryService.GetAllWithCities();

        PricesListBox.ItemsSource = _priceDisplayItems;
        ImagesListBox.ItemsSource = _imageDisplayItems;
    }


    private void AddPriceButton_Click(object sender, RoutedEventArgs e)
    {
        ValidationTextBlock.Visibility = Visibility.Collapsed;

        if (!TryReadPrice(out PriceDto? price, out string errorMessage))
        {
            ShowValidation(errorMessage);
            return;
        }

        _prices.Add(price!);
        _priceDisplayItems.Add(price!.DisplayText);
        ClearPriceInputs();
    }

    private void SelectImagesButton_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new()
        {
            Multiselect = true,
            Filter = "Image files (*.png;*.jpeg;*.jpg;*.gif;*.bmp)|*.png;*.jpeg;*.jpg;*.gif;*.bmp",
            Title = "Izbor slika"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        foreach (string fileName in dialog.FileNames)
        {
            if (_imagePaths.Contains(fileName))
            {
                continue;
            }

            _imagePaths.Add(fileName);
            _imageDisplayItems.Add(fileName);
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        ValidationTextBlock.Visibility = Visibility.Collapsed;

        if (!TryBuildServiceDto(out RegisterServiceDto? dto, out string errorMessage))
        {
            ShowValidation(errorMessage);
            return;
        }

        _serviceService.Register(dto!, _serviceProviderId);
        MessageBox.Show("Usluga je uspešno sačuvana.", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
        DialogResult = true;
    }

    private bool TryReadPrice(out PriceDto? price, out string errorMessage)
    {
        price = null;
        errorMessage = string.Empty;

        if (!decimal.TryParse(AmountTextBox.Text.Trim(), out decimal amount) || amount <= 0)
        {
            errorMessage = "Cena mora biti broj veći od 0.";
            return false;
        }

        if (!ValidFromDatePicker.SelectedDate.HasValue || !ValidToDatePicker.SelectedDate.HasValue)
        {
            errorMessage = "Potrebno je uneti oba datuma za cenu.";
            return false;
        }

        DateOnly validFrom = DateOnly.FromDateTime(ValidFromDatePicker.SelectedDate.Value);
        DateOnly validTo = DateOnly.FromDateTime(ValidToDatePicker.SelectedDate.Value);

        if (validFrom > validTo)
        {
            errorMessage = "Početni datum ne sme biti posle krajnjeg datuma.";
            return false;
        }

        price = new PriceDto
        {
            Amount = amount,
            ValidFrom = validFrom,
            ValidTo = validTo,
            DisplayText = $"{amount:0.##} RSD | {validFrom:dd.MM.yyyy.} - {validTo:dd.MM.yyyy.}"
        };
        return true;
    }

    private bool TryBuildServiceDto(out RegisterServiceDto? dto, out string errorMessage)
    {
        dto = null;
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
        {
            errorMessage = "Naziv i opis usluge su obavezni.";
            return false;
        }

        ComboBoxItem? paymentTypeItem = PaymentTypeComboBox.SelectedItem as ComboBoxItem;
        if (paymentTypeItem == null)
        {
            errorMessage = "Potrebno je izabrati tip naplaćivanja.";
            return false;
        }

        string countryName = CountryTextBox.Text.Trim();
        string cityName = CityTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(countryName) || string.IsNullOrWhiteSpace(cityName))
        {
            errorMessage = "Potrebno je uneti grad i državu.";
            return false;
        }

        CountryDto? selectedCountry = _countries.FirstOrDefault(country =>
            string.Equals(country.Name, countryName, StringComparison.OrdinalIgnoreCase));

        CityDto? selectedCity = selectedCountry?.Cities?.FirstOrDefault(city =>
            string.Equals(city.Name, cityName, StringComparison.OrdinalIgnoreCase));

        if (selectedCity == null)
        {
            errorMessage = "Uneti grad i država nisu pronađeni u sistemu.";
            return false;
        }

        if (_prices.Count == 0)
        {
            errorMessage = "Potrebno je uneti bar jednu cenu.";
            return false;
        }

        dto = new RegisterServiceDto
        {
            Name = NameTextBox.Text.Trim(),
            Description = DescriptionTextBox.Text.Trim(),
            PaymentType = paymentTypeItem.Tag?.ToString() ?? string.Empty,
            CityId = selectedCity.Id,
            Prices = _prices.ToList(),
            ImagePaths = _imagePaths.ToList()
        };

        return true;
    }

    private void ClearPriceInputs()
    {
        AmountTextBox.Clear();
        ValidFromDatePicker.SelectedDate = null;
        ValidToDatePicker.SelectedDate = null;
    }

    private void ShowValidation(string message)
    {
        ValidationTextBlock.Text = message;
        ValidationTextBlock.Visibility = Visibility.Visible;
    }

    private void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        HomeWindow homeWindow = new(_serviceProviderId);
        homeWindow.Show();
        Close();
    }

    private void ForumsButton_Click(object sender, RoutedEventArgs e)
    {
        ForumListWindow forumListWindow = new(_serviceProviderId);
        forumListWindow.Show();
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
