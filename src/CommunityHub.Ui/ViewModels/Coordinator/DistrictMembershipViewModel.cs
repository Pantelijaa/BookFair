using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class DistrictMembershipViewModel : ViewModelBase
    {
        private readonly IDistrictMembershipService _membershipService;
        private readonly long _coordinatorId;

        private ObservableCollection<DistrictMembershipDto> _memberships;
        public ObservableCollection<DistrictMembershipDto> Memberships
        {
            get => _memberships;
            set => SetProperty(ref _memberships, value);
        }

        public DistrictMembershipViewModel(
            IDistrictMembershipService membershipService,
            long coordinatorId)
        {
            _membershipService = membershipService;
            _coordinatorId = coordinatorId;

            _memberships = new ObservableCollection<DistrictMembershipDto>();

            LoadMemberships();
        }

        private void LoadMemberships()
        {
            var memberships = _membershipService.GetDistrictMembershipsByCoordinatorId(_coordinatorId);
            Memberships = new ObservableCollection<DistrictMembershipDto>(memberships);
        }
    }
}