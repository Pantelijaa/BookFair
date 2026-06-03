using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Coordinator.Pages;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class CityObjectsPageViewModel : ViewModelBase
    {
        private readonly ICityObjectService _cityObjectService;
        private readonly ICityObjectReservationService _reservationService;
        private readonly long _userId;

        private ObservableCollection<CityObjectDto> _availableCityObjects;
        public ObservableCollection<CityObjectDto> AvailableCityObjects
        {
            get => _availableCityObjects;
            set => SetProperty(ref _availableCityObjects, value);
        }

        private ObservableCollection<CityObjectReservationDto> _reservations;
        public ObservableCollection<CityObjectReservationDto> Reservations
        {
            get => _reservations;
            set => SetProperty(ref _reservations, value);
        }

        private CityObjectDto _selectedCityObject;
        public CityObjectDto SelectedCityObject
        {
            get => _selectedCityObject;
            set => SetProperty(ref _selectedCityObject, value);
        }

        private CityObjectReservationDto _selectedReservation;
        public CityObjectReservationDto SelectedReservation
        {
            get => _selectedReservation;
            set => SetProperty(ref _selectedReservation, value);
        }

        public ICommand ReserveCommand { get; set; }

        public CityObjectsPageViewModel(ICityObjectService cityObjectService, ICityObjectReservationService reservationService, long userId)
        {
            _cityObjectService = cityObjectService;
            _reservationService = reservationService;
            _userId = userId;

            _availableCityObjects = new ObservableCollection<CityObjectDto>();
            _reservations = new ObservableCollection<CityObjectReservationDto>();

            ReserveCommand = new RelayCommand(Reserve);

            LoadCityObjects();
            LoadReservations();
        }

        private void LoadCityObjects()
        {
            try
            {
                var cityObjects = _cityObjectService.GetCityObjectsByCoordinator(_userId);
                AvailableCityObjects = new ObservableCollection<CityObjectDto>(cityObjects);
            }
            catch (Exception ex)
            {
                ShowError($"Greška pri učitavanju gradskih objekata: {ex.Message}");
            }
        }

        private void LoadReservations()
        {
            try
            {
                var reservations = _reservationService.GetReservationsByCoordinator(_userId);
                Reservations = new ObservableCollection<CityObjectReservationDto>(reservations);
            }
            catch (Exception ex)
            {
                ShowError($"Greška pri učitavanju rezervacija: {ex.Message}");
            }
        }

        private void Reserve(object parameter)
        {
            if (SelectedCityObject == null)
            {
                MessageBox.Show("Molimo izaberite gradski objekat.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var ReserveObjectDialog = new ReserveObjectDialog(_reservationService, SelectedCityObject);
                ReserveObjectDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                ShowError($"Greška pri rezervaciji: {ex.Message}");
            }
            LoadReservations();
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
