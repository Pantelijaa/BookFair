using AutoMapper;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class DistrictAccessRequestService : IDistrictAccessRequestService, IDisposable
    {
        private readonly IUnitOfWork _uow;
        private readonly IDistrictAccessRequestRepository _requestRepo;
        private readonly ICitizenRepository _citizenRepo;
        private readonly IDistrictRepository _districtRepo;
        private readonly IDistrictMembershipRepository _membershipRepo;
        private readonly IMapper _mapper;

        public DistrictAccessRequestService(
            IUnitOfWork uow,
            IDistrictAccessRequestRepository requestRepo,
            ICitizenRepository citizenRepo,
            IDistrictRepository districtRepo,
            IDistrictMembershipRepository membershipRepo,
            IMapper mapper)
        {
            _uow = uow;
            _requestRepo = requestRepo;
            _citizenRepo = citizenRepo;
            _districtRepo = districtRepo;
            _membershipRepo = membershipRepo;
            _mapper = mapper;
        }

        public List<DistrictAccessRequest> GetAll(long coordinatorId)
        {
            return _requestRepo.GetByCoordinatorId(coordinatorId);
        }

        /// <summary>
        /// Kreira zahtev za pristup kvartu ili automatski učlanjuje građanina
        /// </summary>
        public DistrictJoinResultDto SubmitJoinRequest(long citizenId, long districtId)
        {
            _uow.BeginTransaction();
            try
            {
                // Učitaj građanina sa adresom
                var citizen = _citizenRepo.GetByIdWithAddress(citizenId);
                var district = _districtRepo.GetById(districtId);
                if (citizen == null)
                    throw new Exception("Građanin nije pronađen");

                // Proveri da li je već član nekog kvarta
                if (citizen.IsMemberOfAnyDistrict())
                {
                    _uow.Rollback();
                    return new DistrictJoinResultDto
                    {
                        Success = false,
                        IsAutoJoined = false,
                        Message = "Već ste član drugog kvarta"
                    };
                }

              

              
                if (district.CanAutoJoin(citizen.Address))
                {
                    // Automatsko učlanjenje
                    var membership = new DistrictMembership(citizen, district, DateTime.UtcNow);
                    _membershipRepo.Insert(membership);
                    _citizenRepo.UpdateCurrentDistrict(citizenId, districtId);

                    _uow.Commit();

                    return new DistrictJoinResultDto
                    {
                        Success = true,
                        IsAutoJoined = true,
                        Message = "Automatski ste učlanjeni u kvart"
                    };
                }
                else
                {
                    // Kreiranje zahteva
                    var request = new DistrictAccessRequest(citizen, district);
                    _requestRepo.Insert(request);

                    _uow.Commit();

                    return new DistrictJoinResultDto
                    {
                        Success = true,
                        IsAutoJoined = false,
                        Message = "Zahtev je kreiran i čeka odobrenje koordinatora"
                    };
                }
            }
            catch
            {
                _uow.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Vraća sve zahteve građanina
        /// </summary>
        public List<DistrictAccessRequestDto> GetByCitizenId(long citizenId)
        {
            var requests = _requestRepo.GetById(citizenId);
            return _mapper.Map<List<DistrictAccessRequestDto>>(requests);
        }

        /// <summary>
        /// Briše zahtev (samo ako je status Pending)
        /// </summary>
        public void Delete(long requestId, long citizenId)
        {
            var request = _requestRepo.GetById(requestId);

            if (request == null)
                throw new Exception("Zahtev nije pronađen");

            if (request.Citizen.Id != citizenId)
                throw new Exception("Nemate dozvolu da obrišete ovaj zahtev");

            if (!request.CanBeDeleted())
                throw new Exception("Možete obrisati samo zahteve koji su na čekanju");

            _requestRepo.Delete(requestId);
        }

        /// <summary>
        /// Odobrava zahtev (za koordinatora)
        /// </summary>
        public void Approve(long requestId)
        {
            _uow.BeginTransaction();
            try
            {
                var request = _requestRepo.GetById(requestId);
                if (request == null)
                    throw new Exception("Zahtev nije pronađen");

                // Odobri zahtev
                request.Approve();
                _requestRepo.UpdateStatus(requestId, DistrictAccessRequestStatus.Approved);

                // Kreiraj članstvo
                var membership = new DistrictMembership(
                    request.Citizen,
                    request.District,
                    DateTime.UtcNow);
                _membershipRepo.Insert(membership);

                // Ažuriraj građanina
                _citizenRepo.UpdateCurrentDistrict(request.Citizen.Id, request.District.Id);

                _uow.Commit();
            }
            catch
            {
                _uow.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Odbija zahtev (za koordinatora)
        /// </summary>
        public void Reject(long requestId, string reason)
        {
            var request = _requestRepo.GetById(requestId);
            if (request == null)
                throw new Exception("Zahtev nije pronađen");

            request.Reject(reason);
            _requestRepo.UpdateStatus(requestId, DistrictAccessRequestStatus.Rejected, reason);
        }

        public void Dispose()
        {
            _uow.Dispose();
        }
    }
}