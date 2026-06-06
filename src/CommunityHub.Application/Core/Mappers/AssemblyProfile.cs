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

        }
    }
}
