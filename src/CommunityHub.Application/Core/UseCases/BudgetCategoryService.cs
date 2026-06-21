using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class BudgetCategoryService : IBudgetCategoryService
    {
        private readonly IBudgetCategoryRepository _budgetCategoryRepository;
        private readonly IDistrictRepository _districtRepository;
        private readonly IMapper _mapper;

        public BudgetCategoryService(
            IBudgetCategoryRepository budgetCategoryRepository,
            IDistrictRepository districtRepository,
            IMapper mapper)
        {
            _budgetCategoryRepository = budgetCategoryRepository;
            _districtRepository = districtRepository;
            _mapper = mapper;
        }

        public Dictionary<RegisterDistrictDto, List<BudgetCategoryDto>> GetAllForCoordinator(long coordinatorId)
        {
            var districts = _mapper.Map<List<RegisterDistrictDto>>(_districtRepository.GetAllByCoordinatorId(coordinatorId));
            var budgetCategories = new Dictionary<RegisterDistrictDto, List<BudgetCategoryDto>>();
            foreach (var district in districts)
            {
                var categoriesForDistrict = _budgetCategoryRepository.GetAllForDistrict(district.Id);
                budgetCategories[district] = _mapper.Map<List<BudgetCategoryDto>>(categoriesForDistrict);
            }
            return budgetCategories;
        }

        public List<BudgetCategoryDto> GetCategoriesForDistrict(long districtId)
        {
            var categories = _budgetCategoryRepository.GetAllForDistrict(districtId);
            return _mapper.Map<List<BudgetCategoryDto>>(categories);
        }
        public decimal GetTotalBudgetForCoordinator(long coordinatorId)
        {
            var districts = _districtRepository.GetAllByCoordinatorId(coordinatorId);
            decimal totalBudgeted = 0;
            foreach (var district in districts)
            {
                var categories = _budgetCategoryRepository.GetAllForDistrict(district.Id);
                totalBudgeted += categories.Sum(c => c.AmountCollected);
            }
            return totalBudgeted;
        }
    }
}
