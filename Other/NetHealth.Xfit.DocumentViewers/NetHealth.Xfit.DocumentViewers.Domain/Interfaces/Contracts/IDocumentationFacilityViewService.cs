using NetHealth.DocumentEntities;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IDocumentationFacilityViewService
    {
        Task<DocumentationFacilityView> GetDocumentationFacilityView(int documentationFacilityViewId);

    }
}
