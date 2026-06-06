using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class DistrictExpenseProfile : Profile
    {
        public DistrictExpenseProfile() {
            CreateMap<DistrictExpenseDto, DistrictExpense>()
                .ConstructUsing(dto => new DistrictExpense(
                    id: dto.Id,
                    amount: dto.Amount,
                    category: new BudgetCategory(dto.CategoryId,null!, dto.CategoryName, 0, 0),
                    description: dto.Description,
                    recordedAt: dto.RecordedAt
                ));
        }
    }
}
