using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class ElectronicSignatureRepository : IElectronicSignatureRepository
    {
        private readonly IDboContext<DocumentDataContext> _docDataContext;
        public ElectronicSignatureRepository( IDboContext<DocumentDataContext> docDataContext)
        {
            _docDataContext = docDataContext;
        }

        public async Task<List<ElectronicSignature>> GetSignatures(int documentId)
        {
            var spec = new ElectronicSignatureSpecification()
            {
                DocumentId = documentId
            };

           return await _docDataContext.GetEntityRepository<ElectronicSignature>().Filter(spec).ToListAsync();
        }     
    }
}
