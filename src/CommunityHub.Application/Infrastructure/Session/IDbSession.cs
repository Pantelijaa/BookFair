using System;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Session
{
    public interface IDbSession : IDisposable
    {
        IDbConnection Connection { get; }
    }
}

