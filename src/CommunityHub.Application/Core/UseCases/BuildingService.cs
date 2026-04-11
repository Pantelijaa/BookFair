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
        private readonly IMapper _mapper;

        public BuildingService(
            IUnitOfWork uow, 
            BuildingDbRepository buildingRepo, 
            IMapper mapper)
        {
            _uow = uow;
            _buildingRepo = buildingRepo;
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

                long buildingId = _buildingRepo.Insert(building, managerId);

                _uow.Commit();
            }
            catch
            {
                _uow.Rollback();
                throw;
            }
        }

        public void Dispose()
        {
            _uow.Dispose();
        }
    }
}