using CommunityHub.Application.API.Dtos;
using System;
using System.Linq;

namespace CommunityHub.Ui.ViewModels.Resident
{
    public class AssemblyItemViewModel
    {
        public long Id { get; set; }
        public DateTime ScheduledTime { get; set; }
        public string Status { get; set; }
        public string HeldAtAddress { get; set; }

        public List<InitialAssemblyThemeDto> InitialThemes { get; set; }
        public List<SuggestedAssemblyThemeDto> SuggestedThemes { get; set; }

        public bool MyApartmentHasResponded { get; set; }
        public bool MyApartmentAccepted { get; set; }
        public int TotalApartments { get; set; }
        public int AcceptedCount { get; set; }

        public bool IsWithin24Hours =>
            (ScheduledTime - DateTime.Now).TotalHours <= 24 && ScheduledTime > DateTime.Now;

        public bool IsAssemblyPast => ScheduledTime <= DateTime.Now;

        public bool CanRegisterOrCancel =>
            (Status == "Scheduled" || Status == "Confirmed") && !IsAssemblyPast && !IsWithin24Hours;  

        public AssemblyItemViewModel(AssemblyDto dto, int currentApartmentNumber)
        {
            Id = dto.Id;
            ScheduledTime = dto.ScheduledTime;
            Status = dto.Status;
            HeldAtAddress = dto.HeldAtAddress;

            InitialThemes = dto.InitalThemes ?? new();
            SuggestedThemes = dto.SuggestedThemes ?? new();

            TotalApartments = dto.TotalApartments;

            if (dto.ApartmentResponses != null)
            {
                AcceptedCount = dto.ApartmentResponses.Count(r => r.HasAccepted);

                // Ovde pronalazimo odgovor za stan trenutnog korisnika preko broja stana
                var myResponse = dto.ApartmentResponses.FirstOrDefault(r => r.ApartmentNumber == currentApartmentNumber);
                if (myResponse != null)
                {
                    MyApartmentHasResponded = true;
                    MyApartmentAccepted = myResponse.HasAccepted;
                }
            }
        }
    }
}