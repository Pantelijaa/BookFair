using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using System.CodeDom.Compiler;

namespace CommunityHub.Application.Core.UseCases
{
    public class SharedRoomBookingRequestService : ISharedRoomBookingRequestService
    {
        private readonly ISharedRoomBookingRequestRepository _sharedRoomBookingRequestRepository;
        private readonly ISharedRoomBookingRepository _sharedRoomBookingRepository;
        private readonly IMapper _mapper;

        public SharedRoomBookingRequestService(ISharedRoomBookingRequestRepository sharedRoomBookingRequestRepository, ISharedRoomBookingRepository sharedRoomBookingRepository, IMapper mapper)
        {
            _sharedRoomBookingRequestRepository = sharedRoomBookingRequestRepository;
            _sharedRoomBookingRepository = sharedRoomBookingRepository;
            _mapper = mapper;
        }

        public List<SharedRoomBookingRequestDTO> GetAllInBuilding(long buildingId)
        {
            List<SharedRoomBookingRequest> sharedRoomBookingRequests = _sharedRoomBookingRequestRepository.GetAllByBuildingId(buildingId);
            return _mapper.Map<List<SharedRoomBookingRequestDTO>>(sharedRoomBookingRequests);
        }

        public void Reject(long requestId)
        {
            SharedRoomBookingRequest request = _sharedRoomBookingRequestRepository.GetById(requestId) 
                ?? throw new InvalidOperationException("Request not found");
            request.Reject();
            _sharedRoomBookingRequestRepository.Update(request);
        }

        [Transactional]
        public void AutoApproveMultiDayRequestIfAvailable(long requestId, DateOnly startDate, DateOnly endDate) 
        {
            SharedRoomBookingRequest request = _sharedRoomBookingRequestRepository.GetById(requestId) 
                ?? throw new InvalidOperationException("Request not found");

            bool isAvailable = _sharedRoomBookingRepository.IsRoomAvailable(request.SharedRoom.Id, startDate, endDate);
            if (isAvailable)
            {
                request.Approve();
                _sharedRoomBookingRequestRepository.Update(request);
                SharedRoomBooking booking = GenerateBooking(request);
                _sharedRoomBookingRepository.Insert(booking);
            }
        }

        private SharedRoomBooking GenerateBooking(SharedRoomBookingRequest request)
        {
            return new SharedRoomBooking
            (
                sharedRoom: request.SharedRoom,
                startDate: request.StartDate,
                endDate: request.EndDate
            );
        }
    }
}
