namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IForumCommentRepository
    {
        long Insert(ForumComment comment);
        List<ForumComment> GetByForumId(Forum forum);
    }
}
