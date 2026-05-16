using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class Timeslot
    {
        public long Id { get; private set; }
        public Advertisement Advertisement { get; private set; }
        public DateOnly Date {  get; private set; }
        public TimeOnly StartTime { get; private set; }
        public TimeOnly EndTime { get; private set; }
        public bool IsAvailable { get; private set; }

        //ID oglasa koji je rezervisao ovaj termin (null = slobodan)
        public long? BookedByAdvertisementId { get; private set; }


        //konstrkt za citanje iz baze
        public Timeslot(long id, Advertisement advertisement, DateOnly date, TimeOnly startTime, TimeOnly endTime, bool isAvailable, long? bookedByAdvertisementId = null)
        {
            Id = id;
            Advertisement = advertisement;
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
            IsAvailable = isAvailable;
            BookedByAdvertisementId = bookedByAdvertisementId;
        }

        //konstrkt za kreiranje novog termina
        public Timeslot(Advertisement advertisement, DateOnly date, TimeOnly startTime, TimeOnly endTime)
        {
            Id = 0;
            Advertisement = advertisement;
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
            IsAvailable = true;
            BookedByAdvertisementId = null;
        }
        public string DisplayLabel => $"{Date:dd.MM.yyyy} {StartTime:HH:mm}–{EndTime:HH:mm}";

    }
}
