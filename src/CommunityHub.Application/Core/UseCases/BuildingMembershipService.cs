using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using AutoMapper;
using CommunityHub.Application.Core.Attributes;
using System.Diagnostics;

namespace CommunityHub.Application.Core.UseCases
{
    public class BuildingMembershipService : IBuildingMembershipService
    {
        private readonly IBuildingMembershipRepository _membershipRepo;
        private readonly IBuildingService _buildingService;
        private readonly IMapper _mapper;

        public BuildingMembershipService(
            IBuildingMembershipRepository membershipRepo,
            IBuildingService buildingService,
            IMapper mapper)
        {
            _membershipRepo = membershipRepo;
            _buildingService = buildingService;
            _mapper = mapper;
        }

        [Transactional]
        public void AddResidentToBuilding(AddResidentToBuildingDto dto)
        {
            int? floorNumber = _buildingService.GetApartmentFloorNumber(dto.BuildingId, dto.ApartmentNumber);

            if (floorNumber == null)
            {
                throw new InvalidOperationException($"Apartment {dto.ApartmentNumber} not found in building {dto.BuildingId}.");
            }
            if (IsApartmentOccupied(dto.BuildingId, dto.ApartmentNumber))
            {
                throw new InvalidOperationException($"Apartment {dto.ApartmentNumber} in building {dto.BuildingId} is already occupied.");
            }
            var resident = new User(dto.ResidentId, string.Empty, string.Empty);
            var building = new Building(dto.BuildingId, null!, null!, null!, null!, 0, new List<Floor>(), new List<BuildingImage>());

            var membership = new BuildingMembership(resident, building, floorNumber.Value, dto.ApartmentNumber);

            _membershipRepo.Insert(membership);
        }

        public List<BuildingMembershipDto> GetResidentsInBuilding(long buildingId)
        {
            return _mapper.Map<List<BuildingMembershipDto>>(_membershipRepo.GetAllByBuildingId(buildingId));

        }

        public bool IsApartmentOccupied(long buildingId, int apartmentNumber)
        {
            return _membershipRepo.IsApartmentOccupied(buildingId, apartmentNumber);
        }

        public int GetResidentCount(long buildingId)
        {
            return _membershipRepo.CountByBuildingId(buildingId);
        }

        // Spec 2.3: da bi stanar vidio u kojim zgradama je clan i mogao odabrati tablu za prikaz oglasa
        public List<ResidentMembershipDto> GetMembershipsByResident(long residentId)
        {
            List<BuildingMembership> memberships = _membershipRepo.GetAllByUserId(residentId);
            return memberships.Select(m => new ResidentMembershipDto
            {
                BuildingId = m.Building.Id,
                BuildingAddress = $"{m.Building.Address?.Street} {m.Building.Address?.Number}",
                ApartmentNumber = m.ApartmentNumber
            }).ToList();
        }
    }
}
