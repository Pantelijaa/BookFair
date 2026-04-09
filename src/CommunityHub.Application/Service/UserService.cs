using CommunityHub.Application.Database.UnitOfWork;
using CommunityHub.Application.Domain;

namespace CommunityHub.Application.Service
{
    public class UserService : IDisposable
    {
        private readonly UserUnitOfWork _uow;

        public UserService()
        {
            _uow = new UserUnitOfWork();
        }

        public long? GetIdByCredentials(string username, string password)
        {
            return _uow.UserDbRepository.GetIdByCredentials(username, password);
        }

        public User? GetById(long userId)
        {
            return _uow.UserDbRepository.GetById(userId);
        }

        public Role? GetRoleById(long userId)
        {
            return _uow.UserDbRepository.GetRoleById(userId);
        }

        public User? GetWithPosts(long userId)
        {
            return _uow.UserDbRepository.GetWithPosts(userId);
        }

        public void Dispose()
        {
            _uow.Dispose();
        }
    }
}
