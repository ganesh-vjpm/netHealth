using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class ReDocLegacyClinicalDocumentRepository : IReDocLegacyClinicalDocumentRepository
	{
        private readonly IDboContext<DocumentDataContext> _documentDataContext;

        public ReDocLegacyClinicalDocumentRepository(IDboContext<DocumentDataContext> documentDataContext)
        {
            _documentDataContext = documentDataContext;
        }

        public async Task<string> GetClinicalXml(int? reDocLegacyClinicalId)
        {
            var spec = new ReDocLegacyClinicalDocumentSpecification()
            {
				ReDocLegacyClinicalId = reDocLegacyClinicalId
			};

            var result = await _documentDataContext.GetEntityRepository<ReDocLegacyClinicalDocument>().Filter(spec).FirstOrDefaultAsync();
            if(result != null)
            {
                return result.ClinicalXml;
			}

            return string.Empty;
		}
    }
}
