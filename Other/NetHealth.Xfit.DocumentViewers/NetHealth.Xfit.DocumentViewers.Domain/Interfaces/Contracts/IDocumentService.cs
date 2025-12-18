
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IDocumentService
    {
        Task<BaseDocumentModel> GetDocument(string docType, int documentId, int facilityId, bool showAddendums = false, bool isClinicalReport = false);
        string GetViewPath(string docType, bool isSimpleHtml);
        string GetBaseDocumentHeader(string title);
               
    }
}
