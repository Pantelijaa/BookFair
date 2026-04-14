using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Collections.Generic;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using AutoMapper;

namespace CommunityHub.Application.Core.UseCases
{
    public class NeighborhoodService : INeighborhoodService
    {
        private readonly IUnitOfWork _uow;
        private readonly NeighborhoodDbRepository _neighborhoodRepo;
        private readonly IMapper _mapper;

        public NeighborhoodService(IUnitOfWork uow, NeighborhoodDbRepository neighborhoodRepo, IMapper mapper)
        {
            _uow = uow;
            _neighborhoodRepo = neighborhoodRepo;
            _mapper = mapper;
        }

        public List<NeighborhoodDto> GetNeighborhoodsByCityId(long cityId)
        {
            return _mapper.Map<List<NeighborhoodDto>>(_neighborhoodRepo.GetNeighborhoodsByCityId(cityId));
        }

    }
}
