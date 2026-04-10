using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IDbConnection Connection { get; }
        IDbTransaction? Transaction { get; }

        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}

