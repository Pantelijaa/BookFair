using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class AdvertisementDto
    {
        //koristi se za prikaz oglasa na ui, sadrzi i neke dodatne informacije o rezidentu koje su potrebne za prikaz
        public long Id { get; set; }

        public long ResidentID { get; set; }
        public string ResidentName { get; set; } = string.Empty;
        public string ResidentSurname { get; set; } = string.Empty;

        public long BuildingId  { get; set; }
        public string Description {  get; set; } = string.Empty;

        public string StartDate { get; set; } = string.Empty; 
        public string EndDate { get; set; } = string.Empty;

        public string Category {  get; set; } = string.Empty;
        public string Type {  get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
