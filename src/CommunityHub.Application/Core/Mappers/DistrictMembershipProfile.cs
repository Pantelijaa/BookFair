using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class DistrictMembershipProfile : Profile
    {
        public DistrictMembershipProfile() { 
            CreateMap<DistrictMembership, DistrictMembershipDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Citizen.User.Id))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District.Id))
                .ForMember(dest => dest.AddressId, opt => opt.MapFrom(src => src.Citizen.Address.Id))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Citizen.User.Name))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Citizen.User.Surname))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Citizen.Address.Street))
                .ForMember(dest => dest.AddressNumber, opt => opt.MapFrom(src => src.Citizen.Address.Number))
                .ForMember(dest => dest.JoinDate, opt => opt.MapFrom(src => src.JoiningDate));
                
        }
    }
}
