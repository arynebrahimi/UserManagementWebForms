using System;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;
using UserManagement.Persistence.Data;

namespace UserManagement.Persistence.Services
{
    public class LogService : ILogService
    {
        public void Write(Log log)
        {
            if (log == null)
                throw new ArgumentNullException(nameof(log));

            log.CreatedAt = DateTime.UtcNow;

            using (var db = new AppDbContext())
            {
                db.Add(log);
                db.SaveChanges();
            }
        }
    }
}