using System;
using System.Data;
using System.Transactions;

namespace CommunityHub.Application.Infrastructure.Database.UnitOfWork
{
    public class BaseUnitOfWork : IUnitOfWork
    {
        private IDbConnection? _connection;

        public IDbConnection Connection
        {
            get
            {
                _connection ??= PostgresConnection.CreateConnection();
                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }
                return _connection;
            }
        }

        public void ExecuteInTransaction(Action action)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required))
            {
                action();
                scope.Complete();
            }
        }

        public T ExecuteInTransaction<T>(Func<T> action)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required))
            {
                T result = action();
                scope.Complete();
                return result;
            }
        }

        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}

