using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class DonationProfile : Profile
    {
        public DonationProfile()
        {
            CreateMap<Donation, DonationDto>()
                .ForMember(dest => dest.CategoryDisplay,
                    opt => opt.MapFrom(src => GetCategoryDisplay(src.Category)));

            CreateMap<DistrictExpense, DistrictExpenseDto>()
                .ForMember(dest => dest.CategoryDisplay,
                    opt => opt.MapFrom(src => GetCategoryDisplay(src.Category)));
        }

        public static string GetCategoryDisplay(DonationCategory category) => category switch
        {
            DonationCategory.StreetArrangement => "Uređenje ulica",
            DonationCategory.ParkArrangement => "Uređenje parkova",
            DonationCategory.Lighting => "Rasveta",
            DonationCategory.Cleanliness => "Čistoća",
            DonationCategory.Greenery => "Zelenilo",
            DonationCategory.EmergencyRepairs => "Hitne popravke",
            DonationCategory.Other => "Ostalo",
            _ => category.ToString()
        };
    }
}