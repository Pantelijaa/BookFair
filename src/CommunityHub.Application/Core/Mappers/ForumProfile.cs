using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class ForumProfile : Profile
    {
        public ForumProfile()
        {
            CreateMap<Forum, ForumListItemDto>()
                .ForMember(dest => dest.CreatorName, opt => opt.MapFrom(src => $"{src.Creator.Name} {src.Creator.Surname}"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status == ForumStatus.Open ? "Otvoren" : "Zatvoren"));
        }
    }
}
