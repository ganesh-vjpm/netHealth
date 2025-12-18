using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface ICodeTablesService
    {
        Task<string> GetComponentOfCareValue(int? value);
        Task<string> GetVisitType(int? visitTypeCode);
        Task<string> GetPrimaryPayer(int? primaryPayerCode);
    }
}
