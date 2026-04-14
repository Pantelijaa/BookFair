using AutoMapper;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Application.Core.UseCases
{
    public class DistrictService :IDistrictService, IDisposable
    {
        private readonly IUnitOfWork _uow;
        private readonly IDistrictRepository _districtRepo;
        private readonly IMapper _mapper;

        public DistrictService(
            IUnitOfWork uow,
            IDistrictRepository districtRepo,
            IMapper mapper)
        {
            _uow = uow;
            _districtRepo = districtRepo;
            _mapper = mapper;
        }
        public List<District> GetAllByCoordinatorId(long coordinatorId)
        {
            throw new NotImplementedException();
            //return _districtRepo.GetAllByCoordinatorId(coordinatorId);
        }
        public void Register(RegisterDistrictDto dto, long coordinatorId)
        {
            _uow.BeginTransaction();
            try
            {
                District district = _mapper.Map<District>(dto);
                long districtId = _districtRepo.Insert(district, coordinatorId);
                _uow.Commit();
            }
            catch
            {
                _uow.Rollback();
                throw;
            }
        }
        public void Dispose()
        {
            _uow.Dispose();
        }
    }
}
