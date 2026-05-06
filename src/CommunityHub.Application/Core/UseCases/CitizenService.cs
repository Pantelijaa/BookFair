using AutoMapper;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Attributes;

namespace CommunityHub.Application.Core.UseCases
{
    public class CitizenService : ICitizenService
    {
        private readonly ICitizenRepository _citizenRepo;
        private readonly IMapper _mapper;

        public CitizenService(
            ICitizenRepository citizenRepo,
            IMapper mapper)
        {
            _citizenRepo = citizenRepo;
            _mapper = mapper;
        }

        /// <summary>
        /// Vraća građanina po User ID-u sa kompletnim podacima
        /// </summary>
        public CitizenDto? GetByUserId(long userId)
        {
            var citizen = _citizenRepo.GetByUserId(userId);
            return citizen != null ? _mapper.Map<CitizenDto>(citizen) : null;
        }

        /// <summary>
        /// Vraća građanina po ID-u
        /// </summary>
        /// 

        public CitizenDto? GetById(long citizenId)
        {
            var citizen = _citizenRepo.GetByIdWithAddress(citizenId);
            return citizen != null ? _mapper.Map<CitizenDto>(citizen) : null;
        }

        /// <summary>
        /// Ažurira trenutni kvart građanina
        /// </summary>
        [Transactional]
        public void UpdateCurrentDistrict(long citizenId, long districtId)
        {
            _citizenRepo.UpdateCurrentDistrict(citizenId, districtId);
        }

        /// <summary>
        /// Kreira novog građanina (registracija)
        /// </summary>
        [Transactional]
        public long Register(CitizenDto citizenDto)
        {
            var citizen = _mapper.Map<Citizen>(citizenDto);
            long citizenId = _citizenRepo.Insert(citizen);

            return citizenId;
        }
    }
}