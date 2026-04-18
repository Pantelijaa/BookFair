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

        AddPrice(price!);
        ClearPriceInputs();
    }

    private void SelectImagesButton_Click(object sender, RoutedEventArgs e)
    {
        string[] selectedFiles = SelectImagePaths();
        AddSelectedImages(selectedFiles);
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

        if (!TryReadAmount(out decimal amount, out errorMessage))
        {
            return false;
        }

        if (!TryReadPriceDates(out DateOnly validFrom, out DateOnly validTo, out errorMessage))
        {
            return false;
        }

        price = CreatePriceDto(amount, validFrom, validTo);
        return true;
    }

    private bool TryBuildServiceDto(out RegisterServiceDto? dto, out string errorMessage)
    {
        dto = null;
        errorMessage = string.Empty;

        if (!TryReadBasicServiceData(out string name, out string description, out errorMessage))
        {
            return false;
        }

        if (!TryReadPaymentType(out string paymentType, out errorMessage))
        {
            return false;
        }

        if (!TryReadCityId(out long cityId, out errorMessage))
        {
            return false;
        }

        if (!HasAtLeastOnePrice(out errorMessage))
        {
            return false;
        }

        dto = CreateServiceDto(name, description, paymentType, cityId);
        return true;
    }

    private void AddPrice(PriceDto price)
    {
        _prices.Add(price);
        _priceDisplayItems.Add(price.DisplayText);
    }

    private string[] SelectImagePaths()
    {
        OpenFileDialog dialog = new()
        {
            Multiselect = true,
            Filter = "Image files (*.png;*.jpeg;*.jpg;*.gif;*.bmp)|*.png;*.jpeg;*.jpg;*.gif;*.bmp",
            Title = "Izbor slika"
        };

        return dialog.ShowDialog() == true ? dialog.FileNames : Array.Empty<string>();
    }

    private void AddSelectedImages(IEnumerable<string> filePaths)
    {
        foreach (string filePath in filePaths)
        {
            if (_imagePaths.Contains(filePath))
            {
                continue;
            }

            _imagePaths.Add(filePath);
            _imageDisplayItems.Add(filePath);
        }
    }

    private bool TryReadAmount(out decimal amount, out string errorMessage)
    {
        errorMessage = string.Empty;
        bool isValidAmount = decimal.TryParse(AmountTextBox.Text.Trim(), out amount);

        if (!isValidAmount || amount <= 0)
        {
            errorMessage = "Cena mora biti broj veći od 0.";
            return false;
        }

        return true;
    }

    private bool TryReadPriceDates(out DateOnly validFrom, out DateOnly validTo, out string errorMessage)
    {
        validFrom = default;
        validTo = default;
        errorMessage = string.Empty;

        if (!ValidFromDatePicker.SelectedDate.HasValue || !ValidToDatePicker.SelectedDate.HasValue)
        {
            errorMessage = "Potrebno je uneti oba datuma za cenu.";
            return false;
        }

        validFrom = DateOnly.FromDateTime(ValidFromDatePicker.SelectedDate.Value);
        validTo = DateOnly.FromDateTime(ValidToDatePicker.SelectedDate.Value);

        if (validFrom > validTo)
        {
            errorMessage = "Početni datum ne sme biti posle krajnjeg datuma.";
            return false;
        }

        return true;
    }

    private PriceDto CreatePriceDto(decimal amount, DateOnly validFrom, DateOnly validTo)
    {
        return new PriceDto
        {
            Amount = amount,
            ValidFrom = validFrom,
            ValidTo = validTo,
            DisplayText = $"{amount:0.##} RSD | {validFrom:dd.MM.yyyy.} - {validTo:dd.MM.yyyy.}"
        };
    }

    private bool TryReadBasicServiceData(out string name, out string description, out string errorMessage)
    {
        name = NameTextBox.Text.Trim();
        description = DescriptionTextBox.Text.Trim();
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
        {
            errorMessage = "Naziv i opis usluge su obavezni.";
            return false;
        }

        return true;
    }

    private bool TryReadPaymentType(out string paymentType, out string errorMessage)
    {
        paymentType = string.Empty;
        errorMessage = string.Empty;
        ComboBoxItem? selectedItem = PaymentTypeComboBox.SelectedItem as ComboBoxItem;

        if (selectedItem == null)
        {
            errorMessage = "Potrebno je izabrati tip naplaćivanja.";
            return false;
        }

        paymentType = selectedItem.Tag?.ToString() ?? string.Empty;
        return true;
    }

    private bool TryReadCityId(out long cityId, out string errorMessage)
    {
        cityId = 0;
        errorMessage = string.Empty;

        string countryName = CountryTextBox.Text.Trim();
        string cityName = CityTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(countryName) || string.IsNullOrWhiteSpace(cityName))
        {
            errorMessage = "Potrebno je uneti grad i državu.";
            return false;
        }

        CountryDto? country = FindCountry(countryName);
        CityDto? city = FindCity(country, cityName);
        if (city == null)
        {
            errorMessage = "Uneti grad i država nisu pronađeni u sistemu.";
            return false;
        }

        cityId = city.Id;
        return true;
    }

    private CountryDto? FindCountry(string countryName)
    {
        return _countries.FirstOrDefault(country =>
            string.Equals(country.Name, countryName, StringComparison.OrdinalIgnoreCase));
    }

    private CityDto? FindCity(CountryDto? country, string cityName)
    {
        return country?.Cities?.FirstOrDefault(city =>
            string.Equals(city.Name, cityName, StringComparison.OrdinalIgnoreCase));
    }

    private bool HasAtLeastOnePrice(out string errorMessage)
    {
        errorMessage = string.Empty;
        if (_prices.Count > 0)
        {
            return true;
        }

        errorMessage = "Potrebno je uneti bar jednu cenu.";
        return false;
    }

    private RegisterServiceDto CreateServiceDto(string name, string description, string paymentType, long cityId)
    {
        return new RegisterServiceDto
        {
            Name = name,
            Description = description,
            PaymentType = paymentType,
            CityId = cityId,
            Prices = _prices.ToList(),
            ImagePaths = _imagePaths.ToList()
        };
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
