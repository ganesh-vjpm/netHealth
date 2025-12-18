using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;


namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class FaciltiySettingsInstanceRepository : IFacilitySettingsInstanceRepository
    {
        private readonly IDboContext<DocumentDataContext> _documentDataContext;
        public FaciltiySettingsInstanceRepository(IDboContext<DocumentDataContext> docDataContext )
        {
            _documentDataContext = docDataContext;
        }

        public async Task<FacilitySettingsInstance> GetSettings(int facilityInstanceId)
        {
            var spec = new FacilitySettingsInstanceSpecification()
            {
                FacilityInstanceId = facilityInstanceId
            };
           
         return await _documentDataContext.GetEntityRepository<FacilitySettingsInstance>().Filter(spec).Include(x => x.Settings).FirstOrDefaultAsync();

        }

        public async Task<FacilitySettingsInstance> GetCurrentSettings(int facilityId)
        {
            var spec = new FacilitySettingsInstanceSpecification()
            {
                FacilityId = facilityId,
                Recactive = 1
            };

            return await _documentDataContext.GetEntityRepository<FacilitySettingsInstance>().Filter(spec).Include(x => x.Settings).FirstOrDefaultAsync();
            
        }
    }
}