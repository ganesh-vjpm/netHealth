using NetHealth.DocumentEntities;
using System.Threading.Tasks;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IDocumentEntityService
    {
        Task<BaseDocument> GetDocument(int documentId, string docTypeString, int facilityId);
    }
}
