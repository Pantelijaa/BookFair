using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDistrictStatisticsRepository
    {
        public List<DistrictCitizenStatistics> GetCitizenStatisticsByCoordinatorId(long coordinatorId);
    }
}
