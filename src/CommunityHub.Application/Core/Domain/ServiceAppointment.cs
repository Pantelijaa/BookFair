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

        public static DateOnly? FindAvailableDate(List<ServiceAppointment> existingAppointments,int? durationHours, int daysToSearch = 30)
        {
            var date = DateOnly.FromDateTime(DateTime.UtcNow);
            for (int i = 0; i < daysToSearch; i++)
            {
                if (IsProviderAvailable(existingAppointments,durationHours, date))
                    return date;
                date = date.AddDays(1);
            }
            return null;
        }

        private static bool IsProviderAvailable(List<ServiceAppointment> appointments,int? durationHours, DateOnly date)
        {
            var appointmentsOnDate = appointments.Where(a => a.ScheduledDate == date).ToList();

            // For per-service appointments, provider can only have one per day
            if (HasPerServiceAppointmentOnDate(appointmentsOnDate))
                return false;

            // Check if total hours don't exceed the daily limit
            const int MaxHoursPerDay = 12;
            if(durationHours == null) // All-day appointment
                durationHours = MaxHoursPerDay;
            return GetTotalHoursForDate(appointmentsOnDate)+durationHours.Value <= MaxHoursPerDay;
        }

        public static bool HasPriceChanged(DateOnly date,List<Service> service, List<Price> prices)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            
            if (service == null)
                return true; // Consider it changed if service not found

            
            var priceToday = prices.FirstOrDefault(p => p.ValidFrom <= today && p.ValidTo >= today);
            var validPrice = prices.FirstOrDefault(p => p.ValidFrom <= date && p.ValidTo >= date);

            if (validPrice == null)
                return true; // Price changed if no valid price found

            return priceToday?.Amount != validPrice?.Amount;
        }

        private static bool HasPerServiceAppointmentOnDate(List<ServiceAppointment> appointments)
        {
            return appointments.Any(a => a.Service.PaymentType == PaymentType.PerService);
        }

        private static int GetTotalHoursForDate(List<ServiceAppointment> appointments)
        {
            return appointments.Sum(a => a.DurationHours ?? 0);
        }
    }
}
