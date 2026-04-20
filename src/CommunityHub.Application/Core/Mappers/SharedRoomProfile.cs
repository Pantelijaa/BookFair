using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;
using System;
using System.Collections.Generic;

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
                    new Floor(src.FloorNumber, new List<Apartment>()),
                    new Building(src.BuildingId, null!, null!, null!, null!, 0, new List<Floor>(), new List<BuildingImage>()),
                    Enum.Parse<SharedRoomRentType>(src.RentType)
                ));
        }
    }
}
