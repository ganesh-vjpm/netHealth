using System;
using System.Web;
using System.Web.UI;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.TransferObjects;
using System.Text;
using System.Text.RegularExpressions;
using NetHealth.EHR.Domain.Constants;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;

public partial class DocumentViewers_PatientDocumentViewer : DocumentViewer<PatientDocument>, IDocumentPropertiesViewer
{
    private PatientDocument Patient { get; set; }

    [SetterProperty]
    public IImageUrlService ImageUrlService { get; set; }
    [SetterProperty]
    public IPharmacyService PharmacyService { get; set; }
    [SetterProperty]
    public ILoggingService _loggingService { get; set; }
    [SetterProperty]
    public ICodeTableService CodeTableService { get; set; }

    public override void RenderViewer()
    {
        this.Patient = this.Document;
        SetPatientDemographics();
        SetCareProviderInformation();
        SetEmergencyContactInformation();
        SetAdditionalDocumentation();
    }

    #region Methods


    protected void SetPatientDemographics()
    {
        try
        {
            Regex suffixRegex = new Regex(@"^[JjSs][Rr]\.?$");
            string formalNameFormat = (Patient.Suffix.HasValue() && suffixRegex.IsMatch(Patient.Suffix.Trim())) ? "{0}, {1} {2}, {3}" : "{0}, {1} {2} {3}";
            string formalName = String.Format(formalNameFormat, Patient.LastName, Patient.FirstName, Patient.MiddleName, Patient.Suffix).Trim();
            cgDemographicInformation.Title = String.Format("{0} ({1})", formalName.Sanitize(), Patient.PatientNumber.Sanitize());

            if (!String.IsNullOrEmpty(Patient.PatientNumber))
                lblPatientNumber.Text = Patient.PatientNumber.ToString().Sanitize();
            else
                divPatientNumber.Visible = false;

            if (!String.IsNullOrEmpty(Patient.CorporateNumber) && (CurrentFacility.Settings.HasSetting("PatientCorporationNumber")))
                lblPatientCorporateNumber.Text = Patient.CorporateNumber.Sanitize();
            else
                divPatientCorporateNumber.Visible = false;

            if (!String.IsNullOrEmpty(formalName))
                lblFormalName.Text = formalName.Sanitize();
            else
                divPatientFormalName.Visible = false;

            if (Patient.PreviousLastName.HasValue() || Patient.PreviousFirstName.HasValue() || Patient.PreviousMiddleName.HasValue())
            {
                var previousFormalName = string.Format("{0}, {1} {2}", Patient.PreviousLastName, Patient.PreviousFirstName, Patient.PreviousMiddleName).Trim();
                lblPreviousFormalName.Text = previousFormalName.Sanitize();
            }
            else
            {
                divPatientPreviousFormalName.Visible = false;
            }
            if (Patient.DateNameChanged != null)
            {
                lblDateNameChanged.Text = Formatting.NullableDateTimeToString(Patient.DateNameChanged);
            }
            else
            {
                divDateNameChanged.Visible = false;
            }

            if (Patient.PreferredName.HasValue())
            {
                lblPreferredName.Text = Patient.PreferredName.Sanitize();
            }
            else
            {
                divPatientPreferredName.Visible = false;
            }

            PatientTO protectedInfo = new PatientTO();

            if (Patient.DocumentID.HasValue)
            {
                protectedInfo = NetHealth.WoundExpert.Business.Patient.GetProtectedInformation(Patient.DocumentID, Patient.DocumentType);

                if (protectedInfo != null && protectedInfo.SSN.HasValue())
                {
                    if (protectedInfo.SSN.Length == 9)
                    {
                        lblSSN.Text = string.Format("xxx-xx-{0}", protectedInfo.SSN.Substring(5, 4).ToString()).Sanitize();
                    }
                    else
                    {
                        lblSSN.Text = protectedInfo.SSN.Sanitize();
                    }
                }
                else
                {
                    divPatientSSN.Visible = false;
                }
            }
            else
            {
                divPatientSSN.Visible = false;
            }


            if (Patient.DateOfBirth != null)
                lblDOB.Text = Formatting.NullableDateTimeToString(Patient.DateOfBirth);
            else
                divPatientDOB.Visible = false;

            if (Patient.DateOfDeath != null)
                lblDateOfDeath.Text = Formatting.NullableDateTimeToString(Patient.DateOfDeath);
            else
                divDateOfDeath.Visible = false;

            if (!String.IsNullOrEmpty(Patient.CauseOfDeath))
                lblCauseOfDeath.Text = Patient.CauseOfDeath.Sanitize();
            else
                divCauseOfDeath.Visible = false;

            if (!String.IsNullOrEmpty(Patient.Gender))
                lblGender.Text = Patient.Gender.Replace("M", "Male").Replace("F", "Female").Replace("U", "Unknown");
            else
                divPatientGender.Visible = false;

            if (!String.IsNullOrEmpty(Patient.PreferredLanguage))
                lblPreferredLanguage.Text = Patient.PreferredLanguage.Sanitize();
            else
                divPatientPreferredLanguage.Visible = false;
            //Turn off Indentification Header if no information displayed
            divIdentificationInformationHeader.Visible = (divPatientNumber.Visible || divPatientFormalName.Visible || divPatientSSN.Visible
                || divPatientDOB.Visible || divPatientGender.Visible || divPatientPreferredLanguage.Visible);

            if (Patient.Address.AddressLine1.HasValue() || Patient.Address.AddressLine2.HasValue() || Patient.Address.City.HasValue() ||
                  Patient.Address.State.HasValue() || Patient.Address.ZipCode.HasValue() || Patient.Address.County.HasValue() || Patient.Address.Country.HasValue())
            {
                if (Patient.Address.AddressLine1.HasValue())
                    lblAddress.Text = string.Format("{0}<br />", Patient.Address.AddressLine1.Sanitize());

                if (Patient.Address.AddressLine2.HasValue())
                    lblAddress.Text += string.Format("{0}<br />", Patient.Address.AddressLine2.Sanitize());

                if (Patient.Address.City.HasValue() || Patient.Address.State.HasValue() || Patient.Address.ZipCode.HasValue() || Patient.Address.Country.HasValue())
                    lblAddress.Text += string.Format("{0}, {1} {2} {3}", Patient.Address.City.Sanitize(), Patient.Address.State.Sanitize(), Patient.Address.ZipCode.Sanitize(), Patient.Address.Country.Sanitize());


                if ((Patient.Address.County).HasValue())
                {
                    lblCounty.Text = string.Format("{0}<br/>", Patient.Address.County.Sanitize());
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

            if (Patient.SecondaryAddress.AddressLine1.HasValue() || Patient.SecondaryAddress.AddressLine2.HasValue() || Patient.SecondaryAddress.City.HasValue() ||
              Patient.SecondaryAddress.State.HasValue() || Patient.SecondaryAddress.ZipCode.HasValue() || Patient.SecondaryAddress.County.HasValue() || Patient.SecondaryAddress.Country.HasValue())
            {
                if (Patient.SecondaryAddress.AddressLine1.HasValue())
                    lblSecondaryAddress.Text = string.Format("{0}<br />", Patient.SecondaryAddress.AddressLine1.Sanitize());

                if (Patient.SecondaryAddress.AddressLine2.HasValue())
                    lblSecondaryAddress.Text += string.Format("{0}<br />", Patient.SecondaryAddress.AddressLine2.Sanitize());

                if (Patient.Address.City.HasValue() || Patient.SecondaryAddress.State.HasValue() || Patient.SecondaryAddress.ZipCode.HasValue() || Patient.SecondaryAddress.Country.HasValue())
                    lblSecondaryAddress.Text += string.Format("{0}, {1} {2} {3}", Patient.SecondaryAddress.City.Sanitize(), Patient.SecondaryAddress.State.Sanitize(), Patient.SecondaryAddress.ZipCode.Sanitize(), Patient.SecondaryAddress.Country.Sanitize());

                if ((Patient.SecondaryAddress.County).HasValue())
                {
                    lblSecondaryCounty.Text = string.Format("{0}<br/>", Patient.SecondaryAddress.County.Sanitize());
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

            if (Patient.PreviousAddress.AddressLine1.HasValue() || Patient.PreviousAddress.AddressLine2.HasValue() || Patient.PreviousAddress.City.HasValue() ||
              Patient.PreviousAddress.State.HasValue() || Patient.PreviousAddress.ZipCode.HasValue() || Patient.PreviousAddress.County.HasValue() || Patient.PreviousAddress.Country.HasValue())
            {
                if (Patient.PreviousAddress.AddressLine1.HasValue())
                    lblPreviousAddress.Text = string.Format("{0}<br />", Patient.PreviousAddress.AddressLine1.Sanitize());

                if (Patient.PreviousAddress.AddressLine2.HasValue())
                    lblPreviousAddress.Text += string.Format("{0}<br />", Patient.PreviousAddress.AddressLine2.Sanitize());

                if (Patient.Address.City.HasValue() || Patient.PreviousAddress.State.HasValue() || Patient.PreviousAddress.ZipCode.HasValue() || Patient.PreviousAddress.Country.HasValue())
                    lblPreviousAddress.Text += string.Format("{0}, {1} {2} {3}", Patient.PreviousAddress.City.Sanitize(), Patient.PreviousAddress.State.Sanitize(), Patient.PreviousAddress.ZipCode.Sanitize(), Patient.PreviousAddress.Country.Sanitize());

                if ((Patient.PreviousAddress.County).HasValue())
                {
                    lblPreviousCounty.Text = string.Format("{0}<br/>", Patient.PreviousAddress.County.Sanitize());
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

            if (Patient.PhoneNumber.Number.HasValue())
            {
                lblPhone.Text = Patient.PhoneNumber.FormattedNumber.Sanitize();
                if (Patient.PhoneNumber.Type.HasValue())
                    lblPhone.Text += " (" + Patient.PhoneNumber.Type + ")";
            }
            else
                divPatientPhone.Visible = false;

            if (Patient.SecondaryPhoneNumber.Number.HasValue())
            {
                lblSecondPhone.Text = Patient.SecondaryPhoneNumber.FormattedNumber.Sanitize();
                if (Patient.SecondaryPhoneNumber.Type.HasValue())
                    lblSecondPhone.Text += " (" + Patient.SecondaryPhoneNumber.Type + ")";
            }
            else
                divPatientSecondaryPhone.Visible = false;

            if (Patient.FaxNumber.Number.HasValue())
                lblFaxNumber.Text = Patient.FaxNumber.FormattedNumber.Sanitize();
            else
                divPatientFaxNumber.Visible = false;

            if (Patient.NoPatientEmailAddress)
                lblEmailAddress.Text = "No patient email address";
            else if (!String.IsNullOrEmpty(Patient.EmailAddress))
                lblEmailAddress.Text = Patient.EmailAddress.Sanitize();
            else
                divPatientEmailAddress.Visible = false;

            lblReligion.Text = Patient.Religion.Sanitize();
            if (string.IsNullOrEmpty(lblReligion.Text))
                divPatientReligion.Visible = false;

            lblPrimaryEthnicity.Text = Patient.EthnicitiesString.Sanitize();
            if (!lblPrimaryEthnicity.Text.HasValue())
            {
                divPrimaryEthnicity.Visible = false;
            }

            lblSecondaryEthnicity.Text = Patient.SecondaryEthnicitiesString.Sanitize();
            if (!lblSecondaryEthnicity.Text.HasValue())
            {
                divSecondaryEthnicity.Visible = false;
            }

            if (Patient.raceStr.HasValue())
            {
                lblPrimaryRace.Text = Patient.raceStr.Sanitize();
            }

            if (string.IsNullOrEmpty(lblPrimaryRace.Text))
            {
                divPrimaryRace.Visible = false;
            }

            if (Patient.SecondaryRaceStr.HasValue())
            {
                lblSecondaryRace.Text = Patient.SecondaryRaceStr.Sanitize();
            }

            if (string.IsNullOrEmpty(lblSecondaryRace.Text))
            {
                divSecondaryRace.Visible = false;
            }

            if (Patient.CareCenterCode.HasValue)
                lblCareCenter.Text = Patient.CareCenter.Sanitize();
            else
                divCareCenter.Visible = false;

            lblUnit.Text = Patient.Unit.Sanitize();
            if (string.IsNullOrEmpty(lblUnit.Text))
                divUnit.Visible = false;

            if (Patient.HowHeard.HasValue())
                lblHowHeard.Text = Patient.HowHeard.Sanitize();
            else
                divHowHeard.Visible = false;

            if (Patient.NewToHospital.HasValue())
                lblNewToHospital.Text = Patient.NewToHospital.Sanitize();
            else
                divNewToHospital.Visible = false;

            if (Patient.FatherFullName.HasValue())
            {
                lblFathersName.Text = Patient.FatherFullName.Sanitize();
            }
            else
            {
                divFatherName.Visible = false;
            }

            if (Patient.MotherMaidenFirstName.HasValue() || Patient.MotherMaidenLastName.HasValue())
                lblMothersMaidenName.Text = Patient.MotherMaidenFirstName.Sanitize() + " " + Patient.MotherMaidenLastName.Sanitize();
            else
                divMothersMaidenName.Visible = false;

            if (Patient.PreferredConfidentialCommunicationMethod.HasValue())
                lblPrefConfCommunication.Text = Patient.PreferredConfidentialCommunicationMethod.Sanitize();
            else
                divPrefConfCommunication.Visible = false;

            //Turn off Contact Information Header if no contact info displayed
            divContactInformationHeader.Visible = (divPatientAddress.Visible || divPatientPhone.Visible || divPatientSecondaryPhone.Visible ||
                                                   divPatientEmailAddress.Visible || divPatientReligion.Visible || divPrimaryEthnicity.Visible || divSecondaryEthnicity.Visible ||
                                                   divPrimaryRace.Visible || divSecondaryRace.Visible || divCareCenter.Visible || divUnit.Visible || divPatientSecondaryAddress.Visible);

            //If Photo exists, display it
            if (!string.IsNullOrEmpty(Patient.PhotoFileExtension))
            {
                imgPatient.ImageUrl = ImageUrlService.GetImageHandlerUrl($"{Patient.PatientID}.{Patient.PhotoFileExtension}", WoundExpertFileType.Patient,
                    CurrentFacility.FacilityID, true)
                    ?? VirtualPathUtility.ToAbsolute("~/images/avatar-empty.png");
                imgPatient.Attributes["style"] = "width: 210px;";
                imgPatient.Visible = true;
            }
            else
                tblPhoto.Visible = false;

            //Turn off entire content group if no demographic info is displayed
            cgDemographicInformation.Visible = (divIdentificationInformationHeader.Visible || divContactInformationHeader.Visible || tblPhoto.Visible);

            if (DocumentSettings.HasSetting(NetHealth.AccessControl.FacilitySettings.PCC_INTEGRATION))
            {
                lblRoom.Text = Patient?.Room?.Sanitize();
                if (!lblRoom.Text.HasValue())
                {
                    divRoom.Visible = false;
                }
                lblBed.Text = Patient?.Bed?.Sanitize();
                if (!lblBed.Text.HasValue())
                {
                    divBed.Visible = false;
                }
            }
            else
            {
                divRoom.Visible = false;
                divBed.Visible = false;
            }

        }
        catch(Exception ex)
        {
            _loggingService.LogWoundExpertException(new ExceptionTO
            {
                Time = DateTime.Now,
                Method = "SetPatientDemographics",
                UserID = CurrentUser.UserID,
                FacilityID = CurrentFacility.FacilityID,
            }, ex, $"Patient Document Viewer: Failed while trying to patient document viewer");
            throw;
        }        
    }

    protected void SetCareProviderInformation()
    {
        try
        {
            //Left column in Care Providers and Instructions section
            if (Patient.ReferringPhysician.ID.HasValue)
                lblReferringPhysician.Text = Patient.ReferringPhysician.FormalName.Sanitize();
            else
                divReferringPhysician.Visible = false;

            if (Patient.PrimaryCarePhysician.ID.HasValue)
                lblPrimaryCarePhysician.Text = Patient.PrimaryCarePhysician.FormalName.Sanitize();
            else
                divPrimaryCarePhysician.Visible = false;

            if (Patient.WoundCarePhysician.ID.HasValue)
                lblWoundCarePhysician.Text = Patient.WoundCarePhysician.FormalName.Sanitize();
            else
                divWoundCarePhysician.Visible = false;

            if (Patient.IPACode.HasValue)
                lblIPA.Text = Patient.IPA.Sanitize();
            else
                divIPA.Visible = false;

            if (Patient.MSOCode.HasValue)
                lblMSO.Text = Patient.MSO.Sanitize();
            else
                divMSO.Visible = false;

            if (CurrentFacility.Settings.HasSetting("PrimaryPayer"))
            {
                if (Patient.PrimaryPayerCode.HasValue)
                {
                    if (Patient.PrimaryPayerOtherText.HasValue())
                    {
                        lblPrimaryPayer.Text = string.Format("{0}<br/>", Patient.PrimaryPayerOtherText.Sanitize());
                    }
                    else
                    {
                        var primaryPayer = CodeTableService.GetCodeValue(CodeTableConstants.PRIMARY_PAYER, Patient.PrimaryPayerCode, CurrentFacility.FacilityID);
                        lblPrimaryPayer.Text = string.Format("{0}<br/>", primaryPayer);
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
            if (Patient.CaseManager.ID.HasValue)
                lblCaseManager.Text = Patient.CaseManager.FormalName.Sanitize();
            else
                divCaseManager.Visible = false;

            if (CurrentFacility.Settings.HasSetting("WTNClient"))
            {
                if (Patient.PatientCareCoordinator.ID.HasValue)
                    lblPatientCareCoordinator.Text = Patient.PatientCareCoordinator.FormalName.Sanitize();
                else
                    divPatientCareCoordinator.Visible = false;

                if (Patient.CallCenterStaff.ID.HasValue)
                    lblCallCenterStaff.Text = Patient.CallCenterStaff.FormalName.Sanitize();
                else
                    divCallCenterStaff.Visible = false;

                if (Patient.ExternalCaseManager.ID.HasValue)
                    lblExternalCaseManager.Text = Patient.ExternalCaseManager.FormalName.Sanitize();
                else
                    divExternalCaseManager.Visible = false;

                if (Patient.ClinicID.HasValue)
                {
                    lblClinic.Text = Patient.ClinicName.Sanitize();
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

            //Setup Pharmacy Information
            string pharmacyInfoHTML = "";
            //if no new pharmacy/ check ot see if old free text pharmacy is there
            if (Patient.PharmacyID.HasValue || Patient.PharmacyNCPDPID.HasValue())
            {
                var PharmacyData = PharmacyService.GetPharmacy(Patient.PharmacyNCPDPID, Patient.PharmacyID ?? 0, CurrentFacility.FacilityID);

                if (PharmacyData != null)
                {
                    if (PharmacyData.Name.HasValue())
                    {
                        pharmacyInfoHTML += PharmacyData.Name.Sanitize();
                    }

                    StringBuilder sb = new StringBuilder("<em>");

                    if (PharmacyData.Address.AddressLine1.HasValue())
                    {
                        sb.Append("<br/>");
                        sb.Append(PharmacyData.Address.AddressLine1.Sanitize());
                    }

                    if (PharmacyData.Address.AddressLine2.HasValue())
                    {
                        sb.Append("<br/>");
                        sb.Append(PharmacyData.Address.AddressLine2.Sanitize());
                    }

                    if (PharmacyData.Address.City.HasValue() && PharmacyData.Address.State.HasValue() && PharmacyData.Address.ZipCode.HasValue())
                    {
                        sb.Append("<br/>");
                        sb.Append(PharmacyData.Address.City.Sanitize() + ", " + PharmacyData.Address.State.Sanitize() + " " + PharmacyData.Address.ZipCode.Sanitize());

                    }

                    if (PharmacyData.Phone.Number.HasValue())
                    {
                        sb.Append("<br/>");
                        sb.Append("Tel: " + PharmacyData.Phone.FormattedNumber.Sanitize());
                    }

                    if (PharmacyData.Fax.Number.HasValue())
                    {
                        sb.Append("<br/>");
                        sb.Append("Fax: " + PharmacyData.Fax.FormattedNumber.Sanitize());
                    }

                    sb.Append("</em>");
                    pharmacyInfoHTML += sb.ToString();
                }
            }
            else if (Patient.PharmacyName.HasValue())
            {
                pharmacyInfoHTML += Patient.PharmacyName;
                if (Patient.PharmacyPhone.Number.HasValue())
                    pharmacyInfoHTML += String.Format("<br/><em>{0}</em>", Patient.PharmacyPhone.FormattedNumber.Sanitize());
                else
                    pharmacyInfoHTML += "&nbsp;<br />";
            }

            if (pharmacyInfoHTML.HasValue())
            {
                string pharmacyInfoWithHeaderHTML = "";
                pharmacyInfoWithHeaderHTML += "<b>Pharmacy Information:</b><br />" + pharmacyInfoHTML;
                tdPharmacyInfo.Controls.Add(new LiteralControl(pharmacyInfoWithHeaderHTML));
            }
            else
                divPharmacy.Visible = false;

            lblAdvancedDirectives.Text = Patient.AdvancedDirectives.Sanitize();
            if (string.IsNullOrEmpty(lblAdvancedDirectives.Text))
                divAdvancedDirectives.Visible = false;

            lblAdvancedDirectivesMaterialsProvided.Text = Patient.AdvancedDirectivesMaterialsProvided.Sanitize();
            if (string.IsNullOrEmpty(lblAdvancedDirectivesMaterialsProvided.Text))
                divAdvancedDirectivesMaterialsProvided.Visible = false;

            lblPowerofAttorney.Text = Patient.DurablePowerOfAttorney.Sanitize();
            if (Patient.PowerOfAttorneyName.HasValue())
                lblPowerofAttorney.Text += "<br />(" + Patient.PowerOfAttorneyName.Sanitize() + ")";
            if (string.IsNullOrEmpty(lblPowerofAttorney.Text))
                divPOA.Visible = false;

            lblDoNotResuscitate.Text = Patient.DoNotResuscitate.Sanitize();
            if (string.IsNullOrEmpty(lblDoNotResuscitate.Text))
                divDoNotResuscitate.Visible = false;

            lblLivingWill.Text = Patient.LivingWill.Sanitize();
            if (string.IsNullOrEmpty(lblLivingWill.Text))
                divLivingWill.Visible = false;

            lblLivingWillProvided.Text = Patient.LivingWillProvidedToFacility.Sanitize();
            if (string.IsNullOrEmpty(lblLivingWillProvided.Text))
                divLivingWillProvided.Visible = false;


            //Caregiver Information
            lblCapableofSelfCare.Text = Patient.CapableOfSelfCare.Sanitize();
            if (string.IsNullOrEmpty(lblCapableofSelfCare.Text))
                divCapableofSelfCare.Visible = false;

            lblCaregiver.Text = Patient.HasCareGiver.Sanitize();
            if (string.IsNullOrEmpty(lblCaregiver.Text))
                divCaregiver.Visible = false;


            lblCaregiverName.Text = Patient.CareGiver.FormalName.Sanitize();
            divCaregiverName.Visible = !string.IsNullOrEmpty(lblCaregiverName.Text);

            if (!String.IsNullOrEmpty(Patient.CareGiver.PhoneNumber.Number))
                lblCaregiverPhone.Text = Patient.CareGiver.PhoneNumber.FormattedNumber.Sanitize();
            else
                divCaregiverPhone.Visible = false;
            //Turn off header if none of the information is visible
            divCaregiverHeader.Visible = (divCapableofSelfCare.Visible || divCaregiver.Visible || divCaregiverName.Visible || divCaregiverPhone.Visible);

            if (Patient.HomeHealthID.HasValue)
            {
                var homeHealthInfo = NetHealth.WoundExpert.Business.HomeHealthCompanies.Get(Patient.HomeHealthID.Value);
                StringBuilder sbHHC = new StringBuilder();

                if (homeHealthInfo.Name.HasValue())
                    sbHHC.Append(homeHealthInfo.Name.Sanitize());

                if (homeHealthInfo.Address.AddressLine1.HasValue())
                    sbHHC.Append("<br />" + homeHealthInfo.Address.AddressLine1.Sanitize());

                if (homeHealthInfo.Address.AddressLine2.HasValue())
                    sbHHC.Append("<br />" + homeHealthInfo.Address.AddressLine2.Sanitize());

                if (homeHealthInfo.Address.City.HasValue() || homeHealthInfo.Address.State.HasValue() || homeHealthInfo.Address.ZipCode.HasValue())
                    sbHHC.Append(String.Format("<br /> {0}, {1} {2}", homeHealthInfo.Address.City.Sanitize(), homeHealthInfo.Address.State.Sanitize(), homeHealthInfo.Address.ZipCode.Sanitize()));

                if (homeHealthInfo.PhoneNumber.Number.HasValue())
                    sbHHC.Append("<br />" + homeHealthInfo.PhoneNumber.FormattedNumber.Sanitize());


                tblHomeHealthCompanyInfo.Visible = true;
                lblHomeHealthCompanyInfo.Text = sbHHC.ToString();
                lblHomeHealthNurseNew.Text = Patient.HomeHealthNurse;
                tblOldHomeHealthInfo.Visible = false;
            }
            else
            {
                //Home Health Information    
                if (!String.IsNullOrEmpty(Patient.HomeHealthCompany))
                    lblHomeHealthCompany.Text = Patient.HomeHealthCompany.ToString().Sanitize();
                else
                    divHomeHealthCompany.Visible = false;
                if (!String.IsNullOrEmpty(Patient.HomeHealthNurse))
                    lblHomeHealthNurse.Text = Patient.HomeHealthNurse.ToString().Sanitize();
                else
                    divHomeHealthNurse.Visible = false;
                if (!String.IsNullOrEmpty(Patient.HomeHealthPhoneNumber.Number))
                    lblHomeHealthPhone.Text = Patient.HomeHealthPhoneNumber.FormattedNumber.Sanitize();
                else
                    divHomeHealthPhone.Visible = false;
                if (!String.IsNullOrEmpty(Patient.HomeHealthFaxNumber.Number))
                    lblHomeHealthFax.Text = Patient.HomeHealthFaxNumber.FormattedNumber.Sanitize();
                else
                    divHomeHealthFax.Visible = false;
                //Turn off header if none of the information is visible
                divHomeHealthHeader.Visible = (divHomeHealthCompany.Visible || divHomeHealthNurse.Visible || divHomeHealthPhone.Visible || divHomeHealthFax.Visible);
                tblOldHomeHealthInfo.Visible = divHomeHealthHeader.Visible;
            }

            //Set DME Info
            if (Patient.DMEVendorName.HasValue())
                lblDMEVendorInfo.Text = Patient.DMEVendorName.Sanitize();
            else
                divDMEVendorInfo.Visible = false;

            //Authorized Representatives
            if (Patient.AuthorizedRepresentatives.Count > 0)
            {
                StringBuilder sbAuthReps = new StringBuilder();
                foreach (var ar in Patient.AuthorizedRepresentatives)
                {
                    sbAuthReps.Append(ar.FirstName.Sanitize() + " " + ar.LastName.Sanitize());

                    if (ar.Relationship.HasValue())
                        sbAuthReps.Append(", " + ar.Relationship.Sanitize());

                    sbAuthReps.Append("<br />");
                }
                litAuthReps.Text = sbAuthReps.ToString();
            }
            else
                divAuthorizedRepresentatives.Visible = false;

            //Turn off entire content group if none of the information is visible
            cgCareProviders.Visible = (divCaregiverHeader.Visible || divHomeHealthHeader.Visible ||
                                       divReferringPhysician.Visible || divPrimaryCarePhysician.Visible ||
                                       divWoundCarePhysician.Visible || divIPA.Visible || divMSO.Visible || divPrimaryPayer.Visible ||
                                       divPharmacy.Visible ||
                                       divAdvancedDirectives.Visible || divAdvancedDirectivesMaterialsProvided.Visible ||
                                       divPOA.Visible || divDoNotResuscitate.Visible ||
                                       divLivingWill.Visible || divLivingWillProvided.Visible ||
                                       divEmergencyContactInformation.Visible || divDMEVendorInfo.Visible || divAuthorizedRepresentatives.Visible);
        }
        catch (Exception ex)
        {
            _loggingService.LogWoundExpertException(new ExceptionTO
            {
                Time = DateTime.Now,
                Method = "SetCareProviderInformation",
                UserID = CurrentUser.UserID,
                FacilityID = CurrentFacility.FacilityID,
            }, ex, $"Patient Document Viewer: Failed while trying to patient document viewer");
            throw;
        }      
    }

    protected void SetEmergencyContactInformation()
    {
        try
        {
            //Emergency Contact Information   
            lblEmergencyContact.Text = Patient.EmergencyContact.FormalName.Sanitize();
            this.divEmergencyContact.Visible = !string.IsNullOrEmpty(this.lblEmergencyContact.Text);

            this.lblEmergencyRelationship.Text = Patient.EmergencyContactRelationship.Sanitize();
            if (string.IsNullOrEmpty(this.lblEmergencyRelationship.Text))
                this.divEmergencyRelationship.Visible = false;

            this.lblEmergencyPhone.Text = Patient.EmergencyContact.PhoneNumber.FormattedNumber.Sanitize();
            if (string.IsNullOrEmpty(this.lblEmergencyPhone.Text))
                this.divEmergencyPhone.Visible = false;

            if (Patient.EmergencyContactAddress.AddressLine1.HasValue())
            {
                lblEmergencyAddress.Text = string.Format("{0}<br />", Patient.EmergencyContactAddress.AddressLine1.Sanitize());
                if (Patient.EmergencyContactAddress.AddressLine2.HasValue())
                    lblEmergencyAddress.Text += string.Format("{0}<br />", Patient.EmergencyContactAddress.AddressLine2.Sanitize());

                if ((Patient.EmergencyContactAddress.City + Patient.EmergencyContactAddress.State + Patient.EmergencyContactAddress.ZipCode).HasValue())
                    lblEmergencyAddress.Text += string.Format("{0}, {1} {2}", Patient.EmergencyContactAddress.City.Sanitize(), Patient.EmergencyContactAddress.State.Sanitize(), Patient.EmergencyContactAddress.ZipCode.Sanitize());
            }
            else
                divEmergencyAddress.Visible = false;

            this.lblEmergencyGuardian.Text = Patient.EmergencyContactGuardian ? "Yes" : "No";
            if (!Patient.EmergencyContactGuardian)
            {
                this.divEmergencyGuardian.Visible = false;
            }

            this.lblEmergencyGuardianAdLitem.Text = Patient.EmergencyContactGuardianAdLitem ? "Yes" : "No";
            if (!Patient.EmergencyContactGuardianAdLitem)
            {
                this.divEmergencyGuardianAdLitem.Visible = false;
            }


            this.divEmergencyContactHeader.Visible = (this.divEmergencyPhone.Visible ||
                                                      this.divEmergencyRelationship.Visible ||
                                                      this.divEmergencyContact.Visible ||
                                                      this.divEmergencyAddress.Visible ||
                                                      this.divEmergencyGuardian.Visible ||
                                                      this.divEmergencyGuardianAdLitem.Visible);
        }
        catch (Exception ex)
        {
            _loggingService.LogWoundExpertException(new ExceptionTO
            {
                Time = DateTime.Now,
                Method = "SetEmergencyContactInformation",
                UserID = CurrentUser.UserID,
                FacilityID = CurrentFacility.FacilityID,
            }, ex, $"Patient Document Viewer: Failed while trying to patient document viewer");
            throw;
        }       
    }

    protected void SetAdditionalDocumentation()
    {
        try
        {
            if (Patient.HospitalizationsInPastYear.HasValue)
                lblNumberofHospitalizations.Text = Patient.HospitalizationsInPastYear.ToString().Sanitize();
            else
                divNumberofHospitalizations.Visible = false;
            if (Patient.WoundRelatedHospitalizationsInPastYear.HasValue)
                lblNumberofWoundHospitalizations.Text = Patient.WoundRelatedHospitalizationsInPastYear.ToString().Sanitize();
            else
                divNumberofWoundHospitalizations.Visible = false;
            if (Patient.MonthsHomeHealthHasBeenUsed.HasValue)
                lblHowManyMonthsHomeHealth.Text = Patient.MonthsHomeHealthHasBeenUsed.ToString().Sanitize();
            else
                divHowManyMonthsHomeHealth.Visible = false;
            if (Patient.VisitsPerMonth.HasValue)
                lblHowManyvisits.Text = Patient.VisitsPerMonth.ToString().Sanitize();
            else
                divHowManyvisits.Visible = false;

            lblRiskAssessment.Text = Patient.RiskAssessmentPerformed.Sanitize();
            if (string.IsNullOrEmpty(lblRiskAssessment.Text))
                divRiskAssessment.Visible = false;

            //Turn off entire content group if nothing is displayed
            cgAdditionalDocumentation.Visible = (divNumberofHospitalizations.Visible || divNumberofWoundHospitalizations.Visible || divHowManyMonthsHomeHealth.Visible || divHowManyvisits.Visible || divRiskAssessment.Visible);
        }
        catch (Exception ex)
        {
            _loggingService.LogWoundExpertException(new ExceptionTO
            {
                Time = DateTime.Now,
                Method = "SetAdditionalDocumentation",
                UserID = CurrentUser.UserID,
                FacilityID = CurrentFacility.FacilityID,
            }, ex, $"Patient Document Viewer: Failed while trying to patient document viewer");
            throw;
        }
    }

    #endregion


    #region IDocumentPropertiesViewer Members

    public DocumentProperties DocumentProperties { get; set; }

    public void HideProperties()
    {
        //Do Nothing
    }

    #endregion
}
