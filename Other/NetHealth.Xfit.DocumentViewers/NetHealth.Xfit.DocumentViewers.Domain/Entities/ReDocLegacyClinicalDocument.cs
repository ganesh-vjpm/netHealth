using System.Xml.Serialization;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
	public class ReDocLegacyClinicalDocument
	{
		public int? ReDocLegacyClinicalId { get; set; }

		public string ClinicalXml { get; set; }
	}
}
