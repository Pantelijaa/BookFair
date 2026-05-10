using System;
using System.Collections.Generic;
using System.Text;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDistrictStatisticsRepository
    {
        public List<DistrictCitizenStatisticsDto> GetCitizenStatisticsByCoordinatorId(long coordinatorId);
    }
}
