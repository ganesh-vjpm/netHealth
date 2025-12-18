using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain.Interfaces
{
    public interface IVisitService
    {
        Task<VisitModel> GetVisit(int? visitId, int? patientId=null);
        Task<PersonModel> GetPhysician(int? physicianId);
    }
}
