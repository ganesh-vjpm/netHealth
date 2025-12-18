using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class DocumentLibraryService : IDocumentLibraryService
    {
        private readonly IDocumentLibraryRepository _documentLibraryRepository;

        public DocumentLibraryService(IDocumentLibraryRepository documentLibraryRepository)
        {
            _documentLibraryRepository = documentLibraryRepository;
        }
        public async Task<DocumentLibrary> GetDocument(int visitId, string documentType)
        {
            return await _documentLibraryRepository.GetDocument(visitId, documentType);
        }

        public async Task<List<DocumentHistoryEntity>> GetAllPreviousDocuments(int documentId)
        {
            return await _documentLibraryRepository.GetAllPreviousDocuments(documentId);
        }
    }
}
