using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IClinicianRepository
    {
        Task<Clinician> GetClinician(int? clinicianId);
	}
}
