using NetHealth.DocumentEntities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IElectronicSignatureRepository
    {
        Task<List<ElectronicSignature>> GetSignatures(int documentId);
    }
}
