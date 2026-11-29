using UserManagement.Application.DTOs;

namespace UserManagement.Application.BaseInfo.Users
{
    public interface IAuthenticateUser
    {
        bool Authenticate(LoginDto request, out string authUsername);
    }
}