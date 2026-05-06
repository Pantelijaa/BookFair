using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Connections;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class AddressDbRepository : BaseDbRepository, IAddressRepository
    {
        public AddressDbRepository(IDbSession dbSession) : base(dbSession) {}

        public long Insert(Address address)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO address (street, number)
                VALUES (@street, @number)
                RETURNING id;");

            AddParameter(command, "@street", address.Street);
            AddParameter(command, "@number", address.Number);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public Address? GetById(long id)
        {
            IDbCommand command = CreateCommand("SELECT street, number FROM address WHERE id = @addressId");
            AddParameter(command, "@addressId", id);

            return ReadSingle(command, reader =>
            {
                string street = reader.GetString(0);
                int number = reader.GetInt32(1);
                return new Address(id, street, number);
            });
        }
    }
}
