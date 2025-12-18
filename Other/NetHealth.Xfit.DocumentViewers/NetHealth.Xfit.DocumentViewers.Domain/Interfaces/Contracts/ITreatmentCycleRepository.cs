using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface ITreatmentCycleRepository
    {
        Task<TreatmentCycle> GetTreatmentCycle(int treatmentCycleId);
    }
}
