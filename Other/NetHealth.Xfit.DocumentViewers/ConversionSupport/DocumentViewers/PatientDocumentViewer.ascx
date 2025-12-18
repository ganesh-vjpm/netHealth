<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PatientDocumentViewer" Codebehind="PatientDocumentViewer.ascx.cs" %>

<div id="divSquash" style="width: 660px;">
        <woundexpert:contentgroup ID="cgDemographicInformation" runat="Server" 
            Title="Patient Demographics">
            <table width="100%" cellpadding="0" cellspacing="0" class="vtAllTD">
                <tr>
                    <td class="TwoCells">
                        <table width="100%">
                            <thead>
                                <tr id="divIdentificationInformationHeader" runat="server">
                                    <td colspan="2" align="center">
                                        <u>Identification Information</u>
                                    </td>
                                </tr>
                            </thead>
                            <tbody>
                                <tr id="divPatientNumber" runat="server">
                                    <td style="width: 50%;">
                                        Patient #:</td>
                                    <td>
                                        <asp:Label ID="lblPatientNumber" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPatientCorporateNumber" runat="server">
                                    <td style="width: 50%;">
                                        Patient Corporate #:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPatientCorporateNumber" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="divPatientFormalName" runat="server">
                                    <td>
                                        Name:</td>
                                    <td>
                                        <asp:Label ID="lblFormalName" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPatientPreviousFormalName" runat="server">
                                    <td>
                                        Previous Name:</td>
                                    <td>
                                        <asp:Label ID="lblPreviousFormalName" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divDateNameChanged" runat="server">
                                    <td>
                                        Date Name Was Changed:</td>
                                    <td>
                                        <asp:Label ID="lblDateNameChanged" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPatientPreferredName" runat="server">
                                    <td>
                                        Preferred Name:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPreferredName" runat="server"/>
                                    </td>
                                </tr>
                                <tr id="divPatientSSN" runat="server">
                                    <td>
                                        SSN:</td>
                                    <td>
                                        <asp:Label ID="lblSSN" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPatientDOB" runat="server">
                                    <td>
                                        DOB:</td>
                                    <td>
                                        <asp:Label ID="lblDOB" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divDateOfDeath" runat="server">
                                    <td>Date of Death:</td>
                                    <td>
                                        <asp:Label ID="lblDateOfDeath" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divCauseOfDeath" runat="server">
                                    <td>Cause of Death:</td>
                                    <td>
                                        <asp:Label ID="lblCauseOfDeath" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPatientGender" runat="server">
                                    <td>
                                        Sex:</td>
                                    <td>
                                        <asp:Label ID="lblGender" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPrimaryEthnicity" runat="server">
                                    <td>
                                        Primary Ethnicities:</td>
                                    <td>
                                        <asp:Label ID="lblPrimaryEthnicity" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divSecondaryEthnicity" runat="server">
                                    <td>
                                        Secondary Ethnicities:</td>
                                    <td>
                                        <asp:Label ID="lblSecondaryEthnicity" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPrimaryRace" runat="server">
                                    <td>
                                        Primary Race(s):</td>
                                    <td>
                                        <asp:Label ID="lblPrimaryRace" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divSecondaryRace" runat="server">
                                    <td>
                                        Secondary Race(s):</td>
                                    <td>
                                        <asp:Label ID="lblSecondaryRace" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPatientReligion" runat="server">
                                    <td>
                                        Religion:</td>
                                    <td>
                                        <asp:Label ID="lblReligion" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPatientPreferredLanguage" runat="server">
                                    <td>
                                        Preferred Language:</td>
                                    <td>
                                        <asp:Label ID="lblPreferredLanguage" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divFatherName" runat="server">
                                    <td>
                                        Father's Name:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblFathersName" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divMothersMaidenName" runat="server">
                                    <td>
                                        Mother's Maiden Name:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblMothersMaidenName" runat="server" />
                                    </td>
                                </tr>

                                <tr id="divPrefConfCommunication" runat="server">
                                    <td>
                                        Preferred Confidential Communication:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPrefConfCommunication" runat="server" />
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                        <table width="100%" id="divPatientContactInformation" runat="server">
                            <thead>
                                <tr id="divContactInformationHeader" runat="server">
                                    <td colspan="2" align="center">
                                        <u>Contact Information</u>
                                    </td>
                                </tr>
                            </thead>
                            <tbody>
                                <tr id="divPatientAddress" runat="server">
                                    <td style="width: 50%;">
                                        Address:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblAddress" runat="server" />
                                    </td>
                                    </tr>
                                   <tr id="divPrimaryCounty" runat="server">
                                    <td style="width: 50%;">
                                        Primary County:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblCounty" runat="server" />
                                    </td>
                                    </tr>
                                     <tr >
                                    <td><br /></td>
                                 </tr>

                                <tr id="divPatientSecondaryAddress" runat="server">
                                    <td style="width: 50%;">
                                        Secondary Address:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblSecondaryAddress" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divSecondaryCounty" runat="server">
                                    <td style="width: 50%;">
                                        Secondary County:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblSecondaryCounty" runat="server" />
                                    </td>
                                    </tr>
                                  <tr >
                                    <td><br /></td>
                                 </tr>
                                <tr id="divPatientPreviousAddress" runat="server">
                                    <td style="width: 50%;">
                                        Previous Address:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPreviousAddress" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPreviousCounty" runat="server">
                                    <td style="width: 50%;">
                                        Previous County:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPreviousCounty" runat="server" />
                                    </td>
                                    </tr>
                                  <tr >
                                    <td><br /></td>
                                 </tr>
                                    <tr id="divPatientPhone" runat="server">
                                    <td>
                                        Phone:</td>
                                    <td>
                                        <asp:Label ID="lblPhone" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPatientSecondaryPhone" runat="server">
                                    <td>
                                        Secondary Phone:</td>
                                    <td>
                                        <asp:Label ID="lblSecondPhone" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPatientFaxNumber" runat="server">
                                    <td>
                                        Fax Number: 
                                    </td>
                                    <td>
                                        <asp:Label ID="lblFaxNumber" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divPatientEmailAddress" runat="server">
                                    <td>
                                        Email Address:</td>
                                    <td>
                                        <asp:Label ID="lblEmailAddress" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divCareCenter" runat="server">
                                    <td>
                                        Care Center:</td>
                                    <td>
                                        <asp:Label ID="lblCareCenter" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divUnit" runat="server">
                                    <td>
                                        Unit:</td>
                                    <td>
                                        <asp:Label ID="lblUnit" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divRoom" runat="server">
                                    <td>
                                        Room:</td>
                                    <td>
                                        <asp:Label ID="lblRoom" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divBed" runat="server">
                                    <td>
                                        Bed:</td>
                                    <td>
                                        <asp:Label ID="lblBed" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divHowHeard" runat="server">
                                    <td>
                                        How Heard:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblHowHeard" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divNewToHospital" runat="server">
                                    <td>
                                        New to Hospital:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblNewToHospital" runat="server" />
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                    <td>
                        &nbsp;</td>
                    <td class="TwoCells">
                        <table id="tblPhoto" runat="server" width="100%">
                            <tr>
                                <td align="center">
                                    <asp:Image ID="imgPatient" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </woundexpert:contentgroup>
        <woundexpert:contentgroup ID="cgCareProviders" runat="server" 
            Title="Care Providers and Instructions">
            <table width="100%">
                <tr>
                    <td class="TwoCells">
                        <table width="100%">
                            <tr id="divWoundCarePhysician" runat="server">
                                <td valign="top">
                                    Wound Care Physician:
                                </td>
                                <td>
                                    <asp:Label ID="lblWoundCarePhysician" runat="server" />
                                </td>
                            </tr>
                            <tr id="divReferringPhysician" runat="server">
                                <td valign="top">
                                    Referring Physician:
                                </td>
                                <td>
                                    <asp:Label ID="lblReferringPhysician" runat="server" />
                                </td>
                            </tr>
                            <tr id="divPrimaryCarePhysician" runat="server">
                                <td valign="top">
                                    Primary Care Physician:
                                </td>
                                <td>
                                    <asp:Label ID="lblPrimaryCarePhysician" runat="server" />
                                </td>
                            </tr>
                            <tr id="divIPA" runat="server">
                                <td>
                                    IPA:
                                </td>
                                <td>
                                    <asp:Label ID="lblIPA" runat="server" />
                                </td>
                            </tr>
                            <tr id="divMSO" runat="server">
                                <td>
                                    MSO:
                                </td>
                                <td>
                                    <asp:Label ID="lblMSO" runat="server" />
                                </td>
                            </tr>
                             <tr id="divPrimaryPayer" runat="server">
                                <td>
                                    Primary Payer:
                                </td>
                                <td>
                                    <asp:Label ID="lblPrimaryPayer" runat="server" />
                                </td>
                            </tr>
                            <tr id="divCaseManager" runat="server">
                                <td>
                                    Case Manager:
                                </td>
                                <td>
                                    <asp:Label ID="lblCaseManager" runat="server" />
                                </td>
                            </tr>
                            <tr id="divPatientCareCoordinator" runat="server">
                                <td>
                                    Patient Care Coordinator:
                                </td>
                                <td>
                                    <asp:Label ID="lblPatientCareCoordinator" runat="server" />
                                </td>
                            </tr>
                            <tr id="divCallCenterStaff" runat="server">
                                <td>
                                    Call Center Staff:
                                </td>
                                <td>
                                    <asp:Label ID="lblCallCenterStaff" runat="server" />
                                </td>
                            </tr>
                            <tr id="divExternalCaseManager" runat="server">
                                <td>
                                    External Case Manager:
                                </td>
                                <td>
                                    <asp:Label ID="lblExternalCaseManager" runat="server" />
                                </td>
                            </tr>
                            <tr id="divClinic" runat="server">
                                <td>
                                    Clinic:
                                </td>
                                <td>
                                    <asp:Label ID="lblClinic" runat="server" />
                                </td>
                            </tr>
                            <tr id="divPharmacy" runat="server">
                                <td>
                                    Pharmacy:
                                </td>
                                <td id="tdPharmacyInfo" runat="server" />
                            </tr>
                            <tr id="divAdvancedDirectives" runat="server">
                                <td>
                                    Advanced Directives:
                                </td>
                                <td>
                                    <asp:Label ID="lblAdvancedDirectives" runat="server" />
                                </td>
                            </tr>
                            <tr id="divAdvancedDirectivesMaterialsProvided" runat="server">
                                <td>
                                    Advanced Directives Materials Provided?:
                                </td>
                                <td>
                                    <asp:Label ID="lblAdvancedDirectivesMaterialsProvided" runat="server" />
                                </td>
                            </tr>
                            <tr id="divPOA" runat="server">
                                <td>
                                    Durable power of attorney for healthcare:
                                </td>
                                <td>
                                    <asp:Label ID="lblPowerofAttorney" runat="server" />
                                </td>
                            </tr>
                            <tr id="divDoNotResuscitate" runat="server">
                                <td>
                                    Do not resuscitate:
                                </td>
                                <td>
                                    <asp:Label ID="lblDoNotResuscitate" runat="server" />
                                </td>
                            </tr>
                            <tr id="divLivingWill" runat="server">
                                <td>
                                    Living Will:
                                </td>
                                <td>
                                    <asp:Label ID="lblLivingWill" runat="server" />
                                </td>
                            </tr>
                            <tr id="divLivingWillProvided" runat="server">
                                <td>
                                    Copy of Living Will Provided to Facility:
                                </td>
                                <td>
                                    <asp:Label ID="lblLivingWillProvided" runat="server" />
                                </td>
                            </tr>
                            <tr id="divAuthorizedRepresentatives" runat="server">
                              <td colspan="2">
                              <div style="text-align:center;"><u>Patient Portal Authorized Representatives</u></div>
                                <asp:Literal runat="server" ID="litAuthReps"></asp:Literal>
                              </td>
                            </tr>
                        </table>
                    </td>
                    <td class="vd">
                        &nbsp;</td>
                    <td class="TwoCells">
                        <table id="divEmergencyContactInformation" runat="server" width="100%">
                            <thead>
                                <tr id="divEmergencyContactHeader" runat="server">
                                    <td colspan="2" align="center">
                                        <u>Family/Emergency Contact Information</u>
                                    </td>
                                </tr>
                            </thead>
                            <tr id="divEmergencyContact" runat="server">
                                <td width="160px">Contact:</td>
                                <td><asp:Label ID="lblEmergencyContact" runat="server" /></td>
                            </tr>
                            <tr id="divEmergencyRelationship" runat="server">
                                <td width="160px">Contact Relationship:</td>
                                <td><asp:Label ID="lblEmergencyRelationship" runat="server" /></td>
                            </tr>
                            <tr id="divEmergencyGuardian" runat="server">
                                <td width="160px">Patient Guardian?</td>
                                <td><asp:Label ID="lblEmergencyGuardian" runat="server" /></td>
                            </tr>
                            <tr id="divEmergencyGuardianAdLitem" runat="server">
                                <td width="160px">Patient Guardian Ad Litem?</td>
                                <td><asp:Label ID="lblEmergencyGuardianAdLitem" runat="server" /></td>
                            </tr>
                            <tr id="divEmergencyPhone" runat="server">
                                <td width="160px">Contact Phone:</td>
                                <td style="white-space: nowrap;"><asp:Label ID="lblEmergencyPhone" runat="server" /></td>
                            </tr>
                                <tr id="divEmergencyAddress" runat="server">
                                    <td style="width: 50%;">
                                        Address:</td>
                                    <td>
                                        <asp:Label ID="lblEmergencyAddress" runat="server" />
                                    </td>
                                </tr>
                        </table>    
                        <table id="divCareGiverInfo" runat="server" width="100%">
                            <thead>
                                <tr id="divCaregiverHeader" runat="server">
                                    <td colspan="2" align="center">
                                        <u>Caregiver Information</u>
                                    </td>
                                </tr>
                            </thead>
                            <tbody>
                                <tr id="divCapableofSelfCare" runat="server">
                                    <td width="160px">
                                        Capable of Self Care:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblCapableofSelfCare" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divCaregiver" runat="server">
                                    <td width="160px">
                                        Caregiver:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblCaregiver" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divCaregiverName" runat="server">
                                    <td width="160px">
                                        Name:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblCaregiverName" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divCaregiverPhone" runat="server">
                                    <td width="160px">
                                        Caregiver Phone:
                                    </td>
                                    <td style="white-space: nowrap;">
                                        <asp:Label ID="lblCaregiverPhone" runat="server" />
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                        <table id="tblOldHomeHealthInfo" runat="server" width="100%">
                            <thead>
                                <tr id="divHomeHealthHeader" runat="server">
                                    <td colspan="2" align="center">
                                        <u>Home Health Information</u>
                                    </td>
                                </tr>
                            </thead>
                            <tbody>
                                <tr id="divHomeHealthCompany" runat="server">
                                    <td width="160px">
                                        Company Name:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblHomeHealthCompany" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divHomeHealthNurse" runat="server">
                                    <td width="160px">
                                        Nurse:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblHomeHealthNurse" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divHomeHealthPhone" runat="server">
                                    <td width="160px">
                                        Phone:
                                    </td>
                                    <td style="white-space: nowrap;">
                                        <asp:Label ID="lblHomeHealthPhone" runat="server" />
                                    </td>
                                </tr>
                                <tr id="divHomeHealthFax" runat="server">
                                    <td width="160px">
                                        Fax:
                                    </td>
                                    <td style="white-space: nowrap;">
                                        <asp:Label ID="lblHomeHealthFax" runat="server" />
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                        <table id="tblHomeHealthCompanyInfo" runat="server" visible="false" width="100%">
                            <thead>
                                <tr id="trHomeHealthCompany" runat="server">
                                    <td colspan="2" align="center">
                                        <u>Home Health</u>
                                    </td>
                                </tr>
                            </thead>
                            <tbody>
                                <tr id="Tr2" runat="server">
                                    <td style="vertical-align: top">
                                        Home Health Company:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblHomeHealthCompanyInfo" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td width="160px">
                                        Nurse:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblHomeHealthNurseNew" runat="server" />
                                    </td>
                                </tr>                                
                            </tbody>
                        </table>
                        <table id="divDMEVendorInfo" runat="server">
                            <thead>
                                <tr>
                                    <td style="text-decoration: underline; text-align: center;" colspan="2">
                                        Durable Medical Equipment Information
                                    </td>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td>
                                       Durable Medical Equipment Vendor:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblDMEVendorInfo" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </tbody>
                        </table>  
                    </td>
                </tr>
            </table>
        </woundexpert:contentgroup>                
        <woundexpert:contentgroup ID="cgAdditionalDocumentation" runat="server" 
            Title="Additional Documentation">
            <table style="width: 100%;">
                <tr id="divNumberofHospitalizations" runat="server">
                    <td style="width: 75%;">
                        Number of hospitalizations in the past year:
                    </td>
                    <td>
                        <asp:Label ID="lblNumberofHospitalizations" runat="server" />
                    </td>
                </tr>
                <tr id="divNumberofWoundHospitalizations" runat="server">
                    <td>
                        Number of wound related hospitalizations in the past year:
                    </td>
                    <td>
                        <asp:Label ID="lblNumberofWoundHospitalizations" runat="server" />
                    </td>
                </tr>
                <tr id="divHowManyMonthsHomeHealth" runat="server">
                    <td>
                        How many months has a home health program been used prior to this?
                    </td>
                    <td>
                        <asp:Label ID="lblHowManyMonthsHomeHealth" runat="server" />
                    </td>
                </tr>
                <tr id="divHowManyvisits" runat="server">
                    <td>
                        How many visits did the patient receive monthly?
                    </td>
                    <td>
                        <asp:Label ID="lblHowManyvisits" runat="server" />
                    </td>
                </tr>
                <tr id="divRiskAssessment" runat="server">
                    <td>
                        Risk Assessment performed within 24hrs of admission?
                    </td>
                    <td>
                        <asp:Label ID="lblRiskAssessment" runat="server" />
                    </td>
                </tr>
            </table>
        </woundexpert:contentgroup>
    </div>