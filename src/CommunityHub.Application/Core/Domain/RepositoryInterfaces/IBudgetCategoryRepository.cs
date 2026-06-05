namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IBudgetCategoryRepository
    {
        public List<BudgetCategory> GetAllForDistrict(long districtId);
    }
}
