using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class EventItemDbRepository : BaseDbRepository, IEventItemRepository
    {
        public EventItemDbRepository(IDbSession dbSession) : base(dbSession)
        {
        }

        /// <summary>
        /// Vraća sve stavke događaja.
        /// </summary>
        public List<EventItem> GetByEventId(long eventId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, event_id, name, assigned_citizen_id
                FROM district_event_item
                WHERE event_id = @eventId");

            AddParameter(command, "@eventId", eventId);
            return ReadList(command, MapItem);
        }

        /// <summary>
        /// Dodeljuje stavku građaninu.
        /// </summary>
        public void AssignCitizen(long itemId, long citizenId)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE district_event_item SET assigned_citizen_id = @citizenId WHERE id = @itemId");
            AddParameter(command, "@citizenId", citizenId);
            AddParameter(command, "@itemId", itemId);
            command.ExecuteNonQuery();
        }

        private EventItem MapItem(IDataReader reader)
        {
            var item = new EventItem(
                Convert.ToInt64(reader["event_id"]),
                reader["name"].ToString()!
            );
            typeof(EventItem).GetProperty("Id")!.SetValue(item, Convert.ToInt64(reader["id"]));
            if (reader["assigned_citizen_id"] != DBNull.Value)
                item.AssignToCitizen(Convert.ToInt64(reader["assigned_citizen_id"]));
            return item;
        }
    }
}