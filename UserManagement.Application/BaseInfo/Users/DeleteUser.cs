using System;
using System.Linq;
using UserManagement.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.BaseInfo.Users
{
    public class DeleteUser : IDeleteUser
    {
        private readonly IDb _db;
        private readonly ISearchUsers _searchUsers;

        public DeleteUser(
            IDb db,
            ISearchUsers searchUsers)
        {
            _db = db;
            _searchUsers = searchUsers;
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new UserManagementException(
                    "Invalid user ID.");

            var user = _searchUsers.Execute(
                new ISearchUsers.Request { Id = id })
                .SingleOrDefault();

            if (user == null)
                throw new UserManagementException(
                    "User not found.");

            bool userDeleted = _db.DeleteById<User>(id);

            if (!userDeleted)
                throw new UserManagementException(
                    "User not found.");

            bool personDeleted =
                _db.DeleteById<Person>(user.PersonId);

            if (!personDeleted)
                throw new InvalidOperationException(
                    "The person record associated with this user was not found.");

            _db.SaveChanges();
        }
    }
}