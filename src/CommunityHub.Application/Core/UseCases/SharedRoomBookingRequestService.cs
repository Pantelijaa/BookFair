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
        public void ApproveSingleDayRequestForDate(long requestId, DateOnly date)
        {
            SharedRoomBookingRequest request = _sharedRoomBookingRequestRepository.GetById(requestId)
                ?? throw new InvalidOperationException("Request not found");

            request.ApproveSingleDayRequestOnNewDate(date);

            _sharedRoomBookingRequestRepository.Update(request);

            SharedRoomBooking booking = GenerateBooking(request);
            _sharedRoomBookingRepository.Insert(booking);
        }

        [Transactional]
        public void ChangeDatesForMultiDayRequest(long requestId, DateOnly newStartDate, DateOnly newEndDate)
        {
            SharedRoomBookingRequest request = _sharedRoomBookingRequestRepository.GetById(requestId)
                ?? throw new InvalidOperationException("Request not found");
            request.ProposeNewDates(newStartDate, newEndDate);
            _sharedRoomBookingRequestRepository.Update(request);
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

        //2.5

        [Transactional]
        public long CreateRequest(long sharedRoomId, long residentId, DateOnly startDate, DateOnly endDate)
        {
            //Dobavljanje prostorije iz baze (WPF aplikacija mora znati o kojoj sobi se radi)
            SharedRoom room = _sharedRoomRepository.GetById(sharedRoomId)
                ?? throw new InvalidOperationException("Prostorija nije pronađena.");

            // Konstruktor validira datume

            var residentShell = new User(residentId, string.Empty, string.Empty);

            var request = new SharedRoomBookingRequest(
                id: 0,
                sharedRoom: room,
                resident: residentShell,
                startDate: startDate,
                endDate: endDate,
                status: SharedRoomBookingRequestStatus.Pending
            );

            //Prosledjivanje kreiranog objekta u repozitorijum i uzimanje generisanog ID
            long newId = _sharedRoomBookingRequestRepository.Insert(request);

            // Auto-logika odmah po kreiranju 
            if (room.IsMultipleDaysRent())
                AutoApproveMultiDayRequestIfAvailable(newId, startDate, endDate);
            else if (room.IsSingleDayRent())
                AutoRejectSingleDayRequestIfNotAvailable(newId, startDate, endDate);

            return newId; //Vraćanje ID nazad ViewModel-u
        }

        public List<ResidentBookingRequestDto> GetAllByResident(long residentId)
        {
            List<SharedRoomBookingRequest> requests = _sharedRoomBookingRequestRepository.GetAllByResidentId(residentId);

            return requests.Select(r => new ResidentBookingRequestDto
            {
                Id = r.Id,
                RoomId = r.SharedRoom.Id,
                RoomName = r.SharedRoom.Name,
                RentType = r.SharedRoom.RentType.ToString(),
                StartDate = r.StartDate.ToString("dd.MM.yyyy"),
                EndDate = r.EndDate.ToString("dd.MM.yyyy"),
                Status = r.Status.ToString(),
                // tačan datum se prikazuje samo za single-day odobrene zahtjeve.
                // U tom slučaju StartDate == EndDate == odobreni dan.
                ApprovedDate = (r.Status == SharedRoomBookingRequestStatus.Approved && r.SharedRoom.IsSingleDayRent())
                                ? r.StartDate.ToString("dd.MM.yyyy") : null
            }).ToList();
        }
        //Stanar može otkazati zahtjeve dok su 'na čekanju' ili 'na čekanju – promena termina'
        public void Cancel(long requestId)
        {
            SharedRoomBookingRequest request =
                _sharedRoomBookingRequestRepository.GetById(requestId)
                ?? throw new InvalidOperationException("Zahtjev nije pronađen.");

            if (request.Status != SharedRoomBookingRequestStatus.Pending
                && request.Status != SharedRoomBookingRequestStatus.DateChange)
                throw new InvalidOperationException(
                    "Zahtjev se može otkazati samo dok je 'na čekanju' ili 'na čekanju – promena termina'.");

            _sharedRoomBookingRequestRepository.Delete(requestId);
        }
        // Stanar prihvata promenu termina – status se vraća na 'na čekanju'
        // Nakon toga se odmah pokušava auto-approve (multi-day slučaj)
        [Transactional]
        public void AcceptDateChange(long requestId)
        {
            SharedRoomBookingRequest request =
                _sharedRoomBookingRequestRepository.GetById(requestId)
                ?? throw new InvalidOperationException("Zahtjev nije pronađen.");

            if (request.Status != SharedRoomBookingRequestStatus.DateChange)
                throw new InvalidOperationException(
                    "Promena termina se može prihvatiti samo za zahtjev sa statusom 'na čekanju – promena termina'.");

            // Vraća status na Pending
            request.Approve(); // privremeno – odmah ispod Update pa auto-logika prepiše ako treba
            // Koristimo direktno Pending, ne Approved:
            var pending = new SharedRoomBookingRequest(
                id: request.Id,
                sharedRoom: request.SharedRoom,
                resident: request.Resident,
                startDate: request.StartDate,
                endDate: request.EndDate,
                status: SharedRoomBookingRequestStatus.Pending
            );
            _sharedRoomBookingRequestRepository.Update(pending);

            // pokušava auto-approve za multi-day prostorije
            AutoApproveMultiDayRequestIfAvailable(requestId, request.StartDate, request.EndDate);
        }
    }
}
