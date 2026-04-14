using AutoMapper;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using System;

namespace CommunityHub.Application.Core.UseCases
{
    public class CitizenService : ICitizenService, IDisposable
    {
        private readonly IUnitOfWork _uow;
        private readonly CitizenDbRepository _citizenRepo;
        private readonly IMapper _mapper;

        public CitizenService(
            IUnitOfWork uow,
            CitizenDbRepository citizenRepo,
            IMapper mapper)
        {
            _uow = uow;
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
        public void UpdateCurrentDistrict(long citizenId, long districtId)
        {
            _citizenRepo.UpdateCurrentDistrict(citizenId, districtId);
        }

        /// <summary>
        /// Kreira novog građanina (registracija)
        /// </summary>
        public long Register(CitizenDto citizenDto)
        {
            _uow.BeginTransaction();
            try
            {
                var citizen = _mapper.Map<Citizen>(citizenDto);
                long citizenId = _citizenRepo.Insert(citizen);

                _uow.Commit();
                return citizenId;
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