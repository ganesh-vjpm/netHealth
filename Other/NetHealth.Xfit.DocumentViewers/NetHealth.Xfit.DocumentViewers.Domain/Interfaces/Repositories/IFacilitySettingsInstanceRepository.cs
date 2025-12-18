using NetHealth.DocumentEntities;
using System.Threading.Tasks;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IFacilitySettingsInstanceRepository
    {
        Task<FacilitySettingsInstance> GetSettings(int facilityInstanceId);
        Task<FacilitySettingsInstance> GetCurrentSettings(int facilityId);
    }
}
