using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IAssemblyRepository
    {
        List<Assembly> GetAllByManagerId(long managerId);
        public Assembly Insert(Assembly assembly);
        List<Assembly> GetAllByBuildingId(long buildingId);
        public long Insert(Assembly assembly);
        public Assembly Update(Assembly assembly);

        

    }
}
