using System;

namespace UserManagement.Application.Exceptions
{
    public class UserManagementException : Exception
    {
        public UserManagementException(string message)
            : base(message)
        {
        }
    }
}