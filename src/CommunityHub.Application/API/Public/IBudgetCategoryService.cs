using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IBudgetCategoryService
    {
        Dictionary<RegisterDistrictDto, List<BudgetCategoryDto>> GetAllForCoordinator(long coordinatorId);
        decimal GetTotalBudgetForCoordinator(long coordinatorId);

        /// <summary>Vraća kategorije budžeta za dati kvart (za padajuću listu pri donaciji).</summary>
        List<BudgetCategoryDto> GetCategoriesForDistrict(long districtId);
    }
}
