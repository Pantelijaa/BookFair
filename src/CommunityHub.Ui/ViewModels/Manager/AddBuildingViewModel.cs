using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class AddBuildingViewModel : ViewModelBase
    {
        private readonly ICountryService _countryService;
        private readonly INeighborhoodService _neighborhoodService;
        private readonly IBuildingService _buildingService;
        
        public long ManagerId { get; set; }

        private string _streetName = string.Empty;
        public string StreetName
        {
            get => _streetName;
            set => SetProperty(ref _streetName, value);
        }

        private string _streetNumber = string.Empty;
        public string StreetNumber
        {
            get => _streetNumber;
            set => SetProperty(ref _streetNumber, value);
        }

        private string _numberOfFloors = string.Empty;
        public string NumberOfFloors
        {
            get => _numberOfFloors;
            set => SetProperty(ref _numberOfFloors, value);
        }

        private ObservableCollection<CountryDto> _countries;
        public ObservableCollection<CountryDto> Countries
        {
            get => _countries;
            set => SetProperty(ref _countries, value);
        }

        private CountryDto? _selectedCountry;
        public CountryDto? SelectedCountry
        {
            get => _selectedCountry;
            set
            {
                if (SetProperty(ref _selectedCountry, value))
                {
                    Cities = value?.Cities != null 
                        ? new ObservableCollection<CityDto>(value.Cities) 
                        : new ObservableCollection<CityDto>();
                        
                    IsCityEnabled = Cities.Count > 0;
                    SelectedCity = null; // Reset selection
                }
            }
        }

        private ObservableCollection<CityDto> _cities;
        public ObservableCollection<CityDto> Cities
        {
            get => _cities;
            set => SetProperty(ref _cities, value);
        }

        private CityDto? _selectedCity;
        public CityDto? SelectedCity
        {
            get => _selectedCity;
            set
            {
                if (SetProperty(ref _selectedCity, value))
                {
                    if (value != null)
                    {
                        var neighborhoods = _neighborhoodService.GetNeighborhoodsByCityId(value.Id);
                        Neighborhoods = new ObservableCollection<NeighborhoodDto>(neighborhoods);
                        IsNeighborhoodEnabled = Neighborhoods.Count > 0;
                    }
                    else
                    {
                        Neighborhoods = new ObservableCollection<NeighborhoodDto>();
                        IsNeighborhoodEnabled = false;
                    }
                    SelectedNeighborhood = null;
                }
            }
        }

        private ObservableCollection<NeighborhoodDto> _neighborhoods;
        public ObservableCollection<NeighborhoodDto> Neighborhoods
        {
            get => _neighborhoods;
            set => SetProperty(ref _neighborhoods, value);
        }

        private NeighborhoodDto? _selectedNeighborhood;
        public NeighborhoodDto? SelectedNeighborhood
        {
            get => _selectedNeighborhood;
            set => SetProperty(ref _selectedNeighborhood, value);
        }

        private bool _isCityEnabled;
        public bool IsCityEnabled
        {
            get => _isCityEnabled;
            set => SetProperty(ref _isCityEnabled, value);
        }

        private bool _isNeighborhoodEnabled;
        public bool IsNeighborhoodEnabled
        {
            get => _isNeighborhoodEnabled;
            set => SetProperty(ref _isNeighborhoodEnabled, value);
        }

        public ICommand RegisterCommand { get; }

        public AddBuildingViewModel(
            ICountryService countryService,
            INeighborhoodService neighborhoodService,
            IBuildingService buildingService)
        {
            _countryService = countryService;
            _neighborhoodService = neighborhoodService;
            _buildingService = buildingService;

            _countries = new ObservableCollection<CountryDto>(_countryService.GetAllWithCities());
            _cities = new ObservableCollection<CityDto>();
            _neighborhoods = new ObservableCollection<NeighborhoodDto>();

            RegisterCommand = new RelayCommand(RegisterBuilding);
        }

        private void RegisterBuilding(object? parameter)
        {
            if (SelectedNeighborhood == null || SelectedCity == null) 
            {
                MessageBox.Show("Please select a City and Neighborhood.", "Missing Information", MessageBoxButton.OK);
                return;
            }

            if (string.IsNullOrWhiteSpace(StreetName) || string.IsNullOrWhiteSpace(StreetNumber) || string.IsNullOrWhiteSpace(NumberOfFloors))
            {
                MessageBox.Show("Please fill out all address and floor details.", "Missing Information", MessageBoxButton.OK);
                return;
            }

            if (!int.TryParse(StreetNumber, out int streetNum) || !int.TryParse(NumberOfFloors, out int floorsNum))
            {
                MessageBox.Show("Street Number and Number of Floors must be valid numbers.", "Invalid Information", MessageBoxButton.OK);
                return;
            }

            var floors = new List<FloorDto>();
            var images = new List<string>();

            if (parameter is object[] values && values.Length == 2)
            {
                floors = values[0] as List<FloorDto> ?? new List<FloorDto>();
                images = values[1] as List<string> ?? new List<string>();
            }

            var dto = new RegisterBuildingDto
            {
                StreetName = StreetName,
                StreetNumber = streetNum,
                NeighborhoodId = SelectedNeighborhood.Id,
                NeighborhoodName = SelectedNeighborhood.Name,
                CityId = SelectedCity.Id,
                CityName = SelectedCity.Name,
                NumberOfFloors = floorsNum,
                Floors = floors,
                ImagePaths = images
            };

            try 
            {
                _buildingService.Register(dto, ManagerId);
                MessageBox.Show("Building successfully registered!", "Success", MessageBoxButton.OK);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to register building. Error: {ex.Message}", "Error", MessageBoxButton.OK);
            }
        }
    }
}