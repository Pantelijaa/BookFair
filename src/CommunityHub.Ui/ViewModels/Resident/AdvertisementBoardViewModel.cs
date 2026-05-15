using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    public class AdvertisementBoardViewModel : ViewModelBase
    {
        private readonly IAdvertisementService _advertisementService;
        private readonly IBuildingMembershipService _membershipService;
        private readonly long _residentId;

        public ObservableCollection<ResidentMembershipDto> Buildings { get; } = new();//Binding za ComboBox: izbor zgrad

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
        public ObservableCollection<AdvertisementItemViewModel> Ads { get; } = new(); //Binding za listu oglasa

        private bool _hasNoAds;
        public bool HasNoAds
        {
            get => _hasNoAds;
            private set => SetProperty(ref _hasNoAds, value);
        }

        //Komanda za otvaranje forme za kreiranje oglasa
        public ICommand CreateAdCommand { get; }
        public event Action<long>? OpenCreateAdRequested;

        //konst
        public AdvertisementBoardViewModel(IAdvertisementService advertisementService,
           IBuildingMembershipService membershipService, ICurrentUserSession session)
        {
            _advertisementService = advertisementService;
            _membershipService = membershipService;
            _residentId = session.UserId;

            CreateAdCommand = new RelayCommand(
                _ => OpenCreateAdRequested?.Invoke(SelectedBuilding!.BuildingId),
                _ => SelectedBuilding != null);

            LoadBuildings();
        }

        private void LoadBuildings()
        {
            var memberships = _membershipService.GetMembershipsByResident(_residentId);
            Buildings.Clear();
            foreach (var m in memberships)
                Buildings.Add(m);

            if (Buildings.Count > 0)
                SelectedBuilding = Buildings[0];   // automatski selektuj prvu zgradu
        }

        private void LoadAds(long buildingId)
        {
            // ArchiveExpiredAds se poziva unutar servisa prije vracanja liste
            var dtos = _advertisementService.GetActiveByBuildingId(buildingId);
            Ads.Clear();
            foreach (var dto in dtos)
                Ads.Add(new AdvertisementItemViewModel(dto, _residentId, this));

            HasNoAds = Ads.Count == 0;
        }

        // Poziva se iz Viewa nakon sto je oglas uspjesno kreiran
        public void RefreshAds()
        {
            if (SelectedBuilding != null)
                LoadAds(SelectedBuilding.BuildingId);
        }

        // Poziva se iz AdvertisementItemViewModel, arhivira oglas i osvjezava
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
    }
}
