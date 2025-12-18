using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.SureScriptsMessaging.Business;
using NetHealth.WoundExpert.SureScriptsMessaging;
using System.Web.Script.Serialization;
using NetHealth.WoundExpert.SureScriptsMessaging.TO;
using NetHealth.WoundExpert.Legacy.SessionManagement;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;
using NetHealth.WoundExpert.Business.Interfaces;


public partial class DocumentViewers_PrescriptionDocumentViewer : DocumentViewer<PrescriptionDocument>, IDocumentPropertiesViewer, IElectronicSignatureViewer, INotesViewer
{
    protected List<Medication> _MainMedicationList;
    protected List<Medication> PatientMedicationList;
    protected List<PhysicianOrdersCategoryItem> _MainStepList;
    protected List<PhysicianOrdersDocument.Product> _MainProductList;
    protected List<Service> _MainAncillaryStepList;

    protected List<Allergy> _AllergyList;
    protected bool _ShowAllergies;

    protected PatientDocument _Patient;
    protected PhysicianTO _Physician;
    protected PhysicianTO _SupervisingPhysician = new PhysicianTO();
    protected FacilityTO _Facility;
    protected string _PhysicianTitle;
    protected string _SupervisingPhysicianTitle = "";
    bool showSignatureLine = false;
    protected bool _showSupervisingPhysicianSection = false;

    public bool ShowLicenseNumber { get; set; }
    [SetterProperty]
    public IePrescriptionService _ePrescriptionService { get; set; }
    [SetterProperty]
    public ISureScriptsLegacyConversion _sureScriptsLegacyConversion { get; set; }
    [SetterProperty]
    public ILoggingService _loggingService { get;set;}
    [SetterProperty]
    public IPharmacyService _pharmacyService { get; set; }

    [SetterProperty]
    public IFeatureToggleService _featureToggleService { get; set; }

    [SetterProperty]
    public IVisitService _visitService { get; set; }

    [SetterProperty]
    public IDocumentLibraryService _documentLibraryService { get; set; }

    [SetterProperty]
    public IPhysicianService _physicianService { get; set; }
    [SetterProperty]
    public ICodeTableService _codeTableService { get; set; }
    [SetterProperty]
    public IMedicationService _medicationService { get; set; }

    [SetterProperty]
    public IMedicationUIService MedicationUIService { get; set; }
    [SetterProperty]
    public IFacilityService _facilityService { get; set; }
    public override void RenderViewer()
    {
        CreateAllergyList(Document);

        if (!IsPostBack)
        {
            var facility = _facilityService.GetFacility(CurrentFacility.FacilityID);
            if (facility.FacilityAddress.State == "WA")
            {
                showSignatureLine = true;
            }

            if (Document.DocumentID.HasValue)
            {
                SetupDetailsView();
            }
            else
            {
                rptPhysicianOrders.Visible = false;
                rptMedications.Visible = false;
            }
        }
    }

    public override string WrapperCssClass
    {
        get
        {
            return "PatientDeliverableFontWrapper";
        }
    }

