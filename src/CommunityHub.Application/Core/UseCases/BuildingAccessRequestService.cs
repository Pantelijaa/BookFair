using AutoMapper;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Application.Core.UseCases
{
    public class BuildingAccessRequestService : IBuildingAccessRequestService
    {
        private readonly IUnitOfWork _uow;
        private readonly BuildingAccessRequestDbRepository _buildingAccessRequestRepo;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public BuildingAccessRequestService(
            IUnitOfWork uow,
            BuildingAccessRequestDbRepository buildingAccessRequestRepo,
            IUserService userService,
            IMapper mapper)
        {
            _uow = uow;
            _buildingAccessRequestRepo = buildingAccessRequestRepo;
            _userService = userService;
            _mapper = mapper;
        }

        public List<BuildingAccessRequestDto> GetRequestsForManager(long managerId)
        {
            if (!_userService.IsManager(managerId))
            {
                throw new UnauthorizedAccessException("User is not a Building Manager.");
            }

            return _mapper.Map<List<BuildingAccessRequestDto>>(_buildingAccessRequestRepo.GetAllByManagerId(managerId));
        }

        public void ApproveRequest(long requestId)
        {
            BuildingAccessRequest request = _buildingAccessRequestRepo.GetById(requestId)
                ?? throw new InvalidOperationException("Request not found.");

            if (!IsPending(request))
            {
                throw new InvalidOperationException("Request is not pending.");
            }

            request.Approve();

            _buildingAccessRequestRepo.Update(request);
        }

        public void RejectRequest(long requestId, string reason)
        {
            BuildingAccessRequest request = _buildingAccessRequestRepo.GetById(requestId)
                ?? throw new InvalidOperationException("Request not found.");

            if (!IsPending(request))
            {
                throw new InvalidOperationException("Request is not pending.");
            }

            request.Reject(reason);

            _buildingAccessRequestRepo.Update(request);
        }


        public bool IsPending(BuildingAccessRequest request)
        {
            return request.Status == AccessRequestStatus.Pending;
        }
    }
}
