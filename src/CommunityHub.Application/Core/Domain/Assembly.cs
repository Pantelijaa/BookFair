using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{

    public enum AssemblyStatus
    {
        Scheduled,
        Confirmed,
        Canceled,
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

        public bool ApproveSuggestedTheme(long themeId)
        {
            if (IsWithinDay()) {
                return false;
            }

            return SuggestedThemes.Find(t => t != null && t.Id == themeId)?.Approve() ?? false;
        }

        public bool IsWithinDay()
        {
            var hoursUntil = (ScheduledTime - DateTime.Now).TotalHours;
            return hoursUntil >= 0 && hoursUntil <= 24;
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

        public bool AutoApproveFirstUnapprovedTheme()
        {
            var themeToApprove = SuggestedThemes.FirstOrDefault(t => !t.IsApproved);
            if (themeToApprove != null)
            {
                return themeToApprove.Approve();
            }
            return false;
        }

        public void RegisterAttendance(Apartment apartment, int totalApartmentsInBuilding)
        {
            SetAttendance(apartment, totalApartmentsInBuilding, hasAccepted: true);
        }

        public void CancelAttendance(Apartment apartment, int totalApartmentsInBuilding)
        {
            SetAttendance(apartment, totalApartmentsInBuilding, hasAccepted: false);
        }

        // Zajednička privatna metoda 
        private void SetAttendance(Apartment apartment, int totalApartmentsInBuilding, bool hasAccepted)
        {
            if (ScheduledTime <= DateTime.Now)
                throw new InvalidOperationException("Skupština je već održana.");
            if (Status == AssemblyStatus.Canceled)
                throw new InvalidOperationException("Skupština je otkazana.");
            if (IsWithinDay())
            {
                string akcija = hasAccepted ? "prijaviti" : "otkazati";
                throw new InvalidOperationException($"Nije moguće {akcija} prisustvo manje od 24h pre skupštine.");
            }

            // Pronađi i ukloni stari odgovor ako postoji
            var existing = ApartmentResponses.Find(r => r.Apartment.Id == apartment.Id);
            if (existing != null)
                ApartmentResponses.Remove(existing);

            // Dodaj novi odgovor (true ili false)
            ApartmentResponses.Add(new ApartmentAssemblyResponse(hasAccepted, Id, apartment));

            // Preračunaj status zgrade
            RecalculateStatus(totalApartmentsInBuilding);
        }

        // Spec: "Stanar može predložiti teme za skupštinu najkasnije 24h pred održavanje skupštine."
        public void SuggestTheme(string description, User suggestedBy)
        {
            if (ScheduledTime <= DateTime.Now)
                throw new InvalidOperationException("Skupština je već održana.");
            if (Status == AssemblyStatus.Canceled)
                throw new InvalidOperationException("Skupština je otkazana.");
            if (IsWithinDay())
                throw new InvalidOperationException(
                    "Nije moguće predložiti temu manje od 24h pre skupštine.");

            SuggestedThemes.Add(new SuggestedAssemblyTheme(description, Id, suggestedBy, false));
        }

        // Spec: "ako 24h pred sastanak nije prikupljeno više od 50% stanova, status skupštine postaje 'otkazana'"
        // Poziva ga background job iz AssemblyService
        public void CancelDueToLowAttendance(int totalApartmentsInBuilding)
        {
            if (Status == AssemblyStatus.Canceled) return;
            if (Status == AssemblyStatus.Confirmed) return; // Confirmed = prešao 50%, ne otkazuje se

            // Rok je prošao ako je skupština unutar 24h ILI već je prošla
            bool deadlineReached = (ScheduledTime - DateTime.Now).TotalHours <= 24;
            if (!deadlineReached) return;

            int acceptedCount = ApartmentResponses.Count(r => r.HasAccepted);
            double percentage = totalApartmentsInBuilding > 0
                ? (double)acceptedCount / totalApartmentsInBuilding
                : 0;

            if (percentage <= 0.5)
                Status = AssemblyStatus.Canceled;
        }

        // preračunava status nakon svake promjene prisustva
        private void RecalculateStatus(int totalApartments)
        {
            if (totalApartments == 0) return;
            int acceptedCount = ApartmentResponses.Count(r => r.HasAccepted);
            double percentage = (double)acceptedCount / totalApartments;

            if (percentage > 0.5)
                Status = AssemblyStatus.Confirmed;
            else if (Status == AssemblyStatus.Confirmed)
                Status = AssemblyStatus.Scheduled;
            // Ako je Scheduled i ispod 50% — ostaje Scheduled
        }
    }
}
