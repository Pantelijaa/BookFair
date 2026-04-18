using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IForumService
    {
        void CreateForum(CreateForumDto dto, long serviceProviderId);
        List<ForumListItemDto> GetVisibleForums(long serviceProviderId);
        List<ForumListItemDto> Search(string? titleQuery, string? descriptionQuery, long serviceProviderId);
        ForumDetailsDto? GetDetails(long forumId, long serviceProviderId);
        void AddComment(long forumId, long serviceProviderId, string content);
        void ToggleReaction(long commentId, long serviceProviderId, bool isLike);
        bool CanCloseForum(long forumId, long serviceProviderId);
        void CloseForum(long forumId, long serviceProviderId);
    }
}
