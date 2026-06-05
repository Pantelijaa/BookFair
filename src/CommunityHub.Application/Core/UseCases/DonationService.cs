using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Mappers;

namespace CommunityHub.Application.Core.UseCases
{
    public class DonationService : IDonationService
    {
        private readonly IDonationRepository _donationRepo;
        private readonly IDistrictExpenseRepository _expenseRepo;
        private readonly IDistrictRepository _districtRepo;
        private readonly IMapper _mapper;

        public DonationService(
            IDonationRepository donationRepo,
            IDistrictExpenseRepository expenseRepo,
            IDistrictRepository districtRepo,
            IMapper mapper)
        {
            _donationRepo = donationRepo;
            _expenseRepo = expenseRepo;
            _districtRepo = districtRepo;
            _mapper = mapper;
        }

        [Transactional]
        public void Donate(CreateDonationDto dto)
        {
            var donation = new Donation(dto.CitizenId, dto.Amount, new BudgetCategory(dto.CategoryId, null, null, 0, 0));// ovde ti bitno da samo imas category id sve ostalo ne mora da popunis
            _donationRepo.Insert(donation);

            // Ažuriraj ukupni budžet kvarta
            _districtRepo.UpdateBudget(dto.DistrictId, dto.Amount);
        }

        public DistrictBudgetDto GetBudget(long districtId)
        {
            var donations = _donationRepo.GetByDistrictId(districtId);
            var expenses = _expenseRepo.GetByDistrictId(districtId);

            var budgetDto = new DistrictBudgetDto
            {
                TotalBudget = donations.Sum(d => d.Amount)
            };
            /*
            // Grupiši po kategorijama
            var allCategories = Enum.GetValues<DonationCategory>();// ovde nzm sta radis tkd snadji se
            foreach (var category in allCategories)
            {
                var donated = donations.Where(d => d.Category == category).Sum(d => d.Amount);
                var spent = expenses.Where(e => e.Category == category).Sum(e => e.Amount);

                budgetDto.CategoryBudgets.Add(new CategoryBudgetDto
                {
                    Category = category,
                    CategoryDisplay = DonationProfile.GetCategoryDisplay(category),
                    TotalDonated = donated,
                    TotalSpent = spent
                });
            }*/

            return budgetDto;
        }

        public List<DistrictExpenseDto> GetExpenseHistory(long districtId)
        {
            var expenses = _expenseRepo.GetByDistrictId(districtId);
            return _mapper.Map<List<DistrictExpenseDto>>(expenses);
        }
    }
}