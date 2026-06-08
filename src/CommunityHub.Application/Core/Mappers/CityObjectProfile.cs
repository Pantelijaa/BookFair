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
            MapDtoToCityObject();
            MapReservationHistoryToDto();
            MapReservationDtoToDomain();
        }

        private void MapDtoToCityObject()
        {
            CreateMap<CityObjectDto, CityObject>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.District, opt => opt.MapFrom(src => new District(src.DistrictId, null!, src.DistrictName, null!, null!, null!, null!)))
                .ForMember(dest => dest.VoteCount, opt => opt.MapFrom(src => src.VoteCount))
                .ForMember(dest => dest.LastVisitDate, opt => opt.MapFrom(src => src.LastVisitDate));
        }
        private void MapCityObjectToDto()
        {
            CreateMap<CityObject, CityObjectDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District.Id))
                .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District.Name))
                .ForMember(dest => dest.VoteCount, opt => opt.MapFrom(src => src.VoteCount))
                .ForMember(dest => dest.LastVisitDate, opt => opt.MapFrom(src => src.LastVisitDate));
        }

        private void MapReservationHistoryToDto()
        {
            CreateMap<CityObjectReservation, CityObjectReservationDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CityObjectId, opt => opt.MapFrom(src => src.CityObject.Id))
                .ForMember(dest => dest.CityObjectName, opt => opt.MapFrom(src => src.CityObject != null ? src.CityObject.Name : ""))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.CityObject.District.Id))
                .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.CityObject != null ? src.CityObject.District.Name : ""))
                .ForMember(dest => dest.ReservationDateStart, opt => opt.MapFrom(src => src.ReservationDateStart))
                .ForMember(dest => dest.ReservationDateEnd, opt => opt.MapFrom(src => src.ReservationDateEnd))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));
        }
        private void MapReservationDtoToDomain()
        {
            CreateMap<CityObjectReservationDto, CityObjectReservation>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CityObject, opt => opt.MapFrom(src => new CityObject(src.CityObjectId, src.CityObjectName, null!, src.DistrictId, src.DistrictName)))
                .ForMember(dest => dest.ReservationDateStart, opt => opt.MapFrom(src => src.ReservationDateStart))
                .ForMember(dest => dest.ReservationDateEnd, opt => opt.MapFrom(src => src.ReservationDateEnd))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));
        }
    }
}