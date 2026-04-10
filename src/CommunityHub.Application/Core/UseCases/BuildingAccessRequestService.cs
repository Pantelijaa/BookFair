using AutoMapper;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Application.Core.UseCases
{
    public class BuildingAccessRequestService : IBuildingAccessRequestService, IDisposable
    {
        private readonly IUnitOfWork _uow;
        private readonly BuildingAccessRequestDbRepository _buildingAccessRequestRepo;
        private readonly IMapper _mapper;

        public BuildingAccessRequestService(
            IUnitOfWork uow, 
            BuildingAccessRequestDbRepository buildingAccessRequestRepo,
            IMapper mapper)
        {
            _uow = uow;
            _buildingAccessRequestRepo = buildingAccessRequestRepo;
            _mapper = mapper;
        }

        public List<BuildingAccessRequestDto> GetRequestsForManager(long managerId)
        {
            return _mapper.Map<List<BuildingAccessRequestDto>>(_buildingAccessRequestRepo.GetAllByManagerId(managerId));
        }

        public void AcceptRequest(long requestId, long managerId)
        {
            throw new NotImplementedException();
        }

        public void RejectRequest(long requestId, long managerId, string reason)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            _uow.Dispose();
        }
    }
}
