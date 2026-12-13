using UserManagement.Application.DTOs;

namespace UserManagement.Application.BaseInfo.Users
{
    public interface IUpdateMyProfile
    {
        bool Update(
            string username,
            UpdateMyProfileDto request);
    }
}
