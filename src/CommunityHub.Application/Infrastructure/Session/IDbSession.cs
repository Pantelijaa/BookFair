using System;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Connections
{
    public interface IDbSession : IDisposable
    {
        IDbConnection Connection { get; }
    }
}

