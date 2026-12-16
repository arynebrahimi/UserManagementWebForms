using System.Data.Entity;
using System.Linq;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.Persistence.Data
{
    public class AppDbContext : DbContext, IDb
    {
        static AppDbContext()
        {
            Database.SetInitializer<AppDbContext>(null);
        }

        public AppDbContext() : base("DefaultConnection")
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Person> Persons { get; set; }

        public DbSet<Log> Logs { get; set; }
        protected override void OnModelCreating(
         DbModelBuilder modelBuilder)
        {
            var log = modelBuilder.Entity<Log>();

            log.ToTable("Logs");

            log.Property(x => x.Level)
                .IsRequired()
                .HasMaxLength(20);

            log.Property(x => x.Message)
                .IsRequired()
                .HasMaxLength(2000);

            log.Property(x => x.Source)
                .HasMaxLength(300);

            log.Property(x => x.ExceptionType)
                .HasMaxLength(300);

            log.Property(x => x.UserName)
                .HasMaxLength(256);
            log.Property(x => x.FallbackId)
                .IsOptional();
            log.Property(x => x.LoggingExceptionType)
                .IsOptional()
                .HasMaxLength(300);

            log.Property(x => x.LoggingExceptionMessage)
                .IsOptional();

            log.Property(x => x.LoggingStackTrace)
                .IsOptional();

            base.OnModelCreating(modelBuilder);
        }

        public IQueryable<T> Query<T>() where T : class
        {
            return Set<T>().AsNoTracking();
        }

        public void Add<T>(T entity) where T : class
        {
            Set<T>().Add(entity);
        }

        public void Update<T>(T entity) where T : class
        {
            Entry(entity).State = EntityState.Modified;
        }

        public void Delete<T>(T entity) where T : class
        {
            Set<T>().Remove(entity);
        }

        public bool DeleteById<T>(int id) where T : class
        {
            var entity = Set<T>().Find(id);

            if (entity == null)
                return false;

            Set<T>().Remove(entity);

            return true;
        }

        public override int SaveChanges()
        {
            return base.SaveChanges();
        }
    }
}