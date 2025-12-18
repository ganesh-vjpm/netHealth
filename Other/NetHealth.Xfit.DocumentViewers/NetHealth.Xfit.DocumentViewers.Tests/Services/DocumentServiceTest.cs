using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using NetHealth.Xfit.DocumentViewers.Domain;
using AutoMapper;
using NetHealth.Xfit.DocumentViewers.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using NetHealth.DocumentEntities;
using System.Linq;
using NetHealth.Data.General.Standard;
using Microsoft.EntityFrameworkCore;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces;

namespace NetHealth.Xfit.DocumentViewers.Tests
{
    [TestClass]
    public class DocumentServiceTest
    {
        Mock<IWebHostEnvironment> host;
        private IDboContext<DocumentDataContext> _documentDataContext;
        IMapper _mapper;
        Mock<ILogService> _loggingClient;

        Mock<IFacilitySettingsInstanceRepository> _facilitySettingsInstanceRepository;
        Mock<IMasterDocumentOptionRepository> _masterDocRepo;
        Mock<IDocumentFacilityOptionsRepository> _docFacilityOptionRepo;
        Mock<IVisitService> _VisitSvc;
        Mock<IFacilityRepository> _facilityRepository;
        Mock<IElectronicSignatureRepository> _electronicSignatureRepository;
        Mock<IAddendumRepository> _addendumRepository;
        Mock<IDocumentEntityService> _docEntityService;
        Mock<IHeaderFooterLayoutService> _layoutSvc;
        IFormattingService _formattingService;
        Mock<IDocumentLibraryService> _docLibraryService;
        Mock<IReDocLegacyClinicalDocumentService> _reDocLegacyClinicalDocumentService;
        DocViewersConfig _config;
        DocumentService documentService;
        Facility facility;

