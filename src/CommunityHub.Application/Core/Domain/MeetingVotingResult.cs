using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class MeetingVotingResult
    {
        public long DistrictId { get; set; }
        public string DistrictName { get; set; }
        public long MeetingId { get; set; }
        public DateTime StartDate { get; set; }
        public Dictionary<DateOnly, long> VotesByDate { get; set; }
        public DateOnly? WinningDate { get; set; }

        public MeetingVotingResult(long districtId, string districtName, long meetingId, DateTime startDate, Dictionary<DateOnly, long> votesByDate)
        {

            DistrictId = districtId;
            DistrictName = districtName;
            MeetingId = meetingId;
            StartDate = startDate;
            VotesByDate = votesByDate ?? new Dictionary<DateOnly, long>();
        }

        public bool HasVotes()
        {
            return VotesByDate.Count > 0;
        }

        public bool IsWithin24Hours()
        {
            DateTime meetingDateTime = StartDate;
            double hoursUntilMeeting = (meetingDateTime - DateTime.Now).TotalHours;
            return hoursUntilMeeting > 0 && hoursUntilMeeting <= 24;
        }

        public long GetTotalVotes()
        {
            long total = 0;
            foreach (var count in VotesByDate.Values)
            {
                total += count;
            }
            return total;
        }

        public List<DateOnly> GetMostVotedDate()
        {
            List<DateOnly> mostVotedDates = new List<DateOnly>();
            if (VotesByDate.Count == 0) return mostVotedDates;

            long maxVotes = 0;
            foreach (var vote in VotesByDate)
            {
                if (vote.Value > maxVotes)
                {
                    maxVotes = vote.Value;
                }
            }

            foreach (var vote in VotesByDate)
            {
                if (vote.Value == maxVotes)
                {
                    mostVotedDates.Add(vote.Key);
                }
            }
            return mostVotedDates;
        }
        public void SetWinningDate(DateOnly? date)
        {
            List<DateOnly> mostVotedDates = GetMostVotedDate();
            if(mostVotedDates.Count == 0)
            {
                WinningDate = null;
            }
            else if (mostVotedDates.Count == 1)
            {
                WinningDate = mostVotedDates[0];
            }
            else
            {
                if (mostVotedDates.Contains(date!.Value))
                {
                    WinningDate = date;
                }
                else
                {
                    WinningDate = mostVotedDates.FirstOrDefault();
                }
            }
        }
    }
}
