namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDistrictExpenseRepository
    {
        long Insert(DistrictExpense expense);
        List<DistrictExpense> GetByDistrictId(long districtId);
        List<DistrictExpense> GetByDistrictAndCategory(long districtId, long categoryId);
        List<DistrictExpense> GetByCategoryId(long categoryId);
    }
}