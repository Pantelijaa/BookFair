using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Npgsql.Replication.PgOutput.Messages;

namespace CommunityHub.Application.Database.UnitOfWork
{
    public class BaseUnitOfWork
    {
        private IDbConnection? _connection;
        private IDbTransaction? _transaction;

        public IDbConnection Connection
        {
            get
            {
                _connection ??= PostgresConnection.CreateConnection();
                return _connection;
            }
        }

        public IDbTransaction Transaction
        {
            get
            {
                if (_transaction == null)
                {
                    throw new InvalidOperationException("Transaction has not been started.");
                }
                return _transaction;
            }
        }

        public void BeginTransaction()
        {
            _transaction ??= Connection.BeginTransaction();
        }

        public void Commit()
        {
            try
            {
                _transaction?.Commit();
            }
            catch 
            {
                Rollback();
                throw;
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public void Rollback()
        {
            try
            {
                _transaction?.Rollback();
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

    }
}
