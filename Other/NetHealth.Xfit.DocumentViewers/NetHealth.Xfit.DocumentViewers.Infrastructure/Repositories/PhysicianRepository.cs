using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class PhysicianRepository : IPhysicianRepository
    {
        private readonly IDboContext<DocumentDataContext> _documentDataContext;

        public PhysicianRepository(IDboContext<DocumentDataContext> documentDataContext)
        {
            _documentDataContext = documentDataContext;
        }

        public async Task<Physician> GetPhysician(int physicianId)
        {
            var spec = new PhysicianSpecification()
            {
                PhysicianId = physicianId
            };

            return await _documentDataContext.GetEntityRepository<Physician>().Filter(spec).FirstOrDefaultAsync();
        }
    }
}
