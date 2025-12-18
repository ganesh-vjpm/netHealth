using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class HomeHealthCompanyRepository : IHomeHealthCompanyRepository
    {
        private readonly IDboContext<DocumentDataContext> _docDataContext;
        public HomeHealthCompanyRepository( IDboContext<DocumentDataContext> docDataContext)
        {
            _docDataContext = docDataContext;
        }

        public async Task<HomeHealthCompany> GetHomeHealthCompany(int homeHealthCompanyId)
        {
            var spec = new HomeHealthCompanySpecification()
            {
                HomeHealthCompanyId = homeHealthCompanyId
            };

           return await _docDataContext.GetEntityRepository<HomeHealthCompany>().Filter(spec).FirstOrDefaultAsync();
        }     
    }
}
