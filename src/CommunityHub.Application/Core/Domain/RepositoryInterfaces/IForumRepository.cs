namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IForumRepository
    {
        long Insert(Forum forum);
        List<Forum> GetVisibleForums(long currentServiceProviderId);
        List<Forum> Search(string? titlePart, string? descriptionPart, long currentServiceProviderId);
        Forum? GetById(long forumId, long currentServiceProviderId);
        void Update(Forum forum);
    }
}
