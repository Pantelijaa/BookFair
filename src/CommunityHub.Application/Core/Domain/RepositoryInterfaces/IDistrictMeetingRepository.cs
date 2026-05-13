using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDistrictMeetingRepository
    {
        List<DistrictMeeting> GetByDistrictId(long districtId);
        DistrictMeeting? GetById(long meetingId);
        long Insert(DistrictMeeting meeting);
        void Update(DistrictMeeting meeting);
        List<DistrictMeeting> GetByCoordinatorId(long coordinatorId);
    }
}
