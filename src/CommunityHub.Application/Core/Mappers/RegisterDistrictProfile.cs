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
        public RegisterDistrictProfile() {
            CreateMap<StreetDto, Street>()
                .ConstructUsing(src => new Street(
                    src.Name,src.StartNumber,src.EndNumber
                ));
            CreateMap<RegisterDistrictDto, District>()
                .ConstructUsing((src, context) => new District(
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
        }
    }
}
