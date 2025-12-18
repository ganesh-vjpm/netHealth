using Microsoft.Extensions.Hosting;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Xsl;
using Microsoft.AspNetCore.Hosting;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
	public class ReDocLegacyClinicalDocumentService : IReDocLegacyClinicalDocumentService
	{
		private readonly IReDocLegacyClinicalDocumentRepository _reDocLegacyClinicalDocumentRepository;
		private readonly IWebHostEnvironment _host;

		public ReDocLegacyClinicalDocumentService(IReDocLegacyClinicalDocumentRepository reDocLegacyClinicalDocumentRepo, IWebHostEnvironment host)
		{
			_reDocLegacyClinicalDocumentRepository = reDocLegacyClinicalDocumentRepo;
			_host = host;
		}

		public async Task<string> GetClinicalXml(int? reDocLegacyClinicalId)
		{
			if (!reDocLegacyClinicalId.HasValue)
			{
				return string.Empty;
			}
			var clinicalXml = await _reDocLegacyClinicalDocumentRepository.GetClinicalXml(reDocLegacyClinicalId);

			var xslPath = Path.Combine(_host.WebRootPath, "xsl", "ReDocLegacyClinicalXml.xsl");

			var xslt = new XslCompiledTransform();
			xslt.Load(xslPath);

			using var xmlReader = XmlReader.Create(new StringReader(clinicalXml));
			using var stringWriter = new StringWriter();
			using var xmlWriter = XmlWriter.Create(stringWriter, xslt.OutputSettings);

			xslt.Transform(xmlReader, xmlWriter);

			return stringWriter.ToString();
		}
	}
}
