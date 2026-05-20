using System;

namespace CommunityHub.Application.API.Dtos
{
    public class ServiceAppointmentDto
    {
        public long Id { get; set; }
        public long ServiceId { get; set; }
        public string ServiceName { get; set; }
        public long ProviderId { get; set; }
        public string ProviderFirstName { get; set; }
        public string ProviderLastName { get; set; }
        public long CoordinatorId { get; set; }
        public int? DurationHours { get; set; }
        public int Price { get; set; }
        public DateOnly AppointmentDateTime { get; set; }
        public string Status { get; set; }
    }
}
