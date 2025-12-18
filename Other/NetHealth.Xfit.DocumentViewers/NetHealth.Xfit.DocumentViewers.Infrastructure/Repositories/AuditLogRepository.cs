using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Entities;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.Repositories
{ 
    public class AuditLoggingRepository : IAuditLoggingRepository
    {
        private readonly AuditLoggingDBContext _context;

        public AuditLoggingRepository(AuditLoggingDBContext context)
        {
            _context = context;
        }

        public async Task Add(AuditLog auditLog)
        {
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();
        }
    }
}