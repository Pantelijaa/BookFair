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
        private readonly ISharedRoomRepository _sharedRoomRepository;
        private readonly IMapper _mapper;

        public SharedRoomBookingRequestService(ISharedRoomBookingRequestRepository sharedRoomBookingRequestRepository, ISharedRoomBookingRepository sharedRoomBookingRepository, ISharedRoomRepository sharedRoomRepository, IMapper mapper)
        {
            _sharedRoomBookingRequestRepository = sharedRoomBookingRequestRepository;
            _sharedRoomBookingRepository = sharedRoomBookingRepository;
            _sharedRoomRepository = sharedRoomRepository;
            _mapper = mapper;
        }

        public List<SharedRoomBookingRequestDTO> GetAllInBuilding(long buildingId)
        {
            List<SharedRoomBookingRequest> sharedRoomBookingRequests = _sharedRoomBookingRequestRepository.GetAllByBuildingId(buildingId);
            return _mapper.Map<List<SharedRoomBookingRequestDTO>>(sharedRoomBookingRequests);
        }

        public List<DateRangeDto> GetRecommendedDays(long sharedRoomId, DateOnly startDate, DateOnly endDate)
        {
            List<DateRangeDto> result = new();
            SharedRoom sharedRoom = _sharedRoomRepository.GetById(sharedRoomId) 
                ?? throw new InvalidOperationException("Shared room not found");
            if (sharedRoom.IsSingleDayRent())
            {
                var freeDays = sharedRoom.GetFreeDaysInRange(startDate, endDate);
                result = freeDays.Select(date => new DateRangeDto { StartDate = date.ToString(), EndDate = date.ToString() }).ToList();
            } 
            else if (sharedRoom.IsMultipleDaysRent())
            {
                var nextRanges = sharedRoom.FindNextAvailableDates(startDate, endDate);
                result = nextRanges
                    .Select(r => new DateRangeDto
                    {
                        StartDate = r.StartDate.ToString("yyyy-MM-dd"),
                        EndDate = r.EndDate.ToString("yyyy-MM-dd")
                    })
                    .ToList();
            }
            return result;
        }

        [Transactional]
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

            bool isAvailable = _sharedRoomBookingRepository.IsRoomAvailableInWholeRange(request.SharedRoom.Id, startDate, endDate);
            if (isAvailable)
            {
                request.Approve();
                _sharedRoomBookingRequestRepository.Update(request);
                SharedRoomBooking booking = GenerateBooking(request);
                _sharedRoomBookingRepository.Insert(booking);
            }
        }

        [Transactional]
        public void AutoRejectSingleDayRequestIfNotAvailable(long requestId, DateOnly startDate, DateOnly endDate)
        {
            SharedRoomBookingRequest request = _sharedRoomBookingRequestRepository.GetById(requestId)
                ?? throw new InvalidOperationException("Request not found");
            SharedRoom sharedRoom = _sharedRoomRepository.GetById(request.SharedRoom.Id)
                ?? throw new InvalidOperationException("Shared room not found");
            var freeDays = sharedRoom.GetFreeDaysInRange(startDate, endDate);
            if (freeDays.Count == 0)
            {
                request.Reject();
                _sharedRoomBookingRequestRepository.Update(request);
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
