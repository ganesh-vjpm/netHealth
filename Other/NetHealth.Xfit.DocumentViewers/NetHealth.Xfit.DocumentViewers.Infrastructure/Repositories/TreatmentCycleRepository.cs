using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class TreatmentCycleRepository: ITreatmentCycleRepository
    {
        private readonly IDboContext<DocumentDataContext> _documentDataContext;

        public TreatmentCycleRepository(IDboContext<DocumentDataContext> documentDataContext)
        {
            _documentDataContext = documentDataContext;
        }

        public async Task<TreatmentCycle> GetTreatmentCycle(int treatmentCycleId)
        {
            var spec = new TreatmentCycleSpecification()
            {
                TreatmentCycleId = treatmentCycleId
            };

            return await _documentDataContext.GetEntityRepository<TreatmentCycle>().Filter(spec).FirstOrDefaultAsync();

        }
    }
}
