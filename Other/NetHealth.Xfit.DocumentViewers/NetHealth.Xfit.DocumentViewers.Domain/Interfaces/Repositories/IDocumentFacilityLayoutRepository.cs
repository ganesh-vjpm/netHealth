using System.Threading.Tasks;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IDocumentFacilityLayoutRepository
    {
        Task<FacilityLayout> GetFooter(int facilityId);
        Task<FacilityLayout> GetHeader(int facilityId);
    }
}
