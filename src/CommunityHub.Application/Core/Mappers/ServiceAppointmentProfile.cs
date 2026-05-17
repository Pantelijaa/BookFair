using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class ServiceAppointmentProfile : Profile
    {
        public ServiceAppointmentProfile()
        {
            CreateMap<ServiceAppointment, ServiceAppointmentDto>()
                .ForMember(dest => dest.ServiceId, opt => opt.MapFrom(src => src.Service.Id))
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service.Name))
                .ForMember(dest => dest.ProviderId, opt => opt.MapFrom(src => src.Service.Provider.Id))
                .ForMember(dest => dest.ProviderFirstName, opt => opt.MapFrom(src => src.Service.Provider.Name))
                .ForMember(dest => dest.ProviderLastName, opt => opt.MapFrom(src => src.Service.Provider.Surname))
                .ForMember(dest => dest.CoordinatorId, opt => opt.MapFrom(src => src.Coordinator.Id))
                .ForMember(dest => dest.AppointmentDateTime, opt => opt.MapFrom(src => src.ScheduledDate))
                .ForMember(dest => dest.DurationHours, opt => opt.MapFrom(src => src.DurationHours))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.IsAllDay ? "Ceo dan" : "Po času"));
        }
    }
}
