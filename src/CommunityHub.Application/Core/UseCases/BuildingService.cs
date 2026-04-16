using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using AutoMapper;

namespace CommunityHub.Application.Core.UseCases
{
    public class BuildingService : IBuildingService
    {
        private readonly IUnitOfWork _uow;
        private readonly IBuildingRepository _buildingRepo;
        private readonly IApartmentRepository _apartmentRepo;
        private readonly IMapper _mapper;

        public BuildingService(
            IUnitOfWork uow, 
            IBuildingRepository buildingRepo, 
            IApartmentRepository apartmentRepo,
            IMapper mapper)
        {
            _uow = uow;
            _buildingRepo = buildingRepo;
            _apartmentRepo = apartmentRepo;
            _mapper = mapper;
        }

        public List<Building> GetAllByManagerId(long managerId)
        {
            throw new NotImplementedException();
            //return _buildingRepo.GetAllByManagerId(managerId);
        }

        public List<BuildingDto> GetAll(string? addressFilter, string? neighborhoodFilter, string? cityFilter, string? countryFilter)
        {
            return _mapper.Map<List<BuildingDto>>(_buildingRepo.GetAll(addressFilter, neighborhoodFilter, cityFilter, countryFilter));
        }

        public Building GetById(long id)
        {
            return _buildingRepo.GetById(id)
                ?? throw new InvalidOperationException("Building not found.");
        }

        public int? GetApartmentFloorNumber(long buildingId, int apartmentNumber)
        {
            return _apartmentRepo.GetFloorNumber(buildingId, apartmentNumber);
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
    }
}