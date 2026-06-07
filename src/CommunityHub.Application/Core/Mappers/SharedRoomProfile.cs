using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class SharedRoomProfile : Profile
    {
        public SharedRoomProfile()
        {
            CreateMap<RegisterSharedRoomDto, SharedRoom>()
                .ConstructUsing((src, context) => new SharedRoom(
                    src.Name,
                    src.Description,
                    new Floor(src.FloorId, src.FloorNumber),
                    new Building(src.BuildingId, null!, null!, null!, null!, 0, new List<Floor>(), new List<BuildingImage>()),
                    Enum.Parse<SharedRoomRentType>(src.RentType)
                ));

            CreateMap<SharedRoom, SharedRoomDto>()
                .ForMember(dest => dest.RentType, opt => opt.MapFrom(src => src.RentType.ToString()))
                .ForMember(dest => dest.Bookings, opt => opt.MapFrom(src => src.Bookings));

            CreateMap<SharedRoomBooking, SharedRoomBookingDto>()
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.ToString("yyyy-MM-dd")));

            CreateMap<SharedRoomBookingRequest, SharedRoomBookingRequestDTO>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.SharedRoom.Name))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.SharedRoom.Id))
                .ForMember(dest => dest.RoomType, opt => opt.MapFrom(src => src.SharedRoom.RentType.ToString()))
                .ForMember(dest => dest.RequesterName, opt => opt.MapFrom(src => src.Resident.Name))
                .ForMember(dest => dest.RequesterSurname, opt => opt.MapFrom(src => src.Resident.Surname))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.ToString("yyyy-MM-dd")));

            // Spec 2.5: mapping za prikaz zahtjeva na strani stanara
            CreateMap<SharedRoomBookingRequest, ResidentBookingRequestDto>()
                .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.SharedRoom.Id))
                .ForMember(dest => dest.RoomName, opt => opt.MapFrom(src => src.SharedRoom.Name))
                .ForMember(dest => dest.RentType, opt => opt.MapFrom(src => src.SharedRoom.RentType.ToString()))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate.ToString("dd.MM.yyyy")))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.ToString("dd.MM.yyyy")))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.ApprovedDate, opt => opt.MapFrom(src =>
                    src.Status == SharedRoomBookingRequestStatus.Approved && src.SharedRoom.IsSingleDayRent()
                        ? src.StartDate.ToString("dd.MM.yyyy") : null));
        }
    }
}
