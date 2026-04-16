using AutoMapper;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.Core.Mappers
{
    public class DistrictAccessRequestProfile : Profile
    {
        public DistrictAccessRequestProfile()
        {
            CreateMap<DistrictAccessRequest, DistrictAccessRequestDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.AddressId, opt => opt.MapFrom(src => src.Citizen != null ? src.Citizen.Address.Id : 0))
                .ForMember(dest => dest.AddressName, opt => opt.MapFrom(src => src.Citizen != null ? src.Citizen.Address.Street : ""))
                .ForMember(dest => dest.AddressNumber, opt => opt.MapFrom(src => src.Citizen != null ? src.Citizen.Address.Number : 0))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District != null ? src.District.Id : 0))
                .ForMember(dest => dest.CitizenId, opt => opt.MapFrom(src => src.Citizen != null ? src.Citizen.Id : 0))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.RejectionReason, opt => opt.MapFrom(src => src.RejectionReason))
                .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District != null ? src.District.Name : ""))
                .ForMember(dest => dest.CitizenFirstName, opt => opt.MapFrom(src => src.Citizen != null ? src.Citizen.User.Name : ""))
                .ForMember(dest => dest.CitizenLastName, opt => opt.MapFrom(src => src.Citizen != null ? src.Citizen.User.Surname : ""))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }

    }
}