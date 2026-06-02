using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class CoordinatorReviewProfile : Profile
    {
        public CoordinatorReviewProfile()
        {
            CreateMap<CoordinatorReview, CoordinatorReviewDto>()
                .ForMember(dest => dest.CitizenFirstName,
                    opt => opt.MapFrom(src => src.Citizen != null ? src.Citizen.User.Name : string.Empty))
                .ForMember(dest => dest.CitizenLastName,
                    opt => opt.MapFrom(src => src.Citizen != null ? src.Citizen.User.Surname : string.Empty));
        }
    }
}