<%@ Control Language="C#" AutoEventWireup="true"
  Inherits="DocumentViewers_EducationBarriersToLearningDocumentViewer" Codebehind="EducationBarriersToLearningDocumentViewer.ascx.cs" %>

    <WoundExpert:ContentGroup ID="cgItems" runat="server" BodyCSSClass="cgBodyGrayBG">
        <table width="100%">
            <tr>
                <td id="Td1" runat="server" width="50%" valign="top">
                    <table id="Table1" runat="server">
                        <tr id="trCommunicationNeeds" runat="server">
                            <td>Communication Needs:</td>
                        </tr>
                        <tr id="trCommunicationNeedsNotes" runat="server">
                            <td id="tdCommunicationNeeds" runat="server"></td>
                        </tr>      
                        <tr id="trCompletedLevelOfEducation" runat="server">
                            <td>
                                Completed Level of Education:
                            </td>
                            <td>
                                <asp:Label ID="lblCompletedLevelOfEducation" runat="server" />
                            </td>
                        </tr>                    
                        <tr id="trCulturalPractices" runat="server">
                            <td>
                                Cultural / Religious Practices:
                            </td>
                            <td>
                                <asp:Label ID="lblCulturalPractices" runat="server" />
                            </td>
                        </tr>
                        <tr id="trCulturalPracticeNotes" runat="server">
                            <td>
                                &nbsp;&nbsp;&nbsp;Notes:
                            </td>
                            <td>
                                <asp:Label ID="lblCulturalPracticesNotes" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trDiseasePrevention" runat="server">
                            <td>
                                Disease Prevention:
                            </td>
                            <td>
                                <asp:Label ID="lblDiseasePrevention" runat="server" />
                            </td>
                        </tr>
                        <tr id="trDiseasePreventionNotes" runat="server">
                            <td>
                                &nbsp;&nbsp;&nbsp;Notes:
                            </td>
                            <td>
                                <asp:Label ID="lblDiseasePreventionNotes" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trEmotionalDisability" runat="server">
                            <td>
                                Emotional Disability:
                            </td>
                            <td>
                                <asp:Label ID="lblEmotionalDisability" runat="server" />
                            </td>
                        </tr>
                        <tr id="trEmotionalDisabilityNotes" runat="server">
                            <td>
                                &nbsp;&nbsp;&nbsp;Notes:
                            </td>
                            <td>
                                <asp:Label ID="lblEmotionalDisabilityNotes" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trHearingImpairment" runat="server">
                            <td>Hearing Impairment:</td>
                            <td>
                                <asp:Label ID="lblHearingImpairment" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trHearingImpairmentDetails" runat="server">
                            <td colspan="2" id="tdHearingImpairmentDetails" runat="server">
                                
                            </td>
                        </tr>
                        <tr id="trLearnsBest" runat="server">
                            <td>
                                How do you learn best:
                            </td>
                            <td>
                                <asp:Label ID="lblLearnsBest" runat="server" />
                            </td>
                        </tr>
                        <tr id="trSensoryImpaired" runat="server">
                            <td>
                                Sensory Impaired:
                            </td>
                            <td>
                                <asp:Label ID="lblSensoryImpaired" runat="server" />
                            </td>
                        </tr>
                        <tr id="trUnableToLearn" runat="server">
                            <td>
                                Unable to Learn:
                            </td>
                            <td>
                                <asp:Label ID="lblUnableToLearn" runat="server" />
                            </td>
                        </tr>
                    </table>
                </td>
                <td id="Td2" runat="server" width="50%" valign="top">
                    <table id="Table2" runat="server">
                        <tr id="trImmunization" runat="server">
                            <td>
                                Immunization:
                            </td>
                            <td>
                                <asp:Label ID="lblImmunization" runat="server" />
                            </td>
                        </tr>
                        <tr id="trImmunizationNotes" runat="server">
                            <td>
                                &nbsp;&nbsp;&nbsp;Notes:
                            </td>
                            <td>
                                <asp:Label ID="lblImmunizationNotes" runat="server"></asp:Label>
                            </td>
                        </tr>  
                        <tr id="trLevelOfConsciousness" runat="server">
                            <td>
                                Level of Consciousness:
                            </td>
                            <td>
                                <asp:Label ID="lblLevelOfConsciousness" runat="server" />
                            </td>
                        </tr>                                                                  
                        <tr id="trLifeStyleChanges" runat="server">
                            <td>
                                Lifestyle Changes Needed:
                            </td>
                            <td>
                                <asp:Label ID="lblLifestyleChanges" runat="server" />
                            </td>
                        </tr>
                        <tr id="trLifeStyleChangesNotes" runat="server">
                            <td>
                                &nbsp;&nbsp;&nbsp;Notes:
                            </td>
                            <td>
                                <asp:Label ID="lblLifeStyleChangesNotes" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trPatientRightsAndResponsibilities" runat="server">
                            <td>
                                Patient Rights and Responsibilities:
                            </td>
                            <td>
                                <asp:Label ID="lblPatientRightsAndResponsibilities" runat="server" />
                            </td>
                        </tr>
                        <tr id="trPatientRightsAndResponsibilitiesNotes" runat="server">
                            <td>
                                &nbsp;&nbsp;&nbsp;Notes:
                            </td>
                            <td>
                                <asp:Label ID="lblPatientRightsAndResponsibilitiesNotes" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trPhysicalDisability" runat="server">
                            <td>
                                Physical Disability:
                            </td>
                            <td>
                                <asp:Label ID="lblPhysicalDisability" runat="server" />
                            </td>
                        </tr>
                        <tr id="trPhysicalDisabilityNotes" runat="server">
                            <td>
                                &nbsp;&nbsp;&nbsp;Notes:
                            </td>
                            <td>
                                <asp:Label ID="lblPhysicalDisabilityNotes" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trPreferredLanguage" runat="server">
                            <td>
                                Preferred Language:
                            </td>
                            <td>
                                <asp:Label ID="lblPreferredLanguage" runat="server" />
                            </td>
                        </tr>                                                
                        <tr id="trScreeningTests" runat="server">
                            <td>
                                Screening Tests Recommended:
                            </td>
                            <td>
                                <asp:Label ID="lblScreeningTests" runat="server" />
                            </td>
                        </tr>
                        <tr id="trScreeningTestsNotes" runat="server">
                            <td>
                                &nbsp;&nbsp;&nbsp;Notes:
                            </td>
                            <td>
                                <asp:Label ID="lblScreeningTestsNotes" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trSupportSystemInvolvement" runat="server">
                            <td>Support System Involvement:</td>
                            <td>
                                <asp:Label ID="lblSupportSystemInvolvement" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trSupportSystemInvolvementNotes" runat="server">
                            <td>
                                &nbsp;&nbsp;&nbsp;Notes:
                            </td>
                            <td>
                                <asp:Label ID="lblSupportSystemInvolvementNotes" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trVisionImpairment" runat="server">
                            <td>Vision Impairment:</td>
                            <td>
                                <asp:Label ID="lblVisionImpairment" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trVisionImpairmentDetails" runat="server">
                            <td colspan="2" id="tdVisionImpairmentDetails" runat="server"></td>
                        </tr>
                        <tr id="trUnwillingToLearn" runat="server">
                            <td>
                                Unwilling to Learn:
                            </td>
                            <td>
                                <asp:Label ID="lblUnwillingToLearn" runat="server" />
                            </td>
                        </tr>
                        <tr id="trLanguageImpaired" runat="server">
                            <td>
                                Language Impaired:
                            </td>
                            <td>
                                <asp:Label ID="lblLanguageImpaired" runat="server" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr id="trWillingnessAndReadinessToLearn" runat="server">
                <td>
                    Willingness and Readiness to Learn:
                </td>
                <td>
                    <asp:Label ID="lblWillingnessAndReadinessToLearn" runat="server" />                        
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>
