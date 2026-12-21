using System;
using System.Linq;
using UserManagement.Application.DTOs;
using UserManagement.Application.Security;
using UserManagement.Application.Exceptions;
using UserManagement.Application.Extensions;
using UserManagement.Application.Interfaces;
using FluentValidation;

namespace UserManagement.Application.BaseInfo.Users
{
    public class AuthenticateUser : IAuthenticateUser
    {
        private readonly IValidator<LoginDto> _validator;
        private const string HashPrefix = "PBKDF2-SHA256$";

        private readonly ISearchUsers _searchUsers;
        private readonly IDb _db;

        public AuthenticateUser(
            ISearchUsers searchUsers,
            IDb db,
            IValidator<LoginDto> validator)
        {
            _searchUsers = searchUsers;
            _db = db;
            _validator = validator;
        }

        public bool Authenticate(
            LoginDto request,
            out string authUsername)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var result = _validator.Validate(request);
            if (!result.IsValid)
            {
                throw new UserManagementException(
                    result.Errors.First().ErrorMessage);
            }

            string username = request.UserName.ToSafeTrim();

            var user = _searchUsers.Execute(
                new ISearchUsers.Request
                {
                    Username = username
                })
                .FirstOrDefault(u => u.UserName == username);

            if (user == null)
                throw new UserManagementException(
                    "Invalid username or password.");

            bool isHashed = user.Password != null &&
                user.Password.StartsWith(
                    HashPrefix, StringComparison.Ordinal);

            bool isValid;

            if (isHashed)
            {
                isValid = PasswordHasher.Verify(
                    request.Password,
                    user.Password);
            }
            else
            {
                isValid = user.Password == request.Password;

                if (isValid)
                {
                    user.Password = PasswordHasher.Hash(
                        request.Password);

                    _db.Update(user);
                    _db.SaveChanges();
                }
            }

            if (!isValid)
                throw new UserManagementException(
                    "Invalid username or password.");

            authUsername = username;

            return true;
        }
    }
}