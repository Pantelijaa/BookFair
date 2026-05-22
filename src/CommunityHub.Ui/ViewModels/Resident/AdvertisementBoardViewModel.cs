using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    public class AdvertisementBoardViewModel : ViewModelBase
    {
        private readonly IAdvertisementService _advertisementService;
        private readonly IBuildingMembershipService _membershipService;
        private readonly long _residentId;

        // Bindings 

        /// <summary>Zgrade kojih je stanar član – binding za ComboBox.</summary>
        public ObservableCollection<ResidentMembershipDto> Buildings { get; } = new();

        private ResidentMembershipDto? _selectedBuilding;
        public ResidentMembershipDto? SelectedBuilding
        {
            get => _selectedBuilding;
            set
            {
                if (SetProperty(ref _selectedBuilding, value) && value != null)
                    LoadAds(value.BuildingId);
            }
        }

        /// <summary>Aktivni oglasi odabrane zgrade.</summary>
        public ObservableCollection<AdvertisementItemViewModel> Ads { get; } = new();

        private bool _hasNoAds;
        public bool HasNoAds
        {
            get => _hasNoAds;
            private set => SetProperty(ref _hasNoAds, value);
        }

        /// <summary>Spec 2.3: Otvara formu za kreiranje novog oglasa.</summary>
        public ICommand CreateAdCommand { get; }

    
        public event Action<long>? OpenCreateAdRequested;

        // Konstruktor 

        public AdvertisementBoardViewModel(IAdvertisementService advertisementService,
                                           IBuildingMembershipService membershipService,
                                           long residentId)
        {
            _advertisementService = advertisementService;
            _membershipService = membershipService;
            _residentId = residentId;

            CreateAdCommand = new RelayCommand(
                _ => OpenCreateAdRequested?.Invoke(SelectedBuilding!.BuildingId),
                _ => SelectedBuilding != null);

            LoadBuildings();
        }

        // Javne metode (poziva code-behind) 

        //Ponovo učitava oglase nakon kreiranja ili arhiviranja
        public void RefreshAds()
        {
            if (SelectedBuilding != null)
                LoadAds(SelectedBuilding.BuildingId);
        }

        /// <summary>
        /// Potvrda + arhiviranje oglasa.
        /// Poziva se iz AdvertisementItemViewModel.ArchiveCommand.
        /// </summary>
        public void ArchiveAd(AdvertisementItemViewModel item)
        {
            var result = MessageBox.Show(
                "Da li ste sigurni da želite da arhivirate oglas?",
                "Potvrda", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                _advertisementService.Archive(item.Id);
                RefreshAds();
            }
        }

        // Privatne metode 

        private void LoadBuildings()
        {
            var memberships = _membershipService.GetMembershipsByResident(_residentId);
            Buildings.Clear();
            foreach (var m in memberships)
                Buildings.Add(m);

            if (Buildings.Count > 0)
                SelectedBuilding = Buildings[0]; // automatski selektuje prvu zgradu
        }

        private void LoadAds(long buildingId)
        {
            // ArchiveExpiredAds se poziva unutar servisa prije vraćanja liste
            var dtos = _advertisementService.GetActiveByBuildingId(buildingId);
            Ads.Clear();
            foreach (var dto in dtos)
                Ads.Add(new AdvertisementItemViewModel(dto, _residentId, this));

            HasNoAds = Ads.Count == 0;
        }
    }
}