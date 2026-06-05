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
        private readonly IAssemblyRepository _assemblyRepo;
        private readonly IApartmentRepository _apartmentRepo;
        private readonly IBuildingMembershipRepository _membershipRepo;

        public AssemblyService(
            IAssemblyRepository assemblyRepo,
            IApartmentRepository apartmentRepo,
            IBuildingMembershipRepository membershipRepo)
        {
            _assemblyRepo = assemblyRepo;
            _apartmentRepo = apartmentRepo;
            _membershipRepo = membershipRepo;
        }

        // Spec 2.8: "Za zgradu u kojoj ima članstvo, stanar može videti skupštine stanara:
        //            datum i vreme održavanja, teme, status."
        public List<AssemblyDto> GetAssembliesForBuilding(long buildingId, int apartmentNumber)
        {
            // Prvo proverimo i otkazemo one koje su prešle rok
            CancelUnconfirmedAssembliesApproachingDeadline();

            var assemblies = _assemblyRepo.GetAllByBuildingId(buildingId);

            // Ukupan broj stanova u zgradi (za prikaz procenta)
            int totalApartments = _membershipRepo.CountByBuildingId(buildingId);

            return assemblies.Select(a =>
            {
                // Da li je OVAJ stan odgovorio?
                var myResponse = a.ApartmentResponses
                    .FirstOrDefault(r => r.Apartment.Number == apartmentNumber);

                int acceptedCount = a.ApartmentResponses.Count(r => r.HasAccepted);

                return new AssemblyDto
                {
                    Id = a.Id,
                    ScheduledTime = a.ScheduledTime,
                    Status = a.Status.ToString(),
                    InitialThemes = a.InitialThemes.Select(t => t.Description).ToList(),
                    SuggestedThemes = a.SuggestedThemes.Select(t => new SuggestedThemeDto
                    {
                        Id = t.Id,
                        Description = t.Description,
                        SuggestedByName = t.SuggestedBy?.Name ?? "",
                        IsApproved = t.IsApproved
                    }).ToList(),
                    MyApartmentHasResponded = myResponse != null,
                    MyApartmentAccepted = myResponse?.HasAccepted ?? false,
                    TotalApartments = totalApartments,
                    AcceptedCount = acceptedCount
                };
            }).ToList();
        }

        // Spec 2.8: "Za skupštine sa statusom 'zakazana', stanar može prijaviti prisustvo,
        //            čime se beleži da je za njegov stan prijavljeno prisustvo."
        //           "Najkasnije 24h pred sastanak, stanar može prijaviti prisustvo ili ga otkazati."
        [Transactional]
        public void RegisterAttendance(RegisterAttendanceDto dto)
        {
            // Proveri da li je u međuvremenu prošao rok i otkaži je ako jeste
            CancelUnconfirmedAssembliesApproachingDeadline();

            var assemblies = _assemblyRepo.GetAllByBuildingId(dto.BuildingId);
            var assembly = assemblies.FirstOrDefault(a => a.Id == dto.AssemblyId)
                ?? throw new InvalidOperationException("Skupština nije pronađena.");

            var myMembership = _membershipRepo.GetAllByUserId(dto.UserId)
                .FirstOrDefault(m => m.Building.Id == dto.BuildingId)
                ?? throw new InvalidOperationException("Niste član ove zgrade.");

            long apartmentId = _apartmentRepo.GetIdByBuildingAndNumber(dto.BuildingId, myMembership.ApartmentNumber)
                ?? throw new InvalidOperationException("Stan nije pronađen u bazi.");

            int totalApartments = _membershipRepo.CountByBuildingId(dto.BuildingId);
            var apartment = new Apartment(apartmentId, null!, myMembership.ApartmentNumber);

            if (dto.IsAttending)
                assembly.RegisterAttendance(apartment, totalApartments);
            else
                assembly.CancelAttendance(apartment, totalApartments);

            _assemblyRepo.Update(assembly);
        }

        [Transactional]
        public void SuggestTheme(SuggestThemeDto dto)
        {
            var assemblies = _assemblyRepo.GetAllByBuildingId(dto.BuildingId); 
            var assembly = assemblies.FirstOrDefault(a => a.Id == dto.AssemblyId)
                ?? throw new InvalidOperationException("Skupština nije pronađena.");

            var user = new User(dto.UserId, string.Empty, string.Empty);

            assembly.SuggestTheme(dto.Description, user);

            _assemblyRepo.Update(assembly);
        }

        [Transactional]
        private void CancelUnconfirmedAssembliesApproachingDeadline()
        {
            var allAssemblies = _assemblyRepo.GetAll();
            foreach (var assembly in allAssemblies)
            {
                int total = _membershipRepo.CountByBuildingId(assembly.HeldAt.Id);
                assembly.CancelDueToLowAttendance(total);
                // Update samo ako je status promijenjen
                if (assembly.Status == AssemblyStatus.Canceled)
                    _assemblyRepo.Update(assembly);
            }
        }


    }
}