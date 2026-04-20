using CommunityHub.Application.API.Public;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using AutoMapper;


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

        public void Register(RegisterSharedRoomDto dto, long managerId)
        {
            SharedRoom sharedRoom = _mapper.Map<SharedRoom>(dto);
            _sharedRoomRepository.Insert(sharedRoom);
        }
    }
}
