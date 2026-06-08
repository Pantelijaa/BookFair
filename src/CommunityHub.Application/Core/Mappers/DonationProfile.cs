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
                .ForMember(dest => dest.CitizenId, opt => opt.MapFrom(src => src.Citizen.Id))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(dest => dest.Id))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.Category.District.Id))
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Category.Id))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.DonatedAt, opt => opt.MapFrom(src => src.DonatedAt))
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount));

            CreateMap<DistrictExpense, DistrictExpenseDto>()
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Category.Id))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.Category.District.Id))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.RecordedAt, opt => opt.MapFrom(src => src.RecordedAt));
        }
    }
}