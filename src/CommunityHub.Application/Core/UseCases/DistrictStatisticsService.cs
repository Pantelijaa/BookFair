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
        public List<DistrictNeedsMeetingDto> GetDistrictIdsNeedingMeeting(long coordinatorId)
        {
            return _mapper.Map<List<DistrictNeedsMeetingDto>>(_districtStatisticsRepo.GetStatisticsForCoordinator(coordinatorId).Where(s => s.isMeetingNecessary() != null));
        }
    }
}
