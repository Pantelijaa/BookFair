using AutoMapper;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Application.Core.UseCases
{
    public class DistrictService :IDistrictService, IDisposable
    {
        private readonly IUnitOfWork _uow;
        private readonly DistrictDbRepository _districtRepo;
        private readonly IMapper _mapper;

        public DistrictService(
            IUnitOfWork uow,
            DistrictDbRepository districtRepo,
            IMapper mapper)
        {
            _uow = uow;
            _districtRepo = districtRepo;
            _mapper = mapper;
        }
        public List<District> GetAllByCoordinatorId(long coordinatorId)
        {
            _uow.BeginTransaction();
            try
            {
                List<District> districts = _districtRepo.GetAllByCoordinatorId(coordinatorId);
                _uow.Commit();
                return districts;
            }
            catch
            {
                _uow.Rollback();
                throw;
            }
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
