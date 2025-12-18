using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IClinicianService
	{
        Task<string> GetClinicianFormalName(int? value);
    }
}
