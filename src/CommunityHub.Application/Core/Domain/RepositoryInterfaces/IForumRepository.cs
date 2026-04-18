using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IForumRepository
    {
        List<Forum> GetVisibleForums(long serviceProviderId);
        List<Forum> Search(string? titleQuery, string? descriptionQuery, long serviceProviderId);
        Forum? GetById(long forumId, long serviceProviderId);
        long Insert(Forum forum);
        void Update(Forum forum);
    }
}
