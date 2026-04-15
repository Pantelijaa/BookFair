namespace CommunityHub.Application.Core.Domain
{
    public class CommentReaction
    {
        public long Id { get; private set; }
        public ForumComment Comment { get; private set; }
        public ServiceProvider Author { get; private set; }
        public ReactionType Type { get; private set; }

        public CommentReaction(long id, ForumComment comment, ServiceProvider author, ReactionType type)
        {
            Id = id;
            Comment = comment;
            Author = author;
            Type = type;
        }

        public CommentReaction(ForumComment comment, ServiceProvider author, ReactionType type)
        {
            Id = 0;
            Comment = comment;
            Author = author;
            Type = type;
        }

        public void ChangeType(ReactionType newType)
        {
            Type = newType;
        }
    }
}
