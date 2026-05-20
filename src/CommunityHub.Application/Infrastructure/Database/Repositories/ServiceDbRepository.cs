using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class ServiceDbRepository : BaseDbRepository, IServiceRepository
    {
        private readonly IPriceRepository _priceRepository;
        private readonly IServiceImageRepository _serviceImageRepository;

        public ServiceDbRepository(IDbSession dbSession, IPriceRepository priceRepository, IServiceImageRepository serviceImageRepository) : base(dbSession)
        {
            _priceRepository = priceRepository;
            _serviceImageRepository = serviceImageRepository;
        }

        public long Insert(Service service, long providerId)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO servicer_service (provider_id, name, description, payment_type, district_id)
                VALUES (@providerId, @name, @description, @paymentType, @districtId)
                RETURNING id");

            AddParameter(command, "@providerId", providerId);
            AddParameter(command, "@name", service.Name);
            AddParameter(command, "@description", service.Description);
            AddParameter(command, "@paymentType", (int)service.PaymentType);
            AddParameter(command, "@districtId", service.District.Id);

            long serviceId = Convert.ToInt64(command.ExecuteScalar());
            InsertPrices(service, serviceId);
            InsertImages(service, serviceId);
            return serviceId;
        }



        public List<Service> GetByProviderId(long providerId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT s.id, s.name, s.description, s.payment_type,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday,
                       d.id, d.name, d.description,
                       coord.id, coord.username, coord.password, coord.name, coord.surname, coord.birthday, coord.role,
                       c.id, c.name,
                       co.id, co.name, co.label
                FROM servicer_service s
                JOIN users u ON s.provider_id = u.id
                JOIN district d ON s.district_id = d.id
                JOIN users coord ON d.coordinator_id = coord.id
                JOIN city c ON d.city_id = c.id
                JOIN country co ON c.country_id = co.id
                WHERE s.provider_id = @providerId
                ORDER BY s.id DESC");

            AddParameter(command, "@providerId", providerId);
            return ReadServices(command);
        }

        public List<Service> GetServicesByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT s.id, s.name, s.description, s.payment_type,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday,
                       d.id, d.name, d.description,
                       coord.id, coord.username, coord.password, coord.name, coord.surname, coord.birthday, coord.role,
                       c.id, c.name,
                       co.id, co.name, co.label
                FROM servicer_service s
                JOIN users u ON s.provider_id = u.id
                JOIN district d ON s.district_id = d.id
                JOIN users coord ON d.coordinator_id = coord.id
                JOIN city c ON d.city_id = c.id
                JOIN country co ON c.country_id = co.id
                WHERE d.coordinator_id = @coordinatorId
                ORDER BY s.id DESC");

            AddParameter(command, "@coordinatorId", coordinatorId);
            
            return ReadList<Service>(command,MapReaderToEntity);

        }

        private void InsertPrices(Service service, long serviceId)
        {
            foreach (Price price in service.Prices)
            {
                _priceRepository.Insert(price, serviceId);
            }
        }

        private void InsertImages(Service service, long serviceId)
        {
            foreach (ServiceImage image in service.Images)
            {
                _serviceImageRepository.Insert(image, serviceId);
            }
        }

        private List<Service> ReadServices(IDbCommand command)
        {
            using IDataReader reader = command.ExecuteReader();
            List<Service> services = new();
            while (reader.Read())
            {
                services.Add(ReadService(reader));
            }

            return services;
        }

        private Service ReadService(IDataReader reader)
        {
            ServiceProvider provider = ReadProvider(reader);
            District district = ReadDistrict(reader);
            return new Service(reader.GetInt64(0), provider, reader.GetString(1), reader.GetString(2), (PaymentType)reader.GetInt32(3), district, new List<Price>(), new List<ServiceImage>());
        }

        private ServiceProvider ReadProvider(IDataReader reader)
        {
            return new ServiceProvider(reader.GetInt64(4), reader.GetString(5), reader.GetString(6), reader.GetString(7), reader.GetString(8), reader.GetDateTime(9));
        }

        private District ReadDistrict(IDataReader reader)
        {
            User coordinator = ReadCoordinator(reader);
            City city = ReadCity(reader);
            return new District(reader.GetInt64(10), coordinator, reader.GetString(11), reader.GetString(12), null, city, new List<DistrictImage>());
        }

        private User ReadCoordinator(IDataReader reader)
        {
            return new User(reader.GetInt64(13), reader.GetString(14), reader.GetString(15), reader.GetString(16), reader.GetString(17), reader.GetDateTime(18), Role.NeighborhoodCoordinator);
        }

        private City ReadCity(IDataReader reader)
        {
            Country country = new(reader.GetInt64(22), reader.GetString(23), reader.GetString(24));
            return new City(reader.GetInt64(20), reader.GetString(21), country);
        }

        private Service MapReaderToEntity(IDataReader reader)
        {
            ServiceProvider provider = ReadProvider(reader);
            District district = ReadDistrict(reader);
            return new Service(reader.GetInt64(0), provider, reader.GetString(1), reader.GetString(2), (PaymentType)reader.GetInt32(3), district, new List<Price>(), new List<ServiceImage>());
        }
    }
}
