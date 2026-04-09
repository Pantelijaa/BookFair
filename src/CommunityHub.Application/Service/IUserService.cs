using CommunityHub.Application.Domain;

namespace CommunityHub.Application.Service
{
    public interface IUserService
    {
        long? GetIdByCredentials(string username, string password);
        User? GetById(long userId);
        Role? GetRoleById(long userId);
        User? GetWithPosts(long userId);
    }
}
