using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class AdvertisementProfile : Profile
    {
        public AdvertisementProfile()
        {
            MapCreateDtoToAdvertisement();
            MapAdvertisementToDto();
            MapTimeSlotToDto();

            CreateMap<AdvertisementCategory, string>().ConvertUsing(src => src.ToString());
        }

        private void MapCreateDtoToAdvertisement()
        {
            CreateMap<CreateAdvertisementDto, Advertisement>()
                .ConstructUsing((src, _) => new Advertisement(
                    resident: new User(src.ResidentId, string.Empty, string.Empty, string.Empty, string.Empty, DateTime.MinValue, Role.Resident),
                    building: new Building(src.BuildingId, null!, null!, null!, null!, 0, new List<Floor>(), new List<BuildingImage>()),
                    description: src.Description,
                    startDate: DateOnly.Parse(src.StartDate),
                    endDate: DateOnly.Parse(src.EndDate),
                    category: Enum.Parse<AdvertisementCategory>(src.Category),
                    type: Enum.Parse<AdvertisementType>(src.Type)
                )).ForAllMembers(opt => opt.Ignore()); //sve je urađeno u konstruktoru, ne treba mapirati pojedinačna svojstva automatski
        }

        private void MapAdvertisementToDto  ()
        {
            CreateMap<Advertisement, AdvertisementDto>()
                .ForMember(dest => dest.ResidentID, opt => opt.MapFrom(src => src.Resident.Id))
                .ForMember(dest => dest.ResidentName, opt => opt.MapFrom(src => src.Resident.Name))
                .ForMember(dest => dest.ResidentSurname, opt => opt.MapFrom(src => src.Resident.Surname))
                .ForMember(dest => dest.BuildingId, opt => opt.MapFrom(src => src.Building.Id))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category.ToString()))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }

        private void MapTimeSlotToDto()
        {
            CreateMap<Timeslot, TimeSlotDto>()
                .ForMember(dest => dest.AdvertisementId, opt => opt.MapFrom(src => src.Advertisement.Id))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.StartTime, opt => opt.MapFrom(src => src.StartTime.ToString("HH:mm")))
                .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => src.EndTime.ToString("HH:mm")));
        }
    }
}