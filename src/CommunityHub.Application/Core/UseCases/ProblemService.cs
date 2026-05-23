using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;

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
    }
}
