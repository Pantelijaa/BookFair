using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class AdvertisementNotificationDbRepository : BaseDbRepository, IAdvertisementNotificationRepository
    {
        public AdvertisementNotificationDbRepository(IDbSession dbSession) : base(dbSession) { }

        public void Insert(AdvertisementNotification notification)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO advertisement_notification
                    (resident_id, advertisement_id, message, is_read, created_at)
                VALUES
                    (@resident_id, @advertisement_id, @message, FALSE, NOW());");

            AddParameter(command, "@resident_id", notification.ResidentId);
            AddParameter(command, "@advertisement_id", notification.AdvertisementId);
            AddParameter(command, "@message", notification.Message);
            command.ExecuteNonQuery();
        }

        public List<AdvertisementNotification> GetUnreadByResident(long residentId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, resident_id, advertisement_id, message, is_read, created_at
                FROM   advertisement_notification
                WHERE  resident_id = @resident_id
                  AND  is_read     = FALSE
                ORDER  BY created_at DESC;");

            AddParameter(command, "@resident_id", residentId);
            return ReadList(command, MapRow);
        }

        public void MarkAsRead(long notificationId)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE advertisement_notification
                SET    is_read = TRUE
                WHERE  id = @id;");

            AddParameter(command, "@id", notificationId);
            command.ExecuteNonQuery();
        }

        
        public int GetUnreadCount(long residentId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT COUNT(*) FROM advertisement_notification
                WHERE  resident_id = @resident_id AND is_read = FALSE;");

            AddParameter(command, "@resident_id", residentId);
            var result = command.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }


        // Helper method to map a data record to an AdvertisementNotification object
        private static AdvertisementNotification MapRow(IDataReader reader)
        {
            return new AdvertisementNotification(
                id: Convert.ToInt64(reader["id"]),
                residentId: Convert.ToInt64(reader["resident_id"]),
                advertisementId: Convert.ToInt64(reader["advertisement_id"]),
                message: reader["message"].ToString()!,
                isRead: Convert.ToBoolean(reader["is_read"]),
                createdAt: Convert.ToDateTime(reader["created_at"])
            );
        }
    }
}