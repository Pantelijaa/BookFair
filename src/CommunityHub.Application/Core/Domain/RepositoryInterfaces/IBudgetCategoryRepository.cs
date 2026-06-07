namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IBudgetCategoryRepository
    {
        public BudgetCategory? GetById(long id);
        public List<BudgetCategory> GetAllForDistrict(long districtId);
    }
}
