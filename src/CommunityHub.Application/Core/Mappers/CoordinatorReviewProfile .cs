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
            CreateMap<CoordinatorReview,AnonymousReveiwDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId))
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => src.Rating))
                .ForMember(dest => dest.Explanation, opt => opt.MapFrom(src => src.Explanation))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.ReportCount, opt => opt.MapFrom(src => src.ReportCount))
                .ForMember(dest => dest.IsRemoved, opt => opt.MapFrom(src => src.IsRemoved));
        }
    }
}