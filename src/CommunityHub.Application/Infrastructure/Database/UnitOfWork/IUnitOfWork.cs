using System;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IDbConnection Connection { get; }
    }
}

