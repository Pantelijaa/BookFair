using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class EventProfile : Profile
    {
        public EventProfile()
        {
            CreateMap<EventItem, EventItemDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.IsTaken, opt => opt.MapFrom(src => src.IsTaken()));

            CreateMap<Event, EventDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.OrganizerCitizenId, opt => opt.MapFrom(src => src.OrganizerCitizenId))
                .ForMember(dest => dest.OrganizerName, opt => opt.Ignore())
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date))
                .ForMember(dest => dest.StartTime, opt => opt.MapFrom(src => src.StartTime))
                .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.Duration))
                .ForMember(dest => dest.MinVolunteers, opt => opt.MapFrom(src => src.MinVolunteers))
                .ForMember(dest => dest.CurrentVolunteerCount, opt => opt.MapFrom(src => src.Applications.Count))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.RequiredItems, opt => opt.MapFrom(src => src.RequiredItems))
                .ForMember(dest => dest.ApplicantCitizenIds, opt => opt.MapFrom(src => src.Applications.Select(a => a.CitizenId)));
        }
    }
}