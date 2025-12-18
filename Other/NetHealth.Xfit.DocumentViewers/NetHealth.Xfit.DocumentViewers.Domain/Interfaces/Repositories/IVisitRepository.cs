
using System.Threading.Tasks;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IVisitRepository
    {
        Task<Visit> GetVisit(int visitId, int? patientId); 
    }
}