    private void SetupDetailsView()
    {
        if (Document.PatientID.HasValue)
            _Patient = DocumentLibrary.Find<PatientDocument>(Document.PatientID.Value);

        if (Document.Properties.Physician.ID.HasValue)
            _Physician = _physicianService.GetPhysicianToById(Document.Properties.FacilityID, Document.Properties.Physician.ID.Value);
        else
        {
            _Physician = new PhysicianTO();
        }

        _Facility = _facilityService.GetFacility(Document.Properties.FacilityID);

        if (_Physician.PhysicianTitle.HasValue)
        {
            _PhysicianTitle = _codeTableService.GetCodeValue("PhysicianTitle", _Physician.PhysicianTitle, CurrentFacility.FacilityID);
        }
        else
        {
            _PhysicianTitle = "";
        }

        int? supervisingID = null;

        if (Document.Properties.SupervisingPhysician.ID.HasValue)
            supervisingID = Document.Properties.SupervisingPhysician.ID.Value;
        else if (Document.Properties.ParentDocumentID.HasValue)
        {
            PhysicianOrdersDocument physOrdersDoc = _documentLibraryService.Load<PhysicianOrdersDocument>(Document.Properties.ParentDocumentID.Value);
            supervisingID = physOrdersDoc.Properties.SupervisingPhysician.ID.HasValue ? physOrdersDoc.Properties.SupervisingPhysician.ID.Value : (int?)null;
        }

        if (supervisingID.HasValue)
        {
            _SupervisingPhysician = _physicianService.GetPhysicianToById(Document.Properties.FacilityID, supervisingID.Value);
            _SupervisingPhysicianTitle = _codeTableService.GetCodeValue("PhysicianTitle", _SupervisingPhysician.PhysicianTitle, CurrentFacility.FacilityID);
            _showSupervisingPhysicianSection = true;
        }

        _MainStepList = Document.PhysicianOrders;
        List<PhysicianOrdersCategoryItem> _MainGroupList = new List<PhysicianOrdersCategoryItem>();
        _MainMedicationList = Document.Medications;

        PatientMedicationList = new List<Medication>();


        int admissionID = Admission.GetCurrentAdmissionIDForPatient(Document.PatientID.Value);
        PatientMedicationList = PatientDocument.GetPatientMedications(admissionID);

        List<int> patientMedicationIDs = new List<int>();
        patientMedicationIDs.AddRange(Document.Medications.Where(m=>m.PatientMedicationID.HasValue).Select(x => x.PatientMedicationID.Value).ToList());
        JavaScriptSerializer jsonSerializer = new JavaScriptSerializer();

        Page.ClientScript.RegisterStartupScript(this.GetType(), "patientMedicationIDs", "patientMedicationIDs =" + jsonSerializer.Serialize(patientMedicationIDs), true);

        _ShowAllergies = true;

        _MainAncillaryStepList = Document.AncillaryServices;

        _MainProductList = Document.Products;

        foreach (var product in _MainProductList)
        {
            StringBuilder productDetails = new StringBuilder();
            productDetails.AppendFormat("<ul style='padding-left:10px;'>");

            if (product.SelectedDetails.AllowSubstituteEnabled == true)
            {
                productDetails.AppendFormat("<li>May use substitute within the prescribed product category");
                if (product.SelectedDetails.PrescribedProductCategory.HasValue())
                {
                    if (product.SelectedDetails.PrescribedProductCategory != "Other")
                    {
                        productDetails.AppendFormat(" (" + product.SelectedDetails.PrescribedProductCategory + ")");
                    }
                    else if (product.SelectedDetails.PrescribedProductCategoryOtherText.HasValue())
                    {
                        productDetails.AppendFormat(" (" + product.SelectedDetails.PrescribedProductCategoryOtherText.Sanitize() + ")");
                    }
                }
                productDetails.AppendFormat("</li>");
            }

            if (product.SelectedDetails.Frequency.HasValue())
            {
                if (product.SelectedDetails.Frequency == "Other" && product.SelectedDetails.FrequencyOtherText.HasValue())
                {
                    productDetails.AppendFormat("<li>Frequency: {0}</li>", product.SelectedDetails.FrequencyOtherText);
                }
                else
                {
                    productDetails.AppendFormat("<li>Frequency: {0}</li>", product.SelectedDetails.Frequency);
                }
            }

            if (product.SelectedDetails.Duration.HasValue())
            {
                if (product.SelectedDetails.Duration == "Other" && product.SelectedDetails.DurationOtherText.HasValue())
                {
                    productDetails.AppendFormat("<li>Duration: {0}</li>", product.SelectedDetails.DurationOtherText);
                }
                else
                {
                    productDetails.AppendFormat("<li>Duration: {0}</li>", product.SelectedDetails.Duration);
                }
            }

            if (product.SelectedDetails.PrescriptionQuantity.HasValue)
            {
                productDetails.AppendFormat("<li>Quantity: {0}</li>", product.SelectedDetails.PrescriptionQuantity.ToString());

                if (product.SelectedDetails.ICD9 != null && product.SelectedDetails.ICD9.ICD9Code.HasValue())
                {
                    productDetails.AppendFormat("<li>");

                    productDetails.AppendFormat("Prescription for ICD-9: {0}", product.SelectedDetails.ICD9.ICD9Code);

                    if (product.SelectedDetails.ICD9.Description.HasValue())
                    {
                        productDetails.AppendFormat(" - {0}", product.SelectedDetails.ICD9.Description);
                    }

                    productDetails.AppendFormat("</li>");
                }

                if (product.SelectedDetails.ICD10 != null && product.SelectedDetails.ICD10.ICD10Code.HasValue())
                {
                    productDetails.AppendFormat("<li>");

                    productDetails.AppendFormat("Prescription for ICD-10: {0}", product.SelectedDetails.ICD10.ICD10Code);

                    if (product.SelectedDetails.ICD10.Description.HasValue())
                    {
                        productDetails.AppendFormat(" - {0}", product.SelectedDetails.ICD10.Description);
                    }

                    productDetails.AppendFormat("</li>");
                }
            }

            productDetails.AppendFormat("</ul>");

            PhysicianOrdersCategoryItem itemtoAdd = new PhysicianOrdersCategoryItem();
            if (product.SelectedDetails.Size.HasValue())
            {
                itemtoAdd.FacilityCategoryItemText = product.ProductName + " - " + product.SelectedDetails.Size;
            }
            else
            {
                itemtoAdd.FacilityCategoryItemText = product.ProductName;
            }
            itemtoAdd.Description = productDetails.ToString();
            _MainStepList.Add(itemtoAdd);
        }

        rptPhysicianOrders.DataSource = _MainStepList;
        rptPhysicianOrders.DataBind();

        rptAncillaryServices.DataSource = _MainAncillaryStepList;
        rptAncillaryServices.DataBind();

        rptMedications.DataSource = _MainMedicationList;
        rptMedications.DataBind();
    }

