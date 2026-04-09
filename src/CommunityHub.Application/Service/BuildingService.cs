using CommunityHub.Application.Database.UnitOfWork;
using CommunityHub.Application.Domain;

namespace CommunityHub.Application.Service
{
    public class BuildingService : IBuildingService, IDisposable
    {
        private readonly BuildingUnitOfWork _uow;

        public BuildingService(BuildingUnitOfWork uow)
        {
            _uow = uow;
        }

        public List<Building> GetAllByManagerId(long managerId)
        {
            return _uow.BuildingDbRepository.GetAllByManagerId(managerId);
        }

        public void Register(Building building, long managerId)
        {
            _uow.BeginTransaction();
            try
            {
                building.Address.Id = _uow.AddressDbRepository.Insert(building.Address);
                
                long buildingId = _uow.BuildingDbRepository.Insert(building, managerId);
                
                foreach (var floor in building.Floors)
                {
                    long floorId = _uow.FloorDbRepository.Insert(floor, buildingId);
                    foreach (var apt in floor.Apartments)
                    {
                        _uow.ApartmentDbRepository.Insert(apt, floorId);
                    }
                }

                foreach (var img in building.Images)
                {
                    _uow.BuildingImageDbRepository.Insert(img, buildingId);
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
            return _uow.NeighborhoodDbRepository.GetNeighborhoodsByCityId(cityId);
        }

        public void Dispose()
        {
            _uow.Dispose();
        }
    }
}
