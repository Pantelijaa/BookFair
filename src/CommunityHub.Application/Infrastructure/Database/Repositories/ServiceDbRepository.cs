using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Connections;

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
                INSERT INTO servicer_service (provider_id, name, description, payment_type, city_id)
                VALUES (@providerId, @name, @description, @paymentType, @cityId)
                RETURNING id");

            AddParameter(command, "@providerId", providerId);
            AddParameter(command, "@name", service.Name);
            AddParameter(command, "@description", service.Description);
            AddParameter(command, "@paymentType", (int)service.PaymentType);
            AddParameter(command, "@cityId", service.City.Id);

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
                       c.id, c.name,
                       co.id, co.name, co.label
                FROM servicer_service s
                JOIN users u ON s.provider_id = u.id
                JOIN city c ON s.city_id = c.id
                JOIN country co ON c.country_id = co.id
                WHERE s.provider_id = @providerId
                ORDER BY s.id DESC");

            AddParameter(command, "@providerId", providerId);
            return ReadServices(command);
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
            City city = ReadCity(reader);
            return new Service(reader.GetInt64(0), provider, reader.GetString(1), reader.GetString(2), (PaymentType)reader.GetInt32(3), city, new List<Price>(), new List<ServiceImage>());
        }

        private ServiceProvider ReadProvider(IDataReader reader)
        {
            return new ServiceProvider(reader.GetInt64(4), reader.GetString(5), reader.GetString(6), reader.GetString(7), reader.GetString(8), reader.GetDateTime(9));
        }

        private City ReadCity(IDataReader reader)
        {
            Country country = new(reader.GetInt64(12), reader.GetString(13), reader.GetString(14));
            return new City(reader.GetInt64(10), reader.GetString(11), country);
        }
    }
}
