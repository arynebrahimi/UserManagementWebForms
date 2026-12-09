using System.Linq;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.Persistence.BaseInfos.Users
{
    public class SearchUsers : ISearchUsers
    {
        private readonly IDb _db;

        public SearchUsers(IDb db)
        {
            _db = db;
        }

        public IQueryable<User> Execute(ISearchUsers.Request request)
        {
            var users = _db.Query<User>();

            if (request == null)
                return users;

            if (request.Id.HasValue)
                users = users.Where(u => u.Id == request.Id.Value);
            if (!string.IsNullOrWhiteSpace(request.Role))
            {
                users = users.Where(u => u.Role == request.Role);
            }

            string usernameKeyword = request.Username;
            string personKeyword = request.Person?.Keyword;

            if (!string.IsNullOrWhiteSpace(usernameKeyword) ||
                !string.IsNullOrWhiteSpace(personKeyword))
            {
                users = users.Where(u =>
                    (!string.IsNullOrEmpty(usernameKeyword) &&
                     u.UserName.Contains(usernameKeyword)) ||

                    (!string.IsNullOrEmpty(personKeyword) &&
                     (u.Person.FullName.Contains(personKeyword) ||
                      u.Person.Email.Contains(personKeyword))));
            }

            if (request.Person != null &&
                request.Person.Id.HasValue)
            {
                users = users.Where(u =>
                    u.PersonId == request.Person.Id.Value);
            }

            return users;
        }
    }
}
