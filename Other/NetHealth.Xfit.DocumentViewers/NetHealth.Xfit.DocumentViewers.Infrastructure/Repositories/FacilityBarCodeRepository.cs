using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class FacilityBarCodeRepository: IFacilityBarCodeRepository
    {
        private readonly IDboContext<DocumentDataContext> _documentDataContext;

        public FacilityBarCodeRepository(IDboContext<DocumentDataContext> documentDataContext)
        {
            _documentDataContext = documentDataContext;
        }

        public async Task<FacilityBarCode> GetBarCode(int facilityId)
        {
            var spec = new FacilityBarCodeSpecification()
            {
               FacilityId= facilityId
            };

            return await _documentDataContext.GetEntityRepository<FacilityBarCode>().Filter(spec).FirstOrDefaultAsync();

        }

    }
}
