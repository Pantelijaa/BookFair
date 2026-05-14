using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class AddDistrictViewModel : ViewModelBase
    {
        private readonly ICountryService _countryService;
        private readonly IDistrictService _districtService;
        private readonly long _coordinatorId;

        private string _districtName = string.Empty;
        public string DistrictName
        {
            get => _districtName;
            set => SetProperty(ref _districtName, value);
        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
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
                    SelectedCity = null;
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
            set => SetProperty(ref _selectedCity, value);
        }

        private bool _isCityEnabled;
        public bool IsCityEnabled
        {
            get => _isCityEnabled;
            set => SetProperty(ref _isCityEnabled, value);
        }

        private List<string> _selectedImages = new();
        public List<string> SelectedImages
        {
            get => _selectedImages;
            set => SetProperty(ref _selectedImages, value);
        }

        public ICommand RegisterCommand { get; }

        public AddDistrictViewModel(
            ICountryService countryService,
            IDistrictService districtService,
            long coordinatorId)
        {
            _countryService = countryService;
            _districtService = districtService;
            _coordinatorId = coordinatorId;

            _countries = new ObservableCollection<CountryDto>(_countryService.GetAllWithCities());
            _cities = new ObservableCollection<CityDto>();

            RegisterCommand = new RelayCommand(RegisterDistrict);
        }

        public void SetSelectedImages(List<string> images)
        {
            SelectedImages = new List<string>(images);
        }

        private void RegisterDistrict(object? parameter)
        {
            ExtractParameters(parameter, out List<StreetDto> streets);

            var dto = new RegisterDistrictDto
            {
                Name = DistrictName.Trim(),
                Description = Description.Trim(),
                CityId = SelectedCity!.Id,
                CityName = SelectedCity.Name,
                Streets = streets,
                ImagePaths = SelectedImages,
                Budget = 0
            };

            try
            {
                _districtService.Register(dto, _coordinatorId);
                System.Windows.MessageBox.Show("District successfully registered!", "Success", System.Windows.MessageBoxButton.OK);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Failed to register. Error: {ex.Message}", "Error", System.Windows.MessageBoxButton.OK);
            }
        }

        private void ExtractParameters(object? parameter, out List<StreetDto> streets)
        {
            streets = new List<StreetDto>();

            if (parameter is object[] values && values.Length >= 1)
            {
                streets = values[0] as List<StreetDto> ?? new List<StreetDto>();
            }
        }
    }
}
