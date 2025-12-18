using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IPhysicianRepository
    {
        Task<Physician> GetPhysician(int physicianId);
    }
}
