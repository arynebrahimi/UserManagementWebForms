using UserManagement.Application.DTOs;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.BaseInfo.Users
{
    public interface IAddUser
    {
        void Add(RegisterUserDto request, out User user);
    }
}
