using System;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.Application.Extensions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Security;
using UserManagement.Domain.Entities;


namespace UserManagement.Application.BaseInfo.Users
{
    public class AddUser : IAddUser
    {
        private readonly IDb _db;
        private readonly IUsernameExists _usernameExists;

        public AddUser(
            IDb db,
            IUsernameExists usernameExists)
        {
            _db = db;
            _usernameExists = usernameExists;
        }

        public bool Add(RegisterUserDto request, out User user)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.UserName) ||
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Email))
            {
                throw new UserManagementException(
                    "Please fill in all fields.");
            }

            string username = request.UserName.ToSafeTrim();

            if (_usernameExists.Exists(username))
                throw new UserManagementException(
                    "Username already exists.");

            user = new User
            {
                UserName = username,
                Password = PasswordHasher.Hash(request.Password),
                Role = "User",
                CreatedAt = DateTime.UtcNow,
                Person = new Person
                {
                    FullName = request.FullName.ToSafeTrim(),
                    Email = request.Email.ToSafeTrim()
                }
            };

            _db.Add(user);
            _db.SaveChanges();

            return true;
        }
    }
}
