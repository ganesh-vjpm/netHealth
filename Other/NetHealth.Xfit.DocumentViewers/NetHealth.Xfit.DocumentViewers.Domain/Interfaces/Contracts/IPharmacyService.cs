using NetHealth.Services.EPrescriptionMessages.Models.TransferObjects;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Contracts
{
    public interface IPharmacyService
    {
        Task<PharmacyModel> GetPharmacy(string ncpdpId, int? pharmacyId);
    }
}