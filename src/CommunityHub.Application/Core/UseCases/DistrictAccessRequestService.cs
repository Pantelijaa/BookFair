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

        public List<DistrictAccessRequestDto> GetAll(long coordinatorId)
        {
            var requests = _requestRepo.GetByCoordinatorId(coordinatorId);
            return _mapper.Map<List<DistrictAccessRequestDto>>(requests);
        }

       
        /// <summary>
        /// Vraća sve zahteve građanina
        /// </summary>
        public List<DistrictAccessRequestDto> GetByCitizenId(long citizenId)
        {
            var request = _requestRepo.GetById(citizenId);
            if (request == null)
                return new List<DistrictAccessRequestDto>();
            
            return new List<DistrictAccessRequestDto> 
            { 
                _mapper.Map<DistrictAccessRequestDto>(request) 
            };
        }

        /// <summary>
        /// Kreira zahtev za pristup kvartu ili automatski učlanjuje građanina
        /// </summary>
        public DistrictJoinResultDto SubmitJoinRequest(long citizenId, long districtId)
        {
            _uow.BeginTransaction();
            try
            {
                var citizen = _citizenRepo.GetByIdWithAddress(citizenId);
                var district = _districtRepo.GetByIdWithStreets(districtId);

                var validationResult = ValidateJoinRequest(citizen, district, citizenId);
                if (!validationResult.Success)
                {
                    _uow.Rollback();
                    return validationResult;
                }

                var hasPendingRequest = CheckPendingRequest(citizenId, districtId);
                if (hasPendingRequest)
                {
                    _uow.Rollback();
                    return CreateFailureResult("Već ste podneli zahtev za pristup ovom kvartu. Molimo sačekajte odluku koordinatora.");
                }

                var result = ProcessJoinRequest(citizen!, district!, citizenId, districtId);
                _uow.Commit();
                return result;
            }
            catch (Exception ex)
            {
                _uow.Rollback();
                return HandleJoinException(ex);
            }
        }

        // ============================================================================
        // HELPER METODI - smanjuju MELOC i CYCLO
        // ============================================================================

        private DistrictJoinResultDto ValidateJoinRequest(Citizen? citizen, District? district, long citizenId)
        {
            if (citizen == null)
                return CreateFailureResult("Građanin nije pronađen");

            if (district == null)
                return CreateFailureResult("Kvart nije pronađen");

            if (citizen.IsMemberOfAnyDistrict())
                return CreateFailureResult("Već ste član drugog kvarta");

            return CreateSuccessResult(true, "Validation passed");
        }

        private bool CheckPendingRequest(long citizenId, long districtId)
        {
            var existingRequests = _requestRepo.GetByCitizenId(citizenId);
            return existingRequests.Any(r =>
                r.District.Id == districtId &&
                r.Status == DistrictAccessRequestStatus.Pending);
        }

        private DistrictJoinResultDto ProcessJoinRequest(Citizen citizen, District district, long citizenId, long districtId)
        {
            if (district.CanAutoJoin(citizen.Address))
                return ProcessAutoJoin(citizen, district, citizenId, districtId);
            else
                return ProcessManualRequest(citizen, district);
        }

        private DistrictJoinResultDto ProcessAutoJoin(Citizen citizen, District district, long citizenId, long districtId)
        {
            var membership = new DistrictMembership(citizen, district, DateTime.UtcNow);
            _membershipRepo.Insert(membership);
            _citizenRepo.UpdateCurrentDistrict(citizenId, districtId);

            return CreateSuccessResult(
                isAutoJoined: true,
                message: "Automatski ste učlanjeni u kvart jer se vaša adresa nalazi u spisku ulica ovog kvarta"
            );
        }

        private DistrictJoinResultDto ProcessManualRequest(Citizen citizen, District district)
        {
            var request = new DistrictAccessRequest(citizen, district);
            _requestRepo.Insert(request);

            return CreateSuccessResult(
                isAutoJoined: false,
                message: "Zahtev je kreiran i čeka odobrenje koordinatora"
            );
        }

        private DistrictJoinResultDto CreateSuccessResult(bool isAutoJoined, string message)
        {
            return new DistrictJoinResultDto
            {
                Success = true,
                IsAutoJoined = isAutoJoined,
                Message = message
            };
        }

        private DistrictJoinResultDto CreateFailureResult(string message)
        {
            return new DistrictJoinResultDto
            {
                Success = false,
                IsAutoJoined = false,
                Message = message
            };
        }

        private DistrictJoinResultDto HandleJoinException(Exception ex)
        {
            if (ex.Message.Contains("unique_citizen_district_request") ||
                ex.Message.Contains("duplicate key"))
            {
                return CreateFailureResult("Već ste podneli zahtev za pristup ovom kvartu");
            }
            throw ex;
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