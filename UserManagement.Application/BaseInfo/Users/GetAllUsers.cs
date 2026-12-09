using System.Collections.Generic;
using System.Linq;
using UserManagement.Application.BaseInfo.Persons.Interfaces;
using UserManagement.Application.DTOs;

namespace UserManagement.Application.BaseInfo.Users
{
    public class GetAllUsers : IGetAllUsers
    {
        private readonly ISearchUsers _searchUsers;

        public GetAllUsers(ISearchUsers searchUsers)
        {
            _searchUsers = searchUsers;
        }

        private ISearchUsers.Request CreateSearchRequest(
            UserSearchDto request)
        {
            var searchRequest = new ISearchUsers.Request();

            if (request != null &&
                !string.IsNullOrWhiteSpace(request.Keyword))
            {
                string keyword = request.Keyword.Trim();

                searchRequest.Username = keyword;

                searchRequest.Person = new ISearchPersons.Request
                {
                    Keyword = keyword
                };
            }
            searchRequest.Role = request?.Role;

            return searchRequest;
        }

        public int GetCount(UserSearchDto request = null)
        {
            return _searchUsers.Execute(
                CreateSearchRequest(request)).Count();
        }

        public List<UserDto> GetAll(UserSearchDto request = null)
        {
            int pageNumber = request == null || request.PageNumber < 1
                ? 1
                : request.PageNumber;

            int pageSize = request == null || request.PageSize < 1
                ? 10
                : request.PageSize;

            return _searchUsers.Execute(CreateSearchRequest(request))
                .OrderBy(u => u.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    Role = u.Role,
                    CreatedAt = u.CreatedAt,
                    Person = new PersonDto
                    {
                        FullName = u.Person.FullName,
                        Email = u.Person.Email
                    }
                })
                .ToList();
        }
    }
}