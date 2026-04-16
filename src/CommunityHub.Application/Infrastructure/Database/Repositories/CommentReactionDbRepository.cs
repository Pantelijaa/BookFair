using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CommentReactionDbRepository : BaseDbRepository, ICommentReactionRepository
    {
        
        public CommentReactionDbRepository(IUnitOfWork uow) : base(uow) {}

        public CommentReaction? GetReaction(long commentId, long currentServiceProviderId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT cr.id, cr.type,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday
                FROM servicer_comment_reaction cr
                JOIN users u ON cr.author_id = u.id
                WHERE cr.comment_id = @commentId AND cr.author_id = @authorId");

            AddParameter(command, "@commentId", commentId);
            AddParameter(command, "@authorId", currentServiceProviderId);

            using IDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            ServiceProvider author = new(reader.GetInt64(2), reader.GetString(3), reader.GetString(4), reader.GetString(5), reader.GetString(6), reader.GetDateTime(7));
            Forum dummyForum = new(0, author, string.Empty, string.Empty, DateTime.Now, ForumStatus.Open);
            ForumComment dummyComment = new(commentId, dummyForum, author, null, string.Empty, DateTime.Now);
            return new CommentReaction(reader.GetInt64(0), dummyComment, author, (ReactionType)reader.GetInt32(1));
        }

        public long Insert(CommentReaction reaction)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO servicer_comment_reaction (comment_id, author_id, type)
                VALUES (@commentId, @authorId, @type)
                RETURNING id");

            AddParameter(command, "@commentId", reaction.Comment.Id);
            AddParameter(command, "@authorId", reaction.Author.Id);
            AddParameter(command, "@type", (int)reaction.Type);
            return Convert.ToInt64(command.ExecuteScalar());
        }

        public void Update(CommentReaction reaction)
        {
            IDbCommand command = CreateCommand("UPDATE servicer_comment_reaction SET type = @type WHERE id = @id");
            AddParameter(command, "@type", (int)reaction.Type);
            AddParameter(command, "@id", reaction.Id);
            command.ExecuteNonQuery();
        }

        public void Delete(long reactionId)
        {
            IDbCommand command = CreateCommand("DELETE FROM servicer_comment_reaction WHERE id = @id");
            AddParameter(command, "@id", reactionId);
            command.ExecuteNonQuery();
        }

        public List<CommentReaction> GetByCommentId(ForumComment comment)
        {
            IDbCommand command = CreateCommand(@"
                SELECT cr.id, cr.type,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday
                FROM servicer_comment_reaction cr
                JOIN users u ON cr.author_id = u.id
                WHERE cr.comment_id = @commentId");

            AddParameter(command, "@commentId", comment.Id);

            using IDataReader reader = command.ExecuteReader();
            List<CommentReaction> reactions = new();
            while (reader.Read())
            {
                ServiceProvider author = new(reader.GetInt64(2), reader.GetString(3), reader.GetString(4), reader.GetString(5), reader.GetString(6), reader.GetDateTime(7));
                reactions.Add(new CommentReaction(reader.GetInt64(0), comment, author, (ReactionType)reader.GetInt32(1)));
            }

            return reactions;
        }   
    }
}
