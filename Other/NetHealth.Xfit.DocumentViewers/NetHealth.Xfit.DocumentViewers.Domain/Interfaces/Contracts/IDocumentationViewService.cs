using NetHealth.DocumentEntities;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IDocumentationViewService
    {
        Task<DocumentationViewModel> GetClinicalReport(DocumentationFacilityView view, int visitId, int facilityId, bool showAddendums);
        Task<DocumentationViewModel> GetDocumentationView(DocumentationFacilityView view, int visitId, int facilityId, bool showAddendums);
    }
}
