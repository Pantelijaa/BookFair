using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IMeetingRepository
    {
        List<Meeting> GetByDistrictId(long districtId);
        Meeting? GetById(long meetingId);
    }
}