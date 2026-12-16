using System;
using System.Linq;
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

            if (!log.FallbackId.HasValue)
                log.FallbackId = Guid.NewGuid();

            if (log.CreatedAt == DateTime.MinValue)
                log.CreatedAt = DateTime.UtcNow;

            using (var db = new AppDbContext())
            {
                bool exists = db.Logs.Any(
                    x => x.FallbackId == log.FallbackId);

                if (exists)
                    return;

                db.Logs.Add(log);

                db.SaveChanges();
            }
        }
    }
}
