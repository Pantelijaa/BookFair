namespace CommunityHub.Application.Core.Domain
{
    public enum MeetingStatus
    {
        InPreparation,
        Scheduled
    }
    public class Meeting
    {
        public long Id { get; private set;  }
        public long DistrictId { get; private set; }
        public string Topic { get; private set; }
        public TimeSpan HoldTime { get; private set; }
        public DateTime DateRangeStart { get; private set; }
        public DateTime DateRangeEnd { get; private set; }
        public DateTime? FinalDate { get; private set; }
        public MeetingStatus Status { get; private set; }

        public Meeting(long districtId, string topic, TimeSpan holdTime, DateTime dateRangeStart, DateTime dateRangeEnd)
        {
            DistrictId = districtId;
            Topic = topic;
            HoldTime = holdTime;
            DateRangeStart = dateRangeStart;
            DateRangeEnd = dateRangeEnd;
            Status = MeetingStatus.InPreparation;
        }

        public void Schedule(DateTime finalDate)
        {
            FinalDate = finalDate;
            Status = MeetingStatus.Scheduled;
        }

    }

    public class  MeetingVote
    {
        public long Id { get; private set; }
        public long CitizenId { get; private set; }
        public long MeetingId { get; private set; }
        public DateTime PreferredDate { get; private set; }

        public MeetingVote(long citizenId, long meetingId, DateTime preferredDate)
        {
            CitizenId = citizenId;
            MeetingId = meetingId;
            PreferredDate = preferredDate;
        }

        public void ChangePreference(DateTime newDate)
        {
            PreferredDate = newDate;
        }
    }

}
