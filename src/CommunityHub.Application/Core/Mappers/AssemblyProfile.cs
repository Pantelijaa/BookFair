using AutoMapper;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.Core.Mappers
{
    public class AssemblyProfile : Profile
    {

        public AssemblyProfile()
        {
            CreateMap<ScheduleAssemblyDto, Assembly>()
                .ConstructUsing((src, context) => new Assembly(
                    src.ScheduledTime,
                    AssemblyStatus.Scheduled,
                    new Building(src.BuildingId, null!, null!, null!, null!, 0, new List<Floor>(), new List<BuildingImage>()),
                    src.Themes != null ?
                        context.Mapper.Map<List<InitialAssemblyTheme>>(src.Themes)
                        : new List<InitialAssemblyTheme>(),
                    new List<SuggestedAssemblyTheme>(),
                    new List<ApartmentAssemblyResponse>()
                ));


            CreateMap<ScheduleAssemblyDto, InitialAssemblyTheme>()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Themes != null && src.Themes.Count > 0 ? src.Themes[0] : string.Empty));

            CreateMap<Assembly, AssemblyDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.HeldAtAddress, opt => opt.MapFrom(src => $"{src.HeldAt.Address.Street} {src.HeldAt.Address.Number}"))
                .ForMember(dest => dest.InitalThemes, opt => opt.MapFrom(src => src.InitialThemes))
                .ForMember(dest => dest.SuggestedThemes, opt => opt.MapFrom(src => src.SuggestedThemes))
                .ForMember(dest => dest.ApartmentResponses, opt => opt.MapFrom(src => src.ApartmentResponses));

            CreateMap<InitialAssemblyTheme, InitialAssemblyThemeDto>().ReverseMap();

            CreateMap<SuggestedAssemblyTheme, SuggestedAssemblyThemeDto>()
                .ForMember(dest => dest.SuggestorId, opt => opt.MapFrom(src => src.SuggestedBy.Id));
                
            CreateMap<ApartmentAssemblyResponse, ApartmentAssemblyResponseDto>()
                .ForMember(dest => dest.ApartmentId, opt => opt.MapFrom(src => src.Apartment.Id))
                .ForMember(dest => dest.ApartmentNumber, opt => opt.MapFrom(src => src.Apartment.Number))

        }
    }
}
