using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{

    public enum AssemblyStatus
    {
        Scheduled,
        Confirmed,
        Cancelled,
    }

    public class Assembly
    {
        public long Id { get; private set; }
        public DateTime ScheduledTime { get; private set; }
        public AssemblyStatus Status { get; private set; }
        public Building HeldAt { get; private set; }
        public List<InitialAssemblyTheme> InitialThemes { get; private set; }
        public List<SuggestedAssemblyTheme> SuggestedThemes { get; private set; }
        public List<ApartmentAssemblyResponse> ApartmentResponses { get; private set; }

        public Assembly(long id, DateTime scheduledTime, AssemblyStatus status, Building heldAt, List<InitialAssemblyTheme> initialThemes, List<SuggestedAssemblyTheme> suggestedThemes, List<ApartmentAssemblyResponse> apartmentResponses)
        {
            Id = id;
            ScheduledTime = scheduledTime;
            Status = status;
            HeldAt = heldAt;
            InitialThemes = initialThemes;
            SuggestedThemes = suggestedThemes;
            ApartmentResponses = apartmentResponses;
        }

        public Assembly(DateTime scheduledTime, AssemblyStatus status, Building heldAt, List<InitialAssemblyTheme> initialThemes, List<SuggestedAssemblyTheme> suggestedThemes, List<ApartmentAssemblyResponse> apartmentResponses)
        {
            Id = 0;
            ScheduledTime = scheduledTime;
            Status = status;
            HeldAt = heldAt;
            InitialThemes = initialThemes;
            SuggestedThemes = suggestedThemes;
            ApartmentResponses = apartmentResponses;
        }

        public void ApproveTheme(AssemblyTheme theme)
        {
            SuggestedThemes.Find(t => t != null && t.Id == theme.Id)?.Approve();
        }

        public bool IsWithinDay()
        {
            return (ScheduledTime - DateTime.Now).TotalDays <= 1;
        }

        public bool IsConfirmedOrScheduled()
        {
            return Status == AssemblyStatus.Confirmed || Status == AssemblyStatus.Scheduled;
        }

        public bool IsAnySuggestedThemeApproved()
        {
            return SuggestedThemes.Exists(t => t.IsApproved);
        }

        public void AddApartmentResponse(ApartmentAssemblyResponse response)
        {
            if (ApartmentResponses == null)
            {
                ApartmentResponses = new List<ApartmentAssemblyResponse>();
            }
            if (response != null)
            {
                ApartmentResponses.Add(response);
            }
        }
    }
}
