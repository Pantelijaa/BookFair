using CommunityHub.Ui.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Ui.Services
{
    public class CurrentUserSession : ICurrentUserSession
    {
        public long UserId { get; private set; }
        public string FullName { get; private set; }
        public bool IsLoggedIn => UserId != 0;

        public void Login(long userId, string fullName)
        {
            UserId = userId;
            FullName = fullName;
        }

        public void Logout()
        {
            UserId = 0;
            FullName = string.Empty;
        }
    }
}
