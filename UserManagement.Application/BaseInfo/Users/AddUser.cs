using FluentValidation;
using System;
using System.Linq;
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
        private readonly IValidator<RegisterUserDto> _validator;

        public AddUser(
            IDb db,
            IUsernameExists usernameExists,
            IValidator<RegisterUserDto> validator)
        {
            _db = db;
            _usernameExists = usernameExists;
            _validator = validator;
        }

        public void Add(RegisterUserDto request, out User user)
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
        }
    }
}