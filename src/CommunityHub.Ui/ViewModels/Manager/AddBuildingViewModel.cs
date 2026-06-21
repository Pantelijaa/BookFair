using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class AddBuildingViewModel : ViewModelBase
    {
        private readonly ICountryService _countryService;
        private readonly INeighborhoodService _neighborhoodService;
        private readonly IBuildingService _buildingService;
        private readonly ICurrentUserSession _userSession;
        private readonly IPopupService _popupService;
        private readonly ITranslationService _translationService;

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
        public ICommand CancelCommand { get; }

        public event Action? CancelConfirmed;

        public AddBuildingViewModel(
            ICountryService countryService,
            INeighborhoodService neighborhoodService,
            IBuildingService buildingService,
            ICurrentUserSession userSession,
            IPopupService popupService,
            ITranslationService translationService)
        {
            _countryService = countryService;
            _neighborhoodService = neighborhoodService;
            _buildingService = buildingService;
            _userSession = userSession;
            _popupService = popupService;
            _translationService = translationService;

            _countries = new ObservableCollection<CountryDto>(_countryService.GetAllWithCities());
            _cities = new ObservableCollection<CityDto>();
            _neighborhoods = new ObservableCollection<NeighborhoodDto>();

            RegisterCommand = new RelayCommand(RegisterBuilding);
            CancelCommand = new RelayCommand(_ => CancelAddBuilding());
        }

        private void CancelAddBuilding()
        {
            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmCancelAddBuildingMessage"],
                _translationService["ConfirmCancelAddBuildingTitle"]);

            if (confirmed)
            {
                CancelConfirmed?.Invoke();
            }
        }

        private void RegisterBuilding(object? parameter)
        {
            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmRegisterBuildingMessage"],
                _translationService["ConfirmRegisterBuildingTitle"]);

            if (!confirmed)
                return;

            ExtractParameters(parameter, out List<FloorDto> floors, out List<string> images);

            if (!ValidateInputs(floors, images, out int streetNum, out int floorsNum)) 
                return;

            var dto = new RegisterBuildingDto
            {
                StreetName = StreetName,
                StreetNumber = streetNum,
                NeighborhoodId = SelectedNeighborhood!.Id,
                NeighborhoodName = SelectedNeighborhood.Name,
                CityId = SelectedCity!.Id,
                CityName = SelectedCity.Name,
                NumberOfFloors = floorsNum,
                Floors = floors,
                ImagePaths = images
            };

            try 
            {
                _buildingService.Register(dto, _userSession.UserId);
                MessageBox.Show("Building successfully registered!", "Success", MessageBoxButton.OK);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to register. Error: {ex.Message}", "Error", MessageBoxButton.OK);
            }
        }

        private bool ValidateInputs(List<FloorDto> floors, List<string> images, out int streetNum, out int floorsNum)
        {
            streetNum = 0; floorsNum = 0;

            if (!IsLocationSelected()) 
                return ShowError("Please select a City and Neighborhood.", "Missing Information");
            
            if (!AreTextInputsFilled()) 
                return ShowError("Please fill out all address and floor details.", "Missing Information");
            
            if (!AreNumericInputsValid(out streetNum, out floorsNum)) 
                return ShowError("Street Number and Number of Floors must be numbers.", "Invalid Information");
            
            if (!AreImagesAvailable(images)) 
                return ShowError("Please select at least one image.", "Missing Image");
            
            if (!AreFloorsValid(floors)) 
                return ShowError("Every floor must have at least one room.", "Missing Room");

            return true;
        }

        private bool IsLocationSelected()
        {
            return SelectedNeighborhood != null 
                && SelectedCity != null;
        }

        private bool AreTextInputsFilled()
        {
            return !string.IsNullOrWhiteSpace(StreetName) 
                && !string.IsNullOrWhiteSpace(StreetNumber) 
                && !string.IsNullOrWhiteSpace(NumberOfFloors);
        }

        private bool AreNumericInputsValid(out int streetNum, out int floorsNum)
        {
            streetNum = 0;
            floorsNum = 0;
            return int.TryParse(StreetNumber, out streetNum) && int.TryParse(NumberOfFloors, out floorsNum);
        }

        private bool AreImagesAvailable(List<string> images)
        {
            return images != null 
                && images.Count > 0;
        }

        private bool AreFloorsValid(List<FloorDto> floors)
        {
            return floors == null 
                || !floors.Exists(f => f.ApartmentNumbers == null || f.ApartmentNumbers.Count == 0);
        }

        private bool ShowError(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK);
            return false;
        }

        private void ExtractParameters(object? parameter, out List<FloorDto> floors, out List<string> images)
        {
            floors = new List<FloorDto>();
            images = new List<string>();

            if (parameter is object[] values && values.Length == 2)
            {
                floors = values[0] as List<FloorDto> ?? new List<FloorDto>();
                images = values[1] as List<string> ?? new List<string>();
            }
        }
    }
}