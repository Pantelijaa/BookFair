using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IEventItemRepository
    {
        List<EventItem> GetByEventId(long eventId);
        void AssignCitizen(long itemId, long citizenId);
    }
}