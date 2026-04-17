using AutoMapper;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Application.Core.UseCases
{
    public class BuildingAccessRequestService : IBuildingAccessRequestService
    {
        private readonly IUnitOfWork _uow;
        private readonly IBuildingAccessRequestRepository _buildingAccessRequestRepo;
        private readonly IUserService _userService;
        private readonly IBuildingMembershipService _buildingMembershipService;
        private readonly IBuildingService _buildingService;
        private readonly IMapper _mapper;

        public BuildingAccessRequestService(
            IUnitOfWork uow,
            IBuildingAccessRequestRepository buildingAccessRequestRepo,
            IUserService userService,
            IBuildingMembershipService buildingMembershipService, IMapper mapper, IBuildingService buildingService)
        {
            _uow = uow;
            _buildingAccessRequestRepo = buildingAccessRequestRepo;
            _userService = userService;
            _buildingMembershipService = buildingMembershipService;
            _mapper = mapper;
            _buildingService = buildingService;
        }

        public List<BuildingAccessRequestDto> GetRequestsForManager(long managerId)
        {
            if (!_userService.IsManager(managerId))
            {
                throw new UnauthorizedAccessException("User is not a Building Manager.");
            }

            return _mapper.Map<List<BuildingAccessRequestDto>>(_buildingAccessRequestRepo.GetAllByManagerId(managerId));
        }

        public List<BuildingAccessRequestDto> GetRequestsForResident(long residentId)
        {
            if (!_userService.IsResident(residentId))
            {
                throw new UnauthorizedAccessException("User is not a Resident.");
            }

            return _mapper.Map<List<BuildingAccessRequestDto>>(_buildingAccessRequestRepo.GetAllByResidentId(residentId));
        }

        public void ApproveRequest(long requestId)
        {
            _uow.BeginTransaction();
            try
            {
                BuildingAccessRequest request = _buildingAccessRequestRepo.GetById(requestId)
                    ?? throw new InvalidOperationException("Request not found.");

                if (!IsPending(request.Id))
                {
                    throw new InvalidOperationException("Request is not pending.");
                }

                request.Approve();

                var addResidentDto = new AddResidentToBuildingDto
                {
                    ResidentId = request.Resident.Id,
                    BuildingId = request.Building.Id,
                    ApartmentNumber = request.ApartmentNumber
                };
                
                _buildingMembershipService.AddResidentToBuilding(addResidentDto);
                
                _buildingAccessRequestRepo.Update(request);

                _uow.Commit();
            }
            catch
            {
                _uow.Rollback();
                throw;
            }
        }

        public void RejectRequest(long requestId, string reason)
        {
            _uow.BeginTransaction();
            try
            {
                BuildingAccessRequest request = _buildingAccessRequestRepo.GetById(requestId)
                    ?? throw new InvalidOperationException("Request not found.");

                if (!IsPending(request.Id))
                {
                    throw new InvalidOperationException("Request is not pending.");
                }

                request.Reject(reason);

                _buildingAccessRequestRepo.Update(request);

                _uow.Commit();
            }
            catch
            {
                _uow.Rollback();
                throw;
            }
        }

        public bool IsPending(long requestId)
        {
            BuildingAccessRequest request = _buildingAccessRequestRepo.GetById(requestId)
                ?? throw new InvalidOperationException("Request not found.");

            return request.Status == BuildingAccessRequestStatus.Pending;
        }

        public void CreateRequest(long residentId, long buildingId, int apartmentNumber)
        {

            User resident = _userService.GetById(residentId)
                ?? throw new InvalidOperationException("Resident not found.");

            Building building = _buildingService.GetById(buildingId)
                ?? throw new InvalidOperationException("Building not found.");

            BuildingAccessRequest request = new(resident, building, apartmentNumber);

            _buildingAccessRequestRepo.Insert(request);

        }

        public void CancelRequest(long requestId)
        {
            BuildingAccessRequest request = _buildingAccessRequestRepo.GetById(requestId)
                ?? throw new InvalidOperationException("Request not found.");

            if (request.Status != BuildingAccessRequestStatus.Pending)
                throw new InvalidOperationException("Only requests pending approval can be canceled.");

            _buildingAccessRequestRepo.Delete(requestId);
        }

    }
}
