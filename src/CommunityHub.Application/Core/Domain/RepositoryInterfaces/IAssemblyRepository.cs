using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IAssemblyRepository
    {
        Assembly? GetById(long id);
        List<Assembly> GetAllByManagerId(long managerId);
        List<Assembly> GetAll();
        Assembly Insert(Assembly assembly);
        List<Assembly> GetAllByBuildingId(long buildingId);
        Assembly Update(Assembly assembly);

    }
}
