<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_MedicalHistoryDocumentViewer" Codebehind="MedicalHistoryDocumentViewer.ascx.cs" %>

<style>
    .medicalHistory .smallSpace {
        width: 5px;
    }

    .medicalHistory .sectionHeader {
        font-style: italic;
        font-weight: bold;
    }
</style>

<WoundExpert:ContentGroup ID="cgInfoObtained" runat="server" Title="Information Obtained From" BodyCSSClass="cgBodyNoBGNoPad">
    <asp:Label ID="lblInformationObtained" runat="server" /><asp:Label ID="lblUnableToObtainDetail" runat="server"></asp:Label>
</WoundExpert:ContentGroup>

<table id="tblNochanges" runat="server" visible="false">
    <tr id="trNoChangeHist" runat="server">
        <td>No changes to medical history</td>
    </tr>
    
</table>

<div id="divPrePeriPostNatalHistory" runat="server" class="medicalHistory">
    <span class="sectionHeader">Pre/ Peri/ Post Natal History</span>
    <div id="divPrenatalHistory" runat="server">
        <span class="sectionHeader">Prenatal History</span>
        <div id="divComplicationsDuringPregnancy" runat="server">
            <span class="bold">Complications during pregnancy</span><br />
            <asp:Label runat="server" ID="lblComplicationsDuringPregnancy"></asp:Label>
        </div>
        <div id="divRestrictionsDuringPregnancy" runat="server">
            <span class="bold">Restrictions during pregnancy</span><br />
            <asp:Label runat="server" ID="lblRestrictionsDuringPregnancy"></asp:Label>
        </div>
        <br />
    </div>
    <div id="divPerinatalHistory" runat="server">
        <span class="sectionHeader">Perinatal History</span>
        <div id="divPerinatalBirthWeight" runat="server">
            <span class="bold">Birth Weight: </span>
            <asp:Label runat="server" ID="lblBirthWeight"></asp:Label>
        </div>
        <div id="divPerinatalLength" runat="server">
            <span class="bold">Length:  </span>
            <asp:Label runat="server" ID="lblPerinatalLength"></asp:Label>
        </div>
        <div id="divPerinatalTerm" runat="server">
            <span class="bold">Term:  </span>
            <asp:Label runat="server" ID="lblPerinatalTerm"></asp:Label>
        </div>
        <div id="divPerinatalHospitalDuration" runat="server">
            <span class="bold">Hospital Duration:  </span>
            <asp:Label runat="server" ID="lblPerinatalHospitalDuration"></asp:Label>
        </div>
        <div id="divPerinatalMultiples" runat="server">
            <span class="bold">Multiples:  </span>
            <asp:Label runat="server" ID="lblPerinatalMultiples"></asp:Label>
        </div>
        <div id="divPerinatalDeliveryMethod" runat="server">
            <span class="bold">Method of Delivery:  </span>
            <asp:Label runat="server" ID="lblPerinatalDeliveryMethod"></asp:Label>
        </div>
        <div id="divPerinatalApgarScore" runat="server">
            <span class="bold">Apgar Scores:  </span>
            <asp:Label runat="server" ID="lblPerinatalApgarScore"></asp:Label>
        </div>
        <div id="divPerinatalDeliveryLocation" runat="server">
            <span class="bold">Location of Delivery:  </span>
            <asp:Label runat="server" ID="lblPerinatalDeliveryLocation"></asp:Label>
        </div>
        <div id="divPerinatalComplications" runat="server" class="contentDiv">
            <span class="bold">Complications: </span>
            <asp:Label ID="lblPerinatalComplications" runat="server"></asp:Label>
        </div>
        <br />
    </div>
    <div id="divPostnatalHistory" runat="server">
        <span class="sectionHeader">Postnatal History</span>
        <div id="divDevelopmentalHistory" runat="server">
            <span class="sectionHeader">Developmental History</span>
        </div>
        <div id="divPhysical" runat="server">
            <span class="bold">Physical</span>
        </div>
        <div id="divGrossMotor" runat="server">
            <span class="smallSpace">&nbsp;</span><span class="bold">Gross Motor: </span>
            <asp:Label ID="lblGrossMotor" runat="server"></asp:Label>
        </div>
        <div id="divFineMotor" runat="server">
            <span class="smallSpace">&nbsp;</span><span class="bold">Fine Motor: </span>
            <asp:Label ID="lblFineMotor" runat="server"></asp:Label>
        </div>
        <div id="divCognitive" runat="server">
            <span class="bold">Cognitive: </span>
            <asp:Label ID="lblCognitive" runat="server"></asp:Label>
        </div>
        <div id="divSocialEmotional" runat="server">
            <span class="bold">Social-Emotional: </span>
            <asp:Label ID="lblSocialEmotional" runat="server"></asp:Label>
        </div>
        <div id="divPlay" runat="server">
            <span class="bold">Play: </span>
            <asp:Label ID="lblPlay" runat="server"></asp:Label>
        </div>
        <div id="divSpeech" runat="server">
            <span class="bold">Speech: </span>
            <asp:Label ID="lblSpeech" runat="server"></asp:Label>
        </div>
        <div id="divLanguage" runat="server">
            <span class="bold">Language: </span>
            <asp:Label ID="lblLanguage" runat="server"></asp:Label>
        </div>
        <div id="divFeeding" runat="server">
            <span class="bold">Feeding: </span>
            <asp:Label ID="lblFeeding" runat="server"></asp:Label>
        </div>
        <div id="divSelfHelp" runat="server">
            <span class="bold">Self-help: </span>
            <asp:Label ID="lblSelfHelp" runat="server"></asp:Label>
        </div>
        <div id="divDevelomentalHistoryComments" runat="server">
            <span class="bold">Developmental History Comments</span><br />
            <asp:Label runat="server" ID="lblDevelomentalHistoryComments"></asp:Label>
        </div>
        <br />
    </div>
