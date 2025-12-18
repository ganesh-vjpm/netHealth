using NetHealth.DocumentEntities;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IDocumentationFacilityViewRepository
    {
        Task<DocumentationFacilityView> GetDocumentationFacilityView(int documentationFacilityViewId);
    }
}
