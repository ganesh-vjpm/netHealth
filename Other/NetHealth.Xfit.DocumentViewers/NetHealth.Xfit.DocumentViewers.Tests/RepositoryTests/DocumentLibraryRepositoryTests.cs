using Microsoft.VisualStudio.TestTools.UnitTesting;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Infrastructure;
using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NetHealth.DocumentEntities;

namespace NetHealth.Xfit.DocumentViewers.Tests.RepositoryTests
{
    [TestClass]
    public class DocumentLibraryRepositoryTests
    {
        private IDboContext<DocumentDataContext> _documentDataContext;
        private IDocumentLibraryRepository _documentLibraryRepository;

        [TestInitialize] 
        public void Initialize()
        {
            _documentDataContext = new DocumentDataContext(new DbContextOptionsBuilder<DocumentDataContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
            _documentLibraryRepository = new DocumentLibraryRepository(_documentDataContext);
        }

        [TestMethod]
        public async Task GetDocumentTest()
        {
            var date = DateTime.Parse("01/01/2023 12:14:45 PM");
            _documentDataContext.Set<DocumentLibrary>().Add(new DocumentLibrary { DocumentID = 301, DateAdded = date.AddHours(2), PreviousDocumentID = 102, DocumentType = "ArrivalInfoDocument", DocumentDate = DateTime.Parse("01/01/2023"), FacilityID = 2832, VisitID = 45, PatientID = 1234, RecActive = 2, UserID = 5506 });
            _documentDataContext.Set<DocumentLibrary>().Add(new DocumentLibrary { DocumentID = 402, DateAdded = date.AddHours(2), PreviousDocumentID = 301, DocumentType = "ArrivalInfoDocument", DocumentDate = DateTime.Parse("01/01/2023"), FacilityID = 2832, VisitID = 23, PatientID = 1234, RecActive = 1, UserID = 5506 });

            _documentDataContext.SaveChanges();

            var document = await _documentLibraryRepository.GetDocument(23, "ArrivalInfoDocument");

            Assert.IsNotNull(document);
            Assert.AreEqual(301, document.PreviousDocumentID);
            Assert.AreEqual(402, document.DocumentID);
        }
    }
}
