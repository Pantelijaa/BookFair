using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;
using System;

namespace CommunityHub.Application.Core.Mappers
{
    public class DistrictMeetingProfile : Profile
    {
        public DistrictMeetingProfile()
        {
            CreateMap<DistrictMeeting, DistrictMeetingDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District.Id))
                .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District.Name))
                .ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.Subject.ToString()))
                .ForMember(dest => dest.MeetingTime, opt => opt.MapFrom(src => src.MeetingTime))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.DateRangeStart, opt => opt.MapFrom(src => src.DateRangeStart))
                .ForMember(dest => dest.DateRangeEnd, opt => opt.MapFrom(src => src.DateRangeEnd))
                .ForMember(dest => dest.ScheduledDate, opt => opt.MapFrom(src => src.ScheduledDate))
                .ForMember(dest => dest.DisplayDate, opt => opt.MapFrom(src => src.GetTimeOrRange()))
                .ForMember(dest => dest.IsVotingDeadlinePassed, opt => opt.MapFrom(src => src.IsVotingDeadlineReached()));

            CreateMap<DistrictMeetingDto, DistrictMeeting>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Subject, opt => opt.MapFrom(src => Enum.Parse<MeetingSubject>(src.Subject)))
                .ForMember(dest => dest.MeetingTime, opt => opt.MapFrom(src => src.MeetingTime))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Enum.Parse<MeetingStatus>(src.Status)))
                .ForMember(dest => dest.DateRangeStart, opt => opt.MapFrom(src => src.DateRangeStart))
                .ForMember(dest => dest.DateRangeEnd, opt => opt.MapFrom(src => src.DateRangeEnd))
                .ForMember(dest => dest.ScheduledDate, opt => opt.MapFrom(src => src.ScheduledDate))
                .ForMember(dest => dest.District, opt => opt.Ignore());
        }
    }
}