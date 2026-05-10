using CommunityHub.Application.API.Public;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using AutoMapper;
using CommunityHub.Application.Core.Attributes;


namespace CommunityHub.Application.Core.UseCases
{
    public class SharedRoomService : ISharedRoomService
    {
        private readonly ISharedRoomRepository _sharedRoomRepository;
        private readonly IMapper _mapper;

        public SharedRoomService(ISharedRoomRepository sharedRoomRepository, IMapper mapper)
        {
            _sharedRoomRepository = sharedRoomRepository;
            _mapper = mapper;
        }

        [Transactional]
        public long Register(RegisterSharedRoomDto dto)
        {
            SharedRoom sharedRoom = _mapper.Map<SharedRoom>(dto);
            long newRoomId = _sharedRoomRepository.Insert(sharedRoom);

            return newRoomId;
        }

        public List<SharedRoomDto> GetAllInBuilding(long buildingId)
        {
            List<SharedRoom> sharedRooms = _sharedRoomRepository.GetAllByBuildingId(buildingId);
            return _mapper.Map<List<SharedRoomDto>>(sharedRooms);
        }
    }
}
