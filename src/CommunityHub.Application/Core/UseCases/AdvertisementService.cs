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
        private readonly IAdvertisementNotificationRepository _notificationRepository;
        private readonly IMapper _mapper;

        // Termini u trajanju od jednog sata od 16h do 20h (4 termina po danu)
        private static readonly TimeOnly SlotStart = new(16, 0);
        private static readonly TimeOnly SlotEnd = new(20, 0);
        private static readonly TimeSpan SlotDuration = TimeSpan.FromHours(1);

        public AdvertisementService(IAdvertisementRepository advertisementRepository,
                                    ITimeSlotRepository timeSlotRepository,
                                    IAdvertisementNotificationRepository notificationRepository,
                                    IMapper mapper)
        {
            _advertisementRepository = advertisementRepository;
            _timeSlotRepository = timeSlotRepository;
            _notificationRepository = notificationRepository;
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

            // Spec 2.4: "Stanar prima obaveštenje kada neko odabere termine iz njegovog oglasa."
            // Pronalazimo termini koji su upravo rezervisani da bismo znali čiji su oglasi
            // i kreiramo notifikaciju vlasniku SVAKOG ciljnog oglasa.
            var bookerAd = _advertisementRepository.GetById(myAdvertisementId);
            if (bookerAd == null) return;

            // Grupišemo timeslotIds po advertisement_id ciljnog oglasa
            // (u praksi svi idu na isti targetAd jer UI bira jedan oglas po pozivu,
            // ali radimo opšto rješenje)
            var targetAdIds = _timeSlotRepository.GetAdvertisementIdsByTimeslotIds(timeslotIds);
            foreach (var targetAdId in targetAdIds.Distinct())
            {
                var targetAd = _advertisementRepository.GetById(targetAdId);
                if (targetAd == null) continue;

                string bookerName = $"{bookerAd.Resident.Name} {bookerAd.Resident.Surname}";
                string message = $"Korisnik {bookerName} je rezervisao {timeslotIds.Count} termin(a) na vašem oglasu \"{targetAd.Description}\".";

                var notification = new AdvertisementNotification(
                    id: 0,
                    residentId: targetAd.Resident.Id,
                    advertisementId: targetAdId,
                    message: message,
                    isRead: false,
                    createdAt: DateTime.Now
                );
                _notificationRepository.Insert(notification);
            }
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