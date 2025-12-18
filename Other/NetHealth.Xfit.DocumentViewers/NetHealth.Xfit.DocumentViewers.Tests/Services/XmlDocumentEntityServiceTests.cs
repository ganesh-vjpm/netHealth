using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Infrastructure;
using System;
using System.IO;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Tests.Services
{
    [TestClass]
    public class XmlDocumentEntityServiceTests
    {
        Mock<IDocumentRepository> documentReporsitoryMock;
        Mock<ILogService> loggingClientMock;
        XmlDocumentEntityService XmlDocumentEntityService;

        [TestInitialize] 
        public void Setup()
        {
            documentReporsitoryMock = new Mock<IDocumentRepository>();
            loggingClientMock = new Mock<ILogService>();
            XmlDocumentEntityService = new XmlDocumentEntityService(loggingClientMock.Object, documentReporsitoryMock.Object);
        }

        [TestMethod]
        public async Task GetDocumentTest()
        {
            var documentXml = File.ReadAllText("../../../TestFiles/DocumentArchiveWeml.xml");
            documentReporsitoryMock.Setup(dr => dr.GetDocument(It.IsAny<int>())).ReturnsAsync(new DocumentEntities.DocumentArchive { DocumentId = 123, DocumentWEML = documentXml });

            var document = await XmlDocumentEntityService.GetDocument(123, "", 2832);

            Assert.IsNotNull(document);
            Assert.AreEqual("ArrivalInfoDocument", document.DocumentType);
        }

        [TestMethod]
        public async Task GetDocument_Wrong_FacilityId_Test()
        {
            var documentXml = File.ReadAllText("../../../TestFiles/DocumentArchiveWeml.xml");
            documentXml = documentXml.Replace("2832", "2833");

            documentReporsitoryMock.Setup(dr => dr.GetDocument(It.IsAny<int>())).ReturnsAsync(new DocumentEntities.DocumentArchive { DocumentId = 123, DocumentWEML = documentXml });

            var document = await XmlDocumentEntityService.GetDocument(123, "", 2832);

            loggingClientMock.Verify(ls => ls.LogError(It.IsAny<Exception>(), "Document facility id doesn't match with requested facility id. DocumentType:  ArrivalInfoDocument, id:123", It.IsAny<string>()));

            Assert.IsNull(document);
        }

        [TestMethod]
        public async Task GetDocument_Null_Test()
        {
            documentReporsitoryMock.Setup(d => d.GetDocument(It.IsAny<int>())).ReturnsAsync((DocumentArchive)null);

            var document = await XmlDocumentEntityService.GetDocument(123, "", 2832);

            loggingClientMock.Verify(ls => ls.LogError(It.IsAny<Exception>(), "documentid null for documenttyye: , id:123", It.IsAny<string>()));

            Assert.IsNull(document);
        }

        [TestMethod]
        public async Task UnHandledException_Test()
        {
            documentReporsitoryMock.Setup(d => d.GetDocument(It.IsAny<int>())).ReturnsAsync(new DocumentArchive { DocumentId = 123, DocumentWEML = "<Document xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns=\"http://www.woundexpert.com\" documentType=\"ArrivalInfoDocument\"></Document>" });

            var document = await XmlDocumentEntityService.GetDocument(123, "", 2832);

            loggingClientMock.Verify(ls => ls.LogError(It.IsAny<Exception>(),  "Error Deserializing document for documenttyye: ArrivalInfoDocument, id:123, message:There is an error in XML document (1, 2).", It.IsAny<string>()));

            Assert.IsNull(document);
        }

        [TestMethod]
        public async Task Null_Doc_Type_Test()
        {
            documentReporsitoryMock.Setup(d => d.GetDocument(It.IsAny<int>())).ReturnsAsync(new DocumentArchive { DocumentId = 123, DocumentWEML = "<Document xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns=\"http://www.woundexpert.com\" documentType=\"ArrivalInfoDocument\"></Document>" });

            var document = await XmlDocumentEntityService.GetDocument(123, "RandomTest", 2832);

            loggingClientMock.Verify(ls => ls.LogError(It.IsAny<Exception>(),"docType is null for document:NetHealth.DocumentEntities.RandomTest, NetHealth.DocumentEntities",It.IsAny<string>()));

            Assert.IsNull(document);
        }
    }
}
