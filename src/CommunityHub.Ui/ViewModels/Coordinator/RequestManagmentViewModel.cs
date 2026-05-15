using System;
using System.Collections.ObjectModel;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class RequestManagmentViewModel : ViewModelBase
    {
        private readonly IDistrictAccessRequestService _requestService;
        private readonly long _coordinatorId;

        private ObservableCollection<DistrictAccessRequestDto> _requests;
        public ObservableCollection<DistrictAccessRequestDto> Requests
        {
            get => _requests;
            set => SetProperty(ref _requests, value);
        }

        public RequestManagmentViewModel(
            IDistrictAccessRequestService requestService,
            long coordinatorId)
        {
            _requestService = requestService;
            _coordinatorId = coordinatorId;

            _requests = new ObservableCollection<DistrictAccessRequestDto>();
        }

        public void LoadRequests(string? status, string sortOrder)
        {
            var requests = _requestService.GetAll(_coordinatorId, status, sortOrder);
            Requests = new ObservableCollection<DistrictAccessRequestDto>(requests);
        }

        public bool Approve(long requestId)
        {
            try
            {
                _requestService.Approve(requestId);
                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to approve request. Error: {ex.Message}", ex);
            }
        }

        public bool Reject(long requestId, string reason)
        {
            try
            {
                _requestService.Reject(requestId, reason);
                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to reject request. Error: {ex.Message}", ex);
            }
        }
    }
}