    #region List Creation

    public void CreateAllergyList(PrescriptionDocument document)
    {
        _AllergyList = new List<Allergy>();

        List<Allergy> allergies = PatientDocument.GetAllergies(document.PatientID.Value, document.Properties.DocumentDateTime).Where(allergy => allergy.IsActive).ToList();
        if (allergies.Count > 0)
        {
            //sort allergies by severity

            _AllergyList.AddRange(allergies.Where(allergy => allergy.Severity.ToLower() == "severe").Select(allergy => allergy));
            _AllergyList.AddRange(allergies.Where(allergy => allergy.Severity.ToLower() == "moderate").Select(allergy => allergy));
            _AllergyList.AddRange(allergies.Where(allergy => allergy.Severity.ToLower() == "mild").Select(allergy => allergy));
            _AllergyList.AddRange(allergies.Where(allergy => String.IsNullOrEmpty(allergy.Severity)).Select(allergy => allergy));
        }
    }

    #endregion

    #region Data Binding Events

    protected void rptAncillaryServices_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {

            Service StepData = (Service)e.Item.DataItem;

            Label _chkItem = (Label)e.Item.FindControl("chkItem");
            Label _lblLOINCLongName = (Label)e.Item.FindControl("lblLOINCLongName");
            Label _lblLOINCLongNameText = (Label)e.Item.FindControl("lblLOINCLongNameText");
            Label _lblLOINCCommonName = (Label)e.Item.FindControl("lblLOINCCommonName");
            Label _lblLOINCCommonNameText = (Label)e.Item.FindControl("lblLOINCCommonNameText");
            Label _lblLOINCNumber = (Label)e.Item.FindControl("lblLOINCNumber");
            Label _lblLOINCNumberText = (Label)e.Item.FindControl("lblLOINCNumberText");
            if (StepData.LOINCNum.HasValue())
            {
                _lblLOINCNumber.Text = "&nbsp;&nbsp;LOINC Number:";
                if (StepData.EnteredText.Trim() == StepData.LOINCLongName.Trim())
                {
                    _lblLOINCLongName.Visible = false;
                    _lblLOINCLongNameText.Visible = false;
                    _chkItem.Text = StepData.LOINCLongName.Trim();
                    _lblLOINCCommonName.Text = "&nbsp;&nbsp;Common Name:";
                }
                else
                {
                    _lblLOINCCommonName.Visible = false;
                    _lblLOINCCommonNameText.Visible = false;
                    _chkItem.Text = StepData.LOINCCommonName.Trim();
                    _lblLOINCLongName.Text = "&nbsp;&nbsp;LOINC Name:";
                }
            }
            else
            {
                _lblLOINCLongName.Visible = false;
                _lblLOINCLongNameText.Visible = false;
                _lblLOINCCommonName.Visible = false;
                _lblLOINCCommonNameText.Visible = false;
                _lblLOINCNumber.Visible = false;
                _lblLOINCNumberText.Visible = false;
                _chkItem.Text = (StepData.EnteredText.Equals(string.Empty)) ? StepData.Title : StepData.EnteredText;
            }
            _chkItem.Attributes["style"] = "font-weight: bold;";

            //if (!string.IsNullOrEmpty(StepData.EnteredText))
            //  ((Label)e.Item.FindControl("txtItem")).Text = " - " + StepData.EnteredText;

            if (StepData.PhysicianOrdersText.HasValue())
                ((Label)e.Item.FindControl("txtItem")).Text = " - " + StepData.PhysicianOrdersText;
            if (StepData.ICD9Code.HasValue())
                ((Label)e.Item.FindControl("txtItem")).Text += string.Format(" (Prescription for ICD-9 {0} - {1}", StepData.ICD9Code, StepData.ICD9Description);
            if (StepData.ICD10Code.HasValue() && StepData.ICD9Code.HasValue())
            {
                ((Label)e.Item.FindControl("txtItem")).Text += "; ICD-10 " + StepData.ICD10Code + " - " + StepData.ICD10Description + ")";
            }
            else if (StepData.ICD10Code.HasValue())
            {
                ((Label)e.Item.FindControl("txtItem")).Text += " (Prescription for ICD-10 " + StepData.ICD10Code + " - " + StepData.ICD10Description + ")";
            }
            if (StepData.ICD9Code.HasValue() && !StepData.ICD10Code.HasValue())
            {
                ((Label)e.Item.FindControl("txtItem")).Text += ")";
            }


            if (!CurrentFacility.Settings.HasSetting("ShowDEANumberOnPrescriptions"))
                e.Item.FindControl("trDEANumber").Visible = false;

            if (!CurrentFacility.Settings.HasSetting("PhysicianLicenseNumber"))
                e.Item.FindControl("trLicenseNumber").Visible = false;

            //Bind Esignatures List;
            Repeater _rptEsigs = (Repeater)e.Item.FindControl("rptESigs");
            if (Document.GetSignatures().Count > 0)  //_FormInstance.ElectronicSignatures.Count > 0)
            {

                _rptEsigs.DataSource = Document.GetSignatures();
                _rptEsigs.DataBind();
            }
            else
                _rptEsigs.Visible = false;

            // Build out allergies list
            Label _lblAllergies = (Label)e.Item.FindControl("lblAllergies");
            if (_AllergyList.Count > 0)
                _lblAllergies.Text = string.Join(", ", _AllergyList.Select(a => a.AllergyDescription));
            else
                _lblAllergies.Visible = false;


            //we're on the last physician order.  
            if (_MainAncillaryStepList.IndexOf(StepData) == _MainAncillaryStepList.Count - 1)
            {
                //Nothing follows this one.
                if (_MainMedicationList.Count == 0)
                    e.Item.FindControl("divPageBreak").Visible = false;
            }
        }
    }

    protected void rptPhysicianOrders_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            PhysicianOrdersCategoryItem StepData = (PhysicianOrdersCategoryItem)e.Item.DataItem;
            Label _chkItem = (Label)e.Item.FindControl("chkItem");

            _chkItem.Text = StepData.FacilityCategoryItemText;
            _chkItem.Attributes["style"] = "font-weight: bold;";
            if (StepData.Description.HasValue())
                ((Label)e.Item.FindControl("txtItem")).Text = " - " + StepData.Description;
            if (StepData.ICD9Code.HasValue())
                ((Label)e.Item.FindControl("txtItem")).Text += string.Format(" (Prescription for ICD-9 {0} - {1}", StepData.ICD9Code, StepData.ICD9Description);
            if (StepData.ICD10Code.HasValue() && StepData.ICD9Code.HasValue())
            {
                ((Label)e.Item.FindControl("txtItem")).Text += "; ICD-10 " + StepData.ICD10Code + " - " + StepData.ICD10Description + ")";
            }
            else if (StepData.ICD10Code.HasValue())
            {
                ((Label)e.Item.FindControl("txtItem")).Text += " (Prescription for ICD-10 " + StepData.ICD10Code + " - " + StepData.ICD10Description + ")";
            }
            if (StepData.ICD9Code.HasValue() && !StepData.ICD10Code.HasValue())
            {
                ((Label)e.Item.FindControl("txtItem")).Text += ")";
            }


            if (!CurrentFacility.Settings.HasSetting("ShowDEANumberOnPrescriptions"))
                e.Item.FindControl("trDEANumber").Visible = false;

            if (!CurrentFacility.Settings.HasSetting("PhysicianLicenseNumber"))
                e.Item.FindControl("trLicenseNumber").Visible = false;

            //Bind Esignatures List;

            Repeater _rptEsigs = (Repeater)e.Item.FindControl("rptESigs");
            if (Document.GetSignatures().Count > 0)
            {
                _rptEsigs.DataSource = Document.GetSignatures();
                _rptEsigs.DataBind();
            }
            else
                _rptEsigs.Visible = false;

            // Build out allergies list
            Label _lblAllergies = (Label)e.Item.FindControl("lblAllergies");
            if (_AllergyList.Count > 0)
                _lblAllergies.Text = string.Join(", ", _AllergyList.Select(a => a.AllergyDescription));
            else
                _lblAllergies.Visible = false;

            //we're on the last physician order.
            if (_MainStepList.IndexOf(StepData) == _MainStepList.Count - 1)
            {
                //Nothing follows this one.
                if (_MainMedicationList.Count == 0 && _MainAncillaryStepList.Count == 0)
                    e.Item.FindControl("divPageBreak").Visible = false;
            }
        }
    }

    protected void rptMedications_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            int timeDifference = SessionFactory.GetSessionManager().HourDifferenceBetweenPittsburgh;

            if (!CurrentFacility.Settings.HasSetting("ShowDEANumberOnPrescriptions"))
                e.Item.FindControl("trDEANumber").Visible = false;

            if (!CurrentFacility.Settings.HasSetting("PhysicianLicenseNumber"))
                e.Item.FindControl("trLicenseNumber").Visible = false;

            //Bind Esignatures List;
            Repeater _rptEsigs = (Repeater)e.Item.FindControl("rptESigs");
            if (Document.GetSignatures().Count > 0)
            {
                _rptEsigs.DataSource = Document.GetSignatures();
                _rptEsigs.DataBind();
            }
            else
                _rptEsigs.Visible = false;

            // Build out allergies list
            Label _lblAllergies = (Label)e.Item.FindControl("lblAllergies");
            if (_AllergyList.Count > 0)
                _lblAllergies.Text = string.Join(", ", _AllergyList.Select(a => a.AllergyDescription));
            else
                _lblAllergies.Visible = false;

            Medication currentMedication = (Medication)e.Item.DataItem;

            HtmlGenericControl EPCSWatermark = (HtmlGenericControl)e.Item.FindControl("EPCSWatermark");

            Medication med = null;
            if (PatientMedicationList.Any())
            {
                med = PatientMedicationList.FirstOrDefault(x => x.MedicationID == currentMedication.MedicationID);
            }

            if (currentMedication.EPrescribe.HasValue && !currentMedication.EPrescribe.Value)
            {
                //Only show signature line for non eprescribe medications
                ((System.Web.UI.HtmlControls.HtmlTable)e.Item.FindControl("tblSignatureLine")).Visible = showSignatureLine;
            }

            //if the substance was already printed once, show the watermark
            if (med != null && med.LastPrintedDate.HasValue)
            {
                EPCSWatermark.Visible = true;
            }
            else
            {
                EPCSWatermark.Visible = false;
            }

            //if the medication was eprescribed and eprescribed successfully, show a water mark
            if (currentMedication.EPrescribe.HasValue && currentMedication.EPrescribe.Value && currentMedication.SureScriptsMessageID.HasValue)
            {
                var msg = _ePrescriptionService.GetMessageMetadataForInbox(currentMedication.SureScriptsMessageID.Value, CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;
                if (msg == null)
                    msg = SureScripts.GetMessage(currentMedication.SureScriptsMessageID.Value);

                if (msg == null)
                {
                    _loggingService.LogError($"msg is null for messageid: {currentMedication.SureScriptsMessageID.Value} ", "BuildFormWithSureScriptsData", CurrentUser, CurrentFacility.FacilityID);

                }

                if (msg != null && msg.Status.HasValue && msg.Status == SureScriptsMessageStatus.Verified)
                {
                    EPCSWatermark.Visible = true;
                }
                else if (msg != null && msg.Status.HasValue && msg.Status == SureScriptsMessageStatus.Error)
                {
                    HtmlGenericControl spnEPCSFailed = (HtmlGenericControl)e.Item.FindControl("spnEPCSFailed");
                    
                    if (currentMedication.PharmacyNCPDPID.HasValue())
                    {
                        var pharmacy = Methods.GetAsyncResult(() => _pharmacyService.GetPharmacy(currentMedication.PharmacyNCPDPID, CurrentFacility.FacilityID));

                        if (!string.IsNullOrWhiteSpace(pharmacy?.Name))
                        {
                            spnEPCSFailed.InnerHtml = "Original electronic transmission attempt to " + pharmacy.Name + " on "
                              + msg.StatusDate.Value.AddHours(timeDifference).ToString("M/dd/yyyy")
                              + " at "
                              + msg.StatusDate.Value.AddHours(timeDifference).ToString(SessionFactory.GetSessionManager().TimeDisplayFormat)
                              + " failed.";
                        }
                    }
                    else
                    {
                        spnEPCSFailed.InnerHtml = "Original transmission attempt failed.";
                    }
                    spnEPCSFailed.Visible = true;
                }
                else
                {
                    EPCSWatermark.Visible = false;
                }
            }

            //get the rx reference number if this is from surescripts
            if (currentMedication.SureScriptsMessageID.HasValue)
            {
                var refNumber = string.Empty;
                              
                var surescriptsMsg = _ePrescriptionService.GetMessageMetadataForInbox(currentMedication.SureScriptsMessageID.Value,CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;
                if (surescriptsMsg == null || (surescriptsMsg != null && surescriptsMsg.MessageID == null))
                    surescriptsMsg = SureScripts.GetMessage(currentMedication.SureScriptsMessageID.Value);

                if (surescriptsMsg == null)
                {
                    _loggingService.LogError($"msg is null for messageid: {currentMedication.SureScriptsMessageID.Value} ", "BuildFormWithSureScriptsData", CurrentUser,CurrentFacility.FacilityID);

                }
                try
                {               
                    var ssMsg = _sureScriptsLegacyConversion.GetMessageForInbox(surescriptsMsg.MessageID.Value, CurrentUser.UserID, CurrentFacility.FacilityID);
                    refNumber = ssMsg?.RxReferenceNumber;
                    var found = ssMsg?.MessageId != null;
                    
                    if (!found)
                         refNumber = new MessageProxy().DigestMessage(surescriptsMsg.Message)?.RxReferenceNumber;

                    ((Label)e.Item.FindControl("lblRxReferenceNumber")).Text = refNumber ?? string.Empty;
                }
                catch (Exception x)
                {
                    _loggingService.LogError(x,"Prescription document Viewer Item Databound", CurrentUser, CurrentFacility.FacilityID);
                }
            }
            else if (currentMedication.RxReferenceNumber.HasValue())
            {
                ((Label)e.Item.FindControl("lblRxReferenceNumber")).Text = currentMedication.RxReferenceNumber;
            }
            else
            {
                ((HtmlTableRow)e.Item.FindControl("trRxReferenceNumber")).Visible = false;
            }

            //Bind the One Time Use or Administered At Facility cell
            Label lblOneTimeAdministered = (Label)e.Item.FindControl("lblOneTimeAdministered");
            Label lblOneTimeAdministeredYesNo = (Label)e.Item.FindControl("lblOneTimeAdministeredYesNo");
            System.Web.UI.HtmlControls.HtmlTableRow trAdministeredTimes = (System.Web.UI.HtmlControls.HtmlTableRow)e.Item.FindControl("trAdministeredTimes");

            if (currentMedication.OneTimeUse.HasValue)
            {
                lblOneTimeAdministered.Text = "One Time Use:";
                lblOneTimeAdministeredYesNo.Text = NetHealth.WoundExpert.Common.Formatting.NullableBoolToYesNo(currentMedication.OneTimeUse);
                trAdministeredTimes.Visible = false;
            }
            else
            {
                lblOneTimeAdministered.Text = "Administered at Facility:";
                if (currentMedication.AdministeredAtFacility == null)
                    lblOneTimeAdministeredYesNo.Text = "No";
                else
                    lblOneTimeAdministeredYesNo.Text = NetHealth.WoundExpert.Common.Formatting.NullableBoolToYesNo(currentMedication.AdministeredAtFacility);
                trAdministeredTimes.Visible = Convert.ToBoolean(currentMedication.AdministeredAtFacility);
            }

            //TODO : Document Why 2.  I forget. 
            if (_MainMedicationList.IndexOf(currentMedication) == _MainMedicationList.Count - 1 || (_MainMedicationList.Count < 2))
                e.Item.FindControl("divPageBreak").Visible = false;

            //display unit of measure
            if (currentMedication.UnitOfMeasure.HasValue())
            {
                var UOMDescription = GetSureScriptsUnitsOfMeasureDescription(currentMedication.UnitOfMeasure);
                ((Label)e.Item.FindControl("lblUnitOfMeasure")).Text = (UOMDescription.HasValue() ? UOMDescription + "(s)" : "");
            }

            HtmlTableRow trPrescriptionControlNumber = (HtmlTableRow)e.Item.FindControl("trPrescriptionControlNumber");
            if (currentMedication.Prescription && currentMedication.PrescriptionControlNumber.HasValue())
            {
                trPrescriptionControlNumber.Visible = true;
            }
            else
            {
                trPrescriptionControlNumber.Visible = false;
            }
        }
    }

    private string GetSureScriptsUnitsOfMeasureDescription(string code)
    {
        var uom = Methods.GetAsyncResult(()=> MedicationUIService.GetSureScriptsUnitsOfMeasureDictionary(CurrentUser, CurrentFacility));
        if (uom.Keys.Contains(code))
            return uom[code];
        else
            return "";
    }

    #endregion


    #region Format Helpers

    protected static string FormatHeaderDate(object sender)
    {
        string returnValue = "&nbsp;";
        try
        {
            DateTime? dt = Formatting.ToNullableDateTime(sender);
            if (dt.HasValue)
                returnValue = dt.Value.ToShortDateString();
        }
        catch (Exception)
        {
            returnValue = "&nbsp;";
        }
        return returnValue;
    }

    protected static string FormatGeneric(object sender)
    {
        bool? value = (bool?)sender;
        string returnValue = "&nbsp;";

        if (value.HasValue)
        {
            if (value.Value)
                returnValue = "Substitution Permitted";
            else
                returnValue = "Do Not Substitute";
        }
        return returnValue;
    }

    #endregion


    #region IDocumentPropertiesViewer Members

    public DocumentProperties DocumentProperties
    {
        get;
        set;
    }

    public void HideProperties()
    {
        this.Visible = false;
    }

    #endregion


    #region IElectronicSignatureViewer Members

    public List<ElectronicSignature> Signatures
    {
        get { return new List<ElectronicSignature>(); }
        set { }
    }

    public string ElectronicSignatureViewerHeader { get; set; }

    #endregion

    #region INotesViewer Members

    public void SetNotes(string notes)
    {
        //no notes field for this document
    }

    #endregion
}
