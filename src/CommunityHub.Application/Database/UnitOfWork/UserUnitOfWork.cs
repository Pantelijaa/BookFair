using CommunityHub.Application.Database.Repositories;

namespace CommunityHub.Application.Database.UnitOfWork
{
    public class UserUnitOfWork : BaseUnitOfWork
    {
        private UserDbRepository? _userDbRepository;

        public UserDbRepository UserDbRepository => _userDbRepository ??= new UserDbRepository(this);
    }
}