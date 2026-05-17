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

        // termini u trajanju od jednog sata od 16h do 20h
        // Definisano ovde kako bi se lako moglo promeniti bez diranja ostatka koda
        private static readonly TimeOnly SlotStart = new TimeOnly(16, 0);
        private static readonly TimeOnly SlotEnd = new TimeOnly(20, 0);
        private static readonly TimeSpan SlotDuration = TimeSpan.FromHours(1);

        public AdvertisementService(IAdvertisementRepository advertisementRepository,
            ITimeSlotRepository timeSlotRepository, IMapper mapper)
        {
            _advertisementRepository = advertisementRepository;
            _timeSlotRepository = timeSlotRepository;
            _mapper = mapper;
        }

        [Transactional]
        public long Create(CreateAdvertisementDto dto)
        {
            // Mapiramo DTO na domain objekat (validacija datuma je unutar konstruktora)
            Advertisement advertisement = _mapper.Map<Advertisement>(dto);

            // Cuvamo oglas u bazi i dobijamo ID
            long newId = _advertisementRepository.Insert(advertisement);

            // Sistem ce automatski kreirati slobodne termine na osnovu zadatog opsega datuma
            List<Timeslot> slots = GenerateTimeSlots(advertisement, newId);
            _timeSlotRepository.InsertMany(slots);

            return newId;
        }

        public List<AdvertisementDto> GetMatchingForAd(long advertisementId)
        {
            // sistem automatski pretrazuje postojece oglase i izlistava stanaru one u kojima se kategorije podudaraju i navedeni opsezi datuma preklapaju
            Advertisement? ad = _advertisementRepository.GetById(advertisementId);
            if (ad == null) return new List<AdvertisementDto>();

            // Tražimo oglase suprotnog tipa (Offering, Requesting)
            AdvertisementType oppositeType = ad.Type == AdvertisementType.Offering
                ? AdvertisementType.Requesting
                : AdvertisementType.Offering;

            List<Advertisement> matches = _advertisementRepository.GetMatchingAds(
                ad.Category, oppositeType, ad.StartDate, ad.EndDate, ad.Building.Id, excludeId: advertisementId);

            return _mapper.Map<List<AdvertisementDto>>(matches);
        }

        public List<AdvertisementDto> GetActiveByBuildingId(long buildingId)
        {
            // Oglasi koji su istekli automatski dobijaju status arhiviran
            // Arhiviramo istekle pre nego sto ih prikazujemo
            _advertisementRepository.ArchiveExpiredAds();

            List<Advertisement> ads = _advertisementRepository.GetActiveByBuildingId(buildingId);
            return _mapper.Map<List<AdvertisementDto>>(ads);
        }

        [Transactional]
        public List<AdvertisementDto> GetAllArchivedInBuilding(long buildingId)
        {
            _advertisementRepository.ArchiveExpiredAds();
            List<Advertisement> archivedAdvertisements = _advertisementRepository.GetArchivedByBuildingId(buildingId);
            return _mapper.Map<List<AdvertisementDto>>(archivedAdvertisements);
        }

        [Transactional]
        public void Archive(long advertisementId)
        {
            // stanar moze arhivirati svoj oglas u bilo kom trenutku
            _advertisementRepository.UpdateStatus(advertisementId, AdvertisementStatus.Archived);
        }

        // 4 termina po danu: 16-17, 17-18, 18-19, 19-20
        private List<Timeslot> GenerateTimeSlots(Advertisement advertisement, long savedAdId)
        {
            Advertisement adRef = BuildAdReference(advertisement, savedAdId);
            var slots = new List<Timeslot>();

            for (DateOnly day = advertisement.StartDate; day <= advertisement.EndDate; day = day.AddDays(1))
                slots.AddRange(GenerateSlotsForDay(adRef, day));

            return slots;
        }

        private Advertisement BuildAdReference(Advertisement src, long savedAdId) =>
            new(savedAdId, src.Resident, src.Building, src.Description,
                src.StartDate, src.EndDate, src.Category, src.Type,
                src.Status, new List<Timeslot>());

        private List<Timeslot> GenerateSlotsForDay(Advertisement adRef, DateOnly day)
        {
            var slots = new List<Timeslot>();
            TimeOnly current = SlotStart;

            while (current < SlotEnd)
            {
                TimeOnly end = current.Add(SlotDuration);
                slots.Add(new Timeslot(adRef, day, current, end));
                current = end;
            }

            return slots;
        }
        //2.4

        public List<TimeSlotDto> GetAvailableTimeSlotsForMatchingAd(long targetAdId, long myAdId)
        {
            Advertisement? myAd = _advertisementRepository.GetById(myAdId);
            Advertisement? targetAd = _advertisementRepository.GetById(targetAdId);

            if (myAd == null || targetAd == null)
                return new List<TimeSlotDto>();

            DateOnly intersectionStart = myAd.StartDate > targetAd.StartDate
                ? myAd.StartDate : targetAd.StartDate;
            DateOnly intersectionEnd = myAd.EndDate < targetAd.EndDate
                ? myAd.EndDate : targetAd.EndDate;

            // Nema preseka, nema termina (ne bi smjelo da se dogodi jer su već filtrirana kao podudarni, ali odbrana od edge casea)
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

            // beleži se da je termin zauzet
            // Repozitorijum radi UPDATE WHERE is_available = TRUE za svaki termin.
            _timeSlotRepository.BookTimeslots(timeslotIds, myAdvertisementId);
        }

        //"za svaki oglas može videti listu zauzetih termin i koji oglasi su vezani za te termine"
        public List<BookedTimeslotDto> GetBookedTimeslotsForMyAd(long myAdvertisementId)
        {
            return _advertisementRepository.GetBookedTimeslotsForAd(myAdvertisementId);
        }
    }
}