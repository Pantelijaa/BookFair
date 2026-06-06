namespace CommunityHub.Application.Core.Domain
{
    public enum MeetingSubject
    {
        WelcomingNewCitizens,
        MotivatingInactiveCitizens
    }

    public enum MeetingStatus
    {
        Preparation,
        Scheduled,
        Canceled
    }

    public class DistrictMeeting
    {
        public long Id { get; set; }
        public District District { get; set; }
        public MeetingSubject Subject { get; set; }
        public TimeOnly MeetingTime { get; set; }
        public MeetingStatus Status { get; set; }
        public DateOnly DateRangeStart { get; set; }
        public DateOnly DateRangeEnd { get; set; }
        public DateOnly? ScheduledDate { get; set; }

        public DistrictMeeting() { }

        public DistrictMeeting(
            District district,
            MeetingSubject subject,
            TimeOnly meetingTime,
            DateOnly dateRangeStart,
            DateOnly dateRangeEnd)
        {
            if (dateRangeEnd < dateRangeStart)
                throw new ArgumentException(
                    "Date range end cannot be before date range start.",
                    nameof(dateRangeEnd));

            District = district;
            Subject = subject;
            MeetingTime = meetingTime;
            DateRangeStart = dateRangeStart;
            DateRangeEnd = dateRangeEnd;
            Status = MeetingStatus.Preparation;
            ScheduledDate = null;
        }

        /// <summary>
        /// Schedules the meeting for a specific date within the voting range.
        /// </summary>
        public void ScheduleMeeting(DateOnly? scheduledDate)
        {
            if (Status != MeetingStatus.Preparation)
                throw new InvalidOperationException(
                    $"Cannot schedule a meeting that is in {Status} status. Meeting must be in Preparation status.");

            if (scheduledDate.HasValue && (scheduledDate.Value < DateRangeStart || scheduledDate.Value > DateRangeEnd))
                throw new ArgumentException(
                    $"Scheduled date must be within the date range ({DateRangeStart} to {DateRangeEnd}).",
                    nameof(scheduledDate));
            if (scheduledDate.HasValue)
            {
                Status = MeetingStatus.Scheduled;
                ScheduledDate = scheduledDate;
            }
            else
            {
                CancelMeeting();
            }
        }

        /// <summary>
        /// Cancels the meeting when no citizens voted for any date.
        /// </summary>
        public void CancelMeeting()
        {
            if (Status != MeetingStatus.Preparation)
                throw new InvalidOperationException(
                    $"Cannot cancel a meeting that is in {Status} status. Meeting must be in Preparation status.");

            Status = MeetingStatus.Canceled;
            ScheduledDate = null;
        }

        public bool IsVotingDeadlineReached()
        {
            // Glasanje je zaključeno ako je prošlo manje od 24 sata pre početka prvog dana opsega datuma
            DateTime votingDeadline = DateRangeStart.ToDateTime(MeetingTime).AddHours(-24);
            return DateTime.Now >= votingDeadline;
        }
        public string GetTimeOrRange()
        {
            if (ScheduledDate.HasValue)
            {
                return ScheduledDate.Value.ToString();
            }
            else
            {
                return $"{DateRangeStart} - {DateRangeEnd}";
            }
        }

    }
}