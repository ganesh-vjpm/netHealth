using NetHealth.Xfit.DocumentViewers.Domain.Models;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Contracts
{
    public interface IPatientService
    {
        Task<HomeHealthCompanyModel> GetHomeHealthCompany(int homeHealthCompanyId);

        Task<string> GetPatientSSN(int patientId);
        Task<string> GetPrimaryPayer(int? primaryPayerId);
    }
}