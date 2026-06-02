using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class CityObjectProfile : Profile
    {
        public CityObjectProfile()
        {
            MapCityObjectToDto();
            MapReservationHistoryToDto();
        }

        private void MapCityObjectToDto()
        {
            CreateMap<CityObject, CityObjectDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId))
                .ForMember(dest => dest.VoteCount, opt => opt.MapFrom(src => src.VoteCount))
                .ForMember(dest => dest.LastVisitDate, opt => opt.MapFrom(src => src.LastVisitDate));
        }

        private void MapReservationHistoryToDto()
        {
            CreateMap<CityObjectReservation, CityObjectReservationHistoryDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CityObjectId, opt => opt.MapFrom(src => src.CityObjectId))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId))
                .ForMember(dest => dest.ReservationDateStart, opt => opt.MapFrom(src => src.ReservationDateStart))
                .ForMember(dest => dest.ReservationDateEnd, opt => opt.MapFrom(src => src.ReservationDateEnd))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));
        }
    }
}