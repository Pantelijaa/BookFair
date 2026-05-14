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


        //konstrkt za citanje iz baze
        public Timeslot(long id, Advertisement advertisement, DateOnly date, TimeOnly startTime, TimeOnly endTime, bool isAvailable)
        {
            Id = id;
            Advertisement = advertisement;
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
            IsAvailable = isAvailable;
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
        }


    }
}
