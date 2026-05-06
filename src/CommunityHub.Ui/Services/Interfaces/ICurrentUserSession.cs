using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Ui.Services.Interfaces
{
    public interface ICurrentUserSession
    {
        long UserId { get; }
        string FullName { get; }
        bool IsLoggedIn { get; }

        void Login(long userId, string fullName);
        void Logout();

    }
}
