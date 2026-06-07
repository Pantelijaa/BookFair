using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    public class DistrictSearchViewModel : ViewModelBase
    {
        private readonly IDistrictService _districtService;
        private readonly ICitizenService _citizenService;
        private readonly IDistrictAccessRequestService _requestService;
        private readonly ICountryService _countryService;
        private readonly long _userId;

        public long CitizenId { get; private set; }

        // --- Search inputs ---

        private string _name = string.Empty;
        public string Name { get => _name; set => SetProperty(ref _name, value); }

        private string _street = string.Empty;
        public string Street { get => _street; set => SetProperty(ref _street, value); }

        private string _streetNumber = string.Empty;
        public string StreetNumber { get => _streetNumber; set => SetProperty(ref _streetNumber, value); }

        private CityDto? _selectedCity;
        public CityDto? SelectedCity { get => _selectedCity; set => SetProperty(ref _selectedCity, value); }

        // --- Results ---

        private ObservableCollection<RegisterDistrictDto> _results = new();
        public ObservableCollection<RegisterDistrictDto> Results
        {
            get => _results;
            set => SetProperty(ref _results, value);
        }

        private RegisterDistrictDto? _selectedDistrict;
        public RegisterDistrictDto? SelectedDistrict
        {
            get => _selectedDistrict;
            set => SetProperty(ref _selectedDistrict, value);
        }

        // --- Cities for combo ---

        private ObservableCollection<CityDto> _cities = new();
        public ObservableCollection<CityDto> Cities
        {
            get => _cities;
            set => SetProperty(ref _cities, value);
        }

        // --- Join result feedback ---

        private string _statusMessage = string.Empty;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        private bool _isJoinSuccess;
        public bool IsJoinSuccess { get => _isJoinSuccess; set => SetProperty(ref _isJoinSuccess, value); }

        private bool _isJoinPending;
        public bool IsJoinPending { get => _isJoinPending; set => SetProperty(ref _isJoinPending, value); }

        // --- Error ---

        private string _errorMessage = string.Empty;
        public string ErrorMessage { get => _errorMessage; set => SetProperty(ref _errorMessage, value); }

        private string _noResultsMessage = string.Empty;
        public string NoResultsMessage { get => _noResultsMessage; set => SetProperty(ref _noResultsMessage, value); }

        // --- Commands ---

        public ICommand SearchCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand JoinCommand { get; }

        /// <summary>Raised when the district details panel should be shown/hidden.</summary>
        public event Action<RegisterDistrictDto?>? DistrictSelected;

        /// <summary>Raised when the user should be navigated to MyRequestsPage.</summary>
        public event Action? NavigateToMyRequests;

        public DistrictSearchViewModel(
            IDistrictService districtService,
            ICitizenService citizenService,
            IDistrictAccessRequestService requestService,
            ICountryService countryService,
            long userId)
        {
            _districtService = districtService;
            _citizenService = citizenService;
            _requestService = requestService;
            _countryService = countryService;
            _userId = userId;

            SearchCommand = new RelayCommand(_ => Search());
            ResetCommand = new RelayCommand(_ => Reset());
            JoinCommand = new RelayCommand(_ => JoinDistrict(), _ => SelectedDistrict != null);

            LoadInitialData();
        }

        private void LoadInitialData()
        {
            try
            {
                var countries = _countryService.GetAllWithCities();
                var cities = new List<CityDto>();
                foreach (var c in countries)
                    if (c.Cities != null)
                        cities.AddRange(c.Cities);
                Cities = new ObservableCollection<CityDto>(cities);

                var citizen = _citizenService.GetByUserId(_userId);
                if (citizen != null) CitizenId = citizen.Id;
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        public void Search()
        {
            try
            {
                ErrorMessage = string.Empty;
                NoResultsMessage = string.Empty;
                if (!TryParseStreetNumber(out int? streetNumber)) return;
                var (name, street, sn, cityId) = BuildSearchParams(streetNumber);
                var list = _districtService.Search(name, street, sn, cityId);
                Results = new ObservableCollection<RegisterDistrictDto>(list);
                if (list == null || list.Count == 0)
                    NoResultsMessage = "Nema kvartova koji zadovoljavaju kriterijume.";
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        private (string? name, string? street, int? streetNumber, long? cityId) BuildSearchParams(int? streetNumber)
        {
            return (
                string.IsNullOrWhiteSpace(Name) ? null : Name.Trim(),
                string.IsNullOrWhiteSpace(Street) ? null : Street.Trim(),
                streetNumber,
                SelectedCity?.Id
            );
        }

        private bool TryParseStreetNumber(out int? streetNumber)
        {
            streetNumber = null;
            if (string.IsNullOrWhiteSpace(StreetNumber)) return true;
            if (int.TryParse(StreetNumber, out int num)) { streetNumber = num; return true; }
            ErrorMessage = "Broj ulice mora biti ceo broj!";
            return false;
        }

        public void SelectDistrict(RegisterDistrictDto district)
        {
            try
            {
                StatusMessage = string.Empty;
                IsJoinSuccess = false;
                IsJoinPending = false;
                SelectedDistrict = _districtService.GetByIdWithStreets(district.Id);
                DistrictSelected?.Invoke(SelectedDistrict);
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        private void JoinDistrict()
        {
            if (SelectedDistrict == null) return;
            try
            {
                var result = _requestService.SubmitJoinRequest(CitizenId, SelectedDistrict.Id);
                HandleJoinResult(result);
            }
            catch (Exception ex) { ErrorMessage = ex.Message; StatusMessage = string.Empty; }
        }

        private void HandleJoinResult(DistrictJoinResultDto result)
        {
            if (!result.Success) { StatusMessage = result.Message; return; }

            if (result.IsAutoJoined)
            {
                StatusMessage = "✓ " + result.Message;
                IsJoinSuccess = true;
            }
            else
            {
                StatusMessage = result.Message;
                IsJoinPending = true;
                NavigateToMyRequests?.Invoke();
            }
        }

        public void Reset()
        {
            Name = string.Empty;
            Street = string.Empty;
            StreetNumber = string.Empty;
            SelectedCity = null;
            SelectedDistrict = null;
            Results = new ObservableCollection<RegisterDistrictDto>();
            StatusMessage = string.Empty;
            NoResultsMessage = string.Empty;
            ErrorMessage = string.Empty;
            DistrictSelected?.Invoke(null);
        }
    }
}
