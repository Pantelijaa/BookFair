using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class DistrictStatisticsService : IDistrictStatisticsService
    {
        private readonly IMapper _mapper;
        private readonly IDistrictStatisticsRepository _districtStatisticsRepo;
        public DistrictStatisticsService(IMapper mapper, IDistrictStatisticsRepository districtStatisticsRepo)
        {
            _mapper = mapper;
            _districtStatisticsRepo = districtStatisticsRepo;
        }

        public List<DistrictStatisticsDto> GetStatisticsForCoordinator(long coordinatorId)
        {
            return _mapper.Map<List<DistrictStatisticsDto>>(_districtStatisticsRepo.GetStatisticsForCoordinator(coordinatorId));
        }
    }
}
