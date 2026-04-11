using CommunityHub.Application.Core.Domain;
using Microsoft.Win32;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for AddPage.xaml
    /// </summary>
    public partial class AddBuildingPage : Page, INotifyPropertyChanged
    {
        private static readonly Regex _numberOnly = new(@"^[0-9]+");
        private readonly ICountryService _countryService;
        private readonly IBuildingService _buildingService;
        private readonly INeighborhoodService _neighborhoodService;

        private ObservableCollection<Country> _countries;
        public ObservableCollection<Country> Countries
        {
            get => _countries;
            set { _countries = value; OnPropertyChanged(nameof(Countries)); }
        }

        private Country _selectedCountry;
        public Country SelectedCountry
        {
            get => _selectedCountry;
            set { _selectedCountry = value; OnPropertyChanged(nameof(SelectedCountry)); }
        }

        private ObservableCollection<City> _cities;
        public ObservableCollection<City> Cities
        {
            get => _cities;
            set { _cities = value; OnPropertyChanged(nameof(Cities)); }
        }

        private City _selectedCity;
        public City SelectedCity
        {
            get => _selectedCity;
            set { _selectedCity = value; OnPropertyChanged(nameof(SelectedCity)); }
        }

        private ObservableCollection<Neighborhood> _neighborhoods;
        public ObservableCollection<Neighborhood> Neighborhoods
        {
            get => _neighborhoods;
            set { _neighborhoods = value; OnPropertyChanged(nameof(Neighborhoods)); }
        }

        private Neighborhood _selectedNeighborhood;
        public Neighborhood SelectedNeighborhood
        {
            get => _selectedNeighborhood;
            set { _selectedNeighborhood = value; OnPropertyChanged(nameof(SelectedNeighborhood)); }
        }

        private List<string> _selectedImages = new List<string>();

        public AddBuildingPage()
        {
            InitializeComponent();
            _countryService = App.ServiceProvider.GetRequiredService<ICountryService>();
            _buildingService = App.ServiceProvider.GetRequiredService<IBuildingService>();
            _neighborhoodService = App.ServiceProvider.GetRequiredService<INeighborhoodService>();
            Countries = new ObservableCollection<Country>(_countryService.GetAllWithCities());
            this.DataContext = this;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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

        /// <summary>
        /// Change avaialbe floor inputs based on number of floors input.
        /// </summary>
        private void NumberOfFloorsTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (FloorsPanel == null) return;
            FloorsPanel.Children.Clear();
            if (int.TryParse(NumberOfFloorsTextBox.Text, out int floors) && floors > 0)
            {
                for (int i = 0; i < floors; i++)
                {
                    var floorPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };

                    var textBlock = new TextBlock { Text = $"Floor {i + 1}: ", VerticalAlignment = VerticalAlignment.Top, Width = 100, Margin = new Thickness(0, 0, 10, 0) };
                    floorPanel.Children.Add(textBlock);

                    var roomsPanel = new WrapPanel { Orientation = Orientation.Horizontal, MaxWidth = 200 };
                    floorPanel.Children.Add(roomsPanel);

                    AddRoomTextBox(roomsPanel);

                    FloorsPanel.Children.Add(floorPanel);
                }
            }
        }

        /// <summary>
        /// Generate new TextBox for room number
        /// </summary>
        /// <param name="parentPanel">Panel where TextBox will be docked</param>
        private void AddRoomTextBox(Panel parentPanel)
        {
            var textBox = new TextBox { Width = 25, Margin = new Thickness(0, 0, 5, 5) };
            textBox.PreviewTextInput += NumberTextInput_PreviewTextInput;
            textBox.PreviewKeyDown += NumberTextInput_PreviewKeyDown;
            DataObject.AddPastingHandler(textBox, NumberTextInput_Pasting);
            textBox.TextChanged += RoomTextBox_TextChanged;
            parentPanel.Children.Add(textBox);
        }

        private void RoomTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox == null) return;

            var panel = textBox.Parent as Panel;
            if (panel == null) return;

            int index = panel.Children.IndexOf(textBox);
            bool isLast = index == panel.Children.Count - 1;

            if (!string.IsNullOrEmpty(textBox.Text) && isLast)
            {
                AddRoomTextBox(panel);
            }
            else if (string.IsNullOrEmpty(textBox.Text) && !isLast)
            {
                panel.Children.Remove(textBox);
            }
        }

        /// <summary>
        /// Manages selection of mulitple images and displays them in gallery.
        /// </summary>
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
                ImageGalleryControl.ItemsSource = images;
                ImageGalleryBorder.Visibility = Visibility.Visible;
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string streetName = StreetNameTextBox.Text;
            int streetNumber = Convert.ToInt32(StreetNumberTextBox.Text);
            Address address = new(streetName, streetNumber);
            Neighborhood neighborhood = SelectedNeighborhood;
            City city = SelectedCity;
            int numberOfFloors = Convert.ToInt32(NumberOfFloorsTextBox.Text);
            
            HomeWindow parentWindow = (HomeWindow)Window.GetWindow(this);
            long managerId = parentWindow._userId;

            var dto = new RegisterBuildingDto
            {
                StreetName = streetName,
                StreetNumber = streetNumber,
                NeighborhoodId = neighborhood.Id,
                NeighborhoodName = neighborhood.Name,
                CityId = city.Id,
                CityName = city.Name,
                NumberOfFloors = numberOfFloors,
                Floors = ExtractFloorApartmentDtoInfo(),
                ImagePaths = _selectedImages
            };

            _buildingService.Register(dto, managerId);
        }

        private List<FloorDto> ExtractFloorApartmentDtoInfo()
        {
            var floors = new List<FloorDto>();
            int floorNumber = 1;
            if (FloorsPanel != null)
            {
                foreach (StackPanel floorPanel in FloorsPanel.Children)
                {
                    List<int> apartmentsOnFloor = new();
                    if (floorPanel.Children.Count > 1 && floorPanel.Children[1] is WrapPanel roomsPanel)
                    {
                        foreach (var child in roomsPanel.Children)
                        {
                            if (child is TextBox textBox && int.TryParse(textBox.Text, out int roomNumber))
                            {
                                apartmentsOnFloor.Add(roomNumber);
                            }
                        }
                    }
                    floors.Add(new FloorDto { Number = floorNumber, ApartmentNumbers = apartmentsOnFloor });
                    floorNumber++;
                }
            }
            return floors;
        }

        private List<Floor> ExtractFloorApartmentInfo()
        {
            List<Floor> floors = new List<Floor>();
            int floorNumber = 1;
            if (FloorsPanel != null)
            {
                foreach (StackPanel floorPanel in FloorsPanel.Children)
                {
                    List<Apartment> apartmentsOnFloor = new List<Apartment>();
                    if (floorPanel.Children.Count > 1 && floorPanel.Children[1] is WrapPanel roomsPanel)
                    {
                        foreach (var child in roomsPanel.Children)
                        {
                            if (child is TextBox textBox && int.TryParse(textBox.Text, out int roomNumber))
                            {
                                apartmentsOnFloor.Add(new Apartment(roomNumber));
                            }
                        }
                    }
                    floors.Add(new Floor(floorNumber, apartmentsOnFloor));
                    floorNumber++;
                }
            }
            return floors;
        }   

        private void CountryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!CityComboBox.IsEnabled)
                CityComboBox.IsEnabled = true;
            Cities = new ObservableCollection<City>(SelectedCountry.Cities ?? new List<City>());
        }

        private void CityComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!NeighborhoodComboBox.IsEnabled)
                NeighborhoodComboBox.IsEnabled = true;
            if (SelectedCity != null)
            {
                Neighborhoods = new ObservableCollection<Neighborhood>(_neighborhoodService.GetNeighborhoodsByCityId(_selectedCity.Id));

            }
            // Triggers when Neighborhood is selected but City is deselected by changing Country. In that case, disable Neighborhood selection and clear selected neighborhood.
            else
            {
                NeighborhoodComboBox.IsEnabled = false;
                SelectedNeighborhood = null;
            }
            
        }
    }
}