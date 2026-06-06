using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    public class CreateAdvertisementViewModel : ViewModelBase
    {
        private readonly IAdvertisementService _adService;
        private readonly ICurrentUserSession _session;
        private readonly long _buildingId;

        // Form properties (TwoWay binding sa XAML-om) 

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set
            {
                SetProperty(ref _description, value);
                // Osvježi CanExecute dugmeta kada se opis promeni
                CommandManager.InvalidateRequerySuggested();
            }
        }

     
        // "Offering" ili "Requesting" – vrednost Tag atributa ComboBoxItem-a
        private string _selectedType = "Offering";
        public string SelectedType
        {
            get => _selectedType;
            set => SetProperty(ref _selectedType, value);
        }

        // Enum vrednost kao string: "Moving", "Cleaning" itd.
        private string _selectedCategory = "Moving";
        public string SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }

        private DateTime _startDate = DateTime.Today;
        public DateTime StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        private DateTime _endDate = DateTime.Today.AddDays(7);
        public DateTime EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        public ICommand SubmitCommand { get; }
        public ICommand CancelCommand { get; }


        // Fired when creation succeeds; passes number of matching ads
        public event Action<int>? CreatedSuccessfully;

        // <summary>Fired when user clicks Odustani
        public event Action? Cancelled;

        // konstr

        public CreateAdvertisementViewModel(IAdvertisementService adService,
                                            ICurrentUserSession session,
                                            NavigationParameters navParams)
        {
            _adService = adService;
            _session = session;
            _buildingId = navParams.BuildingId;

            SubmitCommand = new RelayCommand(_ => Submit(), _ => CanSubmit());
            CancelCommand = new RelayCommand(_ => Cancelled?.Invoke());
        }

        // Privatne metode

        private bool CanSubmit()
        {
            return !string.IsNullOrWhiteSpace(Description) && EndDate >= StartDate;
        }

        // Kreira oglas i traži matching oglase.
        private void Submit()
        {
            try
            {
                CreateAdvertisementDto dto = BuildDto();
                long newAdId = _adService.Create(dto);
                int matchCount = _adService.GetMatchingForAd(newAdId).Count;
                CreatedSuccessfully?.Invoke(matchCount);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Greška",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private CreateAdvertisementDto BuildDto() => new()
        {
            ResidentId = _session.UserId,
            BuildingId = _buildingId,
            Description = Description.Trim(),
            StartDate = DateOnly.FromDateTime(StartDate).ToString("yyyy-MM-dd"),
            EndDate = DateOnly.FromDateTime(EndDate).ToString("yyyy-MM-dd"),
            Category = SelectedCategory,
            Type = SelectedType
        };

    }
}
