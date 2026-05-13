using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IEventApplicationRepository
    {
        long Insert(EventApplication application);
        List<EventApplication> GetByEventId(long eventId);
        EventApplication? GetByCitizenAndEvent(long citizenId, long eventId);
        void UpdateItemAssignments(long applicationId, List<long> selectedItemIds);
        void UpdateAttendance(long applicationId, bool wasPresent);
    }
}