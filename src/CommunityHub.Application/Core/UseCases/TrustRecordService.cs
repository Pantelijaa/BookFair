using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class TrustRecordService : ITrustRecordService
    {
        private readonly ITrustRecordRepository _trustRecordRepo;
        private readonly ICitizenRepository _citizenRepo;
        private readonly IMapper _mapper;

        public TrustRecordService(
            ITrustRecordRepository trustRecordRepo,
            ICitizenRepository citizenRepo,
            IMapper mapper)
        {
            _trustRecordRepo = trustRecordRepo;
            _citizenRepo = citizenRepo;
            _mapper = mapper;
        }

        /// <summary>
        /// Vraća evidenciju poverenja određenog građanina u kvartu.
        /// </summary>
        public TrustRecordDto GetForCitizen(long citizenId, long districtId)
        {
            var record = _trustRecordRepo.GetByCitizenAndDistrict(citizenId, districtId)
                ?? throw new InvalidOperationException("Evidencija poverenja nije pronađena za datog građanina.");

            var dto = _mapper.Map<TrustRecordDto>(record);
            EnrichWithCitizenName(dto);
            return dto;
        }

        /// <summary>
        /// Vraća evidencije poverenja svih građana datog kvarta.
        /// </summary>
        public List<TrustRecordDto> GetAllForDistrict(long districtId)
        {
            var records = _trustRecordRepo.GetByDistrictId(districtId);
            var dtos = _mapper.Map<List<TrustRecordDto>>(records);
            dtos.ForEach(EnrichWithCitizenName);
            return dtos;
        }

        private void EnrichWithCitizenName(TrustRecordDto dto)
        {
            var citizen = _citizenRepo.GetByIdWithAddress(dto.CitizenId);
            if (citizen == null) return;
            dto.CitizenFirstName = citizen.User.Name;
            dto.CitizenLastName = citizen.User.Surname;
        }
    }
}