using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class DocumentationFacilityViewService : IDocumentationFacilityViewService
    {
        private readonly IDocumentationFacilityViewRepository _documentationFacilityViewRepository;
        public DocumentationFacilityViewService(IDocumentationFacilityViewRepository documentationFacilityViewRepository)
        {
            _documentationFacilityViewRepository = documentationFacilityViewRepository;
        }
        public async Task<DocumentationFacilityView> GetDocumentationFacilityView(int documentationFacilityViewId)
        {
            return await _documentationFacilityViewRepository.GetDocumentationFacilityView(documentationFacilityViewId);
        }
    }
}
