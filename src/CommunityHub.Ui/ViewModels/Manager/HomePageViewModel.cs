using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class HomePageViewModel : INotifyPropertyChanged
    {
        private readonly IBuildingService _buildingService;
        private readonly IBuildingMembershipService _buildingMembershipService;
        private readonly ICurrentUserSession _userSession;

        private ObservableCollection<BuildingCardViewModel> _buildings;
        public ObservableCollection<BuildingCardViewModel> Buildings
        {
            get => _buildings;
            set
            {
                _buildings = value;
                OnPropertyChanged(nameof(Buildings));
            }
        }

        public HomePageViewModel(IBuildingService buildingService, IBuildingMembershipService buildingMembershipService, ICurrentUserSession userSession)
        {
            _buildingService = buildingService;
            _buildingMembershipService = buildingMembershipService;
            _userSession = userSession;
            var dtos = _buildingService.GetAllByManagerId(_userSession.UserId);
            Buildings = new ObservableCollection<BuildingCardViewModel>();

            foreach (var dto in dtos)
            {
                int residentsCount = _buildingMembershipService.GetResidentCount(dto.Id);
                Buildings.Add(new BuildingCardViewModel
                {
                    BuildingId = dto.Id,
                    StreetAndNumber = $"{dto.Street} {dto.StreetNumber}",
                    NeighborhoodAndCity = $"{dto.NeighborhoodName}, {dto.CityName}",
                    TotalApartments = dto.TotalApartments,
                    Floors = dto.NumberOfFloors,
                    TotalResidents = residentsCount,
                    RequestsCount = 0, // Placeholder
                    ProblemsCount = 0  // Placeholder
                });
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class BuildingCardViewModel
    {
        public long BuildingId { get; set; }
        public string StreetAndNumber { get; set; }
        public string NeighborhoodAndCity { get; set; }
        public int TotalApartments { get; set; }
        public int Floors { get; set; }
        public int TotalResidents { get; set; }
        public int RequestsCount { get; set; }
        public int ProblemsCount { get; set; }
    }
}
