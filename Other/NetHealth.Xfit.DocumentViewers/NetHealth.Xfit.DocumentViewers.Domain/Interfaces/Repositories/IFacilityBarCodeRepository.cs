using System.Threading.Tasks;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IFacilityBarCodeRepository
    {
        Task<FacilityBarCode> GetBarCode(int facilityId);
    }
}
