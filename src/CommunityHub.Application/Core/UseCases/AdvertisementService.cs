using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class AdvertisementService : IAdvertisementService
    {
        private readonly IAdvertisementRepository _advertisementRepository;
        private readonly ITimeSlotRepository _timeSlotRepository;
        private readonly IMapper _mapper;

        // Termini u trajanju od jednog sata od 16h do 20h (4 termina po danu)
        private static readonly TimeOnly SlotStart = new(16, 0);
        private static readonly TimeOnly SlotEnd = new(20, 0);
        private static readonly TimeSpan SlotDuration = TimeSpan.FromHours(1);

        public AdvertisementService(IAdvertisementRepository advertisementRepository,
                                    ITimeSlotRepository timeSlotRepository,
                                    IMapper mapper)
        {
            _advertisementRepository = advertisementRepository;
            _timeSlotRepository = timeSlotRepository;
            _mapper = mapper;
        }

        [Transactional]
        public long Create(CreateAdvertisementDto dto)
        {
            Advertisement advertisement = _mapper.Map<Advertisement>(dto);
            long newId = _advertisementRepository.Insert(advertisement);

            List<Timeslot> slots = GenerateTimeSlots(advertisement, newId);
            _timeSlotRepository.InsertMany(slots);

            return newId;
        }

        public List<AdvertisementDto> GetMatchingForAd(long advertisementId)
        {
            Advertisement? ad = _advertisementRepository.GetById(advertisementId);
            if (ad == null) return new List<AdvertisementDto>();

            AdvertisementType oppositeType = ad.Type == AdvertisementType.Offering
                ? AdvertisementType.Requesting
                : AdvertisementType.Offering;

            List<Advertisement> matches = _advertisementRepository.GetMatchingAds(
                ad.Category, oppositeType,
                ad.StartDate, ad.EndDate,
                ad.Building.Id, excludeId: advertisementId,
                excludeResidentId: ad.Resident.Id);

            return _mapper.Map<List<AdvertisementDto>>(matches);
        }

        public List<AdvertisementDto> GetActiveByBuildingId(long buildingId)
        {
            _advertisementRepository.ArchiveExpiredAds();
            return _mapper.Map<List<AdvertisementDto>>(
                _advertisementRepository.GetActiveByBuildingId(buildingId));
        }

        [Transactional]
        public List<AdvertisementDto> GetAllArchivedInBuilding(long buildingId)
        {
            _advertisementRepository.ArchiveExpiredAds();
            return _mapper.Map<List<AdvertisementDto>>(
                _advertisementRepository.GetArchivedByBuildingId(buildingId));
        }

        [Transactional]
        public void Archive(long advertisementId)
        {
            _advertisementRepository.UpdateStatus(advertisementId, AdvertisementStatus.Archived);
        }

        // 2.4 

        public List<TimeSlotDto> GetAvailableTimeSlotsForMatchingAd(long targetAdId, long myAdId)
        {
            Advertisement? myAd = _advertisementRepository.GetById(myAdId);
            Advertisement? targetAd = _advertisementRepository.GetById(targetAdId);

            if (myAd == null || targetAd == null)
                return new List<TimeSlotDto>();

            // Odbrambena provjera , ne prikazuj termine arhiviranih oglasa
            if (myAd.Status != AdvertisementStatus.Active ||
                targetAd.Status != AdvertisementStatus.Active)
                return new List<TimeSlotDto>();

            // Presek opsega: termini moraju biti u opsegu mog oglasa
            DateOnly intersectionStart = myAd.StartDate > targetAd.StartDate
                ? myAd.StartDate : targetAd.StartDate;
            DateOnly intersectionEnd = myAd.EndDate < targetAd.EndDate
                ? myAd.EndDate : targetAd.EndDate;

            if (intersectionStart > intersectionEnd)
                return new List<TimeSlotDto>();

            List<Timeslot> slots = _timeSlotRepository.GetAvailableByAdInDateRange(
                targetAdId, intersectionStart, intersectionEnd);

            return _mapper.Map<List<TimeSlotDto>>(slots);
        }

        [Transactional]
        public void BookTimeslots(List<long> timeslotIds, long myAdvertisementId)
        {
            if (timeslotIds.Count == 0)
                throw new ArgumentException("Nije odabran nijedan termin.");

            _timeSlotRepository.BookTimeslots(timeslotIds, myAdvertisementId);
        }

        public List<BookedTimeslotDto> GetBookedTimeslotsForMyAd(long myAdvertisementId)
        {
            return _timeSlotRepository.GetBookedTimeslotsForAd(myAdvertisementId);
        }

        // Generisanje termina 

        private List<Timeslot> GenerateTimeSlots(Advertisement advertisement, long savedAdId)
        {
            Advertisement adRef = new(
                savedAdId, advertisement.Resident, advertisement.Building,
                advertisement.Description, advertisement.StartDate, advertisement.EndDate,
                advertisement.Category, advertisement.Type, advertisement.Status,
                new List<Timeslot>());

            var slots = new List<Timeslot>();
            for (DateOnly day = advertisement.StartDate; day <= advertisement.EndDate; day = day.AddDays(1))
            {
                TimeOnly current = SlotStart;
                while (current < SlotEnd)
                {
                    TimeOnly end = current.Add(SlotDuration);
                    slots.Add(new Timeslot(adRef, day, current, end));
                    current = end;
                }
            }
            return slots;
        }
    }
}