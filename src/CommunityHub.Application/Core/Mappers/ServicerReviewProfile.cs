using AutoMapper;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Mappers
{
    public class ServicerReviewProfile : Profile
    {
        public ServicerReviewProfile() {
            CreateMap<ServicerReview, ServiceReviewDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
                .ForMember(dest => dest.QualityRating, opt => opt.MapFrom(src => src.QualityRating))
                .ForMember(dest => dest.CommunicationRating, opt => opt.MapFrom(src => src.CommunicationRating))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.ServiceAppointmentId, opt => opt.MapFrom(src => src.ServiceAppointment.Id))
                .ForMember(dest => dest.ServiceId, opt => opt.MapFrom(src => src.ServiceAppointment.Service.Id))
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.ServiceAppointment.Service.Name))
                .ForMember(dest => dest.CoordinatorId, opt => opt.MapFrom(src => src.ServiceAppointment.Coordinator.Id))
                .ForMember(dest => dest.CoordinatorName, opt => opt.MapFrom(src => src.ServiceAppointment.Coordinator.Name))
                .ForMember(dest => dest.CoordinatorSurname, opt => opt.MapFrom(src => src.ServiceAppointment.Coordinator.Surname))
                .ForMember(dest => dest.ProviderId, opt => opt.MapFrom(src => src.ServiceAppointment.Service.Provider.Id))
                .ForMember(dest => dest.ProviderName, opt => opt.MapFrom(src => src.ServiceAppointment.Service.Provider.Name))
                .ForMember(dest => dest.ProviderSurname, opt => opt.MapFrom(src => src.ServiceAppointment.Service.Provider.Surname));
            CreateMap<ServiceReviewDto, ServicerReview>().ConstructUsing(src => new ServicerReview(0,new ServiceAppointment(src.ServiceAppointmentId,null!,null!,null,0),src.Comment,src.QualityRating,src.CommunicationRating,src.CreatedAt));
        }
    }
}
