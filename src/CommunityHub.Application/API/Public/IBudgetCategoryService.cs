using CommunityHub.Application.API.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Public
{
    public interface IBudgetCategoryService
    {
        Dictionary<RegisterDistrictDto, List<BudgetCategoryDto>> GetAllForCoordinator(long coordinatorId);
    }
}
