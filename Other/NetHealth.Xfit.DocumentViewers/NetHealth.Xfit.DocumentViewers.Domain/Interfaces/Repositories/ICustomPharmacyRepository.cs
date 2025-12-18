using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface ICustomPharmacyRepository
    {
        Task<CustomPharmacy> GetCustomPharmacy(int pharmacyId);
    }
}
