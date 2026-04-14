using CommunityHub.Application.API.Public;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.Core.UseCases
{
    public class BuildingMembershipService : IBuildingMembershipService
    {
        private readonly IUnitOfWork _uow;
        private readonly BuildingMembershipDbRepository _membershipRepo;
        private readonly IBuildingService _buildingService;

        public BuildingMembershipService(
            IUnitOfWork uow, 
            BuildingMembershipDbRepository membershipRepo,
            IBuildingService buildingService)
        {
            _uow = uow;
            _membershipRepo = membershipRepo;
            _buildingService = buildingService;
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

        public bool IsApartmentOccupied(long buildingId, int apartmentNumber)
        {
            return _membershipRepo.IsApartmentOccupied(buildingId, apartmentNumber);
        }
    }
}
