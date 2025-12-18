using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class VisitRepository : IVisitRepository
    {
        private readonly IDboContext<DocumentDataContext> _docDataContext;

        public VisitRepository(IDboContext<DocumentDataContext> docDataContext)
        {
             _docDataContext = docDataContext;
        }

        public async Task<Visit> GetVisit(int visitId, int? patientId)
        {
            var spec = new VisitSpecification()
            {
                VisitId = visitId,
                PatientId = patientId
            };
                       
            return await _docDataContext.GetEntityRepository<Visit>().Filter(spec).FirstOrDefaultAsync();        

        }
       
    }
}
