using AutoMapper;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.Core.Mappers
{
    public class CitizenProfile : Profile
    {
        public CitizenProfile()
        {
            CreateMap<Citizen, CitizenDto>()
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.CurrentDistrict.City != null ? src.CurrentDistrict.City.Id : (long?)null))
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.CurrentDistrict.City != null ? src.CurrentDistrict.City.Name : null))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.CurrentDistrict.City != null && src.CurrentDistrict.City.Country != null ? src.CurrentDistrict.City.Country.Name : null))
                .ForMember(dest => dest.AddressId, opt => opt.MapFrom(src => src.Address != null ? src.Address.Id : 0))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User != null ? src.User.Id : 0))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.Number, opt => opt.MapFrom(src => src.Address.Number))
                .ForMember(dest => dest.CurrentDistrictName, opt => opt.MapFrom(src => src.CurrentDistrict != null ? src.CurrentDistrict.Name : null));
        }
    }
}
