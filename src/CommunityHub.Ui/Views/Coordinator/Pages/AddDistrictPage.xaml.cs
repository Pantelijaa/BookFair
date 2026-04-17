using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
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

        private const string ImageFilter = "Image files (*.png;*.jpeg;*.jpg;*.gif;*.bmp)|*.png;*.jpeg;*.jpg;*.gif;*.bmp";

        private void SelectMultipleImagesButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedFiles = ShowImageSelectionDialog();
            if (selectedFiles.Length == 0)
                return;

            var (images, paths) = LoadImages(selectedFiles);
            if (images.Count > 0)
            {
                _selectedImages.Clear();
                _selectedImages.AddRange(paths);
                ImageGalleryItemsControl.ItemsSource = images;
                ImageGalleryBorder.Visibility = Visibility.Visible;
            }
        }

        private string[] ShowImageSelectionDialog()
        {
            var openFileDialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = ImageFilter,
                Title = "Select Images"
            };

            return openFileDialog.ShowDialog() == true ? openFileDialog.FileNames : Array.Empty<string>();
        }

        private (List<BitmapImage> images, List<string> paths) LoadImages(string[] filePaths)
        {
            var images = new List<BitmapImage>();
            var paths = new List<string>();

            foreach (var filepath in filePaths)
            {
                try
                {
                    var bitmap = CreateBitmapImage(filepath);
                    images.Add(bitmap);
                    paths.Add(GetRelativePath(filepath));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image '{System.IO.Path.GetFileName(filepath)}': {ex.Message}");
                }
            }

            return (images, paths);
        }

        private BitmapImage CreateBitmapImage(string filepath)
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(filepath);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            return bitmap;
        }

        private string GetRelativePath(string filepath)
            => System.IO.Path.GetRelativePath(AppDomain.CurrentDomain.BaseDirectory, filepath);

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
            return Enumerable.Range(0, StreetsPanel.Children.Count - 1)
                .Select(i =>
                {
                    var (nameBox, startBox, endBox) = GetStreetTextBoxes(i);
                    if (!string.IsNullOrWhiteSpace(nameBox?.Text) &&
                        !string.IsNullOrWhiteSpace(startBox?.Text) &&
                        !string.IsNullOrWhiteSpace(endBox?.Text))
                    {
                        return new StreetDto
                        {
                            Name = nameBox.Text.Trim(),
                            StartNumber = int.Parse(startBox.Text.Trim()),
                            EndNumber = int.Parse(endBox.Text.Trim())
                        };
                    }
                    return null;
                })
                .Where(s => s != null)
                .ToList();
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
            var streetPanel = new StackPanel 
            { 
                Orientation = Orientation.Horizontal, 
                Margin = new Thickness(0, 0, 0, 10) 
            };

            // Street Name
            streetPanel.Children.Add(CreateLabel("Street Name: "));
            streetPanel.Children.Add(CreateStreetNameTextBox());

            // Start Number
            streetPanel.Children.Add(CreateLabel("Start #: "));
            streetPanel.Children.Add(CreateNumberTextBox(50, new Thickness(0, 0, 10, 0)));

            // End Number
            streetPanel.Children.Add(CreateLabel("End #: "));
            streetPanel.Children.Add(CreateNumberTextBox(50));

            StreetsPanel.Children.Add(streetPanel);
        }

        private TextBlock CreateLabel(string text)
        {
            return new TextBlock 
            { 
                Text = text, 
                VerticalAlignment = VerticalAlignment.Center, 
                Margin = new Thickness(0, 0, 5, 0) 
            };
        }

        private TextBox CreateStreetNameTextBox()
        {
            var textBox = new TextBox 
            { 
                Width = 150, 
                Margin = new Thickness(0, 0, 10, 0) 
            };
            textBox.TextChanged += StreetTextBox_TextChanged;
            return textBox;
        }

        private TextBox CreateNumberTextBox(double width = 50, Thickness? margin = null)
        {
            var textBox = new TextBox 
            { 
                Width = width,
                Margin = margin ?? new Thickness(0, 0, 10, 0)
            };
            textBox.PreviewTextInput += NumberTextInput_PreviewTextInput;
            textBox.PreviewKeyDown += NumberTextInput_PreviewKeyDown;
            DataObject.AddPastingHandler(textBox, NumberTextInput_Pasting);
            textBox.TextChanged += StreetTextBox_TextChanged;
            return textBox;
        }

        private void DistrictNameTextBox_TextChanged_1(object sender, TextChangedEventArgs e)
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
        /// Handle TextChanged for street input fields
        /// </summary>
        private void StreetTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsStreetsContainerValid())
                return;

            AddNewPanelIfLastFilled(sender);
            RemoveAllEmptyNonLastPanels();
            UpdateRegisterButtonState();
        }

        private bool IsStreetsContainerValid() => StreetsPanel?.Children.Count > 0;

        private void AddNewPanelIfLastFilled(object sender)
        {
            int lastIndex = StreetsPanel.Children.Count - 1;
            var (_, _, lastEndBox) = GetStreetTextBoxes(lastIndex);

            if (IsStreetPanelFilled(lastIndex) && sender == lastEndBox)
                AddStreetPanel();
        }

        private void RemoveAllEmptyNonLastPanels()
        {
            for (int i = StreetsPanel.Children.Count - 2; i >= 0; i--)
                if (IsStreetPanelEmpty(i))
                    StreetsPanel.Children.RemoveAt(i);
        }

        private bool IsStreetPanelEmpty(int panelIndex)
        {
            var (name, start, end) = GetStreetTextBoxes(panelIndex);
            return string.IsNullOrWhiteSpace(name?.Text) &&
                   string.IsNullOrWhiteSpace(start?.Text) &&
                   string.IsNullOrWhiteSpace(end?.Text);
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
            // Check all panels except the last one must be fully filled
            for (int i = 0; i < StreetsPanel.Children.Count - 1; i++)
            {
                if (!IsStreetPanelFilled(i))
                {
                    return false;
                }
            }

            // Last panel must be empty
            return IsLastStreetPanelEmpty();
        }

        private bool IsStreetPanelFilled(int panelIndex)
        {
            var (streetNameBox, startNumberBox, endNumberBox) = GetStreetTextBoxes(panelIndex);

            return !string.IsNullOrWhiteSpace(streetNameBox?.Text) &&
                   !string.IsNullOrWhiteSpace(startNumberBox?.Text) &&
                   !string.IsNullOrWhiteSpace(endNumberBox?.Text);
        }

        private bool IsLastStreetPanelEmpty()
        {
            if (StreetsPanel.Children.Count == 0)
                return true;

            var (streetNameBox, startNumberBox, endNumberBox) = GetStreetTextBoxes(StreetsPanel.Children.Count - 1);

            return string.IsNullOrWhiteSpace(streetNameBox?.Text) &&
                   string.IsNullOrWhiteSpace(startNumberBox?.Text) &&
                   string.IsNullOrWhiteSpace(endNumberBox?.Text);
        }

        private (TextBox, TextBox, TextBox) GetStreetTextBoxes(int panelIndex)
        {
            var child = StreetsPanel.Children[panelIndex];
            if (child is not StackPanel panel || panel.Children.Count < 6)
                return (null, null, null);

            return (
                panel.Children[1] as TextBox,
                panel.Children[3] as TextBox,
                panel.Children[5] as TextBox
            );
        }

        private void UpdateRegisterButtonState()
        {
            RegisterButton.IsEnabled = IsFormValid();
        }
    }
}
