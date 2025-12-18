using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    //Todo: Cache these
    public class DocumentFacilityLayoutRepository: IDocumentFacilityLayoutRepository
    {
        private readonly IDboContext<DocumentDataContext> _documentDataContext;
        public DocumentFacilityLayoutRepository(IDboContext<DocumentDataContext> docDataContext)
        {
            _documentDataContext = docDataContext;
        }

        public async Task<FacilityLayout> GetFooter(int facilityId)
        {
            var spec = new FacilityFooterSpecification()
            {
                FacilityId = facilityId
            };

            return await _documentDataContext.GetEntityRepository<FacilityFooter>().Filter(spec).FirstOrDefaultAsync();

        }

        public async Task<FacilityLayout> GetHeader(int facilityId)
        {
            var spec = new FacilityHeaderSpecification()
            {
                FacilityId = facilityId
            };

            return await _documentDataContext.GetEntityRepository<FacilityHeader>().Filter(spec).FirstOrDefaultAsync();
        }
    }
}
