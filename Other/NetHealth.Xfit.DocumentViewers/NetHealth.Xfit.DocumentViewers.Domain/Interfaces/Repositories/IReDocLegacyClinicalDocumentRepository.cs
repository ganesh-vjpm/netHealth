using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IReDocLegacyClinicalDocumentRepository
	{
        Task<string> GetClinicalXml(int? reDocLegacyClinicalId);
	}
}
