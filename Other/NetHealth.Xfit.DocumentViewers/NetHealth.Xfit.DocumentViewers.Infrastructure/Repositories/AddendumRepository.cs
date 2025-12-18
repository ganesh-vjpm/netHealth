using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class AddendumRepository: IAddendumRepository
    {
        private readonly IDboContext<DocumentDataContext> _docDataContext;
        public AddendumRepository(IDboContext<DocumentDataContext> docDataContext)
        {
            _docDataContext = docDataContext;
        }

        public async Task<List<Addendum>> GetAddendums(int documentId)
        {
            var spec = new AddendumSpecification()
            {
                DocumentId = documentId
            };
             return await _docDataContext.GetEntityRepository<Addendum>().Filter(spec).ToListAsync();
        }
    }
}
