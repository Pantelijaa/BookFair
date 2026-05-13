using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IEventRepository
    {
        long Insert(Event ev, List<EventItem> items);
        Event? GetById(long eventId);
        List<Event> GetByDistrictId(long districtId);
        void UpdateStatus(long eventId, EventStatus status);
    }
}