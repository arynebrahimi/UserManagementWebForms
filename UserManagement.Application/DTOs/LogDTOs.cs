using System;

namespace UserManagement.Application.DTOs
{
    public class LogDto
    {
        public int Id { get; set; }

        public string Level { get; set; }

        public string Message { get; set; }

        public string ExceptionType { get; set; }

        public string Source { get; set; }

        public string UserName { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    public class LogSearchDto
    {
        public string Keyword { get; set; }

        public string Level { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }
    }
}