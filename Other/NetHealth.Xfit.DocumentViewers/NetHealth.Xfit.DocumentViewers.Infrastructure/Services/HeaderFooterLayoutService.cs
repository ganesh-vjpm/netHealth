using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class HeaderFooterLayoutService: IHeaderFooterLayoutService
    {
        private readonly IDocumentFacilityLayoutRepository _documentLayoutRepo;
        private readonly IFacilityBarCodeRepository _facilityBarCodeRepo;
        public HeaderFooterLayoutService(IDocumentFacilityLayoutRepository docLayoutRepo, IFacilityBarCodeRepository facilitybarCodeRepo)
        {
            _documentLayoutRepo = docLayoutRepo;
            _facilityBarCodeRepo = facilitybarCodeRepo;

        }


        public async Task SetHeaderFooterProperties(BaseDocumentModel doc, DocumentFacilityOptionModel options, ICollection<FacilitySettingsItem> currentSettings, string visitAccountNumber, int? componentofCareId=null)
        {

            var headermodel = new HeaderFooterModel();
            var footermodel = new HeaderFooterModel();
            var header = await _documentLayoutRepo.GetHeader(doc.Properties.FacilityID);
            var footer = await _documentLayoutRepo.GetFooter(doc.Properties.FacilityID);

            if (header?.LeftColumnLayout != null)
            {
                headermodel.LeftColumn = await BuildLayoutModel(doc, options, header.LeftColumnLayout.LayoutControl, currentSettings, visitAccountNumber, componentofCareId);
            }
            if (header?.CenterColumnLayout != null)
            {
                headermodel.CenterColumn = await BuildLayoutModel(doc, options, header.CenterColumnLayout.LayoutControl, currentSettings, visitAccountNumber, componentofCareId);
            }
            if (header?.RightColumnLayout != null)
            {
                headermodel.RightColumn = await BuildLayoutModel(doc, options, header.RightColumnLayout.LayoutControl, currentSettings, visitAccountNumber, componentofCareId);
            }

            if (footer?.LeftColumnLayout != null)
            {
                footermodel.LeftColumn = await BuildLayoutModel(doc, options, footer.LeftColumnLayout.LayoutControl, currentSettings, visitAccountNumber, componentofCareId);
            }
            if (footer?.CenterColumnLayout != null)
            {
                footermodel.CenterColumn = await BuildLayoutModel(doc, options, footer.CenterColumnLayout.LayoutControl, currentSettings, visitAccountNumber, componentofCareId);
            }
            if (footer?.RightColumnLayout != null)
            {
                footermodel.RightColumn = await BuildLayoutModel(doc, options, footer.RightColumnLayout.LayoutControl, currentSettings, visitAccountNumber, componentofCareId);
            }
            doc.HeaderModel.HeaderLayout = headermodel;
            doc.FooterLayout = footermodel;
            return;
        }

        private async Task<LayoutModel> BuildLayoutModel(BaseDocumentModel doc, DocumentFacilityOptionModel options, string layoutName, ICollection<FacilitySettingsItem> currentSettings, string visitAccountNumber, int? componentofCareId)
        {
            var col = new LayoutModel() { IsBlank = true, FacilityId = doc.Properties.FacilityID };
            var layout = MapLayouts(layoutName);

            if (layout == LayoutProperty.Account_Number || layout == LayoutProperty.Patient_Number || layout == LayoutProperty.Form_Label)
            {
                var number = getBarcodeNumber(layout, doc, options, currentSettings,visitAccountNumber);
                if (currentSettings.Any(c => c.Name == "Barcodes") && !string.IsNullOrWhiteSpace(number))
                {
                    var barcode = await _facilityBarCodeRepo.GetBarCode(doc.Properties.FacilityID);
                    if (barcode != null)
                    {
                        col.IsBarcode = true;
                        col.IsBlank = false;
                        col.Barcode = new BarCodeModel()
                        {
                            Height = barcode.Height,
                            Orientation = barcode.Orientation,
                            Type = barcode.Type,
                            Number = number,
                          
                        };

                    }
                }
                else
                {
                    col.Label = number;
                    col.IsLabel = true;
                    col.IsBlank = false;
                }

            }
            else if (layout == LayoutProperty.Facility_Logo)
            {
                col.IsBlank = false;
                col.COCId = componentofCareId;

            }

            return col;
        }

        private string getBarcodeNumber(LayoutProperty layout, BaseDocumentModel doc, DocumentFacilityOptionModel options, ICollection<FacilitySettingsItem> currentSettings, string visitAccountNumber)
        {
            if (layout == LayoutProperty.Account_Number)
            {
                if (currentSettings.Any(c => c.Name == "AccountNumber"))
                {
                    if (currentSettings.Any(c => c.Name == "AutoUpdateAccountNumber"))
                        return visitAccountNumber;
                    return doc.Properties.AccountNumber;
                }
                return string.Empty;
            }
            else if (layout == LayoutProperty.Patient_Number)
            {
                return doc.HeaderModel.PatientHeader.PatientNumber;
            }
            else return options.DocumentLabel;

        }

        private LayoutProperty MapLayouts(string layoutName)
        {
            switch (layoutName)
            {
                case "Blank.ascx":
                    return LayoutProperty.Blank;
                case "FacilityLogo.ascx":
                    return LayoutProperty.Facility_Logo;
                case "FormLabel.ascx":
                    return LayoutProperty.Form_Label;
                case "AccountNumber.ascx":
                    return LayoutProperty.Account_Number;
                case "PatientNumber.ascx":
                    return LayoutProperty.Patient_Number;
                case "PatientSignatureLine.ascx":
                    return LayoutProperty.Patient_Signature_Line;
                case "SignatureLines.ascx":
                    return LayoutProperty.Signature_Lines;
                case "EnteredBy.ascx":
                    return LayoutProperty.Entered_By;
                default: return LayoutProperty.Blank;
            }
        }
    }
}
