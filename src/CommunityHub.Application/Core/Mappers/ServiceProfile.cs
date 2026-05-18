using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class ServiceProfile : Profile
    {
        public ServiceProfile()
        {
            CreateMap<PriceDto, Price>()
                .ConstructUsing(src => new Price(src.Amount, src.ValidFrom, src.ValidTo));

            CreateMap<Price, PriceDto>()
                .ForMember(dest => dest.DisplayText, opt => opt.MapFrom(src => src.ToDisplayText()));
            /*
            CreateMap<Service, ServiceListItemDto>()
                .ForMember(dest => dest.PaymentTypeLabel, opt => opt.MapFrom(src => src.PaymentType == PaymentType.PerHour ? "Po satu" : "Po usluzi"))
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City.Name))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.City.Country.Name));*/
            CreateMap<Service, ServiceDto>()
                .ForMember(dest => dest.PaymentType, opt => opt.MapFrom(src => src.GetPaymentTypeLabel()))
                .ForMember(dest => dest.ProviderId, opt => opt.MapFrom(src => src.Provider.Id))
                .ForMember(dest => dest.ProviderFirstName, opt => opt.MapFrom(src => src.Provider.Name))
                .ForMember(dest => dest.ProviderLastName, opt => opt.MapFrom(src => src.Provider.Surname))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District.Id))
                .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District.Name))
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.District.City.Id))
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.District.City.Name))
                .ForMember(dest => dest.CountryId, opt => opt.MapFrom(src => src.District.City.Country.Id))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.District.City.Country.Name))
                .ForMember(dest => dest.CurrentPrice, opt => opt.MapFrom(src => src.GetCurrentPrice().Amount))
                .ForMember(dest => dest.ImagePaths, opt =>
                    opt.MapFrom(src => src.Images.Select(i => i.Path).ToList()));
        }
    }
}
