using System.Linq;
using UserManagement.Application.BaseInfo.Persons.Interfaces;
using UserManagement.Application.DTOs;

namespace UserManagement.Application.BaseInfo.Users
{
    public class GetMyProfile : IGetMyProfile
    {
        private readonly ISearchUsers _searchUsers;
        private readonly ISearchPersons _searchPersons;

        public GetMyProfile(
            ISearchUsers searchUsers,
            ISearchPersons searchPersons)
        {
            _searchUsers = searchUsers;
            _searchPersons = searchPersons;
        }

        public UserProfileDto Get(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            username = username.Trim();

            var user = _searchUsers.Execute(
                new ISearchUsers.Request
                {
                    Username = username
                })
                .FirstOrDefault(u => u.UserName == username);

            if (user == null)
                return null;

            var person = _searchPersons.Respond(
                new ISearchPersons.Request
                {
                    Id = user.PersonId
                })
                .SingleOrDefault();

            return new UserProfileDto
            {
                UserName = user.UserName,
                FullName = person?.FullName,
                Email = person?.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
