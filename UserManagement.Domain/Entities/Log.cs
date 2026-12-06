using System;

namespace UserManagement.Domain.Entities
{
    public class Log : IEntity
    {
        public int Id { get; set; }

        public string Level { get; set; }

        public string Message { get; set; }

        public string ExceptionType { get; set; }

        public string StackTrace { get; set; }

        public string Source { get; set; }

        public string UserName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}