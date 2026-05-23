using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class ResidentBookingRequestDto
    {
        public long Id { get; set; }
        public long RoomId { get; set; }// prostorija za koju je zahtjev napravljen
        public string RoomName { get; set; } = string.Empty;
        public string RentType { get; set; } = string.Empty;// da li se prostorija iznajmljuje na 1 ili više dana
        public string StartDate { get; set; } = string.Empty;
        public string EndDate { get; set; } = string.Empty;

        // Spec 2.5: "kada zahtjev za iznajmljivanje prostorije na 1 dan bude odobren,
        //            biće prikazan i tačan datum za koji je iznajmljena prostorija"
        // Ovo polje popunjava DB samo ako je status Approved i RentType == OneDay.
        public string? ApprovedDate { get; set; }
        public string Status { get; set; } = string.Empty; // "na čekanju", "na čekanju: promena termina", "odobren", "odbijen"

        // Prikaz statusa na srpskom za UI
        public string StatusLabel => Status switch
        {
            "Pending" => "Na čekanju",
            "DateChange" => "Na čekanju – promena termina",
            "Approved" => "Odobren",
            "Rejected" => "Odbijen",
            _ => Status
        };

        public string RentTypeLabel => RentType == "OneDay" ? "Na 1 dan" : "Na više dana";
        public bool CanCancel => Status is "Pending" or "DateChange"; // stanar može otkazati zahtjev dok je "na čekanju" ili "na čekanju – promena termina"
        public bool CanAcceptDateChange => Status == "DateChange"; // ako je status "na čekanju – promena termina", stanar može prihvatiti novi termin
    }
}
