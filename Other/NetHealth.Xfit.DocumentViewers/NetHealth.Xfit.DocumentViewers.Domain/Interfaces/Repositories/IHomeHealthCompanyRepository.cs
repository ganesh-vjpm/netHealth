using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IHomeHealthCompanyRepository
    {
        Task<HomeHealthCompany> GetHomeHealthCompany(int homeHealthCompanyId);
    }
}
