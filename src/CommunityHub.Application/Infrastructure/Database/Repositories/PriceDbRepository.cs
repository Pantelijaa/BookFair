using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class PriceDbRepository : IPriceRepository
    {
        private readonly IUnitOfWork _uow;

        public PriceDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public void Insert(Price price, long serviceId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            command.CommandText = @"
                INSERT INTO servicer_service_price (service_id, amount, valid_from, valid_to)
                VALUES (@serviceId, @amount, @validFrom, @validTo)";

            AddParameter(command, "@serviceId", serviceId);
            AddParameter(command, "@amount", price.Amount);
            AddParameter(command, "@validFrom", price.ValidFrom.ToDateTime(TimeOnly.MinValue));
            AddParameter(command, "@validTo", price.ValidTo.ToDateTime(TimeOnly.MinValue));

            command.ExecuteNonQuery();
        }

        private void AddParameter(IDbCommand command, string name, object value)
        {
            IDbDataParameter parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value;
            command.Parameters.Add(parameter);
        }
    }
}
