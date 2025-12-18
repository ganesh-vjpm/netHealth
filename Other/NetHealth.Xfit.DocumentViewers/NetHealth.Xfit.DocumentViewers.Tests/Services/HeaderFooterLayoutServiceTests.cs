using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Infrastructure;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Tests.Services
{
    
    [TestClass]
    public class HeaderFooterLayoutServiceTests
    {
        private Mock<IDocumentFacilityLayoutRepository> _documentLayoutRepo;
        private Mock<IFacilityBarCodeRepository> _facilityBarCodeRepo;
        private IHeaderFooterLayoutService _layoutSvc;
        private BaseDocumentModel document;
        private DocumentPrintLayoutControls patientNumLayout;
        private DocumentPrintLayoutControls accountNumLayout;
        private DocumentPrintLayoutControls formLabelLayout;
        private DocumentPrintLayoutControls blankLayout;
        private DocumentPrintLayoutControls facilityLogoLayout;

        [TestInitialize]
        public void setup()
        {
            _documentLayoutRepo = new Mock<IDocumentFacilityLayoutRepository>();
            _facilityBarCodeRepo = new Mock<IFacilityBarCodeRepository>();
            document=new BaseDocumentModel() {
                Properties = new DocumentPropertiesModel() {
                    Patient = new PatientModel()
                    {
                        PatientNumber = "101"
                    },
                    AccountNumber = "M103",
                    FacilityID=0
                }, HeaderModel = new HeaderModel() { PatientHeader= new PatientHeaderModel() {
                    AccountNumber = "M103",
                    Patient = new PatientModel()
                    {
                        PatientNumber = "101"
                    },
                } }
            };
            _layoutSvc = new HeaderFooterLayoutService(_documentLayoutRepo.Object, _facilityBarCodeRepo.Object);
            patientNumLayout = new DocumentPrintLayoutControls()
            {
                DocumentPrintLayoutControlID = 1,
                HeaderFooterControl = true,
                LayoutControl = "PatientNumber.ascx",
                Name = "Medical Record Number"
            };
            accountNumLayout = new DocumentPrintLayoutControls()
            {
                DocumentPrintLayoutControlID = 1,
                HeaderFooterControl = true,
                LayoutControl = "AccountNumber.ascx",
                Name = "Account Number"
            };
            formLabelLayout = new DocumentPrintLayoutControls()
            {
                DocumentPrintLayoutControlID = 1,
                HeaderFooterControl = true,
                LayoutControl = "FormLabel.ascx",
                Name = "Form Label"
            };
            blankLayout = new DocumentPrintLayoutControls()
            {
                DocumentPrintLayoutControlID = 1,
                HeaderFooterControl = true,
                LayoutControl = "Blank.ascx",
                Name = "Blank"
            };
            facilityLogoLayout = new DocumentPrintLayoutControls()
            {
                DocumentPrintLayoutControlID = 1,
                HeaderFooterControl = true,
                LayoutControl = "FacilityLogo.ascx",
                Name = "Facility Logo"
            };
        }


        [TestMethod]
        public async Task SetHeaderFooterProperties_should_set_header_footer_with_barcode()
        {
            string expectedType = "test";
            var options = new DocumentFacilityOptionModel() { DocumentLabel="" };

            var currentSettings = new List<FacilitySettingsItem>() { new FacilitySettingsItem { Name= "Barcodes" }, new FacilitySettingsItem {Name= "AccountNumber" } };

            var barcode = new FacilityBarCode() { BarCodeType = 2, FacilityId = 0, Height = 100, Orientation = 90, Type="test" };
            _facilityBarCodeRepo.Setup(b => b.GetBarCode(0)).ReturnsAsync(barcode);

            var headerlayout = new FacilityLayout() {
               LeftColumnLayout = patientNumLayout,  CenterColumnLayout = blankLayout, RightColumnLayout= facilityLogoLayout
            };
            var footerlayout = new FacilityLayout()
            {
                LeftColumnLayout= null, CenterColumnLayout=accountNumLayout, RightColumnLayout=formLabelLayout
            };

            _documentLayoutRepo.Setup(f => f.GetHeader(0)).ReturnsAsync(headerlayout);
            _documentLayoutRepo.Setup(f => f.GetFooter(0)).ReturnsAsync(footerlayout);
     
          await  _layoutSvc.SetHeaderFooterProperties(document, options, currentSettings, string.Empty);

            Assert.IsNotNull(document.HeaderModel.HeaderLayout);
            Assert.IsNotNull(document.HeaderModel.HeaderLayout.LeftColumn);
            Assert.IsNotNull(document.HeaderModel.HeaderLayout.CenterColumn);
            Assert.IsNotNull(document.HeaderModel.HeaderLayout.RightColumn);

            Assert.IsFalse(document.HeaderModel.HeaderLayout.LeftColumn.IsBlank);
            Assert.IsNotNull(document.HeaderModel.HeaderLayout.LeftColumn.Barcode);
            Assert.AreEqual(document.HeaderModel.PatientHeader.PatientNumber, document.HeaderModel.HeaderLayout.LeftColumn.Barcode.Number);
            Assert.AreEqual(expectedType, document.HeaderModel.HeaderLayout.LeftColumn.Barcode.Type);
         

            Assert.IsTrue(document.HeaderModel.HeaderLayout.CenterColumn.IsBlank);

            Assert.IsFalse(document.HeaderModel.HeaderLayout.RightColumn.IsBlank);
            Assert.IsNull(document.HeaderModel.HeaderLayout.RightColumn.Barcode);
            Assert.IsFalse(document.HeaderModel.HeaderLayout.RightColumn.IsLabel);
            Assert.AreEqual(0,document.HeaderModel.HeaderLayout.RightColumn.FacilityId);

            Assert.IsNotNull(document.FooterLayout);
            Assert.IsNull(document.FooterLayout.LeftColumn);
            Assert.IsNotNull(document.FooterLayout.CenterColumn);
            Assert.IsNotNull(document.FooterLayout.RightColumn);

            Assert.IsFalse(document.FooterLayout.CenterColumn.IsBlank);
            Assert.AreEqual(document.Properties.AccountNumber, document.FooterLayout.CenterColumn.Barcode.Number);
            Assert.AreEqual(expectedType, document.FooterLayout.CenterColumn.Barcode.Type);
           

            Assert.IsFalse(document.FooterLayout.RightColumn.IsBlank);
            Assert.IsNull(document.FooterLayout.RightColumn.Barcode);
            Assert.IsTrue(document.FooterLayout.RightColumn.IsLabel);
            Assert.AreEqual(options.DocumentLabel, document.FooterLayout.RightColumn.Label);
        }


        [TestMethod]
        public async Task SetHeaderFooterProperties_should_set_header_footer_without_barcodes_setting_not_set()
        {
            var options = new DocumentFacilityOptionModel() { DocumentLabel = "Hello" };

            var currentSettings = new List<FacilitySettingsItem>() {};

            var barcode = new FacilityBarCode() { BarCodeType = 2, FacilityId = 0, Height = 100, Orientation = 90 };
            _facilityBarCodeRepo.Setup(b => b.GetBarCode(0)).ReturnsAsync(barcode);

            


            var headerlayout = new FacilityLayout()
            {
                LeftColumnLayout = patientNumLayout,
                CenterColumnLayout = blankLayout,
                RightColumnLayout = facilityLogoLayout
            };
            var footerlayout = new FacilityLayout()
            {
                LeftColumnLayout = null,
                CenterColumnLayout = accountNumLayout,
                RightColumnLayout = formLabelLayout
            };

            _documentLayoutRepo.Setup(f => f.GetHeader(0)).ReturnsAsync(headerlayout);
            _documentLayoutRepo.Setup(f => f.GetFooter(0)).ReturnsAsync(footerlayout);

           await _layoutSvc.SetHeaderFooterProperties(document, options, currentSettings, string.Empty);

            Assert.IsNotNull(document.HeaderModel.HeaderLayout);
            Assert.IsNotNull(document.HeaderModel.HeaderLayout.LeftColumn);
            Assert.IsNotNull(document.HeaderModel.HeaderLayout.CenterColumn);
            Assert.IsNotNull(document.HeaderModel.HeaderLayout.RightColumn);

            Assert.IsFalse(document.HeaderModel.HeaderLayout.LeftColumn.IsBlank);
            Assert.IsNull(document.HeaderModel.HeaderLayout.LeftColumn.Barcode);
            Assert.AreEqual(document.HeaderModel.PatientHeader.PatientNumber, document.HeaderModel.HeaderLayout.LeftColumn.Label);
            Assert.IsTrue(document.HeaderModel.HeaderLayout.LeftColumn.IsLabel);

            Assert.IsTrue(document.HeaderModel.HeaderLayout.CenterColumn.IsBlank);

            Assert.IsFalse(document.HeaderModel.HeaderLayout.RightColumn.IsBlank);
            Assert.IsNull(document.HeaderModel.HeaderLayout.RightColumn.Barcode);
            Assert.IsFalse(document.HeaderModel.HeaderLayout.RightColumn.IsLabel);
            Assert.AreEqual(0, document.HeaderModel.HeaderLayout.RightColumn.FacilityId);

            Assert.IsNotNull(document.FooterLayout);
            Assert.IsNull(document.FooterLayout.LeftColumn);
            Assert.IsNotNull(document.FooterLayout.CenterColumn);
            Assert.IsNotNull(document.FooterLayout.RightColumn);

            Assert.IsFalse(document.FooterLayout.CenterColumn.IsBlank);
            Assert.AreEqual(string.Empty, document.FooterLayout.CenterColumn.Label);
            Assert.IsTrue(document.FooterLayout.CenterColumn.IsLabel);

            Assert.IsFalse(document.FooterLayout.RightColumn.IsBlank);
            Assert.IsNull(document.FooterLayout.RightColumn.Barcode);
            Assert.IsTrue(document.FooterLayout.RightColumn.IsLabel);
            Assert.AreEqual(options.DocumentLabel, document.FooterLayout.RightColumn.Label);
        }

        [TestMethod]
        public async Task SetHeaderFooterProperties_should_set_header_footer_without_barcodes_no_number()
        {
            var options = new DocumentFacilityOptionModel() { DocumentLabel = "Hello" };

            var currentSettings = new List<FacilitySettingsItem>() { new FacilitySettingsItem { Name = "Barcodes" } };

            var barcode = new FacilityBarCode() { BarCodeType = 2, FacilityId = 0, Height = 100, Orientation = 90 };
            _facilityBarCodeRepo.Setup(b => b.GetBarCode(0)).ReturnsAsync(barcode);


            document.Properties.Patient.PatientNumber = "";
            document.HeaderModel.PatientHeader.Patient.PatientNumber = "";
            var headerlayout = new FacilityLayout()
            {
                LeftColumnLayout = patientNumLayout,
                CenterColumnLayout = null,
                RightColumnLayout = null
            };
         

            _documentLayoutRepo.Setup(f => f.GetHeader(0)).ReturnsAsync(headerlayout);
        
           await _layoutSvc.SetHeaderFooterProperties(document, options, currentSettings, string.Empty);

            Assert.IsNotNull(document.HeaderModel.HeaderLayout);
            Assert.IsNotNull(document.HeaderModel.HeaderLayout.LeftColumn);
            Assert.IsNull(document.HeaderModel.HeaderLayout.CenterColumn);
            Assert.IsNull(document.HeaderModel.HeaderLayout.RightColumn);

            Assert.IsFalse(document.HeaderModel.HeaderLayout.LeftColumn.IsBlank);
            Assert.IsNull(document.HeaderModel.HeaderLayout.LeftColumn.Barcode);
            Assert.AreEqual(document.HeaderModel.PatientHeader.PatientNumber, document.HeaderModel.HeaderLayout.LeftColumn.Label);
            Assert.IsTrue(document.HeaderModel.HeaderLayout.LeftColumn.IsLabel);

            Assert.IsNotNull(document.FooterLayout);
            Assert.IsNull(document.FooterLayout.LeftColumn);
            Assert.IsNull(document.FooterLayout.CenterColumn);
            Assert.IsNull(document.FooterLayout.RightColumn);
        }

        [TestMethod]
        public async Task SetHeaderFooterProperties_should_set_visit_accountnumber()
        {
            var options = new DocumentFacilityOptionModel() { DocumentLabel = "Hello" };

            var currentSettings = new List<FacilitySettingsItem>() { new FacilitySettingsItem { Name = "Barcodes" }, new FacilitySettingsItem { Name = "AccountNumber" }, new FacilitySettingsItem { Name = "AutoUpdateAccountNumber" } };

            var barcode = new FacilityBarCode() { BarCodeType = 2, FacilityId = 0, Height = 100, Orientation = 90 };
            _facilityBarCodeRepo.Setup(b => b.GetBarCode(0)).ReturnsAsync(barcode);


          

            var headerlayout = new FacilityLayout()
            {
                LeftColumnLayout = accountNumLayout,
                CenterColumnLayout = null,
                RightColumnLayout = null
            };


            _documentLayoutRepo.Setup(f => f.GetHeader(0)).ReturnsAsync(headerlayout);

            await _layoutSvc.SetHeaderFooterProperties(document, options, currentSettings, "12345");

            Assert.IsNotNull(document.HeaderModel.HeaderLayout);
            Assert.IsNotNull(document.HeaderModel.HeaderLayout.LeftColumn);
            Assert.IsNull(document.HeaderModel.HeaderLayout.CenterColumn);
            Assert.IsNull(document.HeaderModel.HeaderLayout.RightColumn);

            Assert.IsFalse(document.HeaderModel.HeaderLayout.LeftColumn.IsBlank);
            Assert.IsNotNull(document.HeaderModel.HeaderLayout.LeftColumn.Barcode);
            Assert.AreEqual("12345", document.HeaderModel.HeaderLayout.LeftColumn.Barcode.Number);
            Assert.IsFalse(document.HeaderModel.HeaderLayout.LeftColumn.IsLabel);

            Assert.IsNotNull(document.FooterLayout);
            Assert.IsNull(document.FooterLayout.LeftColumn);
            Assert.IsNull(document.FooterLayout.CenterColumn);
            Assert.IsNull(document.FooterLayout.RightColumn);
        }

    }
}
