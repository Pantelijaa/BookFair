namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ICommentReactionRepository
    {
        CommentReaction? GetReaction(long commentId, long currentServiceProviderId);
        long Insert(CommentReaction reaction);
        void Update(CommentReaction reaction);
        void Delete(long reactionId);
        List<CommentReaction> GetByCommentId(ForumComment comment);
    }
}
