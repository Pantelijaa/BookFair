using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IAssemblyRepository
    {
        List<Assembly> GetAll();
        List<Assembly> GetAllByBuildingId(long buildingId);
        public long Insert(Assembly assembly);
        public Assembly Update(Assembly assembly);

        

    }
}
