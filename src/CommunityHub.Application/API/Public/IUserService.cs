using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.API.Public
{
    public interface IUserService
    {
        long? GetIdByCredentials(string username, string password);
        User? GetById(long userId);
        Role? GetRoleById(long userId);
        bool IsManager(long userId);
        bool IsResident(long userId);
    }
}