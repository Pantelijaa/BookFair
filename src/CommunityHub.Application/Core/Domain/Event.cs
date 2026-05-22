using System.Data;

namespace CommunityHub.Application.Core.Domain
{
    public enum EventStatus
    {
        Preparation,
        Scheduled,
        Cancelled,
        Finished
    }
    public class Event
    {
        public long Id { get; private set; }
        public long OrganizerCitizenId { get; private set;}
        public long DistrictId { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public DateTime Date { get; private set; }
        public TimeSpan StartTime { get; private set; }
        public TimeSpan Duration { get; private set; }
        public int MinVolunteers { get; private set; }
        public EventStatus Status { get; private set; }
        public List<EventItem> RequiredItems { get; private set; }
        public List<EventApplication> Applications { get; private set; }
        public Event(long organizerCitizenId, long districtId, string title, string description, DateTime date, TimeSpan startTime, TimeSpan duration, int minVolunteers,  List<EventItem> requiredItems)
        {
            OrganizerCitizenId = organizerCitizenId;
            DistrictId = districtId;
            Title = title;
            Description = description;
            Date = date;
            StartTime = startTime;
            Duration = duration;
            MinVolunteers = minVolunteers;
            RequiredItems = requiredItems;
            Applications = new List<EventApplication>();
            Status = EventStatus.Preparation;
        }

        public void AddApplication(EventApplication application)
        {
            Applications.Add(application);
            UpdateStatus();
        }

        public bool IsReady()
        {
            bool hasEnoughVolunteers = Applications.Count >= MinVolunteers;
            bool allItemsCovered = RequiredItems.All(item => item.IsTaken());
            return hasEnoughVolunteers && allItemsCovered;
        }

        public void UpdateStatus()
        {
            if (Status == EventStatus.Preparation)
            {
                if(IsReady())
                {
                    Status = EventStatus.Scheduled;
                    return;
                }

                var eventDateTime = Date.Add(StartTime);
                bool withinTwelveHours = (eventDateTime - DateTime.Now).TotalHours <= 12;
                if(withinTwelveHours && !IsReady())
                {
                    Status = EventStatus.Cancelled;
                }
            }

            if(Status != EventStatus.Cancelled)
            {
                var eventEnd = Date.Add(StartTime).Add(Duration);
                if(DateTime.Now > eventEnd)
                {
                    Status = EventStatus.Finished;
                }
            }
        }

        /*  public void MarkAttendance(long volunteerId, bool wasPresent)
          {
              var application = Applications.FirstOrDefault(a => a.CitizenId == volunteerId)
                  ?? throw new InvalidOperationException("Volunteer not found on this event.");
              application.MarkAttendance(wasPresent);
          } */
        /*
          public List<EventItem> GetItemStatuses()
          {
              return RequiredItems;
          }

      }
  }*/
    }
}
