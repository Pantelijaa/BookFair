using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class ResidentBookingRequestDto
    {
        public long Id { get; set; }
        public long RoomId { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public string RentType { get; set; } = string.Empty;

        // Opseg koji je stanar prvobitno zadao – uvijek prikazivati u koloni "Traženi opseg datuma"
        public string StartDate { get; set; } = string.Empty;
        public string EndDate { get; set; } = string.Empty;

        // Predloženi (novi) opseg koji je manager ponudio kad je termin zauzet.
        // Neprazan samo kad je status DateChange.
        public string? ProposedStartDate { get; set; }
        public string? ProposedEndDate { get; set; }

        // Spec 2.5: tačan datum za single-day odobrene zahtjeve
        public string? ApprovedDate { get; set; }
        public string Status { get; set; } = string.Empty;

        public string StatusLabel => Status switch
        {
            "Pending" => "Na čekanju",
            "DateChange" => "Na čekanju – promena termina",
            "Approved" => "Odobren",
            "Rejected" => "Odbijen",
            _ => Status
        };

        public string RentTypeLabel => RentType == "OneDay" ? "Na 1 dan" : "Na više dana";
        public bool CanCancel => Status is "Pending" or "DateChange";
        public bool CanAcceptDateChange => Status == "DateChange";
    }
}