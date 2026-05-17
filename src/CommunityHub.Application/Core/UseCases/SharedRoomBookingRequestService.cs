using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class SharedRoomBookingRequestService : ISharedRoomBookingRequestService
    {
        private readonly ISharedRoomBookingRequestRepository _sharedRoomBookingRequestRepository;
        private readonly IMapper _mapper;

        public SharedRoomBookingRequestService(ISharedRoomBookingRequestRepository sharedRoomBookingRequestRepository, IMapper mapper)
        {
            _sharedRoomBookingRequestRepository = sharedRoomBookingRequestRepository;
            _mapper = mapper;
        }

        public List<SharedRoomBookingRequestDTO> GetAllInBuilding(long buildingId)
        {
            List<SharedRoomBookingRequest> sharedRoomBookingRequests = _sharedRoomBookingRequestRepository.GetAllByBuildingId(buildingId);
            return _mapper.Map<List<SharedRoomBookingRequestDTO>>(sharedRoomBookingRequests);
        }

        private void AutoApproveMultiDayRequestIfAvailable(long requestId, DateOnly startDate, DateOnly endDate) 
        {
            SharedRoomBookingRequest request = _sharedRoomBookingRequestRepository.GetById(requestId) 
                ?? throw new InvalidOperationException("Request not found");

            bool isAvailable = false;// _sharedRoomBookingRequestRepository.IsRoomAvailable(request.RoomId, startDate, endDate);
            if (isAvailable)
            {
                request.Approve();
                _sharedRoomBookingRequestRepository.Update(request);
            }
        }
    }
}
