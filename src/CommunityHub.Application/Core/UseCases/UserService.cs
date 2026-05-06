using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Application.Core.UseCases
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public long? GetIdByCredentials(string username, string password)
        {
            return _userRepo.GetIdByCredentials(username, password);
        }

        public User? GetById(long userId)
        {
            return _userRepo.GetById(userId);
        }

        public Role? GetRoleById(long userId)
        {
            return _userRepo.GetRoleById(userId);
        }

        public bool IsManager(long userId)
        {
            return _userRepo.GetRoleById(userId) == Role.BuildingManager;
        }
        public bool IsResident(long userId)
        {
            return _userRepo.GetRoleById(userId) == Role.Resident;
        }
    }
}