using CommunityHub.Application.API.Public;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using AutoMapper;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;


namespace CommunityHub.Application.Core.UseCases
{
    public class SharedRoomService : ISharedRoomService
    {
        private readonly ISharedRoomRepository _sharedRoomRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public SharedRoomService(ISharedRoomRepository sharedRoomRepository, IUnitOfWork uow, IMapper mapper)
        {
            _sharedRoomRepository = sharedRoomRepository;
            _uow = uow;
            _mapper = mapper;
        }

        public long Register(RegisterSharedRoomDto dto, long managerId)
        {
            return _uow.ExecuteInTransaction(() =>
            {
                SharedRoom sharedRoom = _mapper.Map<SharedRoom>(dto);

                // Wait, does Insert take managerId? If it does:
                long newRoomId = _sharedRoomRepository.Insert(sharedRoom, managerId);

                return newRoomId;
            });
        }
    }
}
