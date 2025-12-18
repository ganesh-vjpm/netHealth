using NetHealth.DocumentEntities;
using System.Threading.Tasks;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IDocumentFacilityOptionsRepository
    {
        Task<DocumentFacilityOption> GetDocumentFacilityOptions(int facilityId, string docType);
    }
}
