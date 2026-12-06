using UserManagement.Domain.Entities;

namespace UserManagement.Application.Interfaces
{
    public interface ILogService
    {
        void Write(Log log);
    }
}