</div>

<table id="tblPresentIllness" runat="server" visible="false">
    <tr style="font-weight: bold;" id="trPresentIllness" runat="server">
        <td>Details of Present Illness</td>
    </tr>
    <tr id="trPresentIllnessDetails" runat="server">
        <td>
            <asp:Label ID="lblPresentIllnessDetails" runat="server"></asp:Label>
        </td>
    </tr>
</table>

<table width='100%'>
    <tr id="mdhTitle" runat="server">
        <td colspan="5">
            <h2>Past Medical History</h2>
        </td>
    </tr>
    <tr id="mdhTitleReDoc" runat="server">
        <td colspan="5" style="font-weight: bold;">Past Medical History</td>
    </tr>
    <asp:Repeater runat="server" ID="rptMedicalHistory" OnItemDataBound="rptMedicalHistory_OnItemDataBound">
        <HeaderTemplate>
            <tr>
                <td colspan="5">
                    <h3 style="text-decoration: underline;">ICD-9 Codes</h3>
                </td>
            </tr>
            <tr>
                <td>
                    <b>Code</b>&nbsp;&nbsp;
                </td>
                <td>
                    <b>Description</b>
                </td>
                <td width="10">&nbsp;
                </td>
                <td width="100">
                    <b>Onset Date</b>
                </td>
                <td width="10">&nbsp;
                </td>
                <td>
                    <b>Comment</b>
                </td>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <asp:Label runat="server" ID="lblICD9Code" />&nbsp;&nbsp;
                </td>
                <td>
                    <asp:Label runat="server" ID="lblICD9Diagnosis" />
                </td>
                <td>&nbsp;
                </td>
                <td style="vertical-align: top">

                    <asp:Label ID="lblOnsetDate" runat="server" />
                </td>
                <td>&nbsp;
                </td>
                <td width="20%">

                    <asp:Label ID="lblComments" runat="server" />
                </td>
                <tr>
                    <td>&nbsp;
                    </td>
                    <td style="vertical-align: top;">
                        <asp:Label ID="lblRelatedICD10Code" runat="server" />
                    </td>
                </tr>
            </tr>

        </ItemTemplate>
        <FooterTemplate>
            <tr>
                <td colspan="5">&nbsp;
                </td>
            </tr>
        </FooterTemplate>
    </asp:Repeater>
    <asp:Repeater ID="rptICD10MedicalHistory" runat="server" OnItemDataBound="rptICD10MedicalHistory_OnItemDataBound">
        <HeaderTemplate>
            <tr>
                <td colspan="5">
                    <h3 style="text-decoration: underline;">ICD-10 Codes</h3>
                </td>
            </tr>
            <tr>
                <td>
                    <b>Code</b>&nbsp;&nbsp;
                </td>
                <td>
                    <b>Description</b>
                </td>
                <td width="10">&nbsp;
                </td>
                <td width="100">
                    <b>Onset Date</b>
                </td>
                <td width="10">&nbsp;
                </td>
                <td>
                    <b>Comment</b>
                </td>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <asp:Label runat="server" ID="lblICD10Code" />&nbsp;&nbsp;
                </td>
                <td>
                    <asp:Label runat="server" ID="lblICD10Diagnosis" />
                </td>
                <td>&nbsp;
                </td>
                <td style="vertical-align: top">
                    <asp:Label ID="lblICD10OnsetDate" runat="server" />
                </td>
                <td>&nbsp;
                </td>
                <td width="20%">

                    <asp:Label ID="lblICD10Comments" runat="server" />
                </td>
                <tr>
                    <td>&nbsp;
                    </td>
                    <td style="vertical-align: top;">
                        <asp:Label ID="lblRelatedICD9Code" runat="server" />
                    </td>
                </tr>
            </tr>

        </ItemTemplate>
        <FooterTemplate>
            <tr>
                <td colspan="5">&nbsp;
                </td>
            </tr>
        </FooterTemplate>
    </asp:Repeater>
    <asp:Repeater ID="rptCustomMedicalHistory" runat="server" OnItemDataBound="rptCustomMedicalHistory_OnItemDataBound">
        <HeaderTemplate>
            <tr>
                <td>
                    <b>Description</b>
                </td>
                <td width="10">&nbsp;
                </td>
                <td width="100">
                    <b>Onset Date</b>
                </td>
                <td width="10">&nbsp;
                </td>
                <td>
                    <b>Comment</b>
                </td>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="padding-left: 20px;">
                    <asp:Label runat="server" ID="lblCustomDiagnosis" />
                </td>
                <td>&nbsp;
                </td>
                <td style="vertical-align: top">

                    <asp:Label ID="lblCustomOnsetDate" runat="server" />
                </td>
                <td>&nbsp;
                </td>
                <td width="20%">

                    <asp:Label ID="lblCustomComments" runat="server" />
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            <tr>
                <td colspan="5">&nbsp;
                </td>
            </tr>
        </FooterTemplate>
    </asp:Repeater>
    <tr id="trConditionsImpact" runat="server">
        <td colspan="5" style="padding-left: 20px;">Medical condition(s) reported do not impact treatment</td>
    </tr>
    <asp:Repeater ID="rptCustomConditions" runat="server" OnItemDataBound="rptCustomConditions_OnItemDataBound">
        <HeaderTemplate>
            <tr>
                <td>&nbsp;
                </td>
                <td width="10">&nbsp;
                </td>
                <td width="100">&nbsp;
                </td>
                <td width="10">&nbsp;
                </td>
                <td>&nbsp;
                </td>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="padding-left: 20px;">
                    <asp:Label runat="server" ID="lblCustomDiagnosis" />
                </td>
                <td>&nbsp;
                </td>
                <td style="vertical-align: top">

                    <asp:Label ID="lblCustomOnsetDate" runat="server" />
                </td>
                <td>&nbsp;
                </td>
                <td width="20%">

                    <asp:Label ID="lblCustomComments" runat="server" />
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            <tr>
                <td colspan="5">&nbsp;
                </td>
            </tr>
        </FooterTemplate>
    </asp:Repeater>
    <tr id="pngTitle" runat="server">
        <td colspan="5">
            <h2>Pertinent Negatives</h2>
        </td>
    </tr>
    <asp:Repeater runat="server" ID="rptPertinentNegatives" OnItemDataBound="rptPertinentNegatives_OnItemDataBound">
        <HeaderTemplate>
            <tr>
                <td colspan="5">
                    <h3 style="text-decoration: underline;">ICD-9 Codes</h3>
                </td>
            </tr>
            <tr>
                <td>
                    <b>Code</b>&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <b>Description</b>
                </td>
                <td>&nbsp;
                </td>
                <td>
                    <b>Comment</b>
                </td>
            </tr>
            <br />
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <asp:Label runat="server" ID="lblICD9PerNegCode" />&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <asp:Label ID="lblPerNegDiagnosis" runat="server" />
                </td>
                <td>&nbsp;
                </td>
                <td>
                    <asp:Label ID="lblPerNegComments" runat="server" />
                </td>
                <tr>
                    <td>&nbsp;
                    </td>
                    <td style="vertical-align: top;">
                        <asp:Label ID="lblPerNegRelatedICD10Code" runat="server" />
                    </td>
                </tr>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            <tr>
                <td colspan="5">&nbsp;
                </td>
            </tr>
        </FooterTemplate>
    </asp:Repeater>
    <asp:Repeater ID="rptICD10PertinentNegatives" runat="server" OnItemDataBound="rptICD10PertinentNegatives_OnItemDataBound">
        <HeaderTemplate>
            <tr>
                <td colspan="5">
                    <h3 style="text-decoration: underline;">ICD-10 Codes</h3>
                </td>
            </tr>
            <tr>
                <td>
                    <b>Code</b>&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <b>Description</b>
                </td>
                <td>&nbsp;
                </td>
                <td>
                    <b>Comment</b>
                </td>
            </tr>
            <br />
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <asp:Label runat="server" ID="lblICD10PerNegCode" />&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <asp:Label ID="lblICD10PerNegDiagnosis" runat="server" />
                </td>
                <td>&nbsp;
                </td>
                <td>
                    <asp:Label ID="lblICD10PerNegComments" runat="server" />
                </td>
                <tr>
                    <td>&nbsp;
                    </td>
                    <td style="vertical-align: top;">
                        <asp:Label ID="lblICD10PerNegRelatedICD9Code" runat="server" />
                    </td>
                </tr>
            </tr>
        </ItemTemplate>
    </asp:Repeater>
    <asp:Repeater ID="rptCustomPertinentNegatives" runat="server" OnItemDataBound="rptCustomPertinentNegatives_OnItemDataBound">
        <HeaderTemplate>
            <tr>
                <td colspan="3">
                    <b>Description</b>
                </td>
                <td>&nbsp;
                </td>
                <td>
                    <b>Comment</b>
                </td>
            </tr>
            <br />
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td colspan="3">
                    <asp:Label ID="lblCustomPerNegDiagnosis" runat="server" />
                </td>
                <td>&nbsp;
                </td>
                <td>
                    <asp:Label ID="lblCustomPerNegComments" runat="server" />
                </td>
            </tr>
        </ItemTemplate>
    </asp:Repeater>
