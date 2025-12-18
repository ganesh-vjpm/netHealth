using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;


namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class CodeTableRepository : ICodeTableRepository
    {
        private readonly IDboContext<DocumentDataContext> _docDataContext;

        public CodeTableRepository(IDboContext<DocumentDataContext> docDataContext)
        {

            _docDataContext = docDataContext;
        }

        public async Task<ComponentOfCare> GetComponentOfCare(int code)
        {
            var spec = new CompenentOfCareSpecification()
            {
                Code = code
            };

            return await _docDataContext.GetEntityRepository<ComponentOfCare>().Filter(spec).FirstOrDefaultAsync();
           
        }
        public async Task<VisitType> GetVisitType(int code)
        {
            var spec = new VisitTypeSpecification()
            {
                Code = code
            };

            return await _docDataContext.GetEntityRepository<VisitType>().Filter(spec).FirstOrDefaultAsync();

        }

        public async Task<PhysicianTitle> GetPhysicianTitle(int code)
        {
            var spec = new PhysicianTitleSpecification()
            {
                Code = code
            };

            return await _docDataContext.GetEntityRepository<PhysicianTitle>().Filter(spec).FirstOrDefaultAsync();
        }

        public async Task<PrimaryPayer> GetPrimaryPayer(int code)
        {
            var spec = new PrimaryPayerSpecification()
            {
                Code = code
            };

            return await _docDataContext.GetEntityRepository<PrimaryPayer>().Filter(spec).FirstOrDefaultAsync();
        }
    }
}
