using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class ProblemProfile : Profile
    {
        public ProblemProfile() 
        {
            CreateMap<Problem, ProblemDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ResidentName, opt => opt.MapFrom(src => src.Reporter.Name))
                .ForMember(dest => dest.ResidentSurname, opt => opt.MapFrom(src => src.Reporter.Surname))
                .ForMember(dest => dest.BuiuldingStreet, opt => opt.MapFrom(src => src.Building.Address.Street))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Building.Address.Number))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));
        }
    }
}
