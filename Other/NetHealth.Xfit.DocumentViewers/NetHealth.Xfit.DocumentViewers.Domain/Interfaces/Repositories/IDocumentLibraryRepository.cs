using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IDocumentLibraryRepository
    {
        Task<DocumentLibrary> GetDocument(int visitId, string documentType);
        Task<List<DocumentHistoryEntity>> GetAllPreviousDocuments(int documentId);
    }
}
