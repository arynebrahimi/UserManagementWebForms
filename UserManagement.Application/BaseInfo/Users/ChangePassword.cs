using System;
using System.Linq;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Security;

namespace UserManagement.Application.BaseInfo.Users
{
    public class ChangePassword : IChangePassword
    {
        private readonly IDb _db;
        private readonly ISearchUsers _searchUsers;

        public ChangePassword(
            IDb db,
            ISearchUsers searchUsers)
        {
            _db = db;
            _searchUsers = searchUsers;
        }

        public bool Change(
            string username,
            ChangePasswordDto request)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new UserManagementException(
                    "User is not authenticated.");

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.CurrentPassword) ||
                string.IsNullOrWhiteSpace(request.NewPassword) ||
                string.IsNullOrWhiteSpace(request.ConfirmNewPassword))
            {
                throw new UserManagementException(
                    "Please fill in all password fields.");
            }

            if (request.NewPassword != request.ConfirmNewPassword)
                throw new UserManagementException(
                    "New password and confirmation do not match.");

            if (request.CurrentPassword == request.NewPassword)
                throw new UserManagementException(
                    "New password must be different from current password.");

            username = username.Trim();

            var user = _searchUsers.Execute(
                new ISearchUsers.Request
                {
                    Username = username
                })
                .SingleOrDefault(u => u.UserName == username);

            if (user == null)
                throw new UserManagementException(
                    "User not found.");

            bool isCurrentPasswordValid =
                PasswordHasher.Verify(
                    request.CurrentPassword,
                    user.Password);

            if (!isCurrentPasswordValid)
                throw new UserManagementException(
                    "Current password is incorrect.");

            user.Password = PasswordHasher.Hash(
                request.NewPassword);

            _db.Update(user);
            _db.SaveChanges();

            return true;
        }
    }
}
