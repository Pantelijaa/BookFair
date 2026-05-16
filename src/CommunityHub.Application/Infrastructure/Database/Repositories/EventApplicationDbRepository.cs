using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class EventApplicationDbRepository : BaseDbRepository, IEventApplicationRepository
    {
        public EventApplicationDbRepository(IDbSession dbSession) : base(dbSession)
        {
        }

        /// <summary>
        /// Kreira novu prijavu na događaj i njene odabrane stavke.
        /// </summary>
        public long Insert(EventApplication application)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO district_event_application (citizen_id, event_id)
                VALUES (@citizenId, @eventId)
                RETURNING id");

            AddParameter(command, "@citizenId", application.CitizenId);
            AddParameter(command, "@eventId", application.EventId);

            long applicationId = Convert.ToInt64(command.ExecuteScalar());

            foreach (var itemId in application.SelectedItemIds)
            {
                IDbCommand itemCmd = CreateCommand(@"
                    INSERT INTO district_event_application_item (application_id, event_item_id)
                    VALUES (@applicationId, @itemId)");
                AddParameter(itemCmd, "@applicationId", applicationId);
                AddParameter(itemCmd, "@itemId", itemId);
                itemCmd.ExecuteNonQuery();
            }

            return applicationId;
        }

        /// <summary>
        /// Vraća sve prijave za dati događaj.
        /// </summary>
        public List<EventApplication> GetByEventId(long eventId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT ea.id, ea.citizen_id, ea.event_id, ea.was_present,
                       eai.event_item_id
                FROM district_event_application ea
                LEFT JOIN district_event_application_item eai ON eai.application_id = ea.id
                WHERE ea.event_id = @eventId");

            AddParameter(command, "@eventId", eventId);
            return ReadApplicationsGrouped(command);
        }

        /// <summary>
        /// Vraća prijavu građanina za određeni događaj.
        /// </summary>
        public EventApplication? GetByCitizenAndEvent(long citizenId, long eventId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT ea.id, ea.citizen_id, ea.event_id, ea.was_present,
                       eai.event_item_id
                FROM district_event_application ea
                LEFT JOIN district_event_application_item eai ON eai.application_id = ea.id
                WHERE ea.citizen_id = @citizenId AND ea.event_id = @eventId");

            AddParameter(command, "@citizenId", citizenId);
            AddParameter(command, "@eventId", eventId);
            return ReadApplicationsGrouped(command).FirstOrDefault();
        }

        /// <summary>
        /// Ažurira stavke prijave (briše stare, dodaje nove).
        /// </summary>
        public void UpdateItemAssignments(long applicationId, List<long> selectedItemIds)
        {
            IDbCommand deleteCmd = CreateCommand(@"
                DELETE FROM district_event_application_item WHERE application_id = @applicationId");
            AddParameter(deleteCmd, "@applicationId", applicationId);
            deleteCmd.ExecuteNonQuery();

            foreach (var itemId in selectedItemIds)
            {
                IDbCommand insertCmd = CreateCommand(@"
                    INSERT INTO district_event_application_item (application_id, event_item_id)
                    VALUES (@applicationId, @itemId)");
                AddParameter(insertCmd, "@applicationId", applicationId);
                AddParameter(insertCmd, "@itemId", itemId);
                insertCmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Beleži prisustvo volontera.
        /// </summary>
        public void UpdateAttendance(long applicationId, bool wasPresent)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE district_event_application SET was_present = @wasPresent WHERE id = @applicationId");
            AddParameter(command, "@wasPresent", wasPresent);
            AddParameter(command, "@applicationId", applicationId);
            command.ExecuteNonQuery();
        }

        private List<EventApplication> ReadApplicationsGrouped(IDbCommand command)
        {
            var appMap = new Dictionary<long, EventApplication>();
            var order = new List<long>();

            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                long appId = Convert.ToInt64(reader["id"]);
                if (!appMap.TryGetValue(appId, out var app))
                {
                    app = new EventApplication(
                        Convert.ToInt64(reader["citizen_id"]),
                        Convert.ToInt64(reader["event_id"]),
                        new List<long>()
                    );
                    typeof(EventApplication).GetProperty("Id")!.SetValue(app, appId);
                    if (reader["was_present"] != DBNull.Value)
                        app.MarkAttendance(Convert.ToBoolean(reader["was_present"]));
                    appMap[appId] = app;
                    order.Add(appId);
                }

                if (reader["event_item_id"] != DBNull.Value)
                    app.SelectedItemIds.Add(Convert.ToInt64(reader["event_item_id"]));
            }

            return order.Select(id => appMap[id]).ToList();
        }
    }
}