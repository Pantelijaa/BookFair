using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class EventDbRepository : BaseDbRepository, IEventRepository
    {
        public EventDbRepository(IDbSession dbSession) : base(dbSession)
        {
        }

        /// <summary>
        /// Kreira novi događaj i njegove stavke, vraća ID kreiranog događaja.
        /// </summary>
        public long Insert(Event ev, List<EventItem> items)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO district_event (organizer_citizen_id, district_id, title, description, date, start_time, duration, min_volunteers, status)
                VALUES (@organizerCitizenId, @districtId, @title, @description, @date, @startTime, @duration, @minVolunteers, @status)
                RETURNING id");

            AddParameter(command, "@organizerCitizenId", ev.OrganizerCitizenId);
            AddParameter(command, "@districtId", ev.DistrictId);
            AddParameter(command, "@title", ev.Title);
            AddParameter(command, "@description", ev.Description);
            // Npgsql 10: DATE column expects DateOnly, TIME expects TimeOnly
            AddParameter(command, "@date", DateOnly.FromDateTime(ev.Date));
            AddParameter(command, "@startTime", TimeOnly.FromTimeSpan(ev.StartTime));
            AddParameter(command, "@duration", ev.Duration);
            AddParameter(command, "@minVolunteers", ev.MinVolunteers);
            AddParameter(command, "@status", ev.Status.ToString());

            long eventId = Convert.ToInt64(command.ExecuteScalar());

            foreach (var item in items)
            {
                IDbCommand itemCmd = CreateCommand(@"
                    INSERT INTO district_event_item (event_id, name)
                    VALUES (@eventId, @name)");
                AddParameter(itemCmd, "@eventId", eventId);
                AddParameter(itemCmd, "@name", item.Name);
                itemCmd.ExecuteNonQuery();
            }

            return eventId;
        }

        /// <summary>
        /// Vraća događaj sa svim stavkama i prijavama po ID-u.
        /// </summary>
        public Event? GetById(long eventId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT e.id, e.organizer_citizen_id, e.district_id, e.title, e.description,
                       e.date, e.start_time, e.duration, e.min_volunteers, e.status,
                       ei.id AS item_id, ei.name AS item_name, ei.assigned_citizen_id,
                       ea.id AS app_id, ea.citizen_id AS app_citizen_id, ea.was_present
                FROM district_event e
                LEFT JOIN district_event_item ei ON ei.event_id = e.id
                LEFT JOIN district_event_application ea ON ea.event_id = e.id
                WHERE e.id = @eventId");

            AddParameter(command, "@eventId", eventId);
            return ReadSingleEventWithChildren(command);
        }

        /// <summary>
        /// Vraća sve događaje kvarta sa stavkama i prijavama.
        /// </summary>
        public List<Event> GetByDistrictId(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT e.id, e.organizer_citizen_id, e.district_id, e.title, e.description,
                       e.date, e.start_time, e.duration, e.min_volunteers, e.status,
                       ei.id AS item_id, ei.name AS item_name, ei.assigned_citizen_id,
                       ea.id AS app_id, ea.citizen_id AS app_citizen_id, ea.was_present
                FROM district_event e
                LEFT JOIN district_event_item ei ON ei.event_id = e.id
                LEFT JOIN district_event_application ea ON ea.event_id = e.id
                WHERE e.district_id = @districtId
                ORDER BY e.date, e.start_time");

            AddParameter(command, "@districtId", districtId);
            return ReadEventList(command);
        }

        /// <summary>
        /// Ažurira status događaja.
        /// </summary>
        public void UpdateStatus(long eventId, EventStatus status)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE district_event SET status = @status WHERE id = @eventId");
            AddParameter(command, "@status", status.ToString());
            AddParameter(command, "@eventId", eventId);
            command.ExecuteNonQuery();
        }

        private Event? ReadSingleEventWithChildren(IDbCommand command)
        {
            var events = ReadEventList(command);
            return events.FirstOrDefault();
        }

        private List<Event> ReadEventList(IDbCommand command)
        {
            var eventMap = new Dictionary<long, Event>();
            var itemMap = new Dictionary<long, EventItem>();
            var appMap = new Dictionary<long, EventApplication>();
            var order = new List<long>();

            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                long eventId = Convert.ToInt64(reader["id"]);
                if (!eventMap.TryGetValue(eventId, out var ev))
                {
                    ev = MapEvent(reader);
                    eventMap[eventId] = ev;
                    order.Add(eventId);
                }

                if (reader["item_id"] != DBNull.Value)
                {
                    long itemId = Convert.ToInt64(reader["item_id"]);
                    if (!itemMap.ContainsKey(itemId))
                    {
                        var item = MapEventItem(reader);
                        itemMap[itemId] = item;
                        ev.RequiredItems.Add(item);
                    }
                }

                if (reader["app_id"] != DBNull.Value)
                {
                    long appId = Convert.ToInt64(reader["app_id"]);
                    if (!appMap.ContainsKey(appId))
                    {
                        var app = MapApplication(reader);
                        appMap[appId] = app;
                        ev.Applications.Add(app);
                    }
                }
            }

            return order.Select(id => eventMap[id]).ToList();
        }

        private Event MapEvent(IDataReader reader)
        {
            // Handle both "Cancelled" and "Canceled" spellings from database
            string statusStr = reader["status"].ToString()!;
            if (statusStr == "Canceled")
                statusStr = "Cancelled";

            var status = Enum.Parse<EventStatus>(statusStr, ignoreCase: true);

            // Npgsql 10: DATE → DateOnly, TIME → TimeOnly, INTERVAL → TimeSpan
            var dateRaw = reader["date"];
            DateTime eventDate = dateRaw is DateOnly d
                ? d.ToDateTime(TimeOnly.MinValue)
                : Convert.ToDateTime(dateRaw);

            var startTimeRaw = reader["start_time"];
            TimeSpan startTime = startTimeRaw is TimeOnly t
                ? t.ToTimeSpan()
                : (TimeSpan)startTimeRaw;

            var ev = new Event(
                Convert.ToInt64(reader["organizer_citizen_id"]),
                Convert.ToInt64(reader["district_id"]),
                reader["title"].ToString()!,
                reader["description"].ToString()!,
                eventDate,
                startTime,
                (TimeSpan)reader["duration"],
                Convert.ToInt32(reader["min_volunteers"]),
                new List<EventItem>()
            );
            SetEventId(ev, Convert.ToInt64(reader["id"]));
            SetEventStatus(ev, status);
            return ev;
        }

        private EventItem MapEventItem(IDataReader reader)
        {
            long eventId = Convert.ToInt64(reader["id"]);
            var item = new EventItem(eventId, reader["item_name"].ToString()!);
            SetEventItemId(item, Convert.ToInt64(reader["item_id"]));
            if (reader["assigned_citizen_id"] != DBNull.Value)
                item.AssignToCitizen(Convert.ToInt64(reader["assigned_citizen_id"]));
            return item;
        }

        private EventApplication MapApplication(IDataReader reader)
        {
            long citizenId = Convert.ToInt64(reader["app_citizen_id"]);
            long eventId = Convert.ToInt64(reader["id"]);
            var app = new EventApplication(citizenId, eventId, new List<long>());
            SetApplicationId(app, Convert.ToInt64(reader["app_id"]));
            if (reader["was_present"] != DBNull.Value)
                app.MarkAttendance(Convert.ToBoolean(reader["was_present"]));
            return app;
        }

        private void SetEventId(Event ev, long id)
        {
            typeof(Event).GetProperty("Id")!.SetValue(ev, id);
        }

        private void SetEventStatus(Event ev, EventStatus status)
        {
            typeof(Event).GetProperty("Status")!.SetValue(ev, status);
        }

        private void SetEventItemId(EventItem item, long id)
        {
            typeof(EventItem).GetProperty("Id")!.SetValue(item, id);
        }

        private void SetApplicationId(EventApplication app, long id)
        {
            typeof(EventApplication).GetProperty("Id")!.SetValue(app, id);
        }
    }
}