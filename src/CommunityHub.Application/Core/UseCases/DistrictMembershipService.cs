using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Core.UseCases
{
    public class DistrictMembershipService : IDistrictMembershipService
    {
        private readonly IUnitOfWork _uow;
        private readonly IDistrictMembershipRepository _districtMembershipRepo;
        private readonly IMapper _mapper;

        public DistrictMembershipService(IUnitOfWork uow, IMapper mapper, IDistrictMembershipRepository districtMembershipRepo)
        {
            _uow = uow;
            _mapper = mapper;
            _districtMembershipRepo = districtMembershipRepo;
        }
        public List<DistrictMembershipDto> GetDistrictMembershipsByCoordinatorId(long coordinatorId)
        {
            return _mapper.Map<List<DistrictMembershipDto>>(_districtMembershipRepo.GetByCoordinatorId(coordinatorId));
        }

    }
}
