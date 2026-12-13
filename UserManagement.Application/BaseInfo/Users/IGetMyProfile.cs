using UserManagement.Application.DTOs;

namespace UserManagement.Application.BaseInfo.Users
{
    public interface IGetMyProfile
    {
        UserProfileDto Get(string username);
    }
}