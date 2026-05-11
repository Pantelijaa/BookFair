using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class DistrictCitizenStatisticsService : IDistrictStatisticsService
    {
        private readonly IMapper _mapper;
        private readonly IDistrictStatisticsRepository _districtStatisticsRepo;
        List<DistrictStatisticsDto> GetCitizenStatisticsByCoordinatorId(long coordinatorId) { 
            return _mapper.Map<List<DistrictStatisticsDto>>(_districtStatisticsRepo.GetCitizenStatisticsByCoordinatorId(coordinatorId));
        }
    }
}