        [TestInitialize]
        public void Initialize()
        {
            host = new Mock<IWebHostEnvironment>();
            _documentDataContext = new DocumentDataContext(new DbContextOptionsBuilder<DocumentDataContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

            _loggingClient = new Mock<ILogService>();
            _docEntityService = new Mock<IDocumentEntityService>();
            _facilitySettingsInstanceRepository = new Mock<IFacilitySettingsInstanceRepository>();
            _masterDocRepo = new Mock<IMasterDocumentOptionRepository>();
            _docFacilityOptionRepo = new Mock<IDocumentFacilityOptionsRepository>();
            _VisitSvc = new Mock<IVisitService>();
            _facilityRepository = new Mock<IFacilityRepository>();
            _docEntityService = new Mock<IDocumentEntityService>();
            _electronicSignatureRepository = new Mock<IElectronicSignatureRepository>();
            _addendumRepository = new Mock<IAddendumRepository>();
            _layoutSvc = new Mock<IHeaderFooterLayoutService>();
            _formattingService = new FormattingService(_loggingClient.Object);
            _config = new DocViewersConfig();
            _mapper = AutoMapperSetup.GetMapper();
            _docLibraryService = new Mock<IDocumentLibraryService>();
            _reDocLegacyClinicalDocumentService = new Mock<IReDocLegacyClinicalDocumentService>();

            documentService = new DocumentService(_mapper, _loggingClient.Object, _facilitySettingsInstanceRepository.Object, _docFacilityOptionRepo.Object, _masterDocRepo.Object, _facilityRepository.Object, host.Object, _config, _electronicSignatureRepository.Object, _docEntityService.Object, _formattingService, _layoutSvc.Object,  _docLibraryService.Object, _addendumRepository.Object, _reDocLegacyClinicalDocumentService.Object, _VisitSvc.Object);

            #region Setup

            _electronicSignatureRepository.Setup(e => e.GetSignatures(It.IsAny<int>())).ReturnsAsync(new List<ElectronicSignature>());

            var documentType = "ArrivalInfoDocument";
            _docEntityService.Setup(e => e.GetDocument(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).ReturnsAsync(
               new DocumentEntities.BaseDocument
               {
                   DocumentType = documentType,
                   Properties = new DocumentEntities.DocumentProperties
                   {
                       DocumentDate = "10/26/2022",
                       FacilityID = 2832,
                       DocumentID = 13234,
                       Patient = new Patient { ID = 1233 },
                       VisitID = 222545
                   }
               });

            _masterDocRepo.Setup(m => m.GetMasterDocumentOptions(documentType)).ReturnsAsync(new MasterDocumentOption { });
            _docFacilityOptionRepo.Setup(fd => fd.GetDocumentFacilityOptions(2832, documentType)).ReturnsAsync(new DocumentFacilityOption { });

            _facilitySettingsInstanceRepository.Setup(f => f.GetSettings(It.IsAny<int>())).ReturnsAsync(new DocumentEntities.FacilitySettingsInstance
            {
                FacilityID = 2832,
                Recactive = 1,
                FacilityInstanceID = 34521,
                Settings = new List<FacilitySettingsItem> { new FacilitySettingsItem { Name = "", Value = "" } }
            });

            facility = new Facility
            {
                activeFacility = 1,
                TwentyFourHourTime = 1,
                FacilityID = 2832
            };
            _facilityRepository.Setup(f => f.GetFacility(It.IsAny<int>())).ReturnsAsync(facility);
            _facilitySettingsInstanceRepository.Setup(f => f.GetCurrentSettings(It.IsAny<int>())).ReturnsAsync(new DocumentEntities.FacilitySettingsInstance
            {
                FacilityID = 2832,
                Recactive = 1,
                FacilityInstanceID = 34521,
                Settings = new List<FacilitySettingsItem> { new FacilitySettingsItem { Name = "" } }
            });

            _VisitSvc.Setup(v => v.GetVisit(It.IsAny<int?>(), It.IsAny<int?>())).ReturnsAsync(new VisitModel { });

            #endregion
        }

        [TestMethod]
        public async Task Signature_Name_And_24hour_Format_Test()
        {
            _electronicSignatureRepository.Setup(es => es.GetSignatures(It.IsAny<int>())).ReturnsAsync(new List<ElectronicSignature>
            {
                new ElectronicSignature{ UserNameSignedFirstName = "Steve", UserNameSignedLastName = "Rogers", UserNameSignedCredentials = "MD",  DateSigned = new DateTime(2022, 10, 20, 10, 25, 55), TimeZone = "Eastern Standard Time" },
                new ElectronicSignature{ UserNameSignedFirstName = "Matt", UserNameSignedLastName = "Berry", DateSigned = new DateTime(2022, 10, 25, 9, 15, 55), TimeZone = "Central Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Randel", UserNameSignedLastName = "Anderson", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Pacific Standard Time"}
            });

            var doc = await documentService.GetDocument("", 13234, 123);

            var steveSig = doc.Signatures.Find(s => s.UserNameSignedFirstName == "Steve");
            Assert.AreEqual("Rogers, Steve MD", steveSig.FormatedSignatureName);
            Assert.AreEqual("10/20/2022 10:25:55 (ET)", steveSig.DateSignedWithTimeZone);

            var mattSig = doc.Signatures.Find(s => s.UserNameSignedFirstName == "Matt");
            Assert.AreEqual("Berry, Matt", mattSig.FormatedSignatureName);
            Assert.AreEqual("10/25/2022 09:15:55 (CT)", mattSig.DateSignedWithTimeZone);

            var randelSig = doc.Signatures.Find(s => s.UserNameSignedFirstName == "Randel");
            Assert.AreEqual("Anderson, Randel", randelSig.FormatedSignatureName);
            Assert.AreEqual("10/26/2022 15:25:55 (PT)", randelSig.DateSignedWithTimeZone);
        }

        [TestMethod]
        public async Task Signatures_All_TimeZones_Test()
        {
            _loggingClient.Setup(lc => lc.LogError(It.IsAny<Exception>(), It.IsAny<string>(), It.IsAny<string>())).Verifiable();

            _electronicSignatureRepository.Setup(es => es.GetSignatures(It.IsAny<int>())).ReturnsAsync(new List<ElectronicSignature>
            {
                new ElectronicSignature{ UserNameSignedFirstName = "Test", UserNameSignedLastName = "User1", UserNameSignedCredentials = "MD",  DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Atlantic Standard Time" },
                new ElectronicSignature{ UserNameSignedFirstName = "Test", UserNameSignedLastName = "User2", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "SA Western Standard Time", NPI="test npi"},
                new ElectronicSignature{ UserNameSignedFirstName = "Test", UserNameSignedLastName = "User3", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Eastern Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Test", UserNameSignedLastName = "User4", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Central Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Test", UserNameSignedLastName = "User5", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Mountain Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Test", UserNameSignedLastName = "User6", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "US Mountain Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Test", UserNameSignedLastName = "User7", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Pacific Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Test", UserNameSignedLastName = "User8", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Alaskan Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Test", UserNameSignedLastName = "User9", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Hawaiian Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Test", UserNameSignedLastName = "User10", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "AUS Eastern Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Test", UserNameSignedLastName = "User11", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = ""},
                new ElectronicSignature{ UserNameSignedFirstName = "Test", UserNameSignedLastName = "User12", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Invalid Timezone"}
            });

            var doc = await documentService.GetDocument("", 13234, 123);

            var user1 = doc.Signatures.Find(s => s.UserNameSignedLastName == "User1");
            Assert.AreEqual("10/26/2022 15:25:55 (AT)", user1.DateSignedWithTimeZone);
            
            var user2 = doc.Signatures.Find(s => s.UserNameSignedLastName == "User2");
            Assert.AreEqual("10/26/2022 15:25:55 (SAWST)", user2.DateSignedWithTimeZone);
            Assert.AreEqual("test npi", user2.NPI);
            var user3 = doc.Signatures.Find(s => s.UserNameSignedLastName == "User3");
            Assert.AreEqual("10/26/2022 15:25:55 (ET)", user3.DateSignedWithTimeZone);

            var user4 = doc.Signatures.Find(s => s.UserNameSignedLastName == "User4");
            Assert.AreEqual("10/26/2022 15:25:55 (CT)", user4.DateSignedWithTimeZone);

            var user5 = doc.Signatures.Find(s => s.UserNameSignedLastName == "User5");
            Assert.AreEqual("10/26/2022 15:25:55 (MT)", user5.DateSignedWithTimeZone);

            var user6 = doc.Signatures.Find(s => s.UserNameSignedLastName == "User6");
            Assert.AreEqual("10/26/2022 15:25:55 (MST)", user6.DateSignedWithTimeZone);

            var user7 = doc.Signatures.Find(s => s.UserNameSignedLastName == "User7");
            Assert.AreEqual("10/26/2022 15:25:55 (PT)", user7.DateSignedWithTimeZone);

            var user8 = doc.Signatures.Find(s => s.UserNameSignedLastName == "User8");
            Assert.AreEqual("10/26/2022 15:25:55 (AKT)", user8.DateSignedWithTimeZone);

            var user9 = doc.Signatures.Find(s => s.UserNameSignedLastName == "User9");
            Assert.AreEqual("10/26/2022 15:25:55 (HST)", user9.DateSignedWithTimeZone);

            var user10 = doc.Signatures.Find(s => s.UserNameSignedLastName == "User10");
            Assert.AreEqual("10/26/2022 15:25:55 (CHST)", user10.DateSignedWithTimeZone);

            var user11 = doc.Signatures.Find(s => s.UserNameSignedLastName == "User11");
            Assert.AreEqual("10/26/2022 15:25:55", user11.DateSignedWithTimeZone);

            var user12 = doc.Signatures.Find(s => s.UserNameSignedLastName == "User12");
            Assert.AreEqual("10/26/2022 15:25:55", user12.DateSignedWithTimeZone);

            _loggingClient.Verify(lc => lc.LogError(It.IsAny<Exception>(), It.IsAny<string>(), It.IsAny<string>()));
        }


        [TestMethod]
        public async Task Signatures_12Hour_Format_Test()
        {
            _electronicSignatureRepository.Setup(es => es.GetSignatures(It.IsAny<int>())).ReturnsAsync(new List<ElectronicSignature>
            {
                new ElectronicSignature{ UserNameSignedFirstName = "Steve", UserNameSignedLastName = "Rogers", UserNameSignedCredentials = "MD",  DateSigned = new DateTime(2022, 10, 20, 10, 25, 55), TimeZone = "Eastern Standard Time" },
                new ElectronicSignature{ UserNameSignedFirstName = "Matt", UserNameSignedLastName = "Berry", DateSigned = new DateTime(2022, 10, 25, 9, 15, 55), TimeZone = "Central Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Randel", UserNameSignedLastName = "Anderson", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Pacific Standard Time"}
            });
            facility.TwentyFourHourTime = 0;
            var doc = await documentService.GetDocument("", 13234, 123);

            var steveSig = doc.Signatures.Find(s => s.UserNameSignedFirstName == "Steve");
            Assert.AreEqual("Rogers, Steve MD", steveSig.FormatedSignatureName);
            Assert.AreEqual("10/20/2022 10:25:55 AM (ET)", steveSig.DateSignedWithTimeZone);

            var mattSig = doc.Signatures.Find(s => s.UserNameSignedFirstName == "Matt");
            Assert.AreEqual("Berry, Matt", mattSig.FormatedSignatureName);
            Assert.AreEqual("10/25/2022 09:15:55 AM (CT)", mattSig.DateSignedWithTimeZone);

            var randelSig = doc.Signatures.Find(s => s.UserNameSignedFirstName == "Randel");
            Assert.AreEqual("Anderson, Randel", randelSig.FormatedSignatureName);
            Assert.AreEqual("10/26/2022 03:25:55 PM (PT)", randelSig.DateSignedWithTimeZone);
        }

        [TestMethod]
        public async Task DocumentTrailWithSignaturesTest()
        {
            _electronicSignatureRepository.Setup(es => es.GetSignatures(13234)).ReturnsAsync(new List<ElectronicSignature>
            {
                new ElectronicSignature{ UserNameSignedFirstName = "Steve", UserNameSignedLastName = "Rogers", UserNameSignedCredentials = "MD",  DateSigned = new DateTime(2022, 10, 20, 10, 25, 55), TimeZone = "Eastern Standard Time" },
                new ElectronicSignature{ UserNameSignedFirstName = "Matt", UserNameSignedLastName = "Berry", DateSigned = new DateTime(2022, 10, 25, 9, 15, 55), TimeZone = "Central Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Randel", UserNameSignedLastName = "Anderson", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Pacific Standard Time"}
            });

            var date = DateTime.Parse("01/01/2023 12:14:45 PM");
            var documentHistory = new List<DocumentHistoryEntity>()
            {
                new DocumentHistoryEntity{ DocumentID = 123, DateAdded = date },
                new DocumentHistoryEntity{ DocumentID = 234, DateAdded = date.AddHours(1) }
            };
            _docLibraryService.Setup(dl => dl.GetAllPreviousDocuments(It.IsAny<int>())).ReturnsAsync(documentHistory);

            _electronicSignatureRepository.Setup(es => es.GetSignatures(123)).ReturnsAsync(new List<ElectronicSignature>
            {
                new ElectronicSignature{ UserNameSignedFirstName = "Steve", UserNameSignedLastName = "Rogers", UserNameSignedCredentials = "MD",  DateSigned = new DateTime(2022, 10, 20, 10, 25, 55), TimeZone = "Eastern Standard Time" }
            });
            _electronicSignatureRepository.Setup(es => es.GetSignatures(234)).ReturnsAsync(new List<ElectronicSignature>
            {
                new ElectronicSignature{ UserNameSignedFirstName = "Randel", UserNameSignedLastName = "Anderson", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Pacific Standard Time"}
            });
            facility.TwentyFourHourTime = 0;
            _facilitySettingsInstanceRepository.Setup(f => f.GetCurrentSettings(It.IsAny<int>())).ReturnsAsync(new DocumentEntities.FacilitySettingsInstance
            {
                FacilityID = 2832,
                Recactive = 1,
                FacilityInstanceID = 34521,
                Settings = new List<FacilitySettingsItem> { new FacilitySettingsItem { Name = "ShowSignaturesForAllVersions" } }
            });

            var doc = await documentService.GetDocument("", 13234, 2832);

            Assert.IsNotNull(doc.DocumentTrailWithSignatures);
            Assert.AreEqual(2, doc.DocumentTrailWithSignatures.Count);

            var sig1 = doc.DocumentTrailWithSignatures.Find(s => s.SubmittedDate == date);
            Assert.IsNotNull(sig1);
            Assert.AreEqual(1, sig1.Signatures.Count);
            Assert.AreEqual("Rogers, Steve MD", sig1.Signatures[0].FormatedSignatureName);
            Assert.AreEqual("10/20/2022 10:25:55 AM (ET)", sig1.Signatures[0].DateSignedWithTimeZone);

            var sig2 = doc.DocumentTrailWithSignatures.Find(s => s.SubmittedDate == date.AddHours(1));
            Assert.IsNotNull(sig2);
            Assert.AreEqual(1, sig2.Signatures.Count);
            Assert.AreEqual("Anderson, Randel", sig2.Signatures[0].FormatedSignatureName);
            Assert.AreEqual("10/26/2022 03:25:55 PM (PT)", sig2.Signatures[0].DateSignedWithTimeZone);
        }

        [TestMethod]
        public async Task DocumentTrailWithSignatures_No_Documents_Test()
        {
            _electronicSignatureRepository.Setup(es => es.GetSignatures(It.IsAny<int>())).ReturnsAsync(new List<ElectronicSignature>
            {
                new ElectronicSignature{ UserNameSignedFirstName = "Steve", UserNameSignedLastName = "Rogers", UserNameSignedCredentials = "MD",  DateSigned = new DateTime(2022, 10, 20, 10, 25, 55), TimeZone = "Eastern Standard Time" },
                new ElectronicSignature{ UserNameSignedFirstName = "Matt", UserNameSignedLastName = "Berry", DateSigned = new DateTime(2022, 10, 25, 9, 15, 55), TimeZone = "Central Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Randel", UserNameSignedLastName = "Anderson", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Pacific Standard Time"}
            });


            _facilitySettingsInstanceRepository.Setup(f => f.GetCurrentSettings(It.IsAny<int>())).ReturnsAsync(new DocumentEntities.FacilitySettingsInstance
            {
                FacilityID = 2832,
                Recactive = 1,
                FacilityInstanceID = 34521,
                Settings = new List<FacilitySettingsItem> { new FacilitySettingsItem { Name = "ShowSignaturesForAllVersions" } }
            });

            _docLibraryService.Setup(dl => dl.GetAllPreviousDocuments(It.IsAny<int>())).ReturnsAsync(new List<DocumentHistoryEntity>());

            var doc = await documentService.GetDocument("", 13234, 2832);

            Assert.IsNotNull(doc.DocumentTrailWithSignatures);
            Assert.AreEqual(0, doc.DocumentTrailWithSignatures.Count);
        }

        [TestMethod]
        public async Task DocumentTrailWithSignatures_No_Setting_Test()
        {
            _electronicSignatureRepository.Setup(es => es.GetSignatures(It.IsAny<int>())).ReturnsAsync(new List<ElectronicSignature>
            {
                new ElectronicSignature{ UserNameSignedFirstName = "Steve", UserNameSignedLastName = "Rogers", UserNameSignedCredentials = "MD",  DateSigned = new DateTime(2022, 10, 20, 10, 25, 55), TimeZone = "Eastern Standard Time" },
                new ElectronicSignature{ UserNameSignedFirstName = "Matt", UserNameSignedLastName = "Berry", DateSigned = new DateTime(2022, 10, 25, 9, 15, 55), TimeZone = "Central Standard Time"},
                new ElectronicSignature{ UserNameSignedFirstName = "Randel", UserNameSignedLastName = "Anderson", DateSigned = new DateTime(2022, 10, 26, 15, 25, 55), TimeZone = "Pacific Standard Time"}
            });


            _facilitySettingsInstanceRepository.Setup(f => f.GetCurrentSettings(It.IsAny<int>())).ReturnsAsync(new DocumentEntities.FacilitySettingsInstance
            {
                FacilityID = 2832,
                Recactive = 1,
                FacilityInstanceID = 34521,
                Settings = new List<FacilitySettingsItem> { new FacilitySettingsItem { Name = "" } }
            });

            _docLibraryService.Setup(dl => dl.GetAllPreviousDocuments(It.IsAny<int>())).ReturnsAsync(new List<DocumentHistoryEntity>());

            var doc = await documentService.GetDocument("", 13234, 2832);

            Assert.IsNotNull(doc.DocumentTrailWithSignatures);
            Assert.AreEqual(0, doc.DocumentTrailWithSignatures.Count);
        }

        [TestMethod]
        public async Task DocumentTrailWithSignatures_Not_Signed_CurrentVersion_Test()
        {
            _electronicSignatureRepository.Setup(es => es.GetSignatures(It.IsAny<int>())).ReturnsAsync(new List<ElectronicSignature>
            {
            });


            _facilitySettingsInstanceRepository.Setup(f => f.GetCurrentSettings(It.IsAny<int>())).ReturnsAsync(new DocumentEntities.FacilitySettingsInstance
            {
                FacilityID = 2832,
                Recactive = 1,
                FacilityInstanceID = 34521,
                Settings = new List<FacilitySettingsItem> { new FacilitySettingsItem { Name = FacilitySettingsKeys.ShowSignaturesForAllVersions } }
            });

            _docLibraryService.Setup(dl => dl.GetAllPreviousDocuments(It.IsAny<int>())).ReturnsAsync(new List<DocumentHistoryEntity>());

            var doc = await documentService.GetDocument("", 13234, 2832);

            Assert.IsNotNull(doc.DocumentTrailWithSignatures);
            Assert.AreEqual(0, doc.DocumentTrailWithSignatures.Count);
        }


        [TestMethod]
        public void DocumentAddendums_should_load_1()
        {
            _documentDataContext.Set<Addendum>().AddRange(
                new Addendum() { AddendumId = 1, UserSignedFirstName = "test", Text = "Hello", DocumentId = 13234, Active = true, NPI="test npi", HoursFromPittsburgh=1, TimeZone="est" },
                new Addendum() { AddendumId = 2, UserSignedFirstName = "test2", DocumentId = 13234, Active = false, DateRemoved = DateTime.Now },
                new Addendum() { AddendumId = 3, UserSignedFirstName = "test3", DocumentId = 13234 },
                new Addendum() { AddendumId = 4, UserSignedFirstName = "test4", Text = "Hello", DocumentId = 132345, Active = true }
            );
            _documentDataContext.SaveChangesAsync();
            var addendumRepo = new AddendumRepository(_documentDataContext);
            var newdocumentService = new DocumentService(_mapper, _loggingClient.Object, _facilitySettingsInstanceRepository.Object, _docFacilityOptionRepo.Object, _masterDocRepo.Object, _facilityRepository.Object, host.Object, _config, _electronicSignatureRepository.Object, _docEntityService.Object, _formattingService, _layoutSvc.Object, _docLibraryService.Object, addendumRepo, _reDocLegacyClinicalDocumentService.Object, _VisitSvc.Object);

            _facilitySettingsInstanceRepository.Setup(f => f.GetCurrentSettings(It.IsAny<int>())).ReturnsAsync(new DocumentEntities.FacilitySettingsInstance
            {
                FacilityID = 13234,
                Recactive = 1,
                FacilityInstanceID = 34521,
                Settings = new List<FacilitySettingsItem> { new FacilitySettingsItem { Name = FacilitySettingsKeys.DocumentLocking } }
            });


            var doc = newdocumentService.GetDocument("ArrivalInfoDocument", 13234, 2832, true).Result;

            Assert.IsTrue(doc.Addendums.Any());
            Assert.AreEqual(3, doc.Addendums.Count);
            Assert.AreEqual("test", doc.Addendums[0].UserSignedFirstName);
            Assert.AreEqual("Hello", doc.Addendums[0].Text);
            Assert.AreEqual("test npi", doc.Addendums[0].NPI);
            Assert.AreEqual("est", doc.Addendums[0].TimeZone);
            Assert.AreEqual(1, doc.Addendums[0].HoursFromPittsburgh);
            Assert.IsTrue(doc.Addendums[1].DateRemoved.HasValue);
            Assert.IsFalse(doc.Addendums[1].Active);
        }

        [DataTestMethod]
        [DataRow(7, 4, $"Smith, Bob on 04/17/2023 15:30:19")]
        [DataRow(null, 4, $"Smith, Bob on 04/17/2023 12:30:19")]
        [DataRow(7, null, $"Smith, Bob on 04/17/2023 15:30:19")]
        [DataRow(null, null, $"Smith, Bob on 04/17/2023 08:30:19")]
        public async Task LocalTime_Null_Facility_HourDifferenceBetweenPittsburgh_Test(int? docHoursFromPittsburgh, int? facilityHoursfromPittsburgh, string expectedResult)
        {
            _docEntityService.Setup(e => e.GetDocument(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).ReturnsAsync(
              new DocumentEntities.BaseDocument
              {
                  DocumentType = "ArrivalInfoDocument",
                  Properties = new DocumentEntities.DocumentProperties
                  {
                      DocumentDate = "10/26/2022",
                      FacilityID = 2832,
                      DocumentID = 13234,
                      Patient = new Patient { ID = 1233 },
                      VisitID = 222545,
                      DateAdded = new DateTime(2023, 4, 17, 8, 30, 19),
                      User = new Person(0, "Bob", "Smith"),
                      HoursFromPittsburgh = docHoursFromPittsburgh
                  }
              });
            facility.HourDifferenceBetweenPittsburgh = facilityHoursfromPittsburgh;

           // var newDocumentService = new DocumentService(_mapper, _loggingClient.Object, _facilitySettingsInstanceRepository.Object, _docFacilityOptionRepo.Object, _masterDocRepo.Object, _VisitRepo.Object, _facilityRepository.Object, _codeTableSvc.Object, host.Object, _config, _electronicSignatureRepository.Object, _docEntityService.Object, _formattingService, _layoutSvc.Object, _codeTableRepo.Object, _docLibraryService.Object, _addendumRepository.Object, _reDocLegacyClinicalDocumentService.Object);
            var doc = await documentService.GetDocument("", 13234, 2832);

            Assert.AreEqual(expectedResult, doc.EnteredBy);
        }
    }
}
