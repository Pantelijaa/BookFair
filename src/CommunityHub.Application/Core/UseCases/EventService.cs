using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepo;
        private readonly IEventApplicationRepository _applicationRepo;
        private readonly IEventItemRepository _itemRepo;
        private readonly ICitizenRepository _citizenRepo;
        private readonly IMapper _mapper;

        public EventService(
            IEventRepository eventRepo,
            IEventApplicationRepository applicationRepo,
            IEventItemRepository itemRepo,
            ICitizenRepository citizenRepo,
            IMapper mapper)
        {
            _eventRepo = eventRepo;
            _applicationRepo = applicationRepo;
            _itemRepo = itemRepo;
            _citizenRepo = citizenRepo;
            _mapper = mapper;
        }

        /// <summary>
        /// Kreira novi događaj u kvartu čiji je građanin član.
        /// Vraća ID kreiranog događaja.
        /// </summary>
        [Transactional]
        public long Create(CreateEventDto dto)
        {
            ValidateEventDto(dto);

            var organizer = _citizenRepo.GetByIdWithAddress(dto.OrganizerCitizenId)
                ?? throw new InvalidOperationException("Organizator nije pronađen.");

            if (organizer.CurrentDistrictId != dto.DistrictId)
                throw new InvalidOperationException("Građanin može organizovati događaj samo u kvartu čiji je član.");

            var items = dto.RequiredItemNames
                .Select(name => new EventItem(0, name))
                .ToList();

            var ev = new Event(
                dto.OrganizerCitizenId,
                dto.DistrictId,
                dto.Title,
                dto.Description,
                dto.Date,
                dto.StartTime,
                dto.Duration,
                dto.MinVolunteers,
                items
            );

            return _eventRepo.Insert(ev, items);
        }

        /// <summary>
        /// Vraća sve događaje datog kvarta sa ažuriranim statusima.
        /// </summary>
        public List<EventDto> GetByDistrict(long districtId)
        {
            RefreshStatuses(districtId);
            var events = _eventRepo.GetByDistrictId(districtId);
            var dtos = _mapper.Map<List<EventDto>>(events);
            dtos.ForEach(EnrichWithOrganizerName);
            return dtos;
        }

        /// <summary>
        /// Osvežava statuse svih aktivnih događaja kvarta prema poslovnim pravilima.
        /// </summary>
        [Transactional]
        public void RefreshStatuses(long districtId)
        {
            var events = _eventRepo.GetByDistrictId(districtId);
            foreach (var ev in events)
            {
                var previousStatus = ev.Status;
                ev.UpdateStatus();
                if (ev.Status != previousStatus)
                    _eventRepo.UpdateStatus(ev.Id, ev.Status);
            }
        }

        /// <summary>
        /// Podnosi prijavu građanina na događaj u stanju "priprema".
        /// Građanin bira stavke koje donosi; prebacuje event u "zakazan" ako su ispunjeni uslovi.
        /// </summary>
        [Transactional]
        public void SubmitApplication(SubmitApplicationDto dto)
        {
            var ev = _eventRepo.GetById(dto.EventId)
                ?? throw new InvalidOperationException("Događaj nije pronađen.");

            if (ev.Status != EventStatus.Preparation)
                throw new InvalidOperationException("Prijave su moguće samo dok je događaj u stanju pripreme.");

            bool alreadyApplied = ev.Applications.Any(a => a.CitizenId == dto.CitizenId);
            if (alreadyApplied)
                throw new InvalidOperationException("Već ste prijavljeni na ovaj događaj.");

            AssignSelectedItemsToCitizen(dto.EventId, dto.CitizenId, dto.SelectedItemIds, ev.RequiredItems);

            var application = new EventApplication(dto.CitizenId, dto.EventId, dto.SelectedItemIds);
            _applicationRepo.Insert(application);

            var updatedEvent = _eventRepo.GetById(dto.EventId)!;
            updatedEvent.UpdateStatus();
            _eventRepo.UpdateStatus(updatedEvent.Id, updatedEvent.Status);
        }

        /// <summary>
        /// Vraća listu volontera za dati završeni događaj sa informacijom o prisustvu.
        /// </summary>
        public List<VolunteerAttendanceDto> GetVolunteers(long eventId)
        {
            var applications = _applicationRepo.GetByEventId(eventId);
            return applications.Select(BuildVolunteerAttendanceDto).ToList();
        }

        /// <summary>
        /// Beleži prisustvo volontera. Može da uradi samo organizator završenog događaja.
        /// </summary>
        [Transactional]
        public void RecordAttendance(RecordAttendanceDto dto)
        {
            var ev = _eventRepo.GetById(dto.EventId)
                ?? throw new InvalidOperationException("Događaj nije pronađen.");

            if (ev.OrganizerCitizenId != dto.OrganizerCitizenId)
                throw new InvalidOperationException("Samo organizator može da beleži prisustvo.");

            if (ev.Status != EventStatus.Finished)
                throw new InvalidOperationException("Prisustvo se može beležiti samo za završene događaje.");

            var application = _applicationRepo.GetByCitizenAndEvent(dto.VolunteerCitizenId, dto.EventId)
                ?? throw new InvalidOperationException("Volonter nije pronađen na ovom događaju.");

            _applicationRepo.UpdateAttendance(application.Id, dto.WasPresent);
        }

        private void ValidateEventDto(CreateEventDto dto)
        {
            if (dto.MinVolunteers <= 0)
                throw new ArgumentException("Minimalan broj volontera mora biti veći od 0.");

            if (!dto.RequiredItemNames.Any())
                throw new ArgumentException("Spisak potrebnih stvari ne sme biti prazan.");

            if (dto.Duration <= TimeSpan.Zero)
                throw new ArgumentException("Trajanje događaja mora biti veće od 0.");

            var eventDateTime = dto.Date.Add(dto.StartTime);
            if (eventDateTime <= DateTime.Now)
                throw new ArgumentException("Datum i vreme događaja moraju biti u budućnosti.");
        }

        private void AssignSelectedItemsToCitizen(long eventId, long citizenId, List<long> selectedItemIds, List<EventItem> eventItems)
        {
            foreach (var itemId in selectedItemIds)
            {
                var item = eventItems.FirstOrDefault(i => i.Id == itemId)
                    ?? throw new InvalidOperationException($"Stavka {itemId} ne pripada ovom događaju.");
                if (item.IsTaken())
                    throw new InvalidOperationException($"Stavka '{item.Name}' je već rezervisana od strane drugog volontera.");
                _itemRepo.AssignCitizen(itemId, citizenId);
            }
        }

        private void EnrichWithOrganizerName(EventDto dto)
        {
            var citizen = _citizenRepo.GetByIdWithAddress(dto.OrganizerCitizenId);
            if (citizen == null) return;
            dto.OrganizerName = $"{citizen.User.Name} {citizen.User.Surname}";
        }

        private VolunteerAttendanceDto BuildVolunteerAttendanceDto(EventApplication application)
        {
            var citizen = _citizenRepo.GetByIdWithAddress(application.CitizenId);
            return new VolunteerAttendanceDto
            {
                CitizenId = application.CitizenId,
                CitizenName = citizen != null
                    ? $"{citizen.User.Name} {citizen.User.Surname}"
                    : application.CitizenId.ToString(),
                WasPresent = application.WasPresent
            };
        }
    }
}