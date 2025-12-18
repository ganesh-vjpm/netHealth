using System.Collections.Generic;
using System.Threading.Tasks;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IAddendumRepository
    {
        Task<List<Addendum>> GetAddendums(int documentId);
    }
}
