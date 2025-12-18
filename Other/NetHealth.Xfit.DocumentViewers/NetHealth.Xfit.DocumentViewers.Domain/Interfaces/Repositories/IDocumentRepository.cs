using NetHealth.DocumentEntities;
using System.Threading.Tasks;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IDocumentRepository
    {
        Task<DocumentArchive> GetDocument(int documentId);
    }
}
