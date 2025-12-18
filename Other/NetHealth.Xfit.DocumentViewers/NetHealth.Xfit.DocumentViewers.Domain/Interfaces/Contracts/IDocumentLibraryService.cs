using NetHealth.DocumentEntities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IDocumentLibraryService
    {
        Task<DocumentLibrary> GetDocument(int visitId, string documentType);
        Task<List<DocumentHistoryEntity>> GetAllPreviousDocuments(int documentId);
    }
}
