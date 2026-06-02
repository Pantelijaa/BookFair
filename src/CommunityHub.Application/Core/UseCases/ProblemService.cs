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
        private readonly IMapper _mapper;
        public ProblemService(IProblemRepository problemRepository, IMapper mapper)
        {
            _problemRepository = problemRepository;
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
    }
}
