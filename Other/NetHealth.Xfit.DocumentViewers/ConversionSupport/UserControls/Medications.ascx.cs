using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.CDA;
using NetHealth.WoundExpert.Alerts;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Legacy.ExtensionMethods.JSON;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Legacy.SessionManagement;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.SureScriptsMessaging.TO;
using NetHealth.WoundExpert.SureScriptsMessaging.Business;
using NetHealth.WoundExpert.Settings;
using NetHealth.Logging;
using NetHealth.WoundExpert.SureScriptsMessaging;
using MedicationsClasses;
using NetHealth.AccessControl;
using NetHealth.EHR.Domain.Contracts;
using StructureMap.Attributes;
using NetHealth.Domain.Entities;
using Facility = NetHealth.WoundExpert.Business.Facility;
using Physician = NetHealth.WoundExpert.Business.Physician;
using Visit = NetHealth.WoundExpert.Business.Visit;
using NetHealth.Obfuscation;
using AutoMapper;
using NetHealth.EHR.Domain.Models.Pharmacy;
using NetHealth.Data.Specifications;
using NetHealth.Data.General.Standard;
using NetHealth.EHR.Data;
using NetHealth.EHR.Services;

namespace MedicationsClasses
{
    public class ImportMedication
    {
        public string NDC { get; set; }
        public string LastFillDate { get; set; }
    };
}

public partial class UserControls_Medications : NetHealthUserControl
{
    private List<Medication> PatientMeds = new List<Medication>();
    private List<Medication> PatientMedsDiscontinuedDetails = new List<Medication>();
    private List<PatientMedicationReconciliationTO> Reconciliations = new List<PatientMedicationReconciliationTO>();
    private List<PatientMedicationSignature> patientMedicationSignatures = new List<PatientMedicationSignature>();
    private List<PharmacyTO> pharmacyList = new List<PharmacyTO>();
    private List<PharmacyModel> newPharmacyList = new List<PharmacyModel>();
    private bool IE = false;
    private bool IE7 = false;
    private int medCount = 0;
    private bool canEPrescribe = false;
    private List<Medication> medicationList = new List<Medication>();

    private bool patientInteractionWarningsEnabled;
    private bool patientPhysicianRationaleEnabled;
    private bool ePrescriptionsEnabled;
    private bool standAloneAllergyListEnabled;
    private bool allowCustomMeds;
    private bool drugDrugEnabled;
    private bool drugAllergyEnabled;
    private bool drugFormularyEnabled;
    private bool ICDEnabled;

    private bool readOnly = WoundExpertUser.IsInRole(new List<string>() { "ReadOnly" });

    private string fileHandler;

    #region Public Properties

    public MedicationDocumentView? DocumentView { get; set; }

    public MedicationListMode Mode { get; set; }

    public int? VisitID { get; set; }

    public int? PatientID { get; set; }

    public int? AdmissionID { get; set; }

    public bool CurrentMedications { get; set; }

    public bool OnlyShowActiveMedications { get; set; }

    public bool ShowInteractionWarningsOnAdd { get; set; }

    public PatientMedicationReconciliation MedicationReconciliation { get; set; }

    public bool IsModifyView { get; set; }

    // new variable
    public int? PatientMedicationReconciliationSignatureID { get; set; }

    public IePrescriptionService _ePrescriptionService { get; set; }
    public IPharmacyService _pharmacyService { get; set; }
    public IMapper _mapper { get; set; }
    public IMedicationService MedicationService { get; set; }
    public bool CanCancelEPrescription { get; set; }

    public PhysicianTO CurrentPhysician { get; set; }
    public IFileService _fileService { get; set; }
    [SetterProperty]
    public IObfuscator _Obfuscator { get; set; }
    [SetterProperty]
    public ILoggingService _loggingService { get; set; }

    [SetterProperty]
    public IDboContext<XfitDboContext> dboContext { get; set; }
    [SetterProperty]
    public IFeatureToggleService ftService { get; set; }
    [SetterProperty]
    public IMapper mapper { get; set; }
    [SetterProperty]
    public IFacilityService facilityService { get; set; }
    [SetterProperty]
    public ICodeTableService codeTableService { get; set; }
    [SetterProperty]
    public IMedicationUIService MedicationUIService { get; set; }
    /// <summary>
    /// Gets or sets the medication list. Call the getter sparingly, it is costly.
    /// </summary>
    /// <value>The medication list.</value>
    public List<Medication> MedicationList
    {
        get
        {
            if (hdnMedicationsJSONList.Value.HasValue())
            {
                JavaScriptSerializer js = new JavaScriptSerializer();
                js.RegisterConverters(new[] { new NetHealth.WoundExpert.DocumentUtilities.Web.SantylJavaScriptConverter() });

                List<Medication> meds = js.Deserialize<List<Medication>>(hdnMedicationsJSONList.Value.Replace(",\"AllergyInteractions\":\"\"", "").Replace(",\"DrugInteractions\":\"\"", ""));

                //if this was deleted but never saved, don't save it
                meds.RemoveAll(med => (!med.PatientMedicationID.HasValue) && med.IsDeleted);

                //Set properties that arent set client side
                foreach (var med in meds)
                {
                    med.PatientID = PatientID;
                    med.AdmissionID = AdmissionID;

                    if (med.Validated.HasValue && med.Validated.Value && med.MedicationID.HasValue)
                    {
                        var deaMed = Medications.GetDEAClassification(med.MedicationID.Value);
                        med.DEASchedule = (deaMed != null) ? deaMed.DEASchedule : null;
                    }

                    if (med.PrimaryDiagnosis != null)
                    {
                        var fullCode = NetHealth.WoundExpert.Business.ICD10.Get(med.PrimaryDiagnosis.Code);
                        med.PrimaryDiagnosis.Description = fullCode.Description;
                    }

                    if (med.SecondaryDiagnosis != null)
                    {
                        var fullCode = NetHealth.WoundExpert.Business.ICD10.Get(med.SecondaryDiagnosis.Code);
                        med.SecondaryDiagnosis.Description = fullCode.Description;
                    }

                    if (med.Prescription && !med.PrescriptionControlNumber.HasValue())
                    {
                        med.PrescriptionControlNumber = Guid.NewGuid().ToString("D");
                    }

                    if (med.PharmacyNCPDPID.HasValue() && !int.TryParse(med.PharmacyNCPDPID, out int n))
                    {
                        med.PharmacyNCPDPID = med.PharmacyNCPDPID.DecryptFromQueryString();
                    }

                    if (med.EprescribeSelectedWounds != null && med.EprescribeSelectedWounds.Any())
                    {
                        foreach (var esw in med.EprescribeSelectedWounds)
                        {
                            esw.WoundDocumentId = int.TryParse(esw.WoundDocumentId, out var woundDocumentId) ? woundDocumentId.ToString() : esw.WoundDocumentId.DecryptFromQueryString();
                            esw.WoundAssessmentDocumentId = int.TryParse(esw.WoundAssessmentDocumentId, out var woundAssessmentDocumentId) ? woundAssessmentDocumentId.ToString() : esw.WoundAssessmentDocumentId.DecryptFromQueryString();
                        }
                    }

                    Medication modifiedMed = new Medication();
                    modifiedMed = Medications.GetNDCAndGCN(med);
                    med.GCN_SEQNO = modifiedMed.GCN_SEQNO;
                    med.RepresentativeNDC = modifiedMed.RepresentativeNDC;
                    med.RepresentativeNDCDrugDescription = modifiedMed.RepresentativeNDCDrugDescription;
                    med.RxCUI = modifiedMed.RxCUI;
                    med.RxCUI_Type = modifiedMed.RxCUI_Type;
                }
                return meds;
            }
            else
                return medicationList;
        }
        set
        {
            medicationList = value;
        }
    }

    public MedsSortOrder SortBy
    {
        get { return (MedsSortOrder)(ViewState["SortBy"] ?? MedsSortOrder.Class); }
        set { ViewState["SortBy"] = value; }
    }

    public string RedirectURL
    {
        get;
        set;
    }

    public StringBuilder ClientScriptBlock { get; set; }
    public StringBuilder StartupClientScript { get; set; }
    [SetterProperty]
    public IMedicationService _medicationService { get; set; }
    [SetterProperty]
    public IVisitService _visitService { get; set; }
    #endregion Public Properties

    #region Page Lifecycle Events

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        ICDEnabled = CurrentFacility.Settings["ProblemProvider"] == "ICD";
        SetCurrentPhysican();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (CurrentFacility.Settings.HasSetting("AccelecareClient"))
            hdnAccelecareFacility.Value = "true";

        fileHandler = _fileService.GetSharedResourceUrlRead(_fileService.NonFacilityContainer, "ReleaseAndEducationMaterials", "SurescriptsQualityE-PrescripitionGuidelines.pdf");
       
        ClientScriptBlock = new StringBuilder();
        StartupClientScript = new StringBuilder();


        var sureScriptsLink = "CreateFakeFullScreenModal('" + fileHandler + "'); return false;";
        lnkSurescriptsGuidelines.OnClientClick = sureScriptsLink;
        lnkSurescriptsGuidelines.Attributes["href"] = "javascript:void(null)";
        lnkSurescriptsGuidelines2.OnClientClick = sureScriptsLink;
        lnkSurescriptsGuidelines2.Attributes["href"] = "javascript:void(null)";
        btnMedicationHelp.Attributes["onclick"] = sureScriptsLink;

        LoadMedicationsInfo();

