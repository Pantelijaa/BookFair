using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class BookedTimeslotDto
    {
        //prenosi rezervisane termine na ui
        public long Id { get; set; }
        public string Date { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;

        //Opis oglasa koji je rezervisao ovaj termin.
        public string BookingAdDescription { get; set; } = string.Empty;

        //Ime i prezime stanara koji je rezervisao termin.
        public string BookingResidentFullName { get; set; } = string.Empty;

        //Prikaz termina u UI-u: 16:00 : 17:00
        public string TimeRange => $"{StartTime} – {EndTime}";
    }
}
