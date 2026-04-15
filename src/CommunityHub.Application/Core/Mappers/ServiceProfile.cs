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

            CreateMap<Service, ServiceListItemDto>()
                .ForMember(dest => dest.PaymentTypeLabel, opt => opt.MapFrom(src => src.PaymentType == PaymentType.PerHour ? "Po satu" : "Po usluzi"))
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City.Name))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.City.Country.Name));
        }
    }
}
