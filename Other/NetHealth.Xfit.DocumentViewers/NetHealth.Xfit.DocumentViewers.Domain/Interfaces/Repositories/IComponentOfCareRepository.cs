using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface ICodeTableRepository
    {
        Task<ComponentOfCare> GetComponentOfCare(int code);
        Task<VisitType> GetVisitType(int code);
        Task<PrimaryPayer> GetPrimaryPayer(int code);
    }
}
