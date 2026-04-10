using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using AutoMapper;

namespace CommunityHub.Application.Core.UseCases
{
    public class BuildingService : IBuildingService, IDisposable
    {
        private readonly IUnitOfWork _uow;
        private readonly BuildingDbRepository _buildingRepo;
        private readonly AddressDbRepository _addressRepo;
        private readonly FloorDbRepository _floorRepo;
        private readonly ApartmentDbRepository _apartmentRepo;
        private readonly BuildingImageDbRepository _buildingImageRepo;
        private readonly NeighborhoodDbRepository _neighborhoodRepo;
        private readonly IMapper _mapper;

        public BuildingService(
            IUnitOfWork uow, 
            BuildingDbRepository buildingRepo, 
            AddressDbRepository addressRepo,
            FloorDbRepository floorRepo,
            ApartmentDbRepository apartmentRepo,
            BuildingImageDbRepository buildingImageRepo,
            NeighborhoodDbRepository neighborhoodRepo,
            IMapper mapper)
        {
            _uow = uow;
            _buildingRepo = buildingRepo;
            _addressRepo = addressRepo;
            _floorRepo = floorRepo;
            _apartmentRepo = apartmentRepo;
            _buildingImageRepo = buildingImageRepo;
            _neighborhoodRepo = neighborhoodRepo;
            _mapper = mapper;
        }

        public List<Building> GetAllByManagerId(long managerId)
        {
            throw new NotImplementedException();
            //return _buildingRepo.GetAllByManagerId(managerId);
        }

        public void Register(RegisterBuildingDto dto, long managerId)
        {
            _uow.BeginTransaction();
            try
            {
                Building building = _mapper.Map<Building>(dto);

                building.Address.Id = _addressRepo.Insert(building.Address);
                long buildingId = _buildingRepo.Insert(building, managerId);
                
                foreach (var floor in building.Floors)
                {
                    long floorId = _floorRepo.Insert(floor, buildingId);
                    foreach (var apt in floor.Apartments)
                    {
                        _apartmentRepo.Insert(apt, floorId);
                    }
                }

                foreach (var img in building.Images)
                {
                    _buildingImageRepo.Insert(img, buildingId);
                }

                _uow.Commit();
            }
            catch
            {
                _uow.Rollback();
                throw;
            }
        }

        public List<Neighborhood> GetNeighborhoodsByCityId(long cityId)
        {
            return _neighborhoodRepo.GetNeighborhoodsByCityId(cityId);
        }

        public void Dispose()
        {
            _uow.Dispose();
        }
    }
}