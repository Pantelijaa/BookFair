using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class ForumCommentDbRepository : IForumCommentRepository
    {
        private readonly IUnitOfWork _uow;

        public ForumCommentDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public long Insert(ForumComment comment)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            command.CommandText = @"
                INSERT INTO servicer_forum_comment (forum_id, author_id, author_city_id, content, creation_time)
                VALUES (@forumId, @authorId, @authorCityId, @content, @creationTime)
                RETURNING id";

            AddParameter(command, "@forumId", comment.Forum.Id);
            AddParameter(command, "@authorId", comment.Author.Id);
            AddParameter(command, "@authorCityId",
            comment.AuthorCity != null
            ? (object)comment.AuthorCity.Id
            : DBNull.Value);
            AddParameter(command, "@content", comment.Content);
            AddParameter(command, "@creationTime", comment.CreationTime);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public List<ForumComment> GetByForumId(Forum forum)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            command.CommandText = @"
                SELECT fc.id, fc.content, fc.creation_time,
                       au.id, au.username, au.password, au.name, au.surname, au.birthday,
                       c.id, c.name,
                       co.id, co.name, co.label
                FROM servicer_forum_comment fc
                JOIN users au ON fc.author_id = au.id
                LEFT JOIN city c ON fc.author_city_id = c.id
                LEFT JOIN country co ON c.country_id = co.id
                WHERE fc.forum_id = @forumId
                ORDER BY fc.creation_time ASC";

            AddParameter(command, "@forumId", forum.Id);

            using IDataReader reader = command.ExecuteReader();
            List<ForumComment> comments = new();
            while (reader.Read())
            {
                ServiceProvider author = new(reader.GetInt64(3), reader.GetString(4), reader.GetString(5), reader.GetString(6), reader.GetString(7), reader.GetDateTime(8));
                City? city = null;
                if (!reader.IsDBNull(9))
                {
                    Country country = new(reader.GetInt64(11), reader.GetString(12), reader.GetString(13));
                    city = new City(reader.GetInt64(9), reader.GetString(10), country);
                }
                ForumComment comment = new(reader.GetInt64(0), forum, author, city, reader.GetString(1), reader.GetDateTime(2));
                comments.Add(comment);
            }

            return comments;
        }

        private void AddParameter(IDbCommand command, string name, object value)
        {
            IDbDataParameter parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value;
            command.Parameters.Add(parameter);
        }
    }
}
