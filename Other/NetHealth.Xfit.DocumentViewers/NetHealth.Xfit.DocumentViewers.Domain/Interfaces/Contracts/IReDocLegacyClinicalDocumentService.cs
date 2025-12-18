using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IReDocLegacyClinicalDocumentService
	{
		Task<string> GetClinicalXml(int? reDocLegacyClinicalId);

	}
}
