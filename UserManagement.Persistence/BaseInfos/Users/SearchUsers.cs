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

            if (!string.IsNullOrWhiteSpace(request.Username))
            {
                string keyword = request.Username.Trim();

                users = users.Where(u =>
                    u.UserName.Contains(keyword) ||
                    u.Person.FullName.Contains(keyword) ||
                    u.Person.Email.Contains(keyword));
            }

            return users;
        }
    }
}
