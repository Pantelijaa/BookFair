using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{

    public enum AssemblyStatus
    {
        Scheduled,
        Approved
    }

    public class Assembly
    {
        public long Id { get; private set; }
        public DateTime ScheduledTime { get; private set; }
        public AssemblyStatus Status { get; private set; }
        public bool IsAnySuggestedThemeApproved { get; private set; }
        public Building HeldAt { get; private set; }
        public List<AssemblyTheme> ApprovedThemes { get; private set; }
        public List<AssemblyTheme> SuggestedThemes { get; private set; }
        public List<ApartmentAssemblyResponse> ApartmentResponses { get; private set; }

        public Assembly(long id, DateTime scheduledTime, AssemblyStatus status, bool isAnySuggestedThemeApproved, Building heldAt, List<AssemblyTheme> approvedThemes, List<AssemblyTheme> suggestedThemes, List<ApartmentAssemblyResponse> apartmentResponses)
        {
            Id = id;
            ScheduledTime = scheduledTime;
            Status = status;
            IsAnySuggestedThemeApproved = isAnySuggestedThemeApproved;
            HeldAt = heldAt;
            ApprovedThemes = approvedThemes;
            SuggestedThemes = suggestedThemes;
            ApartmentResponses = apartmentResponses;
        }

        public Assembly(DateTime scheduledTime, AssemblyStatus status, bool isAnySuggestedThemeApproved, Building heldAt, List<AssemblyTheme> approvedThemes, List<AssemblyTheme> suggestedThemes, List<ApartmentAssemblyResponse> apartmentResponses)
        {
            Id = 0;
            ScheduledTime = scheduledTime;
            Status = status;
            IsAnySuggestedThemeApproved = isAnySuggestedThemeApproved;
            HeldAt = heldAt;
            ApprovedThemes = approvedThemes;
            SuggestedThemes = suggestedThemes;
            ApartmentResponses = apartmentResponses;
        }

        public void ApproveTheme(AssemblyTheme theme)
        {
            if (SuggestedThemes.Contains(theme))
            {
                SuggestedThemes.Remove(theme);
                ApprovedThemes.Add(theme);
                IsAnySuggestedThemeApproved = true;
            }
        }

        public bool IsWithinDay()
        {
            return (ScheduledTime - DateTime.Now).TotalDays <= 1;
        }

        public bool IsApprovedOrScheduled()
        {
            return Status == AssemblyStatus.Approved || Status == AssemblyStatus.Scheduled;
        }
    }
}
