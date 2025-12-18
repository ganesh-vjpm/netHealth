using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using System.Text;
using NetHealth.WoundExpert.Collections;
using System.Text.RegularExpressions;
using NetHealth.WoundExpert.Settings;
using NetHealth.WoundExpert.Legacy.ExtensionMethods.JSON;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;
using NetHealth.WoundExpert.Business.Interfaces;
using NetHealth.EHR.Domain.Contracts.Legacy;

public partial class UserControls_SkinSubstituteQuickView : NetHealthUserControl
{
    #region Private Members

    private PatientDocument m_patient;
    private PatientDocument patient
    {
        get
        {
            if (m_patient == null)
                m_patient = DocumentLibrary.Find<PatientDocument>(docProperties.Patient.ID.Value);

            return m_patient;
        }
    }
    private List<PatientInsuranceTO> m_insuranceList;
    private List<PatientInsuranceTO> insuranceList
    {
        get
        {
            if (m_insuranceList == null)
                m_insuranceList = _patientInsuranceBusiness.GetPatientInsuranceList(docProperties.Patient.ID.Value, true);

            return m_insuranceList;
        }
    }
    private List<SkinSubstituteIVWound> ivWoundList = new List<SkinSubstituteIVWound>();
    private List<SkinSubstituteIVWound> orderWoundList = new List<SkinSubstituteIVWound>();
    private IVDocumentAndVendorList ivDocumentAndVendorList = new IVDocumentAndVendorList();
    private List<int> selectedWoundDocumentIDs = new List<int>();
    private List<NetHealth.WoundExpert.Documents.ICD10> ICD10CodeDescription = new List<NetHealth.WoundExpert.Documents.ICD10>();
    private SkinSubstituteIVMasterEditorProperties IVVendorProperties;
    private SkinSubstituteOrderMasterEditorProperties OrderVendorProperties;
    private DocumentProperties docProperties;
    private SkinSubstituteFormSentHistoryTO sentHistoryItem { get; set; }

    private WoundDocument woundDocument;
    private WoundAssessmentDocument woundAssessmentDocument;
    private DebridementDocument debridementDocument;

    private VisitTO m_visit = null;
    private VisitTO visit
    {
        get
        {
            if (m_visit == null)
                m_visit = Visit.GetVisit(docProperties.VisitID);

            return m_visit;
        }
    }
    private SuperBillDocument m_superbill;
    private SuperBillDocument superBill
    {
        get
        {
            if (m_superbill == null)
                m_superbill = DocumentLibrary.Find<SuperBillDocument>(docProperties.Patient.ID.Value, AdmissionDate, visit.VisitDate.Value);

            return m_superbill;
        }
    }
    private ProblemListDocument m_problemList;
    private ProblemListDocument problemList
    {
        get
        {
            if (m_problemList == null)
            {
                m_problemList = DocumentLibrary.Find<ProblemListDocument>(docProperties.Patient.ID.Value, AdmissionDate, visit.VisitDate.Value);
            }

            return m_problemList;
        }
    }
    private FacilityTO facility;
    private ClinicianTO clinician;
    private PhysicianTO physician;

    private List<WoundDocument> m_WoundDocuments;
    private List<WoundDocument> woundDocuments
    {
        get
        {
            if (m_WoundDocuments != null)
                return m_WoundDocuments;

            if (this.patient.PatientID.HasValue)
                m_WoundDocuments = DocumentLibrary.Select<WoundDocument>(this.patient.PatientID.Value).Where(w => w.ActiveWound && (!w.FirstAssessmentDate.HasValue || w.FirstAssessmentDate.Value.Date <= this.docProperties.DocumentDateTime.Date)).OrderBy(w => w.WoundNumber).ToList();
            else
                return new List<WoundDocument>();

            return m_WoundDocuments;
        }
    }

    private List<OptionTO> m_ListOfStates;
    private List<OptionTO> ListOfStates
    {
        get
        {
            if (m_ListOfStates != null)
                return m_ListOfStates;

            m_ListOfStates = _codeTableService.GetCodeTable("States", this.CurrentFacility.FacilityList, CodeTableSortBy.CodeValue, true, CurrentFacility.FacilityID);

            return m_ListOfStates;
        }
    }

    private List<string> IVRequiredFields = new List<string>();
    private List<string> OrderRequiredFields = new List<string>();
    private List<string> IVRecommendedFields = new List<string>();
    private List<string> OrderRecommendedFields = new List<string>();
    private List<string> QVWounds = new List<string>();
    //research section
    private List<string> ResearchWounds = new List<string>();
    private bool qvIVWoundsBound = false;
    private bool rchIVWoundsBound = false;
    private bool qvOrderWoundsBound = false;

    private StringBuilder sbStartUpScript;
    public List<SupportingDocumentationTO> SignatureRequiredConnectionsSupportingDocuments = new List<SupportingDocumentationTO>();
    #endregion

    #region Public Properties

    public DateTime AdmissionDate { get; set; }
    public string IVDocumentType { get; set; }
    public string IVMissingRequiredFields { get; set; }
    public string IVMissingRecommendedFields { get; set; }
    public string OrderMissingRequiredFields { get; set; }
    public string OrderMissingRecommendedFields { get; set; }
    [SetterProperty]
    public ISupportingDocumentation _supportingDocumentation { get; set; }
    [SetterProperty]
    public IFacilityService _facilityService { get; set; }
    [SetterProperty]
    public ICodeTableService _codeTableService { get; set; }

    [SetterProperty]
    public IDMEVendors DMEVendors { get; set; }
    [SetterProperty]
    public IPatientInsurance _patientInsuranceBusiness { get; set; }

    #endregion


    protected Dictionary<string, string> GetFormElements(string expressionToMatch)
    {
        Dictionary<string, string> elements = new Dictionary<string, string>();

        foreach (string element in Request.Form)
        {
            if (Regex.IsMatch(element, expressionToMatch))
            {
                elements.Add(this.GetControlID(element), Request.Form[element]);
            }
        }
        return elements;
    }

    private string GetControlID(string inputName)
    {
        string[] strParts = inputName.Split('$');

        return strParts[strParts.Length - 1];
    }

    public SkinSubstituteIVDocument SaveIVForm(SkinSubstituteIVDocument ivDocument)
    {

        if (chkEligibility.Checked)
        {
            docProperties = ivDocument.Properties;
            AdmissionDate = Convert.ToDateTime(ApplicationContext.AdmissionDate);
            List<string> selectedWoundIDs = hdnWounds.Value.Split(',').ToList();
            ivDocument.IVProperties.VendorName = hdnVendorName.Value;
            ivDocument.IVProperties.ProductName = hdnProductName.Value;
            ivDocument.IVProperties.RequiredFieldsMissing = !String.IsNullOrEmpty(hdnReqFieldsListIV.Value);

            var supportingDoc = hdnSupportingDocumentationTO.Value.FromJSON<List<SupportingDocumentationTOHelper>>();
            if (supportingDoc != null)
                ivDocument.IVProperties.SupportingDocuments = supportingDoc.ToTransferObjectList();

            SignatureRequiredConnectionsSupportingDocuments = ivDocument.IVProperties.SupportingDocuments.FindAll(s => s.DocumentSigned == false);

            ivDocument.IVProperties.SupportingDocuments = ivDocument.IVProperties.SupportingDocuments.FindAll(s => s.DocumentSigned == true);

            #region Patient Info Section

            if (lblPatientName.Style["display"] == "")
            {
                ivDocument.IVProperties.PatientInfo.Name = lblPatientName.Text;
            }
            else
            {
                ivDocument.IVProperties.PatientInfo.Name = tbxPatientName.Text;
            }


            if (lblPatientSSN.Style["display"] == "")
            {
                PatientTO protectedInfo = new PatientTO();
                var docId = (ivDocument != null && ivDocument.DocumentID.HasValue) ? ivDocument.DocumentID : patient.DocumentID;
                string documentType = (ivDocument != null && ivDocument.DocumentID.HasValue) ? hdnIVDocumentType.Value : patient.DocumentType;

                protectedInfo = NetHealth.WoundExpert.Business.Patient.GetProtectedInformation(docId, documentType);                         

                if (protectedInfo != null && protectedInfo.SSN.HasValue())
                {
                    ivDocument.IVProperties.PatientInfo.SSN = protectedInfo.SSN;
                }              
                   
            }
            else
            {
                ivDocument.IVProperties.PatientInfo.SSN = tbxPatientSSN.FormatText;
            }
            ivDocument.IVProperties.PatientInfo.Sex = ddlPatientSex.SelectedValue;

            //DOB
            if (lblPatientDOB.Style["display"] == "")
            {
                ivDocument.IVProperties.PatientInfo.DOB = Formatting.ToNullableDateTime(lblPatientDOB.Text);
            }
            else
            {
                ivDocument.IVProperties.PatientInfo.DOB = Formatting.ToNullableDateTime(dcPatientDOB.Text);
            }

            ivDocument.IVProperties.PatientInfo.Phone.Number = tbxPatientPhone1.Text + tbxPatientPhone2.Text + tbxPatientPhone3.Text;
            ivDocument.IVProperties.PatientInfo.CellPhone.Number = tbxPatientCellPhone1.Text + tbxPatientCellPhone2.Text + tbxPatientCellPhone3.Text;
            ivDocument.IVProperties.PatientInfo.Address.AddressLine1 = tbxPatientAddress1.Text;
            ivDocument.IVProperties.PatientInfo.Address.AddressLine2 = tbxPatientAddress2.Text;
            ivDocument.IVProperties.PatientInfo.Address.City = tbxPatientCity.Text;
            ivDocument.IVProperties.PatientInfo.Address.State = ddlPatientState.SelectedValue;
            ivDocument.IVProperties.PatientInfo.Address.ZipCode = tbxPatientZip.Text;
            ivDocument.IVProperties.PatientInfo.Address.ZipCode4 = tbxPatientZip2.Text;
            ivDocument.IVProperties.PatientInfo.EmergencyContact = tbxEmergencyContact.Text;
            ivDocument.IVProperties.PatientInfo.EmergencyContactPhone.Number = tbxEmergencyContactPhone1.Text + tbxEmergencyContactPhone2.Text + tbxEmergencyContactPhone3.Text;
            ivDocument.IVProperties.PatientInfo.PowerOfAttorney = chkPowerOfAttorney.Checked;
            if (ivDocument.IVProperties.PatientInfo.PowerOfAttorney.HasValue && ivDocument.IVProperties.PatientInfo.PowerOfAttorney.Value)
            {
                ivDocument.IVProperties.PatientInfo.PowerOfAttorneyName = tbxPowerOfAttorneyName.Text;
                ivDocument.IVProperties.PatientInfo.PowerOfAttorneyPhone.Number = tbxPowerOfAttorneyPhone1.Text + tbxPowerOfAttorneyPhone2.Text + tbxPowerOfAttorneyPhone3.Text;
            }
            if (ddlPatientInNursingHome.SelectedItem != null && !String.IsNullOrEmpty(ddlPatientInNursingHome.SelectedValue))
                ivDocument.IVProperties.PatientInfo.PatientInNursingHome = ddlPatientInNursingHome.SelectedValue == "Yes";

            if (ivDocument.IVProperties.PatientInfo.PatientInNursingHome.HasValue && ivDocument.IVProperties.PatientInfo.PatientInNursingHome.Value)
            {
                ivDocument.IVProperties.PatientInfo.NursingHomePlaceOfService = tbxNursingHomePlaceOfService.Text;
                if (ddlInNursingHomeOver100Days.SelectedItem != null && !String.IsNullOrEmpty(ddlInNursingHomeOver100Days.SelectedValue))
                    ivDocument.IVProperties.PatientInfo.InNursingHomeOver100Days = ddlInNursingHomeOver100Days.SelectedValue == "Yes";
            }
            if (ddlPatientInSurgicalGlobalPeriod.SelectedItem != null && !String.IsNullOrEmpty(ddlPatientInSurgicalGlobalPeriod.SelectedValue))
                ivDocument.IVProperties.PatientInfo.PatientInSurgicalGlobalPeriod = ddlPatientInSurgicalGlobalPeriod.SelectedValue == "Yes";

            ivDocument.IVProperties.PatientInfo.PatientHeight = tbxPatientHeight.Text;
            ivDocument.IVProperties.PatientInfo.PatientWeight = tbxPatientWeight.Text;
            ivDocument.IVProperties.PatientInfo.PatientBP = tbxPatientBP.Text;
            ivDocument.IVProperties.PatientInfo.PatientPulse = tbxPatientPulse.Text;
            ivDocument.IVProperties.PatientInfo.Caregiver = tbxCaregiver.Text;
            ivDocument.IVProperties.PatientInfo.CaregiverPhone.Number = tbxCaregiverPhone1.Text + tbxCaregiverPhone2.Text + tbxCaregiverPhone3.Text;
            ivDocument.IVProperties.PatientInfo.ProcedureInformation = ddlProcedureInformation.SelectedValue;
            if (ddlInSNF.SelectedItem != null && !String.IsNullOrEmpty(ddlInSNF.SelectedValue))
            {
                ivDocument.IVProperties.PatientInfo.IsInSNF = ddlInSNF.SelectedValue == "Yes";
                if(ddlInSNF.SelectedValue == "Yes")
                {
                    ivDocument.IVProperties.PatientInfo.NoOfDays = tbxNoOfDays.Text;
                }
            }
            ivDocument.IVProperties.PatientInfo.NameOfSNF = tbxNameOfSNF.Text;
            ivDocument.IVProperties.PatientInfo.PhoneOfSNF.Number = tbxSNFPhone1.Text + tbxSNFPhone2.Text + tbxSNFPhone3.Text;
            ivDocument.IVProperties.PatientInfo.PriorAuthorizationServices = chkPriorAuthorizationServices.Checked;
            if (ddlDermatologyPatient.SelectedItem != null && !String.IsNullOrEmpty(ddlDermatologyPatient.SelectedValue))
                ivDocument.IVProperties.PatientInfo.DermatologyPatient = ddlDermatologyPatient.SelectedValue == "Yes";

            ivDocument.IVProperties.PatientInfo.NewYearReverification = chkNewYearReverification.Checked;

            #endregion

            #region Insurance Info Section

            ivDocument.IVProperties.PrimaryInsurance.Name = tbxPInsuranceName.Text;
            ivDocument.IVProperties.PrimaryInsurance.Type = tbxPInsuranceType.Text;
            ivDocument.IVProperties.PrimaryInsurance.ProviderAndFacilityInNetwork = ddlPInsuranceInNetwork.SelectedValue;
            ivDocument.IVProperties.PrimaryInsurance.Address.AddressLine1 = tbxPInsuranceAddress1.Text;
            ivDocument.IVProperties.PrimaryInsurance.Address.AddressLine2 = tbxPInsuranceAddress2.Text;
            ivDocument.IVProperties.PrimaryInsurance.Address.City = tbxPInsuranceCity.Text;
            ivDocument.IVProperties.PrimaryInsurance.Address.State = ddlPInsuranceState.SelectedValue;
            ivDocument.IVProperties.PrimaryInsurance.Address.ZipCode = tbxPInsuranceZip.Text;
            ivDocument.IVProperties.PrimaryInsurance.Address.ZipCode4 = tbxPInsuranceZip2.Text;

            ivDocument.IVProperties.PrimaryInsurance.Phone.Number = tbxPInsurancePhone1.Text + tbxPInsurancePhone2.Text + tbxPInsurancePhone3.Text;
            if (ddlPInsurancePreferredProvider.SelectedItem != null && !String.IsNullOrEmpty(ddlPInsurancePreferredProvider.SelectedValue))
                ivDocument.IVProperties.PrimaryInsurance.PreferredProvider = ddlPInsurancePreferredProvider.SelectedValue == "Yes";
            ivDocument.IVProperties.PrimaryInsurance.PolicyNumber = tbxPInsurancePolicyNumber.Text;
            ivDocument.IVProperties.PrimaryInsurance.NameOfPolicyHolder = tbxPInsuranceNameOfPolicyHolder.Text;
            ivDocument.IVProperties.PrimaryInsurance.PolicyHolderDOB = Formatting.ToNullableDateTime(dcPInsurancePolicyHolderDOB.Text);
            ivDocument.IVProperties.PrimaryInsurance.RelationToPatient = tbxPInsuranceRelationToPatient.Text;
            ivDocument.IVProperties.PrimaryInsurance.GroupName = tbxPInsuranceGroupName.Text;
            ivDocument.IVProperties.PrimaryInsurance.GroupNumber = tbxPInsuranceGroupNumber.Text;
            if (ddlPInsuranceParticipatingStatus.SelectedItem != null)
                ivDocument.IVProperties.PrimaryInsurance.ParticipatingStatus = ddlPInsuranceParticipatingStatus.SelectedValue;

            ivDocument.IVProperties.PrimaryInsurance.PatientEmployer = tbxPInsurancePatientEmployer.Text;
            if (ddlPInsurancePrimaryInsuranceMedicaid.SelectedItem != null && !String.IsNullOrEmpty(ddlPInsurancePrimaryInsuranceMedicaid.SelectedValue))
                ivDocument.IVProperties.PrimaryInsurance.PrimaryInsuranceMedicaid = ddlPInsurancePrimaryInsuranceMedicaid.SelectedValue == "Yes";

            if (ivDocument.IVProperties.PrimaryInsurance.PrimaryInsuranceMedicaid.HasValue && ivDocument.IVProperties.PrimaryInsurance.PrimaryInsuranceMedicaid.Value)
                ivDocument.IVProperties.PrimaryInsurance.MedicaidProviderNumber = tbxPInsuranceMedicaidProviderNumber.Text;
            ivDocument.IVProperties.PrimaryInsurance.InsuranceID = tbxPInsuranceID.Text;
            ivDocument.IVProperties.PrimaryInsurance.SubscriberName = tbxPSubscriberName.Text;
            ivDocument.IVProperties.PrimaryInsurance.SubscriberDOB = Formatting.ToNullableDateTime(dcPSubscriberDOB.Text);

            ivDocument.IVProperties.SecondaryInsurance.Name = tbxSInsuranceName.Text;
            ivDocument.IVProperties.SecondaryInsurance.Type = tbxSInsuranceType.Text;
            ivDocument.IVProperties.SecondaryInsurance.ProviderAndFacilityInNetwork = ddlSInsuranceInNetwork.SelectedValue;
            ivDocument.IVProperties.SecondaryInsurance.Address.AddressLine1 = tbxSInsuranceAddress1.Text;
            ivDocument.IVProperties.SecondaryInsurance.Address.AddressLine2 = tbxSInsuranceAddress2.Text;
            ivDocument.IVProperties.SecondaryInsurance.Address.City = tbxSInsuranceCity.Text;
            ivDocument.IVProperties.SecondaryInsurance.Address.State = ddlSInsuranceState.SelectedValue;
            ivDocument.IVProperties.SecondaryInsurance.Address.ZipCode = tbxSInsuranceZip.Text;
            ivDocument.IVProperties.SecondaryInsurance.Address.ZipCode4 = tbxSInsuranceZip2.Text;

            ivDocument.IVProperties.SecondaryInsurance.Phone.Number = tbxSInsurancePhone1.Text + tbxSInsurancePhone2.Text + tbxSInsurancePhone3.Text;
            if (ddlSInsurancePreferredProvider.SelectedItem != null && !String.IsNullOrEmpty(ddlSInsurancePreferredProvider.SelectedValue))
                ivDocument.IVProperties.SecondaryInsurance.PreferredProvider = ddlSInsurancePreferredProvider.SelectedValue == "Yes";
            ivDocument.IVProperties.SecondaryInsurance.PolicyNumber = tbxSInsurancePolicyNumber.Text;
            ivDocument.IVProperties.SecondaryInsurance.NameOfPolicyHolder = tbxSInsuranceNameOfPolicyHolder.Text;
            ivDocument.IVProperties.SecondaryInsurance.PolicyHolderDOB = Formatting.ToNullableDateTime(dcSInsurancePolicyHolderDOB.Text);
            ivDocument.IVProperties.SecondaryInsurance.RelationToPatient = tbxSInsuranceRelationToPatient.Text;
            ivDocument.IVProperties.SecondaryInsurance.GroupName = tbxSInsuranceGroupName.Text;
            ivDocument.IVProperties.SecondaryInsurance.GroupNumber = tbxSInsuranceGroupNumber.Text;
            if (ddlSInsuranceParticipatingStatus.SelectedItem != null)
                ivDocument.IVProperties.SecondaryInsurance.ParticipatingStatus = ddlSInsuranceParticipatingStatus.SelectedValue;

            ivDocument.IVProperties.SecondaryInsurance.PatientEmployer = tbxSInsurancePatientEmployer.Text;

            ivDocument.IVProperties.SecondaryInsurance.InsuranceID = tbxSInsuranceID.Text;
            ivDocument.IVProperties.SecondaryInsurance.SubscriberName = tbxSSubscriberName.Text;
            ivDocument.IVProperties.SecondaryInsurance.SubscriberDOB = Formatting.ToNullableDateTime(dcSSubscriberDOB.Text);

            //teriary insurance
            ivDocument.IVProperties.TertiaryInsurance.Name = tbxTInsuranceName.Text;
            ivDocument.IVProperties.TertiaryInsurance.Type = tbxTInsuranceType.Text;
            ivDocument.IVProperties.TertiaryInsurance.Address.AddressLine1 = tbxTInsuranceAddress1.Text;
            ivDocument.IVProperties.TertiaryInsurance.Address.AddressLine2 = tbxTInsuranceAddress2.Text;
            ivDocument.IVProperties.TertiaryInsurance.Address.City = tbxTInsuranceCity.Text;
            ivDocument.IVProperties.TertiaryInsurance.Address.State = ddlTInsuranceState.SelectedValue;
            ivDocument.IVProperties.TertiaryInsurance.Address.ZipCode = tbxTInsuranceZip.Text;
            ivDocument.IVProperties.TertiaryInsurance.Address.ZipCode4 = tbxTInsuranceZip2.Text;

            ivDocument.IVProperties.TertiaryInsurance.Phone.Number = tbxTInsurancePhone1.Text + tbxTInsurancePhone2.Text + tbxTInsurancePhone3.Text;
            if (ddlTInsurancePreferredProvider.SelectedItem != null && !String.IsNullOrEmpty(ddlTInsurancePreferredProvider.SelectedValue))
                ivDocument.IVProperties.TertiaryInsurance.PreferredProvider = ddlTInsurancePreferredProvider.SelectedValue == "Yes";
            ivDocument.IVProperties.TertiaryInsurance.PolicyNumber = tbxTInsurancePolicyNumber.Text;
            ivDocument.IVProperties.TertiaryInsurance.NameOfPolicyHolder = tbxTInsuranceNameOfPolicyHolder.Text;
            ivDocument.IVProperties.TertiaryInsurance.PolicyHolderDOB = Formatting.ToNullableDateTime(dcTInsurancePolicyHolderDOB.Text);
            ivDocument.IVProperties.TertiaryInsurance.RelationToPatient = tbxTInsuranceRelationToPatient.Text;
            ivDocument.IVProperties.TertiaryInsurance.GroupName = tbxTInsuranceGroupName.Text;
            ivDocument.IVProperties.TertiaryInsurance.GroupNumber = tbxTInsuranceGroupNumber.Text;
            if (ddlTInsuranceParticipatingStatus.SelectedItem != null)
                ivDocument.IVProperties.TertiaryInsurance.ParticipatingStatus = ddlTInsuranceParticipatingStatus.SelectedValue;

            ivDocument.IVProperties.TertiaryInsurance.PatientEmployer = tbxTInsurancePatientEmployer.Text;

            #endregion

            #region Facility Info Section

            ivDocument.IVProperties.FacilityInfo.FacilityName = tbxFacilityName.Text;
            ivDocument.IVProperties.FacilityInfo.ContactName = tbxContactName.Text;
            ivDocument.IVProperties.FacilityInfo.ContactEmail = tbxContactEmail.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityAddress.AddressLine1 = tbxFacilityAddress1.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityAddress.AddressLine2 = tbxFacilityAddress2.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityAddress.City = tbxFacilityCity.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityAddress.State = ddlFacilityState.SelectedValue;
            ivDocument.IVProperties.FacilityInfo.FacilityAddress.ZipCode = tbxFacilityZip.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityAddress.ZipCode4 = tbxFacilityZip2.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityPhone.Number = tbxFacilityPhone1.Text + tbxFacilityPhone2.Text + tbxFacilityPhone3.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityFax.Number = tbxFacilityFax1.Text + tbxFacilityFax2.Text + tbxFacilityFax3.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityNPI = tbxFacilityNPI.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityTaxID = tbxFacilityTaxID.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityMedicaidProviderNumber = tbxFacilityMedicaidProviderNumber.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityComponentOfCare = tbxFacilityComponentOfCare.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityCustomerAccount = TbxFacilityCustomerAccount.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityRequestorcontactName = tbxFacilityContactName.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityRequestorcontactPhone.Number = tbxFacilityContactPhone1.Text + tbxFacilityContactPhone2.Text + tbxFacilityContactPhone3.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityPTAN = tbxFacilityPTAN.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityPreferredContactMethod = ddlFacilityPreferredContactMethod.SelectedValue;
            ivDocument.IVProperties.FacilityInfo.FacilityContactFax.Number = tbxFacilityContactFax1.Text + tbxFacilityContactFax2.Text + tbxFacilityContactFax3.Text;



            if (ddlFacilityPlaceOfService.SelectedItem != null)
                ivDocument.IVProperties.FacilityInfo.FacilityPlaceOfService = ddlFacilityPlaceOfService.SelectedValue;
            ivDocument.IVProperties.FacilityInfo.FacilityMedicaidProviderNumber = tbxFacilityMedicaidProviderNumber.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityMedicareContractor = tbxFacilityMedicareContractor.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityTreatmentSetting = ddlFacilityTreatmentSetting.SelectedValue;
            if (ivDocument.IVProperties.FacilityInfo.FacilityTreatmentSetting.ToString() == "Other")
                ivDocument.IVProperties.FacilityInfo.FacilityTreatmentSettingOther = tbxFacilityTreatmentSettingOther.Text;
            ivDocument.IVProperties.FacilityInfo.FacilityAdministrator = tbxFacilityAdministrator.Text;
            #endregion

            #region Physician Info Section

            ivDocument.IVProperties.PhysicianInfo.PhysicianTitle = tbxPhysicianTitle.Text;

            if(hdnIVDocumentType.Value == "SkinSubstituteSmithNephewIVDocument")
            {
                ivDocument.IVProperties.PhysicianInfo.PhysicianFullName = tbxPhysicianName.Text;
            }
            else
            {
                ivDocument.IVProperties.PhysicianInfo.PhysicianName = tbxPhysicianName.Text;
            }

            ivDocument.IVProperties.PhysicianInfo.PhysicianSpeciality = tbxPhysicianSpeciality.Text;
            ivDocument.IVProperties.PhysicianInfo.PhysicianAddress.AddressLine1 = tbxPhysicianAddress1.Text;
            ivDocument.IVProperties.PhysicianInfo.PhysicianAddress.AddressLine2 = tbxPhysicianAddress2.Text;
            ivDocument.IVProperties.PhysicianInfo.PhysicianAddress.City = tbxPhysicianCity.Text;
            ivDocument.IVProperties.PhysicianInfo.PhysicianAddress.State = ddlPhysicianState.SelectedValue;
            ivDocument.IVProperties.PhysicianInfo.PhysicianAddress.ZipCode = tbxPhysicianZip.Text;
            ivDocument.IVProperties.PhysicianInfo.PhysicianAddress.ZipCode4 = tbxPhysicianZip2.Text;
            ivDocument.IVProperties.PhysicianInfo.PhysicianPhone.Number = tbxPhysicianPhone1.Text + tbxPhysicianPhone2.Text + tbxPhysicianPhone3.Text;
            ivDocument.IVProperties.PhysicianInfo.PhysicianFax.Number = tbxPhysicianFax1.Text + tbxPhysicianFax2.Text + tbxPhysicianFax3.Text;
            ivDocument.IVProperties.PhysicianInfo.PhysicianNPI = tbxPhysicianNPI.Text;
            ivDocument.IVProperties.PhysicianInfo.PhysicianTaxID = tbxPhysicianTaxID.Text;
            ivDocument.IVProperties.PhysicianInfo.PhysicianEmail = tbxPhysicianEmail.Text;
            ivDocument.IVProperties.PhysicianInfo.PhysicianUserID = Formatting.ToNullableInt(hdnPhysicianID.Value);
            ivDocument.IVProperties.PhysicianInfo.PhysicianPTAN = tbxPhysicianPTAN.Text;
            ivDocument.IVProperties.PhysicianInfo.MedicarePTAN = tbxMedicarePTAN.Text;
            ivDocument.IVProperties.PhysicianInfo.ContactPerson = tbxPhysicianContactPerson.Text;
            ivDocument.IVProperties.PhysicianInfo.ContactEmail = tbxPhysicianContactEmail.Text;
            ivDocument.IVProperties.PhysicianInfo.ContactFax.Number = tbxPhysicianContactFax1.Text + tbxPhysicianContactFax2.Text + tbxPhysicianContactFax3.Text;

            #endregion

            #region Wound Info
            if (hdnVendorName.Value != "Osiris")
            {
                List<int> selectedWounds = new List<int>();
                foreach (RepeaterItem w in rptQVWoundListDiv.Items)
                {
                    HtmlInputCheckBox chkWound = (HtmlInputCheckBox)w.FindControl("chkWound");
                    if (selectedWoundIDs.Contains(chkWound.Value))
                    {
                        selectedWounds.Add(Formatting.ToNullableInt(chkWound.Value).Value);
                    }
                }

                foreach (RepeaterItem wound in rptQVWoundInfo.Items)
                {
                    HiddenField hdnWoundDocumentID = (HiddenField)wound.FindControl("hdnWoundDocumentID");
                    HiddenField hdnWoundNumber = (HiddenField)wound.FindControl("hdnWoundNumber");
                    HiddenField hdnWoundType = (HiddenField)wound.FindControl("hdnWoundType");
                    HiddenField hdnWoundLocation = (HiddenField)wound.FindControl("hdnWoundLocation");
                    HiddenField hdnDurationOfWound = (HiddenField)wound.FindControl("hdnDurationOfWound");


                    Label lblWoundName = (Label)wound.FindControl("lblWoundName");
                    Label lblResultOfAccident = (Label)wound.FindControl("lblResultOfAccident");
                    Label lblDateOfAccident = (Label)wound.FindControl("lblDateOfAccident");
                    Label lblAccidentType = (Label)wound.FindControl("lblAccidentType");
                    Label lblResponsibleParty = (Label)wound.FindControl("lblResponsibleParty");
                    Label lblLength = (Label)wound.FindControl("lblLength");
                    Label lblWidth = (Label)wound.FindControl("lblWidth");
                    Label lblDepth = (Label)wound.FindControl("lblDepth");
                    Label lblGradeStageThickness = (Label)wound.FindControl("lblGradeStageThickness");
                    Label lblExudateAmount = (Label)wound.FindControl("lblExudateAmount");
                    Label lblTunneling = (Label)wound.FindControl("lblTunneling");
                    Label lblUndermining = (Label)wound.FindControl("lblUndermining");
                    Label lblDebridementPerformed = (Label)wound.FindControl("lblDebridementPerformed");
                    Label lblDebridementType = (Label)wound.FindControl("lblDebridementType");
                    Label lblDebridementDate = (Label)wound.FindControl("lblDebridementDate");
                    Label lblWoundStatus = (Label)wound.FindControl("lblWoundStatus");

                    var woundDocID = Formatting.ToNullableInt(hdnWoundDocumentID.Value);

                    if (selectedWounds.Contains(woundDocID.Value))
                    {
                        SkinSubstituteIVWound skinSubWound = new SkinSubstituteIVWound();

                        skinSubWound.WoundDocumentID = woundDocID;
                        skinSubWound.WoundNumber = hdnWoundNumber.Value;
                        skinSubWound.WoundType = hdnWoundType.Value;
                        skinSubWound.WoundLocation = hdnWoundLocation.Value;
                        skinSubWound.DurationOfWound = Formatting.ToNullableInt(hdnDurationOfWound.Value);

                        if (!String.IsNullOrEmpty(lblResultOfAccident.Text))
                            skinSubWound.ResultOfAccident = lblResultOfAccident.Text == "Yes";
                        else
                            skinSubWound.ResultOfAccident = null;
                        if (skinSubWound.ResultOfAccident.HasValue && skinSubWound.ResultOfAccident.Value)
                        {
                            skinSubWound.DateOfAccident = Formatting.ToNullableDateTime(lblDateOfAccident.Text);
                            skinSubWound.AccidentType = lblAccidentType.Text;
                            skinSubWound.ResponsibleParty = lblResponsibleParty.Text;
                        }
                        skinSubWound.Length = lblLength.Text;
                        skinSubWound.Width = lblWidth.Text;
                        skinSubWound.Depth = lblDepth.Text;
                        skinSubWound.GradeStageThickness = lblGradeStageThickness.Text;
                        skinSubWound.ExudateAmount = lblExudateAmount.Text;
                        skinSubWound.Tunneling = lblTunneling.Text;
                        skinSubWound.Undermining = lblUndermining.Text;
                        skinSubWound.DebridementPerformed = lblDebridementPerformed.Text;
                        skinSubWound.DebridementType = lblDebridementType.Text;
                        skinSubWound.DebridementDate = Formatting.ToNullableDateTime(lblDebridementDate.Text);
                        skinSubWound.WoundStatus = lblWoundStatus.Text;


                        ivDocument.IVProperties.Wounds.Add(skinSubWound);
                    }
                }
            }

            if (ivDocumentAndVendorList.VendorList.Contains(hdnVendorName.Value))
            {
                List<string> lstskinSubWound = new List<string>();
                List<int> selectedWounds = new List<int>();
                List<SkinSubstituteIVWound> lstSkinSubstituteIVWound = new List<SkinSubstituteIVWound>();
                foreach (RepeaterItem w in rptWoundInformationWoundList.Items)
                {
                    SkinSubstituteIVWound skinWound = new SkinSubstituteIVWound();
                    HtmlInputCheckBox chkWound = (HtmlInputCheckBox)w.FindControl("chkWound");
                    DropDownList ddlWoundICD10PrimaryCode = (DropDownList)w.FindControl("ddlWoundICD10PrimaryCode");
                    DropDownList ddlWoundICD10SecondaryCode = (DropDownList)w.FindControl("ddlWoundICD10SecondaryCode");
                    HiddenField hdnWoundICD10Primaryshow = (HiddenField)w.FindControl("hdnWoundICD10Primary");
                    HiddenField hdnWoundICD10Secondaryshow = (HiddenField)w.FindControl("hdnWoundICD10Secondary");

                    if (selectedWoundIDs.Contains(chkWound.Value))
                    {
                        selectedWounds.Add(Formatting.ToNullableInt(chkWound.Value).Value);

                        if (ddlWoundICD10PrimaryCode.SelectedItem.Value != "")
                        {
                            string[] PrimaryDiagnosis = ddlWoundICD10PrimaryCode.SelectedItem.Value.Split(new[] { '-' }, 2);
                            if (PrimaryDiagnosis.Length > 0)
                            {
                                skinWound.WoundPrimaryICD10Code = PrimaryDiagnosis[0].Trim();
                                skinWound.WoundPrimaryICD10CodeDescription = PrimaryDiagnosis[1].Trim();
                            }
                        }
                        else
                        {
                            string[] PrimaryDiagnosis = hdnWoundICD10Primaryshow.Value.Split(new[] { '-' }, 2);
                            if (PrimaryDiagnosis.Length > 0)
                            {
                                skinWound.WoundPrimaryICD10Code = PrimaryDiagnosis[0].Trim();
                                skinWound.WoundPrimaryICD10CodeDescription = PrimaryDiagnosis[1].Trim();
                            }
                        }


                        if (ddlWoundICD10SecondaryCode.SelectedItem.Value != "")
                        {
                            string[] secondaryDiagnosis = ddlWoundICD10SecondaryCode.SelectedItem.Value.Split(new[] { '-' }, 2);
                            if (secondaryDiagnosis.Length > 0)
                            {
                                skinWound.WoundSecondaryICD10Code = secondaryDiagnosis[0].Trim();
                                skinWound.WoundSecondaryICD10CodeDescription = secondaryDiagnosis[1].Trim();
                            }
                        }
                        else
                        {

                            if (hdnWoundICD10Secondaryshow.Value != "")
                            {
                                string[] secondaryDiagnosis = hdnWoundICD10Secondaryshow.Value.Split(new[] { '-' }, 2);
                                if (secondaryDiagnosis.Length > 0)
                                {
                                    skinWound.WoundSecondaryICD10Code = secondaryDiagnosis[0].Trim();
                                    skinWound.WoundSecondaryICD10CodeDescription = secondaryDiagnosis[1].Trim();
                                }
                            }
                        }

                        skinWound.WoundDocumentID = Formatting.ToNullableInt(chkWound.Value).Value;
                        lstSkinSubstituteIVWound.Add(skinWound);
                    }

                }

                foreach (RepeaterItem wound in rptWoundInformation.Items)
                {
                    HiddenField hdnWoundDocumentID = (HiddenField)wound.FindControl("hdnWoundDocumentID");
                    HiddenField hdnWoundNumber = (HiddenField)wound.FindControl("hdnWoundNumber");
                    HiddenField hdnWoundType = (HiddenField)wound.FindControl("hdnWoundType");
                    HiddenField hdnWoundLocation = (HiddenField)wound.FindControl("hdnWoundLocation");

                    Label lblWoundName = (Label)wound.FindControl("lblWoundName");
                    Label lblDateAcquired = (Label)wound.FindControl("lblDateAcquired");
                    Label lblLength = (Label)wound.FindControl("lblLength");
                    Label lblWidth = (Label)wound.FindControl("lblWidth");
                    Label lblDepth = (Label)wound.FindControl("lblDepth");
                    Label lblArea = (Label)wound.FindControl("lblArea");
                    Label lblVolume = (Label)wound.FindControl("lblVolume");
                    Label lblWoundStatus = (Label)wound.FindControl("lblWoundStatus");
                    Label lblGradeStageThickness = (Label)wound.FindControl("lblGradeStageThickness");

                    var woundDocID = Formatting.ToNullableInt(hdnWoundDocumentID.Value);

                    if (selectedWounds.Contains(woundDocID.Value))
                    {
                        SkinSubstituteIVWound skinSubWound = new SkinSubstituteIVWound();
                        skinSubWound.WoundDocumentID = woundDocID;
                        skinSubWound.WoundNumber = hdnWoundNumber.Value;
                        skinSubWound.WoundType = hdnWoundType.Value;
                        skinSubWound.WoundLocation = hdnWoundLocation.Value;
                        skinSubWound.DateAcquired = Formatting.ToNullableDateTime(lblDateAcquired.Text);
                        skinSubWound.Length = lblLength.Text;
                        skinSubWound.Width = lblWidth.Text;
                        skinSubWound.Depth = lblDepth.Text;
                        skinSubWound.Area = lblArea.Text;
                        skinSubWound.Volume = lblVolume.Text;
                        skinSubWound.WoundStatus = lblWoundStatus.Text;
                        skinSubWound.GradeStageThickness = lblGradeStageThickness.Text;


                        var woundlist = hdnSelectedWoundInformation.Value.FromJSON<List<SkinSubstituteIVWound>>();

                        foreach (var woundData in woundlist)
                        {
                            if (woundData.WoundDocumentID == woundDocID)
                            {
                                skinSubWound.WoundTreatedPreviously = woundData.WoundTreatedPreviously;
                                if (hdnVendorName.Value == "LifeNet Health - Benefit Verification Request")
                                {
                                    skinSubWound.WoundOther = woundData.WoundOther;
                                    skinSubWound.WoundFreeOfInfection = woundData.WoundFreeOfInfection;
                                }

                                if (woundData.WoundTreatedPreviously.ToValue())
                                {
                                    skinSubWound.ProductUsedToTreatWound = woundData.ProductUsedToTreatWound;
                                    skinSubWound.NumberOfPreviousApplications = woundData.NumberOfPreviousApplications;
                                }
                                foreach (var skinSubstituteIVWound in lstSkinSubstituteIVWound)
                                {
                                    if (woundData.WoundDocumentID == skinSubstituteIVWound.WoundDocumentID)
                                    {
                                        skinSubWound.WoundPrimaryICD10Code = skinSubstituteIVWound.WoundPrimaryICD10Code;
                                        skinSubWound.WoundPrimaryICD10CodeDescription = skinSubstituteIVWound.WoundPrimaryICD10CodeDescription;
                                        skinSubWound.WoundSecondaryICD10Code = skinSubstituteIVWound.WoundSecondaryICD10Code;
                                        skinSubWound.WoundSecondaryICD10CodeDescription = skinSubstituteIVWound.WoundSecondaryICD10CodeDescription;                                        
                                    }
                                }
                            }
                        }

                        ivDocument.IVProperties.Wounds.Add(skinSubWound);
                    }
                }
            }

            if (hdnProductName.Value == "Apligraf")
            {
                if (!String.IsNullOrEmpty(ddlPrimaryICD9Code.SelectedValue))
                {
                    string[] splitPrimaryICD9Code = ddlPrimaryICD9Code.SelectedValue.Split(new string[] { "||" }, StringSplitOptions.None);
                    ivDocument.IVProperties.PrimaryICD9Code.ICD9Code = splitPrimaryICD9Code[0];
                    ivDocument.IVProperties.PrimaryICD9Code.Description = splitPrimaryICD9Code[1];
                }

                if (!String.IsNullOrEmpty(ddlSecondaryICD9Code.SelectedValue))
                {
                    string[] splitSecondaryICD9Code = ddlSecondaryICD9Code.SelectedValue.Split(new string[] { "||" }, StringSplitOptions.None);
                    ivDocument.IVProperties.SecondaryICD9Code.ICD9Code = splitSecondaryICD9Code[0];
                    ivDocument.IVProperties.SecondaryICD9Code.Description = splitSecondaryICD9Code[1];
                }

                if (!String.IsNullOrEmpty(ddlPrimaryICD10Code.SelectedValue))
                {
                    string[] splitPrimaryICD10Code = ddlPrimaryICD10Code.SelectedValue.Split(new string[] { "||" }, StringSplitOptions.None);
                    ivDocument.IVProperties.PrimaryICD10Code.ICD10Code = splitPrimaryICD10Code[0];
                    ivDocument.IVProperties.PrimaryICD10Code.Description = splitPrimaryICD10Code[1];
                }

                if (!String.IsNullOrEmpty(ddlSecondaryICD10Code.SelectedValue))
                {
                    string[] splitSecondaryICD10Code = ddlSecondaryICD10Code.SelectedValue.Split(new string[] { "||" }, StringSplitOptions.None);
                    ivDocument.IVProperties.SecondaryICD10Code.ICD10Code = splitSecondaryICD10Code[0];
                    ivDocument.IVProperties.SecondaryICD10Code.Description = splitSecondaryICD10Code[1];
                }
            }
            else
            {
                Dictionary<string, string> ICD9CodeKeys = GetFormElements("hdnICD9Code");
                List<string> ICD9Codes = new List<string>();
                List<string> ICD9Descriptions = new List<string>();

                foreach (string test in ICD9CodeKeys.Keys)
                {
                    ICD9Codes.Add(ICD9CodeKeys[test]);
                }

                Dictionary<string, string> ICD9DescriptionKeys = GetFormElements("hdnICD9Description");

                foreach (string test in ICD9DescriptionKeys.Keys)
                {
                    ICD9Descriptions.Add(ICD9DescriptionKeys[test]);
                }

                for (int i = 0; i < ICD9Codes.Count; i++)
                {
                    NetHealth.WoundExpert.Documents.ICD9 item = new NetHealth.WoundExpert.Documents.ICD9();
                    item.ICD9Code = ICD9Codes[i];
                    item.Description = ICD9Descriptions[i];
                    ivDocument.IVProperties.ICD9Codes.Add(item);
                }

                ivDocument.IVProperties.ICD9Codes.Reverse();

                //ICD10
                Dictionary<string, string> ICD10CodeKeys = GetFormElements("hdnICD10Code");
                List<string> ICD10Codes = new List<string>();
                List<string> ICD10Descriptions = new List<string>();

                foreach (string test in ICD10CodeKeys.Keys)
                {
                    ICD10Codes.Add(ICD10CodeKeys[test]);
                }

                Dictionary<string, string> ICD10DescriptionKeys = GetFormElements("hdnICD10Description");

                foreach (string test in ICD10DescriptionKeys.Keys)
                {
                    ICD10Descriptions.Add(ICD10DescriptionKeys[test]);
                }

                for (int i = 0; i < ICD10Codes.Count; i++)
                {
                    NetHealth.WoundExpert.Documents.ICD10 item = new NetHealth.WoundExpert.Documents.ICD10();
                    item.ICD10Code = ICD10Codes[i];
                    item.Description = ICD10Descriptions[i];
                    ivDocument.IVProperties.ICD10Codes.Add(item);
                }

                ivDocument.IVProperties.ICD10Codes.Reverse();
            }

            #endregion

            #region Product Ordering Section

            if (ivDocument.IVProperties.ProductName == "TheraSkin")
            {
                if (rblProductRequested.SelectedItem != null)
                    ivDocument.IVProperties.ProductOrder.ProductRequested = rblProductRequested.SelectedValue;
            }
            else
            {
                ivDocument.IVProperties.ProductOrder.ProductRequested = tbxProductRequested.Text;
            }
            ivDocument.IVProperties.ProductOrder.DateOfProcedure = Formatting.ToNullableDateTime(dcDateOfProcedure.Text);
            ivDocument.IVProperties.ProductOrder.NumberOfUnits = Formatting.ToNullableInt(tbxNumberOfUnits.Text);
            if (ddlTreatedWithProductPreviously.SelectedItem != null && !String.IsNullOrEmpty(ddlTreatedWithProductPreviously.SelectedValue))
                ivDocument.IVProperties.ProductOrder.TreatedWithProductPreviously = ddlTreatedWithProductPreviously.SelectedValue == "Yes";
            ivDocument.IVProperties.ProductOrder.ProcedureSetting = tbxProcedureSetting.Text;
            if (ddlContactAboutCostSharing.SelectedItem != null && !String.IsNullOrEmpty(ddlContactAboutCostSharing.SelectedValue))
                ivDocument.IVProperties.ProductOrder.ContactAboutCostSharing = ddlContactAboutCostSharing.SelectedValue == "Yes";

            #endregion

            #region Research Info Section
            ivDocument.IVProperties.ResearchInfo.ProductSelection = ddlProductSelection.SelectedValue;
            ivDocument.IVProperties.ResearchInfo.TreatmentStartDate = Formatting.ToNullableDateTime(dcTreatmentStartDate.Text);
            ivDocument.IVProperties.ResearchInfo.Frequency = ddlFrequency.SelectedValue;
            ivDocument.IVProperties.ResearchInfo.NumberOfApplications = ddlNumberOfApplications.SelectedValue;
            ivDocument.IVProperties.ResearchInfo.AppCode_15271 = chkAppCode_15271.Checked;
            ivDocument.IVProperties.ResearchInfo.AppCode_15272 = chkAppCode_15272.Checked;
            ivDocument.IVProperties.ResearchInfo.AppCode_15273 = chkAppCode_15273.Checked;
            ivDocument.IVProperties.ResearchInfo.AppCode_15274 = chkAppCode_15274.Checked;
            ivDocument.IVProperties.ResearchInfo.AppCode_15275 = chkAppCode_15275.Checked;
            ivDocument.IVProperties.ResearchInfo.AppCode_15276 = chkAppCode_15276.Checked;
            ivDocument.IVProperties.ResearchInfo.AppCode_15277 = chkAppCode_15277.Checked;
            ivDocument.IVProperties.ResearchInfo.AppCode_15278 = chkAppCode_15278.Checked;

            if (hdnVendorName.Value == "Osiris" || hdnVendorName.Value == "Organogenesis Benefit Verification Request"
                || hdnVendorName.Value == "MiMedx")
            {
                List<string> selectedResearchWoundIDs = hdnResearchWounds.Value.Split(',').ToList();
                List<int> selectedResearchWounds = new List<int>();
                foreach (RepeaterItem w in rptResearchWoundListDiv.Items)
                {
                    HtmlInputCheckBox chkWound = (HtmlInputCheckBox)w.FindControl("chkResearchWound");
                    if (selectedResearchWoundIDs.Contains(chkWound.Value))
                    {
                        selectedResearchWounds.Add(Formatting.ToNullableInt(chkWound.Value).Value);
                    }
                }

                foreach (RepeaterItem wound in rptResearchWoundInfo.Items)
                {
                    HiddenField hdnWoundDocumentID = (HiddenField)wound.FindControl("hdnResearchWoundDocumentID");
                    HiddenField hdnWoundNumber = (HiddenField)wound.FindControl("hdnResearchWoundNumber");
                    HiddenField hdnWoundType = (HiddenField)wound.FindControl("hdnResearchWoundType");
                    HiddenField hdnWoundLocation = (HiddenField)wound.FindControl("hdnResearchWoundLocation");
                    HiddenField hdnDurationOfWound = (HiddenField)wound.FindControl("hdnDurationOfResearchWound");
                    HiddenField hdnWoundTunnelingList = (HiddenField)wound.FindControl("hdnResearchTunnelingList");
                    HiddenField hdnWoundUnderminingList = (HiddenField)wound.FindControl("hdnResearchUnderminingList");

                    Label lblWoundName = (Label)wound.FindControl("lblResearchWoundName");
                    Label lblResultOfAccident = (Label)wound.FindControl("lblResultOfResearchAccident");
                    Label lblDateOfAccident = (Label)wound.FindControl("lblDateOfResearchAccident");
                    Label lblAccidentType = (Label)wound.FindControl("lblResearchAccidentType");
                    Label lblResponsibleParty = (Label)wound.FindControl("lblResearchResponsibleParty");
                    Label lblLength = (Label)wound.FindControl("lblResearchLength");
                    Label lblWidth = (Label)wound.FindControl("lblResearchWidth");
                    Label lblDepth = (Label)wound.FindControl("lblResearchDepth");
                    Label lblGradeStageThickness = (Label)wound.FindControl("lblResearchGradeStageThickness");
                    Label lblExudateAmount = (Label)wound.FindControl("lblResearchExudateAmount");
                    Label lblTunneling = (Label)wound.FindControl("lblResearchTunneling");
                    Label lblUndermining = (Label)wound.FindControl("lblResearchUndermining");
                    Label lblDebridementPerformed = (Label)wound.FindControl("lblResearchDebridementPerformed");
                    Label lblDebridementType = (Label)wound.FindControl("lblResearchDebridementType");
                    Label lblDebridementDate = (Label)wound.FindControl("lblResearchDebridementDate");
                    Label lblWoundStatus = (Label)wound.FindControl("lblWoundStatus");

                    var woundDocID = Formatting.ToNullableInt(hdnWoundDocumentID.Value);

                    if (selectedResearchWounds.Contains(woundDocID.Value))
                    {
                        SkinSubstituteIVWound skinSubWound = new SkinSubstituteIVWound();

                        skinSubWound.WoundDocumentID = woundDocID;
                        skinSubWound.WoundNumber = hdnWoundNumber.Value;
                        skinSubWound.WoundType = hdnWoundType.Value;
                        skinSubWound.WoundLocation = hdnWoundLocation.Value;
                        skinSubWound.DurationOfWound = Formatting.ToNullableInt(hdnDurationOfWound.Value);

                        if (!String.IsNullOrEmpty(lblResultOfAccident.Text))
                            skinSubWound.ResultOfAccident = lblResultOfAccident.Text == "Yes";
                        else
                            skinSubWound.ResultOfAccident = null;
                        if (skinSubWound.ResultOfAccident.HasValue && skinSubWound.ResultOfAccident.Value)
                        {
                            skinSubWound.DateOfAccident = Formatting.ToNullableDateTime(lblDateOfAccident.Text);
                            skinSubWound.AccidentType = lblAccidentType.Text;
                            skinSubWound.ResponsibleParty = lblResponsibleParty.Text;
                        }
                        skinSubWound.Length = lblLength.Text;
                        skinSubWound.Width = lblWidth.Text;
                        skinSubWound.Depth = lblDepth.Text;
                        skinSubWound.GradeStageThickness = lblGradeStageThickness.Text;
                        skinSubWound.ExudateAmount = lblExudateAmount.Text;
                        skinSubWound.Tunneling = lblTunneling.Text;
                        skinSubWound.Undermining = lblUndermining.Text;
                        skinSubWound.DebridementPerformed = lblDebridementPerformed.Text;
                        skinSubWound.DebridementType = lblDebridementType.Text;
                        skinSubWound.DebridementDate = Formatting.ToNullableDateTime(lblDebridementDate.Text);
                        skinSubWound.WoundStatus = lblWoundStatus.Text;

                        var tunnelingLocations = hdnWoundTunnelingList.Value.FromJSON<List<TunnelingLocation>>();
                        var underminingLocations = hdnWoundUnderminingList.Value.FromJSON<List<UnderminingLocation>>();

                        if (tunnelingLocations.Count > 0)
                        {
                            foreach (var tunnelLocation in tunnelingLocations)
                            {
                                TunnelingLocation tLocation = new TunnelingLocation();
                                tLocation.Position = tunnelLocation.Position.HasValue ? Convert.ToInt32(tunnelLocation.Position) : (int?)null;
                                tLocation.Distance = tunnelLocation.Distance.HasValue ? Convert.ToInt32(tunnelLocation.Distance) : (int?)null;
                                skinSubWound.TunnelingLocations.Add(tLocation);
                            }
                        }

                        if (underminingLocations.Count > 0)
                        {
                            foreach (var underminingLocation in underminingLocations)
                            {
                                UnderminingLocation uLocation = new UnderminingLocation();
                                uLocation.StartingPosition = underminingLocation.StartingPosition.HasValue ? Convert.ToInt32(underminingLocation.StartingPosition) : (int?)null;
                                uLocation.EndingPosition = underminingLocation.EndingPosition.HasValue ? Convert.ToInt32(underminingLocation.EndingPosition) : (int?)null;
                                uLocation.Distance = underminingLocation.Distance.HasValue ? Convert.ToSingle(underminingLocation.Distance) : (float?)null;
                                skinSubWound.UnderminingLocations.Add(uLocation);
                            }
                        }

                        ivDocument.IVProperties.Wounds.Add(skinSubWound);
                    }
                }

                if (NetHealth.WoundExpert.Business.ICD9.ICD9Enabled(visit.VisitDate.Value))
                {
                    ivDocument.IVProperties.ICD9Codes.Clear();

                    List<int> selectedCheckboxes = new List<int>();
                    var checkboxes = GetFormElements("chkICD9ResearchCode");
                    foreach (var id in checkboxes.Keys)
                    {
                        selectedCheckboxes.Add(Int32.Parse(id.Substring(11, id.Length - 11)));
                    }

                    Dictionary<string, string> ICD9CodeKeys = GetFormElements("hdnICD9ResearchCode");
                    Dictionary<string, string> ICD9DescriptionKeys = GetFormElements("hdnICD9ResearchDescription");

                    for (int i = 0; i < selectedCheckboxes.Count; i++)
                    {
                        NetHealth.WoundExpert.Documents.ICD9 ICD9Code = new NetHealth.WoundExpert.Documents.ICD9();
                        string codeKey = "hdnICD9ResearchCode" + selectedCheckboxes[i];
                        string descriptionKey = "hdnICD9ResearchDescription" + selectedCheckboxes[i];

                        ICD9Code.ICD9Code = ICD9CodeKeys[codeKey];
                        ICD9Code.Description = ICD9DescriptionKeys[descriptionKey];

                        ivDocument.IVProperties.ICD9Codes.Add(ICD9Code);
                    }
                }
                if (visit.VisitDate.Value >= NetHealth.WoundExpert.Business.ICD10.ICDCodeSwitchDate)
                {
                    ivDocument.IVProperties.ICD10Codes.Clear();

                    List<int> selectedCheckboxes = new List<int>();
                    var checkboxes = GetFormElements("chkICD10ResearchCode");

                    foreach (var id in checkboxes.Keys)
                    {
                        selectedCheckboxes.Add(Int32.Parse(id.Substring(20, id.Length - 20)));
                    }

                    Dictionary<string, string> ICD10CodeKeys = GetFormElements("hdnICD10ResearchCode");
                    Dictionary<string, string> ICD10DescriptionKeys = GetFormElements("hdnICD10ResearchDescription");

                    if (selectedCheckboxes.Count > 0)
                    {
                        for (int i = 0; i < selectedCheckboxes.Count; i++)
                        {
                            NetHealth.WoundExpert.Documents.ICD10 ICD10Code = new NetHealth.WoundExpert.Documents.ICD10();
                            string codeKey = "hdnICD10ResearchCode" + selectedCheckboxes[i];
                            string descriptionKey = "hdnICD10ResearchDescription" + selectedCheckboxes[i];

                            ICD10Code.ICD10Code = ICD10CodeKeys[codeKey];
                            ICD10Code.Description = ICD10DescriptionKeys[descriptionKey];

                            ivDocument.IVProperties.ICD10Codes.Add(ICD10Code);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < ICD10CodeKeys.Count; i++)
                        {
                            NetHealth.WoundExpert.Documents.ICD10 ICD10Code = new NetHealth.WoundExpert.Documents.ICD10();
                            string codeKey = "hdnICD10ResearchCode" + i;
                            string descriptionKey = "hdnICD10ResearchDescription" + i;

                            ICD10Code.ICD10Code = ICD10CodeKeys[codeKey];
                            ICD10Code.Description = ICD10DescriptionKeys[descriptionKey];

                            ivDocument.IVProperties.ICD10Codes.Add(ICD10Code);
                        }
                    }
                }
            }

            #endregion

            #region "Procedure Info Section"

            if (hdnProcedureDates.Value.HasValue())
            {
                var procedureDates = hdnProcedureDates.Value.FromJSON<List<DateTime>>();
                foreach (var date in procedureDates)
                {
                    ivDocument.IVProperties.ProcedureInfo.ProcedureDates.Add(date);
                }
            }

            ivDocument.IVProperties.ProcedureInfo.AnticipatedApplicationDate = Formatting.ToNullableDateTime(dcAnticipatedApplicationDate.Text);
            ivDocument.IVProperties.ProcedureInfo.WorkRelated = ddlWorkRelated.SelectedValue == "Yes";
            ivDocument.IVProperties.ProcedureInfo.ProcedureSetting = ddlProcedureSettingWound.SelectedValue;
            ivDocument.IVProperties.ProcedureInfo.ProcedureSettingOther = txtProcedureSettingWoundOther.Text;
            ivDocument.IVProperties.ProcedureInfo.WorkerCompensationName = txtWorkerCompensationName.Text;
            ivDocument.IVProperties.ProcedureInfo.WorkerCompensationPhone.Number = $"{tbxWorkerCompensationPhone1.Text}{tbxWorkerCompensationPhone2.Text}{tbxWorkerCompensationPhone3.Text}";
            ivDocument.IVProperties.ProcedureInfo.PrimaryCarePhysicianName = TbxPrimaryCarePhysicianName.Text;
            ivDocument.IVProperties.ProcedureInfo.PrimaryCarePhysicianPhone.Number = $"{tbxPrimaryCarePhysicianPhone1.Text}{tbxPrimaryCarePhysicianPhone2.Text}{tbxPrimaryCarePhysicianPhone3.Text}";

            #endregion

            #region "Lab Results"
            ivDocument.IVProperties.LabResults.HbA1C = txtHbA1C.Text;
            ivDocument.IVProperties.LabResults.HbA1CDate = Formatting.ToNullableDateTime(dcHbA1CDate.Text);
            ivDocument.IVProperties.LabResults.ABI = txtABI.Text;
            ivDocument.IVProperties.LabResults.ABIDate = Formatting.ToNullableDateTime(dcABIDate.Text);
            ivDocument.IVProperties.LabResults.Albumin = txtAlbumin.Text;
            ivDocument.IVProperties.LabResults.AlbuminDate = Formatting.ToNullableDateTime(dcAlbuminDate.Text);
            ivDocument.IVProperties.LabResults.SerumCreatinine = txtSerumCreatine.Text;
            ivDocument.IVProperties.LabResults.SerumCreatinineDate = Formatting.ToNullableDateTime(dcSerumCreatineDate.Text);
            #endregion

            #region "Product Info Section"
            ivDocument.IVProperties.ProductInfo.PriorAuthorization = chkPriorAuthorization.Checked;
            ivDocument.IVProperties.ProductInfo.ProductSelected = rblProductAuthorizationProductSelection.SelectedValue;
            ivDocument.IVProperties.ProductInfo.EstimatedNumberOfApplications = txtEstimatedNumberOfApplications.Text;
            ivDocument.IVProperties.ProductInfo.PotentialCostSharing = chkPotentialCostSharing.Checked;
            ivDocument.IVProperties.ProductInfo.EpiFix = chkEpiFix.Checked;
            ivDocument.IVProperties.ProductInfo.EpiCord = chkEpiCord.Checked;
            ivDocument.IVProperties.ProductInfo.AmnioFix = chkAmnioFix.Checked;
            ivDocument.IVProperties.ProductInfo.EpiEffect = chkEpiEffect.Checked;
            ivDocument.IVProperties.ProductInfo.Celera = chkCelera.Checked;
            ivDocument.IVProperties.ProductInfo.TheraSkin = chkTheraSkin.Checked;
            ivDocument.IVProperties.ProductInfo.Matrion = chkMatrion.Checked;
            ivDocument.IVProperties.ProductInfo.Dermacell = chkDermacell.Checked;
            ivDocument.IVProperties.ProductInfo.ArtacentAc = chkArtacentAc.Checked;
            ivDocument.IVProperties.ProductInfo.Biovance = chkBiovance.Checked;
            ivDocument.IVProperties.ProductInfo.Helicoll = chkHelicoll.Checked;
            ivDocument.IVProperties.ProductInfo.MlgComplete = chkMlgComplete.Checked;

            ivDocument.IVProperties.ProductInfo.GrafixPlPrime = chkGrafixPlPrime.Checked;
            ivDocument.IVProperties.ProductInfo.GrafixPrime = chkGrafixPrime.Checked;
            ivDocument.IVProperties.ProductInfo.GrafixCore = chkGrafixCore.Checked;
            ivDocument.IVProperties.ProductInfo.OasisWoundMatrix = chkOasisWound.Checked;
            ivDocument.IVProperties.ProductInfo.OasisBurnMatrix = chkOasisBurn.Checked;
            ivDocument.IVProperties.ProductInfo.OasisUltraLayerMatrix = chkOasisUltra.Checked;
            ivDocument.IVProperties.ProductInfo.GrafixPlus = chkGrafixPlus.Checked;
            ivDocument.IVProperties.ProductInfo.TrunkArmsLegs = chkTrunkArmsLegs.Checked;
            ivDocument.IVProperties.ProductInfo.FaceHandsFeet = chkFaceHandsFeet.Checked;

            ivDocument.IVProperties.ProductInfo.GrafixPlPrimeCptCodes = chkGrafixPlPrime.Checked ? GetSelectedCptCodesForProduct(divGrafixPlPrimeGroup.Controls) : null;
            ivDocument.IVProperties.ProductInfo.GrafixPrimeCptCodes = chkGrafixPrime.Checked ? GetSelectedCptCodesForProduct(divGrafixPrimeGroup.Controls) : null;
            ivDocument.IVProperties.ProductInfo.GrafixCoreCptCodes = chkGrafixCore.Checked ? GetSelectedCptCodesForProduct(divGrafixCoreGroup.Controls) : null;
            ivDocument.IVProperties.ProductInfo.OasisWoundCptCodes = chkOasisWound.Checked ? GetSelectedCptCodesForProduct(divOasisWoundGroup.Controls) : null;
            ivDocument.IVProperties.ProductInfo.OasisBurnCptCodes = chkOasisBurn.Checked ? GetSelectedCptCodesForProduct(divOasisBurnGroup.Controls) : null;
            ivDocument.IVProperties.ProductInfo.OasisUltraCptCodes = chkOasisUltra.Checked ? GetSelectedCptCodesForProduct(divOasisUltraGroup.Controls) : null;
            ivDocument.IVProperties.ProductInfo.GrafixPlusCptCodes = chkGrafixPlus.Checked ? GetSelectedCptCodesForProduct(divGrafixPlusGroup.Controls) : null;
            ivDocument.IVProperties.ProductInfo.TrunkArmsLegsCptCodes = chkTrunkArmsLegs.Checked ? GetSelectedCptCodesForProduct(divTrunkArmsLegsGroup.Controls) : null;
            ivDocument.IVProperties.ProductInfo.FaceHandsFeetCptCodes = chkFaceHandsFeet.Checked ? GetSelectedCptCodesForProduct(divFaceHandsFeetGroup.Controls) : null;

            #endregion

            ivDocument.IVProperties.Acknowledgement = chkAcknowledgement.Checked;


            ivDocument.IVProperties.MissingRequiredFields = hdnReqFieldsListIV.Value;
            ivDocument.IVProperties.MissingRecommendedFields = hdnRecFieldsListIV.Value;
            ivDocument.isDraft = !chkSendPreliminaryOrder_SkinSubstitute.Checked;

            IVMissingRequiredFields = hdnReqFieldsListIV.Value;
            IVMissingRecommendedFields = hdnRecFieldsListIV.Value;

            return ivDocument;
        }
        else
            return null;
    }

    private string GetSelectedCptCodesForProduct(ControlCollection controls)
    {
        StringBuilder cptCodesList = new StringBuilder();
        foreach (var control in controls)
        {
            if (control is CheckBox && ((CheckBox)control).Checked)
            {
                var chkControl = (CheckBox)control;
                cptCodesList.Append(chkControl.Attributes["data-cpt-code"] + ", ");
            }
        }
        return cptCodesList.ToString().Trim().TrimEnd(',');
    }

    public void AddSignatureRequiredConnectionsSupportingDocuments(SkinSubstituteIVDocument document)
    {
        if (!document.IVProperties.RequiredFieldsMissing && !document.isDraft)
        {
            SignatureRequiredConnectionsSupportingDocuments.ForEach(sd => sd.BaseDocumentID = document.DocumentID);
            _supportingDocumentation.AddConnectionsSupportingDocumentsSignatureRequired(SignatureRequiredConnectionsSupportingDocuments);
        }
    }

    public static SkinSubstituteIVDocumentHelper SaveIVFormHelperForPhysicianOrders(Dictionary<string, string> skinSubFormElements, string ivDocumentType, List<SkinSubstituteIVWound> wounds, List<NetHealth.WoundExpert.Documents.ICD9> icd9s, List<NetHealth.WoundExpert.Documents.ICD10> icd10s)
    {
        if (skinSubFormElements.ContainsKey("chkEligibility"))
        {
            SkinSubstituteIVDocumentHelper IVProperties = new SkinSubstituteIVDocumentHelper();
            SkinSubstituteIVMasterEditorProperties ivProperties = new SkinSubstituteIVMasterEditorProperties(ivDocumentType);

            #region Build IV Document Helper

            IVProperties.VendorName = skinSubFormElements["hdnVendorName"];
            IVProperties.ProductName = skinSubFormElements["hdnProductName"];
            IVProperties.RequiredFieldsMissing = skinSubFormElements["hdnReqFieldsListIV"].HasValue();

            #region Patient Info Section

            if (ivProperties.PatientInformation.Name.Enabled && skinSubFormElements.ContainsKey("tbxPatientName"))
                IVProperties.PatientInfo.Name = skinSubFormElements["tbxPatientName"];
            if (ivProperties.PatientInformation.SSN.Enabled && skinSubFormElements.ContainsKey("tbxPatientSSN"))
                IVProperties.PatientInfo.SSN = skinSubFormElements["tbxPatientSSN"].Replace("-", "");
            if (ivProperties.PatientInformation.DOB.Enabled && skinSubFormElements.ContainsKey("dcPatientDOB"))
                IVProperties.PatientInfo.DOB = Formatting.ToNullableDateTime(skinSubFormElements["dcPatientDOB"]);
            if (ivProperties.PatientInformation.Sex.Enabled && skinSubFormElements.ContainsKey("ddlPatientSex"))
                IVProperties.PatientInfo.Sex = skinSubFormElements["ddlPatientSex"];
            if (ivProperties.PatientInformation.Phone.Enabled && skinSubFormElements.ContainsKey("tbxPatientPhone1") && skinSubFormElements.ContainsKey("tbxPatientPhone2") && skinSubFormElements.ContainsKey("tbxPatientPhone3"))
                IVProperties.PatientInfo.Phone.Number = skinSubFormElements["tbxPatientPhone1"] + skinSubFormElements["tbxPatientPhone2"] + skinSubFormElements["tbxPatientPhone3"];
            if (ivProperties.PatientInformation.Address1.Enabled && skinSubFormElements.ContainsKey("tbxPatientAddress1"))
                IVProperties.PatientInfo.Address.AddressLine1 = skinSubFormElements["tbxPatientAddress1"];
            if (ivProperties.PatientInformation.Address2.Enabled && skinSubFormElements.ContainsKey("tbxPatientAddress2"))
                IVProperties.PatientInfo.Address.AddressLine2 = skinSubFormElements["tbxPatientAddress2"];
            if (ivProperties.PatientInformation.City.Enabled && skinSubFormElements.ContainsKey("tbxPatientCity"))
                IVProperties.PatientInfo.Address.City = skinSubFormElements["tbxPatientCity"];
            if (ivProperties.PatientInformation.State.Enabled && skinSubFormElements.ContainsKey("ddlPatientState"))
                IVProperties.PatientInfo.Address.State = skinSubFormElements["ddlPatientState"];
            if (ivProperties.PatientInformation.Zip.Enabled && skinSubFormElements.ContainsKey("tbxPatientZip"))
            {
                IVProperties.PatientInfo.Address.ZipCode = skinSubFormElements["tbxPatientZip"];
            }
            if (ivProperties.PatientInformation.Zip.Enabled && skinSubFormElements.ContainsKey("tbxPatientZip2"))
            {
                IVProperties.PatientInfo.Address.ZipCode4 = skinSubFormElements["tbxPatientZip2"];
            }
            if (ivProperties.PatientInformation.EmergencyContact.Enabled && skinSubFormElements.ContainsKey("tbxEmergencyContact"))
                IVProperties.PatientInfo.EmergencyContact = skinSubFormElements["tbxEmergencyContact"];
            if (ivProperties.PatientInformation.EmergencyContactPhone.Enabled && skinSubFormElements.ContainsKey("tbxEmergencyContactPhone1") && skinSubFormElements.ContainsKey("tbxEmergencyContactPhone2") && skinSubFormElements.ContainsKey("tbxEmergencyContactPhone3"))
                IVProperties.PatientInfo.EmergencyContactPhone.Number = skinSubFormElements["tbxEmergencyContactPhone1"] + skinSubFormElements["tbxEmergencyContactPhone2"] + skinSubFormElements["tbxEmergencyContactPhone3"];
            if (ivProperties.PatientInformation.PowerOfAttorney.Enabled && skinSubFormElements.ContainsKey("chkPowerOfAttorney"))
                IVProperties.PatientInfo.PowerOfAttorney = skinSubFormElements.ContainsKey("chkPowerOfAttorney");
            if (IVProperties.PatientInfo.PowerOfAttorney.HasValue && IVProperties.PatientInfo.PowerOfAttorney.Value)
            {
                if (ivProperties.PatientInformation.PowerOfAttorneyName.Enabled && skinSubFormElements.ContainsKey("tbxPowerOfAttorneyName"))
                    IVProperties.PatientInfo.PowerOfAttorneyName = skinSubFormElements["tbxPowerOfAttorneyName"];
                if (ivProperties.PatientInformation.PowerOfAttorneyPhone.Enabled && skinSubFormElements.ContainsKey("tbxPowerOfAttorneyPhone1") && skinSubFormElements.ContainsKey("tbxPowerOfAttorneyPhone2") && skinSubFormElements.ContainsKey("tbxPowerOfAttorneyPhone3"))
                    IVProperties.PatientInfo.PowerOfAttorneyPhone.Number = skinSubFormElements["tbxPowerOfAttorneyPhone1"] + skinSubFormElements["tbxPowerOfAttorneyPhone2"] + skinSubFormElements["tbxPowerOfAttorneyPhone3"];
            }
            if (ivProperties.PatientInformation.PatientInNursingHome.Enabled && skinSubFormElements.ContainsKey("ddlPatientInNursingHome") && skinSubFormElements["ddlPatientInNursingHome"].HasValue())
                IVProperties.PatientInfo.PatientInNursingHome = skinSubFormElements["ddlPatientInNursingHome"] == "Yes";
            if (ivProperties.PatientInformation.NursingHomePlaceOfService.Enabled && skinSubFormElements.ContainsKey("tbxNursingHomePlaceOfService") && IVProperties.PatientInfo.PatientInNursingHome.HasValue && IVProperties.PatientInfo.PatientInNursingHome.Value)
                IVProperties.PatientInfo.NursingHomePlaceOfService = skinSubFormElements["tbxNursingHomePlaceOfService"];
            if (ivProperties.PatientInformation.InNursingHomeOver100Days.Enabled && skinSubFormElements.ContainsKey("ddlInNursingHomeOver100Days") && skinSubFormElements["ddlInNursingHomeOver100Days"].HasValue())
                IVProperties.PatientInfo.InNursingHomeOver100Days = skinSubFormElements["ddlInNursingHomeOver100Days"] == "Yes";
            if (ivProperties.PatientInformation.PatientInSurgicalGlobalPeriod.Enabled && skinSubFormElements.ContainsKey("ddlPatientInSurgicalGlobalPeriod") && skinSubFormElements["ddlPatientInNursingHome"].HasValue())
                IVProperties.PatientInfo.PatientInSurgicalGlobalPeriod = skinSubFormElements["ddlPatientInSurgicalGlobalPeriod"] == "Yes";
            if (ivProperties.PatientInformation.PatientHeight.Enabled && skinSubFormElements.ContainsKey("tbxPatientHeight"))
                IVProperties.PatientInfo.PatientHeight = skinSubFormElements["tbxPatientHeight"];
            if (ivProperties.PatientInformation.PatientWeight.Enabled && skinSubFormElements.ContainsKey("tbxPatientWeight"))
                IVProperties.PatientInfo.PatientWeight = skinSubFormElements["tbxPatientWeight"];
            if (ivProperties.PatientInformation.PatientBP.Enabled && skinSubFormElements.ContainsKey("tbxPatientBP"))
                IVProperties.PatientInfo.PatientBP = skinSubFormElements["tbxPatientBP"];
            if (ivProperties.PatientInformation.PatientPulse.Enabled && skinSubFormElements.ContainsKey("tbxPatientPulse"))
                IVProperties.PatientInfo.PatientPulse = skinSubFormElements["tbxPatientPulse"];
            if (ivProperties.PatientInformation.Caregiver.Enabled && skinSubFormElements.ContainsKey("tbxCaregiver"))
                IVProperties.PatientInfo.Caregiver = skinSubFormElements["tbxCaregiver"];
            if (ivProperties.PatientInformation.CaregiverPhone.Enabled && skinSubFormElements.ContainsKey("tbxCaregiverPhone1") && skinSubFormElements.ContainsKey("tbxCaregiverPhone2") && skinSubFormElements.ContainsKey("tbxCaregiverPhone3"))
                IVProperties.PatientInfo.CaregiverPhone.Number = skinSubFormElements["tbxCaregiverPhone1"] + skinSubFormElements["tbxCaregiverPhone2"] + skinSubFormElements["tbxCaregiverPhone3"];
            #endregion

            #region Insurance Info Section

            if (ivProperties.InsuranceInformation.Primary.Name.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceName"))
                IVProperties.PrimaryInsurance.Name = skinSubFormElements["tbxPInsuranceName"];
            if (ivProperties.InsuranceInformation.Primary.Type.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceType"))
                IVProperties.PrimaryInsurance.Type = skinSubFormElements["tbxPInsuranceType"];
            if (ivProperties.InsuranceInformation.Primary.Address1.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceAddress1"))
                IVProperties.PrimaryInsurance.Address.AddressLine1 = skinSubFormElements["tbxPInsuranceAddress1"];
            if (ivProperties.InsuranceInformation.Primary.Address2.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceAddress2"))
                IVProperties.PrimaryInsurance.Address.AddressLine2 = skinSubFormElements["tbxPInsuranceAddress2"];
            if (ivProperties.InsuranceInformation.Primary.City.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceCity"))
                IVProperties.PrimaryInsurance.Address.City = skinSubFormElements["tbxPInsuranceCity"];
            if (ivProperties.InsuranceInformation.Primary.State.Enabled && skinSubFormElements.ContainsKey("ddlPInsuranceState"))
                IVProperties.PrimaryInsurance.Address.State = skinSubFormElements["ddlPInsuranceState"];
            if (ivProperties.InsuranceInformation.Primary.Zip.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceZip"))
            {
                IVProperties.PrimaryInsurance.Address.ZipCode = skinSubFormElements["tbxPInsuranceZip"];
            }
            if (ivProperties.InsuranceInformation.Primary.Zip.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceZip2"))
            {
                IVProperties.PrimaryInsurance.Address.ZipCode4 = skinSubFormElements["tbxPInsuranceZip2"];
            }

            if (ivProperties.InsuranceInformation.Primary.Phone.Enabled && skinSubFormElements.ContainsKey("tbxPInsurancePhone1") && skinSubFormElements.ContainsKey("tbxPInsurancePhone2") && skinSubFormElements.ContainsKey("tbxPInsurancePhone3"))
                IVProperties.PrimaryInsurance.Phone.Number = skinSubFormElements["tbxPInsurancePhone1"] + skinSubFormElements["tbxPInsurancePhone2"] + skinSubFormElements["tbxPInsurancePhone3"];
            if (ivProperties.InsuranceInformation.Primary.PreferredProvider.Enabled && skinSubFormElements.ContainsKey("ddlPInsurancePreferredProvider") && skinSubFormElements["ddlPInsurancePreferredProvider"].HasValue())
                IVProperties.PrimaryInsurance.PreferredProvider = skinSubFormElements["ddlPInsurancePreferredProvider"] == "Yes";
            if (ivProperties.InsuranceInformation.Primary.PolicyNumber.Enabled && skinSubFormElements.ContainsKey("tbxPInsurancePolicyNumber"))
                IVProperties.PrimaryInsurance.PolicyNumber = skinSubFormElements["tbxPInsurancePolicyNumber"];
            if (ivProperties.InsuranceInformation.Primary.NameOfPolicyHolder.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceNameOfPolicyHolder"))
                IVProperties.PrimaryInsurance.NameOfPolicyHolder = skinSubFormElements["tbxPInsuranceNameOfPolicyHolder"];
            if (ivProperties.InsuranceInformation.Primary.PolicyHolderDOB.Enabled && skinSubFormElements.ContainsKey("dcPInsurancePolicyHolderDOB"))
                IVProperties.PrimaryInsurance.PolicyHolderDOB = Formatting.ToNullableDateTime(skinSubFormElements["dcPInsurancePolicyHolderDOB"]);
            if (ivProperties.InsuranceInformation.Primary.RelationToPatient.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceRelationToPatient"))
                IVProperties.PrimaryInsurance.RelationToPatient = skinSubFormElements["tbxPInsuranceRelationToPatient"];
            if (ivProperties.InsuranceInformation.Primary.GroupName.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceGroupName"))
                IVProperties.PrimaryInsurance.GroupName = skinSubFormElements["tbxPInsuranceGroupName"];
            if (ivProperties.InsuranceInformation.Primary.GroupNumber.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceGroupNumber"))
                IVProperties.PrimaryInsurance.GroupNumber = skinSubFormElements["tbxPInsuranceGroupNumber"];
            if (ivProperties.InsuranceInformation.Primary.ParticipatingStatus.Enabled && skinSubFormElements.ContainsKey("ddlPInsuranceParticipatingStatus"))
                IVProperties.PrimaryInsurance.ParticipatingStatus = skinSubFormElements["ddlPInsuranceParticipatingStatus"];
            if (ivProperties.InsuranceInformation.Primary.PatientEmployer.Enabled && skinSubFormElements.ContainsKey("tbxPInsurancePatientEmployer"))
                IVProperties.PrimaryInsurance.PatientEmployer = skinSubFormElements["tbxPInsurancePatientEmployer"];
            if (ivProperties.InsuranceInformation.Primary.PrimaryInsuranceMedicaid.Enabled && skinSubFormElements.ContainsKey("ddlPInsurancePrimaryInsuranceMedicaid") && skinSubFormElements["ddlPInsurancePrimaryInsuranceMedicaid"].HasValue())
                IVProperties.PrimaryInsurance.PrimaryInsuranceMedicaid = skinSubFormElements["ddlPInsurancePrimaryInsuranceMedicaid"] == "Yes";
            if (ivProperties.InsuranceInformation.Primary.MedicaidProviderNumber.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceMedicaidProviderNumber") && IVProperties.PrimaryInsurance.PrimaryInsuranceMedicaid.HasValue && IVProperties.PrimaryInsurance.PrimaryInsuranceMedicaid.Value)
                IVProperties.PrimaryInsurance.MedicaidProviderNumber = skinSubFormElements["tbxPInsuranceMedicaidProviderNumber"];
            if (ivProperties.InsuranceInformation.Primary.InsuranceID.Enabled && skinSubFormElements.ContainsKey("tbxPInsuranceID"))
                IVProperties.PrimaryInsurance.InsuranceID = skinSubFormElements["tbxPInsuranceID"];
            if (ivProperties.InsuranceInformation.Primary.SubscriberDOB.Enabled && skinSubFormElements.ContainsKey("dcPSubscriberDOB"))
                IVProperties.PrimaryInsurance.SubscriberDOB = Formatting.ToNullableDateTime(skinSubFormElements["dcPSubscriberDOB"]);
            if (ivProperties.InsuranceInformation.Primary.SubscriberName.Enabled && skinSubFormElements.ContainsKey("tbxPSubscriberName"))
                IVProperties.PrimaryInsurance.SubscriberName = skinSubFormElements["tbxPSubscriberName"];

            if (ivProperties.InsuranceInformation.Secondary.Name.Enabled && skinSubFormElements.ContainsKey("tbxSInsuranceName"))
                IVProperties.SecondaryInsurance.Name = skinSubFormElements["tbxSInsuranceName"];
            if (ivProperties.InsuranceInformation.Secondary.Type.Enabled && skinSubFormElements.ContainsKey("tbxSInsuranceType"))
                IVProperties.SecondaryInsurance.Type = skinSubFormElements["tbxSInsuranceType"];
            if (ivProperties.InsuranceInformation.Secondary.Address1.Enabled && skinSubFormElements.ContainsKey("tbxSInsuranceAddress1"))
                IVProperties.SecondaryInsurance.Address.AddressLine1 = skinSubFormElements["tbxSInsuranceAddress1"];
            if (ivProperties.InsuranceInformation.Secondary.Address2.Enabled && skinSubFormElements.ContainsKey("tbxSInsuranceAddress2"))
                IVProperties.SecondaryInsurance.Address.AddressLine2 = skinSubFormElements["tbxSInsuranceAddress2"];
            if (ivProperties.InsuranceInformation.Secondary.City.Enabled && skinSubFormElements.ContainsKey("tbxSInsuranceCity"))
                IVProperties.SecondaryInsurance.Address.City = skinSubFormElements["tbxSInsuranceCity"];
            if (ivProperties.InsuranceInformation.Secondary.State.Enabled && skinSubFormElements.ContainsKey("ddlSInsuranceState"))
                IVProperties.SecondaryInsurance.Address.State = skinSubFormElements["ddlSInsuranceState"];
            if (ivProperties.InsuranceInformation.Secondary.Zip.Enabled && skinSubFormElements.ContainsKey("tbxSInsuranceZip"))
            {
                IVProperties.SecondaryInsurance.Address.ZipCode = skinSubFormElements["tbxSInsuranceZip"];
            }
            if (ivProperties.InsuranceInformation.Secondary.Zip.Enabled && skinSubFormElements.ContainsKey("tbxSInsuranceZip2"))
            {
                IVProperties.SecondaryInsurance.Address.ZipCode4 = skinSubFormElements["tbxSInsuranceZip2"];
            }

            if (ivProperties.InsuranceInformation.Secondary.Phone.Enabled && skinSubFormElements.ContainsKey("tbxSInsurancePhone1") && skinSubFormElements.ContainsKey("tbxSInsurancePhone2") && skinSubFormElements.ContainsKey("tbxSInsurancePhone3"))
                IVProperties.SecondaryInsurance.Phone.Number = skinSubFormElements["tbxSInsurancePhone1"] + skinSubFormElements["tbxSInsurancePhone2"] + skinSubFormElements["tbxSInsurancePhone3"];
            if (ivProperties.InsuranceInformation.Secondary.PreferredProvider.Enabled && skinSubFormElements.ContainsKey("ddlSInsurancePreferredProvider") && skinSubFormElements["ddlSInsurancePreferredProvider"].HasValue())
                IVProperties.SecondaryInsurance.PreferredProvider = skinSubFormElements["ddlSInsurancePreferredProvider"] == "Yes";
            if (ivProperties.InsuranceInformation.Secondary.PolicyNumber.Enabled && skinSubFormElements.ContainsKey("tbxSInsurancePolicyNumber"))
                IVProperties.SecondaryInsurance.PolicyNumber = skinSubFormElements["tbxSInsurancePolicyNumber"];
            if (ivProperties.InsuranceInformation.Secondary.NameOfPolicyHolder.Enabled && skinSubFormElements.ContainsKey("tbxSInsuranceNameOfPolicyHolder"))
                IVProperties.SecondaryInsurance.NameOfPolicyHolder = skinSubFormElements["tbxSInsuranceNameOfPolicyHolder"];
            if (ivProperties.InsuranceInformation.Secondary.PolicyHolderDOB.Enabled && skinSubFormElements.ContainsKey("dcSInsurancePolicyHolderDOB"))
                IVProperties.SecondaryInsurance.PolicyHolderDOB = Formatting.ToNullableDateTime(skinSubFormElements["dcSInsurancePolicyHolderDOB"]);
            if (ivProperties.InsuranceInformation.Secondary.RelationToPatient.Enabled && skinSubFormElements.ContainsKey("tbxSInsuranceRelationToPatient"))
                IVProperties.SecondaryInsurance.RelationToPatient = skinSubFormElements["tbxSInsuranceRelationToPatient"];
            if (ivProperties.InsuranceInformation.Secondary.GroupName.Enabled && skinSubFormElements.ContainsKey("tbxSInsuranceGroupName"))
                IVProperties.SecondaryInsurance.GroupName = skinSubFormElements["tbxSInsuranceGroupName"];
            if (ivProperties.InsuranceInformation.Secondary.GroupNumber.Enabled && skinSubFormElements.ContainsKey("tbxSInsuranceGroupNumber"))
                IVProperties.SecondaryInsurance.GroupNumber = skinSubFormElements["tbxSInsuranceGroupNumber"];
            if (ivProperties.InsuranceInformation.Secondary.ParticipatingStatus.Enabled && skinSubFormElements.ContainsKey("ddlSInsuranceParticipatingStatus"))
                IVProperties.SecondaryInsurance.ParticipatingStatus = skinSubFormElements["ddlSInsuranceParticipatingStatus"];
            if (ivProperties.InsuranceInformation.Secondary.PatientEmployer.Enabled && skinSubFormElements.ContainsKey("tbxSInsurancePatientEmployer"))
                IVProperties.SecondaryInsurance.PatientEmployer = skinSubFormElements["tbxSInsurancePatientEmployer"];           
            if (ivProperties.InsuranceInformation.Secondary.InsuranceID.Enabled && skinSubFormElements.ContainsKey("tbxSInsuranceID"))
                IVProperties.SecondaryInsurance.InsuranceID = skinSubFormElements["tbxSInsuranceID"];
            if (ivProperties.InsuranceInformation.Secondary.SubscriberDOB.Enabled && skinSubFormElements.ContainsKey("dcSSubscriberDOB"))
                IVProperties.SecondaryInsurance.SubscriberDOB = Formatting.ToNullableDateTime(skinSubFormElements["dcSSubscriberDOB"]);
            if (ivProperties.InsuranceInformation.Secondary.SubscriberName.Enabled && skinSubFormElements.ContainsKey("tbxSSubscriberName"))
                IVProperties.SecondaryInsurance.SubscriberName = skinSubFormElements["tbxSSubscriberName"];

            //tertiary insurance
            if (ivProperties.InsuranceInformation.Tertiary.Name.Enabled && skinSubFormElements.ContainsKey("tbxTInsuranceName"))
                IVProperties.TertiaryInsurance.Name = skinSubFormElements["tbxTInsuranceName"];
            if (ivProperties.InsuranceInformation.Tertiary.Type.Enabled && skinSubFormElements.ContainsKey("tbxTInsuranceType"))
                IVProperties.TertiaryInsurance.Type = skinSubFormElements["tbxTInsuranceType"];
            if (ivProperties.InsuranceInformation.Tertiary.Address1.Enabled && skinSubFormElements.ContainsKey("tbxTInsuranceAddress1"))
                IVProperties.TertiaryInsurance.Address.AddressLine1 = skinSubFormElements["tbxTInsuranceAddress1"];
            if (ivProperties.InsuranceInformation.Tertiary.Address2.Enabled && skinSubFormElements.ContainsKey("tbxTInsuranceAddress2"))
                IVProperties.TertiaryInsurance.Address.AddressLine2 = skinSubFormElements["tbxTInsuranceAddress2"];
            if (ivProperties.InsuranceInformation.Tertiary.City.Enabled && skinSubFormElements.ContainsKey("tbxTInsuranceCity"))
                IVProperties.TertiaryInsurance.Address.City = skinSubFormElements["tbxTInsuranceCity"];
            if (ivProperties.InsuranceInformation.Tertiary.State.Enabled && skinSubFormElements.ContainsKey("ddlTInsuranceState"))
                IVProperties.TertiaryInsurance.Address.State = skinSubFormElements["ddlTInsuranceState"];
            if (ivProperties.InsuranceInformation.Tertiary.Zip.Enabled && skinSubFormElements.ContainsKey("tbxTInsuranceZip"))
            {
                IVProperties.TertiaryInsurance.Address.ZipCode = skinSubFormElements["tbxTInsuranceZip"];
            }
            if (ivProperties.InsuranceInformation.Tertiary.Zip.Enabled && skinSubFormElements.ContainsKey("tbxTInsuranceZip2"))
            {
                IVProperties.TertiaryInsurance.Address.ZipCode4 = skinSubFormElements["tbxTInsuranceZip2"];
            }

            if (ivProperties.InsuranceInformation.Tertiary.Phone.Enabled && skinSubFormElements.ContainsKey("tbxTInsurancePhone1") && skinSubFormElements.ContainsKey("tbxTInsurancePhone2") && skinSubFormElements.ContainsKey("tbxTInsurancePhone3"))
                IVProperties.TertiaryInsurance.Phone.Number = skinSubFormElements["tbxTInsurancePhone1"] + skinSubFormElements["tbxTInsurancePhone2"] + skinSubFormElements["tbxTInsurancePhone3"];
            if (ivProperties.InsuranceInformation.Tertiary.PreferredProvider.Enabled && skinSubFormElements.ContainsKey("ddlTInsurancePreferredProvider") && skinSubFormElements["ddlTInsurancePreferredProvider"].HasValue())
                IVProperties.TertiaryInsurance.PreferredProvider = skinSubFormElements["ddlTInsurancePreferredProvider"] == "Yes";
            if (ivProperties.InsuranceInformation.Tertiary.PolicyNumber.Enabled && skinSubFormElements.ContainsKey("tbxTInsurancePolicyNumber"))
                IVProperties.TertiaryInsurance.PolicyNumber = skinSubFormElements["tbxTInsurancePolicyNumber"];
            if (ivProperties.InsuranceInformation.Tertiary.NameOfPolicyHolder.Enabled && skinSubFormElements.ContainsKey("tbxTInsuranceNameOfPolicyHolder"))
                IVProperties.TertiaryInsurance.NameOfPolicyHolder = skinSubFormElements["tbxTInsuranceNameOfPolicyHolder"];
            if (ivProperties.InsuranceInformation.Tertiary.PolicyHolderDOB.Enabled && skinSubFormElements.ContainsKey("dcTInsurancePolicyHolderDOB"))
                IVProperties.TertiaryInsurance.PolicyHolderDOB = Formatting.ToNullableDateTime(skinSubFormElements["dcTInsurancePolicyHolderDOB"]);
            if (ivProperties.InsuranceInformation.Tertiary.RelationToPatient.Enabled && skinSubFormElements.ContainsKey("tbxTInsuranceRelationToPatient"))
                IVProperties.TertiaryInsurance.RelationToPatient = skinSubFormElements["tbxTInsuranceRelationToPatient"];
            if (ivProperties.InsuranceInformation.Tertiary.GroupName.Enabled && skinSubFormElements.ContainsKey("tbxTInsuranceGroupName"))
                IVProperties.TertiaryInsurance.GroupName = skinSubFormElements["tbxTInsuranceGroupName"];
            if (ivProperties.InsuranceInformation.Tertiary.GroupNumber.Enabled && skinSubFormElements.ContainsKey("tbxTInsuranceGroupNumber"))
                IVProperties.TertiaryInsurance.GroupNumber = skinSubFormElements["tbxTInsuranceGroupNumber"];
            if (ivProperties.InsuranceInformation.Tertiary.ParticipatingStatus.Enabled && skinSubFormElements.ContainsKey("ddlTInsuranceParticipatingStatus"))
                IVProperties.TertiaryInsurance.ParticipatingStatus = skinSubFormElements["ddlTInsuranceParticipatingStatus"];
            if (ivProperties.InsuranceInformation.Tertiary.PatientEmployer.Enabled && skinSubFormElements.ContainsKey("tbxTInsurancePatientEmployer"))
                IVProperties.TertiaryInsurance.PatientEmployer = skinSubFormElements["tbxTInsurancePatientEmployer"];

            #endregion

            #region Facility Info Section

            if (ivProperties.FacilityInformation.FacilityName.Enabled && skinSubFormElements.ContainsKey("tbxFacilityName"))
                IVProperties.FacilityInfo.FacilityName = skinSubFormElements["tbxFacilityName"];
            if (ivProperties.FacilityInformation.ContactName.Enabled && skinSubFormElements.ContainsKey("tbxContactName"))
                IVProperties.FacilityInfo.ContactName = skinSubFormElements["tbxContactName"];
            if (ivProperties.FacilityInformation.ContactEmail.Enabled && skinSubFormElements.ContainsKey("tbxContactEmail"))
                IVProperties.FacilityInfo.ContactEmail = skinSubFormElements["tbxContactEmail"];
            if (ivProperties.FacilityInformation.FacilityAddress1.Enabled && skinSubFormElements.ContainsKey("tbxFacilityAddress1"))
                IVProperties.FacilityInfo.FacilityAddress.AddressLine1 = skinSubFormElements["tbxFacilityAddress1"];
            if (ivProperties.FacilityInformation.FacilityAddress2.Enabled && skinSubFormElements.ContainsKey("tbxFacilityAddress2"))
                IVProperties.FacilityInfo.FacilityAddress.AddressLine2 = skinSubFormElements["tbxFacilityAddress2"];
            if (ivProperties.FacilityInformation.FacilityCity.Enabled && skinSubFormElements.ContainsKey("tbxFacilityCity"))
                IVProperties.FacilityInfo.FacilityAddress.City = skinSubFormElements["tbxFacilityCity"];
            if (ivProperties.FacilityInformation.FacilityState.Enabled && skinSubFormElements.ContainsKey("ddlFacilityState"))
                IVProperties.FacilityInfo.FacilityAddress.State = skinSubFormElements["ddlFacilityState"];
            if (ivProperties.FacilityInformation.FacilityZip.Enabled && skinSubFormElements.ContainsKey("tbxFacilityZip") && skinSubFormElements.ContainsKey("tbxFacilityZip2"))
            {
                IVProperties.FacilityInfo.FacilityAddress.ZipCode = skinSubFormElements["tbxFacilityZip"];
                IVProperties.FacilityInfo.FacilityAddress.ZipCode4 = skinSubFormElements["tbxFacilityZip2"];
            }
            if (ivProperties.FacilityInformation.FacilityPhone.Enabled && skinSubFormElements.ContainsKey("tbxFacilityPhone1") && skinSubFormElements.ContainsKey("tbxFacilityPhone2") && skinSubFormElements.ContainsKey("tbxFacilityPhone3"))
                IVProperties.FacilityInfo.FacilityPhone.Number = skinSubFormElements["tbxFacilityPhone1"] + skinSubFormElements["tbxFacilityPhone2"] + skinSubFormElements["tbxFacilityPhone3"];
            if (ivProperties.FacilityInformation.FacilityFax.Enabled && skinSubFormElements.ContainsKey("tbxFacilityFax1") && skinSubFormElements.ContainsKey("tbxFacilityFax2") && skinSubFormElements.ContainsKey("tbxFacilityFax3"))
                IVProperties.FacilityInfo.FacilityFax.Number = skinSubFormElements["tbxFacilityFax1"] + skinSubFormElements["tbxFacilityFax2"] + skinSubFormElements["tbxFacilityFax3"];
            if (ivProperties.FacilityInformation.FacilityNPI.Enabled && skinSubFormElements.ContainsKey("tbxFacilityNPI"))
                IVProperties.FacilityInfo.FacilityNPI = skinSubFormElements["tbxFacilityNPI"];
            if (ivProperties.FacilityInformation.FacilityTaxID.Enabled && skinSubFormElements.ContainsKey("tbxFacilityTaxID"))
                IVProperties.FacilityInfo.FacilityTaxID = skinSubFormElements["tbxFacilityTaxID"];
            if (ivProperties.FacilityInformation.FacilityMedicaidProviderNumber.Enabled && skinSubFormElements.ContainsKey("tbxFacilityMedicaidProviderNumber"))
                IVProperties.FacilityInfo.FacilityMedicaidProviderNumber = skinSubFormElements["tbxFacilityMedicaidProviderNumber"];
            if (ivProperties.FacilityInformation.FacilityPlaceOfService.Enabled && skinSubFormElements.ContainsKey("ddlFacilityPlaceOfService"))
                IVProperties.FacilityInfo.FacilityPlaceOfService = skinSubFormElements["ddlFacilityPlaceOfService"];
            if (ivProperties.FacilityInformation.FacilityMedicaidProviderNumber.Enabled && skinSubFormElements.ContainsKey("tbxFacilityMedicaidProviderNumber"))
                IVProperties.FacilityInfo.FacilityMedicaidProviderNumber = skinSubFormElements["tbxFacilityMedicaidProviderNumber"];
            if (ivProperties.FacilityInformation.FacilityMedicareContractor.Enabled && skinSubFormElements.ContainsKey("tbxFacilityMedicareContractor"))
                IVProperties.FacilityInfo.FacilityMedicareContractor = skinSubFormElements["tbxFacilityMedicareContractor"];
            if (ivProperties.FacilityInformation.FacilityTreatmentSetting.Enabled && skinSubFormElements.ContainsKey("ddlFacilityTreatmentSetting"))
                IVProperties.FacilityInfo.FacilityTreatmentSetting = skinSubFormElements["ddlFacilityTreatmentSetting"];
            if (ivProperties.FacilityInformation.FacilityTreatmentSetting.ToString() == "Other" && skinSubFormElements.ContainsKey("tbxFacilityTreatmentSettingOther"))
                IVProperties.FacilityInfo.FacilityTreatmentSettingOther = skinSubFormElements["tbxFacilityTreatmentSettingOther"];
            if (ivProperties.FacilityInformation.FacilityAdministrator.Enabled && skinSubFormElements.ContainsKey("tbxFacilityAdministrator"))
                IVProperties.FacilityInfo.FacilityAdministrator = skinSubFormElements["tbxFacilityAdministrator"];
            if (ivProperties.FacilityInformation.FacilityRequestorContactPhone.Enabled && skinSubFormElements.ContainsKey("tbxFacilityContactPhone1") && skinSubFormElements.ContainsKey("tbxFacilityContactPhone2") && skinSubFormElements.ContainsKey("tbxFacilityContactPhone3"))
                IVProperties.FacilityInfo.FacilityRequestorcontactPhone.Number = skinSubFormElements["tbxFacilityContactPhone1"] + skinSubFormElements["tbxFacilityContactPhone2"] + skinSubFormElements["tbxFacilityContactPhone3"];
            if (ivProperties.FacilityInformation.FacilityPTAN.Enabled && skinSubFormElements.ContainsKey("tbxFacilityPTAN"))
                IVProperties.FacilityInfo.FacilityPTAN = skinSubFormElements["tbxFacilityPTAN"];
            if (ivProperties.FacilityInformation.FacilityContactFax.Enabled && skinSubFormElements.ContainsKey("tbxFacilityContactFax1") && skinSubFormElements.ContainsKey("tbxFacilityContactFax2") && skinSubFormElements.ContainsKey("tbxFacilityContactFax3"))
                IVProperties.FacilityInfo.FacilityContactFax.Number = skinSubFormElements["tbxFacilityContactFax1"] + skinSubFormElements["tbxFacilityContactFax2"] + skinSubFormElements["tbxFacilityContactFax3"];
            #endregion

            #region Physician Info Section

            if (ivProperties.PhysicianInformation.PhysicianName.Enabled)
                IVProperties.PhysicianInfo.PhysicianName = skinSubFormElements["tbxPhysicianName"];
            if (ivProperties.PhysicianInformation.PhysicianSpeciality.Enabled)
                IVProperties.PhysicianInfo.PhysicianSpeciality = skinSubFormElements["tbxPhysicianSpeciality"];
            if (ivProperties.PhysicianInformation.PhysicianAddress1.Enabled)
                IVProperties.PhysicianInfo.PhysicianAddress.AddressLine1 = skinSubFormElements["tbxPhysicianAddress1"];
            if (ivProperties.PhysicianInformation.PhysicianAddress2.Enabled)
                IVProperties.PhysicianInfo.PhysicianAddress.AddressLine2 = skinSubFormElements["tbxPhysicianAddress2"];
            if (ivProperties.PhysicianInformation.PhysicianCity.Enabled)
                IVProperties.PhysicianInfo.PhysicianAddress.City = skinSubFormElements["tbxPhysicianCity"];
            if (ivProperties.PhysicianInformation.PhysicianState.Enabled)
                IVProperties.PhysicianInfo.PhysicianAddress.State = skinSubFormElements["ddlPhysicianState"];
            if (ivProperties.PhysicianInformation.PhysicianZip.Enabled)
            {
                IVProperties.PhysicianInfo.PhysicianAddress.ZipCode = skinSubFormElements["tbxPhysicianZip"];
                IVProperties.PhysicianInfo.PhysicianAddress.ZipCode4 = skinSubFormElements["tbxPhysicianZip2"];
            }
            if (ivProperties.PhysicianInformation.PhysicianPhone.Enabled)
                IVProperties.PhysicianInfo.PhysicianPhone.Number = skinSubFormElements["tbxPhysicianPhone1"] + skinSubFormElements["tbxPhysicianPhone2"] + skinSubFormElements["tbxPhysicianPhone3"];
            if (ivProperties.PhysicianInformation.PhysicianFax.Enabled)
                IVProperties.PhysicianInfo.PhysicianFax.Number = skinSubFormElements["tbxPhysicianFax1"] + skinSubFormElements["tbxPhysicianFax2"] + skinSubFormElements["tbxPhysicianFax3"];
            if (ivProperties.PhysicianInformation.PhysicianNPI.Enabled)
                IVProperties.PhysicianInfo.PhysicianNPI = skinSubFormElements["tbxPhysicianNPI"];
            if (ivProperties.PhysicianInformation.PhysicianTaxID.Enabled)
                IVProperties.PhysicianInfo.PhysicianTaxID = skinSubFormElements["tbxPhysicianTaxID"];
            if (ivProperties.PhysicianInformation.PhysicianEmail.Enabled)
                IVProperties.PhysicianInfo.PhysicianEmail = skinSubFormElements["tbxPhysicianEmail"];
            IVProperties.PhysicianInfo.PhysicianUserID = Formatting.ToNullableInt(skinSubFormElements["hdnPhysicianID"]);
            if (ivProperties.PhysicianInformation.PhysicianPTAN.Enabled)
                IVProperties.PhysicianInfo.PhysicianPTAN = skinSubFormElements["tbxPhysicianPTAN"];
            if (ivProperties.PhysicianInformation.MedicarePTAN.Enabled)
                IVProperties.PhysicianInfo.MedicarePTAN = skinSubFormElements["tbxMedicarePTAN"];
            if (ivProperties.PhysicianInformation.ContactEmail.Enabled)
                IVProperties.PhysicianInfo.ContactEmail = skinSubFormElements["tbxPhysicianContactEmail"];
            if (ivProperties.PhysicianInformation.ContactPerson.Enabled)
                IVProperties.PhysicianInfo.ContactPerson = skinSubFormElements["tbxContactPerson"];
            if (ivProperties.PhysicianInformation.ContactFax.Enabled)
                IVProperties.PhysicianInfo.ContactFax.Number = skinSubFormElements["tbxPhysicianContactFax1"] + skinSubFormElements["tbxPhysicianContactFax2"] + skinSubFormElements["tbxPhysicianContactFax3"];

            #endregion

            #region Wound Info

            IVProperties.Wounds = wounds;
            if (ivDocumentType == "SkinSubstituteApligrafIVDocument")
            {
                if (skinSubFormElements.ContainsKey("ddlPrimaryICD9Code") && skinSubFormElements["ddlPrimaryICD9Code"].HasValue())
                {
                    string[] splitPrimaryICD9Code = skinSubFormElements["ddlPrimaryICD9Code"].Split(new string[] { "||" }, StringSplitOptions.None);
                    IVProperties.PrimaryICD9Code.ICD9Code = splitPrimaryICD9Code[0];
                    IVProperties.PrimaryICD9Code.Description = splitPrimaryICD9Code[1];
                }

                if (skinSubFormElements.ContainsKey("ddlSecondaryICD9Code") && skinSubFormElements["ddlSecondaryICD9Code"].HasValue())
                {
                    string[] splitSecondaryICD9Code = skinSubFormElements["ddlSecondaryICD9Code"].Split(new string[] { "||" }, StringSplitOptions.None);
                    IVProperties.SecondaryICD9Code.ICD9Code = splitSecondaryICD9Code[0];
                    IVProperties.SecondaryICD9Code.Description = splitSecondaryICD9Code[1];
                }

                if (skinSubFormElements.ContainsKey("ddlPrimaryICD10Code") && skinSubFormElements["ddlPrimaryICD10Code"].HasValue())
                {
                    string[] splitPrimaryICD10Code = skinSubFormElements["ddlPrimaryICD10Code"].Split(new string[] { "||" }, StringSplitOptions.None);
                    IVProperties.PrimaryICD10Code.ICD10Code = splitPrimaryICD10Code[0];
                    IVProperties.PrimaryICD10Code.Description = splitPrimaryICD10Code[1];
                }

                if (skinSubFormElements.ContainsKey("ddlSecondaryICD10Code") && skinSubFormElements["ddlSecondaryICD10Code"].HasValue())
                {
                    string[] splitSecondaryICD10Code = skinSubFormElements["ddlPrimaryICD10Code"].Split(new string[] { "||" }, StringSplitOptions.None);
                    IVProperties.PrimaryICD10Code.ICD10Code = splitSecondaryICD10Code[0];
                    IVProperties.PrimaryICD10Code.Description = splitSecondaryICD10Code[1];
                }
            }
            else
            {
                IVProperties.ICD9Codes = icd9s;
                IVProperties.ICD10Codes = icd10s;
            }

            #endregion

            #region Product Ordering Section
            if (ivProperties.ProductOrdering.ProductRequested.Enabled)
            {
                if (skinSubFormElements.ContainsKey("rblProductRequested"))
                    IVProperties.ProductOrder.ProductRequested = skinSubFormElements["rblProductRequested"];
                else if (skinSubFormElements.ContainsKey("tbxProductRequested"))
                    IVProperties.ProductOrder.ProductRequested = skinSubFormElements["tbxProductRequested"];
            }
            if (ivProperties.ProductOrdering.DateOfProcedure.Enabled && skinSubFormElements.ContainsKey("dcDateOfProcedure"))
                IVProperties.ProductOrder.DateOfProcedure = Formatting.ToNullableDateTime(skinSubFormElements["dcDateOfProcedure"]);
            if (ivProperties.ProductOrdering.NumberOfUnits.Enabled && skinSubFormElements.ContainsKey("tbxNumberOfUnits"))
                IVProperties.ProductOrder.NumberOfUnits = Formatting.ToNullableInt(skinSubFormElements["tbxNumberOfUnits"]);
            if (ivProperties.ProductOrdering.TreatedWithProductPreviously.Enabled && skinSubFormElements.ContainsKey("ddlTreatedWithProductPreviously") && skinSubFormElements["ddlTreatedWithProductPreviously"].HasValue())
                IVProperties.ProductOrder.TreatedWithProductPreviously = skinSubFormElements["ddlTreatedWithProductPreviously"] == "Yes";
            if (ivProperties.ProductOrdering.ProcedureSetting.Enabled && skinSubFormElements.ContainsKey("tbxProcedureSetting"))
                IVProperties.ProductOrder.ProcedureSetting = skinSubFormElements["tbxProcedureSetting"];
            if (ivProperties.ProductOrdering.ContactAboutCostSharing.Enabled && skinSubFormElements.ContainsKey("ddlContactAboutCostSharing") && skinSubFormElements["ddlContactAboutCostSharing"].HasValue())
                IVProperties.ProductOrder.ContactAboutCostSharing = skinSubFormElements["ddlContactAboutCostSharing"] == "Yes";

            #endregion

            #region Research Info Section 

            if (ivProperties.ResearchInformation.ProductSelection.Enabled && skinSubFormElements.ContainsKey("ddlProductSelection"))
                IVProperties.ResearchInfo.ProductSelection = skinSubFormElements["ddlProductSelection"];
            if (ivProperties.ResearchInformation.TreatmentStartDate.Enabled && skinSubFormElements.ContainsKey("dcTreatmentStartDate"))
                IVProperties.ResearchInfo.TreatmentStartDate = Formatting.ToNullableDateTime(skinSubFormElements["dcTreatmentStartDate"]);
            if (ivProperties.ResearchInformation.Frequency.Enabled && skinSubFormElements.ContainsKey("ddlFrequency"))
                IVProperties.ResearchInfo.Frequency = skinSubFormElements["ddlFrequency"];
            if (ivProperties.ResearchInformation.NumberOfApplications.Enabled && skinSubFormElements.ContainsKey("ddlNumberOfApplications"))
                IVProperties.ResearchInfo.NumberOfApplications = skinSubFormElements["ddlNumberOfApplications"];
            #endregion
            IVProperties.MissingRequiredFields = skinSubFormElements["hdnReqFieldsListIV"];
            IVProperties.MissingRecommendedFields = skinSubFormElements["hdnRecFieldsListIV"];
            IVProperties.PreliminaryOrderSent = skinSubFormElements.ContainsKey("chkSendPreliminaryOrder_SkinSubstitute");

            #endregion

            return IVProperties;
        }

        return null;
    }

    public SkinSubstituteOrderDocument SaveOrderForm(SkinSubstituteOrderDocument orderDocument)
    {
        if (chkOrder.Checked)
        {
            List<string> selectedWoundIDs = hdnWounds.Value.Split(',').ToList();
            orderDocument.OrderProperties.ProductName = hdnProductName.Value;
            orderDocument.OrderProperties.VendorName = hdnVendorName.Value;
            orderDocument.OrderProperties.PhysicianUserID = Formatting.ToNullableInt(hdnPhysicianID.Value);
            orderDocument.OrderProperties.RequiredFieldsMissing = !String.IsNullOrEmpty(hdnReqFieldsListOrder.Value);
            orderDocument.OrderProperties.PatientName = hdnPatientName.Value;

            if (chkSendPreliminaryOrder_SkinSubstitute.Checked && !orderDocument.OrderProperties.RequiredFieldsMissing)
                orderDocument.OrderProperties.AlreadySent = true;

            #region Facility Info

            orderDocument.OrderProperties.FacilityInfo.FacilityName = tbxOrderFacilityName.Text;
            orderDocument.OrderProperties.FacilityInfo.FacilityPhone.Number = tbxOrderFacilityPhone1.Text + tbxOrderFacilityPhone2.Text + tbxOrderFacilityPhone3.Text;
            orderDocument.OrderProperties.FacilityInfo.FacilityFax.Number = tbxOrderFacilityFax1.Text + tbxOrderFacilityFax2.Text + tbxOrderFacilityFax3.Text;
            orderDocument.OrderProperties.FacilityInfo.Clinician = tbxClinicianName.Text;
            orderDocument.OrderProperties.FacilityInfo.ClinicianEmail = tbxClinicianEmail.Text;
            orderDocument.OrderProperties.FacilityInfo.ContactName = tbxOrderContactName.Text;
            orderDocument.OrderProperties.FacilityInfo.ContactEmail = tbxOrderContactEmail.Text;

            #endregion

            #region Order Info

            orderDocument.OrderProperties.OrderInfo.PONumber = tbxOrderPONumber.Text;
            orderDocument.OrderProperties.OrderInfo.PhysicianName = tbxOrderPhysicianName.Text;
            orderDocument.OrderProperties.OrderInfo.PhysicianNPI = tbxOrderPhysicianNPI.Text;
            orderDocument.OrderProperties.OrderInfo.RequestedDeliveryDate = Formatting.ToNullableDateTime(tbxRequestedDeliveryDate.Text);
            orderDocument.OrderProperties.OrderInfo.ProcedureDate = Formatting.ToNullableDateTime(tbxOrderProcedureDate.Text);
            if (tbxOrderProcedureTime.Text.HasValue())
                orderDocument.OrderProperties.OrderInfo.ProcedureTime = Formatting.ToNullableDateTime("1/1/1900 " + tbxOrderProcedureTime.Text);
            orderDocument.OrderProperties.OrderInfo.ProjectedShipmentDate = Formatting.ToNullableDateTime(hdnOrderProjectedShipmentDate.Value);
            orderDocument.OrderProperties.OrderInfo.ProjectedDeliveryDate = Formatting.ToNullableDateTime(hdnOrderProjectedDeliveryDate.Value);
            orderDocument.OrderProperties.OrderInfo.Quantity = Formatting.ToNullableInt(tbxOrderQuantity.Text);
            if (rblProductDescription.SelectedItem != null)
                orderDocument.OrderProperties.OrderInfo.ProductDescription = rblProductDescription.SelectedValue;

            orderDocument.OrderProperties.OrderInfo.Oasis3by3point5 = chkOasis3by3point5.Checked;
            orderDocument.OrderProperties.OrderInfo.Oasis3by7 = chkOasis3by7.Checked;
            orderDocument.OrderProperties.OrderInfo.OasisUltra5by7 = chkOasis5by7.Checked;
            orderDocument.OrderProperties.OrderInfo.OasisUltra7by10 = chkOasis7by10.Checked;
            orderDocument.OrderProperties.OrderInfo.OasisUltra7by20 = chkOasis7by20.Checked;
            orderDocument.OrderProperties.OrderInfo.OasisUltra3by3point5 = chkOasisUltra3by3point5.Checked;
            orderDocument.OrderProperties.OrderInfo.OasisUltra3by7 = chkOasisUltra3by7.Checked;

            if (orderDocument.OrderProperties.OrderInfo.Oasis3by3point5)
                orderDocument.OrderProperties.OrderInfo.Oasis3by3point5BoxesOrdered = Formatting.ToNullableInt(ddlOasis3by3point5BoxesOrdered.SelectedValue);
            if (orderDocument.OrderProperties.OrderInfo.Oasis3by7)
                orderDocument.OrderProperties.OrderInfo.Oasis3by7BoxesOrdered = Formatting.ToNullableInt(ddlOasis3by7BoxesOrdered.SelectedValue);
            if (orderDocument.OrderProperties.OrderInfo.OasisUltra5by7)
                orderDocument.OrderProperties.OrderInfo.OasisUltra5by7BoxesOrdered = Formatting.ToNullableInt(ddlOasis5by7BoxesOrdered.SelectedValue);
            if (orderDocument.OrderProperties.OrderInfo.OasisUltra7by10)
                orderDocument.OrderProperties.OrderInfo.OasisUltra7by10BoxesOrdered = Formatting.ToNullableInt(ddlOasis7by10BoxesOrdered.SelectedValue);
            if (orderDocument.OrderProperties.OrderInfo.OasisUltra7by20)
                orderDocument.OrderProperties.OrderInfo.OasisUltra7by20BoxesOrdered = Formatting.ToNullableInt(ddlOasis7by20BoxesOrdered.SelectedValue);
            if (orderDocument.OrderProperties.OrderInfo.OasisUltra3by3point5)
                orderDocument.OrderProperties.OrderInfo.OasisUltra3by3point5BoxesOrdered = Formatting.ToNullableInt(ddlOasisUltra3by3point5BoxesOrdered.SelectedValue);
            if (orderDocument.OrderProperties.OrderInfo.OasisUltra3by7)
                orderDocument.OrderProperties.OrderInfo.OasisUltra3by7BoxesOrdered = Formatting.ToNullableInt(ddlOasisUltra3by7BoxesOrdered.SelectedValue);

            #endregion

            #region Wound Info

            List<int> selectedWounds = new List<int>();
            foreach (RepeaterItem w in rptQVWoundListDiv.Items)
            {
                HtmlInputCheckBox chkWound = (HtmlInputCheckBox)w.FindControl("chkWound");
                if (selectedWoundIDs.Contains(chkWound.Value))
                {
                    selectedWounds.Add(Formatting.ToNullableInt(chkWound.Value).Value);
                }
            }

            foreach (RepeaterItem wound in rptQVWoundInfo.Items)
            {
                HiddenField hdnWoundNumber = (HiddenField)wound.FindControl("hdnWoundNumber");
                HiddenField hdnWoundDocumentID = (HiddenField)wound.FindControl("hdnWoundDocumentID");
                HiddenField hdnWoundType = (HiddenField)wound.FindControl("hdnWoundType");
                HiddenField hdnWoundLocation = (HiddenField)wound.FindControl("hdnWoundLocation");
                HiddenField hdnDurationOfWound = (HiddenField)wound.FindControl("hdnDurationOfWound");
                Label lblWoundName = (Label)wound.FindControl("lblWoundName");
                Label lblResultOfAccident = (Label)wound.FindControl("lblResultOfAccident");
                Label lblDateOfAccident = (Label)wound.FindControl("lblDateOfAccident");
                Label lblAccidentType = (Label)wound.FindControl("lblAccidentType");
                Label lblResponsibleParty = (Label)wound.FindControl("lblResponsibleParty");

                var woundDocID = Formatting.ToNullableInt(hdnWoundDocumentID.Value);

                if (selectedWounds.Contains(woundDocID.Value))
                {
                    SkinSubstituteIVWound skinSubWound = new SkinSubstituteIVWound();

                    skinSubWound.WoundDocumentID = woundDocID;
                    skinSubWound.WoundNumber = hdnWoundNumber.Value;
                    skinSubWound.WoundType = hdnWoundType.Value;
                    skinSubWound.WoundLocation = hdnWoundLocation.Value;
                    skinSubWound.DurationOfWound = Formatting.ToNullableInt(hdnDurationOfWound.Value);

                    if (!String.IsNullOrEmpty(lblResultOfAccident.Text))
                        skinSubWound.ResultOfAccident = lblResultOfAccident.Text == "Yes";
                    else
                        skinSubWound.ResultOfAccident = null;
                    if (skinSubWound.ResultOfAccident.HasValue && skinSubWound.ResultOfAccident.Value)
                    {
                        skinSubWound.DateOfAccident = Formatting.ToNullableDateTime(lblDateOfAccident.Text);
                        skinSubWound.AccidentType = lblAccidentType.Text;
                        skinSubWound.ResponsibleParty = lblResponsibleParty.Text;
                    }

                    orderDocument.OrderProperties.Wounds.Add(skinSubWound);
                }
            }

            #endregion

            #region Delivery Info

            orderDocument.OrderProperties.DeliveryInfo.ShippingOption = ddlShippingOption.SelectedValue;
            orderDocument.OrderProperties.DeliveryInfo.PaymentMethod = rblPaymentMethod.SelectedValue;

            if (orderDocument.OrderProperties.DeliveryInfo.PaymentMethod == "Purchase Order #")
            {
                orderDocument.OrderProperties.DeliveryInfo.PONumber = tbxPurchaserPONumber.Text;
                orderDocument.OrderProperties.DeliveryInfo.PurchasingOffice = tbxNameOfPurchasingOffice.Text;
                orderDocument.OrderProperties.DeliveryInfo.PurchasingContact = tbxNameOfPurchasingContact.Text;
                orderDocument.OrderProperties.DeliveryInfo.PurchasingPhysicianLicense = tbxPurchasingPhysicianLicense.Text;
                orderDocument.OrderProperties.DeliveryInfo.PhysicianEmail = tbxPurchasingPhysicianEmail.Text;
            }
            else if (orderDocument.OrderProperties.DeliveryInfo.PaymentMethod == "Credit Card")
            {
                orderDocument.OrderProperties.DeliveryInfo.PONumber = tbxPurchaserPONumber.Text;
                orderDocument.OrderProperties.DeliveryInfo.PurchasingContactEmail = tbxPurchasingContactEmail.Text;
            }

            orderDocument.OrderProperties.DeliveryInfo.FacilityPhone.Number = tbxDeliveryFacilityPhone1.Text + tbxDeliveryFacilityPhone2.Text + tbxDeliveryFacilityPhone3.Text;
            orderDocument.OrderProperties.DeliveryInfo.FacilityFax.Number = tbxDeliveryFacilityFax1.Text + tbxDeliveryFacilityFax2.Text + tbxDeliveryFacilityFax3.Text;


            orderDocument.OrderProperties.DeliveryInfo.Carrier = ddlCarrier.SelectedValue;
            if (rblShipTo.SelectedItem != null)
                orderDocument.OrderProperties.DeliveryInfo.ShipTo = rblShipTo.SelectedValue;
            orderDocument.OrderProperties.DeliveryInfo.ShippingAddress.AddressLine1 = tbxShippingAddress1.Text;
            orderDocument.OrderProperties.DeliveryInfo.ShippingAddress.AddressLine2 = tbxShippingAddress2.Text;
            orderDocument.OrderProperties.DeliveryInfo.ShippingAddress.City = tbxShippingAddressCity.Text;
            orderDocument.OrderProperties.DeliveryInfo.ShippingAddress.State = ddlShippingAddressState.SelectedValue;
            orderDocument.OrderProperties.DeliveryInfo.ShippingAddress.ZipCode = tbxShippingAddressZip.Text;
            orderDocument.OrderProperties.DeliveryInfo.ShippingAddress.ZipCode4 = tbxShippingAddressZip2.Text;

            orderDocument.OrderProperties.DeliveryInfo.BillingSameAsShipping = chkBillingSameAsShipping.Checked;

            if (!orderDocument.OrderProperties.DeliveryInfo.BillingSameAsShipping)
            {
                if (rblBillTo.SelectedItem != null)
                    orderDocument.OrderProperties.DeliveryInfo.BillTo = rblBillTo.SelectedValue;
                orderDocument.OrderProperties.DeliveryInfo.BillingAddress.AddressLine1 = tbxBillingAddress1.Text;
                orderDocument.OrderProperties.DeliveryInfo.BillingAddress.AddressLine2 = tbxBillingAddress2.Text;
                orderDocument.OrderProperties.DeliveryInfo.BillingAddress.City = tbxBillingAddressCity.Text;
                orderDocument.OrderProperties.DeliveryInfo.BillingAddress.State = ddlBillingAddressState.SelectedValue;
                orderDocument.OrderProperties.DeliveryInfo.BillingAddress.ZipCode = tbxBillingAddressZip.Text;
                orderDocument.OrderProperties.DeliveryInfo.BillingAddress.ZipCode4 = tbxBillingAddressZip2.Text;
            }
            else
            {
                if (rblShipTo.SelectedItem != null)
                    orderDocument.OrderProperties.DeliveryInfo.BillTo = rblShipTo.SelectedValue;
                orderDocument.OrderProperties.DeliveryInfo.BillingAddress.AddressLine1 = tbxShippingAddress1.Text;
                orderDocument.OrderProperties.DeliveryInfo.BillingAddress.AddressLine2 = tbxShippingAddress2.Text;
                orderDocument.OrderProperties.DeliveryInfo.BillingAddress.City = tbxShippingAddressCity.Text;
                orderDocument.OrderProperties.DeliveryInfo.BillingAddress.State = ddlShippingAddressState.SelectedValue;
                orderDocument.OrderProperties.DeliveryInfo.BillingAddress.ZipCode = tbxShippingAddressZip.Text;
                orderDocument.OrderProperties.DeliveryInfo.BillingAddress.ZipCode4 = tbxShippingAddressZip2.Text;
            }

            #endregion

            orderDocument.OrderProperties.MissingRequiredFields = hdnReqFieldsListOrder.Value;
            orderDocument.OrderProperties.MissingRecommendedFields = hdnRecFieldsListOrder.Value;
            orderDocument.OrderProperties.PreliminaryOrderSent = chkSendPreliminaryOrder_SkinSubstitute.Checked;

            OrderMissingRequiredFields = hdnReqFieldsListOrder.Value;
            OrderMissingRecommendedFields = hdnRecFieldsListOrder.Value;
            return orderDocument;
        }
        else
            return null;
    }

    public static SkinSubstituteOrderDocumentHelper SaveOrderFormHelperForPhysicianOrders(Dictionary<string, string> skinSubFormElements, string orderDocumentType, List<SkinSubstituteIVWound> wounds)
    {
        if (skinSubFormElements.ContainsKey("chkOrder") || orderDocumentType == "SkinSubstituteOasisOrderDocument")
        {
            SkinSubstituteOrderDocumentHelper OrderProperties = new SkinSubstituteOrderDocumentHelper();
            SkinSubstituteOrderMasterEditorProperties orderProperties = new SkinSubstituteOrderMasterEditorProperties(orderDocumentType);

            #region Build Order Document Helper

            List<string> selectedWoundIDs = skinSubFormElements["hdnWounds"].Split(',').ToList();
            OrderProperties.VendorName = skinSubFormElements["hdnVendorName"];
            OrderProperties.ProductName = skinSubFormElements["hdnProductName"];
            OrderProperties.RequiredFieldsMissing = skinSubFormElements["hdnReqFieldsListOrder"].HasValue();
            OrderProperties.PatientName = skinSubFormElements["hdnPatientName"];

            if (skinSubFormElements.ContainsKey("chkSendPreliminaryOrder_SkinSubstitute") && !OrderProperties.RequiredFieldsMissing)
                OrderProperties.AlreadySent = true;

            #region Facility Info

            if (orderProperties.FacilityInfo.FacilityName.Enabled && skinSubFormElements.ContainsKey("tbxOrderFacilityName"))
                OrderProperties.FacilityInfo.FacilityName = skinSubFormElements["tbxOrderFacilityName"];
            if (orderProperties.FacilityInfo.FacilityPhone.Enabled && skinSubFormElements.ContainsKey("tbxOrderFacilityPhone1") && skinSubFormElements.ContainsKey("tbxOrderFacilityPhone2") && skinSubFormElements.ContainsKey("tbxOrderFacilityPhone3"))
                OrderProperties.FacilityInfo.FacilityPhone.Number = skinSubFormElements["tbxOrderFacilityPhone1"] + skinSubFormElements["tbxOrderFacilityPhone2"] + skinSubFormElements["tbxOrderFacilityPhone3"];
            if (orderProperties.FacilityInfo.FacilityFax.Enabled && skinSubFormElements.ContainsKey("tbxOrderFacilityFax1") && skinSubFormElements.ContainsKey("tbxOrderFacilityFax2") && skinSubFormElements.ContainsKey("tbxOrderFacilityFax3"))
                OrderProperties.FacilityInfo.FacilityFax.Number = skinSubFormElements["tbxOrderFacilityFax1"] + skinSubFormElements["tbxOrderFacilityFax2"] + skinSubFormElements["tbxOrderFacilityFax3"];
            if (orderProperties.FacilityInfo.ClinicianName.Enabled && skinSubFormElements.ContainsKey("tbxClinicianName"))
                OrderProperties.FacilityInfo.Clinician = skinSubFormElements["tbxClinicianName"];
            if (orderProperties.FacilityInfo.ClinicianEmail.Enabled && skinSubFormElements.ContainsKey("tbxClinicianEmail"))
                OrderProperties.FacilityInfo.ClinicianEmail = skinSubFormElements["tbxClinicianEmail"];
            if (orderProperties.FacilityInfo.ContactName.Enabled && skinSubFormElements.ContainsKey("tbxOrderContactName"))
                OrderProperties.FacilityInfo.ContactName = skinSubFormElements["tbxOrderContactName"];
            if (orderProperties.FacilityInfo.ContactEmail.Enabled && skinSubFormElements.ContainsKey("tbxOrderContactEmail"))
                OrderProperties.FacilityInfo.ContactEmail = skinSubFormElements["tbxOrderContactEmail"];

            #endregion

            #region Order Info

            if (orderDocumentType != "SkinSubstituteOasisOrderDocument")
            {
                if (orderProperties.OrderInfo.PONumber.Enabled && skinSubFormElements.ContainsKey("tbxOrderPONumber"))
                    OrderProperties.OrderInfo.PONumber = skinSubFormElements["tbxOrderPONumber"];
                if (orderProperties.OrderInfo.PhysicianName.Enabled && skinSubFormElements.ContainsKey("tbxPhysicianName"))
                    OrderProperties.OrderInfo.PhysicianName = skinSubFormElements["tbxPhysicianName"];
                if (orderProperties.OrderInfo.PhysicianNPI.Enabled && skinSubFormElements.ContainsKey("tbxPhysicianNPI"))
                    OrderProperties.OrderInfo.PhysicianNPI = skinSubFormElements["tbxPhysicianNPI"];
                if (orderProperties.OrderInfo.RequestedDeliveryDate.Enabled && skinSubFormElements.ContainsKey("tbxRequestedDeliveryDate"))
                    OrderProperties.OrderInfo.RequestedDeliveryDate = Formatting.ToNullableDateTime(skinSubFormElements["tbxRequestedDeliveryDate"]);
                if (orderProperties.OrderInfo.ProcedureDate.Enabled && skinSubFormElements.ContainsKey("tbxOrderProcedureDate"))
                    OrderProperties.OrderInfo.ProcedureDate = Formatting.ToNullableDateTime(skinSubFormElements["tbxOrderProcedureDate"]);
                if (orderProperties.OrderInfo.ProcedureTime.Enabled && skinSubFormElements.ContainsKey("tbxOrderProcedureTime"))
                {
                    if (skinSubFormElements["tbxOrderProcedureTime"].HasValue())
                        OrderProperties.OrderInfo.ProcedureTime = Formatting.ToNullableDateTime("1/1/1900 " + skinSubFormElements["tbxOrderProcedureTime"]);
                }
                if (orderProperties.OrderInfo.ProjectedShipmentDate.Enabled && skinSubFormElements.ContainsKey("hdnOrderProjectedShipmentDate"))
                    OrderProperties.OrderInfo.ProjectedShipmentDate = Formatting.ToNullableDateTime(skinSubFormElements["hdnOrderProjectedShipmentDate"]);
                if (orderProperties.OrderInfo.ProjectedDeliveryDate.Enabled && skinSubFormElements.ContainsKey("hdnOrderProjectedDeliveryDate"))
                    OrderProperties.OrderInfo.ProjectedDeliveryDate = Formatting.ToNullableDateTime(skinSubFormElements["hdnOrderProjectedDeliveryDate"]);
                if (orderProperties.OrderInfo.Quantity.Enabled && skinSubFormElements.ContainsKey("tbxOrderQuantity"))
                    OrderProperties.OrderInfo.Quantity = Formatting.ToNullableInt(skinSubFormElements["tbxOrderQuantity"]);
                if (orderProperties.OrderInfo.ProductDescription.Enabled && skinSubFormElements.ContainsKey("rblProductDescription"))
                    OrderProperties.OrderInfo.ProductDescription = skinSubFormElements["rblProductDescription"];
            }
            else
            {
                if (skinSubFormElements.ContainsKey("chkOasis3by3point5"))
                {
                    OrderProperties.OrderInfo.Oasis3by3point5 = true;
                    if (skinSubFormElements.ContainsKey("ddlOasis3by3point5BoxesOrdered"))
                        OrderProperties.OrderInfo.Oasis3by3point5BoxesOrdered = Formatting.ToNullableInt(skinSubFormElements["ddlOasis3by3point5BoxesOrdered"]);
                }
                if (skinSubFormElements.ContainsKey("chkOasis3by7"))
                {
                    OrderProperties.OrderInfo.Oasis3by7 = true;
                    if (skinSubFormElements.ContainsKey("ddlOasis3by7BoxesOrdered"))
                        OrderProperties.OrderInfo.Oasis3by7BoxesOrdered = Formatting.ToNullableInt(skinSubFormElements["ddlOasis3by7BoxesOrdered"]);
                }
                if (skinSubFormElements.ContainsKey("chkOasis5by7"))
                {
                    OrderProperties.OrderInfo.OasisUltra5by7 = true;
                    if (skinSubFormElements.ContainsKey("ddlOasis5by7BoxesOrdered"))
                        OrderProperties.OrderInfo.OasisUltra5by7BoxesOrdered = Formatting.ToNullableInt(skinSubFormElements["ddlOasis5by7BoxesOrdered"]);
                }
                if (skinSubFormElements.ContainsKey("chkOasis7by10"))
                {
                    OrderProperties.OrderInfo.OasisUltra7by10 = true;
                    if (skinSubFormElements.ContainsKey("ddlOasis7by10BoxesOrdered"))
                        OrderProperties.OrderInfo.OasisUltra7by10BoxesOrdered = Formatting.ToNullableInt(skinSubFormElements["ddlOasis7by10BoxesOrdered"]);
                }
                if (skinSubFormElements.ContainsKey("chkOasis7by20"))
                {
                    OrderProperties.OrderInfo.OasisUltra7by20 = true;
                    if (skinSubFormElements.ContainsKey("ddlOasis7by20BoxesOrdered"))
                        OrderProperties.OrderInfo.OasisUltra7by20BoxesOrdered = Formatting.ToNullableInt(skinSubFormElements["ddlOasis7by20BoxesOrdered"]);
                }
            }
            #endregion

            #region Wound Info

            OrderProperties.Wounds = wounds;

            #endregion

            #region Delivery Info

            if (orderProperties.DeliveryInfo.ShippingOption.Enabled && skinSubFormElements.ContainsKey("ddlShippingOption"))
                OrderProperties.DeliveryInfo.ShippingOption = skinSubFormElements["ddlShippingOption"];
            if (orderProperties.DeliveryInfo.PaymentMethod.Enabled && skinSubFormElements.ContainsKey("rblPaymentMethod"))
                OrderProperties.DeliveryInfo.PaymentMethod = skinSubFormElements["rblPaymentMethod"];
            if (orderProperties.DeliveryInfo.PONumber.Enabled && skinSubFormElements.ContainsKey("tbxPurchaserPONumber"))
                OrderProperties.DeliveryInfo.PONumber = skinSubFormElements["tbxPurchaserPONumber"];
            if (orderProperties.DeliveryInfo.PurchasingOffice.Enabled && skinSubFormElements.ContainsKey("tbxNameOfPurchasingOffice"))
                OrderProperties.DeliveryInfo.PurchasingOffice = skinSubFormElements["tbxNameOfPurchasingOffice"];
            if (orderProperties.DeliveryInfo.PurchasingPhysicianLicense.Enabled && skinSubFormElements.ContainsKey("tbxPurchasingPhysicianLicense"))
                OrderProperties.DeliveryInfo.PurchasingPhysicianLicense = skinSubFormElements["tbxPurchasingPhysicianLicense"];
            if (orderProperties.DeliveryInfo.PurchasingContact.Enabled && skinSubFormElements.ContainsKey("tbxNameOfPurchasingContact"))
                OrderProperties.DeliveryInfo.PurchasingContact = skinSubFormElements["tbxNameOfPurchasingContact"];
            if (orderProperties.DeliveryInfo.PhysicianEmail.Enabled && skinSubFormElements.ContainsKey("tbxPurchasingPhysicianEmail"))
                OrderProperties.DeliveryInfo.PhysicianEmail = skinSubFormElements["tbxPurchasingPhysicianEmail"];
            if (orderProperties.DeliveryInfo.PurchasingContactEmail.Enabled && skinSubFormElements.ContainsKey("tbxPurchasingContactEmail"))
                OrderProperties.DeliveryInfo.PurchasingContactEmail = skinSubFormElements["tbxPurchasingContactEmail"];
            if (orderProperties.DeliveryInfo.FacilityPhone.Enabled && skinSubFormElements.ContainsKey("tbxDeliveryFacilityPhone1") && skinSubFormElements.ContainsKey("tbxDeliveryFacilityPhone2") && skinSubFormElements.ContainsKey("tbxDeliveryFacilityPhone3"))
                OrderProperties.DeliveryInfo.FacilityPhone.Number = skinSubFormElements["tbxDeliveryFacilityPhone1"] + skinSubFormElements["tbxDeliveryFacilityPhone2"] + skinSubFormElements["tbxDeliveryFacilityPhone3"];
            if (orderProperties.DeliveryInfo.FacilityFax.Enabled && skinSubFormElements.ContainsKey("tbxDeliveryFacilityFax1") && skinSubFormElements.ContainsKey("tbxDeliveryFacilityFax2") && skinSubFormElements.ContainsKey("tbxDeliveryFacilityFax3"))
                OrderProperties.DeliveryInfo.FacilityFax.Number = skinSubFormElements["tbxDeliveryFacilityFax1"] + skinSubFormElements["tbxDeliveryFacilityFax2"] + skinSubFormElements["tbxDeliveryFacilityFax3"];

            if (orderProperties.DeliveryInfo.Carrier.Enabled && skinSubFormElements.ContainsKey("ddlCarrier"))
                OrderProperties.DeliveryInfo.Carrier = skinSubFormElements["ddlCarrier"];
            if (skinSubFormElements.ContainsKey("rblShipTo"))
                OrderProperties.DeliveryInfo.ShipTo = skinSubFormElements["rblShipTo"];
            if (orderProperties.DeliveryInfo.ShippingAddress1.Enabled && skinSubFormElements.ContainsKey("tbxShippingAddress1"))
                OrderProperties.DeliveryInfo.ShippingAddress.AddressLine1 = skinSubFormElements["tbxShippingAddress1"];
            if (orderProperties.DeliveryInfo.ShippingAddress2.Enabled && skinSubFormElements.ContainsKey("tbxShippingAddress2"))
                OrderProperties.DeliveryInfo.ShippingAddress.AddressLine2 = skinSubFormElements["tbxShippingAddress2"];
            if (orderProperties.DeliveryInfo.ShippingCity.Enabled && skinSubFormElements.ContainsKey("tbxShippingAddressCity"))
                OrderProperties.DeliveryInfo.ShippingAddress.City = skinSubFormElements["tbxShippingAddressCity"];
            if (orderProperties.DeliveryInfo.ShippingState.Enabled && skinSubFormElements.ContainsKey("ddlShippingAddressState"))
                OrderProperties.DeliveryInfo.ShippingAddress.State = skinSubFormElements["ddlShippingAddressState"];
            if (orderProperties.DeliveryInfo.ShippingZip.Enabled && skinSubFormElements.ContainsKey("tbxShippingAddressZip") && skinSubFormElements.ContainsKey("tbxShippingAddressZip2"))
            {
                OrderProperties.DeliveryInfo.ShippingAddress.ZipCode = skinSubFormElements["tbxShippingAddressZip"];
                OrderProperties.DeliveryInfo.ShippingAddress.ZipCode4 = skinSubFormElements["tbxShippingAddressZip2"];
            }

            if (orderProperties.DeliveryInfo.BillingSameAsShipping.Enabled && skinSubFormElements.ContainsKey("chkBillingSameAsShipping"))
                OrderProperties.DeliveryInfo.BillingSameAsShipping = true;

            if (!OrderProperties.DeliveryInfo.BillingSameAsShipping)
            {
                if (orderProperties.DeliveryInfo.BillTo.Enabled && skinSubFormElements.ContainsKey("rblBillTo"))
                    OrderProperties.DeliveryInfo.BillTo = skinSubFormElements["rblBillTo"];
                if (orderProperties.DeliveryInfo.BillingAddress1.Enabled && skinSubFormElements.ContainsKey("tbxBillingAddress1"))
                    OrderProperties.DeliveryInfo.BillingAddress.AddressLine1 = skinSubFormElements["tbxBillingAddress1"];
                if (orderProperties.DeliveryInfo.BillingAddress2.Enabled && skinSubFormElements.ContainsKey("tbxBillingAddress2"))
                    OrderProperties.DeliveryInfo.BillingAddress.AddressLine2 = skinSubFormElements["tbxBillingAddress2"];
                if (orderProperties.DeliveryInfo.BillingCity.Enabled && skinSubFormElements.ContainsKey("tbxBillingAddressCity"))
                    OrderProperties.DeliveryInfo.BillingAddress.City = skinSubFormElements["tbxBillingAddressCity"];
                if (orderProperties.DeliveryInfo.BillingState.Enabled && skinSubFormElements.ContainsKey("ddlBillingAddressState"))
                    OrderProperties.DeliveryInfo.BillingAddress.State = skinSubFormElements["ddlBillingAddressState"];
                if (orderProperties.DeliveryInfo.BillingZip.Enabled && skinSubFormElements.ContainsKey("tbxBillingAddressZip") && skinSubFormElements.ContainsKey("tbxBillingAddressZip2"))
                {
                    OrderProperties.DeliveryInfo.BillingAddress.ZipCode = skinSubFormElements["tbxBillingAddressZip"];
                    OrderProperties.DeliveryInfo.BillingAddress.ZipCode4 = skinSubFormElements["tbxBillingAddressZip2"];
                }
            }
            else
            {
                OrderProperties.DeliveryInfo.BillTo = OrderProperties.DeliveryInfo.ShipTo;
                OrderProperties.DeliveryInfo.BillingAddress.AddressLine1 = OrderProperties.DeliveryInfo.ShippingAddress.AddressLine1;
                OrderProperties.DeliveryInfo.BillingAddress.AddressLine2 = OrderProperties.DeliveryInfo.ShippingAddress.AddressLine2;
                OrderProperties.DeliveryInfo.BillingAddress.City = OrderProperties.DeliveryInfo.ShippingAddress.City;
                OrderProperties.DeliveryInfo.BillingAddress.State = OrderProperties.DeliveryInfo.ShippingAddress.State;
                OrderProperties.DeliveryInfo.BillingAddress.ZipCode = OrderProperties.DeliveryInfo.ShippingAddress.ZipCode;
                OrderProperties.DeliveryInfo.BillingAddress.ZipCode4 = OrderProperties.DeliveryInfo.ShippingAddress.ZipCode4;
            }

            #endregion

            OrderProperties.MissingRequiredFields = skinSubFormElements["hdnReqFieldsListOrder"];
            OrderProperties.MissingRecommendedFields = skinSubFormElements["hdnRecFieldsListOrder"];
            OrderProperties.PreliminaryOrderSent = skinSubFormElements.ContainsKey("chkSendPreliminaryOrder_SkinSubstitute");

            #endregion

            return OrderProperties;
        }

        return null;
    }

    protected void GenerateClientScriptForOrder()
    {
        StringBuilder sbInitializeQuickView = new StringBuilder("function InitializeQuickViewForOrder() {");

        StringBuilder orderSB = new StringBuilder();
        foreach (var orderRF in OrderRequiredFields)
        {
            orderSB.Append("$('#" + orderRF + "'),");
        }
        if (orderSB.Length > 0)
        {
            orderSB.Remove(orderSB.Length - 1, 1);
            orderSB = orderSB.Insert(0, "[").Append("];");
            sbInitializeQuickView.AppendLine("  OrderRequiredFields = " + orderSB.ToString());
        }
        else
        {
            sbInitializeQuickView.AppendLine("  OrderRequiredFields = null;");
        }

        StringBuilder orderRecSB = new StringBuilder();
        foreach (var orderRF in OrderRecommendedFields)
        {
            orderRecSB.Append("$('#" + orderRF + "'),");
        }
        if (orderRecSB.Length > 0)
        {
            orderRecSB.Remove(orderRecSB.Length - 1, 1);
            orderRecSB = orderRecSB.Insert(0, "[").Append("];");
            sbInitializeQuickView.AppendLine("  OrderRecommendedFields = " + orderRecSB.ToString());
        }
        else
        {
            sbInitializeQuickView.AppendLine("  OrderRecommendedFields = null;");
        }

        sbInitializeQuickView.AppendLine("  VisitDate = '" + visit.VisitDate.ToShortDateString() + "';");
        sbInitializeQuickView.Append(sbStartUpScript.ToString());

        sbInitializeQuickView.AppendLine("}");

        Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "InitializeQuickViewForOrder", sbInitializeQuickView.ToString(), true);

        StringBuilder sbCheckValidSignature = new StringBuilder();
        sbCheckValidSignature.Append("function eSigCheckValidUser(source, arguments) { arguments.IsValid = eSigEditorValid");
        sbCheckValidSignature.Append(this.ClientID);
        sbCheckValidSignature.Append("; }");

        StringBuilder sbSetUpCheckValidSignature = new StringBuilder();
        sbSetUpCheckValidSignature.Append("var eSigEditorValid");
        sbSetUpCheckValidSignature.Append(this.ClientID);
        sbSetUpCheckValidSignature.Append(" = true;$(function(){$('input.SubmitButton').bind('PostCheckElectronicSignature', function(){eSigEditorValid");
        sbSetUpCheckValidSignature.Append(this.ClientID);
        sbSetUpCheckValidSignature.Append(" = this.ValidSignature;});});");

        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "checkValidSignature", sbCheckValidSignature.ToString(), true);
        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setUpValidSignature", sbSetUpCheckValidSignature.ToString(), true);
    }

    protected void GenerateClientScriptForIV()
    {
        StringBuilder sbInitializeQuickView = new StringBuilder("function InitializeQuickViewForIV() {");

        if (lblPatientSSN.Text.HasValue() && IVRequiredFields.Contains(tbxPatientSSN.ClientID))
            IVRequiredFields.Remove(tbxPatientSSN.ClientID);

        StringBuilder ivSB = new StringBuilder();
        foreach (var ivRF in IVRequiredFields)
        {
            ivSB.Append("$('#" + ivRF + "'),");
        }
        if (ivSB.Length > 0)
        {
            ivSB.Remove(ivSB.Length - 1, 1);
            ivSB = ivSB.Insert(0, "[").Append("];");
            sbInitializeQuickView.AppendLine("  IVRequiredFields = " + ivSB.ToString());
        }
        else
        {
            sbInitializeQuickView.AppendLine("  IVRequiredFields = null;");
        }

        StringBuilder ivRecSB = new StringBuilder();
        foreach (var ivRF in IVRecommendedFields)
        {
            ivRecSB.Append("$('#" + ivRF + "'),");
        }
        if (ivRecSB.Length > 0)
        {
            ivRecSB.Remove(ivRecSB.Length - 1, 1);
            ivRecSB = ivRecSB.Insert(0, "[").Append("];");
            sbInitializeQuickView.AppendLine("  IVRecommendedFields = " + ivRecSB.ToString());
        }
        else
        {
            sbInitializeQuickView.AppendLine("  IVRecommendedFields = [ ];");
        }

        sbInitializeQuickView.AppendLine("  VisitDate = '" + visit.VisitDate.ToShortDateString() + "';");
        sbInitializeQuickView.AppendLine("}");

        Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "InitializeQuickViewForIV", sbInitializeQuickView.ToString(), true);

        StringBuilder sbCheckValidSignature = new StringBuilder();
        sbCheckValidSignature.Append("function eSigCheckValidUser(source, arguments) { arguments.IsValid = eSigEditorValid");
        sbCheckValidSignature.Append(this.ClientID);
        sbCheckValidSignature.Append("; }");

        StringBuilder sbSetUpCheckValidSignature = new StringBuilder();
        sbSetUpCheckValidSignature.Append("var eSigEditorValid");
        sbSetUpCheckValidSignature.Append(this.ClientID);
        sbSetUpCheckValidSignature.Append(" = true;$(function(){$('input.SubmitButton').bind('PostCheckElectronicSignature', function(){eSigEditorValid");
        sbSetUpCheckValidSignature.Append(this.ClientID);
        sbSetUpCheckValidSignature.Append(" = this.ValidSignature;});});");

        this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "checkValidSignature", sbCheckValidSignature.ToString(), true);
        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setUpValidSignature", sbSetUpCheckValidSignature.ToString(), true);
        this.Page.ClientScript.RegisterClientScriptInclude("npiValidator", this.Page.ResolveUrl("~/include/npiValidator.js"));
    }

    private string GetStatusMessage(SkinSubstituteField field)
    {
        string statusMessage = field.Label;
        if (field.StatusMessage.HasValue())
        {
            if (!statusMessage.EndsWith(":"))
                statusMessage += ":";

            statusMessage += " " + field.StatusMessage;
        }
        else
        {
            if (statusMessage.EndsWith(":"))
                statusMessage = statusMessage.Remove(statusMessage.Length - 1); // remove 
        }
        return statusMessage;
    }

    #region Properties Helpers

    private void propertiesHelper(HtmlContainerControl container, WebControl labelctrl, WebControl datactrl, SkinSubstituteField field, string data = "", bool fromQuickView = false, bool fromOrderForm = false, bool datactrlEnabled = true)
    {
        if (fromQuickView)
        {
            if (field.QuickViewEnabled)
                container.Visible = true;
            else
            {
                container.Visible = false;
                return;
            }
        }
        else
        {
            if (field.Enabled)
                container.Visible = true;
            else
            {
                container.Visible = false;
                return;
            }
        }
        if (labelctrl is ITextControl && field.Label.HasValue())
            ((ITextControl)labelctrl).Text = field.Label;
        else if (labelctrl is CheckBox && field.Label.HasValue())
            ((CheckBox)labelctrl).Text = field.Label;
        if (datactrl is NetHealth.WoundExpert.Controls.DropDownList)
        {
            var ddlctrl = ((NetHealth.WoundExpert.Controls.DropDownList)datactrl);
            if (field.DefaultValue == string.Empty)
            {
                ddlctrl.Items.Insert(0, new ListItem("", ""));
            }
            foreach (string s in field.DropDownValues)
            {
                ddlctrl.Items.Add(new ListItem(s, s));
            }
            var defaultValue = data != "" ? data : field.DefaultValue;
            try
            {
                ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByValue(defaultValue));
            }
            catch
            {
                // do nothing
            }
        }
        else if (datactrl is DropDownList)
        {
            var ddlctrl = ((DropDownList)datactrl);
            if (field.DefaultValue == string.Empty)
            {
                ddlctrl.Items.Insert(0, new ListItem("", ""));
            }
            foreach (string s in field.DropDownValues)
            {
                ddlctrl.Items.Add(new ListItem(s, s));
            }
            var defaultValue = data != "" ? data : field.DefaultValue;
            try
            {
                ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByValue(defaultValue));
            }
            catch
            {
                // do nothing
            }
        }
        else if (datactrl is RadioButtonList)
        {
            var rbctrl = (RadioButtonList)datactrl;
            if (field.DefaultValue == string.Empty)
            { // do nothing
            }
            foreach (string s in field.DropDownValues)
                rbctrl.Items.Add(new ListItem(s, s));
            var defaultValue = data != "" ? data : field.DefaultValue;
            try
            {
                rbctrl.SelectedIndex = rbctrl.Items.IndexOf(rbctrl.Items.FindByText(defaultValue));
            }
            catch
            {  //do nothing 
            }
        }
        else if (datactrl is ITextControl)
        {
            if (data.HasValue())
                ((ITextControl)datactrl).Text = data;
            else if (field.DefaultValue.HasValue())
                ((ITextControl)datactrl).Text = field.DefaultValue;
        }

        if (datactrl != null)
        {
            datactrl.Attributes.Add("validate", field.Status.ToString());
            datactrl.Attributes.Add("statusmessage", GetStatusMessage(field));

            switch (field.Status)
            {
                case SkinSubstituteStatus.Required:
                    datactrl.Style["background-color"] = "rgb(255, 153, 153)";
                    if (!fromQuickView && !fromOrderForm)
                        IVRequiredFields.Add(datactrl.ClientID);
                    else if (!fromQuickView && fromOrderForm)
                        OrderRequiredFields.Add(datactrl.ClientID);
                    break;
                case SkinSubstituteStatus.Recommended:
                    datactrl.Style["background-color"] = "rgb(255, 204, 153)";
                    if (!fromQuickView && !fromOrderForm)
                        IVRecommendedFields.Add(datactrl.ClientID);
                    else if (!fromQuickView && fromOrderForm)
                        OrderRecommendedFields.Add(datactrl.ClientID);
                    break;
            }

            datactrl.Enabled = datactrlEnabled;
        }
    }
    private void propertiesHelperForDDL(HtmlTableRow tr, WebControl labelctrl, NetHealth.WoundExpert.Controls.DropDownList ddl, SkinSubstituteField field, string value, List<OptionTO> options, bool fromQuickView = false, bool fromOrderForm = false)
    {
        if (fromQuickView)
            tr.Visible = field.QuickViewEnabled;
        else
            tr.Visible = field.Enabled;
        if (field.Enabled)
        {
            if (labelctrl is ITextControl && field.Label.HasValue())
                ((ITextControl)labelctrl).Text = field.Label;
            ddl.DataSource = options;
            ddl.DataValueField = "Value";
            ddl.DataTextField = "Description";
            ddl.Attributes.Add("validate", field.Status.ToString());
            ddl.Attributes.Add("statusmessage", GetStatusMessage(field));
            switch (field.Status)
            {
                case SkinSubstituteStatus.Required:
                    ddl.Style["background-color"] = "rgb(255, 153, 153)";
                    if (!fromQuickView && !fromOrderForm)
                        IVRequiredFields.Add(ddl.ClientID);
                    else if (!fromQuickView && fromOrderForm)
                        OrderRequiredFields.Add(ddl.ClientID);
                    break;
                case SkinSubstituteStatus.Recommended:
                    ddl.Style["background-color"] = "rgb(255, 204, 153)";
                    if (!fromQuickView && !fromOrderForm)
                        IVRecommendedFields.Add(ddl.ClientID);
                    else if (!fromQuickView && fromOrderForm)
                        OrderRecommendedFields.Add(ddl.ClientID);
                    break;
            }
            ddl.DataBind();

            ddl.SelectedIndex = ddl.Items.IndexOf(ddl.Items.FindByValue(value));
            if (ddl.SelectedIndex == 0)
                ddl.SelectedIndex = ddl.Items.IndexOf(ddl.Items.FindByText(value));
        }
    }

    private void propertiesHelperForValidationOfNonRequiredFields(HtmlContainerControl container, WebControl labelctrl, WebControl datactrl, SkinSubstituteField field, string data = "", bool fromQuickView = false, bool fromOrderForm = false, bool datactrlEnabled = true)
    {
        if (fromQuickView)
        {
            if (field.QuickViewEnabled)
                container.Visible = true;
            else
            {
                container.Visible = false;
                return;
            }
        }
        else
        {
            if (field.Enabled)
                container.Visible = true;
            else
            {
                container.Visible = false;
                return;
            }
        }
        if (labelctrl is ITextControl && field.Label.HasValue())
            ((ITextControl)labelctrl).Text = field.Label;
        else if (labelctrl is CheckBox && field.Label.HasValue())
            ((CheckBox)labelctrl).Text = field.Label;
        if (datactrl is NetHealth.WoundExpert.Controls.DropDownList)
        {
            var ddlctrl = ((NetHealth.WoundExpert.Controls.DropDownList)datactrl);
            if (field.DefaultValue == string.Empty)
            {
                ddlctrl.Items.Insert(0, new ListItem("", ""));
            }
            foreach (string s in field.DropDownValues)
            {
                ddlctrl.Items.Add(new ListItem(s, s));
            }
            var defaultValue = data != "" ? data : field.DefaultValue;
            try
            {
                ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByValue(defaultValue));
            }
            catch
            {
                // do nothing
            }
        }
        else if (datactrl is DropDownList)
        {
            var ddlctrl = ((DropDownList)datactrl);
            if (field.DefaultValue == string.Empty)
            {
                ddlctrl.Items.Insert(0, new ListItem("", ""));
            }
            foreach (string s in field.DropDownValues)
            {
                ddlctrl.Items.Add(new ListItem(s, s));
            }
            var defaultValue = data != "" ? data : field.DefaultValue;
            try
            {
                ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByValue(defaultValue));
            }
            catch
            {
                // do nothing
            }
        }
        else if (datactrl is RadioButtonList)
        {
            var rbctrl = (RadioButtonList)datactrl;
            if (field.DefaultValue == string.Empty)
            { // do nothing
            }
            foreach (string s in field.DropDownValues)
                rbctrl.Items.Add(new ListItem(s, s));
            var defaultValue = data != "" ? data : field.DefaultValue;
            try
            {
                rbctrl.SelectedIndex = rbctrl.Items.IndexOf(rbctrl.Items.FindByText(defaultValue));
            }
            catch
            {  //do nothing 
            }
        }
        else if (datactrl is ITextControl)
        {
            if (data.HasValue())
                ((ITextControl)datactrl).Text = data;
            else if (field.DefaultValue.HasValue())
                ((ITextControl)datactrl).Text = field.DefaultValue;
        }

        if (datactrl != null)
        {
            datactrl.Attributes.Add("validate", field.Status.ToString());
            datactrl.Attributes.Add("statusmessage", GetStatusMessage(field));

            switch (field.Status)
            {
                case SkinSubstituteStatus.Required:
                    if (!fromQuickView && !fromOrderForm)
                        IVRequiredFields.Add(datactrl.ClientID);
                    else if (!fromQuickView && fromOrderForm)
                        OrderRequiredFields.Add(datactrl.ClientID);
                    break;
                case SkinSubstituteStatus.Recommended:
                    if (!fromQuickView && !fromOrderForm)
                        IVRecommendedFields.Add(datactrl.ClientID);
                    else if (!fromQuickView && fromOrderForm)
                        OrderRecommendedFields.Add(datactrl.ClientID);
                    break;
            }

            datactrl.Enabled = datactrlEnabled;
        }
    }

    private void propertiesColumnHeaderHelperWebControl(WebControl labelctrl, SkinSubstituteField field)
    {

        if (field.Enabled)
        {
            if (labelctrl is ITextControl && field.Label.HasValue())
                ((ITextControl)labelctrl).Text = field.Label;

            labelctrl.Visible = true;
            labelctrl.Style["display"] = "''";
            if (field.Width.HasValue())
            {
                ((HtmlTableCell)(labelctrl.Parent)).Style["width"] = field.Width;
            }
        }
        else
        {
            labelctrl.Visible = false;
            labelctrl.Style["display"] = "none";
            ((HtmlTableCell)(labelctrl.Parent)).Style["width"] = "0px";
        }

    }

    #endregion

    #region Wound Repeaters

    protected void rptWoundInfo_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            SkinSubstituteIVWound skinSubWound = (SkinSubstituteIVWound)e.Item.DataItem;

            HtmlTableRow trWound = (HtmlTableRow)e.Item.FindControl("trWound");
            HiddenField hdnWoundDocumentID = (HiddenField)e.Item.FindControl("hdnWoundDocumentID");
            HiddenField hdnWoundNumber = (HiddenField)e.Item.FindControl("hdnWoundNumber");
            HiddenField hdnWoundType = (HiddenField)e.Item.FindControl("hdnWoundType");
            HiddenField hdnWoundLocation = (HiddenField)e.Item.FindControl("hdnWoundLocation");
            HiddenField hdnDurationOfWound = (HiddenField)e.Item.FindControl("hdnDurationOfWound");

            Label lblWoundNameTxt = (Label)e.Item.FindControl("lblWoundNameTxt");
            Label lblResultOfAccidentTxt = (Label)e.Item.FindControl("lblResultOfAccidentTxt");
            Label lblDateOfAccidentTxt = (Label)e.Item.FindControl("lblDateOfAccidentTxt");
            Label lblAccidentTypeTxt = (Label)e.Item.FindControl("lblAccidentTypeTxt");
            Label lblResponsiblePartyTxt = (Label)e.Item.FindControl("lblResponsiblePartyTxt");
            Label lblDurationOfWoundTxt = (Label)e.Item.FindControl("lblDurationOfWoundTxt");

            Label lblLengthTxt = (Label)e.Item.FindControl("lblLengthTxt");
            Label lblWidthTxt = (Label)e.Item.FindControl("lblWidthTxt");
            Label lblDepthTxt = (Label)e.Item.FindControl("lblDepthTxt");
            Label lblGradeStageThicknessTxt = (Label)e.Item.FindControl("lblGradeStageThicknessTxt");
            Label lblExudateAmountTxt = (Label)e.Item.FindControl("lblExudateAmountTxt");
            Label lblTunnelingTxt = (Label)e.Item.FindControl("lblTunnelingTxt");
            Label lblUnderminingTxt = (Label)e.Item.FindControl("lblUnderminingTxt");
            Label lblDebridementPerformedTxt = (Label)e.Item.FindControl("lblDebridementPerformedTxt");
            Label lblDebridementTypeTxt = (Label)e.Item.FindControl("lblDebridementTypeTxt");
            Label lblDebridementDateTxt = (Label)e.Item.FindControl("lblDebridementDateTxt");

            Label lblWoundName = (Label)e.Item.FindControl("lblWoundName");
            Label lblDurationOfWound = (Label)e.Item.FindControl("lblDurationOfWound");
            Label lblResultOfAccident = (Label)e.Item.FindControl("lblResultOfAccident");
            Label lblDateOfAccident = (Label)e.Item.FindControl("lblDateOfAccident");
            Label lblAccidentType = (Label)e.Item.FindControl("lblAccidentType");
            Label lblResponsibleParty = (Label)e.Item.FindControl("lblResponsibleParty");

            Label lblLength = (Label)e.Item.FindControl("lblLength");
            Label lblWidth = (Label)e.Item.FindControl("lblWidth");
            Label lblDepth = (Label)e.Item.FindControl("lblDepth");
            Label lblGradeStageThickness = (Label)e.Item.FindControl("lblGradeStageThickness");
            Label lblExudateAmount = (Label)e.Item.FindControl("lblExudateAmount");
            Label lblTunneling = (Label)e.Item.FindControl("lblTunneling");
            Label lblUndermining = (Label)e.Item.FindControl("lblUndermining");
            Label lblDebridementPerformed = (Label)e.Item.FindControl("lblDebridementPerformed");
            Label lblDebridementType = (Label)e.Item.FindControl("lblDebridementType");
            Label lblDebridementDate = (Label)e.Item.FindControl("lblDebridementDate");


            trWound.Attributes.Add("WNDID", skinSubWound.WoundDocumentID.ToString());
            hdnWoundDocumentID.Value = skinSubWound.WoundDocumentID.ToString();
            hdnWoundNumber.Value = skinSubWound.WoundNumber.ToString();
            hdnWoundType.Value = skinSubWound.WoundType.ToString();
            hdnWoundLocation.Value = skinSubWound.WoundLocation.ToString();
            hdnDurationOfWound.Value = skinSubWound.DurationOfWound.ToString();

            lblWoundName.Text = "Wound #" + skinSubWound.WoundNumber + " - " + skinSubWound.WoundType + ", " + skinSubWound.WoundLocation;

            if (IVVendorProperties == null)
            {
                propertiesHelper((HtmlTableRow)lblDurationOfWound.Parent.Parent, lblDurationOfWoundTxt, lblDurationOfWound, OrderVendorProperties.WoundInformation.DurationOfWound, skinSubWound.DurationOfWound.ToString());

                if (skinSubWound.ResultOfAccident.HasValue)
                    propertiesHelper((HtmlTableRow)lblResultOfAccidentTxt.Parent.Parent, lblResultOfAccidentTxt, lblResultOfAccident, OrderVendorProperties.WoundInformation.ResultOfAccident, skinSubWound.ResultOfAccident.Value ? "Yes" : "No");
                else
                    propertiesHelper((HtmlTableRow)lblResultOfAccidentTxt.Parent.Parent, lblResultOfAccidentTxt, lblResultOfAccident, OrderVendorProperties.WoundInformation.ResultOfAccident, "");

                if (skinSubWound.ResultOfAccident.HasValue && skinSubWound.ResultOfAccident.Value)
                {
                    if (skinSubWound.DateOfAccident.HasValue)
                        propertiesHelper((HtmlTableRow)lblDateOfAccidentTxt.Parent.Parent, lblDateOfAccidentTxt, lblDateOfAccident, OrderVendorProperties.WoundInformation.DateOfAccident, skinSubWound.DateOfAccident.ToShortDateString());
                    else
                        propertiesHelper((HtmlTableRow)lblDateOfAccidentTxt.Parent.Parent, lblDateOfAccidentTxt, lblDateOfAccident, OrderVendorProperties.WoundInformation.DateOfAccident, "");
                    propertiesHelper((HtmlTableRow)lblAccidentTypeTxt.Parent.Parent, lblAccidentTypeTxt, lblAccidentType, OrderVendorProperties.WoundInformation.AccidentType, skinSubWound.AccidentType);
                    propertiesHelper((HtmlTableRow)lblResponsiblePartyTxt.Parent.Parent, lblResponsiblePartyTxt, lblResponsibleParty, OrderVendorProperties.WoundInformation.ResponsibleParty, skinSubWound.ResponsibleParty);
                }
                else
                {
                    lblDateOfAccidentTxt.Parent.Parent.Visible = false;
                    lblAccidentTypeTxt.Parent.Parent.Visible = false;
                    lblResponsiblePartyTxt.Parent.Parent.Visible = false;
                }
                propertiesHelper((HtmlTableRow)lblLengthTxt.Parent.Parent, lblLengthTxt, lblLength, OrderVendorProperties.WoundInformation.Length, skinSubWound.Length);
                propertiesHelper((HtmlTableRow)lblWidthTxt.Parent.Parent, lblWidthTxt, lblWidth, OrderVendorProperties.WoundInformation.Width, skinSubWound.Width);
                propertiesHelper((HtmlTableRow)lblDepthTxt.Parent.Parent, lblDepthTxt, lblDepth, OrderVendorProperties.WoundInformation.Depth, skinSubWound.Depth);
                propertiesHelper((HtmlTableRow)lblGradeStageThicknessTxt.Parent.Parent, lblGradeStageThicknessTxt, lblGradeStageThickness, OrderVendorProperties.WoundInformation.GradeStageThickness, skinSubWound.GradeStageThickness);
                propertiesHelper((HtmlTableRow)lblExudateAmount.Parent.Parent, lblExudateAmountTxt, lblExudateAmount, OrderVendorProperties.WoundInformation.ExudateAmount, skinSubWound.ExudateAmount);
                propertiesHelper((HtmlTableRow)lblTunneling.Parent.Parent, lblTunnelingTxt, lblTunneling, OrderVendorProperties.WoundInformation.Tunneling, skinSubWound.Tunneling);
                propertiesHelper((HtmlTableRow)lblUndermining.Parent.Parent, lblUnderminingTxt, lblUndermining, OrderVendorProperties.WoundInformation.Undermining, skinSubWound.Undermining);
                propertiesHelper((HtmlTableRow)lblDebridementPerformed.Parent.Parent, lblDebridementPerformedTxt, lblDebridementPerformed, OrderVendorProperties.WoundInformation.DebridementPerformed, skinSubWound.DebridementPerformed);
                propertiesHelper((HtmlTableRow)lblDebridementType.Parent.Parent, lblDebridementTypeTxt, lblDebridementType, OrderVendorProperties.WoundInformation.DebridementType, skinSubWound.DebridementType);
                propertiesHelper((HtmlTableRow)lblDebridementDate.Parent.Parent, lblDebridementDateTxt, lblDebridementDate, OrderVendorProperties.WoundInformation.DebridementDate, Formatting.NullableDateTimeToString(skinSubWound.DebridementDate));                

            }
            else
            {
                propertiesHelper((HtmlTableRow)lblDurationOfWound.Parent.Parent, lblDurationOfWoundTxt, lblDurationOfWound, IVVendorProperties.WoundInformation.DurationOfWound, skinSubWound.DurationOfWound.ToString());

                if (skinSubWound.ResultOfAccident.HasValue)
                    propertiesHelper((HtmlTableRow)lblResultOfAccidentTxt.Parent.Parent, lblResultOfAccidentTxt, lblResultOfAccident, IVVendorProperties.WoundInformation.ResultOfAccident, skinSubWound.ResultOfAccident.Value ? "Yes" : "No");
                else
                    propertiesHelper((HtmlTableRow)lblResultOfAccidentTxt.Parent.Parent, lblResultOfAccidentTxt, lblResultOfAccident, IVVendorProperties.WoundInformation.ResultOfAccident, "");

                if (skinSubWound.ResultOfAccident.HasValue && skinSubWound.ResultOfAccident.Value)
                {
                    if (skinSubWound.DateOfAccident.HasValue)
                        propertiesHelper((HtmlTableRow)lblDateOfAccidentTxt.Parent.Parent, lblDateOfAccidentTxt, lblDateOfAccident, IVVendorProperties.WoundInformation.DateOfAccident, skinSubWound.DateOfAccident.ToShortDateString());
                    else
                        propertiesHelper((HtmlTableRow)lblDateOfAccidentTxt.Parent.Parent, lblDateOfAccidentTxt, lblDateOfAccident, IVVendorProperties.WoundInformation.DateOfAccident, "");
                    propertiesHelper((HtmlTableRow)lblAccidentTypeTxt.Parent.Parent, lblAccidentTypeTxt, lblAccidentType, IVVendorProperties.WoundInformation.AccidentType, skinSubWound.AccidentType);
                    propertiesHelper((HtmlTableRow)lblResponsiblePartyTxt.Parent.Parent, lblResponsiblePartyTxt, lblResponsibleParty, IVVendorProperties.WoundInformation.ResponsibleParty, skinSubWound.ResponsibleParty);

                }
                else
                {
                    lblDateOfAccidentTxt.Parent.Parent.Visible = false;
                    lblAccidentTypeTxt.Parent.Parent.Visible = false;
                    lblResponsiblePartyTxt.Parent.Parent.Visible = false;
                }
                propertiesHelper((HtmlTableRow)lblLengthTxt.Parent.Parent, lblLengthTxt, lblLength, IVVendorProperties.WoundInformation.Length, skinSubWound.Length);
                propertiesHelper((HtmlTableRow)lblWidthTxt.Parent.Parent, lblWidthTxt, lblWidth, IVVendorProperties.WoundInformation.Width, skinSubWound.Width);
                propertiesHelper((HtmlTableRow)lblDepthTxt.Parent.Parent, lblDepthTxt, lblDepth, IVVendorProperties.WoundInformation.Depth, skinSubWound.Depth);
                propertiesHelper((HtmlTableRow)lblGradeStageThicknessTxt.Parent.Parent, lblGradeStageThicknessTxt, lblGradeStageThickness, IVVendorProperties.WoundInformation.GradeStageThickness, skinSubWound.GradeStageThickness);
                propertiesHelper((HtmlTableRow)lblExudateAmount.Parent.Parent, lblExudateAmountTxt, lblExudateAmount, IVVendorProperties.WoundInformation.ExudateAmount, skinSubWound.ExudateAmount);
                propertiesHelper((HtmlTableRow)lblTunneling.Parent.Parent, lblTunnelingTxt, lblTunneling, IVVendorProperties.WoundInformation.Tunneling, skinSubWound.Tunneling);
                propertiesHelper((HtmlTableRow)lblUndermining.Parent.Parent, lblUnderminingTxt, lblUndermining, IVVendorProperties.WoundInformation.Undermining, skinSubWound.Undermining);
                propertiesHelper((HtmlTableRow)lblDebridementPerformed.Parent.Parent, lblDebridementPerformedTxt, lblDebridementPerformed, IVVendorProperties.WoundInformation.DebridementPerformed, skinSubWound.DebridementPerformed);
                propertiesHelper((HtmlTableRow)lblDebridementType.Parent.Parent, lblDebridementTypeTxt, lblDebridementType, IVVendorProperties.WoundInformation.DebridementType, skinSubWound.DebridementType);
                propertiesHelper((HtmlTableRow)lblDebridementDate.Parent.Parent, lblDebridementDateTxt, lblDebridementDate, IVVendorProperties.WoundInformation.DebridementDate, Formatting.NullableDateTimeToString(skinSubWound.DebridementDate));                
            }
        }
    }

    // Wound Section 

    protected void rptWoundInformation_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            SkinSubstituteIVWound skinSubWound = (SkinSubstituteIVWound)e.Item.DataItem;

            HtmlTableRow trWound = (HtmlTableRow)e.Item.FindControl("trWound");
            HiddenField hdnWoundDocumentID = (HiddenField)e.Item.FindControl("hdnWoundDocumentID");
            HiddenField hdnWoundNumber = (HiddenField)e.Item.FindControl("hdnWoundNumber");
            HiddenField hdnWoundType = (HiddenField)e.Item.FindControl("hdnWoundType");
            HiddenField hdnWoundLocation = (HiddenField)e.Item.FindControl("hdnWoundLocation");

            Label lblWoundNameTxt = (Label)e.Item.FindControl("lblWoundNameTxt");
            Label lblDateAcquiredTxt = (Label)e.Item.FindControl("lblDateAcquiredTxt");
            Label lblLengthTxt = (Label)e.Item.FindControl("lblLengthTxt");
            Label lblWidthTxt = (Label)e.Item.FindControl("lblWidthTxt");
            Label lblDepthTxt = (Label)e.Item.FindControl("lblDepthTxt");
            Label lblAreaTxt = (Label)e.Item.FindControl("lblAreaTxt");
            Label lblVolumeTxt = (Label)e.Item.FindControl("lblVolumeTxt");
            Label lblWoundStatusTxt = (Label)e.Item.FindControl("lblWoundStatusTxt");
            Label lblGradeStageThicknessTxt = (Label)e.Item.FindControl("lblGradeStageThicknessTxt");

            Label lblWoundlocationTxt = (Label)e.Item.FindControl("lblWoundlocationTxt");
            Label lblWoundTypeTxt = (Label)e.Item.FindControl("lblWoundTypeTxt");
            Label lblWoundlocation = (Label)e.Item.FindControl("lblWoundlocation");
            Label lblWoundType = (Label)e.Item.FindControl("lblWoundType");


            Label lblWoundName = (Label)e.Item.FindControl("lblWoundName");
            Label lblDateAcquired = (Label)e.Item.FindControl("lblDateAcquired");
            Label lblLength = (Label)e.Item.FindControl("lblLength");
            Label lblWidth = (Label)e.Item.FindControl("lblWidth");
            Label lblDepth = (Label)e.Item.FindControl("lblDepth");
            Label lblArea = (Label)e.Item.FindControl("lblArea");
            Label lblVolume = (Label)e.Item.FindControl("lblVolume");
            Label lblWoundStatus = (Label)e.Item.FindControl("lblWoundStatus");
            Label lblGradeStageThickness = (Label)e.Item.FindControl("lblGradeStageThickness");

            trWound.Attributes.Add("WNDID", skinSubWound.WoundDocumentID.ToString());
            hdnWoundDocumentID.Value = skinSubWound.WoundDocumentID.ToString();
            hdnWoundNumber.Value = skinSubWound.WoundNumber.ToString();
            hdnWoundType.Value = skinSubWound.WoundType.ToString();
            hdnWoundLocation.Value = skinSubWound.WoundLocation.ToString();

            lblWoundName.Text = "Wound #" + skinSubWound.WoundNumber + " - " + skinSubWound.WoundType + ", " + skinSubWound.WoundLocation;

            if (IVVendorProperties == null)
            {
                propertiesHelper((HtmlTableRow)lblDateAcquiredTxt.Parent.Parent, lblDateAcquiredTxt, lblDateAcquired, OrderVendorProperties.WoundInformation.DateAcquired, skinSubWound.DateAcquired.HasValue ? skinSubWound.DateAcquired.Value.ToString(Formatting.DateFormat) : null);
                propertiesHelper((HtmlTableRow)lblLengthTxt.Parent.Parent, lblLengthTxt, lblLength, OrderVendorProperties.WoundInformation.Length, skinSubWound.Length);
                propertiesHelper((HtmlTableRow)lblWidthTxt.Parent.Parent, lblWidthTxt, lblWidth, OrderVendorProperties.WoundInformation.Width, skinSubWound.Width);
                propertiesHelper((HtmlTableRow)lblDepthTxt.Parent.Parent, lblDepthTxt, lblDepth, OrderVendorProperties.WoundInformation.Depth, skinSubWound.Depth);
                propertiesHelper((HtmlTableRow)lblAreaTxt.Parent.Parent, lblAreaTxt, lblArea, OrderVendorProperties.WoundInformation.Area, skinSubWound.Area);
                propertiesHelper((HtmlTableRow)lblVolumeTxt.Parent.Parent, lblVolumeTxt, lblVolume, OrderVendorProperties.WoundInformation.Volume, skinSubWound.Volume);

                propertiesHelper((HtmlTableRow)lblWoundlocationTxt.Parent.Parent, lblWoundlocationTxt, lblWoundlocation, OrderVendorProperties.WoundInformation.WoundLocation, skinSubWound.WoundLocation);
                propertiesHelper((HtmlTableRow)lblWoundTypeTxt.Parent.Parent, lblWoundTypeTxt, lblWoundType, OrderVendorProperties.WoundInformation.WoundType, skinSubWound.WoundType);

            }
            else
            {
                propertiesHelper((HtmlTableRow)lblDateAcquiredTxt.Parent.Parent, lblDateAcquiredTxt, lblDateAcquired, IVVendorProperties.WoundInformation.DateAcquired, skinSubWound.DateAcquired.HasValue ? skinSubWound.DateAcquired.Value.ToString(Formatting.DateFormat) : null);
                propertiesHelper((HtmlTableRow)lblLengthTxt.Parent.Parent, lblLengthTxt, lblLength, IVVendorProperties.WoundInformation.Length, skinSubWound.Length);
                propertiesHelper((HtmlTableRow)lblWidthTxt.Parent.Parent, lblWidthTxt, lblWidth, IVVendorProperties.WoundInformation.Width, skinSubWound.Width);
                propertiesHelper((HtmlTableRow)lblDepthTxt.Parent.Parent, lblDepthTxt, lblDepth, IVVendorProperties.WoundInformation.Depth, skinSubWound.Depth);
                propertiesHelper((HtmlTableRow)lblAreaTxt.Parent.Parent, lblAreaTxt, lblArea, IVVendorProperties.WoundInformation.Area, skinSubWound.Area);
                propertiesHelper((HtmlTableRow)lblVolumeTxt.Parent.Parent, lblVolumeTxt, lblVolume, IVVendorProperties.WoundInformation.Volume, skinSubWound.Volume);
                propertiesHelper((HtmlTableRow)lblWoundlocationTxt.Parent.Parent, lblWoundlocationTxt, lblWoundlocation, IVVendorProperties.WoundInformation.WoundLocation, skinSubWound.WoundLocation);
                propertiesHelper((HtmlTableRow)lblWoundTypeTxt.Parent.Parent, lblWoundTypeTxt, lblWoundType, IVVendorProperties.WoundInformation.WoundType, skinSubWound.WoundType);
                propertiesHelper((HtmlTableRow)lblWoundStatusTxt.Parent.Parent, lblWoundStatusTxt, lblWoundStatus, IVVendorProperties.WoundInformation.WoundStatus, skinSubWound.WoundStatus);
                propertiesHelper((HtmlTableRow)lblGradeStageThicknessTxt.Parent.Parent, lblGradeStageThicknessTxt, lblGradeStageThickness, IVVendorProperties.WoundInformation.GradeStageThickness, skinSubWound.GradeStageThickness);
            }

            string MeasurementUnit = this.CurrentFacility.Settings.UseCentimeters ? "cm" : "mm";
            lblLengthTxt.Text += " (" + MeasurementUnit + "):";
            lblWidthTxt.Text += " (" + MeasurementUnit + "):";
            lblDepthTxt.Text += " (" + MeasurementUnit + "):";
            lblAreaTxt.Text += " (sq " + MeasurementUnit + "):";
            lblVolumeTxt.Text += " (" + MeasurementUnit + "\xB3):";
        }
    }


    //research section
    protected void rptResearchWoundInfo_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            SkinSubstituteIVWound skinSubWound = (SkinSubstituteIVWound)e.Item.DataItem;

            HtmlTableRow trWound = (HtmlTableRow)e.Item.FindControl("trResearchWound");
            HiddenField hdnWoundDocumentID = (HiddenField)e.Item.FindControl("hdnResearchWoundDocumentID");
            HiddenField hdnWoundNumber = (HiddenField)e.Item.FindControl("hdnResearchWoundNumber");
            HiddenField hdnWoundType = (HiddenField)e.Item.FindControl("hdnResearchWoundType");
            HiddenField hdnWoundLocation = (HiddenField)e.Item.FindControl("hdnResearchWoundLocation");

            //Add multiple fields?
            HiddenField hdnWoundTunnelingList = (HiddenField)e.Item.FindControl("hdnResearchTunnelingList");
            HiddenField hdnWoundUnderminingList = (HiddenField)e.Item.FindControl("hdnResearchUnderminingList");

            Label lblWoundNameTxt = (Label)e.Item.FindControl("lblResearchWoundNameTxt");

            Label lblResultOfAccidentTxt = (Label)e.Item.FindControl("lblResultOfResearchAccidentTxt");
            Label lblDateOfAccidentTxt = (Label)e.Item.FindControl("lblDateOfResearchAccidentTxt");
            Label lblAccidentTypeTxt = (Label)e.Item.FindControl("lblResearchAccidentTypeTxt");
            Label lblResponsiblePartyTxt = (Label)e.Item.FindControl("lblResearchResponsiblePartyTxt");

            Label lblDurationOfWoundTxt = (Label)e.Item.FindControl("lblResearchDurationOfWoundTxt");
            Label lblLengthTxt = (Label)e.Item.FindControl("lblResearchLengthTxt");
            Label lblWidthTxt = (Label)e.Item.FindControl("lblResearchWidthTxt");
            Label lblDepthTxt = (Label)e.Item.FindControl("lblResearchDepthTxt");
            Label lblGradeStageThicknessTxt = (Label)e.Item.FindControl("lblResearchGradeStageThicknessTxt");
            Label lblExudateAmountTxt = (Label)e.Item.FindControl("lblResearchExudateAmountTxt");
            Label lblTunnelingTxt = (Label)e.Item.FindControl("lblResearchTunnelingTxt");
            Label lblUnderminingTxt = (Label)e.Item.FindControl("lblResearchUnderminingTxt");
            Label lblDebridementPerformedTxt = (Label)e.Item.FindControl("lblResearchDebridementPerformedTxt");
            Label lblDebridementTypeTxt = (Label)e.Item.FindControl("lblResearchDebridementTypeTxt");
            Label lblDebridementDateTxt = (Label)e.Item.FindControl("lblResearchDebridementDateTxt");

            Label lblWoundName = (Label)e.Item.FindControl("lblResearchWoundName");
            Label lblDurationOfWound = (Label)e.Item.FindControl("lblDurationOfResearchWound");
            Label lblResultOfAccident = (Label)e.Item.FindControl("lblResultOfResearchAccident");
            Label lblDateOfAccident = (Label)e.Item.FindControl("lblDateOfResearchAccident");
            Label lblAccidentType = (Label)e.Item.FindControl("lblResearchAccidentType");
            Label lblResponsibleParty = (Label)e.Item.FindControl("lblResearchResponsibleParty");

            Label lblLength = (Label)e.Item.FindControl("lblResearchLength");
            Label lblWidth = (Label)e.Item.FindControl("lblResearchWidth");
            Label lblDepth = (Label)e.Item.FindControl("lblResearchDepth");
            Label lblGradeStageThickness = (Label)e.Item.FindControl("lblResearchGradeStageThickness");
            Label lblExudateAmount = (Label)e.Item.FindControl("lblResearchExudateAmount");
            Label lblTunneling = (Label)e.Item.FindControl("lblResearchTunneling");
            Label lblUndermining = (Label)e.Item.FindControl("lblResearchUndermining");
            Label lblDebridementPerformed = (Label)e.Item.FindControl("lblResearchDebridementPerformed");
            Label lblDebridementType = (Label)e.Item.FindControl("lblResearchDebridementType");
            Label lblDebridementDate = (Label)e.Item.FindControl("lblResearchDebridementDate");

            trWound.Attributes.Add("WNDID", skinSubWound.WoundDocumentID.ToString());
            hdnWoundDocumentID.Value = skinSubWound.WoundDocumentID.ToString();
            hdnWoundNumber.Value = skinSubWound.WoundNumber.ToString();
            hdnWoundType.Value = skinSubWound.WoundType.ToString();
            hdnWoundLocation.Value = skinSubWound.WoundLocation.ToString();

            hdnWoundTunnelingList.Value = skinSubWound.TunnelingLocations.ToJSON();
            hdnWoundUnderminingList.Value = skinSubWound.UnderminingLocations.ToJSON();

            lblWoundName.Text = "Wound #" + skinSubWound.WoundNumber + " - " + skinSubWound.WoundType + ", " + skinSubWound.WoundLocation;

            if (IVVendorProperties == null)
            {
                propertiesHelper((HtmlTableRow)lblDurationOfWound.Parent.Parent, lblDurationOfWoundTxt, lblDurationOfWound, OrderVendorProperties.WoundInformation.DurationOfWound, skinSubWound.DurationOfWound.ToString());

                if (skinSubWound.ResultOfAccident.HasValue)
                    propertiesHelper((HtmlTableRow)lblResultOfAccidentTxt.Parent.Parent, lblResultOfAccidentTxt, lblResultOfAccident, OrderVendorProperties.WoundInformation.ResultOfAccident, skinSubWound.ResultOfAccident.Value ? "Yes" : "No");
                else
                    propertiesHelper((HtmlTableRow)lblResultOfAccidentTxt.Parent.Parent, lblResultOfAccidentTxt, lblResultOfAccident, OrderVendorProperties.WoundInformation.ResultOfAccident, "");

                if (skinSubWound.ResultOfAccident.HasValue && skinSubWound.ResultOfAccident.Value)
                {
                    if (skinSubWound.DateOfAccident.HasValue)
                        propertiesHelper((HtmlTableRow)lblDateOfAccidentTxt.Parent.Parent, lblDateOfAccidentTxt, lblDateOfAccident, OrderVendorProperties.WoundInformation.DateOfAccident, skinSubWound.DateOfAccident.ToShortDateString());
                    else
                        propertiesHelper((HtmlTableRow)lblDateOfAccidentTxt.Parent.Parent, lblDateOfAccidentTxt, lblDateOfAccident, OrderVendorProperties.WoundInformation.DateOfAccident, "");
                    propertiesHelper((HtmlTableRow)lblAccidentTypeTxt.Parent.Parent, lblAccidentTypeTxt, lblAccidentType, OrderVendorProperties.WoundInformation.AccidentType, skinSubWound.AccidentType);
                    propertiesHelper((HtmlTableRow)lblResponsiblePartyTxt.Parent.Parent, lblResponsiblePartyTxt, lblResponsibleParty, OrderVendorProperties.WoundInformation.ResponsibleParty, skinSubWound.ResponsibleParty);
                }
                else
                {
                    lblDateOfAccidentTxt.Parent.Parent.Visible = false;
                    lblAccidentTypeTxt.Parent.Parent.Visible = false;
                    lblResponsiblePartyTxt.Parent.Parent.Visible = false;
                }
                propertiesHelper((HtmlTableRow)lblLengthTxt.Parent.Parent, lblLengthTxt, lblLength, OrderVendorProperties.WoundInformation.Length, skinSubWound.Length);
                propertiesHelper((HtmlTableRow)lblWidthTxt.Parent.Parent, lblWidthTxt, lblWidth, OrderVendorProperties.WoundInformation.Width, skinSubWound.Width);
                propertiesHelper((HtmlTableRow)lblDepthTxt.Parent.Parent, lblDepthTxt, lblDepth, OrderVendorProperties.WoundInformation.Depth, skinSubWound.Depth);
                propertiesHelper((HtmlTableRow)lblGradeStageThicknessTxt.Parent.Parent, lblGradeStageThicknessTxt, lblGradeStageThickness, OrderVendorProperties.WoundInformation.GradeStageThickness, skinSubWound.GradeStageThickness);
                propertiesHelper((HtmlTableRow)lblExudateAmount.Parent.Parent, lblExudateAmountTxt, lblExudateAmount, OrderVendorProperties.WoundInformation.ExudateAmount, skinSubWound.ExudateAmount);
                propertiesHelper((HtmlTableRow)lblTunneling.Parent.Parent, lblTunnelingTxt, lblTunneling, OrderVendorProperties.WoundInformation.Tunneling, skinSubWound.Tunneling);
                propertiesHelper((HtmlTableRow)lblUndermining.Parent.Parent, lblUnderminingTxt, lblUndermining, OrderVendorProperties.WoundInformation.Undermining, skinSubWound.Undermining);
                propertiesHelper((HtmlTableRow)lblDebridementPerformed.Parent.Parent, lblDebridementPerformedTxt, lblDebridementPerformed, OrderVendorProperties.WoundInformation.DebridementPerformed, skinSubWound.DebridementPerformed);
                propertiesHelper((HtmlTableRow)lblDebridementType.Parent.Parent, lblDebridementTypeTxt, lblDebridementType, OrderVendorProperties.WoundInformation.DebridementType, skinSubWound.DebridementType);
                propertiesHelper((HtmlTableRow)lblDebridementDate.Parent.Parent, lblDebridementDateTxt, lblDebridementDate, OrderVendorProperties.WoundInformation.DebridementDate, Formatting.NullableDateTimeToString(skinSubWound.DebridementDate));
                propertiesHelper((HtmlTableRow)lblDebridementDate.Parent.Parent, lblDebridementDateTxt, lblDebridementDate, OrderVendorProperties.WoundInformation.DebridementDate, Formatting.NullableDateTimeToString(skinSubWound.DebridementDate));
            }
            else
            {
                propertiesHelper((HtmlTableRow)lblDurationOfWound.Parent.Parent, lblDurationOfWoundTxt, lblDurationOfWound, IVVendorProperties.WoundInformation.DurationOfWound, skinSubWound.DurationOfWound.ToString());

                if (skinSubWound.ResultOfAccident.HasValue)
                    propertiesHelper((HtmlTableRow)lblResultOfAccidentTxt.Parent.Parent, lblResultOfAccidentTxt, lblResultOfAccident, IVVendorProperties.WoundInformation.ResultOfAccident, skinSubWound.ResultOfAccident.Value ? "Yes" : "No");
                else
                    propertiesHelper((HtmlTableRow)lblResultOfAccidentTxt.Parent.Parent, lblResultOfAccidentTxt, lblResultOfAccident, IVVendorProperties.WoundInformation.ResultOfAccident, "");

                if (skinSubWound.ResultOfAccident.HasValue && skinSubWound.ResultOfAccident.Value)
                {
                    if (skinSubWound.DateOfAccident.HasValue)
                        propertiesHelper((HtmlTableRow)lblDateOfAccidentTxt.Parent.Parent, lblDateOfAccidentTxt, lblDateOfAccident, IVVendorProperties.WoundInformation.DateOfAccident, skinSubWound.DateOfAccident.ToShortDateString());
                    else
                        propertiesHelper((HtmlTableRow)lblDateOfAccidentTxt.Parent.Parent, lblDateOfAccidentTxt, lblDateOfAccident, IVVendorProperties.WoundInformation.DateOfAccident, "");
                    propertiesHelper((HtmlTableRow)lblAccidentTypeTxt.Parent.Parent, lblAccidentTypeTxt, lblAccidentType, IVVendorProperties.WoundInformation.AccidentType, skinSubWound.AccidentType);
                    propertiesHelper((HtmlTableRow)lblResponsiblePartyTxt.Parent.Parent, lblResponsiblePartyTxt, lblResponsibleParty, IVVendorProperties.WoundInformation.ResponsibleParty, skinSubWound.ResponsibleParty);

                }
                else
                {
                    lblDateOfAccidentTxt.Parent.Parent.Visible = false;
                    lblAccidentTypeTxt.Parent.Parent.Visible = false;
                    lblResponsiblePartyTxt.Parent.Parent.Visible = false;
                }
                propertiesHelper((HtmlTableRow)lblLengthTxt.Parent.Parent, lblLengthTxt, lblLength, IVVendorProperties.WoundInformation.Length, skinSubWound.Length);
                propertiesHelper((HtmlTableRow)lblWidthTxt.Parent.Parent, lblWidthTxt, lblWidth, IVVendorProperties.WoundInformation.Width, skinSubWound.Width);
                propertiesHelper((HtmlTableRow)lblDepthTxt.Parent.Parent, lblDepthTxt, lblDepth, IVVendorProperties.WoundInformation.Depth, skinSubWound.Depth);
                propertiesHelper((HtmlTableRow)lblGradeStageThicknessTxt.Parent.Parent, lblGradeStageThicknessTxt, lblGradeStageThickness, IVVendorProperties.WoundInformation.GradeStageThickness, skinSubWound.GradeStageThickness);
                propertiesHelper((HtmlTableRow)lblExudateAmount.Parent.Parent, lblExudateAmountTxt, lblExudateAmount, IVVendorProperties.WoundInformation.ExudateAmount, skinSubWound.ExudateAmount);
                propertiesHelper((HtmlTableRow)lblTunneling.Parent.Parent, lblTunnelingTxt, lblTunneling, IVVendorProperties.WoundInformation.Tunneling, skinSubWound.Tunneling);
                propertiesHelper((HtmlTableRow)lblUndermining.Parent.Parent, lblUnderminingTxt, lblUndermining, IVVendorProperties.WoundInformation.Undermining, skinSubWound.Undermining);
                propertiesHelper((HtmlTableRow)lblDebridementPerformed.Parent.Parent, lblDebridementPerformedTxt, lblDebridementPerformed, IVVendorProperties.WoundInformation.DebridementPerformed, skinSubWound.DebridementPerformed);
                propertiesHelper((HtmlTableRow)lblDebridementType.Parent.Parent, lblDebridementTypeTxt, lblDebridementType, IVVendorProperties.WoundInformation.DebridementType, skinSubWound.DebridementType);
                propertiesHelper((HtmlTableRow)lblDebridementDate.Parent.Parent, lblDebridementDateTxt, lblDebridementDate, IVVendorProperties.WoundInformation.DebridementDate, Formatting.NullableDateTimeToString(skinSubWound.DebridementDate));
            }
        }
    }

    protected void rptQVWoundListDiv_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            SkinSubstituteIVWound skinSubWound = (SkinSubstituteIVWound)e.Item.DataItem;

            HtmlInputCheckBox chkWound = (HtmlInputCheckBox)e.Item.FindControl("chkWound");
            Label lblWound = (Label)e.Item.FindControl("lblWound");
            Label lblTheraSkinWound = (Label)e.Item.FindControl("lblTheraSkinWound");
            HtmlAnchor lnkShowWound = (HtmlAnchor)e.Item.FindControl("lnkShowWound");

            lblWound.Text = "Wound #" + skinSubWound.WoundNumber + " - " + skinSubWound.WoundType + ", " + skinSubWound.WoundLocation;
            chkWound.Attributes.Add("woundText", Formatting.JSSafe("Wound #" + skinSubWound.WoundNumber + " - " + skinSubWound.WoundType + ", " + skinSubWound.WoundLocation));

            chkWound.ID += skinSubWound.WoundNumber.ToString();
            chkWound.Value = skinSubWound.WoundDocumentID.ToString();
            if (((IVVendorProperties != null && IVVendorProperties.DocumentType == "SkinSubstituteApligrafIVDocument") || (OrderVendorProperties != null && OrderVendorProperties.DocumentType == "SkinSubstituteApligrafOrderDocument"))
                && skinSubWound.WoundType == "Diabetic Ulcer" && skinSubWound.WoundLocation.Contains("Foot"))
            {
                chkWound.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", lblDFUWarning.ClientID);
                chkWound.Attributes["onclick"] += String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", lblICD10DFUWarning.ClientID);
            }

            if (selectedWoundDocumentIDs.Contains(skinSubWound.WoundDocumentID.Value))
                chkWound.Checked = true;

            if ((IVVendorProperties != null && IVVendorProperties.ProductName != "TheraSkin") || (OrderVendorProperties != null && OrderVendorProperties.ProductName != "TheraSkin"))
                lnkShowWound.Attributes["onclick"] = "HandleShowQVWoundClicked(" + chkWound.Value + ");";
            else
            {
                lnkShowWound.Visible = false;
                lblTheraSkinWound.Text = lblWound.Text;
            }
        }
    }

    // Wound Information 


    protected void rptWoundInformationWoundList_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            SkinSubstituteIVWound skinSubWound = (SkinSubstituteIVWound)e.Item.DataItem;
            HtmlInputCheckBox chkWound = (HtmlInputCheckBox)e.Item.FindControl("chkWound");
            Label lblWound = (Label)e.Item.FindControl("lblWound");
            Label lblTheraSkinWound = (Label)e.Item.FindControl("lblTheraSkinWound");
            HtmlAnchor lnkShowWound = (HtmlAnchor)e.Item.FindControl("lnkShowWound");
            Label lblWoundICD10Primary = (Label)e.Item.FindControl("lblWoundICD10Primary");
            Label lblWoundICD10Secondary = (Label)e.Item.FindControl("lblWoundICD10Secondary");
            HtmlTableRow trWoundICD10PrimaryCode = (HtmlTableRow)e.Item.FindControl("trWoundICD10PrimaryCode");
            HtmlTableRow trWoundICD10SecondaryCode = (HtmlTableRow)e.Item.FindControl("trWoundICD10SecondaryCode");
            Label lblWoundICD10Primaryshow = (Label)e.Item.FindControl("lblWoundICD10Primaryshow");
            Label lblWoundICD10Secondaryshow = (Label)e.Item.FindControl("lblWoundICD10Secondaryshow");
            HtmlSelect ddlWoundTreatmentSkinSubstitute = (HtmlSelect)e.Item.FindControl("ddlWoundTreatmentSkinSubstitute");
            HtmlTableRow trWoundTreatmentSkinSubstitute = (HtmlTableRow)e.Item.FindControl("trWoundTreatmentSkinSubstitute");
            HtmlTableRow trWoundInformationWoundQuestion = (HtmlTableRow)e.Item.FindControl("trWoundInformationWoundQuestion");
            DropDownList ddlWoundICD10PrimaryCode = (DropDownList)e.Item.FindControl("ddlWoundICD10PrimaryCode");
            DropDownList ddlWoundICD10SecondaryCode = (DropDownList)e.Item.FindControl("ddlWoundICD10SecondaryCode");
            HtmlTableRow trSkinSubstituteProductsUsed = (HtmlTableRow)e.Item.FindControl("trSkinSubstituteProductsUsed");
            HtmlTableRow trNumberOfPreviousApplications = (HtmlTableRow)e.Item.FindControl("trNumberOfPreviousApplications");
            HtmlInputText txtSkinSubstituteProductsUsed = (HtmlInputText)e.Item.FindControl("txtSkinSubstituteProductsUsed");
            HtmlInputText txtNumberOfPreviousApplications = (HtmlInputText)e.Item.FindControl("txtNumberOfPreviousApplications");
            HiddenField hdnWoundICD10Primary = (HiddenField)e.Item.FindControl("hdnWoundICD10Primary");
            HiddenField hdnWoundICD10Secondary = (HiddenField)e.Item.FindControl("hdnWoundICD10Secondary");
            HtmlAnchor lnkWoundICD10PrimaryRemove = (HtmlAnchor)e.Item.FindControl("lnkWoundICD10PrimaryRemove");
            HtmlAnchor lnkWoundICD10SecondaryRemove = (HtmlAnchor)e.Item.FindControl("lnkWoundICD10SecondaryRemove");
            HtmlInputText txtWoundOther = (HtmlInputText)e.Item.FindControl("txtWoundOther");
            HtmlTableRow trWoundOther = (HtmlTableRow)e.Item.FindControl("trWoundOther");
            HtmlSelect ddlWoundFreeOfInfection = (HtmlSelect)e.Item.FindControl("ddlWoundFreeOfInfection");
            HtmlTableRow trWoundFreeOfInfection = (HtmlTableRow)e.Item.FindControl("trWoundFreeOfInfection");

            NetHealth.WoundExpert.Controls.ICD10TextBox txtICD10MainSearch = (NetHealth.WoundExpert.Controls.ICD10TextBox)e.Item.FindControl("txtICD10MainSearch");
            txtICD10MainSearch.VisitDate = this.ApplicationContext.VisitDate.ToShortDateString();

            NetHealth.WoundExpert.Controls.ICD10TextBox txtICD10SecondarySearch = (NetHealth.WoundExpert.Controls.ICD10TextBox)e.Item.FindControl("txtICD10SecondarySearch");
            txtICD10SecondarySearch.VisitDate = this.ApplicationContext.VisitDate.ToShortDateString();

            lblWound.Text = "Wound #" + skinSubWound.WoundNumber + " - " + skinSubWound.WoundType + ", " + skinSubWound.WoundLocation;
            chkWound.Attributes.Add("woundText", Formatting.JSSafe("Wound #" + skinSubWound.WoundNumber + " - " + skinSubWound.WoundType + ", " + skinSubWound.WoundLocation));

            chkWound.ID += skinSubWound.WoundNumber.ToString();
            chkWound.Value = skinSubWound.WoundDocumentID.ToString();
            if (((IVVendorProperties != null && (IVVendorProperties.DocumentType == "SkinSubstituteOrganogenesisIVDocument" || IVVendorProperties.DocumentType == "SkinSubstituteMiMedxIVDocument" || IVVendorProperties.DocumentType == "SkinSubstituteSmithNephewIVDocument"))
                || (OrderVendorProperties != null && (OrderVendorProperties.DocumentType == "SkinSubstituteOrganogenesisIVDocument" || OrderVendorProperties.DocumentType == "SkinSubstituteMiMedxIVDocument" || OrderVendorProperties.DocumentType == "SkinSubstituteSmithNephewIVDocument")))
                && skinSubWound.WoundType == "Diabetic Ulcer" && skinSubWound.WoundLocation.Contains("Foot"))
            {
                chkWound.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", lblDFUWarning.ClientID);
                chkWound.Attributes["onclick"] += String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", lblICD10DFUWarning.ClientID);
                chkWound.Attributes["onclick"] += "ToggleItemFromCheckbox(" + chkWound.ClientID + ");";

            }

            txtSkinSubstituteProductsUsed.Attributes["onblur"] = String.Format("SetQuestionsData($(this.id)," + skinSubWound.WoundDocumentID.ToString() + ",'SkinSubstituteProductsUsed');");
            txtNumberOfPreviousApplications.Attributes["onblur"] = String.Format("SetQuestionsData($(this.id)," + skinSubWound.WoundDocumentID.ToString() + ", 'NumberOfPreviousApplications');");
            ddlWoundTreatmentSkinSubstitute.Attributes["onchange"] = String.Format("ToggleWoundTreatmentSkinSubstitute($(this)," + skinSubWound.WoundDocumentID.ToString() + ");");
            lnkWoundICD10PrimaryRemove.Attributes["onclick"] = String.Format("ClearWoundLabel($(this),'Primary');");
            lnkWoundICD10SecondaryRemove.Attributes["onclick"] = String.Format("ClearWoundLabel($(this),'Secondary');");
            txtWoundOther.Attributes["onblur"] = String.Format("SetQuestionsData($(this.id)," + skinSubWound.WoundDocumentID.ToString() + ", 'WoundOther');");
            ddlWoundFreeOfInfection.Attributes["onchange"] = String.Format("ToggleWoundFreeOfInfection($(this)," + skinSubWound.WoundDocumentID.ToString() + ");");

            if (ICD10CodeDescription.Count > 0)
            {
                txtICD10MainSearch.Visible = false;
                txtICD10SecondarySearch.Visible = false;
                ddlWoundICD10PrimaryCode.Visible = true;
                ddlWoundICD10SecondaryCode.Visible = true;

                if (ddlWoundICD10PrimaryCode.DataSource == null)
                {
                    ddlWoundICD10PrimaryCode.DataSource = ICD10CodeDescription;
                    ddlWoundICD10PrimaryCode.DataTextField = "Description";
                    ddlWoundICD10PrimaryCode.DataValueField = "ICD10Code";
                    ddlWoundICD10PrimaryCode.Width = new Unit("500px");
                    ddlWoundICD10PrimaryCode.Style.Add("text-overflow", "ellipsis");

                    int primarydiagnosisLength = ICD10CodeDescription.Count;

                    ddlWoundICD10PrimaryCode.DataBind();
                    for (int i = 0; i <= primarydiagnosisLength; i++)
                    {
                        if (ddlWoundICD10PrimaryCode.Items[i].Text.Length > 80)
                            ddlWoundICD10PrimaryCode.Items[i].Text = ddlWoundICD10PrimaryCode.Items[i].Text.Substring(0, 80) + "...";
                    }
                }
                if (ddlWoundICD10SecondaryCode.DataSource == null)
                {
                    ddlWoundICD10SecondaryCode.DataSource = ICD10CodeDescription;
                    ddlWoundICD10SecondaryCode.DataTextField = "Description";
                    ddlWoundICD10SecondaryCode.DataValueField = "ICD10Code";
                    ddlWoundICD10SecondaryCode.Width = new Unit("500px");
                    ddlWoundICD10SecondaryCode.Style.Add("text-overflow", "ellipsis");

                    int diagnosisLength = ICD10CodeDescription.Count;
                    ddlWoundICD10SecondaryCode.DataBind();
                    for (int i = 0; i <= diagnosisLength; i++)
                    {
                        if (ddlWoundICD10SecondaryCode.Items[i].Text.Length > 80)
                            ddlWoundICD10SecondaryCode.Items[i].Text = ddlWoundICD10SecondaryCode.Items[i].Text.Substring(0, 80) + "...";
                    }
                }

            }
            else
            {
                txtICD10MainSearch.Visible = true;
                txtICD10SecondarySearch.Visible = true;
                ddlWoundICD10PrimaryCode.Visible = false;
                ddlWoundICD10SecondaryCode.Visible = false;
                if (IVVendorProperties != null && IVVendorProperties.DocumentType != "SkinSubstituteLifeNetIVDocument")
                {
                    trWoundTreatmentSkinSubstitute.Style["display"] = "";
                }
            }


            if (selectedWoundDocumentIDs.Contains(skinSubWound.WoundDocumentID.Value))
            {
                chkWound.Checked = true;
                trWoundInformationWoundQuestion.Style["display"] = "";
                trWoundInformationWoundQuestion.Visible = true;

                if (skinSubWound.WoundPrimaryICD10Code.HasValue())
                {

                    if (ddlWoundICD10PrimaryCode.DataSource == null)
                    {
                        lblWoundICD10Primaryshow.Text = skinSubWound.WoundPrimaryICD10Code + " - " + skinSubWound.WoundPrimaryICD10CodeDescription;
                        txtICD10MainSearch.ICD10Description = skinSubWound.WoundPrimaryICD10Code + " - " + skinSubWound.WoundPrimaryICD10CodeDescription;
                        hdnWoundICD10Primary.Value = skinSubWound.WoundPrimaryICD10Code + " - " + skinSubWound.WoundPrimaryICD10CodeDescription;
                        lnkWoundICD10PrimaryRemove.Style["display"] = "";
                    }
                    else
                    {
                        ddlWoundICD10PrimaryCode.SelectedValue = skinSubWound.WoundPrimaryICD10Code + " - " + skinSubWound.WoundPrimaryICD10CodeDescription;
                        lblWoundICD10Primaryshow.Text = skinSubWound.WoundPrimaryICD10Code + " - " + skinSubWound.WoundPrimaryICD10CodeDescription;
                    }

                    if (ddlWoundICD10SecondaryCode.DataSource == null)
                    {
                        if (skinSubWound.WoundSecondaryICD10Code != "" && skinSubWound.WoundSecondaryICD10CodeDescription != "")
                        {
                            lblWoundICD10Secondaryshow.Text = skinSubWound.WoundSecondaryICD10Code + " - " + skinSubWound.WoundSecondaryICD10CodeDescription;
                            txtICD10SecondarySearch.ICD10Description = skinSubWound.WoundSecondaryICD10Code + " - " + skinSubWound.WoundSecondaryICD10CodeDescription;
                            hdnWoundICD10Secondary.Value = skinSubWound.WoundSecondaryICD10Code + " - " + skinSubWound.WoundSecondaryICD10CodeDescription;
                            lnkWoundICD10SecondaryRemove.Style["display"] = "";
                        }
                    }
                    else
                    {
                        if (skinSubWound.WoundSecondaryICD10Code != "" && skinSubWound.WoundSecondaryICD10CodeDescription != "")
                        {
                            ddlWoundICD10SecondaryCode.SelectedValue = skinSubWound.WoundSecondaryICD10Code + " - " + skinSubWound.WoundSecondaryICD10CodeDescription;
                            lblWoundICD10Secondaryshow.Text = skinSubWound.WoundSecondaryICD10Code + " - " + skinSubWound.WoundSecondaryICD10CodeDescription;
                        }
                    }
                }
                
                if (skinSubWound.WoundTreatedPreviously.HasValue && skinSubWound.WoundTreatedPreviously.Value)
                {
                    ddlWoundTreatmentSkinSubstitute.Value = "Yes";
                    if (IVVendorProperties.DocumentType != "SkinSubstituteTidesMedicalIVDocument") {
                        trSkinSubstituteProductsUsed.Style["display"] = "";
                        trNumberOfPreviousApplications.Style["display"] = "";
                        txtSkinSubstituteProductsUsed.Value = skinSubWound.ProductUsedToTreatWound;
                        txtNumberOfPreviousApplications.Value = skinSubWound.NumberOfPreviousApplications;
                    }
                }
                else if (skinSubWound.WoundTreatedPreviously.HasValue && !skinSubWound.WoundTreatedPreviously.Value)
                {
                    ddlWoundTreatmentSkinSubstitute.Value = "No";
                }
                else
                {
                    ddlWoundTreatmentSkinSubstitute.Value = "";
                }
                if (IVVendorProperties.DocumentType == "SkinSubstituteLifeNetIVDocument") {
                    
                        trWoundOther.Style["display"] = "";
                        trWoundFreeOfInfection.Style["display"] = "";
                        txtWoundOther.Value = skinSubWound.WoundOther;
                        if (skinSubWound.WoundFreeOfInfection.HasValue && skinSubWound.WoundFreeOfInfection.Value)
                            ddlWoundFreeOfInfection.Value = "Yes";
                        else if (skinSubWound.WoundFreeOfInfection.HasValue && !skinSubWound.WoundFreeOfInfection.Value)
                            ddlWoundFreeOfInfection.Value = "No"; 
                        else
                            ddlWoundFreeOfInfection.Value = null;
                }
                else
                {
                    trWoundTreatmentSkinSubstitute.Style["display"] = "";
                }
            }

            if ((IVVendorProperties != null && IVVendorProperties.ProductName != "TheraSkin") || (OrderVendorProperties != null && OrderVendorProperties.ProductName != "TheraSkin"))
            {
                lnkShowWound.Attributes["onclick"] = "HandleShowWoundInformationWoundClicked(" + chkWound.Value + ");";
            }
            else
            {
                lnkShowWound.Visible = false;
                lblTheraSkinWound.Text = lblWound.Text;
            }
        }
    }

    //research section
    protected void rptResearchWoundListDiv_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            SkinSubstituteIVWound skinSubWound = (SkinSubstituteIVWound)e.Item.DataItem;

            HtmlInputCheckBox chkWound = (HtmlInputCheckBox)e.Item.FindControl("chkResearchWound");
            Label lblWound = (Label)e.Item.FindControl("lblResearchWound");
            Label lblTheraSkinWound = (Label)e.Item.FindControl("lblResearchTheraSkinWound");
            HtmlAnchor lnkShowWound = (HtmlAnchor)e.Item.FindControl("lnkShowResearchWound");

            lblWound.Text = "Wound #" + skinSubWound.WoundNumber + " - " + skinSubWound.WoundType + ", " + skinSubWound.WoundLocation;
            chkWound.Attributes.Add("woundText", Formatting.JSSafe("Wound #" + skinSubWound.WoundNumber + " - " + skinSubWound.WoundType + ", " + skinSubWound.WoundLocation));

            chkWound.ID += skinSubWound.WoundNumber.ToString();
            chkWound.Value = skinSubWound.WoundDocumentID.ToString();
            if (((IVVendorProperties != null && IVVendorProperties.DocumentType == "SkinSubstituteApligrafIVDocument") || (OrderVendorProperties != null && OrderVendorProperties.DocumentType == "SkinSubstituteApligrafOrderDocument"))
                && skinSubWound.WoundType == "Diabetic Ulcer" && skinSubWound.WoundLocation.Contains("Foot"))
            {
                chkWound.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", lblDFUWarning.ClientID);
                chkWound.Attributes["onclick"] += String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", lblICD10DFUWarning.ClientID);
            }

            if (selectedWoundDocumentIDs.Contains(skinSubWound.WoundDocumentID.Value))
                chkWound.Checked = true;

            //ResearchWounds.Add(chkWound.ClientID);

            if ((IVVendorProperties != null && IVVendorProperties.ProductName != "TheraSkin") || (OrderVendorProperties != null && OrderVendorProperties.ProductName != "TheraSkin"))
                lnkShowWound.Attributes["onclick"] = "HandleShowResearchWoundClicked(" + chkWound.Value + ");";
            else
            {
                lnkShowWound.Visible = false;
                lblTheraSkinWound.Text = lblWound.Text;
            }
        }
    }

    #endregion

    #region IV Form Methods

    private SkinSubstituteIVDocumentHelper PrePopulateIVDocument(SkinSubstituteIVMasterEditorProperties ivProperties, SkinSubstituteIVDocumentHelper IVDocumentProperties, DocumentProperties properties)
    {
        IVVendorProperties = ivProperties;

        #region Patient Information

        IVDocumentProperties.PatientInfo.Name = (patient.FirstName + " " + patient.LastName);

        PatientTO protectedInfo = new PatientTO();
        if (patient.DocumentID.HasValue)
        {
            protectedInfo = NetHealth.WoundExpert.Business.Patient.GetProtectedInformation(patient.DocumentID, patient.DocumentType);

            if (protectedInfo != null && protectedInfo.SSN.HasValue())
            {
                IVDocumentProperties.PatientInfo.SSN = protectedInfo.SSN;
            }
        }

        IVDocumentProperties.PatientInfo.DOB = patient.DateOfBirth;
        IVDocumentProperties.PatientInfo.Sex = patient.Gender;
        IVDocumentProperties.PatientInfo.Phone = patient.PhoneNumber;
        var primaryIns = insuranceList.Find(ins => ins.PolicySeq == 1);
        IVDocumentProperties.PatientInfo.Address = patient.Address;
        IVDocumentProperties.PatientInfo.EmergencyContact = patient.EmergencyContact.FormalName;
        IVDocumentProperties.PatientInfo.EmergencyContactPhone = patient.EmergencyContact.PhoneNumber;
        var vitalsDocument = DocumentLibrary.Find<VitalSignsDocument>(docProperties.Patient.ID.Value, ApplicationContext.AdmissionDate.Value, visit.VisitDate.Value);
        if (vitalsDocument != null)
        {
            IVDocumentProperties.PatientInfo.PatientHeight = vitalsDocument.Height;
            if (vitalsDocument.Weight.HasValue)
                IVDocumentProperties.PatientInfo.PatientWeight = vitalsDocument.Weight.Value.ToString();
            IVDocumentProperties.PatientInfo.PatientBP = vitalsDocument.BloodPressure;
            IVDocumentProperties.PatientInfo.PatientPulse = vitalsDocument.VSPulse;
        }
        IVDocumentProperties.PatientInfo.Caregiver = patient.CareGiver.FormalName;
        IVDocumentProperties.PatientInfo.CaregiverPhone = patient.CareGiver.PhoneNumber;

        #endregion

        #region Facility Info

        if (facility == null)
            facility = _facilityService.GetFacility(CurrentFacility.FacilityID);

        IVDocumentProperties.FacilityInfo.FacilityName = facility.FacilityName;
        IVDocumentProperties.FacilityInfo.FacilityAddress.AddressLine1 = facility.FacilityAddress.AddressLine1;
        IVDocumentProperties.FacilityInfo.FacilityAddress.AddressLine2 = facility.FacilityAddress.AddressLine2;
        IVDocumentProperties.FacilityInfo.FacilityAddress.City = facility.FacilityAddress.City;
        IVDocumentProperties.FacilityInfo.FacilityAddress.State = facility.FacilityAddress.State;
        IVDocumentProperties.FacilityInfo.FacilityAddress.ZipCode = facility.FacilityAddress.PostalCode;
        IVDocumentProperties.FacilityInfo.FacilityAddress.ZipCode4 = facility.FacilityAddress.PostalCode4;
        IVDocumentProperties.FacilityInfo.FacilityPhone = new PhoneNumber(facility.FacilityPhone.Number);
        IVDocumentProperties.FacilityInfo.FacilityFax = new PhoneNumber(facility.FacilityFax.Number);
        IVDocumentProperties.FacilityInfo.FacilityNPI = CurrentFacility.Settings["FacilityNPI"];
        IVDocumentProperties.FacilityInfo.FacilityAdministrator = facility.AdminFname + " " + facility.AdminLName;
        IVDocumentProperties.FacilityInfo.FacilityTaxID = facility.TaxID;
        if (clinician == null && properties.Clinician.ID.HasValue)
            clinician = Clinician.GetClinician(properties.Clinician.ID.Value);

        if (clinician != null)
        {
            IVDocumentProperties.FacilityInfo.ContactName = clinician.Name;
            IVDocumentProperties.FacilityInfo.ContactEmail = clinician.EmailAddress;
            IVDocumentProperties.FacilityInfo.FacilityContactFax = new PhoneNumber(clinician.FaxNumber.Number);
            IVDocumentProperties.FacilityInfo.FacilityRequestorcontactPhone = new PhoneNumber(clinician.PhoneNumber.Number);
        }


        #endregion

        #region Physician Info


        if (physician == null && properties.Physician.ID.HasValue)
            physician = Physician.GetPhysician(properties.Physician.ID.Value);

        if (physician != null)
        {
            IVDocumentProperties.PhysicianInfo.PhysicianTitle = physician.ProfessionalTitle;
            IVDocumentProperties.PhysicianInfo.PhysicianFullName = physician.FullName;
            IVDocumentProperties.PhysicianInfo.PhysicianName = physician.Name;
            IVDocumentProperties.PhysicianInfo.PhysicianAddress.AddressLine1 = physician.Address.AddressLine1;
            IVDocumentProperties.PhysicianInfo.PhysicianAddress.AddressLine2 = physician.Address.AddressLine2;
            IVDocumentProperties.PhysicianInfo.PhysicianAddress.City = physician.Address.City;
            IVDocumentProperties.PhysicianInfo.PhysicianAddress.State = physician.Address.State;
            IVDocumentProperties.PhysicianInfo.PhysicianAddress.ZipCode = physician.Address.PostalCode;
            IVDocumentProperties.PhysicianInfo.PhysicianAddress.ZipCode4 = physician.Address.PostalCode4;
            IVDocumentProperties.PhysicianInfo.PhysicianPhone = new PhoneNumber(physician.PhoneNumber.Number);
            IVDocumentProperties.PhysicianInfo.PhysicianFax = new PhoneNumber(physician.FaxNumber.Number);
            IVDocumentProperties.PhysicianInfo.PhysicianNPI = physician.NPI;
            IVDocumentProperties.PhysicianInfo.PhysicianTaxID = physician.TIN;
            IVDocumentProperties.PhysicianInfo.PhysicianEmail = physician.EmailAddress;
            if (physician.Specialty.HasValue)
                IVDocumentProperties.PhysicianInfo.PhysicianSpeciality = _codeTableService.GetCodeValue("PhysicianSpecialty", (int)physician.Specialty, CurrentFacility.FacilityID);
            hdnPhysicianID.Value = physician.PhysicianUserID.ToString();
        }

        #endregion

        #region Insurance Info
        var lstMasterInsurances = _codeTableService.GetCodeTable("MasterInsurances",
                this.CurrentFacility.FacilityList, CodeTableSortBy.CodeValue, CurrentFacility.FacilityID);
        foreach (PatientInsuranceTO insurance in insuranceList)
        {
            InsuranceTO company = Insurance.GetInsurance((int)insurance.InsuranceID);
            List<OptionTO> insTypes = _codeTableService.GetCodeTable("MasterInsurances", this.CurrentFacility.FacilityList, CodeTableSortBy.CodeValue, CurrentFacility.FacilityID);

            var workinginsurance = new SkinSubstituteIVInsuranceInfo();
            workinginsurance.Name = company.InsuranceName;
            workinginsurance.Type = lstMasterInsurances.Where(x => x.Value == Convert.ToString(company.MasterInsuranceID)).FirstOrDefault()?.Description;
            workinginsurance.Address.AddressLine1 = company.Address.AddressLine1;
            workinginsurance.Address.AddressLine2 = company.Address.AddressLine2;
            workinginsurance.Address.City = company.Address.City;
            workinginsurance.Address.State = company.Address.State;
            workinginsurance.Address.ZipCode = company.Address.PostalCode;
            workinginsurance.Address.ZipCode4 = company.Address.PostalCode4;
            workinginsurance.Phone = new PhoneNumber(company.InsurancePhone.Number);
            workinginsurance.PolicyNumber = insurance.PolicyNumber;
            if (insurance.PatientInsured.HasValue && insurance.PatientInsured.Value)
            {
                workinginsurance.NameOfPolicyHolder = "Self";
                workinginsurance.RelationToPatient = "Self";
                workinginsurance.PolicyHolderDOB = patient.DateOfBirth;

            }
            else
            {
                workinginsurance.NameOfPolicyHolder = insurance.NameOfInsured;
                workinginsurance.RelationToPatient = insurance.RelationshipToPatient;
                workinginsurance.PolicyHolderDOB = insurance.DOBInsured;
            }
            workinginsurance.GroupNumber = insurance.GroupNumber;
            workinginsurance.GroupName = insurance.GroupName;

            switch (insurance.PolicySeq)
            {
                case 1:
                    IVDocumentProperties.PrimaryInsurance = workinginsurance;
                    break;
                case 2:
                    IVDocumentProperties.SecondaryInsurance = workinginsurance;
                    break;
                case 3:
                    IVDocumentProperties.TertiaryInsurance = workinginsurance;
                    break;
            }
        }

        #endregion

        #region Product Ordering

        //product ordering stuff (if any)

        #endregion

        return IVDocumentProperties;
    }
    #endregion

    private SkinSubstituteIVWound CreateSkinSubstituteIVWound(WoundDocument wound)
    {
        SkinSubstituteIVWound w = new SkinSubstituteIVWound();
        w.WoundNumber = wound.WoundNumber;
        w.WoundType = wound.Type;
        w.WoundLocation = wound.Left_Right + " " + wound.Location;
        if (wound.DateAcquired.HasValue)
        {
            TimeSpan span = DateTime.Now - wound.DateAcquired.Value;
            w.DurationOfWound = span.Days;
            w.DateAcquired = wound.DateAcquired;
        }
        else if (wound.FirstAssessmentDate.HasValue)
        {
            TimeSpan span = DateTime.Now - wound.FirstAssessmentDate.Value;
            w.DurationOfWound = span.Days;
        }
        if (wound.ResultOfAccidentCode.HasValue)
            w.ResultOfAccident = wound.ResultOfAccidentCode == -1;
        else
            w.ResultOfAccident = false;
        w.DateOfAccident = wound.DateOfAccident;
        if (wound.AccidentTypeCode.HasValue)
        {
            switch (wound.AccidentTypeCode)
            {
                case 1:
                    w.AccidentType = "Auto";
                    break;
                case 2:
                    w.AccidentType = "Employment";
                    break;
                case 3:
                    w.AccidentType = "Trauma";
                    break;
                default:
                    w.AccidentType = "";
                    break;
            }
        }
        else
        {
            w.AccidentType = "";
        }
        w.ResponsibleParty = wound.ResponsibleParty;
        if (wound.LastAssessment != null)
        {
            var settings = _facilityService.GetSettingsForInstance(wound.Properties.FacilityID, wound.Properties.FacilitySettingsInstanceID);

            w.Length = WoundAssessment.CalculateMeasurementFromHistoricSettings(wound.LastAssessment.Length, wound.LastAssessment.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters).ToString();
            w.Width = WoundAssessment.CalculateMeasurementFromHistoricSettings(wound.LastAssessment.Width, wound.LastAssessment.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters).ToString();
            w.Depth = WoundAssessment.CalculateMeasurementFromHistoricSettings(wound.LastAssessment.Depth, wound.LastAssessment.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters).ToString();

            if (wound.LastAssessment.ExudateAmountBWAT.HasValue())
                w.ExudateAmount = wound.LastAssessment.ExudateAmountBWAT;
            else
                w.ExudateAmount = wound.LastAssessment.ExudateAmount;

            w.GradeStageThickness = wound.LastAssessment.Stage;

            w.Tunneling = wound.LastAssessment.Tunneling;
            w.Undermining = wound.LastAssessment.Undermining;


            w.Area = CalculateAreaMeasurementFromHistoricSettings(wound.LastAssessment.Area, wound.LastAssessment.Length, wound.LastAssessment.Width, settings, this.CurrentFacility.Settings, wound.LastAssessment.UseCentimeters).ToString();
            w.Volume = CalculateVolumeMeasurementFromHistoricSettings(wound.LastAssessment.Volume, wound.LastAssessment.Area, wound.LastAssessment.Length, wound.LastAssessment.Width, wound.LastAssessment.Depth, settings, this.CurrentFacility.Settings, wound.LastAssessment.UseCentimeters).ToString();
        }
        woundAssessmentDocument = DocumentLibrary.Find<WoundAssessmentDocument>(ApplicationContext.PatientID.Value, (DocumentID)wound.DocumentID.Value);
        if (woundAssessmentDocument != null)
        {
            debridementDocument = DocumentLibrary.Find<DebridementDocument>(patient.PatientID.Value, wound.DocumentID.Value, Formatting.ToNullableDateTime(woundAssessmentDocument.Properties.DocumentDate).Value, Formatting.ToNullableDateTime(woundAssessmentDocument.Properties.DocumentDate).Value);
            if (debridementDocument != null)
            {
                w.DebridementPerformed = "Yes";
                w.DebridementType = debridementDocument.Method;
                w.DebridementDate = debridementDocument.Properties.DocumentDateTime;
            }
            else
                w.DebridementPerformed = "No";

            //adding tunneling locations

            foreach (var tunnelingLocation in woundAssessmentDocument.TunnelingLocations)
            {
                TunnelingLocation tLocation = new TunnelingLocation
                {
                    Distance = tunnelingLocation.Distance,
                    Position = tunnelingLocation.Position.HasValue() ? Convert.ToInt32(tunnelingLocation.Position) : (int?)null
                };
                w.TunnelingLocations.Add(tLocation);
            }
            //adding tunneling locations
            //adding tunneling locations
            foreach (var underminingLocation in woundAssessmentDocument.UnderminingLocations)
            {
                UnderminingLocation uLocation = new UnderminingLocation
                {
                    Distance = underminingLocation.Distance,
                    StartingPosition = underminingLocation.StartingPosition.HasValue() ? Convert.ToInt32(underminingLocation.StartingPosition) : (int?)null,
                    EndingPosition = underminingLocation.EndingPosition.HasValue() ? Convert.ToInt32(underminingLocation.EndingPosition) : (int?)null
                };

                w.UnderminingLocations.Add(uLocation);
            }
            //adding tunneling locations
        }
        w.WoundDocumentID = wound.DocumentID;
        w.WoundStatus = wound.WoundStatus;

        return w;
    }

    public static float? CalculateAreaMeasurementFromHistoricSettings(float? measurement, float? lengthMeasurement, float? widthMeasurement, FacilitySettingsContainer previousSettings, FacilitySettingsContainer currentSettings, bool previousDocumentSettings)
    {
        var area = DocumentEditor.CalculateSquareMeasurementFromHistoricSettings(measurement, previousDocumentSettings, currentSettings.UseCentimeters);
        if (area.HasValue)
        {
            if (previousSettings.HasSetting("UseRectangleForArea") == currentSettings.HasSetting("UseRectangleForArea")
                || !lengthMeasurement.HasValue || !widthMeasurement.HasValue) //updated to return area if there isn't a length or width
            {
                return area;
            }
            else if (currentSettings.HasSetting("UseRectangleForArea"))
            {
                var length = DocumentEditor.CalculateMeasurementFromHistoricSettings(lengthMeasurement, previousDocumentSettings, currentSettings.UseCentimeters);
                var width = DocumentEditor.CalculateMeasurementFromHistoricSettings(widthMeasurement, previousDocumentSettings, currentSettings.UseCentimeters);

                return (float)length * width;
            }
            else
            {
                var length = DocumentEditor.CalculateMeasurementFromHistoricSettings(lengthMeasurement, previousDocumentSettings, currentSettings.UseCentimeters);
                var width = DocumentEditor.CalculateMeasurementFromHistoricSettings(widthMeasurement, previousDocumentSettings, currentSettings.UseCentimeters);

                return (float)Math.Round((double)(Math.PI * (length / 2) * (width / 2) * 1000)) / 1000; //Same rounding method used on wound assessment editor
            }
        }
        else
        {
            return null;
        }
    }

    public static float? CalculateVolumeMeasurementFromHistoricSettings(float? measurement, float? areaMeasurement, float? lengthMeasurement, float? widthMeasurement, float? depthMeasurement, FacilitySettingsContainer previousSettings, FacilitySettingsContainer currentSettings, bool previousDocumentSettings)
    {
        var volume = DocumentEditor.CalculateCubicMeasurementFromHistoricSettings(measurement, previousDocumentSettings, currentSettings.UseCentimeters);
        if (volume.HasValue)
        {
            if (previousSettings.HasSetting("UseRectangleForArea") == currentSettings.HasSetting("UseRectangleForArea"))
            {
                return volume;
            }
            else
            {
                //if the setting is different, recalculate volume based on area * depth
                var area = CalculateAreaMeasurementFromHistoricSettings(areaMeasurement, lengthMeasurement, widthMeasurement, previousSettings, currentSettings, previousDocumentSettings);
                var depth = DocumentEditor.CalculateMeasurementFromHistoricSettings(depthMeasurement, previousDocumentSettings, currentSettings.UseCentimeters);
                if (area.HasValue && depth.HasValue)
                {
                    return area * depth;
                }
                else
                    return null;
            }
        }
        else
            return null;
    }


    public void BuildIVForm(SkinSubstituteIVMasterEditorProperties vendor, SkinSubstituteIVDocumentHelper IVDocumentProperties, DocumentProperties properties, DateTime admissionDate, bool isModify, bool showFullForm, bool fromOrderDocument, bool otherFormExists = false)
    {
        docProperties = properties;
        this.AdmissionDate = admissionDate;
        sbStartUpScript = new StringBuilder();
        hdnPatientName.Value = patient.FirstName + " " + patient.LastName;
        hdnEncPatientID.Value = patient.PatientID.EncryptForQueryString();
        hdnAdmissionDate.Value = this.AdmissionDate.ToShortDateString();
        hdnEndDate.Value = DateTime.Now.ToShortDateString();
        hdnEncUserID.Value = properties.User.ID.Value.EncryptForQueryString();
        PhysicianTO PrimaryCarePhysician = new PhysicianTO();
        if (vendor.DocumentType == "SkinSubstituteOrganogenesisIVDocument" || vendor.DocumentType == "SkinSubstituteMiMedxIVDocument" || vendor.DocumentType == "SkinSubstituteSmithNephewIVDocument"
             || vendor.DocumentType == "SkinSubstituteTidesMedicalIVDocument")
        {
            if (!isModify)
            {
                tbxFacilityContactName.Text = docProperties.User.Name.ToString();
                tbxFacilityComponentOfCare.Text = visit.ComponentOfCareValue.ToString();
            }
        }


        if (docProperties.Physician.ID.HasValue)
        {
            var physicianId = Physician.GetPhysician(Convert.ToInt32(docProperties.Physician.ID)).PhysicianUserID;
            hdnPhysicianID.Value = physicianId.ToString();
        }
        if (!isModify)
        {
            PrePopulateIVDocument(vendor, IVDocumentProperties, properties);

            var orderDocID = SkinSubstituteOrder.GetDocumentID(visit.VisitID.Value);
            SkinSubstituteOrderDocument orderDoc = new SkinSubstituteOrderDocument();
            if (orderDocID.HasValue)
                orderDoc = (SkinSubstituteOrderDocument)DocumentLibrary.Load(orderDocID.Value);
            if (fromOrderDocument || otherFormExists)
                IVDocumentProperties.ProductOrder.DateOfProcedure = orderDoc.OrderProperties.OrderInfo.ProcedureDate;
        }

        IVVendorProperties = vendor;

        headerIVDocumentName.InnerText = vendor.ProductName + " Insurance Verification Form";
        IVQuickViewHeader.InnerText = vendor.ProductName + " Insurance Verification Quick View";
        OrderQuickViewHeader.InnerText = vendor.ProductName + " Order Quick View";

        hdnVendorName.Value = vendor.VendorName;
        hdnProductName.Value = vendor.ProductName;

        if (vendor.SkinSubstituteIVFooter.HasValue())
            lblPhysicianFooter.Text = vendor.SkinSubstituteIVFooter + "<br /><br />";

        #region Patient Info Section

        SkinSubstituteIVPatientInformationSection patientInfo = vendor.PatientInformation;

        if (patientInfo.Section.Enabled)
        {

            if (IVDocumentProperties.PatientInfo.Name.HasValue())
            {
                propertiesHelper(trPatientName, lblPatientNameText, tbxPatientName, patientInfo.Name, IVDocumentProperties.PatientInfo.Name, false, false);

                lblPatientName.Text = IVDocumentProperties.PatientInfo.Name;
                lblPatientName.Style["display"] = "";
                tbxPatientName.Text = "";
                tbxPatientName.Style["display"] = "none";
            }
            else
            {
                propertiesHelper(trPatientName, lblPatientNameText, tbxPatientName, patientInfo.Name, "");

                lblPatientName.Style["display"] = "none";
                tbxPatientName.Style["display"] = "";
            }

            PatientTO protectedInfo = new PatientTO();
            String patientSSN = String.Empty;

            SkinSubstituteIVDocument skinSubstituteIVDocument = (SkinSubstituteIVDocument)DocumentLibrary.Find(vendor.DocumentType, patient.PatientID ?? default(int), visit.VisitID ?? default(int));
            if (skinSubstituteIVDocument != null && skinSubstituteIVDocument.DocumentID.HasValue)
            {
                protectedInfo = NetHealth.WoundExpert.Business.Patient.GetProtectedInformation(skinSubstituteIVDocument.DocumentID, vendor.DocumentType);

                if (protectedInfo != null && protectedInfo.SSN.HasValue())
                {
                    patientSSN = protectedInfo.SSN;
                }

                if (patientSSN.HasValue())
                {                    
                     patientSSN = DMEVendors.GetFormattedSSN(patientSSN);                    

                    propertiesHelper(trPatientSSN, lblPatientSSNText, tbxPatientSSN, patientInfo.SSN, patientSSN);

                    lblPatientSSN.Text = patientSSN;
                    lblPatientSSN.Style["display"] = "";
                    tbxPatientSSN.Text = "";
                    tbxPatientSSN.Style["display"] = "none";
                }
                else
                {
                    propertiesHelper(trPatientSSN, lblPatientSSNText, tbxPatientSSN, patientInfo.SSN, "");

                    lblPatientSSN.Style["display"] = "none";
                    tbxPatientSSN.Style["display"] = "";
                }
            }
            else if (patient != null && patient.PatientID.HasValue)
            {
                PatientDocument patientDoc = DocumentLibrary.Find<PatientDocument>(patient.PatientID.Value);

                if (patientDoc != null)
                {
                    protectedInfo = NetHealth.WoundExpert.Business.Patient.GetProtectedInformation(patientDoc.DocumentID, patientDoc.DocumentType);

                    if (protectedInfo != null && protectedInfo.SSN.HasValue())
                    {
                        patientSSN = protectedInfo.SSN;
                    }

                    if (patientSSN.HasValue())
                    { 
                        patientSSN = DMEVendors.GetFormattedSSN(patientSSN);
                        
                        propertiesHelper(trPatientSSN, lblPatientSSNText, tbxPatientSSN, patientInfo.SSN, patientSSN);

                        lblPatientSSN.Text = patientSSN;
                        lblPatientSSN.Style["display"] = "";
                        tbxPatientSSN.Text = "";
                        tbxPatientSSN.Style["display"] = "none";
                    }
                    else
                    {
                        propertiesHelper(trPatientSSN, lblPatientSSNText, tbxPatientSSN, patientInfo.SSN, patientSSN);

                        lblPatientSSN.Style["display"] = "none";
                        tbxPatientSSN.Style["display"] = "";
                    }
                }
            }
            else
            {
                propertiesHelper(trPatientSSN, lblPatientSSNText, tbxPatientSSN, patientInfo.SSN, patientSSN);

                lblPatientSSN.Style["display"] = "none";
                tbxPatientSSN.Style["display"] = "";
            }
            if (patient != null && patient.PatientID.HasValue)
            {
                PatientDocument patientDoc = DocumentLibrary.Find<PatientDocument>(patient.PatientID.Value);

                if (patientDoc != null && patientDoc.Gender.HasValue())
                {
                    if (ivDocumentAndVendorList.DocumentTypeList.Contains(vendor.DocumentType))                        
                    {
                        ddlPatientSex.Enabled = true;
                        propertiesHelper(trPatientSex, lblPatientSexText, ddlPatientSex, patientInfo.Sex, IVDocumentProperties.PatientInfo.Sex, false, false, true);
                    }
                    else
                    {
                        propertiesHelper(trPatientSex, lblPatientSexText, ddlPatientSex, patientInfo.Sex, patientDoc.Gender, false, false, false);
                    }
                }
                else
                {
                    propertiesHelper(trPatientSex, lblPatientSexText, ddlPatientSex, patientInfo.Sex, IVDocumentProperties.PatientInfo.Sex, false, false);
                }

            }

            if (patient.DateOfBirth.HasValue)
            {
                propertiesHelper(trPatientDOB, lblPatientDOBText, dcPatientDOB, patientInfo.DOB, patient.DateOfBirth.ToShortDateString());
                lblPatientDOB.Text = dcPatientDOB.Text;
                lblPatientDOB.Style["display"] = "";
                dcPatientDOB.Style["display"] = "none";
            }
            else if (IVDocumentProperties.PatientInfo.DOB.HasValue)
            {
                propertiesHelper(trPatientDOB, lblPatientDOBText, dcPatientDOB, patientInfo.DOB, IVDocumentProperties.PatientInfo.DOB.Value.ToShortDateString());
                lblPatientDOB.Style["display"] = "none";
                dcPatientDOB.Style["display"] = "";
            }
            else
            {
                propertiesHelper(trPatientDOB, lblPatientDOBText, dcPatientDOB, patientInfo.DOB, "");
                lblPatientDOB.Style["display"] = "none";
                dcPatientDOB.Style["display"] = "";
            }


            propertiesHelper(trPatientAddress1, lblPatientAddress1Text, tbxPatientAddress1, patientInfo.Address1, IVDocumentProperties.PatientInfo.Address.AddressLine1);
            propertiesHelper(trPatientAddress2, lblPatientAddress2Text, tbxPatientAddress2, patientInfo.Address2, IVDocumentProperties.PatientInfo.Address.AddressLine2);
            propertiesHelper(trPatientCity, lblPatientCityText, tbxPatientCity, patientInfo.City, IVDocumentProperties.PatientInfo.Address.City);
            propertiesHelperForDDL(trPatientState, lblPatientStateText, ddlPatientState, patientInfo.State, IVDocumentProperties.PatientInfo.Address.State, ListOfStates);
            propertiesHelper(trPatientZip, lblPatientZipText, tbxPatientZip, patientInfo.Zip, IVDocumentProperties.PatientInfo.Address.ZipCode);
            tbxPatientZip2.Text = IVDocumentProperties.PatientInfo.Address.ZipCode4;
            propertiesHelper(trPatientPhone, lblPatientPhoneText, tbxPatientPhone1, patientInfo.Phone, IVDocumentProperties.PatientInfo.Phone.AreaCode);
            propertiesHelper(trPatientPhone, null, tbxPatientPhone2, patientInfo.Phone, IVDocumentProperties.PatientInfo.Phone.Prefix);
            propertiesHelper(trPatientPhone, null, tbxPatientPhone3, patientInfo.Phone, IVDocumentProperties.PatientInfo.Phone.Suffix);
            propertiesHelper(trEmergencyContact, lblEmergencyContactText, tbxEmergencyContact, patientInfo.EmergencyContact, IVDocumentProperties.PatientInfo.EmergencyContact);
            propertiesHelper(trPatientCellPhone, lblPatientCellPhoneText, tbxPatientCellPhone1, patientInfo.CellPhone, IVDocumentProperties.PatientInfo.CellPhone.AreaCode);
            propertiesHelper(trPatientCellPhone, null, tbxPatientCellPhone2, patientInfo.CellPhone, IVDocumentProperties.PatientInfo.CellPhone.Prefix);
            propertiesHelper(trPatientCellPhone, null, tbxPatientCellPhone3, patientInfo.CellPhone, IVDocumentProperties.PatientInfo.CellPhone.Suffix);
            propertiesHelper(trEmergencyContactPhone, lblEmergencyContactPhoneText, tbxEmergencyContactPhone1, patientInfo.EmergencyContactPhone, IVDocumentProperties.PatientInfo.EmergencyContactPhone.AreaCode);
            propertiesHelper(trEmergencyContactPhone, null, tbxEmergencyContactPhone2, patientInfo.EmergencyContactPhone, IVDocumentProperties.PatientInfo.EmergencyContactPhone.Prefix);
            propertiesHelper(trEmergencyContactPhone, null, tbxEmergencyContactPhone3, patientInfo.EmergencyContactPhone, IVDocumentProperties.PatientInfo.EmergencyContactPhone.Suffix);
            propertiesHelper(trPowerOfAttorney, lblPowerOfAttorneyText, chkPowerOfAttorney, patientInfo.PowerOfAttorney, "");
            if (IVDocumentProperties.PatientInfo.PowerOfAttorney.HasValue)
                chkPowerOfAttorney.Checked = IVDocumentProperties.PatientInfo.PowerOfAttorney.Value;
            chkPowerOfAttorney.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + trPowerOfAttorneyName.ClientID + "')); ToggleItemFromCheckbox($(this), $('#" + trPowerOfAttorneyPhone.ClientID + "'));";
            if (chkPowerOfAttorney.Checked)
            {
                trPowerOfAttorneyName.Style["display"] = "";
                trPowerOfAttorneyPhone.Style["display"] = "";
            }
            else
            {
                trPowerOfAttorneyName.Style["display"] = "none";
                trPowerOfAttorneyPhone.Style["display"] = "none";
            }
            propertiesHelper(trPowerOfAttorneyName, lblPowerOfAttorneyNameText, tbxPowerOfAttorneyName, patientInfo.PowerOfAttorneyName, IVDocumentProperties.PatientInfo.PowerOfAttorneyName);
            propertiesHelper(trPowerOfAttorneyPhone, lblPowerOfAttorneyPhoneText, tbxPowerOfAttorneyPhone1, patientInfo.PowerOfAttorneyPhone, IVDocumentProperties.PatientInfo.PowerOfAttorneyPhone.AreaCode);
            propertiesHelper(trPowerOfAttorneyPhone, null, tbxPowerOfAttorneyPhone2, patientInfo.PowerOfAttorneyPhone, IVDocumentProperties.PatientInfo.PowerOfAttorneyPhone.Prefix);
            propertiesHelper(trPowerOfAttorneyPhone, null, tbxPowerOfAttorneyPhone3, patientInfo.PowerOfAttorneyPhone, IVDocumentProperties.PatientInfo.PowerOfAttorneyPhone.Suffix);
            if (IVDocumentProperties.PatientInfo.PatientInNursingHome.HasValue)
                propertiesHelper(trPatientInNursingHome, lblPatientInNursingHomeText, ddlPatientInNursingHome, patientInfo.PatientInNursingHome, IVDocumentProperties.PatientInfo.PatientInNursingHome.Value ? "Yes" : "No");
            else
                propertiesHelper(trPatientInNursingHome, lblPatientInNursingHomeText, ddlPatientInNursingHome, patientInfo.PatientInNursingHome, "");
            if (patientInfo.InNursingHomeOver100Days.Enabled || patientInfo.NursingHomePlaceOfService.Enabled)
            {
                ddlPatientInNursingHome.Attributes["onclick"] = "ToggleItemFromYesNoDDL($(this), $('#" + trNursingHomePlaceOfService.ClientID + "'),'Yes'); ToggleItemFromYesNoDDL($(this), $('#" + trInNursingHomeOver100Days.ClientID + "'),'Yes');";
                ddlPatientInNursingHome.Attributes["onChange"] = "ToggleItemFromYesNoDDL($(this), $('#" + trNursingHomePlaceOfService.ClientID + "'),'Yes'); ToggleItemFromYesNoDDL($(this), $('#" + trInNursingHomeOver100Days.ClientID + "'),'Yes');ValidateItem($(this), $('#" + ddlInNursingHomeOver100Days.ClientID + "'));";
            }
            propertiesHelper(trNursingHomePlaceOfService, lblNursingHomePlaceOfServiceText, tbxNursingHomePlaceOfService, patientInfo.NursingHomePlaceOfService, IVDocumentProperties.PatientInfo.NursingHomePlaceOfService);
            if (IVDocumentProperties.PatientInfo.InNursingHomeOver100Days.HasValue)
                propertiesHelper(trInNursingHomeOver100Days, lblInNursingHomeOver100DaysText, ddlInNursingHomeOver100Days, patientInfo.InNursingHomeOver100Days, IVDocumentProperties.PatientInfo.InNursingHomeOver100Days.Value ? "Yes" : "No");
            else
                propertiesHelper(trInNursingHomeOver100Days, lblInNursingHomeOver100DaysText, ddlInNursingHomeOver100Days, patientInfo.InNursingHomeOver100Days, "");

            if (IVDocumentProperties.PatientInfo.PatientInSurgicalGlobalPeriod.HasValue)
                propertiesHelper(trPatientInSurgicalGlobalPeriod, lblPatientInSurgicalGlobalPeriodText, ddlPatientInSurgicalGlobalPeriod, patientInfo.PatientInSurgicalGlobalPeriod, IVDocumentProperties.PatientInfo.PatientInSurgicalGlobalPeriod.Value ? "Yes" : "No");
            else
                propertiesHelper(trPatientInSurgicalGlobalPeriod, lblPatientInSurgicalGlobalPeriodText, ddlPatientInSurgicalGlobalPeriod, patientInfo.PatientInSurgicalGlobalPeriod, "");
            if (IVDocumentProperties.PatientInfo.ProcedureInformation.HasValue())
            {
                propertiesHelper(trProcedureInformation, lblProcedureInformation, ddlProcedureInformation, patientInfo.ProcedureInformation, IVDocumentProperties.PatientInfo.ProcedureInformation);
            }
            else
            {
                propertiesHelper(trProcedureInformation, lblProcedureInformation, ddlProcedureInformation, patientInfo.ProcedureInformation, "");
            }

            chkPriorAuthorizationServices.Checked = IVDocumentProperties.PatientInfo.PriorAuthorizationServices ?? (vendor.DocumentType == "SkinSubstituteSmithNephewIVDocument");

            propertiesHelper(trPriorAuthorizationServices, lblPriorAuthorizationServices, chkPriorAuthorizationServices, patientInfo.PriorAuthorizationServices, "");

            if (vendor.DocumentType == "SkinSubstituteSmithNephewIVDocument")
            {
                lblPriorAuthorizationServicesMsg.Text = patientInfo.PriorAuthorizationServicesMsg?.Label;                
                chkPriorAuthorizationServices.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", trPriorAuthorizationServicesMsg.ClientID);
            }

            if (ddlPatientInNursingHome.SelectedValue == "Yes")
            {
                trNursingHomePlaceOfService.Style["display"] = "";
                trInNursingHomeOver100Days.Style["display"] = "";
            }
            else
            {
                trNursingHomePlaceOfService.Style["display"] = "none";
                trInNursingHomeOver100Days.Style["display"] = "none";
            }
            propertiesHelper(trPatientHeight, lblPatientHeightText, tbxPatientHeight, patientInfo.PatientHeight, IVDocumentProperties.PatientInfo.PatientHeight);
            propertiesHelper(trPatientWeight, lblPatientWeightText, tbxPatientWeight, patientInfo.PatientWeight, IVDocumentProperties.PatientInfo.PatientWeight);
            propertiesHelper(trPatientBP, lblPatientBPText, tbxPatientBP, patientInfo.PatientBP, IVDocumentProperties.PatientInfo.PatientBP);
            propertiesHelper(trPatientPulse, lblPatientPulseText, tbxPatientPulse, patientInfo.PatientPulse, IVDocumentProperties.PatientInfo.PatientPulse);

            propertiesHelper(trCaregiver, lblCaregiverText, tbxCaregiver, patientInfo.Caregiver, IVDocumentProperties.PatientInfo.Caregiver);
            propertiesHelper(trCaregiverPhone, lblCaregiverPhoneText, tbxCaregiverPhone1, patientInfo.CaregiverPhone, IVDocumentProperties.PatientInfo.CaregiverPhone.AreaCode);
            propertiesHelper(trCaregiverPhone, null, tbxCaregiverPhone2, patientInfo.CaregiverPhone, IVDocumentProperties.PatientInfo.CaregiverPhone.Prefix);
            propertiesHelper(trCaregiverPhone, null, tbxCaregiverPhone3, patientInfo.CaregiverPhone, IVDocumentProperties.PatientInfo.CaregiverPhone.Suffix);

            if (IVDocumentProperties.PatientInfo.IsInSNF.HasValue)
                propertiesHelper(trSNF, lblSNFText, ddlInSNF, patientInfo.IsInSNF, IVDocumentProperties.PatientInfo.IsInSNF.Value ? "Yes" : "No");
            else
                propertiesHelper(trSNF, lblSNFText, ddlInSNF, patientInfo.IsInSNF, "");

            if (patientInfo.NoOfDays.Enabled)
            {
                ddlInSNF.Attributes["onclick"] = "ToggleItemFromYesNoDDL($(this), $('#" + trNoOfDays.ClientID + "'),'Yes');";
                ddlInSNF.Attributes["onChange"] = "ToggleItemFromYesNoDDL($(this), $('#" + trNoOfDays.ClientID + "'),'Yes');ValidateItem($(this),$('#" + tbxNoOfDays.ClientID + "'));";
            }
            if (ddlInSNF.SelectedValue == "Yes")
                trNoOfDays.Style["display"] = "";
            else
                trNoOfDays.Style["display"] = "none";

            propertiesHelper(trNoOfDays, lblNoOfDays, tbxNoOfDays, patientInfo.NoOfDays, IVDocumentProperties.PatientInfo.NoOfDays);
            propertiesHelper(trNameOfSNF, lblNameOfSNF, tbxNameOfSNF, patientInfo.NameOfSNF, IVDocumentProperties.PatientInfo.NameOfSNF);
            propertiesHelper(trPhoneOfSNF, lblPhoneOfSNF, tbxSNFPhone1, patientInfo.PhoneOfSNF, IVDocumentProperties.PatientInfo.PhoneOfSNF.AreaCode);
            propertiesHelper(trPhoneOfSNF, null, tbxSNFPhone2, patientInfo.PhoneOfSNF, IVDocumentProperties.PatientInfo.PhoneOfSNF.Prefix);
            propertiesHelper(trPhoneOfSNF, null, tbxSNFPhone3, patientInfo.PhoneOfSNF, IVDocumentProperties.PatientInfo.PhoneOfSNF.Suffix);

            if (patientInfo.DermatologyPatient.Enabled && IVDocumentProperties.PatientInfo.DermatologyPatient.HasValue)
                propertiesHelper(trDermatologyPatient, lblDermatologyPatientText, ddlDermatologyPatient, patientInfo.DermatologyPatient, IVDocumentProperties.PatientInfo.DermatologyPatient.Value ? "Yes" : "No");
            else
                propertiesHelper(trDermatologyPatient, lblDermatologyPatientText, ddlDermatologyPatient, patientInfo.DermatologyPatient, "");

            if (IVDocumentProperties.PatientInfo.NewYearReverification.HasValue)
            {
                chkNewYearReverification.Checked = IVDocumentProperties.PatientInfo.NewYearReverification.Value;
            }
            propertiesHelper(trNewYearReverification, lblNewYearReverification, chkNewYearReverification, patientInfo.NewYearReverification, "");
        }
        else
            cgPatientInfo.Visible = false;

        #endregion

        #region Insurance Info Section

        SkinSubstituteIVInsuranceInformationSection insuranceInfo = vendor.InsuranceInformation;

        if (insuranceInfo.Section.Enabled)
        {
            if (insuranceInfo.Primary.Enabled)
            {
                lblPInsuranceText.Text = insuranceInfo.Primary.Label;
                propertiesHelper(trPInsuranceInNetwork, lblPInsuranceInNetwork, ddlPInsuranceInNetwork, insuranceInfo.Primary.ProviderAndFacilityInNetwork, IVDocumentProperties.PrimaryInsurance.ProviderAndFacilityInNetwork);
                propertiesHelper(trPInsuranceName, lblPInsuranceNameText, tbxPInsuranceName, insuranceInfo.Primary.Name, IVDocumentProperties.PrimaryInsurance.Name);
                propertiesHelper(trPInsuranceType, lblPInsuranceTypeText, tbxPInsuranceType, insuranceInfo.Primary.Type, IVDocumentProperties.PrimaryInsurance.Type);
                propertiesHelper(trPInsuranceAddress1, lblPInsuranceAddress1Text, tbxPInsuranceAddress1, insuranceInfo.Primary.Address1, IVDocumentProperties.PrimaryInsurance.Address.AddressLine1);
                propertiesHelper(trPInsuranceAddress2, lblPInsuranceAddress2Text, tbxPInsuranceAddress2, insuranceInfo.Primary.Address2, IVDocumentProperties.PrimaryInsurance.Address.AddressLine2);
                propertiesHelper(trPInsuranceCity, lblPInsuranceCityText, tbxPInsuranceCity, insuranceInfo.Primary.City, IVDocumentProperties.PrimaryInsurance.Address.City);
                propertiesHelperForDDL(trPInsuranceState, lblPInsuranceStateText, ddlPInsuranceState, insuranceInfo.Primary.State, IVDocumentProperties.PrimaryInsurance.Address.State, ListOfStates);
                propertiesHelper(trPInsuranceZip, lblPInsuranceZipText, tbxPInsuranceZip, insuranceInfo.Primary.Zip, IVDocumentProperties.PrimaryInsurance.Address.ZipCode);
                tbxPInsuranceZip2.Text = IVDocumentProperties.PrimaryInsurance.Address.ZipCode4;

                propertiesHelper(trPInsurancePhone, lblPInsurancePhone, tbxPInsurancePhone1, insuranceInfo.Primary.Phone, IVDocumentProperties.PrimaryInsurance.Phone.AreaCode);
                propertiesHelper(trPInsurancePhone, null, tbxPInsurancePhone2, insuranceInfo.Primary.Phone, IVDocumentProperties.PrimaryInsurance.Phone.Prefix);
                propertiesHelper(trPInsurancePhone, null, tbxPInsurancePhone3, insuranceInfo.Primary.Phone, IVDocumentProperties.PrimaryInsurance.Phone.Suffix);
                propertiesHelper(trPInsurancePolicyNumber, lblPInsurancePolicyNumberText, tbxPInsurancePolicyNumber, insuranceInfo.Primary.PolicyNumber, IVDocumentProperties.PrimaryInsurance.PolicyNumber);
                propertiesHelper(trPInsurancePatientEmployer, lblPInsurancePatientEmployerText, tbxPInsurancePatientEmployer, insuranceInfo.Primary.PatientEmployer, IVDocumentProperties.PrimaryInsurance.PatientEmployer);
                propertiesHelper(trPInsuranceNameOfPolicyHolder, lblPInsuranceNameOfPolicyHolderText, tbxPInsuranceNameOfPolicyHolder, insuranceInfo.Primary.NameOfPolicyHolder, IVDocumentProperties.PrimaryInsurance.NameOfPolicyHolder);

                if (IVDocumentProperties.PrimaryInsurance.PolicyHolderDOB.HasValue)
                    propertiesHelper(trPInsurancePolicyHolderDOB, lblPInsurancePolicyHolderDOBText, dcPInsurancePolicyHolderDOB, insuranceInfo.Primary.PolicyHolderDOB, IVDocumentProperties.PrimaryInsurance.PolicyHolderDOB.Value.ToShortDateString());
                else
                    propertiesHelper(trPInsurancePolicyHolderDOB, lblPInsurancePolicyHolderDOBText, dcPInsurancePolicyHolderDOB, insuranceInfo.Primary.PolicyHolderDOB, "");

                propertiesHelper(trPInsuranceRelationToPatient, lblPInsuranceRelationToPatientText, tbxPInsuranceRelationToPatient, insuranceInfo.Primary.RelationToPatient, IVDocumentProperties.PrimaryInsurance.RelationToPatient);
                if (IVDocumentProperties.PrimaryInsurance.NameOfPolicyHolder.ToLower() == "self" && vendor.DocumentType == "SkinSubstituteSmithNephewIVDocument")
                {
                    trPInsurancePolicyHolderDOB.Visible = false;
                    trPInsuranceRelationToPatient.Visible = false;
                }
                else
                {
                    if (IVDocumentProperties.PrimaryInsurance.PolicyHolderDOB.HasValue)
                        propertiesHelper(trPInsurancePolicyHolderDOB, lblPInsurancePolicyHolderDOBText, dcPInsurancePolicyHolderDOB, insuranceInfo.Primary.PolicyHolderDOB, IVDocumentProperties.PrimaryInsurance.PolicyHolderDOB.Value.ToShortDateString());
                    else
                        propertiesHelper(trPInsurancePolicyHolderDOB, lblPInsurancePolicyHolderDOBText, dcPInsurancePolicyHolderDOB, insuranceInfo.Primary.PolicyHolderDOB, "");

                    propertiesHelper(trPInsuranceRelationToPatient, lblPInsuranceRelationToPatientText, tbxPInsuranceRelationToPatient, insuranceInfo.Primary.RelationToPatient, IVDocumentProperties.PrimaryInsurance.RelationToPatient);

                }
                propertiesHelper(trPInsuranceGroupName, lblPInsuranceGroupNameText, tbxPInsuranceGroupName, insuranceInfo.Primary.GroupName, IVDocumentProperties.PrimaryInsurance.GroupName);
                propertiesHelper(trPInsuranceGroupNumber, lblPInsuranceGroupNumberText, tbxPInsuranceGroupNumber, insuranceInfo.Primary.GroupNumber, IVDocumentProperties.PrimaryInsurance.GroupNumber);
                if (IVDocumentProperties.PrimaryInsurance.PreferredProvider.HasValue)
                    propertiesHelper(trPInsurancePreferredProvider, lblPInsurancePreferredProviderText, ddlPInsurancePreferredProvider, insuranceInfo.Primary.PreferredProvider, IVDocumentProperties.PrimaryInsurance.PreferredProvider.Value ? "Yes" : "No");
                else
                    propertiesHelper(trPInsurancePreferredProvider, lblPInsurancePreferredProviderText, ddlPInsurancePreferredProvider, insuranceInfo.Primary.PreferredProvider, "");

                propertiesHelper(trPInsuranceParticipatingStatus, lblPInsuranceParticipatingStatusText, ddlPInsuranceParticipatingStatus, insuranceInfo.Primary.ParticipatingStatus, IVDocumentProperties.PrimaryInsurance.ParticipatingStatus);

                if (IVDocumentProperties.PrimaryInsurance.PrimaryInsuranceMedicaid.HasValue)
                    propertiesHelper(trPInsurancePrimaryInsuranceMedicaid, lblPInsurancePrimaryInsuranceMedicaidText, ddlPInsurancePrimaryInsuranceMedicaid, insuranceInfo.Primary.PrimaryInsuranceMedicaid, IVDocumentProperties.PrimaryInsurance.PrimaryInsuranceMedicaid.Value ? "Yes" : "No");
                else
                    propertiesHelper(trPInsurancePrimaryInsuranceMedicaid, lblPInsurancePrimaryInsuranceMedicaidText, ddlPInsurancePrimaryInsuranceMedicaid, insuranceInfo.Primary.PrimaryInsuranceMedicaid, "");

                ddlPInsurancePrimaryInsuranceMedicaid.Attributes["onclick"] = "ToggleItemFromYesNoDDL($(this), $('#" + trPInsuranceMedicaidProviderNumber.ClientID + "'))";

                propertiesHelper(trPInsuranceMedicaidProviderNumber, lblPInsuranceMedicaidProviderNumberText, tbxPInsuranceMedicaidProviderNumber, insuranceInfo.Primary.MedicaidProviderNumber, IVDocumentProperties.PrimaryInsurance.MedicaidProviderNumber);

                if (ddlPInsurancePrimaryInsuranceMedicaid.SelectedValue == "Yes")
                    trPInsuranceMedicaidProviderNumber.Style["display"] = "";
                else
                    trPInsuranceMedicaidProviderNumber.Style["display"] = "none";

                propertiesHelper(trPInsurancePatientEmployer, lblPInsurancePatientEmployerText, tbxPInsurancePatientEmployer, insuranceInfo.Primary.PatientEmployer, IVDocumentProperties.PrimaryInsurance.PatientEmployer);

                propertiesHelper(trPInsuranceID, lblPInsuranceIDText, tbxPInsuranceID, insuranceInfo.Primary.InsuranceID, IVDocumentProperties.PrimaryInsurance.InsuranceID);
                propertiesHelper(trPSubscriberName, lblPSubscriberNameText, tbxPSubscriberName, insuranceInfo.Primary.SubscriberName, IVDocumentProperties.PrimaryInsurance.SubscriberName);
                if (IVDocumentProperties.PrimaryInsurance.SubscriberDOB.HasValue)
                    propertiesHelper(trPSubscriberDOB, lblPSubscriberDOBText, dcPSubscriberDOB, insuranceInfo.Primary.SubscriberDOB, IVDocumentProperties.PrimaryInsurance.SubscriberDOB.Value.ToShortDateString());
                else
                    propertiesHelper(trPSubscriberDOB, lblPSubscriberDOBText, dcPSubscriberDOB, insuranceInfo.Primary.SubscriberDOB, "");
            }
            else
                tblPInsurance.Visible = false;

            if (insuranceInfo.Secondary.Enabled && (IVDocumentProperties.SecondaryInsurance.Name.HasValue() || ivDocumentAndVendorList.DocumentTypeList.Contains(vendor.DocumentType)))               
            {
                lblSInsuranceText.Text = insuranceInfo.Secondary.Label;
                propertiesHelper(trSInsuranceInNetwork, lblSInsuranceInNetwork, ddlSInsuranceInNetwork, insuranceInfo.Secondary.ProviderAndFacilityInNetwork, IVDocumentProperties.SecondaryInsurance.ProviderAndFacilityInNetwork);
                propertiesHelper(trSInsuranceName, lblSInsuranceNameText, tbxSInsuranceName, insuranceInfo.Secondary.Name, IVDocumentProperties.SecondaryInsurance.Name);
                propertiesHelper(trSInsuranceType, lblSInsuranceTypeText, tbxSInsuranceType, insuranceInfo.Secondary.Type, IVDocumentProperties.SecondaryInsurance.Type);
                propertiesHelper(trSInsuranceAddress1, lblSInsuranceAddress1Text, tbxSInsuranceAddress1, insuranceInfo.Secondary.Address1, IVDocumentProperties.SecondaryInsurance.Address.AddressLine1);
                propertiesHelper(trSInsuranceAddress2, lblSInsuranceAddress2Text, tbxSInsuranceAddress2, insuranceInfo.Secondary.Address2, IVDocumentProperties.SecondaryInsurance.Address.AddressLine2);
                propertiesHelper(trSInsuranceCity, lblSInsuranceCityText, tbxSInsuranceCity, insuranceInfo.Secondary.City, IVDocumentProperties.SecondaryInsurance.Address.City);
                propertiesHelperForDDL(trSInsuranceState, lblSInsuranceStateText, ddlSInsuranceState, insuranceInfo.Secondary.State, IVDocumentProperties.SecondaryInsurance.Address.State, ListOfStates);
                propertiesHelper(trSInsuranceZip, lblSInsuranceZipText, tbxSInsuranceZip, insuranceInfo.Secondary.Zip, IVDocumentProperties.SecondaryInsurance.Address.ZipCode);
                tbxSInsuranceZip2.Text = IVDocumentProperties.SecondaryInsurance.Address.ZipCode4;

                propertiesHelper(trSInsurancePhone, lblSInsurancePhone, tbxSInsurancePhone1, insuranceInfo.Secondary.Phone, IVDocumentProperties.SecondaryInsurance.Phone.AreaCode);
                propertiesHelper(trSInsurancePhone, null, tbxSInsurancePhone2, insuranceInfo.Secondary.Phone, IVDocumentProperties.SecondaryInsurance.Phone.Prefix);
                propertiesHelper(trSInsurancePhone, null, tbxSInsurancePhone3, insuranceInfo.Secondary.Phone, IVDocumentProperties.SecondaryInsurance.Phone.Suffix);
                propertiesHelper(trSInsurancePolicyNumber, lblSInsurancePolicyNumberText, tbxSInsurancePolicyNumber, insuranceInfo.Secondary.PolicyNumber, IVDocumentProperties.SecondaryInsurance.PolicyNumber);
                propertiesHelper(trSInsurancePatientEmployer, lblSInsurancePatientEmployerText, tbxSInsurancePatientEmployer, insuranceInfo.Secondary.PatientEmployer, IVDocumentProperties.SecondaryInsurance.PatientEmployer);
                propertiesHelper(trSInsuranceNameOfPolicyHolder, lblSInsuranceNameOfPolicyHolderText, tbxSInsuranceNameOfPolicyHolder, insuranceInfo.Secondary.NameOfPolicyHolder, IVDocumentProperties.SecondaryInsurance.NameOfPolicyHolder);
                if (IVDocumentProperties.SecondaryInsurance.NameOfPolicyHolder.ToLower() == "self" && vendor.DocumentType == "SkinSubstituteSmithNephewIVDocument")
                {
                    trSInsurancePolicyHolderDOB.Visible = false;
                    trSInsuranceRelationToPatient.Visible = false;
                }
                else
                {
                    if (IVDocumentProperties.SecondaryInsurance.PolicyHolderDOB.HasValue)
                        propertiesHelper(trSInsurancePolicyHolderDOB, lblSInsurancePolicyHolderDOBText, dcSInsurancePolicyHolderDOB, insuranceInfo.Secondary.PolicyHolderDOB, IVDocumentProperties.SecondaryInsurance.PolicyHolderDOB.Value.ToShortDateString());
                    else
                        propertiesHelper(trSInsurancePolicyHolderDOB, lblSInsurancePolicyHolderDOBText, dcSInsurancePolicyHolderDOB, insuranceInfo.Secondary.PolicyHolderDOB, "");

                    propertiesHelper(trSInsuranceRelationToPatient, lblSInsuranceRelationToPatientText, tbxSInsuranceRelationToPatient, insuranceInfo.Secondary.RelationToPatient, IVDocumentProperties.SecondaryInsurance.RelationToPatient);

                }
                propertiesHelper(trSInsuranceGroupName, lblSInsuranceGroupNameText, tbxSInsuranceGroupName, insuranceInfo.Secondary.GroupName, IVDocumentProperties.SecondaryInsurance.GroupName);
                propertiesHelper(trSInsuranceGroupNumber, lblSInsuranceGroupNumberText, tbxSInsuranceGroupNumber, insuranceInfo.Secondary.GroupNumber, IVDocumentProperties.SecondaryInsurance.GroupNumber);
                if (IVDocumentProperties.SecondaryInsurance.PreferredProvider.HasValue)
                    propertiesHelper(trSInsurancePreferredProvider, lblSInsurancePreferredProviderText, ddlSInsurancePreferredProvider, insuranceInfo.Secondary.PreferredProvider, IVDocumentProperties.SecondaryInsurance.PreferredProvider.Value ? "Yes" : "No");
                else
                    propertiesHelper(trSInsurancePreferredProvider, lblSInsurancePreferredProviderText, ddlSInsurancePreferredProvider, insuranceInfo.Secondary.PreferredProvider, "");

                propertiesHelper(trSInsuranceParticipatingStatus, lblSInsuranceParticipatingStatusText, ddlSInsuranceParticipatingStatus, insuranceInfo.Secondary.ParticipatingStatus, IVDocumentProperties.SecondaryInsurance.ParticipatingStatus);
                propertiesHelper(trSInsurancePatientEmployer, lblSInsurancePatientEmployerText, tbxSInsurancePatientEmployer, insuranceInfo.Secondary.PatientEmployer, IVDocumentProperties.SecondaryInsurance.PatientEmployer);
                propertiesHelper(trSInsuranceID, lblSInsuranceIDText, tbxSInsuranceID, insuranceInfo.Secondary.InsuranceID, IVDocumentProperties.SecondaryInsurance.InsuranceID);
                propertiesHelper(trSSubscriberName, lblSSubscriberNameText, tbxSSubscriberName, insuranceInfo.Secondary.SubscriberName, IVDocumentProperties.SecondaryInsurance.SubscriberName);
                if (IVDocumentProperties.SecondaryInsurance.SubscriberDOB.HasValue)
                    propertiesHelper(trSSubscriberDOB, lblSSubscriberDOBText, dcSSubscriberDOB, insuranceInfo.Secondary.SubscriberDOB, IVDocumentProperties.SecondaryInsurance.SubscriberDOB.Value.ToShortDateString());
                else
                    propertiesHelper(trSSubscriberDOB, lblSSubscriberDOBText, dcSSubscriberDOB, insuranceInfo.Secondary.SubscriberDOB, "");
            }
            else
                tblSInsurance.Visible = false;

            //tertiary Insurance section
            if (insuranceInfo.Tertiary.Enabled && (IVDocumentProperties.TertiaryInsurance.Name.HasValue() || vendor.DocumentType == "SkinSubstituteSmithNephewIVDocument"))
            {
                lblTInsuranceText.Text = insuranceInfo.Tertiary.Label;
                propertiesHelper(trTInsuranceName, lblTInsuranceNameText, tbxTInsuranceName, insuranceInfo.Tertiary.Name, IVDocumentProperties.TertiaryInsurance.Name);
                propertiesHelper(trTInsuranceType, lblTInsuranceTypeText, tbxTInsuranceType, insuranceInfo.Tertiary.Type, IVDocumentProperties.TertiaryInsurance.Type);
                propertiesHelper(trTInsuranceAddress1, lblTInsuranceAddress1Text, tbxTInsuranceAddress1, insuranceInfo.Tertiary.Address1, IVDocumentProperties.TertiaryInsurance.Address.AddressLine1);
                propertiesHelper(trTInsuranceAddress2, lblTInsuranceAddress2Text, tbxTInsuranceAddress2, insuranceInfo.Tertiary.Address2, IVDocumentProperties.TertiaryInsurance.Address.AddressLine2);
                propertiesHelper(trTInsuranceCity, lblTInsuranceCityText, tbxTInsuranceCity, insuranceInfo.Tertiary.City, IVDocumentProperties.TertiaryInsurance.Address.City);
                propertiesHelperForDDL(trTInsuranceState, lblTInsuranceStateText, ddlTInsuranceState, insuranceInfo.Tertiary.State, IVDocumentProperties.TertiaryInsurance.Address.State, ListOfStates);
                propertiesHelper(trTInsuranceZip, lblTInsuranceZipText, tbxTInsuranceZip, insuranceInfo.Tertiary.Zip, IVDocumentProperties.TertiaryInsurance.Address.ZipCode);
                tbxTInsuranceZip2.Text = IVDocumentProperties.TertiaryInsurance.Address.ZipCode4;

                propertiesHelper(trTInsurancePhone, lblTInsurancePhone, tbxTInsurancePhone1, insuranceInfo.Tertiary.Phone, IVDocumentProperties.TertiaryInsurance.Phone.AreaCode);
                propertiesHelper(trTInsurancePhone, null, tbxTInsurancePhone2, insuranceInfo.Tertiary.Phone, IVDocumentProperties.TertiaryInsurance.Phone.Prefix);
                propertiesHelper(trTInsurancePhone, null, tbxTInsurancePhone3, insuranceInfo.Tertiary.Phone, IVDocumentProperties.TertiaryInsurance.Phone.Suffix);
                propertiesHelper(trTInsurancePolicyNumber, lblTInsurancePolicyNumberText, tbxTInsurancePolicyNumber, insuranceInfo.Tertiary.PolicyNumber, IVDocumentProperties.TertiaryInsurance.PolicyNumber);

                propertiesHelper(trTInsuranceNameOfPolicyHolder, lblTInsuranceNameOfPolicyHolderText, tbxTInsuranceNameOfPolicyHolder, insuranceInfo.Tertiary.NameOfPolicyHolder, IVDocumentProperties.TertiaryInsurance.NameOfPolicyHolder);
               
                

                if (IVDocumentProperties.TertiaryInsurance.NameOfPolicyHolder.ToLower() == "self")
                {
                    trTInsurancePolicyHolderDOB.Visible = false;
                    trTInsuranceRelationToPatient.Visible = false;
                }
                else
                {
                    if (IVDocumentProperties.TertiaryInsurance.PolicyHolderDOB.HasValue)
                        propertiesHelper(trTInsurancePolicyHolderDOB, lblTInsurancePolicyHolderDOBText, dcTInsurancePolicyHolderDOB, insuranceInfo.Tertiary.PolicyHolderDOB, IVDocumentProperties.TertiaryInsurance.PolicyHolderDOB.Value.ToShortDateString());
                    else
                        propertiesHelper(trTInsurancePolicyHolderDOB, lblTInsurancePolicyHolderDOBText, dcTInsurancePolicyHolderDOB, insuranceInfo.Tertiary.PolicyHolderDOB, "");

                    propertiesHelper(trTInsuranceRelationToPatient, lblTInsuranceRelationToPatientText, tbxTInsuranceRelationToPatient, insuranceInfo.Tertiary.RelationToPatient, IVDocumentProperties.TertiaryInsurance.RelationToPatient);
                }

                
                propertiesHelper(trTInsuranceGroupName, lblTInsuranceGroupNameText, tbxTInsuranceGroupName, insuranceInfo.Tertiary.GroupName, IVDocumentProperties.TertiaryInsurance.GroupName);
                propertiesHelper(trTInsuranceGroupNumber, lblTInsuranceGroupNumberText, tbxTInsuranceGroupNumber, insuranceInfo.Tertiary.GroupNumber, IVDocumentProperties.TertiaryInsurance.GroupNumber);
                if (IVDocumentProperties.TertiaryInsurance.PreferredProvider.HasValue)
                    propertiesHelper(trTInsurancePreferredProvider, lblTInsurancePreferredProviderText, ddlTInsurancePreferredProvider, insuranceInfo.Tertiary.PreferredProvider, IVDocumentProperties.TertiaryInsurance.PreferredProvider.Value ? "Yes" : "No");
                else
                    propertiesHelper(trTInsurancePreferredProvider, lblTInsurancePreferredProviderText, ddlTInsurancePreferredProvider, insuranceInfo.Tertiary.PreferredProvider, "");

                propertiesHelper(trTInsuranceParticipatingStatus, lblTInsuranceParticipatingStatusText, ddlTInsuranceParticipatingStatus, insuranceInfo.Tertiary.ParticipatingStatus, IVDocumentProperties.TertiaryInsurance.ParticipatingStatus);
                propertiesHelper(trTInsurancePatientEmployer, lblTInsurancePatientEmployerText, tbxTInsurancePatientEmployer, insuranceInfo.Tertiary.PatientEmployer, IVDocumentProperties.TertiaryInsurance.PatientEmployer);
            }
            else
                tblTInsurance.Visible = false;
        }
        else
            cgInsuranceInfo.Visible = false;

        #endregion

        #region Facility Info Section

        SkinSubstituteIVFacilityInfoSection facilityInfo = vendor.FacilityInformation;

        if (facilityInfo.Section.Enabled)
        {
            propertiesHelper(trFacilityName, lblFacilityNameText, tbxFacilityName, facilityInfo.FacilityName, IVDocumentProperties.FacilityInfo.FacilityName);
            propertiesHelper(trContactName, lblContactNameText, tbxContactName, facilityInfo.ContactName, IVDocumentProperties.FacilityInfo.ContactName);
            propertiesHelper(trFacilityContactName, lblFacilityContactNameText, tbxFacilityContactName, facilityInfo.FacilityRequestorContactName, IVDocumentProperties.FacilityInfo.FacilityRequestorcontactName);
            propertiesHelper(trContactEmail, lblContactEmailText, tbxContactEmail, facilityInfo.ContactEmail, IVDocumentProperties.FacilityInfo.ContactEmail);
            propertiesHelper(trFacilityComponentOfCare, lblFacilityComponentOfCareText, tbxFacilityComponentOfCare, facilityInfo.FacilityComponentOfCare, IVDocumentProperties.FacilityInfo.FacilityComponentOfCare);
            propertiesHelper(trFacilityCustomerAccount, lblFacilityCustomerAccountText, TbxFacilityCustomerAccount, facilityInfo.FacilityCustomerAccount, IVDocumentProperties.FacilityInfo.FacilityCustomerAccount);
            propertiesHelper(trFacilityAddress1, lblFacilityAddress1Text, tbxFacilityAddress1, facilityInfo.FacilityAddress1, IVDocumentProperties.FacilityInfo.FacilityAddress.AddressLine1);
            propertiesHelper(trFacilityAddress2, lblFacilityAddress2Text, tbxFacilityAddress2, facilityInfo.FacilityAddress2, IVDocumentProperties.FacilityInfo.FacilityAddress.AddressLine2);
            propertiesHelper(trFacilityCity, lblFacilityCityText, tbxFacilityCity, facilityInfo.FacilityCity, IVDocumentProperties.FacilityInfo.FacilityAddress.City);
            propertiesHelperForDDL(trFacilityState, lblFacilityStateText, ddlFacilityState, facilityInfo.FacilityState, IVDocumentProperties.FacilityInfo.FacilityAddress.State, ListOfStates);
            propertiesHelper(trFacilityZip, lblFacilityZipText, tbxFacilityZip, facilityInfo.FacilityZip, IVDocumentProperties.FacilityInfo.FacilityAddress.ZipCode);
            tbxFacilityZip2.Text = IVDocumentProperties.FacilityInfo.FacilityAddress.ZipCode4;
            propertiesHelper(trFacilityPhone, lblFacilityPhoneText, tbxFacilityPhone1, facilityInfo.FacilityPhone, IVDocumentProperties.FacilityInfo.FacilityPhone.AreaCode);
            propertiesHelper(trFacilityPhone, null, tbxFacilityPhone2, facilityInfo.FacilityPhone, IVDocumentProperties.FacilityInfo.FacilityPhone.Prefix);
            propertiesHelper(trFacilityPhone, null, tbxFacilityPhone3, facilityInfo.FacilityPhone, IVDocumentProperties.FacilityInfo.FacilityPhone.Suffix);
            propertiesHelper(trFacilityFax, lblFacilityFaxText, tbxFacilityFax1, facilityInfo.FacilityFax, IVDocumentProperties.FacilityInfo.FacilityFax.AreaCode);
            propertiesHelper(trFacilityFax, null, tbxFacilityFax2, facilityInfo.FacilityFax, IVDocumentProperties.FacilityInfo.FacilityFax.Prefix);
            propertiesHelper(trFacilityFax, null, tbxFacilityFax3, facilityInfo.FacilityFax, IVDocumentProperties.FacilityInfo.FacilityFax.Suffix);
            propertiesHelper(trFacilityNPI, lblFacilityNPIText, tbxFacilityNPI, facilityInfo.FacilityNPI, IVDocumentProperties.FacilityInfo.FacilityNPI);
            propertiesHelper(trFacilityTaxID, lblFacilityTaxIDText, tbxFacilityTaxID, facilityInfo.FacilityTaxID, IVDocumentProperties.FacilityInfo.FacilityTaxID);
            propertiesHelper(trFacilityMedicaidProviderNumber, lblFacilityMedicaidProviderNumberText, tbxFacilityMedicaidProviderNumber, facilityInfo.FacilityMedicaidProviderNumber, IVDocumentProperties.FacilityInfo.FacilityMedicaidProviderNumber);
            propertiesHelper(trFacilityPlaceOfService, lblFacilityPlaceOfServiceText, ddlFacilityPlaceOfService, facilityInfo.FacilityPlaceOfService, IVDocumentProperties.FacilityInfo.FacilityPlaceOfService);
            propertiesHelper(trFacilityMedicareContractor, lblFacilityMedicareContractorText, tbxFacilityMedicareContractor, facilityInfo.FacilityMedicareContractor, IVDocumentProperties.FacilityInfo.FacilityMedicareContractor);
            propertiesHelper(trFacilityTreatmentSetting, lblFacilityTreatmentSettingText, ddlFacilityTreatmentSetting, facilityInfo.FacilityTreatmentSetting, IVDocumentProperties.FacilityInfo.FacilityTreatmentSetting);
            propertiesHelper(trFacilityTreatmentSettingOther, lblFacilityTreatmentSettingOtherText, tbxFacilityTreatmentSettingOther, facilityInfo.FacilityTreatmentSettingOther, IVDocumentProperties.FacilityInfo.FacilityTreatmentSettingOther);
            propertiesHelper(trFacilityContactPhone, lblFacilityContactPhoneText, tbxFacilityContactPhone1, facilityInfo.FacilityRequestorContactPhone, IVDocumentProperties.FacilityInfo.FacilityRequestorcontactPhone.AreaCode);
            propertiesHelper(trFacilityContactPhone, null, tbxFacilityContactPhone2, facilityInfo.FacilityRequestorContactPhone, IVDocumentProperties.FacilityInfo.FacilityRequestorcontactPhone.Prefix);
            propertiesHelper(trFacilityContactPhone, null, tbxFacilityContactPhone3, facilityInfo.FacilityRequestorContactPhone, IVDocumentProperties.FacilityInfo.FacilityRequestorcontactPhone.Suffix);
            if (vendor.ProductName == "TheraSkin")
                lblFacilityMedicareContractorWarning.Text = "Unless otherwise specified, vendor will assume local jurisdiction.";

            if (vendor.ProductName == "Apligraf")
                lblAddressWarning.Text = "If the Facility Address listed above is incorrect, please contact Organogenesis to verify a new address.";
            propertiesHelper(trFacilityAdministrator, lblFacilityAdministratorText, tbxFacilityAdministrator, facilityInfo.FacilityAdministrator, IVDocumentProperties.FacilityInfo.FacilityAdministrator);
            propertiesHelper(trFacilityPTAN, lblFacilityPTANText, tbxFacilityPTAN, facilityInfo.FacilityPTAN, IVDocumentProperties.FacilityInfo.FacilityPTAN);
            if (IVDocumentProperties.FacilityInfo.FacilityPreferredContactMethod.HasValue())
            {
                propertiesHelper(trFacilityPreferredContactMethod, lblFacilityPreferredContactMethod, ddlFacilityPreferredContactMethod, facilityInfo.FacilityPreferredContactMethod, IVDocumentProperties.FacilityInfo.FacilityPreferredContactMethod);
            }
            else
            {
                propertiesHelper(trFacilityPreferredContactMethod, lblFacilityPreferredContactMethod, ddlFacilityPreferredContactMethod, facilityInfo.FacilityPreferredContactMethod, "");
            }
            propertiesHelper(trFacilityContactFax, lblFacilityContactFaxText, tbxFacilityContactFax1, facilityInfo.FacilityContactFax, IVDocumentProperties.FacilityInfo.FacilityContactFax.AreaCode);
            propertiesHelper(trFacilityContactFax, null, tbxFacilityContactFax2, facilityInfo.FacilityContactFax, IVDocumentProperties.FacilityInfo.FacilityContactFax.Prefix);
            propertiesHelper(trFacilityContactFax, null, tbxFacilityContactFax3, facilityInfo.FacilityContactFax, IVDocumentProperties.FacilityInfo.FacilityContactFax.Suffix);
        }
        else
            cgFacilityInfo.Visible = false;

        #endregion

        #region Physician Info Section

        SkinSubstituteIVPhysicianInfoSection physicianInfo = vendor.PhysicianInformation;

        if (physicianInfo.Section.Enabled)
        {
            propertiesHelper(trPhysicianTitle, lblPhysicianTitleText, tbxPhysicianTitle, physicianInfo.PhysicianTitle, IVDocumentProperties.PhysicianInfo.PhysicianTitle);
            if (physicianInfo.PhysicianFullName.Enabled)
            {
                propertiesHelper(trPhysicianName, lblPhysicianNameText, tbxPhysicianName, physicianInfo.PhysicianName, IVDocumentProperties.PhysicianInfo.PhysicianFullName);
            }
            else
            {
                propertiesHelper(trPhysicianName, lblPhysicianNameText, tbxPhysicianName, physicianInfo.PhysicianName, IVDocumentProperties.PhysicianInfo.PhysicianName);
            }
            propertiesHelper(trPhysicianSpeciality, lblPhysicianSpecialityText, tbxPhysicianSpeciality, physicianInfo.PhysicianSpeciality, IVDocumentProperties.PhysicianInfo.PhysicianSpeciality);
            propertiesHelper(trPhysicianAddress1, lblPhysicianAddress1Text, tbxPhysicianAddress1, physicianInfo.PhysicianAddress1, IVDocumentProperties.PhysicianInfo.PhysicianAddress.AddressLine1);
            propertiesHelper(trPhysicianAddress2, lblPhysicianAddress2Text, tbxPhysicianAddress2, physicianInfo.PhysicianAddress2, IVDocumentProperties.PhysicianInfo.PhysicianAddress.AddressLine2);
            propertiesHelper(trPhysicianCity, lblPhysicianCityText, tbxPhysicianCity, physicianInfo.PhysicianCity, IVDocumentProperties.PhysicianInfo.PhysicianAddress.City);
            propertiesHelperForDDL(trPhysicianState, lblPhysicianStateText, ddlPhysicianState, physicianInfo.PhysicianState, IVDocumentProperties.PhysicianInfo.PhysicianAddress.State, ListOfStates);
            propertiesHelper(trPhysicianZip, lblPhysicianZipText, tbxPhysicianZip, physicianInfo.PhysicianZip, IVDocumentProperties.PhysicianInfo.PhysicianAddress.ZipCode);
            tbxPhysicianZip2.Text = IVDocumentProperties.PhysicianInfo.PhysicianAddress.ZipCode4;
            propertiesHelper(trPhysicianPhone, lblPhysicianPhoneText, tbxPhysicianPhone1, physicianInfo.PhysicianPhone, IVDocumentProperties.PhysicianInfo.PhysicianPhone.AreaCode);
            propertiesHelper(trPhysicianPhone, null, tbxPhysicianPhone2, physicianInfo.PhysicianPhone, IVDocumentProperties.PhysicianInfo.PhysicianPhone.Prefix);
            propertiesHelper(trPhysicianPhone, null, tbxPhysicianPhone3, physicianInfo.PhysicianPhone, IVDocumentProperties.PhysicianInfo.PhysicianPhone.Suffix);
            propertiesHelper(trPhysicianFax, lblPhysicianFaxText, tbxPhysicianFax1, physicianInfo.PhysicianFax, IVDocumentProperties.PhysicianInfo.PhysicianFax.AreaCode);
            propertiesHelper(trPhysicianFax, null, tbxPhysicianFax2, physicianInfo.PhysicianFax, IVDocumentProperties.PhysicianInfo.PhysicianFax.Prefix);
            propertiesHelper(trPhysicianFax, null, tbxPhysicianFax3, physicianInfo.PhysicianFax, IVDocumentProperties.PhysicianInfo.PhysicianFax.Suffix);
            propertiesHelper(trPhysicianNPI, lblPhysicianNPIText, tbxPhysicianNPI, physicianInfo.PhysicianNPI, IVDocumentProperties.PhysicianInfo.PhysicianNPI);
            propertiesHelper(trPhysicianTaxID, lblPhysicianTaxIDText, tbxPhysicianTaxID, physicianInfo.PhysicianTaxID, IVDocumentProperties.PhysicianInfo.PhysicianTaxID);
            propertiesHelper(trPhysicianEmail, lblPhysicianEmailText, tbxPhysicianEmail, physicianInfo.PhysicianEmail, IVDocumentProperties.PhysicianInfo.PhysicianEmail);
            tdPhysicianVD.Visible = (vendor.DocumentType != "SkinSubstituteOrganogenesisIVDocument");
            propertiesHelper(trPhysicianPTAN, lblPhysicianPTANText, tbxPhysicianPTAN, physicianInfo.PhysicianPTAN, IVDocumentProperties.PhysicianInfo.PhysicianPTAN);
            propertiesHelper(trMedicarePTAN, lblMedicarePTANText, tbxMedicarePTAN, physicianInfo.MedicarePTAN, IVDocumentProperties.PhysicianInfo.MedicarePTAN);
            propertiesHelper(trPhysicianContactPerson, lblPhysicianContactPersonText, tbxPhysicianContactPerson, physicianInfo.ContactPerson, IVDocumentProperties.PhysicianInfo.ContactPerson);
            propertiesHelper(trPhysicianContactEmail, lblPhysicianContactEmailText, tbxPhysicianContactEmail, physicianInfo.ContactEmail, IVDocumentProperties.PhysicianInfo.ContactEmail);
            propertiesHelper(trPhysicianContactFax, lblPhysicianContactFaxText, tbxPhysicianContactFax1, physicianInfo.ContactFax, IVDocumentProperties.PhysicianInfo.ContactFax.AreaCode);
            propertiesHelper(trPhysicianContactFax, null, tbxPhysicianContactFax2, physicianInfo.ContactFax, IVDocumentProperties.PhysicianInfo.ContactFax.Prefix);
            propertiesHelper(trPhysicianContactFax, null, tbxPhysicianContactFax3, physicianInfo.ContactFax, IVDocumentProperties.PhysicianInfo.ContactFax.Suffix);
        }
        else
            cgPhysicianInfo.Visible = false;

        #endregion

        #region Research Info Section
        SkinSubstituteIVResearchInformationSection researchInfo = vendor.ResearchInformation;

        if (researchInfo.Section.Enabled)
        {
            cgResearchInformation.Title = researchInfo.Section.Label;
            propertiesHelper(trProductSelection, lblProductSelectionText, ddlProductSelection, researchInfo.ProductSelection, IVDocumentProperties.ResearchInfo.ProductSelection);
            if (IVDocumentProperties.ResearchInfo.TreatmentStartDate.HasValue)
                propertiesHelper(trTreatmentStartDate, lblTreatmentStartDateText, dcTreatmentStartDate, researchInfo.TreatmentStartDate, Formatting.NullableDateTimeToString(IVDocumentProperties.ResearchInfo.TreatmentStartDate));
            else
                propertiesHelper(trTreatmentStartDate, lblTreatmentStartDateText, dcTreatmentStartDate, researchInfo.TreatmentStartDate, DateTime.Now.ToShortDateString());
            propertiesHelper(trFrequency, lblFrequencyText, ddlFrequency, researchInfo.Frequency, IVDocumentProperties.ResearchInfo.Frequency);
            propertiesHelper(trNumberOfApplications, lblNumberOfApplicationsText, ddlNumberOfApplications, researchInfo.NumberOfApplications, IVDocumentProperties.ResearchInfo.NumberOfApplications);

            propertiesHelper(trApplicationCodes, lblAppCode_15271Text, chkAppCode_15271, researchInfo.AppCode_15271, "");
            if (IVDocumentProperties.ResearchInfo.AppCode_15271.HasValue)
                chkAppCode_15271.Checked = IVDocumentProperties.ResearchInfo.AppCode_15271.Value;
            propertiesHelper(trApplicationCodes, lblAppCode_15272Text, chkAppCode_15272, researchInfo.AppCode_15272, "");
            if (IVDocumentProperties.ResearchInfo.AppCode_15272.HasValue)
                chkAppCode_15272.Checked = IVDocumentProperties.ResearchInfo.AppCode_15272.Value;
            propertiesHelper(trApplicationCodes, lblAppCode_15273Text, chkAppCode_15273, researchInfo.AppCode_15273, "");
            if (IVDocumentProperties.ResearchInfo.AppCode_15273.HasValue)
                chkAppCode_15273.Checked = IVDocumentProperties.ResearchInfo.AppCode_15273.Value;
            propertiesHelper(trApplicationCodes, lblAppCode_15274Text, chkAppCode_15274, researchInfo.AppCode_15274, "");
            if (IVDocumentProperties.ResearchInfo.AppCode_15274.HasValue)
                chkAppCode_15274.Checked = IVDocumentProperties.ResearchInfo.AppCode_15274.Value;
            propertiesHelper(trApplicationCodes, lblAppCode_15275Text, chkAppCode_15275, researchInfo.AppCode_15275, "");
            if (IVDocumentProperties.ResearchInfo.AppCode_15275.HasValue)
                chkAppCode_15275.Checked = IVDocumentProperties.ResearchInfo.AppCode_15275.Value;
            propertiesHelper(trApplicationCodes, lblAppCode_15276Text, chkAppCode_15276, researchInfo.AppCode_15276, "");
            if (IVDocumentProperties.ResearchInfo.AppCode_15276.HasValue)
                chkAppCode_15276.Checked = IVDocumentProperties.ResearchInfo.AppCode_15276.Value;
            propertiesHelper(trApplicationCodes, lblAppCode_15277Text, chkAppCode_15277, researchInfo.AppCode_15277, "");
            if (IVDocumentProperties.ResearchInfo.AppCode_15277.HasValue)
                chkAppCode_15277.Checked = IVDocumentProperties.ResearchInfo.AppCode_15277.Value;
            propertiesHelper(trApplicationCodes, lblAppCode_15278Text, chkAppCode_15278, researchInfo.AppCode_15278, "");
            if (IVDocumentProperties.ResearchInfo.AppCode_15278.HasValue)
                chkAppCode_15278.Checked = IVDocumentProperties.ResearchInfo.AppCode_15278.Value;

            propertiesHelper(divResearchWoundsHeader, ResearchWoundsQuickViewHeader, null, researchInfo.ResearchWoundsHeader, "");
            tblResearchWounds.Visible = researchInfo.ResearchWoundsDetails.Enabled;
            divBreaktblResearchWounds.Visible = researchInfo.ResearchWoundsDetails.Enabled;
            tblResearchInformation.Visible = researchInfo.ResearchInformationDetails.Enabled;
            propertiesHelper(trApplicationCodes, lblApplicationCodesText, null, researchInfo.ApplicationCodes, "");

            propertiesHelper(divICDResearchCodes, lblICDResearchText, null, researchInfo.ICDResearch, "");
            #region ICD9
            if (NetHealth.WoundExpert.Business.ICD9.ICD9Enabled(visit.VisitDate.Value))
            {
                List<NetHealth.WoundExpert.Documents.ICD9> selectedICD9Codes = new List<NetHealth.WoundExpert.Documents.ICD9>();
                selectedICD9Codes.AddRange(IVDocumentProperties.ICD9Codes);
                IVDocumentProperties.ICD9Codes.Clear();
                if (superBill != null && problemList != null)
                {
                    IVDocumentProperties.ICD9Codes.AddRange(superBill.ICD9Codes);
                    foreach (var ICD9 in problemList.ActiveICD9s)
                    {
                        if (!IVDocumentProperties.ICD9Codes.Any(icd9 => icd9.ICD9Code == ICD9.ICD9Code))
                            IVDocumentProperties.ICD9Codes.Add(ICD9);
                    }
                }
                else if (superBill != null && problemList == null)
                {
                    IVDocumentProperties.ICD9Codes.AddRange(superBill.ICD9Codes);
                }
                else if (superBill == null && problemList != null)
                {
                    IVDocumentProperties.ICD9Codes.AddRange(problemList.ActiveICD9s);
                }

                propertiesColumnHeaderHelperWebControl(lblICD9ResearchCode, researchInfo.ICD9Section.ICD9Code);
                propertiesColumnHeaderHelperWebControl(lblICD9ResearchDescription, researchInfo.ICD9Section.Description);
                BuildICD9ResearchCodeRows(IVDocumentProperties.ICD9Codes, vendor.DocumentType, selectedICD9Codes);
            }
            else
            {
                tblICD9ResearchCodes.Visible = false;
            }
            #endregion
            #region ICD10
            if (visit.VisitDate.Value >= NetHealth.WoundExpert.Business.ICD10.ICDCodeSwitchDate)
            {
                tblICD10ResearchCodes.Visible = true;
                propertiesHelper(divIC10CodeSelectAll, chkICD10CodeSelectAll, null, researchInfo.IC10CodeSelectAll, "");
                List<NetHealth.WoundExpert.Documents.ICD10> selectedICD10Codes = new List<NetHealth.WoundExpert.Documents.ICD10>();
                selectedICD10Codes.AddRange(IVDocumentProperties.ICD10Codes);
                IVDocumentProperties.ICD10Codes.Clear();
                if (superBill != null && problemList != null)
                {
                    IVDocumentProperties.ICD10Codes.AddRange(superBill.ICD10Codes);

                    foreach (var prob in problemList.Problems)
                    {
                        var ICD10 = prob as ICD10Problem;
                        if (ICD10 != null && ICD10.Status == ProblemStatus.Active)
                        {
                            if (!IVDocumentProperties.ICD10Codes.Any(icd10 => icd10.ICD10Code == ICD10.ICD10.ICD10Code))
                                IVDocumentProperties.ICD10Codes.Add(ICD10.ICD10);
                        }
                    }
                }
                else if (superBill != null && problemList == null)
                {
                    IVDocumentProperties.ICD10Codes.AddRange(superBill.ICD10Codes);
                }
                else if (superBill == null && problemList != null)
                {
                    foreach (var prob in problemList.Problems)
                    {
                        var ICD10 = prob as ICD10Problem;
                        if (ICD10 != null && ICD10.Status == ProblemStatus.Active)
                            IVDocumentProperties.ICD10Codes.Add(ICD10.ICD10);
                    }
                }

                if (IVDocumentProperties.ICD10Codes.Count < 1 && IVDocumentProperties.ICD9Codes.Count < 1 && !ivDocumentAndVendorList.DocumentTypeList.Contains(vendor.DocumentType))                    
                    divICDResearchCodes.Visible = false;

                propertiesColumnHeaderHelperWebControl(lblICD10ResearchCode, researchInfo.ICD10Section.ICD10Code);
                propertiesColumnHeaderHelperWebControl(lblICD10ResearchDescription, researchInfo.ICD10Section.ICD10Description);
                BuildICD10ResearchCodeRows(IVDocumentProperties.ICD10Codes, vendor.DocumentType, selectedICD10Codes);
                chkICD10CodeSelectAll.Checked = (IVDocumentProperties.ICD10Codes.Count == selectedICD10Codes.Count && IVDocumentProperties.ICD10Codes.Count > 0);
                cstICD10Codes.Enabled = researchInfo.ICD10Section.ICD10Code.Status == SkinSubstituteStatus.Required;
                cstICD10Codes.ErrorMessage = researchInfo.ICD10Section.ICD10Code.StatusMessage;
                cstICD10Codes.Text = "* " + researchInfo.ICD10Section.ICD10Code.StatusMessage;
            }
            else
            {
                tblICD10ResearchCodes.Visible = false;
            }
        }
        else
        {
            cgResearchInformation.Visible = false;
            if (ivDocumentAndVendorList.DocumentTypeList.Contains(vendor.DocumentType)) {               
                if (problemList != null) {
                    foreach (var prob in problemList.Problems) {
                        NetHealth.WoundExpert.Documents.ICD10 ICD10obj = new NetHealth.WoundExpert.Documents.ICD10();
                        var ICD10 = prob as ICD10Problem;
                        if (ICD10 != null && ICD10.Status == ProblemStatus.Active)
                        {
                            if (!IVDocumentProperties.ICD10Codes.Any(icd10 => icd10.ICD10Code == ICD10.ICD10.ICD10Code))
                            {
                                IVDocumentProperties.ICD10Codes.Add(ICD10.ICD10);
                                ICD10obj.ICD10Code = ICD10.ICD10.ICD10Code + " - " + ICD10.ICD10.Description;
                                ICD10obj.Description = ICD10.ICD10.ICD10Code + " - " + ICD10.ICD10.Description;
                                ICD10CodeDescription.Add(ICD10obj);
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #endregion

        #region Wound Info
        SkinSubstituteIVWoundInfoSection woundInfo = vendor.WoundInformation;

        if (vendor.DocumentType == "SkinSubstituteOsirisIVDocument")
        {
            var woundDocumentList = woundDocuments.Where(w => w.LastAssessmentDate == visit.VisitDate);
            foreach (var wound in woundDocumentList)
            {
                ivWoundList.Add(CreateSkinSubstituteIVWound(wound));
            }
        }
        else
        {
            foreach (var wound in woundDocuments)
            {
                ivWoundList.Add(CreateSkinSubstituteIVWound(wound));
            }
        }


        foreach (var w in IVDocumentProperties.Wounds)
            selectedWoundDocumentIDs.Add(w.WoundDocumentID.Value);

        if (vendor.DocumentType == "SkinSubstituteApligrafIVDocument")
        {
            foreach (var wound in IVDocumentProperties.Wounds)
            {
                if (wound.WoundType == "Diabetic Ulcer" && wound.WoundLocation.Contains("Foot"))
                {
                    lblDFUWarning.Style["display"] = "";
                    lblICD10DFUWarning.Style["display"] = "";
                    break;
                }
            }
        }

        if (vendor.DocumentType != "SkinSubstituteOsirisIVDocument" && !ivDocumentAndVendorList.DocumentTypeList.Contains(vendor.DocumentType))            
        {
            IVDocumentProperties.Wounds.Clear();
            IVDocumentProperties.Wounds.AddRange(ivWoundList);

            if (!qvIVWoundsBound)
            {
                rptQVWoundListDiv.DataSource = IVDocumentProperties.Wounds.OrderBy(wound => wound.WoundNumber, new AlphanumComparator());
                rptQVWoundListDiv.DataBind();

                rptQVWoundInfo.DataSource = IVDocumentProperties.Wounds.OrderBy(wound => wound.WoundNumber, new AlphanumComparator());
                rptQVWoundInfo.DataBind();

                qvIVWoundsBound = true;
            }
        }
        else if (ivDocumentAndVendorList.DocumentTypeList.Contains(vendor.DocumentType))            
        {
            divWounds.Visible = false;
            divSkinSubstituteQuickViewDataEntry.Style["display"] = "none";
            trPrimaryICD10Code.Visible = false;
            trPrimaryICD9Code.Visible = false;
            brtag.Visible = false;

            propertiesHelper(divWoundInformationHeader, lblWoundInformationHeader, null, woundInfo.ResearchWoundsHeader, "");

            if (isModify == true)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Existing_Selected_Wounds", "SelectedWoundsDataInModify(" + IVDocumentProperties.Wounds.ToJSON() + ");", true);

                foreach (var w in IVDocumentProperties.Wounds)
                {
                    selectedWoundDocumentIDs.Add(w.WoundDocumentID.Value);
                    int index = ivWoundList.FindIndex(r => r.WoundDocumentID == w.WoundDocumentID);
                    if (index >= 0)
                    {
                        ivWoundList[index].WoundTreatedPreviously = w.WoundTreatedPreviously;
                        ivWoundList[index].ProductUsedToTreatWound = w.ProductUsedToTreatWound;
                        ivWoundList[index].NumberOfPreviousApplications = w.NumberOfPreviousApplications;
                        ivWoundList[index].WoundPrimaryICD10Code = w.WoundPrimaryICD10Code;
                        ivWoundList[index].WoundPrimaryICD10CodeDescription = w.WoundPrimaryICD10CodeDescription;
                        ivWoundList[index].WoundSecondaryICD10Code = w.WoundSecondaryICD10Code;
                        ivWoundList[index].WoundSecondaryICD10CodeDescription = w.WoundSecondaryICD10CodeDescription;
                        ivWoundList[index].WoundOther = w.WoundOther;
                        ivWoundList[index].WoundFreeOfInfection = w.WoundFreeOfInfection;
                    }
                }
            }

            IVDocumentProperties.Wounds.Clear();
            IVDocumentProperties.Wounds.AddRange(ivWoundList);

            if (!qvIVWoundsBound)
            {
                rptWoundInformationWoundList.DataSource = IVDocumentProperties.Wounds.OrderBy(wound => wound.WoundNumber, new AlphanumComparator());
                rptWoundInformationWoundList.DataBind();

                rptWoundInformation.DataSource = IVDocumentProperties.Wounds.OrderBy(wound => wound.WoundNumber, new AlphanumComparator());
                rptWoundInformation.DataBind();
            }
        }
        else
        {
            //research section - only load Research Wound List
            cgQVWoundInfo.Enabled = false;
            divWounds.Visible = false;
            cgWoundList.Visible = false;

            IVDocumentProperties.ResearchWounds.Clear();
            IVDocumentProperties.ResearchWounds.AddRange(ivWoundList);

            if (!rchIVWoundsBound)
            {
                rptResearchWoundListDiv.DataSource = IVDocumentProperties.ResearchWounds.OrderBy(wound => wound.WoundNumber, new AlphanumComparator());
                rptResearchWoundListDiv.DataBind();

                rptResearchWoundInfo.DataSource = IVDocumentProperties.ResearchWounds.OrderBy(wound => wound.WoundNumber, new AlphanumComparator());
                rptResearchWoundInfo.DataBind();

                rchIVWoundsBound = true;
            }
        }
        #region ICD9

        IVDocumentProperties.ICD9Codes.Clear();
        if (superBill != null && problemList != null)
        {
            IVDocumentProperties.ICD9Codes.AddRange(superBill.ICD9Codes);
            foreach (var ICD9 in problemList.ActiveICD9s)
            {
                if (!IVDocumentProperties.ICD9Codes.Any(icd9 => icd9.ICD9Code == ICD9.ICD9Code))
                    IVDocumentProperties.ICD9Codes.Add(ICD9);
            }
        }
        else if (superBill != null && problemList == null)
        {
            IVDocumentProperties.ICD9Codes.AddRange(superBill.ICD9Codes);
        }
        else if (superBill == null && problemList != null)
        {
            IVDocumentProperties.ICD9Codes.AddRange(problemList.ActiveICD9s);
        }

        if (woundInfo.ICD9Section.Enabled && NetHealth.WoundExpert.Business.ICD9.ICD9Enabled(visit.VisitDate.Value))
        {
            if (vendor.DocumentType == "SkinSubstituteApligrafIVDocument")
            {
                tblICD9Codes.Visible = false;
                tblICD9Codesddls.Visible = true;
                icd9ApligrafHeader.Visible = true;

                ddlPrimaryICD9Code.Items.Insert(0, new ListItem("", ""));
                List<string> truncatedICD9Descriptions = new List<string>();
                foreach (var icd9 in IVDocumentProperties.ICD9Codes)
                {
                    string description = "";
                    if (icd9.Description.Length > 65)
                        description = icd9.Description.Substring(0, 65) + "...";
                    else
                        description = icd9.Description;
                    ddlPrimaryICD9Code.Items.Add(new ListItem(icd9.ICD9Code + " - " + description, icd9.ICD9Code + "||" + icd9.Description));
                    truncatedICD9Descriptions.Add(description);
                }
                ddlPrimaryICD9Code.Attributes["onchange"] = String.Format("SetICD9Code($(this), $('#{0}'));", lblSelectedPrimaryICD9Code.ClientID);
                if (IVDocumentProperties.PrimaryICD9Code.ICD9Code.HasValue())
                {
                    ddlPrimaryICD9Code.SelectedValue = IVDocumentProperties.PrimaryICD9Code.ICD9Code + "||" + IVDocumentProperties.PrimaryICD9Code.Description;
                    lblSelectedPrimaryICD9Code.Text = IVDocumentProperties.PrimaryICD9Code.ICD9Code + " - " + IVDocumentProperties.PrimaryICD9Code.Description;
                }

                ddlSecondaryICD9Code.Items.Insert(0, new ListItem("", ""));
                int count = 0;
                foreach (var icd9 in IVDocumentProperties.ICD9Codes)
                {
                    ddlSecondaryICD9Code.Items.Add(new ListItem(icd9.ICD9Code + " - " + truncatedICD9Descriptions[count], icd9.ICD9Code + "||" + icd9.Description));
                    count++;
                }
                ddlSecondaryICD9Code.Attributes["onchange"] = String.Format("SetICD9Code($(this), $('#{0}'));", lblSelectedSecondaryICD9Code.ClientID);
                if (IVDocumentProperties.SecondaryICD9Code.ICD9Code.HasValue())
                {
                    ddlSecondaryICD9Code.SelectedValue = IVDocumentProperties.SecondaryICD9Code.ICD9Code + "||" + IVDocumentProperties.SecondaryICD9Code.Description;
                    lblSelectedSecondaryICD9Code.Text = IVDocumentProperties.SecondaryICD9Code.ICD9Code + " - " + IVDocumentProperties.SecondaryICD9Code.Description;
                }
            }
            else
            {
                icd9Header.Visible = true;
                lblICD9Section.Text = woundInfo.ICD9Section.Label;
                propertiesColumnHeaderHelperWebControl(lblICD9, woundInfo.ICD9Section.ICD9Code);
                propertiesColumnHeaderHelperWebControl(lblICD9Desc, woundInfo.ICD9Section.Description);
                BuildICD9CodeRows(IVDocumentProperties.ICD9Codes);

            }
        }
        #endregion

        #region ICD10

        IVDocumentProperties.ICD10Codes.Clear();
        if (superBill != null && problemList != null)
        {
            IVDocumentProperties.ICD10Codes.AddRange(superBill.ICD10Codes);
            foreach (var prob in problemList.Problems)
            {
                var ICD10 = prob as ICD10Problem;
                if (ICD10 != null && ICD10.Status == ProblemStatus.Active)
                {
                    if (!IVDocumentProperties.ICD10Codes.Any(icd10 => icd10.ICD10Code == ICD10.ICD10.ICD10Code))
                        IVDocumentProperties.ICD10Codes.Add(ICD10.ICD10);
                }
            }
        }
        else if (superBill != null && problemList == null)
        {
            IVDocumentProperties.ICD10Codes.AddRange(superBill.ICD10Codes);
        }
        else if (superBill == null && problemList != null)
        {
            foreach (var prob in problemList.Problems)
            {
                var ICD10 = prob as ICD10Problem;
                if (ICD10 != null && ICD10.Status == ProblemStatus.Active)
                {
                    IVDocumentProperties.ICD10Codes.Add(ICD10.ICD10);
                }
            }
        }

        if (woundInfo.ICD10Section.Enabled && NetHealth.WoundExpert.Business.ICD10.ICD10Enabled(visit.VisitDate.Value))
        {
            if (vendor.DocumentType == "SkinSubstituteApligrafIVDocument")
            {
                tblICD10Codes.Visible = false;
                tblICD10Codesddls.Visible = true;
                icd10ApligrafHeader.Visible = true;

                ddlPrimaryICD10Code.Items.Insert(0, new ListItem("", ""));
                List<string> truncatedICD10Descriptions = new List<string>();
                foreach (var icd10 in IVDocumentProperties.ICD10Codes)
                {
                    string description = "";
                    if (icd10.Description.Length > 65)
                        description = icd10.Description.Substring(0, 65) + "...";
                    else
                        description = icd10.Description;
                    ddlPrimaryICD10Code.Items.Add(new ListItem(icd10.ICD10Code + " - " + description, icd10.ICD10Code + "||" + icd10.Description));
                    truncatedICD10Descriptions.Add(description);
                }
                ddlPrimaryICD10Code.Attributes["onchange"] = String.Format("SetICD10Code($(this), $('#{0}'));", lblSelectedPrimaryICD10Code.ClientID);
                if (IVDocumentProperties.PrimaryICD10Code.ICD10Code.HasValue())
                {
                    ddlPrimaryICD10Code.SelectedValue = IVDocumentProperties.PrimaryICD10Code.ICD10Code + "||" + IVDocumentProperties.PrimaryICD10Code.Description;
                    lblSelectedPrimaryICD10Code.Text = IVDocumentProperties.PrimaryICD10Code.ICD10Code + " - " + IVDocumentProperties.PrimaryICD10Code.Description;
                }

                ddlSecondaryICD10Code.Items.Insert(0, new ListItem("", ""));
                int count = 0;
                foreach (var icd10 in IVDocumentProperties.ICD10Codes)
                {
                    ddlSecondaryICD10Code.Items.Add(new ListItem(icd10.ICD10Code + " - " + truncatedICD10Descriptions[count], icd10.ICD10Code + "||" + icd10.Description));
                    count++;
                }
                ddlSecondaryICD10Code.Attributes["onchange"] = String.Format("SetICD10Code($(this), $('#{0}'));", lblSelectedSecondaryICD10Code.ClientID);
                if (IVDocumentProperties.SecondaryICD10Code.ICD10Code.HasValue())
                {
                    ddlSecondaryICD10Code.SelectedValue = IVDocumentProperties.SecondaryICD10Code.ICD10Code + "||" + IVDocumentProperties.SecondaryICD10Code.Description;
                    lblSelectedSecondaryICD10Code.Text = IVDocumentProperties.SecondaryICD10Code.ICD10Code + " - " + IVDocumentProperties.SecondaryICD10Code.Description;
                }
            }
            else
            {
                icd10Header.Visible = true;
                lblICD10Section.Text = woundInfo.ICD10Section.Label;
                propertiesColumnHeaderHelperWebControl(lblICD10, woundInfo.ICD10Section.ICD10Code);
                propertiesColumnHeaderHelperWebControl(lblICD10Desc, woundInfo.ICD10Section.ICD10Description);
                BuildICD10CodeRows(IVDocumentProperties.ICD10Codes);

            }
        }

        #endregion

        #endregion

        #region Product Ordering Section

        SkinSubstituteIVProductOrderingSection productOrdering = vendor.ProductOrdering;

        if (productOrdering.Section.Enabled)
        {
            if (vendor.ProductName == "TheraSkin")
            {
                propertiesHelper(trProductRequested, lblProductRequestedText, rblProductRequested, productOrdering.ProductRequested, IVDocumentProperties.ProductOrder.ProductRequested);
            }
            else
            {
                rblProductRequested.Visible = false;
                tbxProductRequested.Visible = true;
                propertiesHelper(trProductRequested, lblProductRequestedText, tbxProductRequested, productOrdering.ProductRequested, IVDocumentProperties.ProductOrder.ProductRequested);
            }
            propertiesHelper(trDateOfProcedure, lblDateOfProcedureText, dcDateOfProcedure, productOrdering.DateOfProcedure, IVDocumentProperties.ProductOrder.DateOfProcedure.ToShortDateString());

            if (vendor.ProductName == "TheraSkin")
                lblDateOfProcedureWarning.Text = "Please allow 72 hours for Insurance Verification.";
            else
                trDateOfProcedureWarning.Visible = false;

            propertiesHelper(trNumberOfUnits, lblNumberOfUnitsText, tbxNumberOfUnits, productOrdering.NumberOfUnits, IVDocumentProperties.ProductOrder.NumberOfUnits.ToString());
            propertiesHelper(trProcedureSetting, lblProcedureSettingText, tbxProcedureSetting, productOrdering.ProcedureSetting, IVDocumentProperties.ProductOrder.ProcedureSetting);
            if (IVDocumentProperties.ProductOrder.TreatedWithProductPreviously.HasValue)
                propertiesHelper(trTreatedWithProductPreviously, lblTreatedWithProductPreviouslyText, ddlTreatedWithProductPreviously, productOrdering.TreatedWithProductPreviously, IVDocumentProperties.ProductOrder.TreatedWithProductPreviously.Value ? "Yes" : "No");
            else
                propertiesHelper(trTreatedWithProductPreviously, lblTreatedWithProductPreviouslyText, ddlTreatedWithProductPreviously, productOrdering.TreatedWithProductPreviously, "");

            if (IVDocumentProperties.ProductOrder.ContactAboutCostSharing.HasValue)
                propertiesHelper(trContactAboutCostSharing, lblContactAboutCostSharingText, ddlContactAboutCostSharing, productOrdering.ContactAboutCostSharing, IVDocumentProperties.ProductOrder.ContactAboutCostSharing.Value ? "Yes" : "No");
            else
                propertiesHelper(trContactAboutCostSharing, lblContactAboutCostSharingText, ddlContactAboutCostSharing, productOrdering.ContactAboutCostSharing, "");
        }
        else
            cgProductOrdering.Visible = false;

        #endregion

        #region Quick View IV Fields

        if (vendor.ProductName == "TheraSkin")
            lblQVSendFormText.Text = "Send " + vendor.ProductName + " Form(s)";
        else if (ivDocumentAndVendorList.DocumentTypeList.Contains(vendor.DocumentType))           
        {
            lblQVSendFormText.Text = "Send eIVR to " + vendor.ProductName;
            lblQVAcknowledgementText.Text = vendor.SkinSubstituteIVAcknowledgementText;
            lblAttestationTitle.Text = vendor.SkinSubstituteIVAcknowledgementTitle;
            if (IVDocumentProperties.Acknowledgement.HasValue)
            {
                chkAcknowledgement.Checked = IVDocumentProperties.Acknowledgement.Value;
            }
            divQVAttestationTitle.Visible = true;
            divQVAcknowledgement.Visible = true;
            divFooters.Attributes["class"] = divFooters.Attributes["class"].Replace("centered", "").Trim();
            divFooters.Style["padding-left"] = "25px";
            divFooters.Style["text-align"] = "justify";
        }
        else
            lblQVSendFormText.Text = "Send " + vendor.ProductName + " Form(s) to " + vendor.VendorName;

        if (!fromOrderDocument)
        {
            chkEligibility.Checked = true;
            chkEligibility.Style["display"] = "none";
            divIVTitle.Visible = false;
        }

        hdnIVDocumentType.Value = vendor.DocumentType;

        if (vendor.ProductName == "TheraSkin")
        {
            propertiesHelper(trQVProductRequested, lblQVProductRequestedText, rblQVProductRequested, vendor.ProductOrdering.ProductRequested, IVDocumentProperties.ProductOrder.ProductRequested, true);
        }
        else
        {
            rblQVProductRequested.Visible = false;
            tbxQVProductRequested.Visible = true;
            propertiesHelper(trQVProductRequested, lblQVProductRequestedText, tbxQVProductRequested, vendor.ProductOrdering.ProductRequested, IVDocumentProperties.ProductOrder.ProductRequested, true);
        }
        propertiesHelper(trQVUnitsRequested, lblQVUnitsRequestedText, tbxQVUnitsRequested, vendor.ProductOrdering.NumberOfUnits, IVDocumentProperties.ProductOrder.NumberOfUnits.ToString(), true);
        propertiesHelper(trQVDesiredProcedureDate, lblQVDesiredProcedureDateText, dtQVDesiredProcedureDate, vendor.ProductOrdering.DateOfProcedure, IVDocumentProperties.ProductOrder.DateOfProcedure.ToShortDateString(), true);

        if (vendor.ProductName == "TheraSkin")
            lblQVDesiredProcedureDateWarning.Text = "Please allow 72 hours for Insurance Verification.";
        else
            lblQVDesiredProcedureDateWarning.Visible = false;

        propertiesHelper(trQVFacilityPlaceOfService, lblQVFacilityPlaceOfServiceText, ddlQVFacilityPlaceOfService, vendor.FacilityInformation.FacilityPlaceOfService, IVDocumentProperties.FacilityInfo.FacilityPlaceOfService, true);
        propertiesHelper(trQVPInsuranceParticipatingStatus, lblQVPInsuranceParticipatingStatusText, ddlQVPInsuranceParticipatingStatus, vendor.InsuranceInformation.Primary.ParticipatingStatus, IVDocumentProperties.PrimaryInsurance.ParticipatingStatus, true);
        if (IVDocumentProperties.ProductOrder.TreatedWithProductPreviously.HasValue)
            propertiesHelper(trQVTreatedPreviously, lblQVTreatedPreviouslyText, ddlQVTreatedPreviously, vendor.ProductOrdering.TreatedWithProductPreviously, IVDocumentProperties.ProductOrder.TreatedWithProductPreviously.Value ? "Yes" : "No", true);
        else
            propertiesHelper(trQVTreatedPreviously, lblQVTreatedPreviouslyText, ddlQVTreatedPreviously, vendor.ProductOrdering.TreatedWithProductPreviously, "", true);

        propertiesHelper(trQVProcedureSetting, lblQVProcedureSettingText, tbxQVProcedureSetting, vendor.ProductOrdering.ProcedureSetting, IVDocumentProperties.ProductOrder.ProcedureSetting, true);
        if (IVDocumentProperties.ProductOrder.ContactAboutCostSharing.HasValue)
            propertiesHelper(trQVContactAboutCostSharing, lblQVContactAboutCostSharingText, ddlQVContactAboutCostSharing, vendor.ProductOrdering.ContactAboutCostSharing, IVDocumentProperties.ProductOrder.ContactAboutCostSharing.Value ? "Yes" : "No", true);
        else
            propertiesHelper(trQVContactAboutCostSharing, lblQVContactAboutCostSharingText, ddlQVContactAboutCostSharing, vendor.ProductOrdering.ContactAboutCostSharing, "", true);

        if (IVDocumentProperties.PrimaryInsurance.PreferredProvider.HasValue)
            propertiesHelper(trQVPInsurancePreferredProvider, lblQVPInsurancePreferredProviderText, ddlQVPInsurancePreferredProvider, insuranceInfo.Primary.PreferredProvider, IVDocumentProperties.PrimaryInsurance.PreferredProvider.Value ? "Yes" : "No", true);
        else
            propertiesHelper(trQVPInsurancePreferredProvider, lblQVPInsurancePreferredProviderText, ddlQVPInsurancePreferredProvider, insuranceInfo.Primary.PreferredProvider, "", true);


        chkEligibility.Text = "Check the patient's eligibility to " + vendor.ProductName + " procedure";

        #endregion

        #region "Lab Results Section"
        if (vendor.DocumentType == "SkinSubstituteMiMedxIVDocument")
        {
            SkinSubstituteIVLabResultsSection LabResults = vendor.LabResults;
            if (LabResults.Section.Enabled)
            {
                lblLabInformationSection.Text = LabResults.Section.Label;
                if (IVDocumentProperties.LabResults != null)
                {
                    propertiesHelper(trHbA1C, lblHbA1C, txtHbA1C, LabResults.HbA1C, IVDocumentProperties.LabResults.HbA1C);
                    propertiesHelper(trHbA1CDate, lblHbA1CDate, dcHbA1CDate, LabResults.HbA1CDate, IVDocumentProperties.LabResults.HbA1CDate.ToShortDateString());
                    propertiesHelper(trABI, lblABI, txtABI, LabResults.ABI, IVDocumentProperties.LabResults.ABI);
                    propertiesHelper(trABIDate, lblABIDate, dcABIDate, LabResults.ABIDate, IVDocumentProperties.LabResults.ABIDate.ToShortDateString());
                    propertiesHelper(trSerumCreatine, lblSerumCreatine, txtSerumCreatine, LabResults.SerumCreatinine, IVDocumentProperties.LabResults.SerumCreatinine);
                    propertiesHelper(trSerumCreatineDate, lblSerumCreatineDate, dcSerumCreatineDate, LabResults.SerumCreatinineDate, IVDocumentProperties.LabResults.SerumCreatinineDate.ToShortDateString());
                    propertiesHelper(trAlbumin, lblAlbumin, txtAlbumin, LabResults.Albumin, IVDocumentProperties.LabResults.Albumin);
                    propertiesHelper(trAlbuminDate, lblAlbuminDate, dcAlbuminDate, LabResults.AlbuminDate, IVDocumentProperties.LabResults.AlbuminDate.ToShortDateString());
                }

            }
        }
        else
        {
            tblLabResults.Visible = false;
        }

        #endregion

        #region "Procedure Info Section"
        SkinSubstituteIVProcedureInformationSection ProcedureInfomation = vendor.ProcedureInformation;

        if (ProcedureInfomation.Section.Enabled)
        {
            lblProcedureInformationSection.Text = ProcedureInfomation.Section.Label;


            // ProcedureDate
            if (vendor.DocumentType != "SkinSubstituteTidesMedicalIVDocument")
            {
                if (ProcedureInfomation.DisplayDefaultProcedureDate.Enabled && !isModify)
                {
                    IVDocumentProperties.ProcedureInfo.ProcedureDates.Add(DateTime.Now);
                    propertiesHelper(trProcedureDate, lblProcedureDate, dcProcedureDate0, ProcedureInfomation.ProcedureDate, DateTime.Now.ToShortDateString());
                }
                else
                {
                    if (IVDocumentProperties.ProcedureInfo != null && IVDocumentProperties.ProcedureInfo.ProcedureDates.Count > 0)
                        propertiesHelper(trProcedureDate, lblProcedureDate, dcProcedureDate0, ProcedureInfomation.ProcedureDate, IVDocumentProperties.ProcedureInfo.ProcedureDates[0].ToShortDateString());
                    else
                        propertiesHelper(trProcedureDate, lblProcedureDate, dcProcedureDate0, ProcedureInfomation.ProcedureDate, "");
                }

                if (IVDocumentProperties.ProcedureInfo.ProcedureDates.Count > 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Show_Procedure_Dates", "ShowProcedureDates(" + IVDocumentProperties.ProcedureInfo.ProcedureDates.ToJSON() + ");", true);
                }

                if (ProcedureInfomation.ProcedureDateMessage.Enabled)
                {
                    tdProcedureDateMessage.Visible = true;
                    propertiesHelper(trProcedureDate, lblProcedureDateMessage, null, ProcedureInfomation.ProcedureDateMessage, "");
                }
            }
            else
            {
                ProcedureDates.Visible = false;
                tblProcedureDates.Visible = false;
            }

            // Work Related
            if (IVDocumentProperties.ProcedureInfo != null && IVDocumentProperties.ProcedureInfo.WorkRelated.HasValue)
                propertiesHelper(trWorkRelated, lblWorkRelated, ddlWorkRelated, ProcedureInfomation.WorkRelated, IVDocumentProperties.ProcedureInfo.WorkRelated.Value ? "Yes" : "No");
            else
                propertiesHelper(trWorkRelated, lblWorkRelated, ddlWorkRelated, ProcedureInfomation.WorkRelated, "");


            // Primary Care Physician
            if (ProcedureInfomation.PrimaryCarePhysicianName.Enabled)
            {
                trPrimaryCarePhysicianName.Visible = true;
                trPrimaryCarePhysicianPhone.Visible = true;
                if (!isModify)
                {
                    if (patient.PrimaryCarePhysician.ID.HasValue)
                    {
                        PrimaryCarePhysician = Physician.GetPhysician(patient.PrimaryCarePhysician.ID.Value);
                        IVDocumentProperties.ProcedureInfo.PrimaryCarePhysicianName = $"{PrimaryCarePhysician.LastName}, {PrimaryCarePhysician.FirstName}";
                    }

                    propertiesHelper(trPrimaryCarePhysicianName, lblPrimaryCarePhysicianNameTxt, TbxPrimaryCarePhysicianName, ProcedureInfomation.PrimaryCarePhysicianName, IVDocumentProperties.ProcedureInfo.PrimaryCarePhysicianName);
                    propertiesHelper(trPrimaryCarePhysicianPhone, lblPrimaryCarePhysicianPhoneTxt, tbxPrimaryCarePhysicianPhone1, ProcedureInfomation.PrimaryCarePhysicianPhone, PrimaryCarePhysician.PhoneNumber.AreaCode);
                    propertiesHelper(trPrimaryCarePhysicianPhone, null, tbxPrimaryCarePhysicianPhone2, ProcedureInfomation.PrimaryCarePhysicianPhone, PrimaryCarePhysician.PhoneNumber.Prefix);
                    propertiesHelper(trPrimaryCarePhysicianPhone, null, tbxPrimaryCarePhysicianPhone3, ProcedureInfomation.PrimaryCarePhysicianPhone, PrimaryCarePhysician.PhoneNumber.Suffix);
                }
                else
                {
                    propertiesHelper(trPrimaryCarePhysicianName, lblPrimaryCarePhysicianNameTxt, TbxPrimaryCarePhysicianName, ProcedureInfomation.PrimaryCarePhysicianName, IVDocumentProperties.ProcedureInfo.PrimaryCarePhysicianName);
                    propertiesHelper(trPrimaryCarePhysicianPhone, lblPrimaryCarePhysicianPhoneTxt, tbxPrimaryCarePhysicianPhone1, ProcedureInfomation.PrimaryCarePhysicianPhone, IVDocumentProperties.ProcedureInfo.PrimaryCarePhysicianPhone.AreaCode);
                    propertiesHelper(trPrimaryCarePhysicianPhone, null, tbxPrimaryCarePhysicianPhone2, ProcedureInfomation.PrimaryCarePhysicianPhone, IVDocumentProperties.ProcedureInfo.PrimaryCarePhysicianPhone.Prefix);
                    propertiesHelper(trPrimaryCarePhysicianPhone, null, tbxPrimaryCarePhysicianPhone3, ProcedureInfomation.PrimaryCarePhysicianPhone, IVDocumentProperties.ProcedureInfo.PrimaryCarePhysicianPhone.Suffix);
                }
            }


            if (ProcedureInfomation.WorkerCompensationNotification.Enabled)
            {
                // Worker Compensation 
                tblWorkerCompensationNotification.Visible = true;
                tblWorkerCompensationName.Visible = true;

                propertiesHelper(trWorkerCompensationNotification, lblWorkerCompensationNotification, null, ProcedureInfomation.WorkerCompensationNotification, IVDocumentProperties.ProcedureInfo.WorkerCompensationNotification);
                propertiesHelper(trWorkerCompensationName, lblWorkerCompensationName, txtWorkerCompensationName, ProcedureInfomation.WorkerCompensationName, IVDocumentProperties.ProcedureInfo.WorkerCompensationName);
                propertiesHelper(trWorkerCompensationPhone, lblWorkerCompensationPhone, tbxWorkerCompensationPhone1, ProcedureInfomation.WorkerCompensationPhone, IVDocumentProperties.ProcedureInfo.WorkerCompensationPhone.AreaCode);
                propertiesHelper(trWorkerCompensationPhone, null, tbxWorkerCompensationPhone2, ProcedureInfomation.WorkerCompensationPhone, IVDocumentProperties.ProcedureInfo.WorkerCompensationPhone.Prefix);
                propertiesHelper(trWorkerCompensationPhone, null, tbxWorkerCompensationPhone3, ProcedureInfomation.WorkerCompensationPhone, IVDocumentProperties.ProcedureInfo.WorkerCompensationPhone.Suffix);

            }
            // Procedure Setting 
            if (IVDocumentProperties.ProcedureInfo != null && IVDocumentProperties.ProcedureInfo.ProcedureSetting.HasValue())
                propertiesHelper(trProcedureSetting, lblProcedureSettingWound, ddlProcedureSettingWound, ProcedureInfomation.ProcedureSetting, IVDocumentProperties.ProcedureInfo.ProcedureSetting);
            else
            {
                propertiesHelper(trProcedureSetting, lblProcedureSettingWound, ddlProcedureSettingWound, ProcedureInfomation.ProcedureSetting, "");
                IVRequiredFields.Add(ddlProcedureSettingWound.ClientID);
            }

            // Procedure Setting Other

            if (ProcedureInfomation.ProcedureSettingOther.Enabled && IVDocumentProperties.ProcedureInfo.ProcedureSettingOther.HasValue())
            {
                txtProcedureSettingWoundOther.Style["visibility"] = "visible";
                hdnProcedureSettingOther.Value = IVDocumentProperties.ProcedureInfo.ProcedureSettingOther;
            }
            else
                txtProcedureSettingWoundOther.Style["visibility"] = "hidden";

            propertiesHelper(trProcedureSetting, null, txtProcedureSettingWoundOther, ProcedureInfomation.ProcedureSettingOther, IVDocumentProperties.ProcedureInfo.ProcedureSettingOther);

            if (ProcedureInfomation.AnticipatedApplicationDate.Enabled && !isModify)
                propertiesHelper(trAnticipatedApplicationDate, lblAnticipatedDate, dcAnticipatedApplicationDate, ProcedureInfomation.AnticipatedApplicationDate, DateTime.Now.ToShortDateString());
            else
                propertiesHelper(trAnticipatedApplicationDate, lblAnticipatedDate, dcAnticipatedApplicationDate, ProcedureInfomation.AnticipatedApplicationDate, IVDocumentProperties.ProcedureInfo.AnticipatedApplicationDate.ToShortDateString());
        }
        else
        {
            tblProcedureInformation.Visible = false;
        }

        #endregion

        #region "Product Info Section"
        SkinSubstituteIVProductInformationSection ProductInformation = vendor.ProductInformation;

        if (ProductInformation.Section.Enabled)
        {
            lblProductInformationSection.Text = ProductInformation.Section.Label;
            lblProductAuthNotificationMsg.Text = ProductInformation.ProductAuthNotificationMsg.Label;
            lblProductInformationSectionRequired.Visible = vendor.DocumentType == "SkinSubstituteMiMedxIVDocument" || vendor.DocumentType == "SkinSubstituteSmithNephewIVDocument" || vendor.DocumentType == "SkinSubstituteLifeNetIVDocument"  || vendor.DocumentType == "SkinSubstituteTidesMedicalIVDocument";
            lblProductAuthNotificationMsg.Font.Italic = lblProductInformationSectionRequired.Visible;
            propertiesHelper(trProductRequestedSelection, lblEpiFixText, chkEpiFix, ProductInformation.EpiFix);
            propertiesHelper(trProductRequestedSelection, lblEpiCordText, chkEpiCord, ProductInformation.EpiCord);
            propertiesHelper(trProductRequestedSelection, lblAmnioFixText, chkAmnioFix, ProductInformation.AmnioFix);
            propertiesHelper(trProductRequestedSelection, lblEpiEffectText, chkEpiEffect, ProductInformation.EpiEffect);
            propertiesHelper(trProductRequestedSelection, lblCeleraText, chkCelera, ProductInformation.Celera);

            propertiesHelper(trProductSelected, lblTheraSkinText, chkTheraSkin, ProductInformation.TheraSkin);
            propertiesHelper(trProductSelected, lblMatrionText, chkMatrion, ProductInformation.Matrion);
            propertiesHelper(trProductSelected, lblDermacellText, chkDermacell, ProductInformation.Dermacell);

            propertiesHelper(trTidesProduct, lblArtacentAcText, chkArtacentAc, ProductInformation.ArtacentAc);
            propertiesHelper(trTidesProduct, lblBiovanceText, chkBiovance, ProductInformation.Biovance);
            propertiesHelper(trTidesProduct, lblHelicollText, chkHelicoll, ProductInformation.Helicoll);
            propertiesHelper(trTidesProduct, lblMlgCompleteText, chkMlgComplete, ProductInformation.MlgComplete);


            propertiesHelper(tdGrafixPlPrime, lblGrafixPlPrime, chkGrafixPlPrime, ProductInformation.GrafixPlPrime);
            propertiesHelper(tdGrafixPrime, lblGrafixPrime, chkGrafixPrime, ProductInformation.GrafixPrime);
            propertiesHelper(tdGrafixCore, lblGrafixCore, chkGrafixCore, ProductInformation.GrafixCore);
            propertiesHelper(tdOasisWound, lblOasisWound, chkOasisWound, ProductInformation.OasisWoundMatrix);
            propertiesHelper(tdOasisBurn, lblOasisBurn, chkOasisBurn, ProductInformation.OasisBurnMatrix);
            propertiesHelper(tdOasisUltra, lblOasisUltra, chkOasisUltra, ProductInformation.OasisUltraLayerMatrix);
            propertiesHelper(tdGrafixPlus, lblGrafixPlus, chkGrafixPlus, ProductInformation.GrafixPlus);
           

            propertiesHelper(trPriorAuthorization, lblPriorAuthorization, chkPriorAuthorization, ProductInformation.PriorAuthorization);           
            propertiesHelperForValidationOfNonRequiredFields(trPriorAuthorizationProductSelectionLabel, lblProductAuthorizationProductSelection, rblProductAuthorizationProductSelection, ProductInformation.ProductSelected);                      
            propertiesHelper(trEstimatedNumberOfApplications, lblEstimatedNumberOfApplications, txtEstimatedNumberOfApplications, ProductInformation.EstimatedNumberOfApplications, "");
            propertiesHelper(trPotentialCostSharing, lblPotentialCostOfSharing, chkPotentialCostSharing, ProductInformation.PotentialCostSharing);

            if (IVDocumentProperties.ProductInfo.PriorAuthorization.HasValue)
            {
                chkPriorAuthorization.Checked = IVDocumentProperties.ProductInfo.PriorAuthorization.Value;
                chkEpiFix.Checked = IVDocumentProperties.ProductInfo.EpiFix.ToValue();
                chkEpiCord.Checked = IVDocumentProperties.ProductInfo.EpiCord.ToValue();
                chkAmnioFix.Checked = IVDocumentProperties.ProductInfo.AmnioFix.ToValue();
                chkEpiEffect.Checked = IVDocumentProperties.ProductInfo.EpiEffect.ToValue();
                chkCelera.Checked = IVDocumentProperties.ProductInfo.Celera.ToValue();

                chkTheraSkin.Checked = IVDocumentProperties.ProductInfo.TheraSkin.ToValue();
                chkMatrion.Checked = IVDocumentProperties.ProductInfo.Matrion.ToValue();
                chkDermacell.Checked = IVDocumentProperties.ProductInfo.Dermacell.ToValue();

                chkArtacentAc.Checked = IVDocumentProperties.ProductInfo.ArtacentAc.ToValue();
                chkBiovance.Checked = IVDocumentProperties.ProductInfo.Biovance.ToValue();
                chkHelicoll.Checked = IVDocumentProperties.ProductInfo.Helicoll.ToValue();
                chkMlgComplete.Checked = IVDocumentProperties.ProductInfo.MlgComplete.ToValue();

            }
            cstProductAuthorizationProductSelection.Text = "* " + ProductInformation.ProductSelected.StatusMessage;
            cstProductAuthorizationProductSelection.ErrorMessage = ProductInformation.ProductSelected.StatusMessage;
            cstProductSelection.Text = "* " + ProductInformation.ProductSelected.StatusMessage;
            cstProductSelection.ErrorMessage = ProductInformation.ProductSelected.StatusMessage;
            if (vendor.DocumentType == "SkinSubstituteMiMedxIVDocument" || vendor.DocumentType == "SkinSubstituteSmithNephewIVDocument" || vendor.DocumentType == "SkinSubstituteLifeNetIVDocument" || vendor.DocumentType == "SkinSubstituteTidesMedicalIVDocument")
            {
                cstProductSelection.Enabled = true;
                chkPriorAuthorization.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", trProductRequestedSelection.ClientID) + String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", trPriorAuthorizationProductSelectionLabel.ClientID);
            }
            else
            {
                cstProductAuthorizationProductSelection.Enabled = ProductInformation.ProductSelected.Status == SkinSubstituteStatus.Required;
                if (cstProductAuthorizationProductSelection.Enabled && IVRequiredFields.Contains(rblProductAuthorizationProductSelection.ClientID))
                    IVRequiredFields.Remove(rblProductAuthorizationProductSelection.ClientID);
                chkPriorAuthorization.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", trPriorAuthorizationProductSelectionRBL.ClientID) + String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", trPriorAuthorizationProductSelectionLabel.ClientID);
            }
            if (vendor.DocumentType == "SkinSubstituteMiMedxIVDocument")
            {
                trPriorAuthorization.Visible = false;
                trProductRequestedSelection.Style["display"] = "";
                trPriorAuthorizationProductSelectionRBL.Style["display"] = "none";
                trPriorAuthorizationProductSelectionLabel.Style["display"] = "";
            }
            else if (vendor.DocumentType == "SkinSubstituteLifeNetIVDocument")
            {
                trProductSelected.Style["display"] = "";
                trPriorAuthorizationProductSelectionRBL.Style["display"] = "none";
                trProductAuthNotificationMsg.Style["display"] = "none";
            }
            else if (chkPriorAuthorization.Checked)
            {
                trPriorAuthorizationProductSelectionRBL.Style["display"] = "";
                trProductRequestedSelection.Style["display"] = "none";
                trPriorAuthorizationProductSelectionLabel.Style["display"] = "";
            }
            else
            {
                trPriorAuthorizationProductSelectionLabel.Style["display"] = "none";
                trPriorAuthorizationProductSelectionRBL.Style["display"] = "none";
                trProductRequestedSelection.Style["display"] = "none";
            }
            if (vendor.DocumentType == "SkinSubstituteSmithNephewIVDocument" )
            {
                trAnticipatedCptCodes.Style["display"] = "none";
                BuildProductRequestedRowsForSmithNephew(ProductInformation, IVDocumentProperties);
                BuildProductRequestedCptCodesRowsForSmithNephew(ProductInformation, IVDocumentProperties);
            }
            else if(vendor.DocumentType == "SkinSubstituteLifeNetIVDocument") {
                HideProductsSmithNephew();
            }
            else
            {
                trAnticipatedCptCodes.Style["display"] = "none";
                HideProductsSmithNephew();
            }
            if (IVDocumentProperties.ProductInfo.ProductSelected.HasValue())
            {
                tblPriorAuthorization.Visible = true;
                rblProductAuthorizationProductSelection.SelectedValue = IVDocumentProperties.ProductInfo.ProductSelected;
            }

            if (IVDocumentProperties.ProductInfo.PotentialCostSharing.HasValue)
            {
                chkPotentialCostSharing.Checked = IVDocumentProperties.ProductInfo.PotentialCostSharing.Value;
            }

            if (IVDocumentProperties.ProductInfo.EstimatedNumberOfApplications.HasValue())
            {
                propertiesHelper(trEstimatedNumberOfApplications, lblEstimatedNumberOfApplications, txtEstimatedNumberOfApplications, ProductInformation.EstimatedNumberOfApplications, IVDocumentProperties.ProductInfo.EstimatedNumberOfApplications);
            }
        }
        else
        {
            tblProductInformation.Visible = false;
        }

        #endregion

        SkinSubstituteAnticipationCtpSection anticipationCtpInformation = vendor.AnticipationCtpInformation;
        if (anticipationCtpInformation.Section.Enabled)
        {
            tblAnticipationCtpInfo.Visible = true;
            lblAnticipationCtpInfoSection.Text = anticipationCtpInformation.Section.Label;
            lblAnticipationCtpInfoSectionRequired.Visible = vendor.DocumentType == "SkinSubstituteLifeNetIVDocument";
            propertiesHelper(tdTrunkArmsLegs, lblTrunkArmsLegs, chkTrunkArmsLegs, anticipationCtpInformation.TrunkArmsLegs);
            propertiesHelper(tdFaceHandsFeet, lblFaceHandsFeet, chkFaceHandsFeet, anticipationCtpInformation.FaceHandsFeet);
            BuildAnticipationCtpRequestedRowsForLifeNet(anticipationCtpInformation, IVDocumentProperties);
            BuildAnticipationCptCodesRowsForLifeNet(anticipationCtpInformation, IVDocumentProperties);
            cstAnticipationCtpSelection.Enabled = true;
            cstAnticipationCtpSelection.Text = "* " + anticipationCtpInformation.AnticipationCTPSelected.StatusMessage;
            cstAnticipationCtpSelection.ErrorMessage = anticipationCtpInformation.AnticipationCTPSelected.StatusMessage;
        }
        else
        {
            tblAnticipatedCtp.Visible = false;
        }

        if (showFullForm)
        {
            divIVQuickView.Style["display"] = "none";

            divIVForm.Style["display"] = "";
        }

        if (otherFormExists || vendor.VendorName == "Osiris" || ivDocumentAndVendorList.DocumentTypeList.Contains(vendor.DocumentType))            
        {
            divOrderQuickView.Style["display"] = "none";
        }

        if (IVDocumentProperties.FacilityInfo.FacilityTreatmentSetting != "Other")
        {
            trFacilityTreatmentSettingOther.Style["display"] = "none";
            lblFacilityTreatmentSettingOtherText.Text = "Other Setting:";
        }

        GenerateClientScriptForIV();
    }  

    private void HideProductsSmithNephew()
    {
        trGrafixPlPrimeandOasisWound.Style["display"] = "none";
        trGrafixPrimeandOasisBurn.Style["display"] = "none";
        trGrafixCoreandOasisUltra.Style["display"] = "none";
        trGrafixPlus.Style["display"] = "none";
        trGrafixPlAndOasisWoundCptCodes.Style["display"] = "none";
        trGrafixPrimeAndOasisBurnCptCodes.Style["display"] = "none";
        trGrafixCoreAndOasisUltraCptCodes.Style["display"] = "none";
        trGrafixPlusCptCodes.Style["display"] = "none";
    }

    protected void BuildAnticipationCptCodesRowsForLifeNet(SkinSubstituteAnticipationCtpSection anticipationCtpInformation, SkinSubstituteIVDocumentHelper ivDocumentProperties)
    {
        propertiesHelper(tdTrunkArmsLegsGroup, lblTrunkArmsLegsOption1, chkTrunkArmsLegsOption1, anticipationCtpInformation.TrunkArmsLegsOption1);
        propertiesHelper(tdTrunkArmsLegsGroup, lblTrunkArmsLegsOption2, chkTrunkArmsLegsOption2, anticipationCtpInformation.TrunkArmsLegsOption2);
        propertiesHelper(tdTrunkArmsLegsGroup, lblTrunkArmsLegsOption3, chkTrunkArmsLegsOption3, anticipationCtpInformation.TrunkArmsLegsOption3);
        propertiesHelper(tdTrunkArmsLegsGroup, lblTrunkArmsLegsOption4, chkTrunkArmsLegsOption4, anticipationCtpInformation.TrunkArmsLegsOption4);

        chkTrunkArmsLegsOption1.Checked = ivDocumentProperties.ProductInfo.TrunkArmsLegsCptCodes?.Contains("15271") ?? false;
        chkTrunkArmsLegsOption2.Checked = ivDocumentProperties.ProductInfo.TrunkArmsLegsCptCodes?.Contains("15272") ?? false;
        chkTrunkArmsLegsOption3.Checked = ivDocumentProperties.ProductInfo.TrunkArmsLegsCptCodes?.Contains("15273") ?? false;
        chkTrunkArmsLegsOption4.Checked = ivDocumentProperties.ProductInfo.TrunkArmsLegsCptCodes?.Contains("15274") ?? false;

        propertiesHelper(tdFaceHandsFeetGroup, lblFaceHandsFeetOption1, chkFaceHandsFeetOption1, anticipationCtpInformation.FaceHandsFeetOption1);
        propertiesHelper(tdFaceHandsFeetGroup, lblFaceHandsFeetOption2, chkFaceHandsFeetOption2, anticipationCtpInformation.FaceHandsFeetOption2);
        propertiesHelper(tdFaceHandsFeetGroup, lblFaceHandsFeetOption3, chkFaceHandsFeetOption3, anticipationCtpInformation.FaceHandsFeetOption3);
        propertiesHelper(tdFaceHandsFeetGroup, lblFaceHandsFeetOption4, chkFaceHandsFeetOption4, anticipationCtpInformation.FaceHandsFeetOption4);

        chkFaceHandsFeetOption1.Checked = ivDocumentProperties.ProductInfo.FaceHandsFeetCptCodes?.Contains("15275") ?? false;
        chkFaceHandsFeetOption2.Checked = ivDocumentProperties.ProductInfo.FaceHandsFeetCptCodes?.Contains("15276") ?? false;
        chkFaceHandsFeetOption3.Checked = ivDocumentProperties.ProductInfo.FaceHandsFeetCptCodes?.Contains("15277") ?? false;
        chkFaceHandsFeetOption4.Checked = ivDocumentProperties.ProductInfo.FaceHandsFeetCptCodes?.Contains("15278") ?? false;
    }

    protected void BuildAnticipationCtpRequestedRowsForLifeNet(SkinSubstituteAnticipationCtpSection anticipationCtpInformation, SkinSubstituteIVDocumentHelper ivDocumentProperties)
    {
        if (ivDocumentProperties.ProductInfo.TrunkArmsLegs.ToValue())
            divTrunkArmsLegsGroup.Style["display"] = "";
        if (ivDocumentProperties.ProductInfo.FaceHandsFeet.ToValue())
            divFaceHandsFeetGroup.Style["display"] = "";

        chkTrunkArmsLegs.Checked = ivDocumentProperties.ProductInfo.TrunkArmsLegs.ToValue();
        chkFaceHandsFeet.Checked = ivDocumentProperties.ProductInfo.FaceHandsFeet.ToValue();

        cstTrunkArmsLegs.Text = "*" + anticipationCtpInformation.TrunkArmsLegsOption1.StatusMessage;
        cstTrunkArmsLegs.ErrorMessage = anticipationCtpInformation.TrunkArmsLegs.StatusMessage;
        cstTrunkArmsLegs.Enabled = true;

        cstFaceHandsFeet.Text = "*" + anticipationCtpInformation.FaceHandsFeetOption1.StatusMessage;
        cstFaceHandsFeet.ErrorMessage = anticipationCtpInformation.FaceHandsFeet.StatusMessage;
        cstFaceHandsFeet.Enabled = true;

        chkTrunkArmsLegs.Attributes["onclick"] = String.Format("ToggleCheckboxGroupFromItem($(this), $('#{0}'));", divTrunkArmsLegsGroup.ClientID);
        chkFaceHandsFeet.Attributes["onclick"] = String.Format("ToggleCheckboxGroupFromItem($(this), $('#{0}'));", divFaceHandsFeetGroup.ClientID);
    }

    protected void BuildProductRequestedRowsForSmithNephew(SkinSubstituteIVProductInformationSection ProductInformation, SkinSubstituteIVDocumentHelper IVDocumentProperties)
    {
       
        if (IVDocumentProperties.ProductInfo.GrafixPlPrime.ToValue())
            divGrafixPlPrimeGroup.Style["display"] = "";
        if (IVDocumentProperties.ProductInfo.GrafixPrime.ToValue())
            divGrafixPrimeGroup.Style["display"] = "";
        if (IVDocumentProperties.ProductInfo.OasisWoundMatrix.ToValue())
            divOasisWoundGroup.Style["display"] = "";
        if (IVDocumentProperties.ProductInfo.OasisBurnMatrix.ToValue())
            divOasisBurnGroup.Style["display"] = "";
        if (IVDocumentProperties.ProductInfo.GrafixCore.ToValue())
            divGrafixCoreGroup.Style["display"] = "";
        if (IVDocumentProperties.ProductInfo.OasisUltraLayerMatrix.ToValue())
            divOasisUltraGroup.Style["display"] = "";
        if (IVDocumentProperties.ProductInfo.GrafixPlus.ToValue())
            divGrafixPlusGroup.Style["display"] = "";

        chkGrafixPlPrime.Checked = IVDocumentProperties.ProductInfo.GrafixPlPrime.ToValue();
        chkGrafixPrime.Checked = IVDocumentProperties.ProductInfo.GrafixPrime.ToValue();
        chkGrafixCore.Checked = IVDocumentProperties.ProductInfo.GrafixCore.ToValue();
        chkOasisWound.Checked = IVDocumentProperties.ProductInfo.OasisWoundMatrix.ToValue();
        chkOasisBurn.Checked = IVDocumentProperties.ProductInfo.OasisBurnMatrix.ToValue();
        chkOasisUltra.Checked = IVDocumentProperties.ProductInfo.OasisUltraLayerMatrix.ToValue();
        chkGrafixPlus.Checked = IVDocumentProperties.ProductInfo.GrafixPlus.ToValue();
       
        string productRequestedStatusMsg = "*" + ProductInformation.LegsArmsTrunkAndSmallAreaCpt.StatusMessage;
        cstProductGrafixPlPrime.Text = productRequestedStatusMsg;
        cstProductGrafixPlPrime.ErrorMessage = ProductInformation.GrafixPlPrime.StatusMessage;
        cstProductGrafixPlPrime.Enabled = true;

        cstProductOasisWound.Text = productRequestedStatusMsg;
        cstProductOasisWound.ErrorMessage = ProductInformation.OasisWoundMatrix.StatusMessage;
        cstProductOasisWound.Enabled = true;

        cstProductGrafixPrime.Text = productRequestedStatusMsg;
        cstProductGrafixPrime.ErrorMessage = ProductInformation.GrafixPrime.StatusMessage;
        cstProductGrafixPrime.Enabled = true;

        cstProductOasisBurn.Text = productRequestedStatusMsg;
        cstProductOasisBurn.ErrorMessage = ProductInformation.OasisBurnMatrix.StatusMessage;
        cstProductOasisBurn.Enabled = true;

        cstProductGrafixCore.Text = productRequestedStatusMsg;
        cstProductGrafixCore.ErrorMessage = ProductInformation.GrafixCore.StatusMessage;
        cstProductGrafixCore.Enabled = true;

        cstProductOasisUltra.Text = productRequestedStatusMsg;
        cstProductOasisUltra.ErrorMessage = ProductInformation.OasisUltraLayerMatrix.StatusMessage;
        cstProductOasisUltra.Enabled = true;

        cstProductGrafixPlus.Text = productRequestedStatusMsg;
        cstProductGrafixPlus.ErrorMessage = ProductInformation.GrafixPlus.StatusMessage;
        cstProductGrafixPlus.Enabled = true;

        chkGrafixPlPrime.Attributes["onclick"] = String.Format("ToggleCheckboxGroupFromItem($(this), $('#{0}'));", divGrafixPlPrimeGroup.ClientID);
        chkGrafixPrime.Attributes["onclick"] = String.Format("ToggleCheckboxGroupFromItem($(this), $('#{0}'));", divGrafixPrimeGroup.ClientID);
        chkOasisWound.Attributes["onclick"] = String.Format("ToggleCheckboxGroupFromItem($(this), $('#{0}'));", divOasisWoundGroup.ClientID);
        chkOasisBurn.Attributes["onclick"] = String.Format("ToggleCheckboxGroupFromItem($(this), $('#{0}'));", divOasisBurnGroup.ClientID);
        chkGrafixCore.Attributes["onclick"] = String.Format("ToggleCheckboxGroupFromItem($(this), $('#{0}'));", divGrafixCoreGroup.ClientID);
        chkOasisUltra.Attributes["onclick"] = String.Format("ToggleCheckboxGroupFromItem($(this), $('#{0}'));", divOasisUltraGroup.ClientID);
        chkGrafixPlus.Attributes["onclick"] = String.Format("ToggleCheckboxGroupFromItem($(this), $('#{0}'));", divGrafixPlusGroup.ClientID);
    }

    protected void BuildProductRequestedCptCodesRowsForSmithNephew(SkinSubstituteIVProductInformationSection ProductInformation, SkinSubstituteIVDocumentHelper IVDocumentProperties)
    {
        propertiesHelper(tdGrafixPlPrimeGroup, lblGrafixPlPrimeTrunkAndSmallAreaCpt, chkGrafixPlPrimeTrunkAndSmallAreaCpt, ProductInformation.LegsArmsTrunkAndSmallAreaCpt);
        propertiesHelper(tdGrafixPlPrimeGroup, lblGrafixPlPrimeTrunkAndLargeAreaCpt, chkGrafixPlPrimeTrunkAndLargeAreaCpt, ProductInformation.LegsArmsTrunkAndLargeAreaCpt);
        propertiesHelper(tdGrafixPlPrimeGroup, lblGrafixPlPrimeHeadAndSmallAreaCpt, chkGrafixPlPrimeHeadAndSmallAreaCpt, ProductInformation.FeetHandsHeadAndSmallAreaCpt);
        propertiesHelper(tdGrafixPlPrimeGroup, lblGrafixPlPrimeHeadAndLargeAreaCpt, chkGrafixPlPrimeHeadAndLargeAreaCpt, ProductInformation.FeetHandsHeadAndLargeAreaCpt);

        chkGrafixPlPrimeTrunkAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixPlPrimeCptCodes?.Contains("15271/15272") ?? false;
        chkGrafixPlPrimeTrunkAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixPlPrimeCptCodes?.Contains("15273/15274") ?? false;
        chkGrafixPlPrimeHeadAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixPlPrimeCptCodes?.Contains("15275/15276") ?? false;
        chkGrafixPlPrimeHeadAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixPlPrimeCptCodes?.Contains("15277/15278") ?? false;

        propertiesHelper(tdOasisWoundGroup, lblOasisWoundTrunkAndSmallAreaCpt, chkOasisWoundTrunkAndSmallAreaCpt, ProductInformation.LegsArmsTrunkAndSmallAreaCpt);
        propertiesHelper(tdOasisWoundGroup, lblOasisWoundTrunkAndLargeAreaCpt, chkOasisWoundTrunkAndLargeAreaCpt, ProductInformation.LegsArmsTrunkAndLargeAreaCpt);
        propertiesHelper(tdOasisWoundGroup, lblOasisWoundHeadAndSmallAreaCpt, chkOasisWoundHeadAndSmallAreaCpt, ProductInformation.FeetHandsHeadAndSmallAreaCpt);
        propertiesHelper(tdOasisWoundGroup, lblOasisWoundHeadAndLargeAreaCpt, chkOasisWoundHeadAndLargeAreaCpt, ProductInformation.FeetHandsHeadAndLargeAreaCpt);

        chkOasisWoundTrunkAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.OasisWoundCptCodes?.Contains("15271/15272") ?? false;
        chkOasisWoundTrunkAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.OasisWoundCptCodes?.Contains("15273/15274") ?? false;
        chkOasisWoundHeadAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.OasisWoundCptCodes?.Contains("15275/15276") ?? false;
        chkOasisWoundHeadAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.OasisWoundCptCodes?.Contains("15277/15278") ?? false;

        propertiesHelper(tdGrafixPrimeGroup, lblGrafixPrimeTrunkAndSmallAreaCpt, chkGrafixPrimeTrunkAndSmallAreaCpt, ProductInformation.LegsArmsTrunkAndSmallAreaCpt);
        propertiesHelper(tdGrafixPrimeGroup, lblGrafixPrimeTrunkAndLargeAreaCpt, chkGrafixPrimeTrunkAndLargeAreaCpt, ProductInformation.LegsArmsTrunkAndLargeAreaCpt);
        propertiesHelper(tdGrafixPrimeGroup, lblGrafixPrimeHeadAndSmallAreaCpt, chkGrafixPrimeHeadAndSmallAreaCpt, ProductInformation.FeetHandsHeadAndSmallAreaCpt);
        propertiesHelper(tdGrafixPrimeGroup, lblGrafixPrimeHeadAndLargeAreaCpt, chkGrafixPrimeHeadAndLargeAreaCpt, ProductInformation.FeetHandsHeadAndLargeAreaCpt);

        chkGrafixPrimeTrunkAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixPrimeCptCodes?.Contains("15271/15272") ?? false;
        chkGrafixPrimeTrunkAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixPrimeCptCodes?.Contains("15273/15274") ?? false;
        chkGrafixPrimeHeadAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixPrimeCptCodes?.Contains("15275/15276") ?? false;
        chkGrafixPrimeHeadAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixPrimeCptCodes?.Contains("15277/15278") ?? false;

        propertiesHelper(tdOasisBurnGroup, lblOasisBurnTrunkAndSmallAreaCpt, chkOasisBurnTrunkAndSmallAreaCpt, ProductInformation.LegsArmsTrunkAndSmallAreaCpt);
        propertiesHelper(tdOasisBurnGroup, lblOasisBurnTrunkAndLargeAreaCpt, chkOasisBurnTrunkAndLargeAreaCpt, ProductInformation.LegsArmsTrunkAndLargeAreaCpt);
        propertiesHelper(tdOasisBurnGroup, lblOasisBurnHeadAndSmallAreaCpt, chkOasisBurnHeadAndSmallAreaCpt, ProductInformation.FeetHandsHeadAndSmallAreaCpt);
        propertiesHelper(tdOasisBurnGroup, lblOasisBurnHeadAndLargeAreaCpt, chkOasisBurnHeadAndLargeAreaCpt, ProductInformation.FeetHandsHeadAndLargeAreaCpt);

        chkOasisBurnTrunkAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.OasisBurnCptCodes?.Contains("15271/15272") ?? false;
        chkOasisBurnTrunkAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.OasisBurnCptCodes?.Contains("15273/15274") ?? false;
        chkOasisBurnHeadAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.OasisBurnCptCodes?.Contains("15275/15276") ?? false;
        chkOasisBurnHeadAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.OasisBurnCptCodes?.Contains("15277/15278") ?? false;

        propertiesHelper(tdGrafixCoreGroup, lblGrafixCoreTrunkAndSmallAreaCpt, chkGrafixCoreTrunkAndSmallAreaCpt, ProductInformation.LegsArmsTrunkAndSmallAreaCpt);
        propertiesHelper(tdGrafixCoreGroup, lblGrafixCoreTrunkAndLargeAreaCpt, chkGrafixCoreTrunkAndLargeAreaCpt, ProductInformation.LegsArmsTrunkAndLargeAreaCpt);
        propertiesHelper(tdGrafixCoreGroup, lblGrafixCoreHeadAndSmallAreaCpt, chkGrafixCoreHeadAndSmallAreaCpt, ProductInformation.FeetHandsHeadAndSmallAreaCpt);
        propertiesHelper(tdGrafixCoreGroup, lblGrafixCoreHeadAndLargeAreaCpt, chkGrafixCoreHeadAndLargeAreaCpt, ProductInformation.FeetHandsHeadAndLargeAreaCpt);

        chkGrafixCoreTrunkAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixCoreCptCodes?.Contains("15271/15272") ?? false;
        chkGrafixCoreTrunkAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixCoreCptCodes?.Contains("15273/15274") ?? false;
        chkGrafixCoreHeadAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixCoreCptCodes?.Contains("15275/15276") ?? false;
        chkGrafixCoreHeadAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixCoreCptCodes?.Contains("15277/15278") ?? false;

        propertiesHelper(tdOasisUltraGroup, lblOasisUltraTrunkAndSmallAreaCpt, chkOasisUltraTrunkAndSmallAreaCpt, ProductInformation.LegsArmsTrunkAndSmallAreaCpt);
        propertiesHelper(tdOasisUltraGroup, lblOasisUltraTrunkAndLargeAreaCpt, chkOasisUltraTrunkAndLargeAreaCpt, ProductInformation.LegsArmsTrunkAndLargeAreaCpt);
        propertiesHelper(tdOasisUltraGroup, lblOasisUltraHeadAndSmallAreaCpt, chkOasisUltraHeadAndSmallAreaCpt, ProductInformation.FeetHandsHeadAndSmallAreaCpt);
        propertiesHelper(tdOasisUltraGroup, lblOasisUltraHeadAndLargeAreaCpt, chkOasisUltraHeadAndLargeAreaCpt, ProductInformation.FeetHandsHeadAndLargeAreaCpt);

        chkOasisUltraTrunkAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.OasisUltraCptCodes?.Contains("15271/15272") ?? false;
        chkOasisUltraTrunkAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.OasisUltraCptCodes?.Contains("15273/15274") ?? false;
        chkOasisUltraHeadAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.OasisUltraCptCodes?.Contains("15275/15276") ?? false;
        chkOasisUltraHeadAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.OasisUltraCptCodes?.Contains("15277/15278") ?? false;

        propertiesHelper(tdGrafixPlusGroup, lblGrafixPlusTrunkAndSmallAreaCpt, chkGrafixPlusTrunkAndSmallAreaCpt, ProductInformation.LegsArmsTrunkAndSmallAreaCpt);
        propertiesHelper(tdGrafixPlusGroup, lblGrafixPlusTrunkAndLargeAreaCpt, chkGrafixPlusTrunkAndLargeAreaCpt, ProductInformation.LegsArmsTrunkAndLargeAreaCpt);
        propertiesHelper(tdGrafixPlusGroup, lblGrafixPlusHeadAndSmallAreaCpt, chkGrafixPlusHeadAndSmallAreaCpt, ProductInformation.FeetHandsHeadAndSmallAreaCpt);
        propertiesHelper(tdGrafixPlusGroup, lblGrafixPlusHeadAndLargeAreaCpt, chkGrafixPlusHeadAndLargeAreaCpt, ProductInformation.FeetHandsHeadAndLargeAreaCpt);

        chkGrafixPlusTrunkAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixPlusCptCodes?.Contains("15271/15272") ?? false;
        chkGrafixPlusTrunkAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixPlusCptCodes?.Contains("15273/15274") ?? false;
        chkGrafixPlusHeadAndSmallAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixPlusCptCodes?.Contains("15275/15276") ?? false;
        chkGrafixPlusHeadAndLargeAreaCpt.Checked = IVDocumentProperties.ProductInfo.GrafixPlusCptCodes?.Contains("15277/15278") ?? false;
    }

    protected void BuildICD9ResearchCodeRows(List<NetHealth.WoundExpert.Documents.ICD9> codes, string documentType, List<NetHealth.WoundExpert.Documents.ICD9> selectedCodes)
    {
        int rowIndex = 0;
        foreach (NetHealth.WoundExpert.Documents.ICD9 code in codes)
        {
            HtmlTableRow trCode = new HtmlTableRow();
            HtmlTableCell tdICD9Label = new HtmlTableCell();
            HtmlTableCell tdICD9DescLabel = new HtmlTableCell();

            string strRowIndex = rowIndex.ToString();

            int icd9Priority;

            tdICD9Label.Align = "left";
            tdICD9DescLabel.Align = "left";

            trCode.Cells.Add(tdICD9Label);
            trCode.Cells.Add(tdICD9DescLabel);
            tblICD9Codes.Rows.Add(trCode);

            icd9Priority = rowIndex + 1;

            //Code Cell

            CheckBox chkICD9Code = new CheckBox();
            chkICD9Code.ID = "chkICD9ResearchCode" + strRowIndex;
            chkICD9Code.EnableViewState = false;
            chkICD9Code.Attributes["eraseMe"] = "true";
            chkICD9Code.Checked = selectedCodes.SingleOrDefault(c => c.ICD9Code == code.ICD9Code) != null;

            HiddenField hdnICD9Code = new HiddenField();
            hdnICD9Code.ID = "hdnResearchICD9Code" + strRowIndex;

            if (!String.IsNullOrEmpty(code.ICD9Code))
            {
                chkICD9Code.Text = code.ICD9Code;
                hdnICD9Code.Value = code.ICD9Code;
            }
            else
                chkICD9Code.Text = "&nbsp;";

            tdICD9Label.Controls.Add(chkICD9Code);
            tdICD9Label.Controls.Add(hdnICD9Code);

            //Description Cell
            Label lblICD9Description = new Label();
            lblICD9Description.ID = "lblICD9ResearchDescription" + strRowIndex;
            lblICD9Description.Text = code.Description;

            HiddenField hdnICD9Description = new HiddenField();
            hdnICD9Description.ID = "hdnICD9ResearchDescription" + strRowIndex;
            hdnICD9Description.Value = code.Description;

            tdICD9DescLabel.Controls.Add(lblICD9Description);
            tdICD9DescLabel.Controls.Add(hdnICD9Description);
            rowIndex++;
        }
    }

    protected void BuildICD9CodeRows(List<NetHealth.WoundExpert.Documents.ICD9> codes)
    {
        int rowIndex = 0;
        foreach (NetHealth.WoundExpert.Documents.ICD9 code in codes)
        {
            HtmlTableRow trCode = new HtmlTableRow();
            HtmlTableCell tdICD9Label = new HtmlTableCell();
            HtmlTableCell tdICD9DescLabel = new HtmlTableCell();

            string strRowIndex = rowIndex.ToString();

            int icd9Priority;

            tdICD9Label.Align = "center";
            tdICD9DescLabel.Align = "left";

            trCode.Cells.Add(tdICD9Label);
            trCode.Cells.Add(tdICD9DescLabel);
            tblICD9Codes.Rows.Add(trCode);

            icd9Priority = rowIndex + 1;

            //Code Cell
            Label lblICD9Code = new Label();
            lblICD9Code.ID = "lblICD9Code" + strRowIndex;
            lblICD9Code.EnableViewState = false;
            lblICD9Code.Attributes["eraseMe"] = "true";

            if (!String.IsNullOrEmpty(code.ICD9Code))
                lblICD9Code.Text = code.ICD9Code;
            else
                lblICD9Code.Text = "&nbsp;";

            tdICD9Label.Controls.Add(lblICD9Code);

            //Description Cell
            Label lblICD9Description = new Label();
            lblICD9Description.ID = "lblICD9Description" + strRowIndex;
            lblICD9Description.Text = code.Description;
            tdICD9DescLabel.Controls.Add(lblICD9Description);
            rowIndex++;
        }
    }

    protected void BuildICD10ResearchCodeRows(List<NetHealth.WoundExpert.Documents.ICD10> codes, string documentType, List<NetHealth.WoundExpert.Documents.ICD10> selectedCodes)
    {
        int rowIndex = 0;
        foreach (NetHealth.WoundExpert.Documents.ICD10 code in codes)
        {
            HtmlTableRow trCode = new HtmlTableRow();
            HtmlTableCell tdICD10Label = new HtmlTableCell();
            HtmlTableCell tdICD10DescLabel = new HtmlTableCell();

            string strRowIndex = rowIndex.ToString();

            int icd10Priority;

            tdICD10Label.Align = "left";
            tdICD10DescLabel.Align = "left";

            trCode.Cells.Add(tdICD10Label);
            trCode.Cells.Add(tdICD10DescLabel);
            tblICD10ResearchCodes.Rows.Add(trCode);

            icd10Priority = rowIndex + 1;

            //Code Cell

            CheckBox chkICD10Code = new CheckBox();
            chkICD10Code.ID = "chkICD10ResearchCode" + strRowIndex;
            chkICD10Code.CssClass = "chkICD10ResearchCode";
            chkICD10Code.EnableViewState = false;
            chkICD10Code.Attributes["eraseMe"] = "true";
            chkICD10Code.Attributes["onclick"] = "ChkUpdate(this);";
            chkICD10Code.Checked = selectedCodes.SingleOrDefault(c => c.ICD10Code == code.ICD10Code) != null;

            HiddenField hdnICD10Code = new HiddenField();
            hdnICD10Code.ID = "hdnICD10ResearchCode" + strRowIndex;

            if (!String.IsNullOrEmpty(code.ICD10Code))
            {
                chkICD10Code.Text = code.ICD10Code;
                hdnICD10Code.Value = code.ICD10Code;
            }
            else
                chkICD10Code.Text = "&nbsp;";

            tdICD10Label.Controls.Add(chkICD10Code);
            tdICD10Label.Controls.Add(hdnICD10Code);

            //Description Cell
            Label lblICD10Description = new Label();
            lblICD10Description.ID = "lblICD10ResearchDescription" + strRowIndex;
            lblICD10Description.Text = code.Description;

            HiddenField hdnICD10Description = new HiddenField();
            hdnICD10Description.ID = "hdnICD10ResearchDescription" + strRowIndex;
            hdnICD10Description.Value = code.Description;

            tdICD10DescLabel.Controls.Add(lblICD10Description);
            tdICD10DescLabel.Controls.Add(hdnICD10Description);
            rowIndex++;
        }
    }

    protected void BuildICD10CodeRows(List<NetHealth.WoundExpert.Documents.ICD10> codes)
    {
        int rowIndex = 0;
        foreach (NetHealth.WoundExpert.Documents.ICD10 code in codes)
        {
            HtmlTableRow trCode = new HtmlTableRow();
            HtmlTableCell tdICD10Label = new HtmlTableCell();
            HtmlTableCell tdICD10DescLabel = new HtmlTableCell();

            string strRowIndex = rowIndex.ToString();

            int icd10Priority;

            tdICD10Label.Align = "center";
            tdICD10DescLabel.Align = "left";

            trCode.Cells.Add(tdICD10Label);
            trCode.Cells.Add(tdICD10DescLabel);
            tblICD10Codes.Rows.Add(trCode);

            icd10Priority = rowIndex + 1;

            //Code Cell
            Label lblICD10Code = new Label();
            lblICD10Code.ID = "lblICD10Code" + strRowIndex;
            lblICD10Code.EnableViewState = false;
            lblICD10Code.Attributes["eraseMe"] = "true";

            if (!String.IsNullOrEmpty(code.ICD10Code))
                lblICD10Code.Text = code.ICD10Code;
            else
                lblICD10Code.Text = "&nbsp;";

            tdICD10Label.Controls.Add(lblICD10Code);

            //Description Cell
            Label lblICD10Description = new Label();
            lblICD10Description.ID = "lblICD10Description" + strRowIndex;
            lblICD10Description.Text = code.Description;
            tdICD10DescLabel.Controls.Add(lblICD10Description);
            rowIndex++;
        }
    }

    #region Order Form Methods

    private SkinSubstituteOrderDocumentHelper PrePopulateOrderDocument(SkinSubstituteOrderMasterEditorProperties orderProperties, SkinSubstituteOrderDocumentHelper OrderDocumentProperties, DocumentProperties properties)
    {
        OrderVendorProperties = orderProperties;

        #region Facility Info

        if (facility == null)
            facility = _facilityService.GetFacility(CurrentFacility.FacilityID);

        OrderDocumentProperties.FacilityInfo.FacilityName = facility.FacilityName;
        OrderDocumentProperties.FacilityInfo.FacilityPhone = new PhoneNumber(facility.FacilityPhone.Number);
        OrderDocumentProperties.FacilityInfo.FacilityFax = new PhoneNumber(facility.FacilityFax.Number);

        if (clinician == null && properties.Clinician.ID.HasValue)
            clinician = Clinician.GetClinician(properties.Clinician.ID.Value);

        if (clinician != null)
        {
            OrderDocumentProperties.FacilityInfo.Clinician = clinician.Name;
            OrderDocumentProperties.FacilityInfo.ClinicianEmail = clinician.EmailAddress;
        }

        OrderDocumentProperties.FacilityInfo.ContactName = CurrentUser.FirstName + " " + CurrentUser.LastName;
        OrderDocumentProperties.FacilityInfo.ContactEmail = CurrentUser.EmailAddress;

        #endregion

        #region Order Info

        if (physician == null && properties.Physician.ID.HasValue)
            physician = Physician.GetPhysician(properties.Physician.ID.Value);

        if (physician != null)
        {
            OrderDocumentProperties.OrderInfo.PhysicianName = physician.Name;
            OrderDocumentProperties.OrderInfo.PhysicianNPI = physician.NPI;
            OrderDocumentProperties.PhysicianUserID = physician.PhysicianUserID;
            hdnPhysicianID.Value = physician.PhysicianUserID.ToString();
        }

        #endregion

        #region Delivery Info

        OrderDocumentProperties.DeliveryInfo.FacilityPhone = new PhoneNumber(facility.FacilityPhone.Number);
        OrderDocumentProperties.DeliveryInfo.FacilityFax = new PhoneNumber(facility.FacilityFax.Number);

        if (physician != null)
        {
            OrderDocumentProperties.DeliveryInfo.PurchasingContact = physician.Name;
            OrderDocumentProperties.DeliveryInfo.PhysicianEmail = physician.EmailAddress;
            OrderDocumentProperties.DeliveryInfo.PurchasingPhysicianLicense = physician.NPI;
        }

        OrderDocumentProperties.DeliveryInfo.BillingSameAsShipping = true;

        #endregion

        return OrderDocumentProperties;
    }

    public void BuildOrderForm(SkinSubstituteOrderMasterEditorProperties product, SkinSubstituteOrderDocumentHelper OrderDocumentProperties, DocumentProperties properties, DateTime admissionDate, bool isModify, bool showFullForm, bool fromIVDocument, bool otherFormExists = false)
    {
        docProperties = properties;
        this.AdmissionDate = admissionDate;
        sbStartUpScript = new StringBuilder();
        hdnPatientName.Value = patient.FirstName + " " + patient.LastName;

        if (!isModify)
        {
            PrePopulateOrderDocument(product, OrderDocumentProperties, properties);
            var ivDocID = SkinSubstituteIV.GetDocumentID(visit.VisitID.Value);
            SkinSubstituteIVDocument ivDoc = new SkinSubstituteIVDocument();
            if (ivDocID.HasValue)
                ivDoc = (SkinSubstituteIVDocument)DocumentLibrary.Load(ivDocID.Value);
            if (!fromIVDocument && otherFormExists)
                OrderDocumentProperties.Wounds = ivDoc.IVProperties.Wounds;
            if (fromIVDocument || otherFormExists)
                OrderDocumentProperties.OrderInfo.ProcedureDate = ivDoc.IVProperties.ProductOrder.DateOfProcedure;

        }

        OrderVendorProperties = product;

        headerOrderDocumentName.InnerText = product.ProductName + " Order Form";
        IVQuickViewHeader.InnerText = product.ProductName + " Insurance Verification Quick View";
        OrderQuickViewHeader.InnerText = product.ProductName + " Order Quick View";

        hdnVendorName.Value = product.VendorName;
        hdnProductName.Value = product.ProductName;

        hdnVisitDate.Value = visit.VisitDate.ToShortDateString();


        #region Facility Info Section

        SkinSubstituteFacilityInfoSection facilityInfo = product.FacilityInfo;

        if (facilityInfo.Section.Enabled)
        {
            propertiesHelper(trOrderFacilityName, lblOrderFacilityNameText, tbxOrderFacilityName, facilityInfo.FacilityName, OrderDocumentProperties.FacilityInfo.FacilityName, false, true);
            propertiesHelper(trOrderFacilityPhone, lblOrderFacilityPhoneText, tbxOrderFacilityPhone1, facilityInfo.FacilityPhone, OrderDocumentProperties.FacilityInfo.FacilityPhone.AreaCode, false, true);
            propertiesHelper(trOrderFacilityPhone, null, tbxOrderFacilityPhone2, facilityInfo.FacilityPhone, OrderDocumentProperties.FacilityInfo.FacilityPhone.Prefix, false, true);
            propertiesHelper(trOrderFacilityPhone, null, tbxOrderFacilityPhone3, facilityInfo.FacilityPhone, OrderDocumentProperties.FacilityInfo.FacilityPhone.Suffix, false, true);
            propertiesHelper(trOrderFacilityFax, lblOrderFacilityFaxText, tbxOrderFacilityFax1, facilityInfo.FacilityFax, OrderDocumentProperties.FacilityInfo.FacilityFax.AreaCode, false, true);
            propertiesHelper(trOrderFacilityFax, null, tbxOrderFacilityFax2, facilityInfo.FacilityFax, OrderDocumentProperties.FacilityInfo.FacilityFax.Prefix, false, true);
            propertiesHelper(trOrderFacilityFax, null, tbxOrderFacilityFax3, facilityInfo.FacilityFax, OrderDocumentProperties.FacilityInfo.FacilityFax.Suffix, false, true);
            propertiesHelper(trClinicianName, lblClinicianNameText, tbxClinicianName, facilityInfo.ClinicianName, OrderDocumentProperties.FacilityInfo.Clinician, false, true);
            propertiesHelper(trClinicianEmail, lblClinicianEmailText, tbxClinicianEmail, facilityInfo.ClinicianEmail, OrderDocumentProperties.FacilityInfo.ClinicianEmail, false, true);
            propertiesHelper(trOrderContactName, lblOrderContactNameText, tbxOrderContactName, facilityInfo.ContactName, OrderDocumentProperties.FacilityInfo.ContactName, false, true);
            propertiesHelper(trOrderContactEmail, lblOrderContactEmailText, tbxOrderContactEmail, facilityInfo.ContactEmail, OrderDocumentProperties.FacilityInfo.ContactEmail, false, true);
        }
        else
            cgOrderFacilityInfo.Visible = false;

        #endregion

        #region Order Info Section

        SkinSubstituteOrderInfoSection orderInfo = product.OrderInfo;

        if (orderInfo.Section.Enabled)
        {
            if (product.DocumentType != "SkinSubstituteOasisOrderDocument")
            {
                tblOasisOrder.Visible = false;
                propertiesHelper(trOrderPONumber, lblOrderPONumberText, tbxOrderPONumber, orderInfo.PONumber, OrderDocumentProperties.OrderInfo.PONumber, false, true);
                propertiesHelper(trOrderPhysicianName, lblOrderPhysicianNameText, tbxOrderPhysicianName, orderInfo.PhysicianName, OrderDocumentProperties.OrderInfo.PhysicianName, false, true);
                propertiesHelper(trOrderPhysicianNPI, lblOrderPhysicianNPIText, tbxOrderPhysicianNPI, orderInfo.PhysicianNPI, OrderDocumentProperties.OrderInfo.PhysicianNPI, false, true);
                propertiesHelper(trRequestedDeliveryDate, lblRequestedDeliveryDateText, tbxRequestedDeliveryDate, orderInfo.RequestedDeliveryDate, OrderDocumentProperties.OrderInfo.RequestedDeliveryDate.ToShortDateString(), false, true);
                if (product.DocumentType == "SkinSubstituteTheraSkinOrderDocument")
                    trRequestedDeliveryDateWarning.Visible = true;
                propertiesHelper(trOrderProcedureDate, lblOrderProcedureDateText, tbxOrderProcedureDate, orderInfo.ProcedureDate, OrderDocumentProperties.OrderInfo.ProcedureDate.ToShortDateString(), false, true);
                propertiesHelper(trOrderProcedureTime, lblOrderProcedureTimeText, tbxOrderProcedureTime, orderInfo.ProcedureTime, OrderDocumentProperties.OrderInfo.ProcedureTime.HasValue ? OrderDocumentProperties.OrderInfo.ProcedureTime.Value.ToString(SessionManager.TimeDisplayFormat) : "", false, true);
                propertiesHelper(trOrderProjectedShipmentDate, lblOrderProjectedShipmentDateText, lblOrderProjectedShipmentDate, orderInfo.ProjectedShipmentDate, OrderDocumentProperties.OrderInfo.ProjectedShipmentDate.ToShortDateString(), false, true);
                propertiesHelper(trOrderProjectedDeliveryDate, lblOrderProjectedDeliveryDateText, lblOrderProjectedDeliveryDate, orderInfo.ProjectedDeliveryDate, OrderDocumentProperties.OrderInfo.ProjectedDeliveryDate.ToShortDateString(), false, true);
                propertiesHelper(trOrderQuantity, lblOrderQuantityText, tbxOrderQuantity, orderInfo.Quantity, OrderDocumentProperties.OrderInfo.Quantity.ToString(), false, true);
                propertiesHelper(trProductDescription, lblProductDescriptionText, rblProductDescription, orderInfo.ProductDescription, OrderDocumentProperties.OrderInfo.ProductDescription, false, true);
            }
            else
            {
                tblNonOasisOrder.Visible = false;
                cgOrderInfo.Title = "Supplies for Delivery";
                for (int i = 1; i < 10; i++)
                {
                    ddlOasis3by3point5BoxesOrdered.Items.Add(new ListItem(i.ToString(), i.ToString()));
                    ddlOasis3by7BoxesOrdered.Items.Add(new ListItem(i.ToString(), i.ToString()));
                    ddlOasis5by7BoxesOrdered.Items.Add(new ListItem(i.ToString(), i.ToString()));
                    ddlOasis7by10BoxesOrdered.Items.Add(new ListItem(i.ToString(), i.ToString()));
                    ddlOasis7by20BoxesOrdered.Items.Add(new ListItem(i.ToString(), i.ToString()));
                    ddlOasisUltra3by3point5BoxesOrdered.Items.Add(new ListItem(i.ToString(), i.ToString()));
                    ddlOasisUltra3by7BoxesOrdered.Items.Add(new ListItem(i.ToString(), i.ToString()));
                }

                chkOasis3by3point5.Checked = OrderDocumentProperties.OrderInfo.Oasis3by3point5;
                chkOasis3by3point5.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", ddlOasis3by3point5BoxesOrdered.ClientID);
                chkOasis3by7.Checked = OrderDocumentProperties.OrderInfo.Oasis3by7;
                chkOasis3by7.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", ddlOasis3by7BoxesOrdered.ClientID);
                chkOasis5by7.Checked = OrderDocumentProperties.OrderInfo.OasisUltra5by7;
                chkOasis5by7.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", ddlOasis5by7BoxesOrdered.ClientID);
                chkOasis7by10.Checked = OrderDocumentProperties.OrderInfo.OasisUltra7by10;
                chkOasis7by10.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", ddlOasis7by10BoxesOrdered.ClientID);
                chkOasis7by20.Checked = OrderDocumentProperties.OrderInfo.OasisUltra7by20;
                chkOasis7by20.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", ddlOasis7by20BoxesOrdered.ClientID);
                chkOasisUltra3by3point5.Checked = OrderDocumentProperties.OrderInfo.OasisUltra3by3point5;
                chkOasisUltra3by3point5.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", ddlOasisUltra3by3point5BoxesOrdered.ClientID);
                chkOasisUltra3by7.Checked = OrderDocumentProperties.OrderInfo.OasisUltra3by7;
                chkOasisUltra3by7.Attributes["onclick"] = String.Format("ToggleItemFromCheckbox($(this), $('#{0}'));", ddlOasisUltra3by7BoxesOrdered.ClientID);

                if (OrderDocumentProperties.OrderInfo.Oasis3by3point5BoxesOrdered.HasValue)
                    ddlOasis3by3point5BoxesOrdered.SelectedValue = OrderDocumentProperties.OrderInfo.Oasis3by3point5BoxesOrdered.ToString();
                else
                    ddlOasis3by3point5BoxesOrdered.Style["display"] = "none";

                if (OrderDocumentProperties.OrderInfo.Oasis3by7BoxesOrdered.HasValue)
                    ddlOasis3by7BoxesOrdered.SelectedValue = OrderDocumentProperties.OrderInfo.Oasis3by7BoxesOrdered.ToString();
                else
                    ddlOasis3by7BoxesOrdered.Style["display"] = "none";

                if (OrderDocumentProperties.OrderInfo.OasisUltra5by7BoxesOrdered.HasValue)
                    ddlOasis5by7BoxesOrdered.SelectedValue = OrderDocumentProperties.OrderInfo.OasisUltra5by7BoxesOrdered.ToString();
                else
                    ddlOasis5by7BoxesOrdered.Style["display"] = "none";

                if (OrderDocumentProperties.OrderInfo.OasisUltra7by10BoxesOrdered.HasValue)
                    ddlOasis7by10BoxesOrdered.SelectedValue = OrderDocumentProperties.OrderInfo.OasisUltra7by10BoxesOrdered.ToString();
                else
                    ddlOasis7by10BoxesOrdered.Style["display"] = "none";

                if (OrderDocumentProperties.OrderInfo.OasisUltra7by20BoxesOrdered.HasValue)
                    ddlOasis7by20BoxesOrdered.SelectedValue = OrderDocumentProperties.OrderInfo.OasisUltra7by20BoxesOrdered.ToString();
                else
                    ddlOasis7by20BoxesOrdered.Style["display"] = "none";

                if (OrderDocumentProperties.OrderInfo.OasisUltra3by3point5BoxesOrdered.HasValue)
                    ddlOasisUltra3by3point5BoxesOrdered.SelectedValue = OrderDocumentProperties.OrderInfo.OasisUltra3by3point5BoxesOrdered.ToString();
                else
                    ddlOasisUltra3by3point5BoxesOrdered.Style["display"] = "none";

                if (OrderDocumentProperties.OrderInfo.OasisUltra3by7BoxesOrdered.HasValue)
                    ddlOasisUltra3by7BoxesOrdered.SelectedValue = OrderDocumentProperties.OrderInfo.OasisUltra3by7BoxesOrdered.ToString();
                else
                    ddlOasisUltra3by7BoxesOrdered.Style["display"] = "none";
            }
        }
        else
            cgOrderInfo.Visible = false;

        #endregion

        #region Wound Info

        if (product.HasWounds)
        {
            foreach (var wound in woundDocuments)
            {
                orderWoundList.Add(CreateSkinSubstituteIVWound(wound));
            }
            foreach (var w in OrderDocumentProperties.Wounds)
                selectedWoundDocumentIDs.Add(w.WoundDocumentID.Value);
            OrderDocumentProperties.Wounds.Clear();
            OrderDocumentProperties.Wounds.AddRange(orderWoundList);

            if (!qvOrderWoundsBound)
            {
                rptQVWoundListDiv.DataSource = OrderDocumentProperties.Wounds.OrderBy(wound => wound.WoundNumber, new AlphanumComparator());
                rptQVWoundListDiv.DataBind();

                rptQVWoundInfo.DataSource = OrderDocumentProperties.Wounds.OrderBy(wound => wound.WoundNumber, new AlphanumComparator());
                rptQVWoundInfo.DataBind();

                qvOrderWoundsBound = true;
            }
        }
        else
            divWounds.Visible = false;

        #endregion

        #region Delivery Info Section

        SkinSubstituteDeliveryInfoSection deliveryInfo = product.DeliveryInfo;

        if (deliveryInfo.Section.Enabled)
        {
            propertiesHelper(trShippingOption, lblShippingOptionText, ddlShippingOption, deliveryInfo.ShippingOption, OrderDocumentProperties.DeliveryInfo.ShippingOption, false, true);
            propertiesHelper(trPaymentMethod, lblPaymentMethodText, rblPaymentMethod, deliveryInfo.PaymentMethod, OrderDocumentProperties.DeliveryInfo.PaymentMethod, false, true);
            propertiesHelper(trPurchaserPONumber, lblPurchaserPONumberText, tbxPurchaserPONumber, deliveryInfo.PONumber, OrderDocumentProperties.DeliveryInfo.PONumber, false, true);
            propertiesHelper(trNameOfPurchasingOffice, lblNameOfPurchasingOfficeText, tbxNameOfPurchasingOffice, deliveryInfo.PurchasingOffice, OrderDocumentProperties.DeliveryInfo.PurchasingOffice, false, true);
            propertiesHelper(trNameOfPurchasingContact, lblNameOfPurchasingContactText, tbxNameOfPurchasingContact, deliveryInfo.PurchasingContact, OrderDocumentProperties.DeliveryInfo.PurchasingContact, false, true);
            propertiesHelper(trPurchasingPhysicianLicense, lblPurchasingPhysicianLicenseText, tbxPurchasingPhysicianLicense, deliveryInfo.PurchasingPhysicianLicense, OrderDocumentProperties.DeliveryInfo.PurchasingPhysicianLicense, false, true);

            if (product.DocumentType == "SkinSubstituteOasisOrderDocument")
            {
                cgDeliveryInfo.Title = "Billing/Shipping Information";
                hrDeliveryOasis.Visible = true;
                trCreditCardWarning.Visible = true;
                sbStartUpScript.AppendLine("TogglePaymentMethod($('#" + rblPaymentMethod.ClientID + "'));");
            }

            propertiesHelper(trDeliveryFacilityPhone, lblDeliveryFacilityPhoneText, tbxDeliveryFacilityPhone1, deliveryInfo.FacilityPhone, OrderDocumentProperties.DeliveryInfo.FacilityPhone.AreaCode, false, true);
            propertiesHelper(trDeliveryFacilityPhone, null, tbxDeliveryFacilityPhone2, deliveryInfo.FacilityPhone, OrderDocumentProperties.DeliveryInfo.FacilityPhone.Prefix, false, true);
            propertiesHelper(trDeliveryFacilityPhone, null, tbxDeliveryFacilityPhone3, deliveryInfo.FacilityPhone, OrderDocumentProperties.DeliveryInfo.FacilityPhone.Suffix, false, true);
            propertiesHelper(trDeliveryFacilityFax, lblDeliveryFacilityFaxText, tbxDeliveryFacilityFax1, deliveryInfo.FacilityFax, OrderDocumentProperties.DeliveryInfo.FacilityFax.AreaCode, false, true);
            propertiesHelper(trDeliveryFacilityFax, null, tbxDeliveryFacilityFax2, deliveryInfo.FacilityFax, OrderDocumentProperties.DeliveryInfo.FacilityFax.Prefix, false, true);
            propertiesHelper(trDeliveryFacilityFax, null, tbxDeliveryFacilityFax3, deliveryInfo.FacilityFax, OrderDocumentProperties.DeliveryInfo.FacilityFax.Suffix, false, true);
            propertiesHelper(trPurchasingPhysicianEmail, lblPurchasingPhysicianEmailText, tbxPurchasingPhysicianEmail, deliveryInfo.PhysicianEmail, OrderDocumentProperties.DeliveryInfo.PhysicianEmail, false, true);
            propertiesHelper(trPurchasingContactEmail, lblPurchasingContactEmailText, tbxPurchasingContactEmail, deliveryInfo.PurchasingContactEmail, OrderDocumentProperties.DeliveryInfo.PurchasingContactEmail, false, true);


            propertiesHelper(trCarrier, lblCarrierText, ddlCarrier, deliveryInfo.Carrier, OrderDocumentProperties.DeliveryInfo.Carrier, false, true);
            propertiesHelper(trShipTo, lblShipToText, rblShipTo, deliveryInfo.ShipTo, OrderDocumentProperties.DeliveryInfo.ShipTo, false, true);
            if (deliveryInfo.ShipTo.Enabled)
            {
                if (product.DocumentType == "SkinSubstituteOasisOrderDocument")
                {
                    rblShipTo.Attributes["onclick"] = String.Format("ToggleOasisShipTo(this, $('#{0}'), $('#{1}'), $('#{2}'), $('#{3}'), $('#{4}'), $('#{5}'));",
                                                                     tbxShippingAddress1.ClientID,
                                                                     tbxShippingAddress2.ClientID,
                                                                     tbxShippingAddressCity.ClientID,
                                                                     ddlShippingAddressState.ClientID,
                                                                     tbxShippingAddressZip.ClientID,
                                                                     tbxShippingAddressZip2.ClientID);

                    rblBillTo.Attributes["onclick"] = String.Format("ToggleOasisShipTo(this, $('#{0}'), $('#{1}'), $('#{2}'), $('#{3}'), $('#{4}'), $('#{5}'));",
                                                                     tbxBillingAddress1.ClientID,
                                                                     tbxBillingAddress2.ClientID,
                                                                     tbxBillingAddressCity.ClientID,
                                                                     ddlBillingAddressState.ClientID,
                                                                     tbxBillingAddressZip.ClientID,
                                                                     tbxBillingAddressZip2.ClientID);
                }
                else
                {
                    rblShipTo.Attributes["onclick"] = "ToggleShipTo(this)";
                }

                if (facility == null)
                    facility = _facilityService.GetFacility(CurrentFacility.FacilityID);

                Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "FacilityAddress", "var FacilityAddress = " + facility.FacilityAddress.ToJSON() + "; ", true);
                if (!isModify && product.HasQuickView)
                {
                    sbStartUpScript.AppendLine("ToggleShipTo($('#" + rblQVShipTo.ClientID + "'));");
                }
                else if (!isModify && !product.HasQuickView)
                {
                    sbStartUpScript.AppendLine(String.Format("ToggleOasisShipTo($('#{0}'), $('#{1}'), $('#{2}'), $('#{3}'), $('#{4}'), $('#{5}'), $('#{6}'));",
                                                              rblShipTo.ClientID,
                                                              tbxShippingAddress1.ClientID,
                                                              tbxShippingAddress2.ClientID,
                                                              tbxShippingAddressCity.ClientID,
                                                              ddlShippingAddressState.ClientID,
                                                              tbxShippingAddressZip.ClientID,
                                                              tbxShippingAddressZip2.ClientID));
                }

            }
            propertiesHelper(trShippingAddress1, lblShippingAddress1Text, tbxShippingAddress1, deliveryInfo.ShippingAddress1, OrderDocumentProperties.DeliveryInfo.ShippingAddress.AddressLine1, false, true);
            propertiesHelper(trShippingAddress2, lblShippingAddress2Text, tbxShippingAddress2, deliveryInfo.ShippingAddress2, OrderDocumentProperties.DeliveryInfo.ShippingAddress.AddressLine2, false, true);
            propertiesHelper(trShippingAddressCity, lblShippingAddressCityText, tbxShippingAddressCity, deliveryInfo.ShippingCity, OrderDocumentProperties.DeliveryInfo.ShippingAddress.City, false, true);
            propertiesHelperForDDL(trShippingAddressState, lblShippingAddressStateText, ddlShippingAddressState, deliveryInfo.ShippingState, OrderDocumentProperties.DeliveryInfo.ShippingAddress.State, ListOfStates, false, true);
            propertiesHelper(trShippingAddressZip, lblShippingAddressZipText, tbxShippingAddressZip, deliveryInfo.ShippingZip, OrderDocumentProperties.DeliveryInfo.ShippingAddress.ZipCode, false, true);
            tbxShippingAddressZip2.Text = OrderDocumentProperties.DeliveryInfo.ShippingAddress.ZipCode4;

            if (deliveryInfo.BillingSameAsShipping.Enabled)
            {
                chkBillingSameAsShipping.Text = deliveryInfo.BillingSameAsShipping.Label;
                chkBillingSameAsShipping.Checked = OrderDocumentProperties.DeliveryInfo.BillingSameAsShipping;
                chkBillingSameAsShipping.Attributes["onclick"] = String.Format("ToggleItemFromNoneCheckbox($(this), $('#{0}')); ToggleItemFromNoneCheckbox($(this), $('#{1}'));" +
                                                                               "ToggleItemFromNoneCheckbox($(this), $('#{2}')); ToggleItemFromNoneCheckbox($(this), $('#{3}'));" +
                                                                               "ToggleItemFromNoneCheckbox($(this), $('#{4}')); ToggleItemFromNoneCheckbox($(this), $('#{5}'));",
                                                                               trBillTo.ClientID,
                                                                               trBillingAddress1.ClientID,
                                                                               trBillingAddress2.ClientID,
                                                                               trBillingAddressCity.ClientID,
                                                                               trBillingAddressState.ClientID,
                                                                               trBillingAddressZip.ClientID);
                if (OrderDocumentProperties.DeliveryInfo.BillingSameAsShipping)
                {
                    trBillTo.Style["display"] = "none";
                    trBillingAddress1.Style["display"] = "none";
                    trBillingAddress2.Style["display"] = "none";
                    trBillingAddressCity.Style["display"] = "none";
                    trBillingAddressState.Style["display"] = "none";
                    trBillingAddressZip.Style["display"] = "none";
                }
            }
            else
                trBillingSameAsShipping.Visible = false;

            propertiesHelper(trBillTo, lblBillToText, rblBillTo, deliveryInfo.BillTo, OrderDocumentProperties.DeliveryInfo.BillTo, false, true);
            propertiesHelper(trBillingAddress1, lblBillingAddress1Text, tbxBillingAddress1, deliveryInfo.BillingAddress1, OrderDocumentProperties.DeliveryInfo.BillingAddress.AddressLine1, false, true);
            propertiesHelper(trBillingAddress2, lblBillingAddress2Text, tbxBillingAddress2, deliveryInfo.BillingAddress2, OrderDocumentProperties.DeliveryInfo.BillingAddress.AddressLine2, false, true);
            propertiesHelper(trBillingAddressCity, lblBillingAddressCityText, tbxBillingAddressCity, deliveryInfo.BillingCity, OrderDocumentProperties.DeliveryInfo.BillingAddress.City, false, true);
            propertiesHelperForDDL(trBillingAddressState, lblBillingAddressStateText, ddlBillingAddressState, deliveryInfo.BillingState, OrderDocumentProperties.DeliveryInfo.BillingAddress.State, ListOfStates, false, true);
            propertiesHelper(trBillingAddressZip, lblBillingAddressZipText, tbxBillingAddressZip, deliveryInfo.BillingZip, OrderDocumentProperties.DeliveryInfo.BillingAddress.ZipCode, false, true);
            tbxBillingAddressZip2.Text = OrderDocumentProperties.DeliveryInfo.BillingAddress.ZipCode4;
        }

        #endregion

        #region Quick View Order Fields

        if (product.ProductName == "TheraSkin")
            lblQVSendFormText.Text = "Send " + product.ProductName + " Form(s)";
        else if (product.ProductName == "Apligraf")
            lblQVSendFormText.Text = "Send " + product.ProductName + " Form(s) to " + product.VendorName;
        else if (product.ProductName == "Oasis Matrix")
        {
            lblQVSendFormText.Text = "Send " + product.ProductName + " Order";
            divOasisWarning.Visible = true;
        }

        if (!fromIVDocument)
        {
            chkOrder.Checked = true;
            chkOrder.Style["display"] = "none";
            divOrderTitle.Visible = false;
        }

        propertiesHelper(trQVProductDescription, lblQVProductDescriptionText, rblQVProductDescription, product.OrderInfo.ProductDescription, OrderDocumentProperties.OrderInfo.ProductDescription, true);
        propertiesHelper(trQVProcedureDate, lblQVProcedureDateText, dtQVProcedureDate, product.OrderInfo.ProcedureDate, OrderDocumentProperties.OrderInfo.ProcedureDate.ToShortDateString(), true);
        propertiesHelper(trQVProcedureTime, lblQVProcedureTimeText, tbxQVProcedureTime, product.OrderInfo.ProcedureTime, OrderDocumentProperties.OrderInfo.ProcedureTime.ToShortTimeString(), true);
        propertiesHelper(trQVQuantity, lblQVQuantityText, tbxQVQuantity, product.OrderInfo.Quantity, OrderDocumentProperties.OrderInfo.Quantity.ToString(), true);
        propertiesHelper(trQVRequestedDeliveryDate, lblQVRequestedDeliveryDateText, tbxQVRequestedDeliveryDate, product.OrderInfo.RequestedDeliveryDate, OrderDocumentProperties.OrderInfo.RequestedDeliveryDate.ToShortDateString(), true);
        if (product.DocumentType == "SkinSubstituteTheraSkinOrderDocument")
            trQVRequestedDeliveryDateWarning.Visible = true;
        propertiesHelper(trQVPONumber, lblQVPONumberText, tbxQVPONumber, product.OrderInfo.PONumber, OrderDocumentProperties.OrderInfo.PONumber, true);
        propertiesHelper(trQVCarrierOption, lblQVCarrierOptionText, ddlQVCarrierOption, product.DeliveryInfo.Carrier, OrderDocumentProperties.DeliveryInfo.Carrier, true);
        propertiesHelper(trQVProjectedShipmentDate, lblQVProjectedShipmentDateText, lblQVProjectedShipmentDate, orderInfo.ProjectedShipmentDate, OrderDocumentProperties.OrderInfo.ProjectedShipmentDate.ToShortDateString(), true);
        propertiesHelper(trQVProjectedDeliveryDate, lblQVProjectedDeliveryDateText, lblQVProjectedDeliveryDate, orderInfo.ProjectedDeliveryDate, OrderDocumentProperties.OrderInfo.ProjectedDeliveryDate.ToShortDateString(), true);
        propertiesHelper(trQVShipTo, lblQVShipToText, rblQVShipTo, product.DeliveryInfo.ShipTo, OrderDocumentProperties.DeliveryInfo.ShipTo, true);
        propertiesHelper(trQVShippingAddress1, lblQVShippingAddress1Text, tbxQVShippingAddress1, product.DeliveryInfo.ShippingAddress1, OrderDocumentProperties.DeliveryInfo.ShippingAddress.AddressLine1, true);
        propertiesHelper(trQVShippingAddress2, lblQVShippingAddress2Text, tbxQVShippingAddress2, product.DeliveryInfo.ShippingAddress2, OrderDocumentProperties.DeliveryInfo.ShippingAddress.AddressLine2, true);
        propertiesHelper(trQVShippingAddressCity, lblQVShippingAddressCityText, tbxQVShippingAddressCity, product.DeliveryInfo.ShippingCity, OrderDocumentProperties.DeliveryInfo.ShippingAddress.City, true);
        propertiesHelperForDDL(trQVShippingAddressState, lblQVShippingAddressStateText, ddlQVShippingAddressState, product.DeliveryInfo.ShippingState, OrderDocumentProperties.DeliveryInfo.ShippingAddress.State, ListOfStates, true);
        propertiesHelper(trQVShippingAddressZip, lblQVShippingAddressZipText, tbxQVShippingAddressZip, product.DeliveryInfo.ShippingZip, OrderDocumentProperties.DeliveryInfo.ShippingAddress.ZipCode, true);
        tbxQVShippingAddressZip2.Text = OrderDocumentProperties.DeliveryInfo.ShippingAddress.ZipCode4;

        chkOrder.Text = "Order " + product.ProductName + " pending insurance verification";

        #endregion

        if (!product.HasQuickView)
        {
            divIVQuickView.Visible = false;
            divOrderQuickView.Visible = false;
            divSkinSubstituteOrderFormContainer.Style["display"] = "";
        }

        if (showFullForm)
        {
            divOrderQuickView.Style["display"] = "none";
            divSkinSubstituteOrderFormContainer.Style["display"] = "";
        }

        if (otherFormExists)
        {
            divIVQuickView.Style["display"] = "none";
        }

        GenerateClientScriptForOrder();
    }

    #endregion

    public void AttachEventHandlers(NetHealth.WoundExpert.Controls.DropDownList ddlClinician, NetHealth.WoundExpert.Controls.DropDownList ddlPhysician)
    {
        if (ddlClinician != null)
        {
            if (ddlClinician.Attributes.Count > 0 && !string.IsNullOrEmpty(ddlClinician.Attributes["onChange"]))
                ddlClinician.Attributes["onChange"] = "ClinicianChanged(this);" + ddlClinician.Attributes["onChange"];
            else
                ddlClinician.Attributes.Add("onChange", "ClinicianChanged(this);");
        }

        if (ddlPhysician != null)
        {
            if (ddlPhysician.Attributes.Count > 0 && !string.IsNullOrEmpty(ddlPhysician.Attributes["onChange"]))
                ddlPhysician.Attributes["onChange"] = "PhysicianChanged(this);" + ddlPhysician.Attributes["onChange"];
            else
                ddlPhysician.Attributes.Add("onChange", "PhysicianChanged(this);");
        }

    }
}