        if (PatientID.HasValue)
        {
            int admissionID = 0;
            var admissions = NetHealth.WoundExpert.Business.Patient.GetAdmissions(PatientID.Value);
            var currentAdmission = admissions.Find(a => a.Curr == true);

            if (admissions != null && currentAdmission != null && currentAdmission.AdmissionID == AdmissionID.Value)
            {
                var previousAdmissionList = admissions.FindAll(a => a.Curr == false);

                if (previousAdmissionList.Count > 0)
                {
                    var previousAdmission = previousAdmissionList.OrderByDescending(a => a.AdmissionDate.Value).First();

                    if (previousAdmission != null && previousAdmission.AdmissionID.HasValue && previousAdmission.AdmissionID != AdmissionID.Value)
                    {
                        admissionID = previousAdmission.AdmissionID.Value;
                        var previousAdmissionMedicationHistory = Medications.GetAdmissionMedicationsAll(admissionID, 1);

                        if (previousAdmissionMedicationHistory.Count > 0)
                        {
                            lnkPreviousAdmissionMedication.Visible = true;
                        }
                        else
                        {
                            lnkPreviousAdmissionMedication.Visible = false;
                        }
                    }
                    else
                    {
                        lnkPreviousAdmissionMedication.Visible = false;
                    }
                }
                else
                {
                    lnkPreviousAdmissionMedication.Visible = false;
                }
            }
            else
            {
                lnkPreviousAdmissionMedication.Visible = false;
            }
        }

    }

    public void PrepForRender()
    {
        ClientScriptBlock = new StringBuilder();
        StartupClientScript = new StringBuilder();
        LoadMedicationsInfo();
    }

    private void LoadMedicationsInfo()
    {
        ddlGender.Items.Clear();
        ddlGender.Items.Add(new ListItem("", ""));
        ddlGender.Items.Add(new ListItem("Female", "F"));
        ddlGender.Items.Add(new ListItem("Male", "M"));

        ddlState.Items.Clear();
        ddlState.DataSource = codeTableService.GetCodeTable("States", SessionManager.FacilityList, CodeTableSortBy.CodeValue, true, CurrentFacility.FacilityID);
        ddlState.DataTextField = "Description";
        ddlState.DataValueField = "Value";
        ddlState.DataBind();

        if (PatientID.HasValue)
        {
            hdnPatientID.Value = PatientID.Value.EncryptForQueryString();
            var consent = NetHealth.WoundExpert.Business.Patient.GetMedicationHistoryConsent(PatientID.Value);
            if (consent.HasValue)
                ddlPatientConsent.SelectedValue = consent.Value ? "true" : "false";
        }

        txtTimeAdministered.TwentyFourHourTime = SessionManager.TwentyFourHourTime;
        valTxtTimeAdministered.TwentyFourHourTime = SessionManager.TwentyFourHourTime;
        valTxtTimeAdministered.Text = "*";
        if (SessionManager.TwentyFourHourTime)
            valTxtTimeAdministered.ErrorMessage = "* Time Started must be in format: 'HH:MM' Ex: '13:30'.";
        else
            valTxtTimeAdministered.ErrorMessage = "* Time Started must be in format: 'HH:MM AM-PM' Ex: '1:30 PM'.";

        txtTimeDiscontinued.TwentyFourHourTime = SessionManager.TwentyFourHourTime;
        valTxtTimeDiscontinued.TwentyFourHourTime = SessionManager.TwentyFourHourTime;
        valTxtTimeDiscontinued.Text = "*";
        if (SessionManager.TwentyFourHourTime)
            valTxtTimeDiscontinued.ErrorMessage = "* Time Discontinued must be in format: 'HH:MM' Ex: '13:30'.";
        else
            valTxtTimeDiscontinued.ErrorMessage = "* Time Discontinued must be in format: 'HH:MM AM-PM' Ex: '1:30 PM'.";


        ddlFrequency.Items.Clear();
        ddlFrequency.DataSource = codeTableService.GetCodeTable("MedicationFrequency", this.CurrentFacility.FacilityList, CodeTableSortBy.SortOrder, true, CurrentFacility.FacilityID);
        ddlFrequency.DataTextField = "Description";
        ddlFrequency.DataValueField = "Value";
        ddlFrequency.DataBind();

        if (ICDEnabled)
        {
            Page.ClientScript.RegisterStartupScript(GetType(), "MEDICATIONDETAILDIAGNOSISENABLED", "medicationDetailDiagnosisEnabled = true;", true);

            VisitTO myVisit;
            ProblemListDocument icdCodes = null;
            if (VisitID.HasValue)
            {
                myVisit = Visit.GetVisit(VisitID.Value);
                if (PatientID.HasValue && myVisit.VisitDate.HasValue)
                    icdCodes = DocumentLibrary.Find<ProblemListDocument>(PatientID.Value, myVisit.VisitDate.Value);
            }
            else if (PatientID.HasValue)
            {
                icdCodes = DocumentLibrary.Find<ProblemListDocument>(PatientID.Value, DateTime.Now);
            }

            if (icdCodes != null)
            {
                List<ICD10TO> codes = icdCodes.ActiveICD10s.Select(t => new ICD10TO
                {
                    ICD10Code = t.ICD10Code,
                    ICD10ID = t.ICD10ID.Value,
                    Description = t.ICD10Code + " - " + (t.Description.ToString().Length > 50 ? t.Description.Substring(0, 50) + "..." : t.Description)

                }).ToList();

                if (codes != null && codes.Count > 0)
                    Page.ClientScript.RegisterStartupScript(GetType(), "ISSHOWDIAGNOSIS", "isShowDiagnosis = true;", true);
                else
                    Page.ClientScript.RegisterStartupScript(GetType(), "ISSHOWDIAGNOSIS", "isShowDiagnosis = false;", true);

                if (codes != null && codes.Count > 1)
                    Page.ClientScript.RegisterStartupScript(GetType(), "ISSHOWSECONDARYDIAGNOSIS", "isShowSecondaryDiagnosis = true;", true);
                else
                    Page.ClientScript.RegisterStartupScript(GetType(), "ISSHOWSECONDARYDIAGNOSIS", "isShowSecondaryDiagnosis = false;", true);


                ddlPrimaryDiagnosis.Items.Clear();
                ddlPrimaryDiagnosis.DataSource = codes;
                ddlPrimaryDiagnosis.Items.Add(new ListItem("", ""));
                ddlPrimaryDiagnosis.AppendDataBoundItems = true;
                ddlPrimaryDiagnosis.DataTextField = "Description";
                ddlPrimaryDiagnosis.DataValueField = "ICD10Code";
                ddlPrimaryDiagnosis.DataBind();

                ddlSecondaryDiagnosis.Items.Clear();
                ddlSecondaryDiagnosis.DataSource = codes;
                ddlSecondaryDiagnosis.Items.Add(new ListItem("", ""));
                ddlSecondaryDiagnosis.AppendDataBoundItems = true;
                ddlSecondaryDiagnosis.DataTextField = "Description";
                ddlSecondaryDiagnosis.DataValueField = "ICD10Code";
                ddlSecondaryDiagnosis.DataBind();
            }
        }
        else
            Page.ClientScript.RegisterStartupScript(GetType(), "MEDICATIONDETAILDIAGNOSISENABLED", "medicationDetailDiagnosisEnabled = false;", true);
    }

    private void CheckForMissingPatientInfo(PatientDocument patient)
    {
        bool missingInfo = false;
        if (patient.FirstName.HasValue())
        {
            txtFirstName.Text = patient.FirstName;
            reqTxtFirstName.Enabled = false;
            trFirstNameMissingPatientInfo.Style["display"] = "none";
        }
        else
            missingInfo = true;
        if (patient.LastName.HasValue())
        {
            txtLastName.Text = patient.LastName;
            reqTxtLastName.Enabled = false;
            trLastNameMissingPatientInfo.Style["display"] = "none";
        }
        else
            missingInfo = true;
        if (patient.DateOfBirth.HasValue && patient.DateOfBirth.Value <= DateTime.Today)
        {
            dcDOB.Text = patient.DateOfBirth.Value.ToShortDateString();
            reqDcDOB.Enabled = false;
            trDOBMissingPatientInfo.Style["display"] = "none";
        }
        else
        {
            if (patient.DateOfBirth.HasValue)
                dcDOB.Text = patient.DateOfBirth.Value.ToShortDateString();
            missingInfo = true;
        }
        if (patient.Gender.HasValue())
        {
            ddlGender.SelectedValue = patient.Gender;
            reqDdlGender.Enabled = false;
            trGenderMissingPatientInfo.Style["display"] = "none";
        }
        else
        {
            missingInfo = true;
        }

        if (patient.Address.AddressLine1.HasValue())
        {
            txtAddress.Text = patient.Address.AddressLine1;
            reqTxtAddress.Attributes["Enabled"] = "false";
            trAddressLine1MissingPatientInfo.Style["display"] = "none";
        }
        else
        {
            missingInfo = true;
        }
        if (patient.Address.City.HasValue())
        {
            txtCity.Text = patient.Address.City;
            reqTxtCity.Attributes["Enabled"] = "false";
            trCityMissingPatientInfo.Style["display"] = "none";
        }
        else
        {
            missingInfo = true;
        }
        if (patient.Address.State.HasValue())
        {
            ddlState.SelectedValue = patient.Address.State;
            reqDdlState.Attributes["Enabled"] = "false";
            trStateMissingPatientInfo.Style["display"] = "none";
        }
        else
        {
            missingInfo = true;
        }
        if (patient.Address.ZipCode.HasValue())
        {
            txtZipCode.Text = patient.Address.ZipCode;
            reqTxtZipCode.Attributes["Enabled"] = "false";
            trZipCodeMissingPatientInfo.Style["display"] = "none";
        }
        else
        {
            missingInfo = true;
        }


        if (missingInfo)
        {
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setMedicationMissingPatientInfo", "medicationMissingPatientInfo = true;", true);
            StartupClientScript.AppendLine("medicationMissingPatientInfo = true;");
        }
    }

    protected void SetPatientAllergies()
    {
        //Get active allergies
        List<Allergy> allergies = PatientDocument.GetAllergies(this.PatientID.Value, DateTime.Today);
        List<Allergy> activeAllergies = allergies.Where(allergy => allergy.IsActive).ToList();
        if (activeAllergies.Count > 0)
        {
            //sort allergies by severity
            List<Allergy> sortedAllergies = new List<Allergy>();

            sortedAllergies.AddRange(activeAllergies.Where(allergy => allergy.Severity.ToLower() == "severe").Select(allergy => allergy));
            sortedAllergies.AddRange(activeAllergies.Where(allergy => allergy.Severity.ToLower() == "moderate").Select(allergy => allergy));
            sortedAllergies.AddRange(activeAllergies.Where(allergy => allergy.Severity.ToLower() == "mild").Select(allergy => allergy));
            sortedAllergies.AddRange(activeAllergies.Where(allergy => String.IsNullOrEmpty(allergy.Severity)).Select(allergy => allergy));

            if (activeAllergies.Any(allergy => allergy.FirstDataBankAllergy == false && !allergy.AllergyType.HasValue))
            {
                var customAllergies = activeAllergies.Where(allergy => allergy.FirstDataBankAllergy == false && !allergy.AllergyType.HasValue).Select(a => a.AllergyDescription);
                var allergydesc = string.Join(", ", customAllergies);

                lblCustomAllergyAlert.Text = $"This patient currently has the following custom allergies that will prevent a prescription from going through: {allergydesc}. If you plan to electronically prescribe go to the Allergy document, remove indicated custom allergies and choose a version from the type-ahead options.";
            }

            var sortedAllergyDesc = string.Join(", ", sortedAllergies.Select(s => s.AllergyDescription));


            lblAllergyList.Text = sortedAllergyDesc;
            lblAllergyAlert.Text = sortedAllergyDesc;
        }
        else if (allergies.Count > 0)
        {
            lblAllergyList.Text = "No Known Allergies";
            lblAllergyAlert.Text = "No Known Allergies";
        }
        else
        {
            lblAllergyList.Text = "Documentation for allergies has not been submitted";
            lblAllergyAlert.Text = "Documentation for allergies has not been submitted";
        }
    }

    protected void GetBrowser()
    {
        if (Request.UserAgent.ToLower().Contains("msie"))
        {
            IE = true;
            IE7 = false;
        }

        if (Request.UserAgent.ToLower().Contains("msie 7.0"))
        {
            IE7 = true;
        }

        if (Request.UserAgent.ToLower().Contains("firefox"))
        {
            IE = false;
            IE7 = false;
        }
    }

    protected void rptMedicationList_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Medication med = (Medication)e.Item.DataItem; //data repeater is bound to.
            Repeater currentRepeater = (Repeater)sender;
            HtmlTableRow trMedicationContainer = (HtmlTableRow)e.Item.FindControl("trMedicationContainer");

            if (med.PatientMedicationID.HasValue)
            {
                bool pharmacyAllowCancel = true;

                Label lblMedName = (Label)e.Item.FindControl("lblMedName");
                Label lblDoseDescription = (Label)e.Item.FindControl("lblDoseDescription");
                HtmlGenericControl spnEnteredBy = (HtmlGenericControl)e.Item.FindControl("spnEnteredBy");
                HtmlGenericControl spnLastUpdatedBy = (HtmlGenericControl)e.Item.FindControl("spnLastUpdatedBy");
                HtmlGenericControl spnSignedBy = (HtmlGenericControl)e.Item.FindControl("spnSignedBy");
                HtmlGenericControl spnCancelledBy = (HtmlGenericControl)e.Item.FindControl("spnCancelledBy");
                Label lblIndication = (Label)e.Item.FindControl("lblIndication");
                Label lblStartDate = (Label)e.Item.FindControl("lblStartDate");
                Label lblEndDate = (Label)e.Item.FindControl("lblEndDate");
                Label lblMedicationClass = (Label)e.Item.FindControl("lblMedicationClass");
                HtmlGenericControl spnNoteToPharmacy = (HtmlGenericControl)e.Item.FindControl("spnNoteToPharmacy");
                Label lblNoteToPharmacy = (Label)e.Item.FindControl("lblNoteToPharmacy");
                HtmlGenericControl spnAdministeredAtFacility = (HtmlGenericControl)e.Item.FindControl("spnAdministeredAtFacility");
                Label lblAdministeredAtFacility = (Label)e.Item.FindControl("lblAdministeredAtFacility");
                HtmlGenericControl spnTimeAdministered = (HtmlGenericControl)e.Item.FindControl("spnTimeAdministered");
                Label lblTimeAdministered = (Label)e.Item.FindControl("lblTimeAdministered");
                HtmlGenericControl spnTimeDiscontinued = (HtmlGenericControl)e.Item.FindControl("spnTimeDiscontinued");
                Label lblTimeDiscontinued = (Label)e.Item.FindControl("lblTimeDiscontinued");
                HtmlGenericControl spnLotNumber = (HtmlGenericControl)e.Item.FindControl("spnLotNumber");
                Label lblLotNumber = (Label)e.Item.FindControl("lblLotNumber");
                HtmlGenericControl spnAdverseReaction = (HtmlGenericControl)e.Item.FindControl("spnAdverseReaction");
                Label lblAdverseReaction = (Label)e.Item.FindControl("lblAdverseReaction");
                HtmlGenericControl spnLastDose = (HtmlGenericControl)e.Item.FindControl("spnLastDose");
                Label lblLastDose = (Label)e.Item.FindControl("lblLastDose");
                HtmlGenericControl spnSource = (HtmlGenericControl)e.Item.FindControl("spnSource");
                Label lblSource = (Label)e.Item.FindControl("lblSource");
                Label lblNumOfUnits = (Label)e.Item.FindControl("lblNumOfUnits");
                Label lblNumOfRefills = (Label)e.Item.FindControl("lblNumOfRefills");
                Label lblEPrescribe = (Label)e.Item.FindControl("lblEPrescribe");
                Label lblPharmacyName = (Label)e.Item.FindControl("lblPharmacyName");
                Label lblEPrescribeStatus = (Label)e.Item.FindControl("lblEPrescribeStatus");
                Label lblMedicationHistory = (Label)e.Item.FindControl("lblMedicationHistory");
                HtmlControl spnMedicationHistory = (HtmlControl)e.Item.FindControl("spnMedicationHistory");
                HtmlGenericControl spnPrescription = (HtmlGenericControl)e.Item.FindControl("spnPrescription");
                Label lblPrescription = (Label)e.Item.FindControl("lblPrescription");
                HtmlGenericControl spnAllowGeneric = (HtmlGenericControl)e.Item.FindControl("spnAllowGeneric");
                Label lblAllowGeneric = (Label)e.Item.FindControl("lblAllowGeneric");
                Label lblSerialized = (Label)e.Item.FindControl("lblSerialized");
                HtmlImage imgDrugAllergyWarning = (HtmlImage)e.Item.FindControl("imgDrugAllergyWarning");
                HtmlImage imgDrugDrugWarning = (HtmlImage)e.Item.FindControl("imgDrugDrugWarning");
                HtmlControl spnNumOfUnits = (HtmlControl)e.Item.FindControl("spnNumOfUnits");
                HtmlControl spnPharmacyName = (HtmlControl)e.Item.FindControl("spnPharmacyName");

                Label lblInteractionWarnings = (Label)e.Item.FindControl("lblInteractionWarnings");

                HtmlTableRow trMed2 = (HtmlTableRow)e.Item.FindControl("trMed2");
                HtmlTableRow trMedDetail0 = (HtmlTableRow)e.Item.FindControl("trMedDetail0");
                HtmlTableRow trMedDetail1 = (HtmlTableRow)e.Item.FindControl("trMedDetail1");
                HtmlTableRow trMedDetail2 = (HtmlTableRow)e.Item.FindControl("trMedDetail2");
                HtmlTableRow trMedDetail3 = (HtmlTableRow)e.Item.FindControl("trMedDetail3");
                HtmlTableRow trMedDetail4 = (HtmlTableRow)e.Item.FindControl("trMedDetail4");
                HtmlTableRow trMedDetail5 = (HtmlTableRow)e.Item.FindControl("trMedDetail5");
                HtmlTableRow trMedDetail8 = (HtmlTableRow)e.Item.FindControl("trMedDetail8");
                HtmlTableRow trMedDetail9 = (HtmlTableRow)e.Item.FindControl("trMedDetail9");


                Repeater rptMedicationDetails = (Repeater)e.Item.FindControl("rptMedicationDetails");
                HtmlAnchor lnkEdit = (HtmlAnchor)e.Item.FindControl("lnkEdit");
                HtmlAnchor lnkDiscontinue = (HtmlAnchor)e.Item.FindControl("lnkDiscontinue");
                HtmlAnchor lnkReorder = (HtmlAnchor)e.Item.FindControl("lnkReorder");
                HtmlAnchor lnkCancel = (HtmlAnchor)e.Item.FindControl("lnkCancel");
                Label lblCancelRxPending = (Label)e.Item.FindControl("lblCancelRxPending");
                Label lblDenialReason = (Label)e.Item.FindControl("lblDenialReason");
                Label lblCancelDenied = (Label)e.Item.FindControl("lblCancelDenied");

                HtmlTableRow trPrimaryDiagnosis = (HtmlTableRow)e.Item.FindControl("trMedDetailPrimary");
                HtmlGenericControl spnPrimaryDiagnosis = (HtmlGenericControl)e.Item.FindControl("spnPrimaryDiagnosis");
                Label lblPrimaryDiagnosis = (Label)e.Item.FindControl("lblPrimaryDiagnosis");

                HtmlTableRow trSecondaryDiagnosis = (HtmlTableRow)e.Item.FindControl("trMedDetailSecondary");
                HtmlGenericControl spnSecondaryDiagnosis = (HtmlGenericControl)e.Item.FindControl("spnSecondaryDiagnosis");
                Label lblSecondaryDiagnosis = (Label)e.Item.FindControl("lblSecondaryDiagnosis");

                HtmlTableRow trMedDetailWoundInfo = (HtmlTableRow)e.Item.FindControl("trMedDetailWoundInfo");
                Literal litWoundInfo = (Literal)e.Item.FindControl("litWoundInfo");

                if (currentRepeater == rptMedicationListActive || currentRepeater == rptMedicationListFromForm)
                {
                    if (med.Active && (bool)med.Validated && AdmissionID.HasValue)
                    {
                        if (drugAllergyEnabled)
                        {
                            StringBuilder sb = new StringBuilder();
                            sb.Append("<span ");
                            if (!patientInteractionWarningsEnabled)
                                sb.Append(" showWhenViewing='addModify'");
                            sb.Append(">");
                            med.AllergyInteractions = PatientDocument.DrugAllergyInteractionGetAllActiveInteractions(CurrentFacility.FacilityID, PatientID, AdmissionID, null, med.MedicationID);
                            foreach (DrugAllergyInteraction allergy in med.AllergyInteractions)
                            {
                                sb.Append("<span style='color: red;'>Drug-Allergy interaction detected</span> based on the patient's allergy: " + allergy.Allergy.AllergyDescription + "<br />");
                                sb.Append(allergy.MedicationWarning + "<br /><span ");
                                if (allergy.PhysicianRationale.HasValue())
                                {
                                    if (!patientPhysicianRationaleEnabled)
                                        sb.Append(" showWhenViewing='addModify'");
                                    sb.Append(">Physician Rationale: " + allergy.PhysicianRationale + "</span><br /><br />");
                                }

                                imgDrugAllergyWarning.Visible = true;
                            }
                            sb.Append("</span>");
                            lblInteractionWarnings.Text = sb.ToString();
                        }
                        if (drugDrugEnabled)
                        {
                            StringBuilder sb = new StringBuilder();
                            sb.Append("<span ");
                            if (!patientInteractionWarningsEnabled)
                                sb.Append(" showWhenViewing='addModify'");
                            sb.Append(">");
                            med.DrugInteractions = PatientDocument.DrugDrugInteractionGetAllActiveInteractions(CurrentFacility.FacilityID, PatientID, AdmissionID, med.MedicationID);
                            foreach (DrugDrugInteraction drug in med.DrugInteractions)
                            {
                                sb.Append("<span style='color: red;'>Drug-Drug interaction detected</span> with active medication: " + drug.Medication2.BaseMedicationName + "<br />");
                                sb.Append(drug.Warning + "<br /><span ");
                                if (drug.PhysicianRationale.HasValue())
                                {
                                    if (!patientPhysicianRationaleEnabled)
                                        sb.Append(" showWhenViewing='addModify'");
                                    sb.Append(">Physician Rationale: " + drug.PhysicianRationale + "</span><br /><br />");
                                }

                                imgDrugDrugWarning.Visible = true;
                            }
                            sb.Append("</span>");
                            lblInteractionWarnings.Text = sb.ToString();
                        }
                    }
                    lblNumOfRefills.Text = (med.NumberOfRefills.HasValue()) ? med.NumberOfRefills : "";
                    if (med.NumberOfUnits.HasValue())
                    {
                        lblNumOfUnits.Text = med.NumberOfUnits + Methods.GetAsyncResult(()=>MedicationUIService.GetUnitOfMeasureDescription(med.UnitOfMeasure, CurrentUser, CurrentFacility, true, true));

                    }
                    else
                    {
                        spnNumOfUnits.Attributes.Add("style", "display: none;");
                    }

                    lblEPrescribe.Text = (med.EPrescribe.GetValueOrDefault()) ? "YES" : "NO";
                    PharmacyModel newPharmacyModel = null;
                    PharmacyTO pharmacyItem = null;

                    newPharmacyModel = newPharmacyList.Where(pharmacy => pharmacy.NcpdpId == med.PharmacyNCPDPID).FirstOrDefault();
                    if (newPharmacyModel == null)
                    {
                        newPharmacyModel = Methods.GetAsyncResult(() => _pharmacyService.GetPharmacy(med.PharmacyNCPDPID, CurrentFacility.FacilityID));
                        if (newPharmacyModel != null)
                        {
                            newPharmacyList.Add(newPharmacyModel);
                            lblPharmacyName.Text = newPharmacyModel.Name;
                            if (String.IsNullOrEmpty(lblPharmacyName.Text))
                                spnPharmacyName.Attributes.Add("style", "display:none;");
                        }
                        else
                        {
                            spnPharmacyName.Attributes.Add("style", "display:none;");
                        }
                    }
                    else
                        lblPharmacyName.Text = pharmacyItem.PharmacyName;


                    //For SureScripts message tracking
                    if (med.EPrescribe.HasValue)
                    {
                        if (med.SureScriptsMessageID.HasValue)
                        {
                            int timeDifference = SessionFactory.GetSessionManager().HourDifferenceBetweenPittsburgh;

                            if (newPharmacyModel != null)
                            {
                                pharmacyAllowCancel = newPharmacyModel.ServiceLevels.Contains("Prescription Cancel");
                            }
                            var msg = _ePrescriptionService.GetMessageMetadataForInbox(med.SureScriptsMessageID.Value, CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;

                            if (msg == null)
                            {
                                msg = SureScripts.GetMessage(med.SureScriptsMessageID.Value);
                            }

                            if (msg == null)
                            {
                                _loggingService.LogError($"origMessage is null for messageid: {med.SureScriptsMessageID.Value} ", "BuildFormWithSureScriptsData", CurrentUser, CurrentFacility.FacilityID);

                            }
                            else
                            {
                                if (msg.Status.HasValue)
                                {
                                    if (msg.Status == SureScriptsMessageStatus.Error)
                                    {
                                        lblEPrescribe.Text = "FAILED";
                                    }

                                    if (lblEPrescribeStatus != null)
                                        lblEPrescribeStatus.Text = msg.Status.ToString() + " " + ((msg.StatusDate.HasValue) ? msg.StatusDate.Value.AddHours(timeDifference).ToString("M/dd/yyyy " + SessionFactory.GetSessionManager().TimeDisplayFormat) : "");
                                }
                                else
                                {
                                    if (lblEPrescribeStatus != null)
                                        lblEPrescribeStatus.Text = "Sent " + ((msg.DateReceived.HasValue) ? msg.DateReceived.Value.AddHours(timeDifference).ToString("M/dd/yyyy " + SessionFactory.GetSessionManager().TimeDisplayFormat) : "");
                                }
                            }
                        }
                        else
                        {
                            if (trMedDetail8 != null)
                                trMedDetail8.Attributes.Add("style", "display: none;");
                        }
                    }
                    else
                    {
                        if (trMedDetail8 != null)
                            trMedDetail8.Attributes.Add("style", "display: none;");
                    }
                }

                if (currentRepeater == rptMedicationListCancelled)
                {
                    var pharmacyItem = pharmacyList.Where(pharmacy => pharmacy.NCPDPID == med.PharmacyNCPDPID).FirstOrDefault();
                    if (pharmacyItem == null)
                    {
                        var pharm = Methods.GetAsyncResult(() => _pharmacyService.GetPharmacy(med.PharmacyNCPDPID, CurrentFacility.FacilityID));
                        if (pharm != null)
                        {
                            var newPharmacy = _mapper.Map<PharmacyTO>(pharm);

                            pharmacyList.Add(newPharmacy);
                            lblPharmacyName.Text = newPharmacy.PharmacyName;
                        }
                        if (string.IsNullOrEmpty(lblPharmacyName.Text))
                            trMedDetail9.Attributes.Add("style", "display:none;");
                    }
                    else
                    {
                        lblPharmacyName.Text = pharmacyItem.PharmacyName;
                    }

                    if (med.LastUpdated.HasValue)
                    {
                        spnCancelledBy.InnerHtml = "<br/><b>Cancelled By:</b> " + med.LastUpdatedUser.NameWithCredentials + " on " +
                            med.LastUpdated.Value.ToString(SessionFactory.GetSessionManager().FacilityDateTimeFormat);
                    }
                    else
                    {
                        spnCancelledBy.InnerHtml = "<br/><b>Cancelled By:</b> " + med.LastUpdatedUser.NameWithCredentials;
                    }
                }


                if (currentRepeater.ID != "rptMedicationListFromForm" && currentRepeater.ID != "rptMedicationListCancelled")
                    lnkEdit.Attributes.Add("onclick", "ShowMedicationDiv(" + med.PatientMedicationID + ", 'edit');");
                if (lnkDiscontinue != null)
                {
                    lnkDiscontinue.Attributes.Add("onclick", "ShowMedicationDiv(" + med.PatientMedicationID + ", 'discontinue');");
                    lnkDiscontinue.Visible = !med.IsCancelPending;
                }

                if (lnkReorder != null)
                    lnkReorder.Attributes.Add("onclick", "ShowMedicationDiv(" + med.PatientMedicationID + ", 'reorder');");
                if (lnkCancel != null)
                {
                    var escapedPharmacyName = lblPharmacyName.Text.Replace("'", @"\'");

                    if (pharmacyAllowCancel)
                    {
                        lnkCancel.Attributes.Add("onclick", "showConfirmMedicationCancellation(" + med.PatientMedicationID + ", '" + escapedPharmacyName + "');");
                        lnkCancel.Visible = med.EPrescribe.GetValueOrDefault() && CurrentPhysician.SPI.HasValue() && !med.IsCancelPending && !med.IsCancelDenied;
                    }
                    else
                    {
                        lnkCancel.Attributes.Add("onclick", $"showPharmacyCancellationDisallowed('{escapedPharmacyName}');");
                        lnkCancel.Visible = med.EPrescribe.GetValueOrDefault() && CurrentPhysician.SPI.HasValue() && !med.IsCancelPending && !med.IsCancelDenied;
                    }

                }
                if (lblCancelRxPending != null)
                {
                    lblCancelRxPending.Visible = med.IsCancelPending;
                }
                if (lnkEdit != null)
                {
                    lnkEdit.Visible = !med.IsCancelPending;
                }
                if (lblDenialReason != null)
                {
                    lblDenialReason.Visible = med.IsCancelDenied;
                    lblDenialReason.Text = "<b>Denial Reason:</b>" + med.CancelMedicationDenialRaeson;
                }
                if (lblCancelDenied != null)
                {
                    lblCancelDenied.Visible = med.IsCancelDenied;
                }

                StringBuilder doseDescription = new StringBuilder();
                string sMod = "";
                if (med.Dosage.HasValue())
                {
                    doseDescription.Append(med.Dosage);
                    sMod = " - ";
                }

                string desc = "";
                if (med.RouteDetail.HasValue())
                    desc = med.RouteDetail + " ";
                if (med.Strength.HasValue())
                    desc += med.Strength + " ";
                if (med.DosageFormDetail.HasValue())
                    desc += med.DosageFormDetail;

                if (desc.HasValue())
                {
                    doseDescription.Append(sMod + desc);
                    sMod = " - ";
                }
                if (med.Time.HasValue())
                {
                    doseDescription.Append(sMod + med.Time);
                    sMod = " - ";
                }

                string customMedPrefix = "";
                if (!(bool)med.Validated)
                    customMedPrefix = "<font style='color: red;'>CUSTOM MED:</font>&nbsp;";

                if (med.AdministeredAtFacility.GetValueOrDefault())
                    customMedPrefix = "<font style='color: green;'>ADMINISTERED MED:</font>&nbsp;";

                if (med.BaseMedicationName.HasValue())
                    lblMedName.Text = customMedPrefix + med.BaseMedicationName;
                else if (med.MedicationName.HasValue())
                    lblMedName.Text = customMedPrefix + med.MedicationName;
                else
                    lblMedName.Text = customMedPrefix + med.Name;

                lblDoseDescription.Text = doseDescription.ToString();
                lblIndication.Text = med.Reason;
                lblStartDate.Text = (med.StartDate.HasValue ? ((DateTime)med.StartDate).ToShortDateString() : "");
                lblEndDate.Text = (med.EndDate.HasValue ? ((DateTime)med.EndDate).ToShortDateString() : "");

                if (DocumentView != MedicationDocumentView.Report)
                {
                    if (med.DateEntered.HasValue)
                    {
                        spnEnteredBy.InnerHtml = "<b>Entered By:</b> " + med.User.NameWithCredentials + " on " +
                            med.DateEntered.Value.ToString(SessionFactory.GetSessionManager().FacilityDateTimeFormat);
                    }
                    else
                    {
                        spnEnteredBy.InnerHtml = "<b>Entered By:</b> " + med.User.NameWithCredentials;
                    }

                    if (spnSignedBy != null)
                    {
                        var medSignatures = patientMedicationSignatures.Where(x => x.PatientMedicationId == med.PatientMedicationID).OrderByDescending(o => o.SignedDate).ToList();
                        if (medSignatures != null && medSignatures.Count > 0)
                        {
                            var facilityTimeFormat = SessionFactory.GetSessionManager().FacilityDateTimeFormat;
                            spnSignedBy.InnerHtml = "<br><b>Electronically Signed By: </b> <br>";
                            foreach (var signature in medSignatures)
                            {
                                spnSignedBy.InnerHtml += signature.NameWithCredentials + " on " + signature.SignedDate.ToString(facilityTimeFormat) + "<br>";
                            }
                        }
                    }

                    if (spnLastUpdatedBy != null)
                    {
                        spnLastUpdatedBy.InnerHtml = med.LastUpdatedByText;
                    }

                }

                if (med.MedicationClass.HasValue())
                    lblMedicationClass.Text = med.MedicationClass;
                else
                    trMedDetail1.Attributes.Add("style", "display: none;");

                if (med.Instructions.HasValue())
                    lblNoteToPharmacy.Text = med.Instructions;
                else
                    trMedDetail0.Attributes.Add("style", "display: none;");

                if (med.AdverseReaction.HasValue())
                    lblAdverseReaction.Text = med.AdverseReaction;
                else if (trMedDetail4 != null)
                    trMedDetail4.Attributes.Add("style", "display: none;");

                if (trPrimaryDiagnosis != null)
                {
                    if (med.PrimaryDiagnosis != null && med.PrimaryDiagnosis.Code.HasValue())
                        lblPrimaryDiagnosis.Text = med.PrimaryDiagnosis.Code + " - " + med.PrimaryDiagnosis.Description;
                    else
                        trPrimaryDiagnosis.Attributes.Add("style", "display: none;");
                }
                if (trSecondaryDiagnosis != null)
                {
                    if (med.SecondaryDiagnosis != null && med.SecondaryDiagnosis.Code.HasValue())
                        lblSecondaryDiagnosis.Text = med.SecondaryDiagnosis.Code + " - " + med.SecondaryDiagnosis.Description;
                    else
                        trSecondaryDiagnosis.Attributes.Add("style", "display: none;");
                }
                if (trMedDetailWoundInfo != null)
                {
                    if (med.EprescribeSelectedWounds != null && med.EprescribeSelectedWounds.Any())
                    {
                        litWoundInfo.Text = "<ul style='margin-top:5px;'>";
                        foreach (var wound in med.EprescribeSelectedWounds)
                        {
                            litWoundInfo.Text += $"<li style='margin-bottom:3px;'>{wound.WoundNumberAndDescription}</li>";
                        }
                        litWoundInfo.Text += "</ul>";
                        litWoundInfo.Mode = LiteralMode.PassThrough;
                    }
                    else
                    {
                        trMedDetailWoundInfo.Attributes.Add("style", "display: none;");
                    }
                }
                if (currentRepeater.ID == "rptMedicationListAdministeredAtFacility")
                {
                    if (med.TimeAdministered.HasValue || med.TimeDiscontinued.HasValue || med.LotNumber.HasValue())
                    {
                        if (med.TimeAdministered.HasValue)
                            lblTimeAdministered.Text = ((DateTime)med.TimeAdministered).ToString(SessionManager.TimeDisplayFormat);
                        else
                            spnTimeAdministered.Attributes.Add("style", "display: none;");
                        if (med.TimeDiscontinued.HasValue)
                            lblTimeDiscontinued.Text = ((DateTime)med.TimeDiscontinued).ToString(SessionManager.TimeDisplayFormat);
                        else
                            spnTimeDiscontinued.Attributes.Add("style", "display: none;");
                        if (med.LotNumber.HasValue())
                            lblLotNumber.Text = med.LotNumber;
                        else
                            spnLotNumber.Attributes.Add("style", "display: none;");
                    }
                    else
                    {
                        trMedDetail2.Attributes.Add("style", "display: none;");
                    }
                }
                else if (currentRepeater.ID == "rptMedicationListDiscontinued")
                {
                    if (med.AdministeredAtFacility.GetValueOrDefault(false))
                        lblAdministeredAtFacility.Text = "Yes";
                    else
                        spnAdministeredAtFacility.Attributes.Add("style", "display: none;");

                    if (med.TimeAdministered.HasValue && med.TimeDiscontinued.HasValue)
                    {
                        if (med.TimeAdministered.HasValue)
                            lblTimeAdministered.Text = ((DateTime)med.TimeAdministered).ToString(SessionManager.TimeDisplayFormat);
                        else
                            spnTimeAdministered.Attributes.Add("style", "display: none;");
                        if (med.TimeDiscontinued.HasValue)
                            lblTimeDiscontinued.Text = ((DateTime)med.TimeDiscontinued).ToString(SessionManager.TimeDisplayFormat);
                        else
                            spnTimeDiscontinued.Attributes.Add("style", "display: none;");
                    }
                    else
                    {
                        trMedDetail2.Attributes.Add("style", "display: none;");
                    }

                    if (med.Source.HasValue() && med.LastDose.HasValue())
                    {
                        if (med.Source.HasValue())
                            lblSource.Text = med.Source;
                        else
                            spnSource.Attributes.Add("style", "display: none;");

                        if (med.LastDose.HasValue())
                            lblLastDose.Text = med.LastDose;
                        else
                            spnLastDose.Attributes.Add("style", "display: none;");
                    }
                    else
                    {
                        trMedDetail4.Attributes.Add("style", "display: none;");
                    }

                    List<Medication> history = new List<Medication>();
                    history.AddRange(PatientMedsDiscontinuedDetails.Where(medication => (medication.MedicationNameID == med.MedicationNameID)).Select(medication => medication));

                    if (history.Count > 1)
                    {
                        string medHistoryList = "";
                        string sHMod = "";
                        foreach (Medication hMed in history)
                        {
                            medHistoryList += sHMod + (hMed.StartDate.HasValue ? ((DateTime)hMed.StartDate).ToShortDateString() : "");
                            sHMod = ", ";
                        }
                        if (lblMedicationHistory != null)
                        {
                            lblMedicationHistory.Text = medHistoryList;
                        }
                        rptMedicationDetails.DataSource = history;
                        rptMedicationDetails.DataBind();
                    }
                    else
                    {
                        trMed2.Attributes.Add("style", "display: none;");
                        spnMedicationHistory.Visible = false;
                        if (lblMedicationHistory != null)
                        {
                            lblMedicationHistory.Visible = false;
                        }
                        trMedDetail5.Attributes.Add("style", "display: none;");
                    }
                }
                else if (currentRepeater.ID == "rptMedicationListFromForm")
                {
                    if (med.PatientMedicationID.HasValue)
                    {
                        trMedicationContainer.Attributes.Remove("rowType");
                        trMedicationContainer.Attributes.Add("rowType", "MedicationContainer");
                    }

                    lblSerialized.Attributes.Add("jsonIndex", medCount.ToString());
                    medCount++;
                    if (med.AdministeredAtFacility.GetValueOrDefault(false))
                        lblAdministeredAtFacility.Text = "Yes";
                    else
                        spnAdministeredAtFacility.Attributes.Add("style", "display: none;");

                    if (med.TimeAdministered.HasValue || med.TimeDiscontinued.HasValue || med.LotNumber.HasValue())
                    {
                        if (med.TimeAdministered.HasValue)
                            lblTimeAdministered.Text = ((DateTime)med.TimeAdministered).ToString(SessionManager.TimeDisplayFormat);
                        else
                            spnTimeAdministered.Attributes.Add("style", "display: none;");
                        if (med.TimeDiscontinued.HasValue)
                            lblTimeDiscontinued.Text = ((DateTime)med.TimeDiscontinued).ToString(SessionManager.TimeDisplayFormat);
                        else
                            spnTimeDiscontinued.Attributes.Add("style", "display: none;");

                        if (med.LotNumber.HasValue())
                            lblLotNumber.Text = med.LotNumber;
                        else
                            spnLotNumber.Attributes.Add("style", "display: none;");
                    }
                    else
                    {
                        trMedDetail2.Attributes.Add("style", "display: none;");
                    }
                    if (med.Prescription)
                        lblPrescription.Text = "YES";
                    else
                        lblPrescription.Text = "NO";

                    if (med.PrescriptionAllowsGenericMedication)
                        lblAllowGeneric.Text = "YES";
                    else
                        lblAllowGeneric.Text = "NO";

                    if (med.Source.HasValue() && med.LastDose.HasValue())
                    {
                        if (med.Source.HasValue())
                            lblSource.Text = med.Source;
                        else
                            spnSource.Attributes.Add("style", "display: none;");

                        if (med.LastDose.HasValue())
                            lblLastDose.Text = med.LastDose;
                        else
                            spnLastDose.Attributes.Add("style", "display: none;");
                    }
                    else
                    {
                        trMedDetail5.Attributes.Add("style", "display: none;");
                    }
                }

                trMedicationContainer.Attributes.Add("sort-name", Formatting.JSSafe(lblMedName.Text));
                trMedicationContainer.Attributes.Add("sort-indication", Formatting.JSSafe(lblIndication.Text));
                trMedicationContainer.Attributes.Add("sort-startdate", Formatting.JSSafe(med.StartDate.GetValueOrDefault(DateTime.MinValue).ToString("yyyyMMdd") + med.EndDate.GetValueOrDefault(DateTime.MinValue).ToString("yyyyMMdd")));
                trMedicationContainer.Attributes.Add("sort-enddate", Formatting.JSSafe(med.EndDate.GetValueOrDefault(DateTime.MinValue).ToString("yyyyMMdd") + med.StartDate.GetValueOrDefault(DateTime.MinValue).ToString("yyyyMMdd")));

                if (readOnly)
                {
                    if (lnkEdit != null)
                        lnkEdit.Visible = false;
                    if (lnkDiscontinue != null)
                        lnkDiscontinue.Visible = false;
                    if (lnkReorder != null)
                        lnkReorder.Visible = false;
                }
            }
            else
            {
                trMedicationContainer.Attributes.Add("style", "display: none;");
            }
        }
    }

    protected void rptMedicationDetails_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Medication med = (Medication)e.Item.DataItem; //data repeater is bound to.
            HtmlTableCell td1 = (HtmlTableCell)e.Item.FindControl("td1");
            HtmlTableCell td2 = (HtmlTableCell)e.Item.FindControl("td2");
            HtmlTableCell td3 = (HtmlTableCell)e.Item.FindControl("td3");
            HtmlTableCell td4 = (HtmlTableCell)e.Item.FindControl("td4");
            HtmlTableCell td5 = (HtmlTableCell)e.Item.FindControl("td5");
            HtmlTableCell td6 = (HtmlTableCell)e.Item.FindControl("td6");
            HtmlAnchor lnkEdit = (HtmlAnchor)e.Item.FindControl("lnkEdit");

            if (med.StartDate.HasValue)
                td1.InnerText = ((DateTime)med.StartDate).ToShortDateString();

            if (med.EndDate.HasValue)
                td2.InnerText = ((DateTime)med.EndDate).ToShortDateString();

            if (med.Dosage.HasValue())
                td3.InnerText = med.Dosage;

            if (med.RouteDetail.HasValue())
                td4.InnerText = med.RouteDetail + " ";
            if (med.Strength.HasValue())
                td4.InnerText += med.Strength + " ";
            if (med.DosageFormDetail.HasValue())
                td4.InnerText += med.DosageFormDetail;

            if (med.Time.HasValue())
                td5.InnerText = med.Time;

            lnkEdit.Attributes.Add("onclick", "ShowMedicationDiv(" + med.PatientMedicationID + ", 'edit');");
            if (readOnly)
                lnkEdit.Visible = false;
        }
    }

    #endregion Page Lifecycle Events

    #region Private Methods

    private void BindMedications()
    {
        //if medicationList contains data, use it. Otherwise correct meds (patient dashboard)
        if (medicationList.Count > 0 || DocumentView == MedicationDocumentView.PhysicianOrders)
        {
            if (DocumentView == MedicationDocumentView.PhysicianOrders)
            {
                if (Mode != MedicationListMode.Details)
                    medicationList.Insert(0, new Medication()); //template row
                rptMedicationListFromForm.DataSource = medicationList;
                rptMedicationListFromForm.DataBind();
                hdnMedicationsJSONList.Value = medicationList.Where(med => med.MedicationID.HasValue).ToJSON();
            }
            else
            {
                PatientMeds = medicationList;
                patientMedicationSignatures = _medicationService.GetPatientMedicationsSignatures(PatientMeds.Select(m => m.PatientMedicationID.Value).ToList());
                GroupMedications();
            }
        }
        else
        {
            if (CurrentMedications)
            {
                if (OnlyShowActiveMedications)
                {
                    PatientMeds = PatientDocument.GetPatientMedications((int)AdmissionID).Where(med => med.Active == true && !med.OneTimeUse.GetValueOrDefault() && !med.AdministeredAtFacility.GetValueOrDefault()).ToList();
                    switch (SortBy)
                    {
                        case MedsSortOrder.Class:
                            {
                                PatientMeds.OrderByDescending(med => med.Active).ThenByDescending(med => med.OneTimeUse ?? med.AdministeredAtFacility).ThenByDescending
                                  (med => med.MedicationClass).ThenByDescending(med => med.StartDate).ThenByDescending(med => med.MedicationName);
                                break;
                            }
                        case MedsSortOrder.StartDate:
                            {
                                PatientMeds.OrderByDescending(med => med.Active).ThenByDescending(med => med.OneTimeUse ?? med.AdministeredAtFacility).ThenByDescending
                                  (med => med.StartDate).ThenByDescending(med => med.MedicationClass).ThenByDescending(med => med.MedicationName);
                                break;
                            }
                        case MedsSortOrder.Name:
                            {
                                PatientMeds.OrderByDescending(med => med.Active).ThenByDescending(med => med.OneTimeUse ?? med.AdministeredAtFacility).ThenByDescending
                                  (med => med.MedicationName).ThenByDescending(med => med.MedicationClass).ThenByDescending(med => med.StartDate);
                                break;
                            }
                    }
                }
                else
                {
                    PatientMeds = PatientDocument.GetPatientMedications((int)AdmissionID);

                    switch (SortBy)
                    {
                        case MedsSortOrder.Class:
                            {
                                PatientMeds.OrderByDescending(med => med.Active).ThenByDescending(med => med.OneTimeUse).ThenByDescending
                                  (med => med.MedicationClass).ThenByDescending(med => med.BaseMedicationName).ThenByDescending(med => med.MedicationName).ThenByDescending
                                  (med => med.EndDate).ThenByDescending(med => med.StartDate);
                                break;
                            }
                        case MedsSortOrder.StartDate:
                            {
                                PatientMeds.OrderByDescending(med => med.Active).ThenByDescending(med => med.OneTimeUse).ThenByDescending
                                  (med => med.StartDate).ThenByDescending(med => med.MedicationClass).ThenByDescending(med => med.MedicationName);
                                break;
                            }
                        case MedsSortOrder.Name:
                            {
                                PatientMeds.OrderByDescending(med => med.Active).ThenByDescending(med => med.OneTimeUse).ThenByDescending
                                  (med => med.MedicationName).ThenByDescending(med => med.MedicationClass).ThenByDescending(med => med.StartDate);
                                break;
                            }
                    }
                }
            }
            else
            {
                //GetAdmissionMedicationsDetails
                PatientMeds = PatientDocument.GetPatientMedications((int)AdmissionID).Where(med => med.AddedTypeID == 0).ToList();
                switch (SortBy)
                {
                    case MedsSortOrder.Class:
                        {
                            PatientMeds.OrderByDescending(med => med.OneTimeUse).ThenByDescending(med => med.MedicationClass).ThenByDescending
                              (med => med.BaseMedicationName).ThenByDescending(med => med.MedicationName).ThenByDescending
                              (med => med.EndDate).ThenByDescending(med => med.StartDate);
                            break;
                        }
                    case MedsSortOrder.StartDate:
                        {
                            PatientMeds.OrderByDescending(med => med.OneTimeUse).ThenByDescending(med => med.StartDate).ThenByDescending
                              (med => med.MedicationClass).ThenByDescending(med => med.BaseMedicationName).ThenByDescending(med => med.MedicationName);
                            break;
                        }
                    case MedsSortOrder.Name:
                        {
                            PatientMeds.OrderByDescending(med => med.OneTimeUse).ThenByDescending(med => med.BaseMedicationName).ThenByDescending
                             (med => med.MedicationName).ThenByDescending(med => med.MedicationClass).ThenByDescending(med => med.StartDate);
                            break;
                        }
                }
            }
            patientMedicationSignatures = _medicationService.GetPatientMedicationsSignatures(PatientMeds.Select(m => m.PatientMedicationID.Value).ToList());
            GroupMedications();
        }
    }

    private void GroupMedications()
    {
        var nonCancelledMeds = PatientMeds.Where(med => !med.IsCancelled);

        List<Medication> PatientMedsActive = new List<Medication>();
        //PatientMedsActive.AddRange(PatientMeds.Where(med => (med.Active && !(med.AdministeredAtFacility ?? false))).Select(med => med));
        PatientMedsActive.AddRange(nonCancelledMeds.Where(med => (med.Active && !(med.AdministeredAtFacility ?? false))));
        rptMedicationListActive.DataSource = PatientMedsActive;
        rptMedicationListActive.DataBind();

        if (CurrentMedications && Mode == MedicationListMode.Details && PatientMedsActive.Count == 0)
        {
            rptMedicationListActive.Visible = false;
            phNoMedications.Visible = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "hideToggleAll", "$('#tblMedicationActions').css('display','none');", true);
        }

        List<Medication> PatientMedsAdministeredAtFacility = new List<Medication>();
        //PatientMedsAdministeredAtFacility.AddRange(PatientMeds.Where(med => (med.Active && (med.AdministeredAtFacility ?? false))).Select(med => med));
        PatientMedsAdministeredAtFacility.AddRange(nonCancelledMeds.Where(med => (med.Active && (med.AdministeredAtFacility ?? false))));

        rptMedicationListAdministeredAtFacility.DataSource = PatientMedsAdministeredAtFacility;
        rptMedicationListAdministeredAtFacility.DataBind();

        if (Mode == MedicationListMode.Details && PatientMedsAdministeredAtFacility.Count == 0)
            rptMedicationListAdministeredAtFacility.Visible = false;

        List<Medication> PatientMedsDiscontinued = new List<Medication>();
        List<Medication> PatientMedsDiscontinuedMain = new List<Medication>();
        //PatientMedsDiscontinued.AddRange(PatientMeds.Where(med => !(med.Active)).Select(med => med));
        PatientMedsDiscontinued.AddRange(nonCancelledMeds.Where(med => !(med.Active)));
        PatientMedsDiscontinuedDetails.Clear(); //make sure it's emptied for rebinding
        Medication currentMed = new Medication();
        foreach (Medication med in PatientMedsDiscontinued)
        {
            if (!med.Validated.GetValueOrDefault(false) || med.MedicationNameID != currentMed.MedicationNameID)
            {
                PatientMedsDiscontinuedMain.Add(med); //Add med if it's a custom med or a new fdb med
            }
            PatientMedsDiscontinuedDetails.Add(med);

            currentMed = med;
        }

        rptMedicationListDiscontinued.DataSource = PatientMedsDiscontinuedMain;
        rptMedicationListDiscontinued.DataBind();

        var cancelledMeds = new List<Medication>();
        cancelledMeds.AddRange(PatientMeds.Where(med => med.IsCancelled));

        rptMedicationListCancelled.DataSource = cancelledMeds;
        rptMedicationListCancelled.DataBind();

        if (Mode == MedicationListMode.Details)
        {
            rptMedicationListActive.Visible = PatientMedsActive.Count > 0;
            rptMedicationListAdministeredAtFacility.Visible = PatientMedsAdministeredAtFacility.Count > 0;
            rptMedicationListDiscontinued.Visible = PatientMedsDiscontinuedMain.Count > 0;
            rptMedicationListCancelled.Visible = cancelledMeds.Count > 0;
        }
    }

    private bool HasRequiredInformation(PatientDocument doc)
    {
        return !string.IsNullOrWhiteSpace(doc.FirstName) &&
            !string.IsNullOrWhiteSpace(doc.LastName) &&
            doc.Address != null &&
            !string.IsNullOrWhiteSpace(doc.Address.AddressLine1) &&
            !string.IsNullOrWhiteSpace(doc.Address.ZipCode);
    }

    protected void GenerateClientScript(PatientDocument patient)
    {

        var showExternalHistory = HasRequiredInformation(patient);
        var verb = Mode == MedicationListMode.AddModify ? "addModify" : "details";

        var toggleMedicationView = $"$(document).ready(function(){{ToggleView('{verb}', '" + DocumentView.GetValueOrDefault(MedicationDocumentView.NoneSpecified).ToString() + "'," + showExternalHistory.ToString().ToLower() + ");});";

        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "toggleMedicationView", toggleMedicationView, true);
        StartupClientScript.AppendLine(toggleMedicationView);

        string medicationSearchPage = "$(document).ready(function(){medicationSearchPage = '" + txtMedName.ListProviderURI + "';});";
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "medicationSearchPage", medicationSearchPage, true);
        ClientScriptBlock.AppendLine(medicationSearchPage);

        string medicationDates = "$(document).ready(function(){medicationDateMin = '" + DateTime.MinValue.ToShortDateString() + "';medicationDateMax = '" + DateTime.MaxValue.ToShortDateString() + "';});";
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "medicationDates", medicationDates, true);
        ClientScriptBlock.AppendLine(medicationDates);

        string medicationBlankJSONImportMedicationVar = "$(document).ready(function(){medicationBlankJSONImportMedication = $.parseJSON('" + Formatting.JSSafe((new ImportMedication()).ToJSON()) + "');});";
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "medicationBlankJSONImportMedicationVar", medicationBlankJSONImportMedicationVar, true);
        ClientScriptBlock.AppendLine(medicationBlankJSONImportMedicationVar);

        string medicationBlankJSONMedicationVar = "$(document).ready(function(){medicationBlankJSONMedication = $.parseJSON('" + Formatting.JSSafe((new Medication()).ToJSON()) + "');});";
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "medicationBlankJSONMedicationVar", medicationBlankJSONMedicationVar, true);
        ClientScriptBlock.AppendLine(medicationBlankJSONMedicationVar);

        if (DocumentView.HasValue)
        {
            string medicationParentForm = "$(document).ready(function(){medicationParentForm = '" + DocumentView.ToString() + "';});";
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "medicationParentForm", medicationParentForm, true);
            ClientScriptBlock.AppendLine(medicationParentForm);

            List<Medication> PatientMedsForJSON = medicationList;

            if (PatientMedsForJSON.Count > 0)
                PatientMedsForJSON.RemoveAt(0);

            string medicationJSONMedicationListVar = "$(document).ready(function(){medicationJSONMedicationList = $.parseJSON('" + Formatting.JSSafe(PatientMedsForJSON.ToJSON()) + "');});";
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "medicationJSONMedicationListVar", medicationJSONMedicationListVar, true);
            ClientScriptBlock.AppendLine(medicationJSONMedicationListVar);
        }
        if (!Page.IsPostBack)
        {
            StringBuilder pharmacyCache = new StringBuilder();

            //get pharmacies for edit
            foreach (var med in PatientMeds)
            {
                if (string.IsNullOrWhiteSpace(med.PharmacyNCPDPID))
                    continue;
                if (pharmacyList.Any(pharmacy => pharmacy.NCPDPID == med.PharmacyNCPDPID))
                    continue;

                var pharm = Methods.GetAsyncResult(() => _pharmacyService.GetPharmacy(med.PharmacyNCPDPID, CurrentFacility.FacilityID));
                if (pharm != null)
                {
                    var newPharmacy = _mapper.Map<PharmacyTO>(pharm);

                    pharmacyList.Add(newPharmacy);
                }
            }

            var jsonPharmacyList = pharmacyList.Select(pharmacy => new
            {
                PharmacyID = "", //blank becasue we dont need it
                NCPDPID = pharmacy.NCPDPID,
                Name = pharmacy.PharmacyName,
                Address = pharmacy.Address.FormattedAddress(),
                Street = pharmacy.Address.AddressLine1,
                Phone = pharmacy.PharmacyPhone.FormattedNumber,
                Fax = pharmacy.PharmacyFax.FormattedNumber
            }).ToJSON();

            hdnMedicationsPharmacyCache.Value = jsonPharmacyList;
        }

        if (!this.Page.ClientScript.IsClientScriptIncludeRegistered("jsonString"))
            this.Page.ClientScript.RegisterClientScriptInclude("jsonString", this.Page.ResolveUrl("~/include/json2.js"));

        if (!this.Page.ClientScript.IsClientScriptIncludeRegistered("MedicationUserControlMethods"))
            this.Page.ClientScript.RegisterClientScriptInclude("MedicationUserControlMethods", this.Page.ResolveUrl("~/include/MedicationMethods.js"));

        if (!this.Page.ClientScript.IsClientScriptIncludeRegistered("MedicationAlerts"))
            this.Page.ClientScript.RegisterClientScriptInclude("MedicationAlerts", this.Page.ResolveUrl("~/include/MedicationAlerts.js"));

        if (!this.Page.ClientScript.IsClientScriptIncludeRegistered("MedicationDateFormatMethods"))
            this.Page.ClientScript.RegisterClientScriptInclude("MedicationDateFormatMethods", this.Page.ResolveUrl("~/include/DateFormat.js"));

        StringBuilder sbSetVars = new StringBuilder();
        sbSetVars.AppendLine("hdnPharmacyID = $('#" + hdnPharmacyID.ClientID + "');");
        sbSetVars.AppendLine("hdnPharmacyNCPDPID = $('#" + hdnPharmacyNCPDPID.ClientID + "');");
        sbSetVars.AppendLine("hdnPharmacyHasEpcs = $('#" + hdnPharmacyHasEpcs.ClientID + "');");
        sbSetVars.AppendLine("lnkPharmacyChange = $('#" + lnkPharmacyChange.ClientID + "');");
        sbSetVars.AppendLine("lblPharmacyName = $('#" + lblPharmacyName.ClientID + "');");

        sbSetVars.AppendLine("customMedicationsCheckFormWarnings = '" + customCheckForWarnings.ClientID + "';");
        sbSetVars.AppendLine("searchPharmacyURL = '" + ResolveUrl("~/Pharmacy/PharmacySearch.aspx") + "';");
        sbSetVars.AppendLine("medicationAllowCustomMeds = " + allowCustomMeds.ToString().ToLower() + ";");
        sbSetVars.AppendLine("medicationDrugDrugEnabled = " + drugDrugEnabled.ToString().ToLower() + ";");
        sbSetVars.AppendLine("medicationDrugAllergyEnabled = " + drugAllergyEnabled.ToString().ToLower() + ";");
        sbSetVars.AppendLine("medicationDrugFormularyEnabled = " + drugFormularyEnabled.ToString().ToLower() + ";");
        sbSetVars.AppendLine("medicationShowInteractionWarningsOnAdd = " + ShowInteractionWarningsOnAdd.ToString().ToLower() + ";");
        sbSetVars.AppendLine("AJAXMedicationGetURL = '" + ResolveUrl("~/Patient/AJAXMedicationGet.aspx") + "';");
        sbSetVars.AppendLine("AJAXFormularyGetURL = '" + ResolveUrl("~/MedicationList/GetPatientFormularies") + "?encPatientID=" + PatientID.EncryptForQueryString() + "';");
        sbSetVars.AppendLine("AJAXDrugInteractionCheckURL = '" + ResolveUrl("~/Patient/AJAXDrugInteractionCheck.aspx") + "?PatientID=" + PatientID.EncryptForQueryString() + "';");
        sbSetVars.AppendLine("AJAXSendEPrescriptionURL = '" + ResolveUrl("~/PhysicianOrders/AJAXSendEPrescription.aspx") + "?PatientID=" + PatientID.EncryptForQueryString() + "&medIndex=';");
        sbSetVars.AppendLine("AJAXUpdatePatientURL = '" + ResolveUrl("~/Patient/AJAXUpdatePatientInfo.aspx") + "?PatientID=" + PatientID.EncryptForQueryString() + "';");
        sbSetVars.AppendLine("AJAXCheckCaregiverEPrescribeURL = '" + ResolveUrl("~/PhysicianOrders/AJAXCheckCaregiverEPrescription.aspx") + "';");
        sbSetVars.AppendLine("AJAXGetExternalMedicationHistoryURL = '" + ResolveUrl("~/MedicationList/GetExternalMedicationHistory") + "?encPatientID=" + PatientID.EncryptForQueryString() + "';");
        sbSetVars.AppendLine("UpdatePatientConsentURL = '" + ResolveUrl("~/Patient/UpdatePatientConsent") + "?encPatientID=" + PatientID.EncryptForQueryString() + "';");
        sbSetVars.AppendLine("medicationPhysicianOrders = " + ((DocumentView == MedicationDocumentView.PhysicianOrders) ? "true;" : "false;"));
        sbSetVars.AppendLine("medicationCanEPrescibe = " + canEPrescribe.ToString().ToLower() + ";");
        sbSetVars.AppendLine("medicationModifyView = " + IsModifyView.ToString().ToLower() + ";");
        sbSetVars.AppendLine("AJAXMedicationGetDEAClassification = '" + ResolveUrl("~/Patient/AJAXMedicationGetDEAClassification.aspx") + "';");
        sbSetVars.AppendLine("medicationHistory = " + this.CurrentFacility.Settings.HasSetting("MedicationHistory").ToString().ToLower() + ";");
        sbSetVars.AppendLine(string.Format("userid = {0}; admissionid = {1}; patientid = {2};", CurrentUser.UserID, AdmissionID, PatientID));
        sbSetVars.AppendLine("medicationGetMedicationsURL = '" + ResolveUrl("~/MedicationList/GetPatientMedications?encAdmissionID=") + AdmissionID.EncryptForQueryString() + "&encPatientID=" + PatientID.EncryptForQueryString() + "';");
        sbSetVars.AppendLine("MedsPatientID='" + PatientID.EncryptForQueryString() + "';");
        sbSetVars.AppendLine("SignalRPatientId='" + _Obfuscator.EncryptForQueryString(PatientID?.ToString()) + "';");
        sbSetVars.AppendLine("medicationCancelURL = '" + ResolveUrl("~/PhysicianConsole/StaticTabs/Medications/Cancel" + "';"));
        sbSetVars.AppendLine("MedsAdmissionID = '" + AdmissionID.EncryptForQueryString() + "';");
        var patientDobString = "";
        if (patient.DateOfBirth.HasValue)
            patientDobString = " (DOB: " + patient.DateOfBirth?.ToShortDateString() + ")";

        sbSetVars.AppendLine("MedsPatientName = '" + Uri.EscapeDataString(patient.FirstName) + ", " + Uri.EscapeDataString(patient.LastName) + patientDobString + "';");

        if (CurrentFacility.Settings.HasSetting("Alerts") && AlertRepository.FacilityHasAlertsFor(CurrentFacility.FacilityID, new List<Medication>()))
        {
            sbSetVars.AppendLine("usingMedicationAlerts = true;");
        }

        if (VisitID.HasValue)
        {
            sbSetVars.AppendLine("medicationAddURL = '" + ResolveUrl("~/PhysicianConsole/StaticTabs/Medications/Add?encPatientID=") + PatientID.EncryptForQueryString() + "&encVisitID=" + VisitID.Value.EncryptForQueryString() + "';");
            sbSetVars.AppendLine("medicationDeleteURL = '" + ResolveUrl("~/PhysicianConsole/StaticTabs/Medications/Delete?encPatientID=") + PatientID.EncryptForQueryString() + "&encVisitID=" + VisitID.Value.EncryptForQueryString() + "';");
            sbSetVars.AppendLine("medicationImportURL = '" + ResolveUrl("~/PhysicianConsole/Medications/Import?encPatientID=") + PatientID.EncryptForQueryString() + "&encVisitID=" + VisitID.Value.EncryptForQueryString() + "';");
            sbSetVars.AppendLine("visitid = " + VisitID + ";");
        }
        else
        {
            sbSetVars.AppendLine("medicationAddURL = '" + ResolveUrl("~/PhysicianConsole/StaticTabs/Medications/Add?encPatientID=") + PatientID.EncryptForQueryString() + "&encAdmissionID=" + AdmissionID.Value.EncryptForQueryString() + "';");
            sbSetVars.AppendLine("medicationDeleteURL = '" + ResolveUrl("~/PhysicianConsole/StaticTabs/Medications/Delete?encPatientID=") + PatientID.EncryptForQueryString() + "&encAdmissionID=" + AdmissionID.Value.EncryptForQueryString() + "';");
            sbSetVars.AppendLine("medicationImportURL = '" + ResolveUrl("~/PhysicianConsole/Medications/Import?encPatientID=") + PatientID.EncryptForQueryString() + "&encAdmissionID=" + AdmissionID.EncryptForQueryString() + "';");
        }

        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setMedicationControlVars", sbSetVars.ToString(), true);
        StartupClientScript.AppendLine(sbSetVars.ToString());

        if (IE || IE7)
        {
            string ieTweak = "$(document).ready(function(){$('#medActionTabs').addClass('minimizeIE');});";
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "ieTweak", ieTweak, true);
            ClientScriptBlock.AppendLine(ieTweak);
        }

        string scriptFile = Page.ResolveUrl("~/include/underscore.min.js");
        Page.ClientScript.RegisterClientScriptInclude(this.GetType(), "scriptFile", scriptFile);
    }

    protected void btnUpdateWithReconciledList_Click(object sender, EventArgs e)
    {
        BindMedications();
        SetupCDAReconciliation();
    }

    protected void btnConfirmMedicationDelete_Click(object sender, EventArgs e)
    {
        if (medPMID.Value.HasValue())
        {
            PatientMedicationTO med = new PatientMedicationTO();
            med.UserID = CurrentUser.UserID;
            med.AdmissionID = AdmissionID;
            med.DateAdded = DateTime.Now.AddHours(SessionFactory.GetSessionManager().HourDifferenceBetweenPittsburgh);
            med.PatientMedicationID = Formatting.ToNullableInt(medPMID.Value);
            Medications.DeleteMedication(med);
            LogManager.Log(LoggingTypes.Deleted, "Patient Medications", GetContext());
            BindMedications();
        }
    }

    protected void btnMedicationSubmit_Click(object sender, EventArgs e)
    {
        Medication med = new Medication();

        if (hdnMedicationsJSONList.Value.HasValue())
        {
            JavaScriptSerializer js = new JavaScriptSerializer();
            Medication medForInteractions = js.Deserialize<Medication>(hdnMedicationsJSONList.Value);

            med.AllergyInteractions = medForInteractions.AllergyInteractions;
            med.DrugInteractions = medForInteractions.DrugInteractions;
        }

        if (VisitID.HasValue)
        {
            var visit = _visitService.GetVisit(VisitID);
            med.SupervisingPhysicianId = visit?.SupervisingPhysicianID;
        }

        med.PatientID = PatientID;
        med.AdmissionID = AdmissionID;
        med.UserID = CurrentUser.UserID;
        med.DateAdded = DateTime.Now.AddHours(SessionFactory.GetSessionManager().HourDifferenceBetweenPittsburgh);

        med.FacilityID = CurrentFacility.FacilityID;
        med.SyncUserID = SessionFactory.GetSessionManager().SyncUserID;
        med.PatientMedicationID = Formatting.ToNullableInt(medPMID.Value);
        med.Validated = false;

        if (medIsCustomMed.Value != "false")
        {
            med.MedicationID = Formatting.ToNullableInt(medCustomMedicationID.Value);
            med.MedicationName = txtMedName.Text;
            med.RouteDetail = txtRoute.Text;
            med.DosageFormDetail = txtDosageType.Text;
            med.FullMedicationStrength = txtStrength.Text;
        }
        else
        {
            med.Validated = true;
            med.MedicationID = Formatting.ToNullableInt(medFirstDataBankMedicationID.Value);
            med.BaseMedicationName = txtMedName.Text;
            med.RoutedMedicationID = Formatting.ToNullableInt(Request.Form[ddlRoute.UniqueID]);
            string ddlStrengthValue = Request.Form[ddlStrength.UniqueID];
            if (ddlStrengthValue.HasValue() && ddlStrengthValue.IndexOf("_") > 0)
            {
                med.FullMedicationStrength = ddlStrengthValue.Split(new char[] { '_' })[0];
                med.FullMedicationStrengthUOM = ddlStrengthValue.Split(new char[] { '_' })[1];
            }
            med.RoutedDosageFormMedicationID = Formatting.ToNullableInt(Request.Form[ddlDosageType.UniqueID]);
        }
        med.Dosage = txtDoseQuantity.Text;
        med.FrequencyCode = Formatting.ToNullableInt(Request.Form[ddlFrequency.UniqueID]);
        var selectedFrequency = ddlFrequency.Items.FindByValue(med.FrequencyCode.ToString());
        if (selectedFrequency != null)
        {
            med.Frequency = selectedFrequency.Text;
            med.FrequencyOtherText = med.Frequency.ToLower() == "other" ? txtFrequencyOther.Text : "";
        }
        else
        {
            med.Frequency = "";
            med.FrequencyOtherText = "";
        }
        med.Duration = txtDuration.Text;
        med.Reason = txtReason.Value;
        med.MedicationClass = spnMedicationClass.InnerText;
        med.Time = txtTime.Value;
        med.Prescription = chkPrescription.Checked;
        med.Instructions = txtNoteToPharmacy.Value;
        med.StartDate = Formatting.ToNullableDateTime(dtMedicationStartDate.Text);
        med.EndDate = Formatting.ToNullableDateTime(dtMedicationEndDate.Text);
        med.Active = !chkDiscontinued.Checked;
        med.AdministeredAtFacility = chkAdministeredAtFacility.Checked;
        med.AdverseReaction = txtAdverseReaction.Value;
        if (txtTimeAdministered.Text.HasValue())
            med.TimeAdministered = Formatting.ToNullableDateTime(txtTimeAdministered.Text);
        if (txtTimeDiscontinued.Text.HasValue())
            med.TimeDiscontinued = Formatting.ToNullableDateTime(txtTimeDiscontinued.Text);
        if (txtLotNumber.Value.HasValue())
            med.LotNumber = txtLotNumber.Value;
        med.LastDose = dtMedicationLastDose.Text;
        med.SourceCode = Formatting.ToNullableInt(ddlSource.SelectedItem.Value);
        med.Source = ddlSource.SelectedItem.Text;
        if (chkPrescription.Checked)
        {
            med.PrescriptionAllowsGenericMedication = chkGeneric.Checked;

            if (chkEPrescribe.Checked)
            {
                if (int.TryParse(hdnPharmacyNCPDPID.Value, out int n))
                {
                    med.PharmacyNCPDPID = hdnPharmacyNCPDPID.Value;
                }
                else
                {
                    med.PharmacyNCPDPID = hdnPharmacyNCPDPID.Value.DecryptFromQueryString();
                }
            }

            med.NumberOfUnits = txtNumUnits.Text;
            med.NumberOfRefills = txtNumRefills.Text;
            med.RxFillIndicator = NetHealth.Services.EPrescriptionMessages.Enums.RxFillIndicator.AllFillStatuses.GetDescription();
            med.EPrescribe = chkEPrescribe.Checked;
        }

        int patientMedicationID;
        if (medPMID.Value.HasValue())
        {
            patientMedicationID = Medications.UpdateMedication(med, medAction.Value);
            LogManager.Log(LoggingTypes.Modified, "Patient Medications", GetContext());
        }
        else
        {
            patientMedicationID = Medications.AddMedication(med);
            LogManager.Log(LoggingTypes.Created, "Patient Medications", GetContext());
        }

        if ((bool)med.Validated && (radInteractionDiscontinue.Checked || radInteractionOverride.Checked))
        {
            foreach (DrugAllergyInteraction allergyInteraction in med.AllergyInteractions)
            {
                DrugInteractionTO interaction = new DrugInteractionTO();
                interaction.InteractionID = allergyInteraction.InteractionID;
                interaction.FacilityID = med.FacilityID;
                interaction.PatientID = med.PatientID;
                interaction.UserID = med.UserID;
                interaction.AdmissionID = AdmissionID;
                interaction.PhysicianRationale = allergyInteraction.PhysicianRationale;

                Medications.DrugInteractionsClose(med.MedicationID, interaction);
            }
            foreach (DrugDrugInteraction drugInteraction in med.DrugInteractions)
            {
                DrugInteractionTO interaction = new DrugInteractionTO();
                interaction.InteractionID = drugInteraction.InteractionID;
                interaction.FacilityID = med.FacilityID;
                interaction.PatientID = med.PatientID;
                interaction.UserID = med.UserID;
                interaction.AdmissionID = AdmissionID;
                interaction.PhysicianRationale = drugInteraction.PhysicianRationale;

                Medications.DrugInteractionsClose(med.MedicationID, interaction);
            }
        }
        //Redirect to self to prevent resubmission on refresh

        if (!String.IsNullOrEmpty(this.RedirectURL))
            Response.Redirect(this.RedirectURL, true);
        else
            Response.Redirect(Request.RawUrl, true);

    }

    protected void dtMedicationEndDate_ServerValidate(object source, ServerValidateEventArgs args)
    {
        args.IsValid = (!chkDiscontinued.Checked || dtMedicationEndDate.Text.HasValue());
    }

    protected void ddlSortBy_Changed(object sender, EventArgs e)
    {
        if (ddlSortBy.SelectedValue == "1")
            SortBy = MedsSortOrder.Class;
        if (ddlSortBy.SelectedValue == "2")
            SortBy = MedsSortOrder.StartDate;
        if (ddlSortBy.SelectedValue == "3")
            SortBy = MedsSortOrder.Name;
    }

    #endregion Private Methods

    #region Public Methods

    public void SignReconciliation(int UserSignedID)
    {
        var reconciliation = MedicationReconciliation ?? Medications.GetActiveReconciliationForAdmission(AdmissionID.Value);
        var signature = new PatientMedicationReconciliationSignatureTO();
        var timeStamp = DateTime.Now.AddHours(SessionFactory.GetSessionManager().HourDifferenceBetweenPittsburgh);

        if (reconciliation == null)
        {
            //Since there is no active reconciliation create a new one
            reconciliation = new PatientMedicationReconciliation();
            reconciliation.AdmissionID = AdmissionID;
            reconciliation.UserID = CurrentUser.UserID;
            reconciliation.DateAdded = timeStamp;
            reconciliation.LastUpdated = DateTime.Now.AddHours(SessionFactory.GetSessionManager().HourDifferenceBetweenPittsburgh);
            reconciliation.LastUpdatedBy = CurrentUser.UserID;
            reconciliation.Medications = PatientMeds;
            reconciliation.Active = true;
            reconciliation.PatientMedicationReconciliationID = Medications.AddReconciliation(reconciliation);
        }

        var UserSigned = NetHealth.WoundExpert.Security.Admin.Users.GetUser(UserSignedID);
        signature.PatientMedicationReconciliationID = reconciliation.PatientMedicationReconciliationID;
        signature.UserID = CurrentUser.UserID;
        signature.UserIDSigned = UserSignedID;
        signature.UserNameSigned = UserSigned.Username;
        signature.UserNameSignedFirstName = UserSigned.FirstName;
        signature.UserNameSignedLastName = UserSigned.LastName;
        signature.UserNameSignedCredentials = UserSigned.Credentials;
        signature.VisitID = VisitID;
        signature.DateAdded = timeStamp;
        signature.SignedVersion = 1;
        PatientMedicationReconciliationSignatureID = Medications.SignReconcilation(signature);
    }

    public void RenderMedications()
    {
        PrepForRender();
        //Set Facility Settings
        FacilitySettingsContainer settings = CurrentFacility.Settings;
        drugAllergyEnabled = settings.HasSetting("MedsDrugAllergy");
        drugDrugEnabled = settings.HasSetting("MedsDrugDrug");
        //allowCustomMeds = settings.HasSetting("MedsAllowCustomMeds");
        allowCustomMeds = true;
        patientInteractionWarningsEnabled = settings.HasSetting("MedsShowInteractionWarnings");
        patientPhysicianRationaleEnabled = settings.HasSetting("MedsShowPhysicianRationale");
        ePrescriptionsEnabled = settings.HasSetting("MedsEprescriptions");
        drugFormularyEnabled = settings.HasSetting("MedsDrugFormulary");
        standAloneAllergyListEnabled = settings.HasSetting("StandaloneAllergyList");

        //These hidden fields were added for importing and applying warnings
        hdnDrugWarning.Value = drugDrugEnabled.ToString();
        hdnAllergyWarning.Value = drugAllergyEnabled.ToString();
        hdnPatientInteractionWarningsEnabled.Value = patientInteractionWarningsEnabled.ToString();
        hdnPatientPhysicianRationaleEnabled.Value = patientPhysicianRationaleEnabled.ToString();

        if (ddlSortBy.SelectedValue == "1")
            SortBy = MedsSortOrder.Class;
        if (ddlSortBy.SelectedValue == "2")
            SortBy = MedsSortOrder.StartDate;
        if (ddlSortBy.SelectedValue == "3")
            SortBy = MedsSortOrder.Name;

        if ((DocumentView.HasValue || DocumentView != MedicationDocumentView.NoneSpecified) && Mode == MedicationListMode.Details)
            spnMedicationSorting.Attributes.Remove("showWhenViewing"); //don't want the sort dropdown for details view on forms

        if (DocumentView != MedicationDocumentView.PhysicianOrders || !IsPostBack)
            BindMedications();

        txtMedName.ListProviderURI = ResolveUrl("~/Patient/AJAXMedicationSearch.aspx?searchType=root&PID=" + PatientID.EncryptForQueryString());
        txtMedName.SuggestionListWidth = 450;
        txtMedName.zIndexOverride = 1005;
        spnUseCustomMed.Visible = allowCustomMeds;



        if (!Page.IsPostBack)
        {
            btnMedicationSubmit.ImageUrl = ResolveUrl("~/images/btn_submit.gif");
            btnFakeMedicationsSubmit.ImageUrl = ResolveUrl("~/images/btn_submit.gif");
            btnMedicationCancel.ImageUrl = ResolveUrl("~/images/cancel.gif");
            btnMedicationSubmit.Attributes.Add("keydownbehavior", "ignore");
            btnMedicationCancel.Attributes.Add("keydownbehavior", "ignore");

            btnConfirmMedicationDelete.ImageUrl = ResolveUrl("~/images/btn_Yes.gif");
            btnConfirmMedicationDeleteCancel.ImageUrl = ResolveUrl("~/images/btn_No.gif");
            imgConfirmMedicationDeleteClose.Src = ResolveUrl("~/images/btn_close.gif");
            btnConfirmMedicationDelete.Attributes.Add("keydownbehavior", "ignore");
            btnConfirmMedicationDeleteCancel.Attributes.Add("keydownbehavior", "ignore");
            imgConfirmMedicationDeleteClose.Attributes.Add("keydownbehavior", "ignore");

            btnMedicationCustomWarningOk.ImageUrl = ResolveUrl("~/images/btn_Yes.gif");
            btnMedicationCustomWarningCancel.ImageUrl = ResolveUrl("~/images/btn_No.gif");
            imgMedicationCustomWarning.Src = ResolveUrl("~/images/btn_close.gif");
            btnMedicationCustomWarningOk.Attributes.Add("keydownbehavior", "ignore");
            btnMedicationCustomWarningCancel.Attributes.Add("keydownbehavior", "ignore");
            imgMedicationCustomWarning.Attributes.Add("keydownbehavior", "ignore");

            btnEditMedicationYes.ImageUrl = ResolveUrl("~/images/btn_Yes.gif");
            btnEditMedicationNo.ImageUrl = ResolveUrl("~/images/btn_No.gif");
            imgEditMedicationClose.Src = ResolveUrl("~/images/btn_close.gif");
            btnEditMedicationYes.Attributes.Add("keydownbehavior", "ignore");
            btnEditMedicationNo.Attributes.Add("keydownbehavior", "ignore");
            imgEditMedicationClose.Attributes.Add("keydownbehavior", "ignore");

            btnCancelMedicationYes.ImageUrl = ResolveUrl("~/images/btn_Yes.gif");
            btnCancelMedicationNo.ImageUrl = ResolveUrl("~/images/btn_No.gif");
            imgCancelMedicationClose.Src = ResolveUrl("~/images/btn_close.gif");
            btnCancelMedicationYes.Attributes.Add("keydownbehavior", "ignore");
            btnCancelMedicationNo.Attributes.Add("keydownbehavior", "ignore");
            imgCancelMedicationClose.Attributes.Add("keydownbehavior", "ignore");

            btnPreviousAdverseReactionWarningYes.ImageUrl = ResolveUrl("~/images/btn_Yes.gif");
            btnPreviousAdverseReactionWarningNo.ImageUrl = ResolveUrl("~/images/btn_No.gif");
            imgPreviousAdverseReactionWarningClose.Src = ResolveUrl("~/images/btn_close.gif");
            btnPreviousAdverseReactionWarningYes.Attributes.Add("keydownbehavior", "ignore");
            btnPreviousAdverseReactionWarningNo.Attributes.Add("keydownbehavior", "ignore");
            imgPreviousAdverseReactionWarningClose.Attributes.Add("keydownbehavior", "ignore");

            btnMedicationValidationOk.ImageUrl = ResolveUrl("~/images/btn_close_large.gif");
            imgMedicationValidationOk.Src = ResolveUrl("~/images/btn_close.gif");
            btnMedicationValidationOk.Attributes.Add("keydownbehavior", "ignore");
            imgMedicationValidationOk.Attributes.Add("keydownbehavior", "ignore");

            btnMedicationInteractionDetails.ImageUrl = ResolveUrl("~/images/btn_close_large.gif");
            imgMedicationInteractionDetails.Src = ResolveUrl("~/images/btn_close.gif");
            btnMedicationInteractionDetails.Attributes.Add("keydownbehavior", "ignore");
            imgMedicationInteractionDetails.Attributes.Add("keydownbehavior", "ignore");

            btnMedicationCancellationDisallowedOk.ImageUrl = ResolveUrl("~/images/btn_close_large.gif");
            imgMedicationCancellationDisallowedClose.Src = ResolveUrl("~/images/btn_close.gif");
            btnMedicationCancellationDisallowedOk.Attributes.Add("keydownbehavior", "ignore");
            imgMedicationCancellationDisallowedClose.Attributes.Add("keydownbehavior", "ignore");

            divSignMedications.Visible = _medicationService.GetPatientFilteredMedications(PatientMeds).Count > 0 && Mode == MedicationListMode.AddModify;

            imgMedicationReports.Src = ResolveUrl("~/images/down_arrow.gif");

            lblAdministeredAtFacility.Attributes.Add("for", chkAdministeredAtFacility.ClientID);
            lblDiscontinued.Attributes.Add("for", chkDiscontinued.ClientID);

            btnMedicationDelete.Src = ResolveUrl("~/styles/SiteSpecificThemes/RequiredImages/" + this.Page.Request.Url.Host + ".Delete.gif");
            btnMedicationDelete.Attributes.Add("keydownbehavior", "ignore");

            var _sources = codeTableService.GetCodeTable("MedicationSource", CurrentFacility.FacilityList, CurrentFacility.FacilityID);
            
            ddlSource.Items.Add(new ListItem("", ""));
            ddlSource.AppendDataBoundItems = true;
            ddlSource.DataSource = _sources;
            ddlSource.DataValueField = "Value";
            ddlSource.DataTextField = "Description";
            ddlSource.DataBind();

            if (
              DocumentView != MedicationDocumentView.PhysicianOrders && DocumentView != MedicationDocumentView.Prescription && DocumentView != MedicationDocumentView.Report)
                SetupCDAReconciliation();

            var facility = facilityService.GetFacility(CurrentFacility.FacilityID);
            if (facility.FacilityAddress.State == "WA")
            {
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "stateCheck", "isWashington = true;", true);
            }
            CancelMedicationsTab.Visible = true;
        }

        if (DocumentView != MedicationDocumentView.PhysicianOrders)
        {
            chkPrescription.Disabled = true;
            chkGeneric.Disabled = true;
        }

        if (DocumentView == MedicationDocumentView.PhysicianOrders)
        {
            //can only eprescribe from phys orders, and only on add not modify
            if (ePrescriptionsEnabled)
                canEPrescribe = true;

            //set default pharmacy
            PatientDocument patient = DocumentLibrary.Find<PatientDocument>(PatientID.Value);

            if (Request.QueryString["PharmacyNCPDPID"].HasValue())
                InitializePharmacyInfo(Request.QueryString["PharmacyNCPDPID"].DecryptFromQueryString());
            else if (patient.PharmacyID.HasValue && !patient.PharmacyNCPDPID.HasValue())
            {
                lblPharmacyName.Text = "Custom";
                lnkPharmacyChange.Text = "Change to e-prescribe";
            }
            else if (patient.PharmacyNCPDPID.HasValue())
                InitializePharmacyInfo(patient.PharmacyNCPDPID);

            // Can't change pharmacy if we're doing Denied, NewRx to Follow
            if (!string.IsNullOrEmpty(Request.QueryString["RelatesToMessageID"]))
                lnkPharmacyChange.Visible = false;

            var _UOM = Methods.GetAsyncResult(() => MedicationUIService.GetSureScriptsUnitsOfMeasureActiveList(CurrentUser, CurrentFacility));

            ddlNumUnitsUnits.Items.Add(new ListItem("--Select a Unit--", ""));
            ddlNumUnitsUnits.AppendDataBoundItems = true;
            ddlNumUnitsUnits.DataSource = _UOM;
            ddlNumUnitsUnits.DataValueField = "Value";
            ddlNumUnitsUnits.DataTextField = "Description";
            ddlNumUnitsUnits.DataBind();

            CheckForMissingPatientInfo(patient);
        }
        SetPatientAllergies();

        GetBrowser();

        if (Visible)
        {
            PatientDocument patient = DocumentLibrary.Find<PatientDocument>(PatientID.Value);
            GenerateClientScript(patient);

            if (readOnly)
            {
                lnkGetExternalMedicationHistories.Visible = false;
                string disableAddMeds = "$(document).ready(function(){$('#divAddMedication').css('display', 'none');});";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "disableAddMeds", disableAddMeds, true);
            }

            if (Mode == MedicationListMode.AddModify)
            {
                string encryptedAdmissionID = AdmissionID.EncryptForQueryString();
                string encryptedPatientID = PatientID.EncryptForQueryString();
                string path = ResolveUrl("~/Patient/MedicationReconciliationDetails.aspx");

                if (!this.VisitID.HasValue)
                    lnkCurrentMedications.InnerText = "Complete Medication List";

                lnkAdmissionMedications.Attributes["onclick"] = "CreateFullScreenModal('" + path + "?AdmissionID=" + encryptedAdmissionID + "&PatientID=" + encryptedPatientID + "&Admission=1');";
                lnkCurrentMedications.Attributes["onclick"] = "CreateFullScreenModal('" + path + "?AdmissionID=" + encryptedAdmissionID + "&PatientID=" + encryptedPatientID + "&Current=1');";
                lnkDischargeReport.Attributes["onclick"] = "CreateFullScreenModal('" + path + "?AdmissionID=" + encryptedAdmissionID + "&PatientID=" + encryptedPatientID + "&Discharge=1');";
                lnkShowreconciliationHistory.Attributes["onclick"] = string.Format("ShowReconciliationHistory('{0}');", encryptedAdmissionID);
                lnkMedicationReconciliation.Attributes["onclick"] = "CreateFullScreenModal('" + path + "?AdmissionID=" + encryptedAdmissionID + "&PatientID=" + encryptedPatientID + "&Reconciliation=1');";

                if (this.VisitID.HasValue)
                    lnkMedicationReconciliation.Attributes["onclick"] = "CreateFullScreenModal('" + path + "?VisitID=" + this.VisitID.EncryptForQueryString() + "&AdmissionID=" + encryptedAdmissionID + "&PatientID=" + encryptedPatientID + "&Reconciliation=1');";
                else
                    lnkMedicationReconciliation.Attributes["onclick"] = "CreateFullScreenModal('" + path + "?AdmissionID=" + encryptedAdmissionID + "&PatientID=" + encryptedPatientID + "&Reconciliation=1');";
            }
            else if (Mode == MedicationListMode.Details)
            {
                var rptSignatures = (Repeater)Page.FindControl("rptSignatures");
                if (rptSignatures != null)
                {
                    var reconciliation = MedicationReconciliation ?? Medications.GetActiveReconciliationForAdmission(AdmissionID.Value);
                    if (reconciliation != null)
                    {
                        var signatures = Medications.GetSignaturesForReconciliation(reconciliation);
                        rptSignatures.DataSource = signatures;
                        rptSignatures.DataBind();
                    }
                }
            }
        }
        this.medHasAgilitySettings.Value = this.CurrentFacility.Settings.HasSetting("Agility").ToString();
    }

    private void InitializePharmacyInfo(string pharmacyNCPDPID)
    {
        lnkPharmacyChange.Text = "Change";
        PharmacyTO PharmacyData = null;

        var pharmacyModel = Methods.GetAsyncResult(() => _pharmacyService.GetPharmacy(pharmacyNCPDPID, CurrentFacility.FacilityID));
        if (pharmacyModel != null)
        {
            PharmacyData = _mapper.Map<PharmacyTO>(pharmacyModel);
            PharmacyData.HasEpcs = pharmacyModel.HasEpcs;
            hdnPharmacyHasEpcs.Value = PharmacyData.HasEpcs.ToString().ToLower();
        }


        if (PharmacyData == null)
            return;

        lblPharmacyName.Text = PharmacyData.PharmacyName;
        StringBuilder sb = new StringBuilder("<br/><em>");
        sb.Append(PharmacyData.Address.AddressLine1);
        if (PharmacyData.Address.AddressLine1.HasValue()) sb.Append("<br/>");
        sb.Append(PharmacyData.Address.AddressLine2);
        if (PharmacyData.Address.AddressLine2.HasValue()) sb.Append("<br/>");
        sb.Append(PharmacyData.Address.AddressLine3);
        if (PharmacyData.Address.AddressLine3.HasValue()) sb.Append("<br/>");
        sb.Append(PharmacyData.Address.City + ", " + PharmacyData.Address.State + " " + PharmacyData.Address.PostalCode);
        if (PharmacyData.PharmacyPhone.Number.HasValue()) sb.Append("<br/>");
        sb.Append("Tel: " + PharmacyData.PharmacyPhone.FormattedNumber);
        if (PharmacyData.PharmacyFax.Number.HasValue()) sb.Append("<br/>");
        sb.Append("Fax: " + PharmacyData.PharmacyFax.FormattedNumber);
        sb.Append("</em>");
        litPharmacyContactInfo.Text = sb.ToString();
        hdnPharmacyNCPDPID.Value = pharmacyNCPDPID;

        pharmacyList.Add(PharmacyData);
    }

    public ApplicationContext GetContext()
    {
        var context = new ApplicationContext();
        var page = Page as WoundExpertBasePage;
        if (page != null)
            context = page.GetContext();
        context.PatientID = PatientID;
        return context;
    }

    #endregion Public Methods

    public static Control FindControlRecursive(Control container, string name)
    {
        if (container.GetType() == typeof(AjaxControlToolkit.ScriptControlBase))
            return container;

        foreach (Control ctrl in container.Controls)
        {
            Control foundCtrl = FindControlRecursive(ctrl, name);
            if (foundCtrl != null)
                return foundCtrl;
        }
        return null;
    }

    protected void SetupCDAReconciliation()
    {
        if (PatientID.HasValue)
        {
            string liTemplate = "<li><a id='lnkMedsReconMedicationList{0}' runat='server' href='javascript:void(null);' onclick='MedsShowReconView(\"{3}\", \"{4}\", \"{5}\", $(this));' class='{2}'>{1}</a> </li>\n";
            List<CDAReconciliation.ReconciliationListItem> cdas = CDAReconciliation.GetCDAsNeedingReconciliation(PatientID.Value, CDAReconciliation.ReconciliationType.Medications);

            if (ftService.CheckToggle(AccessTypes.FeatureToggles.IntegrateReconciliationSources, CurrentUser, CurrentFacility, false))
            {
                var importMedicationsSpec = new ImportRequestMedicationSpecification()
                {
                    FacilityId = CurrentFacility.FacilityID,
                    PatientId = PatientID
                };
                var importMedications = dboContext.GetEntityRepository<ImportRequestMedication>().Filter(importMedicationsSpec).ToList().OrderByDescending(x => x.ReconciledDate ?? DateTime.MinValue);
                foreach (var correlation in importMedications.Select(i => i.CorrelationId).Distinct())
                {
                    var item = importMedications.FirstOrDefault(i => i.CorrelationId == correlation);
                    var convertedMedications = mapper.Map<CDAReconciliation.ReconciliationListItem>(item);
                    cdas.Add(convertedMedications);
                }
            }

            if (cdas != null && cdas.Count > 0)
            {
                cdas = cdas.OrderByDescending(x => x.Date).ThenByDescending(y => y.Source).ToList();
            }

            if (cdas.Count > 0 && CurrentFacility.Settings.HasSetting("ClinicalReconciliation") && !WoundExpertUser.IsInRole("ReadOnly"))
            {
                divMedsCDAReconciliation.Visible = true;
                ulMedsCDAsForRecon.InnerHtml = "";
                foreach (CDAReconciliation.ReconciliationListItem cda in cdas)
                    ulMedsCDAsForRecon.InnerHtml += string.Format(liTemplate, cda.CDAMasterID, cda.Source + " " + cda.Date.ToShortDateString(),
                      cda.ReconciliationHasOccurred ? "VisitListMade" : "VisitListPending", cda.CDAMasterID.EncryptForQueryString(), cda.IsCda, cda.CorrelationId);

                int unreconciledCount = cdas.Where(cda => !cda.ReconciliationHasOccurred).Count();
                if (unreconciledCount == 1)
                    spnMedsUnReconciledCDACount.InnerHtml = "<i>There is 1 unreconciled medication list.</i>&nbsp;";
                else if (unreconciledCount > 0)
                    spnMedsUnReconciledCDACount.InnerHtml = String.Format("<i>There are {0} unreconciled medication lists.</i>&nbsp;", unreconciledCount);
                else
                    spnMedsUnReconciledCDACount.InnerHtml = "";
            }
        }
    }

    #region Medicaitons Calculator

    public void EnableMedicationsCalculatorLink()
    {
        lnkMedicationsCalculatorContainer.Visible = true;

        string calcPatientID = "var calcPatientID = '" + ApplicationContext.PatientID.EncryptForQueryString() + "';";
        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "calcPatientID", calcPatientID, true);

        this.Page.ClientScript.RegisterClientScriptInclude("santylCalculatorJS", this.Page.ResolveUrl("~/include/MedicationsCalculatorLoader.js"));
    }

    #endregion

    private void SetCurrentPhysican()
    {
        CurrentPhysician = new PhysicianTO();

        int? physicianID = WoundExpertUser.GetAssociatedPhysicianID(CurrentUser.UserID.Value, CurrentFacility.FacilityID);
        if (physicianID.HasValue)
            CurrentPhysician = Physician.GetPhysician(physicianID.Value);
    }
}
