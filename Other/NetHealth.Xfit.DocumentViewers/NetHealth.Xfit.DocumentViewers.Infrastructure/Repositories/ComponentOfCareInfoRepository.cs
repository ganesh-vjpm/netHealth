using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public  class ComponentOfCareInfoRepository: IComponentOfCareInfoRepository
    {
        private readonly IDboContext<DocumentDataContext> _docDataContext;
        public ComponentOfCareInfoRepository(IDboContext<DocumentDataContext> docDataContext)
        {
            _docDataContext = docDataContext;
        }

        public async Task<ComponentOfCareInfo> GetComponentOfCare(int cocId, int facilityId)
        {
            var cocSpec = new ComponentOfCareInfoSpecification()
            {
                ComponentOfCareId = cocId,
                FacilityId=facilityId
            };

            return await _docDataContext.GetEntityRepository<ComponentOfCareInfo>().Filter(cocSpec).FirstOrDefaultAsync();

        }
    }
}
