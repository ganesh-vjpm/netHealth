using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;


namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly IDboContext<DocumentDataContext> _documentDataContext;

        public DocumentRepository(IDboContext<DocumentDataContext> documentContext)
        {
            _documentDataContext = documentContext;
        }

        public async Task<DocumentArchive> GetDocument(int documentId)
        {
            var spec = new DocumentArchiveSpecification()
            {
                DocumentId = documentId
            };
                     
            return await _documentDataContext.GetEntityRepository<DocumentArchive>().Filter(spec).FirstOrDefaultAsync();
        }
    }
}
