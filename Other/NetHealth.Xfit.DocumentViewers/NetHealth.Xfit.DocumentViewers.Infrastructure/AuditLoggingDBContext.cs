using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Data.General.Standard.Repository;
using NetHealth.Xfit.DocumentViewers.Domain.Entities;
using NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class AuditLoggingDBContext : DbContext, IDboContext<AuditLoggingDBContext>
    {
        public DbSet<AuditLog> AuditLogs { get; set; }
        public AuditLoggingDBContext(DbContextOptions<AuditLoggingDBContext> options) : base(options)
        {
        }

        public EntityRepository<K> GetEntityRepository<K>() where K : class, new()
        {
            return new EntityRepository<K>(this);
        }

        public Task<int> SaveChangesAsync()
        {
          return base.SaveChangesAsync();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new AuditLogConfiguration());
        }
    }
}
