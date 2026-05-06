using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Connections;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class ForumDbRepository : BaseDbRepository, IForumRepository
    {
        public ForumDbRepository(IDbSession dbSession) : base(dbSession) {}

        public long Insert(Forum forum)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO servicer_forum (creator_id, title, description, creation_time, status)
                VALUES (@creatorId, @title, @description, @creationTime, @status)
                RETURNING id");

            AddParameter(command, "@creatorId", forum.Creator.Id);
            AddParameter(command, "@title", forum.Title);
            AddParameter(command, "@description", forum.Description);
            AddParameter(command, "@creationTime", forum.CreationTime);
            AddParameter(command, "@status", (int)forum.Status);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public List<Forum> GetVisibleForums(long serviceProviderId)
        {
            return ReadForums(serviceProviderId, null, null);
        }

        public List<Forum> Search(string? titleQuery, string? descriptionQuery, long serviceProviderId)
        {
            return ReadForums(serviceProviderId, titleQuery, descriptionQuery);
        }

        public Forum? GetById(long forumId, long serviceProviderId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT f.id, f.title, f.description, f.creation_time, f.status,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday
                FROM servicer_forum f
                JOIN users u ON f.creator_id = u.id
                WHERE f.id = @forumId
                  AND (f.status = 0 OR f.creator_id = @serviceProviderId)");

            AddParameter(command, "@forumId", forumId);
            AddParameter(command, "@serviceProviderId", serviceProviderId);

            using IDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return ReadForum(reader);
        }

        public void Update(Forum forum)
        {
            IDbCommand command = CreateCommand("UPDATE servicer_forum SET status = @status WHERE id = @id");
            AddParameter(command, "@status", (int)forum.Status);
            AddParameter(command, "@id", forum.Id);
            command.ExecuteNonQuery();
        }

        private List<Forum> ReadForums(long serviceProviderId, string? titleQuery, string? descriptionQuery)
        {
            IDbCommand command = CreateCommand(@"
                SELECT f.id, f.title, f.description, f.creation_time, f.status,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday
                FROM servicer_forum f
                JOIN users u ON f.creator_id = u.id
                WHERE (f.status = 0 OR f.creator_id = @serviceProviderId)
                  AND LOWER(f.title) LIKE LOWER(@titlePattern)
                  AND LOWER(f.description) LIKE LOWER(@descriptionPattern)
                ORDER BY f.creation_time DESC");

            AddParameter(command, "@serviceProviderId", serviceProviderId);
            AddParameter(command, "@titlePattern", CreateLikePattern(titleQuery));
            AddParameter(command, "@descriptionPattern", CreateLikePattern(descriptionQuery));

            using IDataReader reader = command.ExecuteReader();
            List<Forum> forums = new();
            while (reader.Read())
            {
                forums.Add(ReadForum(reader));
            }

            return forums;
        }

        private string CreateLikePattern(string? query)
        {
            return $"%{query ?? string.Empty}%";
        }

        private Forum ReadForum(IDataReader reader)
        {
            ServiceProvider creator = new(reader.GetInt64(5), reader.GetString(6), reader.GetString(7), reader.GetString(8), reader.GetString(9), reader.GetDateTime(10));
            return new Forum(reader.GetInt64(0), creator, reader.GetString(1), reader.GetString(2), reader.GetDateTime(3), (ForumStatus)reader.GetInt32(4));
        }
    }
}
