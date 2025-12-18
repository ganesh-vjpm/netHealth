using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class MasterDocumentRepository: IMasterDocumentOptionRepository
    {
        private readonly IDboContext<DocumentDataContext> _documentDataContext;
        public MasterDocumentRepository(IDboContext<DocumentDataContext> docDataContext)
        {
            _documentDataContext = docDataContext;
        }

        public async Task<MasterDocumentOption> GetMasterDocumentOptions(string documentType)
        {
            var spec = new MasterDocumentOptionSpecification()
            {
                DocumentType = documentType
            };
                 
            return await _documentDataContext.GetEntityRepository<MasterDocumentOption>().Filter(spec).FirstOrDefaultAsync();
        }
    }
}
