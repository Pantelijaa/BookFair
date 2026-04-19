using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Xml.Linq;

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
        public List<RegisterDistrictDto> GetAllByCoordinatorId(long coordinatorId)
        {
            return _uow.ExecuteInTransaction(() =>
            {
                List<District> districts = _districtRepo.GetAllByCoordinatorId(coordinatorId);
                return _mapper.Map<List<RegisterDistrictDto>>(districts);
            });
        }
        public void Register(RegisterDistrictDto dto, long coordinatorId)
        {
            _uow.ExecuteInTransaction(() =>
            {
                District district = _mapper.Map<District>(dto);
                long districtId = _districtRepo.Insert(district, coordinatorId);
            });
        }

        /// <summary>
        /// Vraća kvart po ID-u sa učitanim ulicama i slikama
        /// </summary>
        public RegisterDistrictDto? GetByIdWithStreets(long districtId)
        {
            var district = _districtRepo.GetByIdWithStreets(districtId);
            return _mapper.Map<RegisterDistrictDto>(district);
        }

        /// <summary>
        /// Pretraga kvartova po kriterijumima
        /// </summary>
        public List<RegisterDistrictDto> Search(string? name, string? street, int? streetNumber, long? cityId)
        {
            var districts = _districtRepo.Search(name, street, streetNumber, cityId);
            return _mapper.Map<List<RegisterDistrictDto>>(districts);
        }

        public void Dispose()
        {
            _uow.Dispose();
        }
    }
}
