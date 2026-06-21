using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class DonationService : IDonationService
    {
        private readonly IDonationRepository _donationRepo;
        private readonly IDistrictExpenseRepository _expenseRepo;
        private readonly IDistrictRepository _districtRepo;
        private readonly IBudgetCategoryRepository _budgetCategoryRepo;
        private readonly IMapper _mapper;

        public DonationService(
            IDonationRepository donationRepo,
            IDistrictExpenseRepository expenseRepo,
            IDistrictRepository districtRepo,
            IBudgetCategoryRepository budgetCategoryRepo,
            IMapper mapper)
        {
            _donationRepo = donationRepo;
            _expenseRepo = expenseRepo;
            _districtRepo = districtRepo;
            _budgetCategoryRepo = budgetCategoryRepo;
            _mapper = mapper;
        }

        [Transactional]
        public void Donate(CreateDonationDto dto)
        {
            var donation = new Donation(dto.CitizenId, dto.Amount, new BudgetCategory(dto.CategoryId, null, null, 0, 0));
            _donationRepo.Insert(donation);

            // Ažuriraj ukupni budžet kvarta
            _districtRepo.UpdateBudget(dto.DistrictId, dto.Amount);
        }

        public DistrictBudgetDto GetBudget(long districtId)
        {
            // Učitaj kategorije iz baze (sa izračunatim iznosima po kategoriji)
            var categories = _budgetCategoryRepo.GetAllForDistrict(districtId);

            var budgetDto = new DistrictBudgetDto
            {
                TotalBudget = categories.Sum(c => c.AmountCollected)
            };

            // Grupiši po kategorijama iz district_category tabele
            foreach (var category in categories)
            {
                budgetDto.CategoryBudgets.Add(new CategoryBudgetDto
                {
                    CategoryId = category.Id,
                    CategoryName = category.Name,
                    TotalDonated = category.AmountCollected,
                    TotalSpent = category.AmountSpent
                });
            }

            return budgetDto;
        }
        [Transactional]
        public bool AddExpense(DistrictExpenseDto dto)
        {
            dto.RecordedAt = DateTime.UtcNow;
            var expense = _mapper.Map<DistrictExpense>(dto);
            var category = _budgetCategoryRepo.GetById(dto.CategoryId);
            bool canAdd = expense.CanAdd(category);
            if (canAdd)
            {
                long expenseId = _expenseRepo.Insert(expense);
            }
            return canAdd;
        }
        public List<DistrictExpenseDto> GetExpensesForDistrict(long districtId)
        {
            var expenses = _expenseRepo.GetByDistrictId(districtId);
            return _mapper.Map<List<DistrictExpenseDto>>(expenses);
        }
        public List<DonationDto> GetDonationsForDistrict(long districtId)
        {
            var donations = _donationRepo.GetByDistrictId(districtId);
            return _mapper.Map<List<DonationDto>>(donations);
        }
        public List<DonationDto> GetDonationsForCategory(long categoryId)
        {
            var donations = _donationRepo.GetByCategoryId(categoryId);
            return _mapper.Map<List<DonationDto>>(donations);
        }
        public List<DistrictExpenseDto> GetExpensesForCategory(long categoryId)
        {
            var expenses = _expenseRepo.GetByCategoryId(categoryId);
            return _mapper.Map<List<DistrictExpenseDto>>(expenses);
        }
        public DonationDto? GetLastDonationForCitizen(long citizenId, long districtId)
        {
            var donation = _donationRepo.GetLastByCitizenAndDistrict(citizenId, districtId);
            return donation == null ? null : _mapper.Map<DonationDto>(donation);
        }
    }
}