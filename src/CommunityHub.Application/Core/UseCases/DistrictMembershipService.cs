using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.UseCases
{
    public class DistrictMembershipService : IDistrictMembershipService 
    {
        private readonly IUnitOfWork _uow;
        private readonly DistrictMembershipDbRepository _districtMembershipRepo;
        private readonly IMapper _mapper;

        public DistrictMembershipService(IUnitOfWork uow, IMapper mapper, DistrictMembershipDbRepository districtMembershipRepo)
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
