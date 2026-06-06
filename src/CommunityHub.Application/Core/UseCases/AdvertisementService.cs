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
            SendMatchNotificationsForExistingAds(advertisement, newId);

            return newId;// Vraćamo ID novog oglasa da bi UI mogao uradit rezervaciju termina
        }

        public List<AdvertisementDto> GetMatchingForAd(long advertisementId)
        {
            Advertisement? ad = _advertisementRepository.GetById(advertisementId);
            if (ad == null) return new List<AdvertisementDto>();  //vracamo praznu listu ako oglas ne postoji

            AdvertisementType oppositeType = ad.Type == AdvertisementType.Offering
                ? AdvertisementType.Requesting
                : AdvertisementType.Offering;

            
            List<Advertisement> matches = _advertisementRepository.GetMatchingAds( // ovde pozivamo metodu repozitorijuma koja pronalazi matching oglase
                ad.Category, oppositeType,
                ad.StartDate, ad.EndDate,
                ad.Building.Id, excludeId: advertisementId,
                excludeResidentId: ad.Resident.Id);

            return _mapper.Map<List<AdvertisementDto>>(matches); // mapiramo domenske objekte u DTO-e za UI sloj
        }

        [Transactional]
        public List<AdvertisementDto> GetActiveByBuildingId(long buildingId)
        {
            _advertisementRepository.ArchiveExpiredAds();// Osiguravamo da su svi oglasi koji su istekli arhivirani prije nego što ih prikažemo
            return _mapper.Map<List<AdvertisementDto>>(
                _advertisementRepository.GetActiveByBuildingId(buildingId));
        }

        [Transactional] //jer se radi UPDATE pa SELECT nad tim *izmenjenim oglasima
        public List<AdvertisementDto> GetAllArchivedInBuilding(long buildingId)
        {
            _advertisementRepository.ArchiveExpiredAds();
            return _mapper.Map<List<AdvertisementDto>>(
                _advertisementRepository.GetArchivedByBuildingId(buildingId));
        }

        //[Transactional]
        public void Archive(long advertisementId) // Spec 2.3: "Stanari mogu arhivirati svoje oglase."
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

            long offeringAdId = targetAd.Type == AdvertisementType.Offering
                     ? targetAdId
                     : myAdId;

            List<Timeslot> slots = _timeSlotRepository.GetAvailableByAdInDateRange(
                offeringAdId, intersectionStart, intersectionEnd);

            return _mapper.Map<List<TimeSlotDto>>(slots);
        }

        [Transactional]
        public void BookTimeslots(List<long> timeslotIds, long myAdvertisementId, long partnerAdvertisementId)
        {
            if (timeslotIds.Count == 0)
                throw new ArgumentException("Nije odabran nijedan termin.");

            _timeSlotRepository.BookTimeslots(timeslotIds, myAdvertisementId);

            var myAd = _advertisementRepository.GetById(myAdvertisementId);
            var partnerAd = _advertisementRepository.GetById(partnerAdvertisementId);
            if (myAd == null || partnerAd == null) return;

            // Notifikacija uvijek ide partneru (onaj ko NIJE zakazao)
            string myName = $"{myAd.Resident.Name} {myAd.Resident.Surname}";

            // Pronađi čiji su termini zauzeti (uvijek Offering strana)
            // Da bi poruka bila smislena — navedi opis oglasa od kojeg su termini
            var targetAdIds = _timeSlotRepository.GetAdvertisementIdsByTimeslotIds(timeslotIds);
            foreach (var targetAdId in targetAdIds.Distinct())
            {
                var targetAd = _advertisementRepository.GetById(targetAdId);
                if (targetAd == null) continue;

                // Primatelj notifikacije je PARTNER (ne booker)
                string message = $"Korisnik {myName} je rezervisao {timeslotIds.Count} " +
                                 $"termin(a) na oglasu \"{targetAd.Description}\".";

                var notification = new AdvertisementNotification(
                    id: 0,
                    residentId: partnerAd.Resident.Id,   // ← partner prima, ne booker
                    advertisementId: targetAdId,
                    message: message,
                    isRead: false,
                    createdAt: DateTime.Now
                );
                _notificationRepository.Insert(notification);
            }
        }

        // Spec 2.4: "Stanar može videti koji termini su rezervisani na njegovom oglasu."
        public List<BookedTimeslotDto> GetBookedTimeslotsForMyAd(long myAdvertisementId)
        {
            return _timeSlotRepository.GetBookedTimeslotsForAd(myAdvertisementId);
        }//ne treba mu mappiranje jer već vraća DTO-e iz repozitorijuma

        


        private List<Timeslot> GenerateTimeSlots(Advertisement advertisement, long savedAdId) // Treba nam ID snimljenog oglasa da bismo povezali termine sa tim oglasom
        {
            //novi objekat pravimo jer nam treba referenca na oglas sa ID-em koji je dodeljen nakon snimanja u bazu da
            //bismo mogli da povežemo termine sa tim oglasom (pri kreiranju nas id još nije poznat)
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

        private void SendMatchNotificationsForExistingAds(Advertisement newAd, long newAdId)
        {
            // Tražimo oglase koji su suprotnog tipa, iste kategorije,
            // preklapaju se datumima i nalaze se u istoj zgradi — per spec 2.6
            AdvertisementType oppositeType = newAd.Type == AdvertisementType.Offering
                ? AdvertisementType.Requesting
                : AdvertisementType.Offering;

            List<Advertisement> potentialMatches = _advertisementRepository.GetMatchingAds(
                newAd.Category, oppositeType,
                newAd.StartDate, newAd.EndDate,
                newAd.Building.Id,
                excludeId: newAdId,
                excludeResidentId: newAd.Resident.Id);

            foreach (var existingAd in potentialMatches)
            {
                // Spec 2.6: "Klikom na obaveštenje se otvara prikaz slobodnih termina podudarnog oglasa."
                // Poruka sadrži ID novog oglasa da bi UI mogao navigovati direktno na njega
                string typeLabel = newAd.Type == AdvertisementType.Offering ? "nudi" : "traži";
                string message = $"Pojavio se novi oglas koji {typeLabel} pomoć u kategoriji " +
                                 $"'{newAd.Category}' i poklapa se sa vašim oglasom. " +
                                 $"(ID oglasa: {newAdId})";

                var notification = new AdvertisementNotification(
                    id: 0,
                    residentId: existingAd.Resident.Id,
                    advertisementId: newAdId,    // ID novog oglasa — UI otvara njegove timeslotove
                    sourceAdId: existingAd.Id,      // Moj oglas — proslijeđujemo BookHelpWindow-u
                    message: message,
                    isRead: false,
                    createdAt: DateTime.Now
                );
                _notificationRepository.Insert(notification);
            }
        }
    }
}