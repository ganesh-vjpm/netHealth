using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class DocumentationFacilityViewRepository : IDocumentationFacilityViewRepository
    {
        private readonly IDboContext<DocumentDataContext> _docDataContext;
        public DocumentationFacilityViewRepository(IDboContext<DocumentDataContext> docDataContext)
        {
            _docDataContext = docDataContext;
        }

        public async Task<DocumentationFacilityView> GetDocumentationFacilityView(int documentationFacilityViewId)
        {
            var docViewSpec = new DocumentationFacilityViewSpecification()
            {
                DocumentationFacilityViewId = documentationFacilityViewId
            };

            return await _docDataContext.GetEntityRepository<DocumentationFacilityView>().Filter(docViewSpec)
                    .Include(x => x.DocumentationFacilityViewControls)
                .ThenInclude(y => y.DocumentationViewControl)
                .ThenInclude(z => z.DocumentationFacilityViewControls)
                .FirstOrDefaultAsync();

        }

    }
}
