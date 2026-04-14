using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.API.Dtos;
using AutoMapper;

namespace CommunityHub.Application.Core.UseCases
{
    public class NeighborhoodService : INeighborhoodService
    {
        private readonly IUnitOfWork _uow;
        private readonly INeighborhoodRepository _neighborhoodRepo;
        private readonly IMapper _mapper;

        public NeighborhoodService(IUnitOfWork uow, INeighborhoodRepository neighborhoodRepo, IMapper mapper)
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
