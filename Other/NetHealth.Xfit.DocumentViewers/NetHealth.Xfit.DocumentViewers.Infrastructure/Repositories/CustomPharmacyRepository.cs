using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class CustomPharmacyRepository : ICustomPharmacyRepository
    {
        private readonly IDboContext<DocumentDataContext> _docDataContext;
        public CustomPharmacyRepository(IDboContext<DocumentDataContext> docDataContext)
        {
            _docDataContext = docDataContext;
        }

        public async Task<CustomPharmacy> GetCustomPharmacy(int pharmacyId)
        {
            var spec = new CustomPharmacySpecification()
            {
                CustomPharmacyID = pharmacyId
            };

           return await _docDataContext.GetEntityRepository<CustomPharmacy>().Filter(spec).FirstOrDefaultAsync();
        }     
    }
}