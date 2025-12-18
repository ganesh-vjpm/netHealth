
using NetHealth.Xfit.DocumentViewers.Domain.Entities;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IAuditLoggingRepository
    {
        Task Add(AuditLog auditLog);
    }
}
