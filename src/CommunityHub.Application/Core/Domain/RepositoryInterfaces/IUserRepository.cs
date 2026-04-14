using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IUserRepository
    {
        long? GetIdByCredentials(string username, string password);
        User? GetById(long userId);
        Role? GetRoleById(long userId);
    }
}
