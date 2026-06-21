using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IDonationService
    {
        /// <summary>Evidentira donaciju i ažurira budžet kvarta.</summary>
        void Donate(CreateDonationDto dto);

        /// <summary>Vraća stanje budžeta po kategorijama za dati kvart.</summary>
        DistrictBudgetDto GetBudget(long districtId);
        bool AddExpense(DistrictExpenseDto dto);

        /// <summary>Vraća istoriju troškova za dati kvart.</summary>
        List<DistrictExpenseDto> GetExpensesForDistrict(long districtId);
        List<DonationDto> GetDonationsForDistrict(long districtId);
        List<DonationDto> GetDonationsForCategory(long categoryId);
        List<DistrictExpenseDto> GetExpensesForCategory(long categoryId);
        DonationDto? GetLastDonationForCitizen(long citizenId, long districtId);
    }
}