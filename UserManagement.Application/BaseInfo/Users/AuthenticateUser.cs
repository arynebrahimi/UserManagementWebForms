using System;
using System.Linq;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.Application.Extensions;

namespace UserManagement.Application.BaseInfo.Users
{
    public class AuthenticateUser : IAuthenticateUser
    {
        private readonly ISearchUsers _searchUsers;

        public AuthenticateUser(ISearchUsers searchUsers)
        {
            _searchUsers = searchUsers;
        }

        public bool Authenticate(LoginDto request, out string authUsername)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.UserName) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                throw new UserManagementException(
                    "Please enter username and password.");
            }

            string username = request.UserName.ToSafeTrim();

            bool isValid = _searchUsers.Execute(
                new ISearchUsers.Request
                {
                    Username = username
                })
                .Any(u => u.UserName == username &&
                          u.Password == request.Password);

            if (!isValid)
                throw new UserManagementException(
                    "Invalid username or password.");

            authUsername = username;

            return true;
        }
    }
}
