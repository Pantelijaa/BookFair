using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Mappers
{
    public class BudgetCategoryProfile : Profile
    {
        public BudgetCategoryProfile() {
            CreateMap<BudgetCategory, BudgetCategoryDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District != null ? src.District.Id : 0))
                .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District != null ? src.District.Name : string.Empty))
                .ForMember(dest => dest.AmountCollected, opt => opt.MapFrom(src => src.AmountCollected))
                .ForMember(dest => dest.AmountSpent, opt => opt.MapFrom(src => src.AmountSpent));
        }
    }
}
