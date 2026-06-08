using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class ServiceReviewDto
    {
        public long Id { get; set; }
        public string Comment { get; set; }
        public int QualityRating { get; set; }
        public int CommunicationRating { get; set; }
        public DateTime CreatedAt { get; set; }
        public long ServiceAppointmentId { get; set; }
        public long ServiceId { get; set; }
        public string ServiceName { get; set; }
        public long CoordinatorId { get; set; }
        public string CoordinatorName { get; set; }
        public string CoordinatorSurname { get; set; }
        public long ProviderId { get; set; }
        public string ProviderName { get; set; }
        public string ProviderSurname { get; set; }

    }
}
