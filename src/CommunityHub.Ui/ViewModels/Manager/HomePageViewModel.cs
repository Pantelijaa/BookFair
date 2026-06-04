using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class HomePageViewModel : ViewModelBase
    {
        private readonly IBuildingService _buildingService;
        private readonly IBuildingMembershipService _buildingMembershipService;
        private readonly ICurrentUserSession _userSession;

        private ObservableCollection<BuildingCardViewModel> _buildings;
        public ObservableCollection<BuildingCardViewModel> Buildings
        {
            get => _buildings;
            set => SetProperty(ref _buildings, value);
        }

        public HomePageViewModel(IBuildingService buildingService, IBuildingMembershipService buildingMembershipService, ICurrentUserSession userSession)
        {
            _buildingService = buildingService;
            _buildingMembershipService = buildingMembershipService;
            _userSession = userSession;
            var dtos = _buildingService.GetAllByManagerId(_userSession.UserId);
            Buildings = new ObservableCollection<BuildingCardViewModel>();

            ManagerName = _userSession.FullName;
            TotalRequests = 4;
            TotalMeetings = 2;
            TotalProblems = 4;
            PendingRequests = 3;
            TotalBuildingsBrzeAkcije = 2;
            ScheduledMeetings = 1;
            ResolvedProblems = 2;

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

            TotalBuildings = Buildings.Count;
        }

        public string ManagerName { get; }
        public int TotalBuildings { get; }
        public int TotalRequests { get; }
        public int TotalMeetings { get; }
        public int TotalProblems { get; }
        public int PendingRequests { get; }
        public int TotalBuildingsBrzeAkcije { get; }
        public int ScheduledMeetings { get; }
        public int ResolvedProblems { get; }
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
