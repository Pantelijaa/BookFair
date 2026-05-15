using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public enum AdvertisementType
    {
        Offering,   // Nudi pomoc
        Requesting  // Trazi pomoc
    }

    public enum AdvertisementStatus
    {
        Active,   // Aktivan
        Archived  // Arhiviran
    }

    // Primeri iz specifikacije: selidba, popravke uređaja, pozajmljivanje, čišćenje...
    public enum AdvertisementCategory
    {
        Moving,             
        ApplianceRepair,    
        Lending,            
        Cleaning,                   
        Other               
    }
    public class Advertisement
    {
        public long Id { get; private set; }
        public User Resident { get; private set; }
        public Building Building { get; private set; }

        public string Description { get; private set; }
        public DateOnly StartDate { get; private set; }
        public DateOnly EndDate { get; private set; }

        public AdvertisementCategory Category { get; private set; }
        public AdvertisementType Type { get; private set; }
        public AdvertisementStatus Status { get; private set; }
        public List<Timeslot> TimeSlots { get; private set; }

        //konstr za citanje iz baze

        public Advertisement(long id, User resident, Building building, string description, DateOnly startDate,
            DateOnly endDate, AdvertisementCategory category, AdvertisementType type, AdvertisementStatus status, List<Timeslot> timeSlots) 
        {
            Id = id;
            Resident = resident;
            Building = building;
            Description = description;
            StartDate = startDate; 
            EndDate = endDate;
            Category = category;
            Type = type;
            Status = status;
            TimeSlots = timeSlots;
        
        }

        //konstr za kreiranje novog oglasa

        public Advertisement(User resident, Building building, string description, DateOnly startDate,
            DateOnly endDate, AdvertisementCategory category, AdvertisementType type)
        {

            if (startDate < DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Start date cannot be in the past.");
            if (endDate < startDate)
                throw new ArgumentException("End date cannot be before start date.");

            Id = 0;
            Resident = resident;
            Building = building;
            Description = description;
            StartDate = startDate;
            EndDate = endDate;
            Category = category;
            Type = type;
            Status = AdvertisementStatus.Active;
            TimeSlots = new List<Timeslot>();
        }

        //stanar moze arhivirati svoj oglas u bilo kom trebutku
        public void Archive()
        {
            Status = AdvertisementStatus.Archived;
        }

        //da li je oglas istekao
        public bool IsExpired()
        {
            return EndDate < DateOnly.FromDateTime(DateTime.Today);
        }

        //da li se opsezi datuma preklapaju???
        public bool OverlapsWith(DateOnly otherStart, DateOnly otherEnd)
        {
            return StartDate <= otherEnd && EndDate >= otherStart;
        }
        public void SetTimeSlots(List<Timeslot> slots)
        {
            TimeSlots = slots;
        }

    }   
}
