using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class ClinicianRepository : IClinicianRepository
    {
        private readonly IDboContext<DocumentDataContext> _documentDataContext;

        public ClinicianRepository(IDboContext<DocumentDataContext> documentDataContext)
        {
            _documentDataContext = documentDataContext;
        }

        public async Task<Clinician> GetClinician(int? clinicianId)
        {
            var spec = new ClinicianSpecification()
            {
                ClinicianId = clinicianId
			};

            return await _documentDataContext.GetEntityRepository<Clinician>().Filter(spec).FirstOrDefaultAsync();
		}
    }
}
