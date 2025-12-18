using NetHealth.DocumentEntities;
using System.Threading.Tasks;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IMasterDocumentOptionRepository
    {
        Task<MasterDocumentOption> GetMasterDocumentOptions(string documentType);
    }
}
