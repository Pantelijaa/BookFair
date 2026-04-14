using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Application.Core.UseCases
{
    public class UserService : IUserService, IDisposable
    {
        private readonly IUnitOfWork _uow;
        private readonly UserDbRepository _userRepo;

        public UserService(IUnitOfWork uow, UserDbRepository userRepo)
        {
            _uow = uow;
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

        public void Dispose()
        {
            _uow.Dispose();
        }
    }
}