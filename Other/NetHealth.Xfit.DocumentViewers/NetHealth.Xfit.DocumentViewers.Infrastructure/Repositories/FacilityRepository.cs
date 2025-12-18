using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class FacilityRepository : IFacilityRepository { 

        private readonly IDboContext<DocumentDataContext> _documentDataContext;

        public FacilityRepository(IDboContext<DocumentDataContext> documentDataContext)
        {

            _documentDataContext = documentDataContext;
        }

        public async Task<Facility> GetFacility(int facilityId)
        {
            var spec = new FacilitySpecification()
            { 
                FacilityId = facilityId
            };

          return await _documentDataContext.GetEntityRepository<Facility>().Filter(spec).FirstOrDefaultAsync();
        }
    }
}
