using CommunityHub.Application.API.Public;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using AutoMapper;

namespace CommunityHub.Application.Core.UseCases
{
    public class BuildingMembershipService : IBuildingMembershipService
    {
        private readonly IUnitOfWork _uow;
        private readonly IBuildingMembershipRepository _membershipRepo;
        private readonly IBuildingService _buildingService;
        private readonly IMapper _mapper;

        public BuildingMembershipService(
            IUnitOfWork uow, 
            IBuildingMembershipRepository membershipRepo,
            IBuildingService buildingService,
            IMapper mapper)
        {
            _uow = uow;
            _membershipRepo = membershipRepo;
            _buildingService = buildingService;
            _mapper = mapper;
        }

        public void AddResidentToBuilding(AddResidentToBuildingDto dto)
        {
            _uow.BeginTransaction();
            try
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
                _uow.Commit();
            }
            catch
            {
                _uow.Rollback();
                throw;
            }
        }

        public List<BuildingMembershipDto> GetResidentsInBuilding(long buildingId)
        {
            return _mapper.Map<List<BuildingMembershipDto>>(_membershipRepo.GetAllByBuildingId(buildingId));

        }

        public bool IsApartmentOccupied(long buildingId, int apartmentNumber)
        {
            return _membershipRepo.IsApartmentOccupied(buildingId, apartmentNumber);
        }
    }
}
