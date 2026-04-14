using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for AddDistrictPage.xaml
    /// </summary>
    public partial class AddDistrictPage : Page, INotifyPropertyChanged
    {
        private static readonly Regex _numberOnly = new Regex("^[0-9]+");
        private readonly ICountryService _countryService;
        private readonly IDistrictService _districtService;
        private readonly long _coordinatorId;

        private ObservableCollection<CountryDto> _countries;

        private bool isDistrictNameValid = false;

        private ObservableCollection<CityDto> _cities;
        public ObservableCollection<CityDto> Cities
        {
            get => _cities;
            set { _cities = value; OnPropertyChanged(nameof(Cities)); }
        }
        private CityDto _selectedCity;
        public CityDto SelectedCity
        {
            get => _selectedCity;
            set { _selectedCity = value; OnPropertyChanged(nameof(SelectedCity)); }
        }

        private CountryDto _selectedCountry;
        public CountryDto SelectedCountry
        {
            get => _selectedCountry;
            set { _selectedCountry = value; OnPropertyChanged(nameof(SelectedCountry)); }
        }

        public ObservableCollection<CountryDto> Countries
        {
            get => _countries;
            set
            {
                _countries = value;
                OnPropertyChanged(nameof(Countries));
            }
        }

        private List<string> _selectedImages = new List<string>(); 

        public AddDistrictPage(long coordinatorId)
        {
            InitializeComponent();
            _coordinatorId = coordinatorId;
            _countryService = App.ServiceProvider.GetRequiredService<ICountryService>();
            _districtService = App.ServiceProvider.GetRequiredService<IDistrictService>();
            Countries = new ObservableCollection<CountryDto>(_countryService.GetAllWithCities());
            this.DataContext = this;
            AddStreetPanel();
        }

        virtual protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void CountryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!CityComboBox.IsEnabled)
                CityComboBox.IsEnabled = true;
            Cities = new ObservableCollection<CityDto>(SelectedCountry.Cities ?? new List<CityDto>());
            UpdateRegisterButtonState();
        }

        private void CityComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateRegisterButtonState();
        }

        private void SelectMultipleImagesButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image files (*.png;*.jpeg;*.jpg;*.gif;*.bmp)|*.png;*.jpeg;*.jpg;*.gif;*.bmp",
                Title = "Select Images"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                List<BitmapImage> images = new List<BitmapImage>();
                _selectedImages.Clear();
                foreach (string filepath in openFileDialog.FileNames)
                {
                    try
                    {
                        BitmapImage bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(filepath);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        images.Add(bitmap);

                        string relativePath = System.IO.Path.GetRelativePath(AppDomain.CurrentDomain.BaseDirectory, filepath);
                        _selectedImages.Add(relativePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading image: {ex.Message}");
                    }
                }
                ImageGalleryItemsControl.ItemsSource = images;
                ImageGalleryBorder.Visibility = Visibility.Visible;
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string districtName = DistrictNameTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();
            CityDto city = _selectedCity;
            var dto = new RegisterDistrictDto
            {
                Name = districtName,
                Description = description,
                CityId = city.Id,
                CityName = city.Name,
                Streets = GetStreetsFromInput(),
                ImagePaths = _selectedImages,
                Budget = 0
            };
            long coordinatorId = _coordinatorId;
            _districtService.Register(dto, coordinatorId);
        }

        private List<StreetDto> GetStreetsFromInput()
        {
            var streets = new List<StreetDto>();
            for (int i = 0; i < StreetsPanel.Children.Count - 1; i++)
            {
                var child = StreetsPanel.Children[i];
                if (child is StackPanel panel && panel.Children.Count >= 6)
                {
                    var streetNameBox = panel.Children[1] as TextBox;
                    var startNumberBox = panel.Children[3] as TextBox;
                    var endNumberBox = panel.Children[5] as TextBox;
                    if (!string.IsNullOrWhiteSpace(streetNameBox?.Text) &&
                        !string.IsNullOrWhiteSpace(startNumberBox?.Text) &&
                        !string.IsNullOrWhiteSpace(endNumberBox?.Text))
                    {
                        streets.Add(new StreetDto { Name = streetNameBox.Text.Trim(), StartNumber = int.Parse(startNumberBox.Text.Trim()), EndNumber = int.Parse(endNumberBox.Text.Trim())});
                    }
                }
            }
            return streets;
        }

        private void DistrictNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DistrictNameTextBox.Text.ToString().IsWhiteSpace())
            {
                districtNameError.Visibility = Visibility.Visible;
                isDistrictNameValid = false;
            }
            else
            {
                districtNameError.Visibility = Visibility.Hidden;
                isDistrictNameValid = true;
            }
            UpdateRegisterButtonState();
        }

        /// <summary>
        /// Add a new street input panel
        /// </summary>
        private void AddStreetPanel()
        {
            var streetPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };

            var streetNameLabel = new TextBlock { Text = "Street Name: ", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 5, 0) };
            var streetNameTextBox = new TextBox { Width = 150, Margin = new Thickness(0, 0, 10, 0) };
            streetNameTextBox.TextChanged += StreetTextBox_TextChanged;

            var startNumberLabel = new TextBlock { Text = "Start #: ", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 5, 0) };
            var startNumberTextBox = new TextBox { Width = 50, Margin = new Thickness(0, 0, 10, 0) };
            startNumberTextBox.PreviewTextInput += NumberTextInput_PreviewTextInput;
            startNumberTextBox.PreviewKeyDown += NumberTextInput_PreviewKeyDown;
            DataObject.AddPastingHandler(startNumberTextBox, NumberTextInput_Pasting);
            startNumberTextBox.TextChanged += StreetTextBox_TextChanged;

            var endNumberLabel = new TextBlock { Text = "End #: ", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 5, 0) };
            var endNumberTextBox = new TextBox { Width = 50 };
            endNumberTextBox.PreviewTextInput += NumberTextInput_PreviewTextInput;
            endNumberTextBox.PreviewKeyDown += NumberTextInput_PreviewKeyDown;
            DataObject.AddPastingHandler(endNumberTextBox, NumberTextInput_Pasting);
            endNumberTextBox.TextChanged += StreetTextBox_TextChanged;

            streetPanel.Children.Add(streetNameLabel);
            streetPanel.Children.Add(streetNameTextBox);
            streetPanel.Children.Add(startNumberLabel);
            streetPanel.Children.Add(startNumberTextBox);
            streetPanel.Children.Add(endNumberLabel);
            streetPanel.Children.Add(endNumberTextBox);

            StreetsPanel.Children.Add(streetPanel);
        }

        /// <summary>
        /// Handle TextChanged for street input fields
        /// </summary>
        private void StreetTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (StreetsPanel == null || StreetsPanel.Children.Count == 0) return;

            // Check the last street panel
            var lastStreetPanel = StreetsPanel.Children[StreetsPanel.Children.Count - 1] as StackPanel;
            if (lastStreetPanel == null) return;

            // Get the three textboxes from the last panel
            var lastStreetNameTextBox = lastStreetPanel.Children[1] as TextBox;
            var lastStartNumberTextBox = lastStreetPanel.Children[3] as TextBox;
            var lastEndNumberTextBox = lastStreetPanel.Children[5] as TextBox;

            // Check if all three fields in the last panel are filled
            bool lastPanelFilled = !string.IsNullOrWhiteSpace(lastStreetNameTextBox?.Text) &&
                                   !string.IsNullOrWhiteSpace(lastStartNumberTextBox?.Text) &&
                                   !string.IsNullOrWhiteSpace(lastEndNumberTextBox?.Text);

            // If all fields are filled and this is the last panel, add a new one
            if (lastPanelFilled && sender == lastEndNumberTextBox)
            {
                AddStreetPanel();
            }

            // Check non-last panels for removal (if all fields are empty)
            for (int i = 0; i < StreetsPanel.Children.Count - 1; i++)
            {
                var panel = StreetsPanel.Children[i] as StackPanel;
                if (panel == null) continue;

                var streetNameBox = panel.Children[1] as TextBox;
                var startNumberBox = panel.Children[3] as TextBox;
                var endNumberBox = panel.Children[5] as TextBox;

                bool allEmpty = string.IsNullOrWhiteSpace(streetNameBox?.Text) &&
                                string.IsNullOrWhiteSpace(startNumberBox?.Text) &&
                                string.IsNullOrWhiteSpace(endNumberBox?.Text);

                if (allEmpty)
                {
                    StreetsPanel.Children.RemoveAt(i);
                    i--;
                }
            }

            UpdateRegisterButtonState();
        }

        /// <summary>
        /// Prevent non-numeric input into TextBox. Doesn't prevent pasting and spaces.
        /// </summary>
        private void NumberTextInput_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !_numberOnly.IsMatch(e.Text);
        }

        /// <summary>
        /// Prevent spaces from being entered into TextBox.
        /// </summary>
        private void NumberTextInput_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
                e.Handled = true;
        }

        /// <summary>
        /// Prevent pasting non-numeric content into TextBox.
        /// </summary>
        private void NumberTextInput_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(String)))
            {
                var text = (String)e.DataObject.GetData(typeof(String));
                if (!_numberOnly.IsMatch(text))
                {
                    e.CancelCommand();
                }
            }
        }

        private bool IsFormValid()
        {
            return isDistrictNameValid &&
                   !DescriptionTextBox.Text.ToString().IsWhiteSpace() &&
                   AreStreetsValid() &&
                   CountryComboBox.SelectedItem != null &&
                   CityComboBox.SelectedItem != null;
        }

        private bool AreStreetsValid()
        {
            for (int i = 0; i < StreetsPanel.Children.Count-1; i++)
            {
                var child = StreetsPanel.Children[i];
                if (child is StackPanel panel && panel.Children.Count >= 6)
                {
                    var streetNameBox = panel.Children[1] as TextBox;
                    var startNumberBox = panel.Children[3] as TextBox;
                    var endNumberBox = panel.Children[5] as TextBox;

                    if (string.IsNullOrWhiteSpace(streetNameBox?.Text) ||
                        string.IsNullOrWhiteSpace(startNumberBox?.Text) ||
                        string.IsNullOrWhiteSpace(endNumberBox?.Text))
                    {
                        return false;
                    }
                }
            }
            var finalChild = StreetsPanel.Children[StreetsPanel.Children.Count-1];
            if (finalChild is StackPanel finalPanel && finalPanel.Children.Count >= 6)
            {
                var streetNameBox = finalPanel.Children[1] as TextBox;
                var startNumberBox = finalPanel.Children[3] as TextBox;
                var endNumberBox = finalPanel.Children[5] as TextBox;
                if (string.IsNullOrWhiteSpace(streetNameBox?.Text) &&
                    string.IsNullOrWhiteSpace(startNumberBox?.Text) &&
                    string.IsNullOrWhiteSpace(endNumberBox?.Text))
                {
                    return true;
                }
            }
            return false;
        }

        private void UpdateRegisterButtonState()
        {
            RegisterButton.IsEnabled = IsFormValid();
        }
    }
}
