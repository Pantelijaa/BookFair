namespace CommunityHub.Application.Core.Domain
{
    public class ForumComment
    {
        public long Id { get; private set; }
        public Forum Forum { get; private set; }
        public ServiceProvider Author { get; private set; }
        public City? AuthorCity { get; private set; }
        public string Content { get; private set; }
        public DateTime CreationTime { get; private set; }
        public List<CommentReaction> Reactions { get; private set; }

        public ForumComment(long id, Forum forum, ServiceProvider author, City? authorCity, string content, DateTime creationTime)
        {
            Id = id;
            Forum = forum;
            Author = author;
            AuthorCity = authorCity;
            Content = content;
            CreationTime = creationTime;
            Reactions = new List<CommentReaction>();
        }

        public ForumComment(Forum forum, ServiceProvider author, City? authorCity, string content)
        {
            Id = 0;
            Forum = forum;
            Author = author;
            AuthorCity = authorCity;
            Content = content;
            CreationTime = DateTime.Now;
            Reactions = new List<CommentReaction>();
        }

        public void AddReaction(CommentReaction reaction)
        {
            Reactions.Add(reaction);
        }

        public int GetLikeCount() => Reactions.Count(r => r.Type == ReactionType.Like);
        public int GetDislikeCount() => Reactions.Count(r => r.Type == ReactionType.Dislike);
    }
}
