using System;
using System.Collections.Generic;
using System.Text;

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
            {
                throw new ArgumentException(
                    "Date range end cannot be before date range start.",
                    nameof(dateRangeEnd));
            }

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
        /// <param name="scheduledDate">The date to schedule the meeting for.</param>
        /// <exception cref="InvalidOperationException">Thrown when the meeting is not in Preparation status.</exception>
        /// <exception cref="ArgumentException">Thrown when the scheduled date is outside the date range.</exception>
        public void ScheduleMeeting(DateOnly scheduledDate)
        {
            if (Status != MeetingStatus.Preparation)
            {
                throw new InvalidOperationException(
                    $"Cannot schedule a meeting that is in {Status} status. Meeting must be in Preparation status.");
            }

            if (scheduledDate < DateRangeStart || scheduledDate > DateRangeEnd)
            {
                throw new ArgumentException(
                    $"Scheduled date must be within the date range ({DateRangeStart} to {DateRangeEnd}).",
                    nameof(scheduledDate));
            }

            Status = MeetingStatus.Scheduled;
            ScheduledDate = scheduledDate;
        }

        /// <summary>
        /// Cancels the meeting when no citizens voted for any date.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when the meeting is not in Preparation status.</exception>
        public void CancelMeeting()
        {
            if (Status != MeetingStatus.Preparation)
            {
                throw new InvalidOperationException(
                    $"Cannot cancel a meeting that is in {Status} status. Meeting must be in Preparation status.");
            }

            Status = MeetingStatus.Canceled;
            ScheduledDate = null;
        }
        public bool isMeetingVotingEndSoon() {
            return DateRangeStart.ToDateTime(MeetingTime) <= DateTime.Now.AddHours(24);
        }
    }
}
