using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using NetHealth.Xfit.DocumentViewers.Domain;
using System;
using NetHealth.Xfit.DocumentViewers.Infrastructure;
using NetHealth.Data.General.Standard;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Tests
{
    [TestClass]
    public class DocumentFacilityHeaderFooterRepositoryTests
    {
        private  IDboContext<DocumentDataContext> _documentDataContext;
        private IDocumentFacilityLayoutRepository facilityLayoutRepo;
        private DocumentPrintLayoutControls docLayout;

        [TestInitialize]
        public async Task Setup()
        {
            _documentDataContext = new DocumentDataContext(new DbContextOptionsBuilder<DocumentDataContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
            var logger = new Mock<ILogService>().Object;
            facilityLayoutRepo = new DocumentFacilityLayoutRepository(_documentDataContext);
            docLayout = new DocumentPrintLayoutControls()
            {
                DocumentPrintLayoutControlID = 1,
                HeaderFooterControl = true,
                LayoutControl = "AccountNumber.ascx",
                Name = "AccountNumber"
            };
        }

        [TestMethod]
        public async Task GetHeader_should_return_header()
        {
            _documentDataContext.Set<DocumentPrintLayoutControls>().Add(docLayout);

            _documentDataContext.Set<FacilityHeader>().Add(new FacilityHeader()
            { CenterColumn = docLayout.DocumentPrintLayoutControlID,
            FacilityID=0
            });
            _documentDataContext.SaveChanges();
            try
            {
               
                var header1 = await facilityLayoutRepo.GetHeader(0);
                var header2 = await facilityLayoutRepo.GetHeader(1);

                Assert.IsNull(header2);
                Assert.IsNotNull(header1);
                Assert.IsNotNull(header1.CenterColumnLayout);
                Assert.AreEqual(docLayout.LayoutControl,  header1.CenterColumnLayout.LayoutControl);
                Assert.IsNull(header1.LeftColumnLayout);
                Assert.IsNull(header1.RightColumnLayout);
            }
            catch (Exception x)
            {
                Assert.Fail(x.Message);
            }
        }

        [TestMethod]
        public async Task GetFooter_should_return_footer()
        {
            _documentDataContext.Set<DocumentPrintLayoutControls>().Add(docLayout);

            _documentDataContext.Set<FacilityFooter>().Add(new FacilityFooter()
            {
                LeftColumn = docLayout.DocumentPrintLayoutControlID,
                FacilityID = 1
            });
            
            _documentDataContext.SaveChanges();
            try
            {
                var footer1 = await facilityLayoutRepo.GetFooter(0);
                var footer2 = await facilityLayoutRepo.GetFooter(1);
                ;


                Assert.IsNull(footer1);
                Assert.IsNotNull(footer2);
                Assert.IsNotNull(footer2.LeftColumnLayout);
                Assert.AreEqual(docLayout.LayoutControl, footer2.LeftColumnLayout.LayoutControl);
                Assert.IsNull(footer2.CenterColumnLayout);
                Assert.IsNull(footer2.RightColumnLayout);

                
            }
            catch (Exception x)
            {
                Assert.Fail(x.Message);
            }
        }

    }
}
