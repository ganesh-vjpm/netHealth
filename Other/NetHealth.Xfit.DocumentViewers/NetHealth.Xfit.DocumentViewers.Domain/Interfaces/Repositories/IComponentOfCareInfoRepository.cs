using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IComponentOfCareInfoRepository
    {
        Task<ComponentOfCareInfo> GetComponentOfCare(int cocId, int facilityId);
    }
}
