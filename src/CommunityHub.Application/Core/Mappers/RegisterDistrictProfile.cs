using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class RegisterDistrictProfile : Profile
    {
        public RegisterDistrictProfile()
        {
            CreateMap<StreetDto, Street>()
                .ConstructUsing(src => new Street(
                    src.Name, src.StartNumber, src.EndNumber
                ));

            CreateMap<Street, StreetDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.StartNumber, opt => opt.MapFrom(src => src.StartNumber))
                .ForMember(dest => dest.EndNumber, opt => opt.MapFrom(src => src.EndNumber));

            CreateMap<RegisterDistrictDto, District>()
                .ConstructUsing((src, context) => new District(
                    src.Id,
                    null!,
                    src.Name,
                    src.Description,
                    src.Streets != null
                        ? context.Mapper.Map<List<Street>>(src.Streets)
                        : new List<Street>(),
                    new City(src.CityId, src.CityName, null!),
                    src.ImagePaths != null
                        ? src.ImagePaths.Select(path => new DistrictImage(path)).ToList()
                        : new List<DistrictImage>()
                ));

            CreateMap<District, RegisterDistrictDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.City != null ? src.City.Id : 0))
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City != null ? src.City.Name : ""))
                .ForMember(dest => dest.CountryId, opt => opt.MapFrom(src => src.City != null && src.City.Country != null ? src.City.Country.Id : 0))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.City != null && src.City.Country != null ? src.City.Country.Name : ""))
                .ForMember(dest => dest.Streets, opt => opt.MapFrom(src => src.Streets ?? new List<Street>()))
                .ForMember(dest => dest.ImagePaths, opt => opt.MapFrom(src => src.Images != null ? src.Images.Select(img => img.Url).ToList() : new List<string>()))
                .ForMember(dest => dest.Budget, opt => opt.MapFrom(src => src.Budget));
        }
    }
}