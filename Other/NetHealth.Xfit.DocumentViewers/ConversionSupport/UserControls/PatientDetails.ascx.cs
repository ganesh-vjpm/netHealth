using NetHealth.Logging;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.TransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;
using System.Web;
using AutoMapper;
using NetHealth.EHR.Domain.Contracts.Legacy;
using System.Threading.Tasks;

public partial class UserControls_PatientDetails : NetHealthUserControl
{
    public int _patientID = -1;
    public string _woundTable = "";
    public string _measurementUnit = "";
    private PatientTO _patient = new PatientTO();
    private PatientDetailsTO _patientInfo = new PatientDetailsTO();
    private PatientDocument patientDocument = new PatientDocument();
    protected ICustomQuestionsViewer customQuestionsViewer;

    [SetterProperty]
    public IImageUrlService ImageUrlService { get; set; }
    [SetterProperty]
    public IPharmacyService _pharmacyService { get; set; }
    [SetterProperty]
    public IMapper Mapper { get; set; }
    [SetterProperty]
    public ICodeTableService _codeTableService { get; set; }
    [SetterProperty]
    public IPatientInsurance _patientInsuranceBusiness { get; set; }
    [SetterProperty]
    public IBillingClientService _billingClientService { get; set; }

    #region Events



    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.QueryString["ID"].HasValue() || Request.QueryString["PatientID"].HasValue())
        {
            string queryParam = string.Empty;
            if (Request.QueryString["ID"].HasValue())
            {
                queryParam = "ID";
            }
            else if (Request.QueryString["PatientID"].HasValue())
            {
                queryParam = "PatientID";
                printButtons.Visible = false;
            }

            _patientID = Request.QueryString[queryParam].DecryptFromQueryStringAsInt32();

        }
        else //Hiding the print buttons for fax preview as well
        {
            printButtons.Visible = false;
        }

        if (_patientID != -1)
        {

            _patient = Facility.GetPatient(_patientID);
            _patientInfo = Patient.GetPatientDetails(_patientID);
            patientDocument = NetHealth.WoundExpert.DocumentUtilities.DocumentLibrary.Find<PatientDocument>(_patientID);

            if (_patient.FacilityID != CurrentFacility.FacilityID)
                Response.Redirect(ResolveUrl("~/Security/AccessDenied.aspx"));

            this.Page.Title = _patient.FormalName + " (" + _patient.PatientNumber + ") - Patient Details";

            SetPatientDemographics();
            SetCareProviderInformation();
            SetEmergencyContactInformation();
            SetInsuranceDetails();
            BindAdmissionList();
            SetAdditionalDocumentation();
            SetCustomQuestions();
            SetNotes();
            lnkPrintPage.Visible = true;
            lnkClientPrint.Visible = false;
        }

        DocumentFacilityOptions documentFacilityOptions = DocumentFacilityOptionsFactory.CreateFor(typeof(PatientDocument), CurrentFacility.FacilityID, CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.Multiple_Signatures));
        var printHeader = this.LoadPrintLayoutControl("PrintHeader.ascx");
        PatientDocument document = new PatientDocument();
        printHeader.Document = document;
        printHeader.DocumentFacilityOptions = documentFacilityOptions;
        plcPrintHeader.Controls.Add(printHeader);
    }

    protected void Page_PreRender(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LogManager.Log(LoggingTypes.PatientAccessed, "Patient Details", GetContext());
        }

        //SetPrintVars(null, "Patient Details", _patientID, null, null);
    }
    protected void btnPrint_Click(object sender, EventArgs e)
    {

        lnkPrintPage.Visible = false;
        lnkClientPrint.Visible = true;
        AutomaticPrint();
    }
    #endregion

    #region Methods


    protected void SetPatientDemographics()
    {
        cgDemographicInformation.Title = _patient.FormalNameAndPatientNumber.Sanitize();

        if (_patient.PatientNumber.HasValue())
        {
            lblPatientNumber.Text = _patient.PatientNumber.ToString().Sanitize();
        }
        else
        {
            divPatientNumber.Visible = false;
        }

        if (_patient.PatientCorporationNumber.HasValue() && CurrentFacility.Settings.HasSetting("PatientCorporationNumber"))
        {
            lblPatientCorporateNumber.Text = _patient.PatientCorporationNumber.ToString().Sanitize();
        }
        else
        {
            divPatientCorporateNumber.Visible = false;
        }

        if (_patient.FormalName.HasValue())
        {
            lblFormalName.Text = _patient.FormalName.Sanitize();
        }
        else
        {
            divPatientFormalName.Visible = false;
        }

        if (_patientInfo.FormalPreviousName.HasValue())
        {
            lblPreviousFormalName.Text = _patientInfo.FormalPreviousName.Sanitize();
        }
        else
        {
            divPatientPreviousFormalName.Visible = false;
        }
        if (patientDocument.DateNameChanged.HasValue)
        {
            lblDateNameChanged.Text = Formatting.NullableDateTimeToString(patientDocument.DateNameChanged);
        }
        else
        {
            divDateNameChanged.Visible = false;
        }

        if (_patient.PreferredName.HasValue())
        {
            lblPreferredName.Text = _patient.PreferredName.Sanitize();
        }
        else
        {
            divPatientPreferredName.Visible = false;
        }

        if (_patient.SSN.HasValue())
        {
            if (_patient.SSN.Length == 9)
            {
                lblSSN.Text = string.Format("xxx-xx-{0}", _patient.SSN.Substring(5, 4).ToString()).Sanitize();
            }
            else
            {
                lblSSN.Text = _patient.SSN.ToString().Sanitize();
            }
        }
        else
        {
            divPatientSSN.Visible = false;
        }

        if (_patient.DOB.HasValue)
        {
            lblDOB.Text = Formatting.NullableDateTimeToString(_patient.DOB);
        }
        else
        {
            divPatientDOB.Visible = false;
        }

        if (_patient.DateOfDeath.HasValue)
        {
            lblDateOfDeath.Text = Formatting.NullableDateTimeToString(_patient.DateOfDeath);
        }
        else
        {
            divDateOfDeath.Visible = false;
        }

        if (_patient.CauseofDeath.HasValue())
        {
            lblCauseOfDeath.Text = _patient.CauseofDeath.Sanitize();
        }
        else
        {
            divCauseOfDeath.Visible = false;
        }

        if (_patientInfo.PatientGender.HasValue())
        {
            lblGender.Text = _patientInfo.PatientGender.Replace("M", "Male").Replace("F", "Female").Replace("U", "Unknown");
        }
        else
        {
            divPatientGender.Visible = false;
        }

        if (_patientInfo.PreferredLanguage.HasValue())
        {
            lblPreferredLanguage.Text = _patientInfo.PreferredLanguage.ToString().Sanitize();
        }
        else
        {
            divPatientPreferredLanguage.Visible = false;
        }

        //Turn off Indentification Header if no information displayed
        divIdentificationInformationHeader.Visible = (divPatientNumber.Visible || divPatientFormalName.Visible || divPatientSSN.Visible || divPatientDOB.Visible 
            || divPatientGender.Visible || divPatientPreferredLanguage.Visible);

        if (patientDocument.Address.AddressLine1.HasValue() || patientDocument.Address.AddressLine2.HasValue() || patientDocument.Address.City.HasValue()
          || patientDocument.Address.State.HasValue() || patientDocument.Address.ZipCode.HasValue() || patientDocument.Address.Country.HasValue())
        {
            if (patientDocument.Address.AddressLine1.HasValue())
                lblAddress.Text = string.Format("{0}<br />", patientDocument.Address.AddressLine1.Sanitize());
            if (patientDocument.Address.AddressLine2.HasValue())
                lblAddress.Text += string.Format("{0}<br />", patientDocument.Address.AddressLine2.Sanitize());

            if (patientDocument.Address.City.HasValue() || patientDocument.Address.State.HasValue() || patientDocument.Address.ZipCode.HasValue() || patientDocument.Address.Country.HasValue())
                lblAddress.Text += string.Format("{0}, {1} {2} {3}", patientDocument.Address.City.Sanitize(), patientDocument.Address.State, patientDocument.Address.ZipCode.Sanitize(), patientDocument.Address.Country.Sanitize());
            if ((_patientInfo.PatientCounty).HasValue())
            {
                lblCounty.Text = string.Format("{0}<br/>", _patientInfo.PatientCounty.Sanitize());
            }
            else
            {
                divPrimaryCounty.Visible = false;
            }
        }
        else
        {
            divPatientAddress.Visible = false;
            divPrimaryCounty.Visible = false;
        }

        if (patientDocument.SecondaryAddress.AddressLine1.HasValue() || patientDocument.SecondaryAddress.AddressLine2.HasValue() || patientDocument.SecondaryAddress.City.HasValue()
         || patientDocument.SecondaryAddress.State.HasValue() || patientDocument.SecondaryAddress.ZipCode.HasValue() 
         || patientDocument.SecondaryAddress.County.HasValue() || patientDocument.SecondaryAddress.Country.HasValue())
        {
            if (patientDocument.SecondaryAddress.AddressLine1.HasValue())
            {
                lblSecondaryAddress.Text = string.Format("{0}<br />", patientDocument.SecondaryAddress.AddressLine1).Sanitize();
            }
            if (patientDocument.SecondaryAddress.AddressLine2.HasValue())
            {
                lblSecondaryAddress.Text += string.Format("{0}<br />", patientDocument.SecondaryAddress.AddressLine2).Sanitize();
            }

            if (patientDocument.SecondaryAddress.City.HasValue() || patientDocument.SecondaryAddress.State.HasValue() || patientDocument.SecondaryAddress.ZipCode.HasValue() || patientDocument.SecondaryAddress.Country.HasValue())
            {
                lblSecondaryAddress.Text += string.Format("{0}, {1} {2} {3}", patientDocument.SecondaryAddress.City.Sanitize(), patientDocument.SecondaryAddress.State, patientDocument.SecondaryAddress.ZipCode.Sanitize(), patientDocument.SecondaryAddress.Country.Sanitize());
            }

            if ((_patientInfo.SecondaryAddress.County).HasValue())
            {
                lblSecondaryCounty.Text = string.Format("{0}<br/>", _patientInfo.SecondaryAddress.County.Sanitize());
            }
            else
            {
                divSecondaryCounty.Visible = false;
            }

        }
        else
        {
            divPatientSecondaryAddress.Visible = false;
            divSecondaryCounty.Visible = false;
        }

        if (patientDocument.PreviousAddress.AddressLine1.HasValue() || patientDocument.PreviousAddress.AddressLine2.HasValue() || patientDocument.PreviousAddress.City.HasValue()
         || patientDocument.PreviousAddress.State.HasValue() || patientDocument.PreviousAddress.ZipCode.HasValue()
         || patientDocument.PreviousAddress.County.HasValue() || patientDocument.PreviousAddress.Country.HasValue())
        {
            if (patientDocument.PreviousAddress.AddressLine1.HasValue())
            {
                lblPreviousAddress.Text = string.Format("{0}<br />", patientDocument.PreviousAddress.AddressLine1).Sanitize();
            }
            if (patientDocument.PreviousAddress.AddressLine2.HasValue())
            {
                lblPreviousAddress.Text += string.Format("{0}<br />", patientDocument.PreviousAddress.AddressLine2).Sanitize();
            }

            if (patientDocument.PreviousAddress.City.HasValue() || patientDocument.PreviousAddress.State.HasValue() || patientDocument.PreviousAddress.ZipCode.HasValue() || patientDocument.PreviousAddress.Country.HasValue())
            {
                lblPreviousAddress.Text += string.Format("{0}, {1} {2} {3}", patientDocument.PreviousAddress.City.Sanitize(), patientDocument.PreviousAddress.State, patientDocument.PreviousAddress.ZipCode.Sanitize(), patientDocument.PreviousAddress.Country.Sanitize());
            }

            if ((_patientInfo.PreviousAddress.County).HasValue())
            {
                lblPreviousCounty.Text = string.Format("{0}<br/>", _patientInfo.PreviousAddress.County.Sanitize());
            }
            else
            {
                divPreviousCounty.Visible = false;
            }

        }
        else
        {
            divPatientPreviousAddress.Visible = false;
            divPreviousCounty.Visible = false;
        }

        if (_patientInfo.PhoneNumber.Number.HasValue())
        {
            lblPhone.Text = _patientInfo.PhoneNumber.FormattedNumber.Sanitize();
            if (patientDocument.PhoneNumber.Type.HasValue())
                lblPhone.Text += " (" + patientDocument.PhoneNumber.Type + ")";
        }
        else
        {
            divPatientPhone.Visible = false;
        }

        if (_patientInfo.PatientSecPhone.Number.HasValue())
        {
            lblSecondPhone.Text = _patientInfo.PatientSecPhone.FormattedNumber.Sanitize();
            if (patientDocument.SecondaryPhoneNumber.Type.HasValue())
                lblSecondPhone.Text += " (" + patientDocument.SecondaryPhoneNumber.Type + ")";
        }
        else
        {
            divPatientSecondaryPhone.Visible = false;
        }

        if (patientDocument.FaxNumber.Number.HasValue())
            lblFaxNumber.Text = patientDocument.FaxNumber.FormattedNumber.Sanitize();
        else
            divPatientFaxNumber.Visible = false;

        if (_patientInfo.NoPatientEmailAddress)
        {
            lblEmailAddress.Text = "No patient email address";
        }
        else if (_patientInfo.EmailAddress.HasValue())
        {
            lblEmailAddress.Text = _patientInfo.EmailAddress.ToString().Sanitize();
        }
        else
        {
            divPatientEmailAddress.Visible = false;
        }

        if (patientDocument.FatherFullName.HasValue())
        {
            lblFathersName.Text = patientDocument.FatherFullName.Sanitize();
        }
        else
        {
            divFatherName.Visible = false;
        }

        if ((_patientInfo.MothersMaidenFName + _patientInfo.MothersMaidenLName).HasValue())
        {
            lblMotherMaidenName.Text = _patientInfo.MothersMaidenFName.Sanitize() + " " + _patientInfo.MothersMaidenLName.Sanitize();
        }
        else
        {
            divPatientMotherMaidenName.Visible = false;
        }

        if (patientDocument.PreferredConfidentialCommunicationMethod.HasValue())
        {
            lblPrefConfCommunication.Text = patientDocument.PreferredConfidentialCommunicationMethod.Sanitize();
        }
        else
        {
            divPrefConfCommunication.Visible = false;
        }


        lblReligion.Text = _codeTableService.GetCodeValue("Religion", _patientInfo.Religion, CurrentFacility.FacilityID);
        if (!lblReligion.Text.HasValue())
        {
            divPatientReligion.Visible = false;
        }

        lblPrimaryEthnicity.Text = patientDocument.EthnicitiesString.Sanitize();
        if (!lblPrimaryEthnicity.Text.HasValue())
        {
            divPrimaryEthnicity.Visible = false;
        }

        lblSecondaryEthnicity.Text = patientDocument.SecondaryEthnicitiesString.Sanitize();
        if (!lblSecondaryEthnicity.Text.HasValue())
        {
            divSecondaryEthnicity.Visible = false;
        }

        if (patientDocument.raceStr.HasValue())
        {
            lblPrimaryRace.Text = patientDocument.raceStr.Sanitize();
        }

        if (!lblPrimaryRace.Text.HasValue())
        {
            divPrimaryRace.Visible = false;
        }

        if (patientDocument.SecondaryRaceStr.HasValue())
        {
            lblSecondaryRace.Text = patientDocument.SecondaryRaceStr.Sanitize();
        }

        if (!lblSecondaryRace.Text.HasValue())
        {
            divSecondaryRace.Visible = false;
        }

        if (_patientInfo.CareCenterID.HasValue)
        {
            lblCareCenter.Text = Facility.GetCareCenter((int)_patientInfo.CareCenterID).CareCenterName.Sanitize();
        }
        else
        {
            divCareCenter.Visible = false;
        }

        lblUnit.Text = _codeTableService.GetCodeValue("UnitAcquired", _patientInfo.Unit, CurrentFacility.FacilityID);
        if (!lblUnit.Text.HasValue())
        {
            divUnit.Visible = false;
        }

        if (CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.PCC_INTEGRATION)){
            lblRoom.Text = patientDocument?.Room?.Sanitize();
            if (!lblRoom.Text.HasValue())
            {
                divRoom.Visible = false;
            }
            lblBed.Text = patientDocument?.Bed?.Sanitize();
            if (!lblBed.Text.HasValue())
            {
                divBed.Visible = false;
            }
        } else
        {
            divRoom.Visible = false;
            divBed.Visible = false;
        }
        

        //Turn off Contact Information Header if no contact info displayed
        divContactInformationHeader.Visible = (divPatientAddress.Visible || divPatientPhone.Visible || divPatientSecondaryPhone.Visible ||
                                               divPatientEmailAddress.Visible || divPatientReligion.Visible || divPrimaryEthnicity.Visible || divSecondaryEthnicity.Visible ||
                                               divPrimaryRace.Visible || divSecondaryRace.Visible  || divCareCenter.Visible || divUnit.Visible);

        //If Photo exists, display it
        if (_patientInfo.PhotoFileExtension.HasValue())
        {
            imgPatient.ImageUrl = ImageUrlService.GetImageHandlerUrl($"{_patientID}.{_patientInfo.PhotoFileExtension}", WoundExpertFileType.Patient, 
                CurrentFacility.FacilityID, true)
                ?? VirtualPathUtility.ToAbsolute("~/images/avatar-empty.png");
            imgPatient.Attributes["style"] = "width: 210px;";
            imgPatient.Visible = true;
        }
        else
        {
            tblPhoto.Visible = false;
        }

        //Turn off entire content group if no demographic info is displayed
        cgDemographicInformation.Visible = (divIdentificationInformationHeader.Visible || divContactInformationHeader.Visible || tblPhoto.Visible);
    }

    protected void SetCareProviderInformation()
    {
        if (CurrentFacility.Settings.HasSetting("DiversifiedClinicalServicesClient"))
        {
            cgCareProviders.Title = "Care Providers and Referral Sources";

            lblHowHeard.Text = _codeTableService.GetCodeValue("referral", _patientInfo.Referral, CurrentFacility.FacilityID);
            if (!lblHowHeard.Text.HasValue())
            {
                divHowHeard.Visible = false;
            }

            lblNewToHospital.Text = _codeTableService.GetCodeValue("yesno", _patientInfo.NewToHospital, CurrentFacility.FacilityID);
            if (!lblNewToHospital.Text.HasValue())
            {
                divNewToHospital.Visible = false;
            }
        }
        else
        {
            divHowHeard.Visible = false;
            divNewToHospital.Visible = false;
        }

        divHowHeardAndNewToHospital.Visible = divHowHeard.Visible || divNewToHospital.Visible;


        //Left column in Care Providers and Instructions section
        if (_patientInfo.ReferringPhysician.PhysicianID.HasValue)
        {
            PhysicianTO refPhysician = new PhysicianTO();
            refPhysician = Physician.GetPhysician((int)_patientInfo.ReferringPhysician.PhysicianID);
            lblReferringPhysician.Text = refPhysician.AbbreviatedName.ToString().Sanitize();
            if (refPhysician.PhoneNumber.FormattedNumber.HasValue())
            {
                lblReferringPhysician.Text += string.Format("<br />{0}", refPhysician.PhoneNumber.FormattedNumber.Sanitize());
            }
            if (refPhysician.Address.AddressLine1.HasValue())
            {
                lblReferringPhysician.Text += string.Format("<br />{0}", refPhysician.Address.AddressLine1.Sanitize());
                if (refPhysician.Address.AddressLine2.HasValue())
                {
                    lblReferringPhysician.Text += string.Format("<br />{0}", refPhysician.Address.AddressLine2.Sanitize());
                }

                if ((refPhysician.Address.City + refPhysician.Address.State + refPhysician.Address.PostalCode).HasValue())
                {
                    lblReferringPhysician.Text += string.Format("<br />{0}, {1} {2}", refPhysician.Address.City.Sanitize(), refPhysician.Address.State.Sanitize(), refPhysician.Address.PostalCode.Sanitize());
                }
            }
        }
        else
        {
            divReferringPhysician.Visible = false;
        }

        if (_patientInfo.PrimaryCarePhysician.PhysicianID.HasValue)
        {
            PhysicianTO primaryCarePhysician = new PhysicianTO();
            primaryCarePhysician = Physician.GetPhysician((int)_patientInfo.PrimaryCarePhysician.PhysicianID);
            lblPrimaryCarePhysician.Text = primaryCarePhysician.AbbreviatedName.ToString().Sanitize();
            if (primaryCarePhysician.PhoneNumber.FormattedNumber.HasValue())
            {
                lblPrimaryCarePhysician.Text += string.Format("<br />{0}", primaryCarePhysician.PhoneNumber.FormattedNumber.Sanitize());
            }
            if (primaryCarePhysician.Address.AddressLine1.HasValue())
            {
                lblPrimaryCarePhysician.Text += string.Format("<br />{0}<br />", primaryCarePhysician.Address.AddressLine1.Sanitize());
                if (primaryCarePhysician.Address.AddressLine2.HasValue())
                {
                    lblPrimaryCarePhysician.Text += string.Format("{0}<br />", primaryCarePhysician.Address.AddressLine2.Sanitize());
                }

                if ((primaryCarePhysician.Address.City + primaryCarePhysician.Address.State + primaryCarePhysician.Address.PostalCode).HasValue())
                {
                    lblPrimaryCarePhysician.Text += string.Format("{0}, {1} {2}", primaryCarePhysician.Address.City.Sanitize(), primaryCarePhysician.Address.State.Sanitize(), primaryCarePhysician.Address.PostalCode.Sanitize());
                }
            }
        }
        else
        {
            divPrimaryCarePhysician.Visible = false;
        }

        if (_patientInfo.ClinicianID.HasValue)
        {
            PersonTO caseManager = Clinician.GetClinician(_patientInfo.ClinicianID.Value);
            lblCaseManager.Text = caseManager.FormalName.Sanitize();
        }
        else
        {
            divCaseManager.Visible = false;
        }

        if (CurrentFacility.Settings.HasSetting("WTNClient"))
        {
            if (_patientInfo.PatientCareCoordinatorID.HasValue)
            {
                PersonTO patientCareCoordinator = PatientCareCoordinator.GetPatientCareCoordinator(_patientInfo.PatientCareCoordinatorID.Value);
                lblPatientCareCoordinator.Text = patientCareCoordinator.FormalName.Sanitize();
            }
            else
            {
                divPatientCareCoordinator.Visible = false;
            }

            if (_patientInfo.CallCenterStaffID.HasValue)
            {
                PersonTO callCenterStaff = CCS.GetCallCenterStaff(_patientInfo.CallCenterStaffID.Value);
                lblCallCenterStaff.Text = callCenterStaff.FormalName.Sanitize();
            }
            else
            {
                divCallCenterStaff.Visible = false;
            }

            if (_patientInfo.ExternalCaseManagerID.HasValue)
            {
                PersonTO externalCaseManager = ExternalCaseManager.GetExternalCaseManager(_patientInfo.ExternalCaseManagerID.Value);
                lblExternalCaseManager.Text = externalCaseManager.FormalName.Sanitize();
            }
            else
            {
                divExternalCaseManager.Visible = false;
            }

            if (_patientInfo.ClinicID.HasValue)
            {
                var clinic = NetHealth.WoundExpert.Business.Clinic.GetClinic(_patientInfo.ClinicID.Value);
                lblClinic.Text = clinic.ClinicName.Sanitize();
            }
            else
            {
                divClinic.Visible = false;
            }
        }
        else
        {
            divPatientCareCoordinator.Visible = false;
            divCallCenterStaff.Visible = false;
            divExternalCaseManager.Visible = false;
            divClinic.Visible = false;
        }

        if (_patientInfo.WoundCarePhysician.PhysicianID.HasValue)
        {
            PhysicianTO woundCarePhysician = new PhysicianTO();
            woundCarePhysician = Physician.GetPhysician((int)_patientInfo.WoundCarePhysician.PhysicianID);
            lblWoundCarePhysician.Text = woundCarePhysician.AbbreviatedName.ToString().Sanitize();
            if (woundCarePhysician.PhoneNumber.FormattedNumber.HasValue())
            {
                lblWoundCarePhysician.Text += string.Format("<br />{0}", woundCarePhysician.PhoneNumber.FormattedNumber.Sanitize());
            }
            if (woundCarePhysician.Address.AddressLine1.HasValue())
            {
                lblWoundCarePhysician.Text += string.Format("<br />{0}<br />", woundCarePhysician.Address.AddressLine1.Sanitize());
                if (woundCarePhysician.Address.AddressLine2.HasValue())
                {
                    lblWoundCarePhysician.Text += string.Format("{0}<br />", woundCarePhysician.Address.AddressLine2.Sanitize());
                }

                if ((woundCarePhysician.Address.City + woundCarePhysician.Address.State + woundCarePhysician.Address.PostalCode).HasValue())
                {
                    lblWoundCarePhysician.Text += string.Format("{0}, {1} {2}", woundCarePhysician.Address.City.Sanitize(), woundCarePhysician.Address.State.Sanitize(), woundCarePhysician.Address.PostalCode.Sanitize());
                }
            }
        }
        else
        {
            divWoundCarePhysician.Visible = false;
        }

        if (_patientInfo.IPAID.HasValue)
        {
            lblIPAMSO.Text = IPAMSO.GetIPA((int)_patientInfo.IPAID).Name.Sanitize();
        }
        else
        {
            divIPAMSO.Visible = false;
        }

        if (CurrentFacility.Settings.HasSetting("PrimaryPayer"))
        {
            if (_patientInfo.PrimaryPayerCode.HasValue)
            {
                if (_patientInfo.PrimaryPayerOtherText.HasValue())
                {
                    lblPrimaryPayer.Text = string.Format("{0}<br/>", _patientInfo.PrimaryPayerOtherText.Sanitize());
                }
                else
                {
                    lblPrimaryPayer.Text = _codeTableService.GetCodeValue("PrimaryPayer", _patientInfo.PrimaryPayerCode, CurrentFacility.FacilityID);
                }
            }
            else
            {
                divPrimaryPayer.Visible = false;
            }
        }
        else
        {
            divPrimaryPayer.Visible = false;
        }
        //Setup Pharmacy Information
        string pharmacyInfoHTML = "";
        //if no new pharmacy/ check ot see if old free text pharmacy is there
        if (_patientInfo.PharmacyID.HasValue || _patientInfo.PharmacyNCPDPID.HasValue())
        {
            var pharmacyModel = _pharmacyService.GetPharmacy(_patientInfo.PharmacyNCPDPID, _patientInfo.PharmacyID ?? 0, CurrentFacility.FacilityID);

            if (pharmacyModel != null)
            {
                var PharmacyData = Mapper.Map<PharmacyTO>(pharmacyModel);

                pharmacyInfoHTML += PharmacyData.PharmacyName.Sanitize();
                StringBuilder sb = new StringBuilder("<br/><em>");
                sb.Append(PharmacyData.Address.AddressLine1.Sanitize());
                if (PharmacyData.Address.AddressLine1.HasValue()) sb.Append("<br/>");
                sb.Append(PharmacyData.Address.AddressLine2.Sanitize());
                if (PharmacyData.Address.AddressLine2.HasValue()) sb.Append("<br/>");
                sb.Append(PharmacyData.Address.AddressLine3.Sanitize());
                if (PharmacyData.Address.AddressLine3.HasValue()) sb.Append("<br/>");
                sb.Append(PharmacyData.Address.City.Sanitize() + ", " + PharmacyData.Address.State.Sanitize() + " " + PharmacyData.Address.PostalCode.Sanitize());
                if (PharmacyData.PharmacyPhone.Number.HasValue()) sb.Append("<br/>");
                sb.Append("Tel: " + PharmacyData.PharmacyPhone.FormattedNumber.Sanitize());
                if (PharmacyData.PharmacyFax.Number.HasValue()) sb.Append("<br/>");
                sb.Append("Fax: " + PharmacyData.PharmacyFax.FormattedNumber.Sanitize());
                sb.Append("</em>");
                pharmacyInfoHTML += sb.ToString();
            }
        }
        else if (_patientInfo.PharmacyName.HasValue())
        {
            pharmacyInfoHTML += _patientInfo.PharmacyName.Sanitize();
            if (_patientInfo.PharmacyPhone.Number.HasValue())
            {
                pharmacyInfoHTML += String.Format("<br/><em>{0}</em>", _patientInfo.PharmacyPhone.FormattedNumber.Sanitize());
            }
            else
            {
                pharmacyInfoHTML += "&nbsp;<br />";
            }
        }

        if (pharmacyInfoHTML.HasValue())
        {
            tdPharmacyInfo.Controls.Add(new LiteralControl(pharmacyInfoHTML));
        }
        else
        {
            divPharmacy.Visible = false;
        }

        lblAdvancedDirectives.Text = _codeTableService.GetCodeValue("YesNo", _patientInfo.AdvancedDirectives, CurrentFacility.FacilityID);
        if (!lblAdvancedDirectives.Text.HasValue())
        {
            divAdvancedDirectives.Visible = false;
        }

        lblAdvancedDirectivesMaterialsProvided.Text = _codeTableService.GetCodeValue("YesNo", _patientInfo.AdvancedDirectivesMaterialsProvided, CurrentFacility.FacilityID);
        if (!lblAdvancedDirectivesMaterialsProvided.Text.HasValue())
        {
            divAdvancedDirectivesMaterialsProvided.Visible = false;
        }

        lblPowerofAttorney.Text = _codeTableService.GetCodeValue("YesNo", _patientInfo.PowerOfAttorney, CurrentFacility.FacilityID);
        if (_patientInfo.PowerOfAttorneyName.HasValue())
        {
            lblPowerofAttorney.Text += "<br />(" + _patientInfo.PowerOfAttorneyName + ")";
        }
        if (!lblPowerofAttorney.Text.HasValue())
        {
            divPOA.Visible = false;
        }

        lblDoNotResuscitate.Text = _codeTableService.GetCodeValue("YesNo", _patientInfo.DoNotResuscitate, CurrentFacility.FacilityID);
        if (!lblDoNotResuscitate.Text.HasValue())
        {
            divDoNotResuscitate.Visible = false;
        }

        lblLivingWill.Text = _codeTableService.GetCodeValue("YesNo", _patientInfo.LivingWill, CurrentFacility.FacilityID);
        if (!lblLivingWill.Text.HasValue())
        {
            divLivingWill.Visible = false;
        }

        lblLivingWillProvided.Text = _codeTableService.GetCodeValue("YesNo", _patientInfo.LivingWillProvided, CurrentFacility.FacilityID);
        if (!lblLivingWillProvided.Text.HasValue())
        {
            divLivingWillProvided.Visible = false;
        }


        //Caregiver Information
        lblCapableofSelfCare.Text = _codeTableService.GetCodeValue("YesNo", _patientInfo.PatientSelfCare, CurrentFacility.FacilityID);
        if (!lblCapableofSelfCare.Text.HasValue())
        {
            divCapableofSelfCare.Visible = false;
        }

        lblCaregiver.Text = _codeTableService.GetCodeValue("Caregiver", _patientInfo.Caregiver, CurrentFacility.FacilityID);
        if (!lblCaregiver.Text.HasValue())
        {
            divCaregiver.Visible = false;
        }

        if (_patientInfo.CaregiverLname.HasValue())
        {
            lblCaregiverName.Text = _patientInfo.CaregiverLname.Sanitize();
        }
        if (_patientInfo.CaregiverFname.HasValue())
        {
            lblCaregiverName.Text += string.Format(", {0}", _patientInfo.CaregiverFname.Sanitize());
        }
        divCaregiverName.Visible = lblCaregiverName.Text.HasValue();

        if (_patientInfo.CaregiverPhone.Number.HasValue())
        {
            lblCaregiverPhone.Text = _patientInfo.CaregiverPhone.FormattedNumber;
        }
        else
        {
            divCaregiverPhone.Visible = false;
        }
        //Turn off header if none of the information is visible
        divCaregiverHeader.Visible = (divCapableofSelfCare.Visible || divCaregiver.Visible || divCaregiverName.Visible || divCaregiverPhone.Visible);


        if (patientDocument.HomeHealthID.HasValue)
        {
            tblHomeHealthCompanyInfo.Visible = true;
            StringBuilder sbHomeHealthInfo = new StringBuilder();
            var homeHealthInfo = HomeHealthCompanies.Get(patientDocument.HomeHealthID.Value);

            sbHomeHealthInfo.Append(homeHealthInfo.Name.Sanitize());
            sbHomeHealthInfo.Append("<BR />");
            sbHomeHealthInfo.Append(homeHealthInfo.Address.AddressLine1.Sanitize());
            sbHomeHealthInfo.Append("<BR />");
            if (homeHealthInfo.Address.AddressLine2.HasValue())
            {
                sbHomeHealthInfo.Append(homeHealthInfo.Address.AddressLine2.Sanitize());
                sbHomeHealthInfo.Append("<BR />");
            }
            sbHomeHealthInfo.AppendFormat("{0}, {1} {2}", homeHealthInfo.Address.City.Sanitize(), homeHealthInfo.Address.State.Sanitize(), homeHealthInfo.Address.ZipCode.Sanitize());
            sbHomeHealthInfo.Append("<BR />");
            sbHomeHealthInfo.Append(homeHealthInfo.PhoneNumber.FormattedNumber);

            lblHomeHealthAddress.Text = sbHomeHealthInfo.ToString();
            if (patientDocument.HomeHealthNurse.HasValue())
            {
                trHomeHealthNurse.Visible = true;
                lblHomeHealthNurseNew.Text = patientDocument.HomeHealthNurse.Sanitize();
            }
            tblOldHomeHealthInformation.Visible = false;
        }
        else
        {
            //Home Health Information
            if (_patientInfo.HomeHealthCompany.HasValue())
            {
                lblHomeHealthCompany.Text = _patientInfo.HomeHealthCompany.ToString().Sanitize();
            }
            else
            {
                divHomeHealthCompany.Visible = false;
            }
            if (_patientInfo.HomeHealthNurse.HasValue())
            {
                lblHomeHealthNurse.Text = _patientInfo.HomeHealthNurse.ToString().Sanitize();
            }
            else
            {
                divHomeHealthNurse.Visible = false;
            }
            if (_patientInfo.HomeHealthPhone.Number.HasValue())
            {
                lblHomeHealthPhone.Text = _patientInfo.HomeHealthPhone.FormattedNumber.Sanitize();
            }
            else
            {
                divHomeHealthPhone.Visible = false;
            }
            if (_patientInfo.HomeHealthFax.Number.HasValue())
            {
                lblHomeHealthFax.Text = _patientInfo.HomeHealthFax.FormattedNumber.Sanitize();
            }
            else
            {
                divHomeHealthFax.Visible = false;
            }
            //Turn off header if none of the information is visible
            divHomeHealthHeader.Visible = (divHomeHealthCompany.Visible || divHomeHealthNurse.Visible || divHomeHealthPhone.Visible || divHomeHealthFax.Visible);
            tblOldHomeHealthInformation.Visible = divHomeHealthHeader.Visible;
        }

        //Authorized Representatives
        if (patientDocument.AuthorizedRepresentatives.Count > 0)
        {
            StringBuilder sbAuthReps = new StringBuilder();
            foreach (var ar in patientDocument.AuthorizedRepresentatives)
            {
                sbAuthReps.Append(ar.FirstName.Sanitize() + " " + ar.LastName.Sanitize());

                if (ar.Relationship.HasValue())
                    sbAuthReps.Append(", " + ar.Relationship.Sanitize());

                sbAuthReps.Append("<br />");
            }
            litAuthReps.Text = sbAuthReps.ToString();
        }
        else
        {
            divAuthorizedRepresentatives.Visible = false;
        }

        //Turn off entire content group if none of the information is visible
        cgCareProviders.Visible = (divCaregiverHeader.Visible || divHomeHealthHeader.Visible ||
                                   divReferringPhysician.Visible || divPrimaryCarePhysician.Visible ||
                                   divWoundCarePhysician.Visible || divIPAMSO.Visible ||
                                   divPharmacy.Visible ||
                                   divAdvancedDirectives.Visible || divAdvancedDirectivesMaterialsProvided.Visible ||
                                   divPOA.Visible || divDoNotResuscitate.Visible ||
                                   divLivingWill.Visible || divLivingWillProvided.Visible ||
                                   divEmergencyContactInformation.Visible || divAuthorizedRepresentatives.Visible);
    }

    protected void SetEmergencyContactInformation()
    {
        if (CurrentFacility.Settings.HasSetting("DiversifiedClinicalServicesClient"))
        {
            this.divEmergencyContactInformation.Visible = false;

            //Emergency Contact Information
            if (_patientInfo.EmergencyContactLastName.HasValue())
            {
                this.lblDCSEmergencyContact.Text = _patientInfo.EmergencyContactLastName.Sanitize();
            }
            if (_patientInfo.EmergencyContactFirstName.HasValue())
            {
                this.lblDCSEmergencyContact.Text += string.Format(", {0}", _patientInfo.EmergencyContactFirstName.Sanitize());
            }

            this.divDCSEmergencyContact.Visible = this.lblDCSEmergencyContact.Text.HasValue();

            this.lblDCSEmergencyRelationship.Text = _patientInfo.EmergencyContactRelationship.Sanitize();
            if (!this.lblDCSEmergencyRelationship.Text.HasValue())
            {
                this.divDCSEmergencyRelationship.Visible = false;
            }

            this.lblDCSEmergencyPhone.Text = _patientInfo.EmergencyContactPhoneNumber.FormattedNumber.Sanitize();
            if (!this.lblDCSEmergencyPhone.Text.HasValue())
            {
                this.divDCSEmergencyPhone.Visible = false;
            }

            this.divDCSEmergencyContactHeader.Visible = (this.divDCSEmergencyPhone.Visible ||
                                                      this.divDCSEmergencyRelationship.Visible ||
                                                      this.divDCSEmergencyContact.Visible);
        }
        else
        {
            this.divDCSEmergencyContactInformation.Visible = false;

            //Emergency Contact Information
            if (_patientInfo.EmergencyContactLastName.HasValue())
            {
                this.lblEmergencyContact.Text = _patientInfo.EmergencyContactLastName.Sanitize();
            }
            if (!String.IsNullOrEmpty(_patientInfo.EmergencyContactFirstName))
                this.lblEmergencyContact.Text += string.Format(", {0}", _patientInfo.EmergencyContactFirstName.Sanitize());

            this.divEmergencyContact.Visible = !string.IsNullOrEmpty(this.lblEmergencyContact.Text);

            this.lblEmergencyRelationship.Text = _patientInfo.EmergencyContactRelationship.Sanitize();
            if (!this.lblEmergencyRelationship.Text.HasValue())
            {
                this.divEmergencyRelationship.Visible = false;
            }

            this.lblEmergencyGuardian.Text = patientDocument.EmergencyContactGuardian ? "Yes" : "No";
            if (!patientDocument.EmergencyContactGuardian)
            {
                this.divEmergencyGuardian.Visible = false;
            }

            this.lblEmergencyGuardianAdLitem.Text = patientDocument.EmergencyContactGuardianAdLitem ? "Yes" : "No";
            if (!patientDocument.EmergencyContactGuardianAdLitem)
            {
                this.divEmergencyGuardianAdLitem.Visible = false;
            }


            this.lblEmergencyPhone.Text = _patientInfo.EmergencyContactPhoneNumber.FormattedNumber.Sanitize();
            if (!this.lblEmergencyPhone.Text.HasValue())
            {
                this.divEmergencyPhone.Visible = false;
            }

            if (_patientInfo.EmergencyContactAddress.AddressLine1.HasValue())
            {
                lblEmergencyAddress.Text = string.Format("{0}<br />", _patientInfo.EmergencyContactAddress.AddressLine1.Sanitize());
                if (_patientInfo.EmergencyContactAddress.AddressLine2.HasValue())
                {
                    lblEmergencyAddress.Text += string.Format("{0}<br />", _patientInfo.EmergencyContactAddress.AddressLine2.Sanitize());
                }

                if ((_patientInfo.EmergencyContactAddress.City + _patientInfo.EmergencyContactAddress.State + _patientInfo.EmergencyContactAddress.ZipCode).HasValue())
                    lblEmergencyAddress.Text += string.Format("{0}, {1} {2}", _patientInfo.EmergencyContactAddress.City.Sanitize(), _patientInfo.EmergencyContactAddress.State.Sanitize(), _patientInfo.EmergencyContactAddress.ZipCode.Sanitize());
            }
            else
            {
                divEmergencyAddress.Visible = false;
            }
            this.divEmergencyContactHeader.Visible = (this.divEmergencyPhone.Visible ||
                                                      this.divEmergencyRelationship.Visible ||
                                                      this.divEmergencyContact.Visible ||
                                                      this.divEmergencyAddress.Visible ||
                                                      this.divEmergencyGuardian.Visible ||
                                                      this.divEmergencyGuardianAdLitem.Visible);
        }
    }

    protected void SetInsuranceDetails()
    {
        List<PatientInsuranceTO> insurances = new List<PatientInsuranceTO>();
        int loopCounter = 0;

        insurances = _patientInsuranceBusiness.GetPatientInsuranceList((int)_patientID, true);

        foreach (PatientInsuranceTO insurance in insurances)
        {
            //Add a separator line between each insurance detail
            if (loopCounter > 0)
            {
                HtmlTableRow row = new HtmlTableRow();
                HtmlTableCell cellHR = new HtmlTableCell();
                cellHR.ColSpan = 2;
                cellHR.Controls.Add(new LiteralControl("<hr />"));
                //cellHR.Controls.Add(new LiteralControl("&nbsp;<br />"));
                row.Controls.Add(cellHR);
                tblInsuranceProviders.Rows.Add(row);
            }

            //Insurance Provider
            if (insurance.InsuranceID.HasValue)
            {
                InsuranceTO insuranceProvider = new InsuranceTO();
                insuranceProvider = Insurance.GetInsurance((int)insurance.InsuranceID);

                HtmlTableRow row = new HtmlTableRow();
                HtmlTableCell cellTitle = new HtmlTableCell();
                cellTitle.Attributes["style"] = "width: 150px;";
                HtmlTableCell cellValue = new HtmlTableCell();

                row.ID = string.Format("divIns{0}_InsuranceProvider", loopCounter);
                cellTitle.Controls.Add(new LiteralControl("Insurance Provider:"));
                cellValue.Controls.Add(new LiteralControl(insuranceProvider.InsuranceName.Sanitize()));

                row.Controls.Add(cellTitle);
                row.Controls.Add(cellValue);
                tblInsuranceProviders.Rows.Add(row);
            }

            //Policy Sequence / Classification
            if (insurance.PolicySeq.HasValue)
            {
                HtmlTableRow row = new HtmlTableRow();
                HtmlTableCell cellTitle = new HtmlTableCell();
                HtmlTableCell cellValue = new HtmlTableCell();

                row.ID = string.Format("divIns{0}_Classification", loopCounter);
                cellTitle.Controls.Add(new LiteralControl("Classification:"));

                switch (insurance.PolicySeq)
                {
                    case 1:
                        cellValue.Controls.Add(new LiteralControl("Primary"));
                        break;
                    case 2:
                        cellValue.Controls.Add(new LiteralControl("Secondary"));
                        break;
                    default:
                        cellValue.Controls.Add(new LiteralControl("Tertiary"));
                        break;
                }

                row.Controls.Add(cellTitle);
                row.Controls.Add(cellValue);
                tblInsuranceProviders.Rows.Add(row);
            }

            if (!CurrentFacility.Settings.HasSetting("HideInsuranceDetails"))
            {
                //Copay
                if (insurance.Copay.HasValue)
                {
                    HtmlTableRow row = new HtmlTableRow();
                    HtmlTableCell cellTitle = new HtmlTableCell();
                    HtmlTableCell cellValue = new HtmlTableCell();

                    row.ID = string.Format("divIns{0}_Copay", loopCounter);
                    cellTitle.Controls.Add(new LiteralControl("Copay:"));
                    cellValue.Controls.Add(new LiteralControl(insurance.Copay.Value.ToString("C")));

                    row.Controls.Add(cellTitle);
                    row.Controls.Add(cellValue);
                    tblInsuranceProviders.Rows.Add(row);
                }

                //Is Patient Insured
                if (insurance.PatientInsured.HasValue)
                {
                    HtmlTableRow row = new HtmlTableRow();
                    HtmlTableCell cellTitle = new HtmlTableCell();
                    HtmlTableCell cellValue = new HtmlTableCell();

                    row.ID = string.Format("divIns{0}_IsPatientInsured", loopCounter);
                    cellTitle.Controls.Add(new LiteralControl("Is the Patient the Policy Holder:"));
                    if ((bool)insurance.PatientInsured)
                    {
                        cellValue.Controls.Add(new LiteralControl("Yes"));
                    }
                    else
                    {
                        cellValue.Controls.Add(new LiteralControl("No"));
                    }

                    row.Controls.Add(cellTitle);
                    row.Controls.Add(cellValue);
                    tblInsuranceProviders.Rows.Add(row);
                }

                if (insurance.PatientInsured == false)
                {
                    //Name Of Insured
                    if (insurance.NameOfInsured.HasValue() ||
                        insurance.NonPatientInsuredFirstName.HasValue() ||
                        insurance.NonPatientInsuredLastName.HasValue())
                    {
                        HtmlTableRow row = new HtmlTableRow();
                        HtmlTableCell cellTitle = new HtmlTableCell();
                        HtmlTableCell cellValue = new HtmlTableCell();

                        var name = insurance.NameOfInsured.HasValue()
                            ? insurance.NameOfInsured
                            : string.Format("{0} {1} {2}",
                                    insurance.NonPatientInsuredFirstName, insurance.NonPatientInsuredMiddleName,
                                    insurance.NonPatientInsuredLastName)
                                .Replace("  ", " ")
                                .Trim();

                        row.ID = string.Format("divIns{0}_NameOfInsured", loopCounter);
                        cellTitle.Controls.Add(new LiteralControl("Name of Insured:"));
                        cellValue.Controls.Add(new LiteralControl(name.Sanitize()));

                        row.Controls.Add(cellTitle);
                        row.Controls.Add(cellValue);
                        tblInsuranceProviders.Rows.Add(row);
                    }

                    //DOB of Insured
                    if (insurance.DOBInsured.HasValue)
                    {
                        HtmlTableRow row = new HtmlTableRow();
                        HtmlTableCell cellTitle = new HtmlTableCell();
                        HtmlTableCell cellValue = new HtmlTableCell();

                        row.ID = string.Format("divIns{0}_DOBofInsured", loopCounter);
                        cellTitle.Controls.Add(new LiteralControl("DOB of Insured:"));
                        cellValue.Controls.Add(new LiteralControl(insurance.DOBInsured.Value.ToShortDateString()));

                        row.Controls.Add(cellTitle);
                        row.Controls.Add(cellValue);
                        tblInsuranceProviders.Rows.Add(row);
                    }

                    //Relationship Of Insured
                    if (insurance.RelationshipToPatient.HasValue() ||
                        insurance.RelationshipToPatientId.HasValue())
                    {
                        var relationship = string.Empty;

                        if (insurance.RelationshipToPatient.HasValue())
                        {
                            relationship = insurance.RelationshipToPatient.Sanitize();
                        }
                        else if (CurrentFacility.Settings.HasSetting("RCM"))
                        {
                            var context = HttpContext.Current;
                            var relationships = Task.Run( () =>
                            {
                                HttpContext.Current = context;
                                return _billingClientService.GetSingle("RelationsToInsured");
                            }).Result;

                            var relationshipMatch =
                                relationships.FirstOrDefault(r => r.Key.ToString() == insurance.RelationshipToPatientId) ?? new NetHealth.Client.Billing.KeyDescription<object, string>();

                            relationship = relationshipMatch.Description;
                        }

                        if (relationship.HasValue())
                        {
                            HtmlTableRow row = new HtmlTableRow();
                            HtmlTableCell cellTitle = new HtmlTableCell();
                            HtmlTableCell cellValue = new HtmlTableCell();

                            row.ID = string.Format("divIns{0}_RelationshipToPatient", loopCounter);
                            cellTitle.Controls.Add(new LiteralControl("Patient Relationship to Insured:"));
                            cellValue.Controls.Add(new LiteralControl(relationship));

                            row.Controls.Add(cellTitle);
                            row.Controls.Add(cellValue);
                            tblInsuranceProviders.Rows.Add(row);
                        }
                    }

                    //Address
                    if (insurance.NonPatientInsuredAddress.AddressLine1.HasValue())
                    {
                        HtmlTableRow row = new HtmlTableRow();
                        HtmlTableCell cellTitle = new HtmlTableCell();
                        HtmlTableCell cellValue = new HtmlTableCell();

                        var address = string.Format("{0}", insurance.NonPatientInsuredAddress.AddressLine1);

                        if ((insurance.NonPatientInsuredAddress.City + insurance.NonPatientInsuredAddress.State +
                             insurance.NonPatientInsuredAddress.PostalCode).HasValue())
                        {
                            address += string.Format("<br />{0}, {1} {2}{3}{4}",
                                insurance.NonPatientInsuredAddress.City,
                                insurance.NonPatientInsuredAddress.State, insurance.NonPatientInsuredAddress.PostalCode,
                                insurance.NonPatientInsuredAddress.PostalCode4.HasValue() ? "-" : String.Empty,
                                insurance.NonPatientInsuredAddress.PostalCode4);
                        }

                        row.ID = string.Format("divIns{0}_Address", loopCounter);
                        cellTitle.Controls.Add(new LiteralControl("Address:"));
                        cellValue.Controls.Add(new LiteralControl(address.Sanitize()));

                        row.Controls.Add(cellTitle);
                        row.Controls.Add(cellValue);
                        tblInsuranceProviders.Rows.Add(row);
                    }

                    //Phone
                    if (insurance.NonPatientInsuredTelephone.Number.HasValue())
                    {
                        HtmlTableRow row = new HtmlTableRow();
                        HtmlTableCell cellTitle = new HtmlTableCell();
                        HtmlTableCell cellValue = new HtmlTableCell();

                        row.ID = string.Format("divIns{0}_NonPatientInsuredTelephone", loopCounter);
                        cellTitle.Controls.Add(new LiteralControl("Phone:"));
                        cellValue.Controls.Add(
                            new LiteralControl(insurance.NonPatientInsuredTelephone.FormattedNumber.Sanitize()));

                        row.Controls.Add(cellTitle);
                        row.Controls.Add(cellValue);
                        tblInsuranceProviders.Rows.Add(row);
                    }

                    //Sex
                    if (insurance.NonPatientInsuredSex.HasValue())
                    {
                        HtmlTableRow row = new HtmlTableRow();
                        HtmlTableCell cellTitle = new HtmlTableCell();
                        HtmlTableCell cellValue = new HtmlTableCell();

                        row.ID = string.Format("divIns{0}_NonPatientInsuredSex", loopCounter);
                        cellTitle.Controls.Add(new LiteralControl("Sex:"));
                        cellValue.Controls.Add(new LiteralControl(insurance.NonPatientInsuredSex));

                        row.Controls.Add(cellTitle);
                        row.Controls.Add(cellValue);
                        tblInsuranceProviders.Rows.Add(row);
                    }
                }

                //Policy Number
                if (insurance.PolicyNumber.HasValue())
                {
                    HtmlTableRow row = new HtmlTableRow();
                    HtmlTableCell cellTitle = new HtmlTableCell();
                    HtmlTableCell cellValue = new HtmlTableCell();

                    row.ID = string.Format("divIns{0}_PolicyNumber", loopCounter);
                    cellTitle.Controls.Add(new LiteralControl("Policy Number:"));
                    cellValue.Controls.Add(new LiteralControl(insurance.PolicyNumber.Sanitize()));

                    row.Controls.Add(cellTitle);
                    row.Controls.Add(cellValue);
                    tblInsuranceProviders.Rows.Add(row);
                }

                //Group Name
                if (insurance.GroupName.HasValue())
                {
                    HtmlTableRow row = new HtmlTableRow();
                    HtmlTableCell cellTitle = new HtmlTableCell();
                    HtmlTableCell cellValue = new HtmlTableCell();

                    row.ID = string.Format("divIns{0}_GroupName", loopCounter);
                    cellTitle.Controls.Add(new LiteralControl("Group Name:"));
                    cellValue.Controls.Add(new LiteralControl(insurance.GroupName.Sanitize()));

                    row.Controls.Add(cellTitle);
                    row.Controls.Add(cellValue);
                    tblInsuranceProviders.Rows.Add(row);
                }

                //Group Number
                if (insurance.GroupNumber.HasValue())
                {
                    HtmlTableRow row = new HtmlTableRow();
                    HtmlTableCell cellTitle = new HtmlTableCell();
                    HtmlTableCell cellValue = new HtmlTableCell();

                    row.ID = string.Format("divIns{0}_GroupNumber", loopCounter);
                    cellTitle.Controls.Add(new LiteralControl("Group Number:"));
                    cellValue.Controls.Add(new LiteralControl(insurance.GroupNumber.Sanitize()));

                    row.Controls.Add(cellTitle);
                    row.Controls.Add(cellValue);
                    tblInsuranceProviders.Rows.Add(row);
                }

                //Deductible Amount
                if (insurance.DeductibleAmount.HasValue)
                {
                    HtmlTableRow row = new HtmlTableRow();
                    HtmlTableCell cellTitle = new HtmlTableCell();
                    HtmlTableCell cellValue = new HtmlTableCell();

                    row.ID = string.Format("divIns{0}_DeductibleAmount", loopCounter);
                    cellTitle.Controls.Add(new LiteralControl("Deductible Amount:"));
                    cellValue.Controls.Add(new LiteralControl(insurance.DeductibleAmount.Value.ToString("C")));

                    row.Controls.Add(cellTitle);
                    row.Controls.Add(cellValue);
                    tblInsuranceProviders.Rows.Add(row);
                }

                //Percent Coverage
                if (insurance.PercentCoverage.HasValue)
                {
                    HtmlTableRow row = new HtmlTableRow();
                    HtmlTableCell cellTitle = new HtmlTableCell();
                    HtmlTableCell cellValue = new HtmlTableCell();

                    row.ID = string.Format("divIns{0}_PercentCoverage", loopCounter);
                    cellTitle.Controls.Add(new LiteralControl("Percent Coverage:"));
                    cellValue.Controls.Add(new LiteralControl(insurance.PercentCoverage + "%"));

                    row.Controls.Add(cellTitle);
                    row.Controls.Add(cellValue);
                    tblInsuranceProviders.Rows.Add(row);
                }

                //Deductible Met
                if (insurance.DeductibleMet.HasValue)
                {
                    HtmlTableRow row = new HtmlTableRow();
                    HtmlTableCell cellTitle = new HtmlTableCell();
                    HtmlTableCell cellValue = new HtmlTableCell();

                    row.ID = string.Format("divIns{0}_DeductibleMet", loopCounter);
                    cellTitle.Controls.Add(new LiteralControl("Deductible Met:"));
                    cellValue.Controls.Add(new LiteralControl(insurance.DeductibleMet.Value.ToString("C")));

                    row.Controls.Add(cellTitle);
                    row.Controls.Add(cellValue);
                    tblInsuranceProviders.Rows.Add(row);
                }

                //Verified With
                if (insurance.VerifiedWith.HasValue())
                {
                    HtmlTableRow row = new HtmlTableRow();
                    HtmlTableCell cellTitle = new HtmlTableCell();
                    HtmlTableCell cellValue = new HtmlTableCell();

                    row.ID = string.Format("divIns{0}_VerifiedWith", loopCounter);
                    cellTitle.Controls.Add(new LiteralControl("Verified with:"));
                    cellValue.Controls.Add(new LiteralControl(insurance.VerifiedWith.Sanitize()));

                    row.Controls.Add(cellTitle);
                    row.Controls.Add(cellValue);
                    tblInsuranceProviders.Rows.Add(row);
                }
            }

            loopCounter++;
        }

        if (loopCounter == 0)
        {
            //Turn off entire content group if no insurance records
            cgInsuranceDetails.Visible = false;
        }

    }

    protected void SetAdditionalDocumentation()
    {
        if (_patientInfo.HospPastYear.HasValue)
        {
            lblNumberofHospitalizations.Text = _patientInfo.HospPastYear.ToString();
        }
        else
        {
            divNumberofHospitalizations.Visible = false;
        }
        if (_patientInfo.WRHospPastYear.HasValue)
        {
            lblNumberofWoundHospitalizations.Text = _patientInfo.WRHospPastYear.ToString();
        }
        else
        {
            divNumberofWoundHospitalizations.Visible = false;
        }
        if (_patientInfo.HomeHealthMonths.HasValue)
        {
            lblHowManyMonthsHomeHealth.Text = _patientInfo.HomeHealthMonths.ToString();
        }
        else
        {
            divHowManyMonthsHomeHealth.Visible = false;
        }
        if (_patientInfo.MontlyVisits.HasValue)
        {
            lblHowManyvisits.Text = _patientInfo.MontlyVisits.ToString();
        }
        else
        {
            divHowManyvisits.Visible = false;
        }

        lblRiskAssessment.Text = _codeTableService.GetCodeValue("Caregiver", _patientInfo.RiskAssessmentPerformed, CurrentFacility.FacilityID);
        if (!lblRiskAssessment.Text.HasValue())
        {
            divRiskAssessment.Visible = false;
        }

        //Turn off entire content group if nothing is displayed
        cgAdditionalDocumentation.Visible = (divNumberofHospitalizations.Visible || divNumberofWoundHospitalizations.Visible || divHowManyMonthsHomeHealth.Visible || divHowManyvisits.Visible || divRiskAssessment.Visible);

    }
    protected void SetCustomQuestions()
    {
        if (patientDocument.CustomQuestions.Count > 0)
        {
            var customQuestionsControl = this.LoadLibraryControl("CustomQuestionsViewer.ascx");
            plcCustomQuestions.Controls.Add(customQuestionsControl);
            customQuestionsViewer = (ICustomQuestionsViewer)customQuestionsControl;
            customQuestionsViewer.Render(patientDocument.CustomQuestions);
        }
    }
    protected void SetNotes()
    {
        //Patient Notes
        NotesTO PatientNotes = Notes.GetNotes(_patientID, "Patient");
        lblNotes.Text = Formatting.ReplaceLineBreaksForHTML(PatientNotes.AssessmentNote);

        //Turn off entire content group if no notes to display
        cgNotes.Visible = (lblNotes.Text.Trim() == "" ? false : true);
    }

    protected void BindAdmissionList()
    {
        List<AdmissionTO> patientAdmissions = new List<AdmissionTO>();
        patientAdmissions = Patient.GetAdmissions(_patientID);
        //CheckForConflictingAdmissions(patientAdmissions);
        listAdmissions.DataSource = patientAdmissions;
        listAdmissions.DataBind();

        //Turn off entire content group if no patient admissions to display
        if (patientAdmissions.Count == 0)
        {
            cgPatientAdmissions.Visible = false;
        }
    }

    protected string GetStatus(object admissionStatus)
    {
        if (admissionStatus != null)
        {
            return _codeTableService.GetCodeValue("patientStatus", (int)admissionStatus, CurrentFacility.FacilityID);
        }
        else
        {
            return "Active";
        }
    }

    protected string GetConsultOrPalliativeStatus(object consultOrPalliativeStatus)
    {
        if ((consultOrPalliativeStatus != null) && ((bool)consultOrPalliativeStatus))
        {
            return "Yes";
        }
        else
        {
            return "No";
        }
    }

    protected string GetConsultOrPalliativeLabelValue(object selection)
    {
        if ((string)selection == "Palliative")
        {
            if (!(CurrentFacility.Settings.HasSetting("HidePalliativeCare")))
            {
                return "Palliative Care Admission:";
            }
            else
            {
                return "&nbsp;";
            }
        }
        else if ((string)selection == "Consult")
        {
            if (!(CurrentFacility.Settings.HasSetting("HideConsult")))
            {
                return "Consult Admission:";
            }
            else
            {
                return "&nbsp;";
            }
        }
        else
        {
            return string.Empty;
        }
    }

    protected void AutomaticPrint()
    {
        string automaticPrint;

        automaticPrint = "PrintWindow();";

        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "automaticPrint", automaticPrint, true);
    }


    protected string GetDateDifference(object firstDate, object lastDate)
    {
        if ((firstDate != null) && (lastDate != null))
        {
            DateTime dtFirstDate = (DateTime)firstDate;
            DateTime dtLastDate = (DateTime)lastDate;
            TimeSpan dayDifference;

            dayDifference = dtLastDate - dtFirstDate;

            return dayDifference.Days.ToString();

        }
        else
        {
            return String.Empty;
        }
    }

    protected string FormatDate(object dateToFormat)
    {
        if (dateToFormat != null)
        {
            return ((DateTime)dateToFormat).ToShortDateString();
        }
        else
        {
            return String.Empty;
        }
    }

    protected string GetMeasurement(object objMeasurement)
    {
        float? measurement;

        if (objMeasurement != null)
        {
            measurement = (float)objMeasurement;
        }
        else
        {
            measurement = null;
        }

        measurement = Formatting.ConvertFromMetricUnit(measurement, Convert.ToInt32(CurrentFacility.Settings["Measurement"]), MetricConversionType.Length);

        if (measurement.HasValue)
        {
            return measurement.ToString() + " " + Formatting.GetMetricUnit(Convert.ToInt32(CurrentFacility.Settings["Measurement"]), MetricConversionType.Length);
        }
        else
        {
            return Formatting.GetMetricUnit(Convert.ToInt32(CurrentFacility.Settings["Measurement"]), MetricConversionType.Length);
        }
    }

    protected string GetArea(object objMeasurement)
    {
        float? measurement;

        if (objMeasurement != null)
        {
            measurement = (float)objMeasurement;
        }
        else
        {
            measurement = null;
        }

        measurement = Formatting.ConvertFromMetricUnit(measurement, Convert.ToInt32(CurrentFacility.Settings["Measurement"]), MetricConversionType.Area);

        if (measurement.HasValue)
        {
            return measurement.ToString() + " " + Formatting.GetMetricUnit(Convert.ToInt32(CurrentFacility.Settings["Measurement"]), MetricConversionType.Area);
        }
        else
        {
            return Formatting.GetMetricUnit(Convert.ToInt32(CurrentFacility.Settings["Measurement"]), MetricConversionType.Area);
        }
    }

    protected string GetVolume(object objMeasurement)
    {
        float? measurement;

        if (objMeasurement != null)
        {
            measurement = (float)objMeasurement;
        }
        else
        {
            measurement = null;
        }

        measurement = Formatting.ConvertFromMetricUnit(measurement, Convert.ToInt32(CurrentFacility.Settings["Measurement"]), MetricConversionType.Volume);

        if (measurement.HasValue)
        {
            return measurement.ToString() + " " + Formatting.GetMetricUnit(Convert.ToInt32(CurrentFacility.Settings["Measurement"]), MetricConversionType.Volume);
        }
        else
        {
            return Formatting.GetMetricUnit(Convert.ToInt32(CurrentFacility.Settings["Measurement"]), MetricConversionType.Volume);
        }
    }

    protected string GetMeasurementChange(object firstArea, object lastArea)
    {
        if ((firstArea != null) && (lastArea != null))
        {
            float fFirstArea;
            float fLastArea;
            float change;

            fFirstArea = (float)firstArea;
            fLastArea = (float)lastArea;

            change = ((fFirstArea - fLastArea) / fFirstArea) * 100;
            change = (float)Math.Round((float)change, 1);

            return change.ToString() + "%";

        }
        else
        {
            return "N/A";
        }
    }

    public ApplicationContext GetContext()
    {
        var context = new ApplicationContext();
        var page = Page as WoundExpertBasePage;
        if (page != null)
            context = page.GetContext();
        context.PatientID = _patientInfo.PatientID;
        return context;
    }

    //public override ApplicationContext GetContext()
    //{
    //    var context = base.GetContext();
    //    context.PatientID = _patientID;
    //    return context;
    //}

    #endregion
}