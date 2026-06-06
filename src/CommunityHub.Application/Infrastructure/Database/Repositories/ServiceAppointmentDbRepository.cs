using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class ServiceAppointmentDbRepository : BaseDbRepository , IServiceAppointmentRepository
    {
        public ServiceAppointmentDbRepository(IDbSession dbSession) : base(dbSession)
        {
        }

        public long Insert(ServiceAppointment appointment)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO service_appointment (service_id, coordinator_id, scheduled_date, duration_hours)
                VALUES (@serviceId, @coordinatorId, @scheduledDate, @durationHours)
                RETURNING id");

            AddParameter(command, "@serviceId", appointment.Service.Id);
            AddParameter(command, "@coordinatorId", appointment.Coordinator.Id);
            AddParameter(command, "@scheduledDate", appointment.ScheduledDate);
            AddParameter(command, "@durationHours", appointment.DurationHours ?? (object)DBNull.Value);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public List<ServiceAppointment> GetAllForCoordinator(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT sa.id, sa.scheduled_date, sa.duration_hours,
                       s.id, s.name, s.description, s.payment_type,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                       d.id, d.name, d.description,
                       coord.id, coord.username, coord.password, coord.name, coord.surname, coord.birthday, coord.role,
                       c.id, c.name,
                       co.id, co.name, co.label,
                       p.amount
                FROM service_appointment sa
                JOIN servicer_service s ON sa.service_id = s.id
                JOIN users u ON s.provider_id = u.id
                JOIN district d ON s.district_id = d.id
                JOIN users coord ON d.coordinator_id = coord.id
                JOIN city c ON d.city_id = c.id
                JOIN country co ON c.country_id = co.id
                LEFT JOIN servicer_service_price p ON s.id = p.service_id 
                    AND CAST(sa.scheduled_date AS DATE) >= CAST(p.valid_from AS DATE)
                    AND CAST(sa.scheduled_date AS DATE) <= CAST(p.valid_to AS DATE)
                WHERE sa.coordinator_id = @coordinatorId
                ORDER BY sa.scheduled_date DESC");

            AddParameter(command, "@coordinatorId", coordinatorId);
            return ReadList<ServiceAppointment>(command, MapReaderToEntity);
        }

        public List<ServiceAppointment> GetByProviderAndDate(long providerId, DateOnly date)
        {
            IDbCommand command = CreateCommand(@"
                SELECT sa.id, sa.scheduled_date, sa.duration_hours,
                       s.id, s.name, s.description, s.payment_type,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                       d.id, d.name, d.description,
                       coord.id, coord.username, coord.password, coord.name, coord.surname, coord.birthday, coord.role,
                       c.id, c.name,
                       co.id, co.name, co.label,
                       p.amount
                FROM service_appointment sa
                JOIN servicer_service s ON sa.service_id = s.id
                JOIN users u ON s.provider_id = u.id
                JOIN district d ON s.district_id = d.id
                JOIN users coord ON d.coordinator_id = coord.id
                JOIN city c ON d.city_id = c.id
                JOIN country co ON c.country_id = co.id
                LEFT JOIN servicer_service_price p ON s.id = p.service_id 
                    AND CAST(sa.scheduled_date AS DATE) >= CAST(p.valid_from AS DATE)
                    AND CAST(sa.scheduled_date AS DATE) <= CAST(p.valid_to AS DATE)
                WHERE u.id = @providerId
                AND CAST(sa.scheduled_date AS DATE) = CAST(@scheduledDate AS DATE)
                ORDER BY sa.scheduled_date ASC");

            AddParameter(command, "@providerId", providerId);
            AddParameter(command, "@scheduledDate", date.ToDateTime(TimeOnly.MinValue));

            return ReadList<ServiceAppointment>(command, MapReaderToEntity);
        }

        public ServiceAppointment? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
                SELECT sa.id, sa.scheduled_date, sa.duration_hours,
                       s.id, s.name, s.description, s.payment_type,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                       d.id, d.name, d.description,
                       coord.id, coord.username, coord.password, coord.name, coord.surname, coord.birthday, coord.role,
                       c.id, c.name,
                       co.id, co.name, co.label,
                       p.amount
                FROM service_appointment sa
                JOIN servicer_service s ON sa.service_id = s.id
                JOIN users u ON s.provider_id = u.id
                JOIN district d ON s.district_id = d.id
                JOIN users coord ON d.coordinator_id = coord.id
                JOIN city c ON d.city_id = c.id
                JOIN country co ON c.country_id = co.id
                LEFT JOIN servicer_service_price p ON s.id = p.service_id 
                    AND CAST(sa.scheduled_date AS DATE) >= CAST(p.valid_from AS DATE)
                    AND CAST(sa.scheduled_date AS DATE) <= CAST(p.valid_to AS DATE)
                WHERE sa.id = @id");
            AddParameter(command, "@id", id);
            return ReadSingle<ServiceAppointment>(command, MapReaderToEntity);
        }

        public List<ServiceAppointment> GetByProviderId(long providerId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT sa.id, sa.scheduled_date, sa.duration_hours,
                       s.id, s.name, s.description, s.payment_type,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                       d.id, d.name, d.description,
                       coord.id, coord.username, coord.password, coord.name, coord.surname, coord.birthday, coord.role,
                       c.id, c.name,
                       co.id, co.name, co.label,
                       p.amount
                FROM service_appointment sa
                JOIN servicer_service s ON sa.service_id = s.id
                JOIN users u ON s.provider_id = u.id
                JOIN district d ON s.district_id = d.id
                JOIN users coord ON d.coordinator_id = coord.id
                JOIN city c ON d.city_id = c.id
                JOIN country co ON c.country_id = co.id
                LEFT JOIN servicer_service_price p ON s.id = p.service_id 
                    AND CAST(sa.scheduled_date AS DATE) >= CAST(p.valid_from AS DATE)
                    AND CAST(sa.scheduled_date AS DATE) <= CAST(p.valid_to AS DATE)
                WHERE u.id = @providerId
                ORDER BY sa.scheduled_date ASC");

            AddParameter(command, "@providerId", providerId);

            return ReadList<ServiceAppointment>(command, MapReaderToEntity);
        }

        private ServiceAppointment MapReaderToEntity(IDataReader reader)
        {
            Service service = ReadService(reader);
            User coordinator = ReadCoordinator(reader);
            
            int? durationHours = reader.IsDBNull(2) ? null : reader.GetInt32(2);
            decimal price = 0;
            
            if (!reader.IsDBNull(29))
            {
                decimal pricePerUnit = reader.GetDecimal(29);
                
                if (service.PaymentType == PaymentType.PerHour && durationHours.HasValue)
                {
                    price = pricePerUnit * durationHours.Value;
                }
                else
                {
                    price = pricePerUnit;
                }
            }

            return new ServiceAppointment(reader.GetInt64(0),service,coordinator, durationHours, DateOnly.FromDateTime(reader.GetDateTime(1)),price);
        }

        private Service ReadService(IDataReader reader)
        {
            ServiceProvider provider = ReadProvider(reader);
            District district = ReadDistrict(reader);

            return new Service(reader.GetInt64(3), provider, reader.GetString(4), reader.GetString(5), (PaymentType)reader.GetInt32(6), district, new List<Price>(), new List<ServiceImage>());
        }

        private ServiceProvider ReadProvider(IDataReader reader)
        {
            return new ServiceProvider(reader.GetInt64(7), reader.GetString(8), reader.GetString(9), reader.GetString(10), reader.GetString(11), reader.GetDateTime(12));
        }

        private District ReadDistrict(IDataReader reader)
        {
            User coordinator = new(reader.GetInt64(17), reader.GetString(18), reader.GetString(19), reader.GetString(20), reader.GetString(21), reader.GetDateTime(22), (Role)Enum.Parse(typeof(Role), reader.GetString(23)));
            City city = new(reader.GetInt64(24), reader.GetString(25), new Country(reader.GetInt64(26), reader.GetString(27), reader.GetString(28)));

            return new District(reader.GetInt64(14), coordinator, reader.GetString(15), reader.GetString(16), null, city, new List<DistrictImage>());
        }

        private User ReadCoordinator(IDataReader reader)
        {
            return new User(reader.GetInt64(17), reader.GetString(18), reader.GetString(19), reader.GetString(20), reader.GetString(21), reader.GetDateTime(22), (Role)Enum.Parse(typeof(Role), reader.GetString(23)));
        }
    }
}
