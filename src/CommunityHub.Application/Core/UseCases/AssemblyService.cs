using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.UseCases
{
    public class AssemblyService : IAssemblyService
    {
        private readonly IAssemblyRepository _assemblyRepository;
        private readonly IApartmentRepository _apartmentRepository;
        private readonly IBuildingManagerRepository _buildingManagerRepository;
        private readonly IMapper _mapper;
        private readonly IBuildingMembershipRepository _membershipRepository;

        public AssemblyService(
            IAssemblyRepository assemblyRepository,
            IApartmentRepository apartmentRepository,
            IBuildingManagerRepository buildingManagerRepository,
            IBuildingMembershipRepository membershipRepository,
            IMapper mapper)
        {
            _assemblyRepository = assemblyRepository;
            _apartmentRepository = apartmentRepository;
            _buildingManagerRepository = buildingManagerRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public List<AssemblyDto> GetAssembliesForBuilding(long buildingId, int apartmentNumber)
        // Spec 2.8: "Za zgradu u kojoj ima članstvo, stanar može videti skupštine stanara:
        //            datum i vreme održavanja, teme, status."
        // Prvo proverimo i otkazemo one koje su prešle rok
        {
            CancelUnconfirmedAssembliesApproachingDeadline(buildingId);

            var assemblies = _assemblyRepository.GetAllByBuildingId(buildingId);
            int totalApartments = _membershipRepository.CountByBuildingId(buildingId);

            return assemblies.Select(a =>
            {
                return new AssemblyDto
                {
                    Id = a.Id,
                    ScheduledTime = a.ScheduledTime,
                    Status = a.Status.ToString(),
                    HeldAtAddress = a.HeldAt?.Address?.ToString() ?? "", // Dodato jer kolegin novi DTO ovo traži
                    TotalApartments = totalApartments,

                    // Kolega koristi listu objekata InitalThemes (sa tipfelerom), a ne List<string>
                    InitalThemes = a.InitialThemes.Select(t => new InitialAssemblyThemeDto
                    {
                        Id = t.Id,
                        Description = t.Description
                    }).ToList(),

                    // Mapiranje u novu klasu koju je kolega uveo: SuggestedAssemblyThemeDto
                    SuggestedThemes = a.SuggestedThemes.Select(t => new SuggestedAssemblyThemeDto
                    {
                        Id = t.Id,
                        Description = t.Description,
                        SuggestedByName = t.SuggestedBy?.Name ?? "",
                        IsApproved = t.IsApproved
                    }).ToList(),

                    // Mapiranje odgovora stanara u novu klasu: ApartmentAssemblyResponseDto
                    // AssemblyItemViewModel na UI-ju koristi ove podatke da izračuna prisustvo
                    ApartmentResponses = a.ApartmentResponses.Select(r => new ApartmentAssemblyResponseDto
                    {
                        Id = r.Id,
                        HasAccepted = r.HasAccepted,
                        ApartmentId = r.Apartment?.Id ?? 0,
                        ApartmentNumber = r.Apartment?.Number ?? 0 // Proveri da li je u r.Apartment.Number tip int ili string, prilagodi ako treba sa Convert.ToInt32
                    }).ToList()
                };
            }).ToList();
        }

        public List<AssemblyDto> GetAssembliesForBuildingInRange(long buildingId, DateTime startDate, DateTime endDate)
        {
            CancelUnconfirmedAssembliesApproachingDeadline(buildingId);
            List<Assembly> assemblies = _assemblyRepository.GetAllByBuildingIdInRange(buildingId, startDate, endDate);
            List <AssemblyDto> assemblyDtos = _mapper.Map<List<AssemblyDto>>(assemblies);
            return assemblyDtos;
        }

        [Transactional]
        public List<AssemblyDto> GetAllForManager(long managerId)
        {
            List<Assembly> assemblies = _assemblyRepository.GetAllByManagerId(managerId);
            foreach (Assembly assembly in assemblies)
            {
                AutoApproveSuggestedThemeIfZeroAreApproved(assembly);
            }
            List<AssemblyDto> assemblyDtos = _mapper.Map<List<AssemblyDto>>(assemblies);
            return assemblyDtos;
        }

        [Transactional]
        public long Schedule(ScheduleAssemblyDto scheduleAssemblyDto)
        {
            BuildingManager manager = _buildingManagerRepository.GetById(scheduleAssemblyDto.ManagerId)
                    ?? throw new InvalidOperationException("Manager sa datim ID-em ne postoji.");

            if (manager.HasConflictingAssembly(scheduleAssemblyDto.ScheduledTime))
            {
                throw new InvalidOperationException("Nije moguće zakazati skupštinu: već postoji zakazana ili potvrđena skupština u isto vreme.");
            }

            Assembly assembly = _mapper.Map<Assembly>(scheduleAssemblyDto);
            assembly = _assemblyRepository.Insert(assembly);
            List<Apartment> apartments = _apartmentRepository.GetAllByBuildingId(scheduleAssemblyDto.BuildingId);
            List<ApartmentAssemblyResponse> apartmentAssemblyResponses = InitializeAllApartmentAssemblyResponse(apartments, assembly.Id);
            AddAllApartmentAssemblyResponses(assembly, apartmentAssemblyResponses);
            _assemblyRepository.Update(assembly);

            return assembly.Id;
         }
            // Spec 2.8: "Za skupštine sa statusom 'zakazana', stanar može prijaviti prisustvo,
            //            čime se beleži da je za njegov stan prijavljeno prisustvo."
            //           "Najkasnije 24h pred sastanak, stanar može prijaviti prisustvo ili ga otkazati."
        [Transactional]
        public void RegisterAttendance(RegisterAttendanceDto dto)
        {
            // Proveri da li je u međuvremenu prošao rok i otkaži je ako jeste
            CancelUnconfirmedAssembliesApproachingDeadline(dto.BuildingId);

            var assemblies = _assemblyRepository.GetAllByBuildingId(dto.BuildingId);
            var assembly = assemblies.FirstOrDefault(a => a.Id == dto.AssemblyId)
                ?? throw new InvalidOperationException("Skupština nije pronađena.");

            var myMembership = _membershipRepository.GetAllByUserId(dto.UserId)
                .FirstOrDefault(m => m.Building.Id == dto.BuildingId)
                ?? throw new InvalidOperationException("Niste član ove zgrade.");

            long apartmentId = _apartmentRepository.GetIdByBuildingAndNumber(dto.BuildingId, myMembership.ApartmentNumber)
                ?? throw new InvalidOperationException("Stan nije pronađen u bazi.");

            int totalApartments = _membershipRepository.CountByBuildingId(dto.BuildingId);
            var apartment = new Apartment(apartmentId, null!, myMembership.ApartmentNumber);

            if (dto.IsAttending)
                assembly.RegisterAttendance(apartment, totalApartments);
            else
                assembly.CancelAttendance(apartment, totalApartments);

            _assemblyRepository.Update(assembly);
        }

        [Transactional]
        public void SuggestTheme(SuggestThemeDto dto)
        {
            var assemblies = _assemblyRepository.GetAllByBuildingId(dto.BuildingId); 
            var assembly = assemblies.FirstOrDefault(a => a.Id == dto.AssemblyId)
                ?? throw new InvalidOperationException("Skupština nije pronađena.");

            var user = new User(dto.UserId, string.Empty, string.Empty);

            assembly.SuggestTheme(dto.Description, user);
            _assemblyRepository.Update(assembly);
        }

        [Transactional]
        public bool ApproveSuggestedTheme(long assemblyId, long themeId)
        {
            var assembly = _assemblyRepository.GetById(assemblyId)
                ?? throw new InvalidOperationException("Skupština nije pronađena.");
            bool result = assembly.ApproveSuggestedTheme(themeId);
            if (result)
                _assemblyRepository.Update(assembly);
            return result;
        }

        private List<ApartmentAssemblyResponse> InitializeAllApartmentAssemblyResponse(List<Apartment> apartments, long assemblyId)
        {
            List<ApartmentAssemblyResponse> apartmentAssemblyResponses = new List<ApartmentAssemblyResponse>();
            foreach (Apartment apartment in apartments)
            {
                ApartmentAssemblyResponse apartmentAssemblyResponse = new ApartmentAssemblyResponse
                (
                    hasAccepted: false,
                    assemblyId: assemblyId,
                    apartment: apartment
                );
                apartmentAssemblyResponses.Add(apartmentAssemblyResponse);
            }
            return apartmentAssemblyResponses;
        }

        private void AddAllApartmentAssemblyResponses(Assembly assembly, List<ApartmentAssemblyResponse> apartmentAssemblyResponses)
        {
            foreach (ApartmentAssemblyResponse apartmentAssemblyResponse in apartmentAssemblyResponses)
            {
                assembly.AddApartmentResponse(apartmentAssemblyResponse);
            }
        }

        private void AutoApproveSuggestedThemeIfZeroAreApproved(Assembly assembly)
        {
            if (assembly.IsWithinDay() && !assembly.IsAnySuggestedThemeApproved())
            {
                bool isApproved = assembly.AutoApproveFirstUnapprovedTheme();
                if (isApproved)
                    _assemblyRepository.Update(assembly);
            }
        }
        private void CancelUnconfirmedAssembliesApproachingDeadline(long buildingId)
        {
            var assemblies = _assemblyRepository.GetAllByBuildingId(buildingId);
            int total = _membershipRepository.CountByBuildingId(buildingId);

            foreach (var assembly in assemblies)
            {
                var statusBefore = assembly.Status;
                assembly.CancelDueToLowAttendance(total);
                if (assembly.Status != statusBefore)
                    _assemblyRepository.Update(assembly);
            }
        }


    }
}