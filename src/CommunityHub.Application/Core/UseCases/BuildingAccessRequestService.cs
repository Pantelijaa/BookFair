using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Application.Core.UseCases
{
    public class BuildingAccessRequestService : IBuildingAccessRequestService, IDisposable
    {
        private readonly IUnitOfWork _uow;
        private readonly BuildingAccessRequestDbRepository _buildingAccessRequestRepo;
        private readonly BuildingDbRepository _buildingRepo;

        public BuildingAccessRequestService(
            IUnitOfWork uow, 
            BuildingAccessRequestDbRepository buildingAccessRequestRepo,
            BuildingDbRepository buildingRepo)
        {
            _uow = uow;
            _buildingAccessRequestRepo = buildingAccessRequestRepo;
            _buildingRepo = buildingRepo;
        }

        public List<BuildingAccessRequest> GetRequestsForManager(long managerId)
        {
            return _buildingAccessRequestRepo.GetAllByManagerId(managerId);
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
