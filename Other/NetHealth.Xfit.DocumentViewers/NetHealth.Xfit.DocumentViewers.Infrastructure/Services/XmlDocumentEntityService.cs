using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.DocumentEntities;
using System.Xml.Serialization;
using System.IO;
using System;
using System.Xml;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    /// <summary>
    /// This service is to pull and deserialize BaseDocuments from the Xml DocumentArchive
    /// when we switch to a new format, will create a new implemetation of IDocumentEntityService
    /// </summary>
    public class XmlDocumentEntityService: IDocumentEntityService
    {
        private readonly IDocumentRepository _documentRepository;
        private readonly ILogService _logger;
        public XmlDocumentEntityService(ILogService logger, IDocumentRepository documentRepository)
        {
            _logger = logger;
            _documentRepository = documentRepository;
           
        }
        public async Task<BaseDocument> GetDocument(int documentId, string docTypeString, int facilityId)
        {
            var document = await _documentRepository.GetDocument(documentId);
            if (document == null)
            {
                _logger.LogError(message: $"documentid null for documenttyye: {docTypeString}, id:{documentId}" );
                return null;
            }          
            try
            {
                if (string.IsNullOrWhiteSpace(docTypeString))
                {
                    if (document.DocumentWEML.StartsWith("<WoundExpertDocument"))
                    {
                        var baseserializer = new XmlSerializer(typeof(BaseDocument), "http://www.woundexpert.com");

                        var basereader = new StringReader(document.DocumentWEML);
                        var docBase = baseserializer.Deserialize(basereader) as BaseDocument;
                        docTypeString = docBase.DocumentType;
                    }
                    else
                    {
                        var xmldoc = new XmlDocument();
                        xmldoc.LoadXml(document.DocumentWEML);
                        docTypeString = xmldoc.FirstChild.Attributes["documentType"].Value;
                    }
                }

                var docfullname = $"NetHealth.DocumentEntities.{docTypeString}, NetHealth.DocumentEntities";
                var docType = Type.GetType(docfullname);

                if (docType == null)
                {
                    _logger.LogError(message: $"docType is null for document:{docfullname}" );
                    return null;
                }

                var serializer = new XmlSerializer(docType, "http://www.woundexpert.com");
                var reader = new StringReader(document.DocumentWEML);
                var doc = serializer.Deserialize(reader) as BaseDocument;

                if (doc.Properties.FacilityID != facilityId)
                {
                    _logger.LogError(message: $"Document facility id doesn't match with requested facility id. DocumentType:  {docTypeString}, id:{documentId}" );
                    return null;
                }                  

                return doc;
            }
            catch (Exception x)
            {
                _logger.LogError(x, $"Error Deserializing document for documenttyye: {docTypeString}, id:{documentId}, message:{x.Message}");
                return null;
            }
        }
    }
}