</table>

<div id="divExpandedPastMedicalHistory" runat="server">
    <div id="divEnvironmentalExposure" runat="server">
        <asp:Label ID="lblEnvironmentalExposure" runat="server"></asp:Label>
    </div>
    <div id="divMentalHealthConcerns" runat="server">
        <asp:Label ID="lblMentalHealthConcerns" runat="server"></asp:Label>
    </div>
    <div id="divImmunizationStatus" runat="server">
        <asp:Label ID="lblImmunizationStatus" runat="server"></asp:Label>
    </div>
</div>

<table id="tblSurgeries" runat="server">
    <tr id="trNoneReported" runat="server">
        <td colspan="5" style="padding-left: 20px;">No Past Medical History reported</td>
    </tr>
    <tr id="tr5" runat="server">
        <td style="padding-left: 20px;">
            <asp:Label ID="lblmedicalSurgeries" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="tr6" runat="server">
        <td style="padding-left: 20px;">
            <asp:Label ID="lblorthopedicSurgeries" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trPastMedicalHistory" runat="server">
        <td style="font-weight: bold;">Past Medical History Details</td>
    </tr>
    <tr id="tr11" runat="server">
        <td colspan="2" style="padding-left: 20px;">
            <asp:Label ID="lblPastHistory" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trSurgeriesSpacer" runat="server">
        <td>&nbsp;
        </td>
    </tr>
