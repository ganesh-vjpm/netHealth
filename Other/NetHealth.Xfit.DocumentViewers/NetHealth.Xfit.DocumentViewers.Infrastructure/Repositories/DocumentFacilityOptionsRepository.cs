using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
   public  class DocumentFacilityOptionsRepository:IDocumentFacilityOptionsRepository
    {
        private readonly IDboContext<DocumentDataContext> _documentDataContext;
        public DocumentFacilityOptionsRepository(IDboContext<DocumentDataContext> docDataContext)
        {
            _documentDataContext = docDataContext;
        }

        public async Task<DocumentFacilityOption> GetDocumentFacilityOptions(int facilityId, string docType)
        {
            var spec = new DocumentFacilityOptionSpecification()
            {
                FacilityId = facilityId,
                DocumentType = docType
            };
      
            return await _documentDataContext.GetEntityRepository<DocumentFacilityOption>().Filter(spec).FirstOrDefaultAsync();

        }
    }
}
