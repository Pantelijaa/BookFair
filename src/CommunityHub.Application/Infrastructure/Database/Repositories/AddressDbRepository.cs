using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class AddressDbRepository : IAddressRepository
    {
        private readonly IUnitOfWork _uow;

        public AddressDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public long Insert(Address address)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                INSERT INTO address (street, number)
                VALUES (@street, @number)
                RETURNING id;";

            IDbDataParameter NameParam = command.CreateParameter();
            NameParam.ParameterName = "@street";
            NameParam.Value = address.Street;
            command.Parameters.Add(NameParam);

            IDbDataParameter floorNumberParam = command.CreateParameter();
            floorNumberParam.ParameterName = "@number";
            floorNumberParam.Value = address.Number;
            command.Parameters.Add(floorNumberParam);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public Address? GetById(long id)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = "SELECT street, number FROM address WHERE id = @addressId";
            IDbDataParameter addressIdParam = command.CreateParameter();
            addressIdParam.ParameterName = "@addressId";
            addressIdParam.Value = id;
            command.Parameters.Add(addressIdParam);

            using IDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                string street = reader.GetString(0);
                int number = reader.GetInt32(1);
                return new Address(id, street, number);
            }
            return null;
        }
    }
}