</table>

<div id="divExpandedPediatricsHistory" runat="server" class="medicalHistory">
    <span class="sectionHeader">Expanded Pediatrics History</span>
    <div id="divSensoryHistory" runat="server">
        <span class="sectionHeader">Sensory History</span>
        <div id="divSensoryHistoryHearing" runat="server">
            <span class="bold">Hearing: </span>
            <asp:Label runat="server" ID="lblSensoryHistoryHearing"></asp:Label>
        </div>
        <div id="divSensoryHistoryVisual" runat="server">
            <span class="bold">Visual: </span>
            <asp:Label runat="server" ID="lblSensoryHistoryVisual"></asp:Label>
        </div>
        <div id="divSensoryIntegration" runat="server">
            <span class="sectionHeader">Sensory Integration Concerns Suggested/Identified</span>
            <div id="divSensoryIntegrationNoConcerns" runat="server">
                <asp:Label ID="lblSensoryIntegrationNoConcerns" runat="server"></asp:Label>
            </div>
            <div id="divSensoryIntegrationGrid" runat="server">
                <span class="bold">Sense</span>
                <div id="divTactile" runat="server">
                    <span class="bold">Tactile: </span>
                    <asp:Label ID="lblTactile" runat="server"></asp:Label>
                </div>
                <div id="divVestibular" runat="server">
                    <span class="bold">Vestibular: </span>
                    <asp:Label ID="lblVestibular" runat="server"></asp:Label>
                </div>
                <div id="divProprioceptive" runat="server">
                    <span class="bold">Proprioceptive: </span>
                    <asp:Label ID="lblProprioceptive" runat="server"></asp:Label>
                </div>
                <div id="divAuditory" runat="server">
                    <span class="bold">Auditory: </span>
                    <asp:Label ID="lblAuditory" runat="server"></asp:Label>
                </div>
                <div id="divVisual" runat="server">
                    <span class="bold">Visual: </span>
                    <asp:Label ID="lblVisual" runat="server"></asp:Label>
                </div>
                <div id="divOral" runat="server">
                    <span class="bold">Oral: </span>
                    <asp:Label ID="lblOral" runat="server"></asp:Label>
                </div>
                <div id="divOlfactory" runat="server">
                    <span class="bold">Olfactory: </span>
                    <asp:Label ID="lblOlfactory" runat="server"></asp:Label>
                </div>
                <div id="divGustatory" runat="server">
                    <span class="bold">Gustatory: </span>
                    <asp:Label ID="lblGustatory" runat="server"></asp:Label>
                </div>
            </div>
        </div>
		<div id="divSensoryHistoryComments" runat="server">
			<span class="bold">Sensory History Comments</span><br />
            <asp:Label runat="server" ID="lblSensoryHistoryComments"></asp:Label>
        </div>
        <br />
    </div>
    <div id="divAdjunctAlternativeTherapiesTreatments" runat="server">
        <span class="sectionHeader">Adjunct and Alternative Therapies/Treatments</span>
        <div id="divAdjunctAlternativeTherapies" runat="server">
            <span class="bold">Adjunct and Alternative Therapies or Treatments: </span>
            <asp:Label ID="lblAdjunctAlternativeTherapies" runat="server"></asp:Label>
        </div>
        <div id="divAdjunctAlternativeTherapyComments" runat="server">
            <span class="bold">Adjunct and Alternative Therapies/Treatments Comments</span><br />
            <asp:Label runat="server" ID="lblAdjunctAlternativeTherapyComments"></asp:Label>
        </div>
        <br />
    </div>
    <div id="divSocialHistory" runat="server">
        <span class="sectionHeader">Social History</span>
        <div id="divGuardian1" runat="server">
            <span class="bold">Guardian 1: </span>
            <asp:Label ID="lblGuardian1" runat="server"></asp:Label>
        </div>
        <div id="divGuardian2" runat="server">
            <span class="bold">Guardian 2: </span>
            <asp:Label ID="lblGuardian2" runat="server"></asp:Label>
        </div>
        <div id="divOthersLivingInHome" runat="server">
            <span class="bold">Others living in the home</span><br />
            <span id="spnOthersLivingInHome" runat="server"></span>
        </div>
        <div id="divMembersRestrictedFromContactWithChild" runat="server">
            <span class="bold">Family members/others restricted from contact with the child</span><br />
            <span id="spnMembersRestrictedFromContactWithChild" runat="server"></span>
        </div>
        <div id="divFamilyIssuesComments" runat="server">
            <span class="bold">Family issues and concerns relevant to treatment</span><br />
            <asp:Label runat="server" ID="lblFamilyIssuesComments"></asp:Label>
        </div>
        <div id="divActivitiesInterestsComments" runat="server">
            <span class="bold">Activities and interests</span><br />
            <asp:Label runat="server" ID="lblActivitiesInterestsComments"></asp:Label>
        </div>
        <br />
    </div>
    <div id="divParentalConcernsDiagnostic" runat="server">
        <span class="sectionHeader">Parental Concerns and Diagnostic Questions</span>
        <div id="divParentalConcerns" runat="server">
            <span class="bold">Patient/caregiver expressed concerns about development in the following areas: </span>
            <asp:Label ID="lblParentalConcerns" runat="server"></asp:Label>
        </div>
        <div id="divParentalConcernsComments" runat="server">
            <span class="bold">Parental Concerns and Diagnostic Questions Comments</span><br />
            <asp:Label runat="server" ID="lblParentalConcernsComments"></asp:Label>
        </div>
        <br />
    </div>
</div>

<div id="divChanges" runat="server">
    <div>
        Changes to the following:
        <asp:Label runat="server" ID="lblChanges"></asp:Label>
    </div>
    <div id="divChangeComments" runat="server">
        <span class="bold">Tests/Procedures, Falls and Pain since last
            <asp:Label ID="lblVisitLabel" runat="server"></asp:Label>
            Comments</span><br />
        <asp:Label runat="server" ID="lblChangeComments"></asp:Label>
    </div>
</div>
