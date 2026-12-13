using System;
using System.Linq;
using UserManagement.Application.BaseInfo.Persons.Interfaces;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.Application.Extensions;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.BaseInfo.Users
{
    public class UpdateMyProfile : IUpdateMyProfile
    {
        private readonly IDb _db;
        private readonly ISearchUsers _searchUsers;
        private readonly ISearchPersons _searchPersons;

        public UpdateMyProfile(
            IDb db,
            ISearchUsers searchUsers,
            ISearchPersons searchPersons)
        {
            _db = db;
            _searchUsers = searchUsers;
            _searchPersons = searchPersons;
        }

        public bool Update(
            string username,
            UpdateMyProfileDto request)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new UserManagementException(
                    "User is not authenticated.");

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Email))
            {
                throw new UserManagementException(
                    "Please fill in all fields.");
            }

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

            var person = _searchPersons.Respond(
                new ISearchPersons.Request
                {
                    Id = user.PersonId
                })
                .SingleOrDefault();

            if (person == null)
                throw new UserManagementException(
                    "Person not found.");

            person.FullName = request.FullName.ToSafeTrim();
            person.Email = request.Email.ToSafeTrim();

            _db.Update(person);
            _db.SaveChanges();

            return true;
        }
    }
}
