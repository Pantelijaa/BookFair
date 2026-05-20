using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class ServiceAppointment
    {
        public long Id { get; set; }
        public Service Service { get; private set; }
        public User Coordinator { get; private set; }
        public DateOnly ScheduledDate { get; private set; }
        public int? DurationHours { get; private set; }
        public decimal Price {  get; private set; }

        public ServiceAppointment(long id, Service service, User coordinator, int? durationHours, decimal price )
        {
            Id = id;
            Service = service;
            Coordinator = coordinator;
            DurationHours = durationHours;
            Price = price;
        }
        public ServiceAppointment(long id, Service service, User coordinator, int? durationHours,DateOnly scheduledDate, decimal price)
        {
            Id = id;
            Service = service;
            Coordinator = coordinator;
            DurationHours = durationHours;
            ScheduledDate = scheduledDate;
            Price = price;
        }

        public ServiceAppointment(long id, long serviceId, long coordinatorId, DateOnly scheduledDate, int? durationHours, decimal price)
        {
            Id = 0;
            Service = new Service(serviceId,null!,null!,null!,0,null!,null!,null!);
            Coordinator = new User(coordinatorId,null!,null!);
            ScheduledDate = scheduledDate;
            DurationHours = durationHours;
            Price = price;
        }
        public bool IsAllDay => DurationHours == null;

        public bool IsHourly => DurationHours != null;
    }
}
