using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Attributes;

namespace CommunityHub.Application.Core.UseCases
{
    public class ProblemService : IProblemService
    {
        private readonly IProblemRepository _problemRepository;
        private readonly IBuildingMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        public ProblemService(IProblemRepository problemRepository, IBuildingMembershipRepository membershipRepository, IMapper mapper)
        {
            _problemRepository = problemRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public List<ProblemDto> GetAllByBuildingId(long buildingId)
        {
            List<Problem> problems = _problemRepository.GetAllByBuildingId(buildingId);
            return _mapper.Map<List<ProblemDto>>(problems);
        }

        [Transactional]
        public void MarkAsOptionallyResolved(long problemId)
        {
            Problem? problem = _problemRepository.GetById(problemId);
            if (problem == null)
            {
                throw new InvalidOperationException($"Problem with ID {problemId} not found.");
            }
            problem.OptionallyResolve();
            _problemRepository.Update(problem);
        }

        [Transactional]
        public long ReportProblem(ReportProblemDto dto)
        {
            // Proverimo da stanar zaista ima članstvo u toj zgradi (spec: "za zgradu u kojoj ima članstvo")
            var memberships = _membershipRepository.GetAllByUserId(dto.ReporterUserId);
            bool isMember = memberships.Any(m => m.Building.Id == dto.BuildingId);
            if (!isMember)
                throw new InvalidOperationException("Stanar nema članstvo u navedenoj zgradi.");

            // Parsiramo prioritet iz stringa koji dolazi iz UI-a
            if (!Enum.TryParse<PriorityLevel>(dto.Priority, out var priority))
                throw new ArgumentException($"Nepoznat prioritet: {dto.Priority}");

            // Reporter i Building su thin objekti (samo ID) — repo ih čita po IDu
            var reporter = new User(dto.ReporterUserId, string.Empty, string.Empty);
            var building = new Building(dto.BuildingId, null!);

            // Problem se kreira sa statusom Unresolved i datumom danas 
            var problem = new Problem(reporter, building, dto.Description, priority,
                                      Status.Unresolved, DateOnly.FromDateTime(DateTime.Today));

            return _problemRepository.Insert(problem);
        }
        public List<ProblemDto> GetAllByReporterId(long reporterId)
        {
            List<Problem> problems = _problemRepository.GetAllByReporterId(reporterId);
            return _mapper.Map<List<ProblemDto>>(problems);
        }

        [Transactional]
        public void ConfirmResolved(long problemId, long reporterUserId)
        {
            Problem? problem = _problemRepository.GetById(problemId);
            if (problem == null)
                throw new InvalidOperationException($"Problem sa ID {problemId} nije pronađen.");

            // Samo stanar koji je prijavio problem može potvrditi rešenje
            if (problem.Reporter.Id != reporterUserId)
                throw new InvalidOperationException("Samo stanar koji je prijavio problem može potvrditi rešenje.");

            // Status mora biti OptionallyResolved (menadžer ga je prethodno označio)
            if (problem.Status != Status.OptionallyResolved)
                throw new InvalidOperationException("Problem mora biti u statusu 'Potencijalno rešen' da bi stanar mogao da potvrdi rešenje.");

            // Domenska metoda ConfirmResolution — postavljamo na Resolved
            problem.ConfirmResolution();
            _problemRepository.Update(problem);
        }

    }
}
