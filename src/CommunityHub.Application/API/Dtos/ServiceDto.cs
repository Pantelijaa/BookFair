using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class ServiceDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string PaymentType { get; set; }
        
        public long ProviderId { get; set; }
        public string ProviderFirstName { get; set; }
        public string ProviderLastName { get; set; }
        
        public long DistrictId { get; set; }
        public string DistrictName { get; set; }
        
        public long CityId { get; set; }
        public string CityName { get; set; }
        
        public long CountryId { get; set; }
        public string CountryName { get; set; }
        
        public decimal CurrentPrice { get; set; }
        public List<string> ImagePaths { get; set; }
    }
}
