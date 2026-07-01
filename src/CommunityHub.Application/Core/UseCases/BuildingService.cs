using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using AutoMapper;
using CommunityHub.Application.Core.Attributes;

namespace CommunityHub.Application.Core.UseCases
{
    public class BuildingService : IBuildingService
    {
        private readonly IBuildingRepository _buildingRepo;
        private readonly IApartmentRepository _apartmentRepo;
        private readonly IFloorRepository _floorRepo;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public BuildingService(
            IBuildingRepository buildingRepo, 
            IApartmentRepository apartmentRepo,
            IFloorRepository floorRepo,
            IUserService userService,
            IMapper mapper)
        {
            _buildingRepo = buildingRepo;
            _apartmentRepo = apartmentRepo;
            _floorRepo = floorRepo;
            _userService = userService;
            _mapper = mapper;
        }

        public List<BuildingDto> GetAllByManagerId(long managerId)
        {
            if (!_userService.IsManager(managerId))
            {
                throw new UnauthorizedAccessException("User is not a manager.");
            }
            return _mapper.Map<List<BuildingDto>>(_buildingRepo.GetAllByManagerId(managerId));
        }

        public List<BuildingDto> GetAll(string? addressFilter, string? neighborhoodFilter, string? cityFilter, string? countryFilter)
        {
            return _mapper.Map<List<BuildingDto>>(_buildingRepo.GetAll(addressFilter, neighborhoodFilter, cityFilter, countryFilter));
        }

        public BuildingDto GetById(long id)
        {
            Building? building = _buildingRepo.GetById(id);
            if (building == null) {
            throw new InvalidOperationException("Building not found.");
            }
            return _mapper.Map<BuildingDto>(building);
            
        }

        public int? GetApartmentFloorNumber(long buildingId, int apartmentNumber)
        {
            return _apartmentRepo.GetFloorNumber(buildingId, apartmentNumber);
        }

        public List<FloorDto> GetAllFloorsInBuilding(long buildingId)
        {
            return _mapper.Map<List<FloorDto>>(_floorRepo.GetByBuildingId(buildingId));
        }

        [Transactional]
        public void Register(RegisterBuildingDto dto, long managerId)
        {
            Building building = _mapper.Map<Building>(dto);
            long buildingId = _buildingRepo.Insert(building, managerId);
        }
    }
}