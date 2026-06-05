using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IAssemblyRepository
    {
        List<Assembly> GetAll();
        public long Insert(Assembly assembly);
        public Assembly Update(Assembly assembly);

    }
}
