using System;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IDbConnection Connection { get; }

        void ExecuteInTransaction(Action action);
        T ExecuteInTransaction<T>(Func<T> action);
    }
}

