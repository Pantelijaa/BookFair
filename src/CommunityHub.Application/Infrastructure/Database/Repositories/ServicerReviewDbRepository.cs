using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Text;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class ServicerReviewDbRepository : BaseDbRepository, IServicerReviewRepository
    {
        public ServicerReviewDbRepository(IDbSession dbSession) : base(dbSession) { }
        public List<ServicerReview> GetReviewsByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
            SELECT sr.id, sr.comment, sr.quality_rating, sr.communication_rating, sr.created_at, sa.id, ss.id, ss.name, c.id, c.name, c.surname, s.id, s.name, s.surname
            FROM servicer_review sr 
            JOIN service_appointment sa ON sr.appointment_id=sa.id 
            JOIN servicer_service ss ON ss.id = sa.service_id 
            JOIN users s on s.id = ss.provider_id
            JOIN users c ON c.id = sa.coordinator_id
            WHERE sa.coordinator_id = @coordinatorId
            ");
            AddParameter(command, "@coordinatorId", coordinatorId);
            return ReadList<ServicerReview>(command, MapReaderToEntity);
        }
        public ServicerReview? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
            SELECT sr.id, sr.comment, sr.quality_rating, sr.communication_rating, sr.created_at, sa.id, ss.id, ss.name, c.id, c.name, c.surname, s.id, s.name, s.surname
            FROM servicer_review sr 
            JOIN service_appointment sa ON sr.appointment_id=sa.id 
            JOIN servicer_service ss ON ss.id = sa.service_id 
            JOIN users s on s.id = ss.provider_id
            JOIN users c ON c.id = sa.coordinator_id
            WHERE sr.id = @id
            ");
            AddParameter(command, "@id", id);
            return ReadSingle<ServicerReview>(command, MapReaderToEntity);
        }
        public long Insert(ServicerReview servicerReview)
        {
            IDbCommand command = CreateCommand(@"
            INSERT INTO servicer_review (appointment_id, comment, quality_rating, communication_rating, created_at) 
            VALUES (@appointmentId, @comment, @qualityRating, @communicationRating, @createdAt)
            RETURNING id;
            ");
            AddParameter(command, "@appointmentId", servicerReview.ServiceAppointment.Id);
            AddParameter(command, "@comment", servicerReview.Comment);
            AddParameter(command, "@qualityRating", servicerReview.QualityRating);
            AddParameter(command, "@communicationRating", servicerReview.CommunicationRating);
            AddParameter(command, "@createdAt", servicerReview.CreatedAt);
            return Convert.ToInt64(command.ExecuteScalar());
        }

        public void Update(ServicerReview servicerReview)
        {
            IDbCommand command = CreateCommand(@"
            UPDATE servicer_review 
            SET comment = @comment, quality_rating = @qualityRating, communication_rating = @communicationRating, created_at = @createdAt
            WHERE id = @id
            ");
            AddParameter(command, "@id", servicerReview.Id);
            AddParameter(command, "@comment", servicerReview.Comment);
            AddParameter(command, "@qualityRating", servicerReview.QualityRating);
            AddParameter(command, "@communicationRating", servicerReview.CommunicationRating);
            AddParameter(command, "@createdAt", servicerReview.CreatedAt);
            command.ExecuteNonQuery();
        }
        public ServicerReview? GetByAppointmentId(long appointmentId)
        {
            IDbCommand command = CreateCommand(@"
            SELECT sr.id, sr.comment, sr.quality_rating, sr.communication_rating, sr.created_at, sa.id, ss.id, ss.name, c.id, c.name, c.surname, s.id, s.name, s.surname
            FROM servicer_review sr 
            JOIN service_appointment sa ON sr.appointment_id=sa.id 
            JOIN servicer_service ss ON ss.id = sa.service_id 
            JOIN users s on s.id = ss.provider_id
            JOIN users c ON c.id = sa.coordinator_id
            WHERE sa.id = @appointmentId
            ");
            AddParameter(command, "@appointmentId", appointmentId);
            return ReadSingle<ServicerReview>(command, MapReaderToEntity);
        }

        private ServicerReview MapReaderToEntity(IDataReader reader)
        {
            var coordinator = MapReaderToUser(reader);
            var provider = MapReaderToProvider(reader);
            var service = MapReaderToServicerService(reader, provider);
            var appointment = MapReaderToServiceAppointment(reader, coordinator, service);
            var review = MapReaderToReview(reader, appointment);
            return review;
        }
        private User MapReaderToUser(IDataReader reader)
        {
            return new User(reader.GetInt64(8), reader.GetString(9), reader.GetString(10));
        }
        private ServiceProvider MapReaderToProvider(IDataReader reader)
        {
            return new ServiceProvider(reader.GetInt64(11), string.Empty, string.Empty, reader.GetString(12), reader.GetString(13), DateTime.MinValue);
        }
        private Service MapReaderToServicerService(IDataReader reader, ServiceProvider provider)
        {
            return new Service(reader.GetInt64(6), provider, reader.GetString(7), null, PaymentType.PerService, null!, null!, null!);
        }
        private ServiceAppointment MapReaderToServiceAppointment(IDataReader reader, User coordinator, Service service)
        {
            return new ServiceAppointment(reader.GetInt64(5), service, coordinator,null, DateOnly.FromDateTime(reader.GetDateTime(4)), 0);
        }
        private ServicerReview MapReaderToReview(IDataReader reader, ServiceAppointment appointment)
        {
            return new ServicerReview(
                                        reader.GetInt32(0),
                                        appointment,
                                        reader.IsDBNull(1) ? string.Empty : reader.GetString(1), // Checks for null, returns "" if true
                                        reader.GetInt32(2),
                                        reader.GetInt32(3),
                                        reader.GetDateTime(4)
                                    );
        }
    }
}
