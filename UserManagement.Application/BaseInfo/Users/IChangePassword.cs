using UserManagement.Application.DTOs;

namespace UserManagement.Application.BaseInfo.Users
{
    public interface IChangePassword
    {
        bool Change(
            string username,
            ChangePasswordDto request);
    }
}
