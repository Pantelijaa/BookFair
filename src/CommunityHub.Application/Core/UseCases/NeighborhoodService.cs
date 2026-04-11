using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Collections.Generic;

namespace CommunityHub.Application.Core.UseCases
{
    public class NeighborhoodService : INeighborhoodService
    {
        private readonly IUnitOfWork _uow;
        private readonly NeighborhoodDbRepository _neighborhoodRepo;

        public NeighborhoodService(IUnitOfWork uow, NeighborhoodDbRepository neighborhoodRepo)
        {
            _uow = uow;
            _neighborhoodRepo = neighborhoodRepo;
        }

        public List<Neighborhood> GetNeighborhoodsByCityId(long cityId)
        {
            return _neighborhoodRepo.GetNeighborhoodsByCityId(cityId);
        }

        public void Dispose()
        {
            _uow.Dispose();
        }
    }
}
}
