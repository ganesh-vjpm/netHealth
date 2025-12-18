<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PlanDocumentViewer" CodeBehind="PlanDocumentViewer.ascx.cs" %>
<style type="text/css">
    .DocumentViewer table > tbody > tr > th {
        color: rgb(85,85,85);
        font-weight: bold;
        font-size: 15px !important;
        text-align: left;
        padding: 10px !important;
        border-bottom: 1px solid rgb(153,153,153);
        white-space: nowrap;
        margin:5px;
    }

    .DocumentViewer table > tbody > tr > td {
        padding-bottom: 10px;
    }

   .DocumentViewer table > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        padding-left: 10px;
        padding-right: 10px;
        max-width: 200px;
   }

   .DocumentViewerSubtable > tbody > tr > td:nth-child(n+2) {
        font-weight:normal;
        padding-right:10px;
    }
     .normal-element {
        font-weight: normal !important;
    }
     table {
         width:100%;
         max-width:100%;
     }
</style>
<div class="DocumentViewer">
    <table style="width: 100%">
        <!-- Discharge Planning -->
        <tr id="hdrRecommendedDischargeDestination" runat="server">
            <th colspan="2">Discharge Planning</th>
        </tr>
        <tr id="trRecommendedDischargeHdr" runat="server">
            <td>Recommended Discharge Destination:</td>
            <td><asp:Label runat="server" ID="lblRecommendedDischargeDestination"></asp:Label></td>
        </tr>
        <tr id="trDischargeEquipmentNeedsInpatient" runat="server">
            <td>Discharge Equipment Needs:</td>
            <td><asp:Label runat="server" ID="lblDischargeEquipmentNeedsInpatient"></asp:Label></td>
        </tr>
        <tr id="trDischargeRecommendationsInpatientComments" runat="server">
            <td>Discharge Recommendations Comments:</td>
            <td><asp:Label runat="server" ID="lblDischargeRecommendationsInpatientComments"></asp:Label></td>
        </tr>

        <!-- Planned Interventions -->
        <tr id="hdrTreatmentPlan" runat="server">
            <th colspan="2">Planned Interventions</th>
        </tr>
        <tr id="trPlannedInterventions" runat="server">
            <td colspan="2">
                <table class="DocumentViewerSubtable">
                    <tr>
                        <th style="width: 70%" id="tdInterventionHeader" runat="server">Intervention
                        </th>
                        <th style="width: 30%" id="tdMedicalNecessityHeader" runat="server">Medical Necessity
                        </th>
                    </tr>
                    <asp:Repeater runat="server" ID="rptInterventions" OnItemDataBound="rptInterventions_OnItemDataBound">
                        <ItemTemplate>
                            <tr>
                                <td class="normal-element">
                                    <asp:Label runat="server" ID="lblInterventionText"></asp:Label>
                                </td>
                                <td id="tdMedicalNecessity" runat="server">
                                    <asp:Label runat="server" ID="lblMedicalNecessity"></asp:Label>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </table>
            </td>
        </tr>
        <tr id="trTreatmentActions" runat="server">
            <td>General Treatment Focus/Plan Actions:</td>
            <td><asp:Label ID="lblTreatmentActions" runat="server"></asp:Label></td>
        </tr>
        <tr id="trNeuroTreatmentFocusInpatient" runat="server">
            <td>Neuro Treatment Focus/Plan Actions:</td>
            <td><asp:Label ID="lblNeuroTreatmentFocusInpatient" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSwallowingTreatmentFocusInpatient" runat="server">
            <td>Swallowing Treatment Focus/Plan Actions:</td>
            <td><asp:Label ID="lblSwallowingTreatmentFocusInpatient" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSpeechCognitiveTreatmentFocusInpatient" runat="server">
            <td>Speech/Language/Cognitive Treatment Focus/Plan Actions:</td>
            <td><asp:Label ID="lblSpeechCognitiveTreatmentFocusInpatient" runat="server"></asp:Label></td>
        </tr>
        <tr id="trVoiceTreatmentFocusInpatient" runat="server">
            <td>Voice Treatment Focus/Plan Actions:</td>
            <td><asp:Label ID="lblVoiceTreatmentFocusInpatient" runat="server"></asp:Label></td>
        </tr>
    </table>
    <table id="tblPlanActions" style="width: 100%" runat="server">
        <!-- Plan Actions -->
        <tr id="trPlanActionsHdr" runat="server">
            <th colspan="2">Plan Actions</th>
        </tr>
        <tr id="trIndirectInterventions" runat="server">
            <td>Indirect Interventions:</td>
            <td><asp:Label runat="server" ID="lblIndirectInterventionsText"></asp:Label></td>
        </tr>
        <tr id="trCognitiveTreatmentFocus" runat="server">
            <td>Cognitive Treatment Focus:</td>
            <td><asp:Label runat="server" ID="lblCognitiveTreatmentFocusText"></asp:Label></td>
        </tr>
        <tr id="trAdultLanguageTreatmentFocus" runat="server">
            <td>Adult Language Treatment Focus:</td>
            <td><asp:Label runat="server" ID="lblAdultLanguageTreatmentFocusText"></asp:Label></td>
        </tr>
        <tr id="trAdultSpeechTreatmentFocus" runat="server">
            <td>Adult Speech Treatment Focus:</td>
            <td><asp:Label runat="server" ID="lblAdultSpeechTreatmentFocusText"></asp:Label></td>
        </tr>
        <tr id="trChildLanguageTreatmentFocus" runat="server">
            <td>Child Language Treatment Focus:</td>
            <td><asp:Label runat="server" ID="lblChildLanguageTreatmentFocusText"></asp:Label></td>
        </tr>
        <tr id="trPediatricSpeechTreatmentFocus" runat="server">
            <td>Pediatric Speech Treatment Focus:</td>
            <td><asp:Label runat="server" ID="lblPediatricSpeechTreatmentFocusText"></asp:Label></td>
        </tr>
        <tr id="trFluencyTreatmentFocus" runat="server">
            <td>Fluency Treatment Focus:</td>
            <td><asp:Label runat="server" ID="lblFluencyTreatmentFocusText"></asp:Label></td>
        </tr>
        <tr id="trVoiceTreatmentFocus" runat="server">
            <td>Voice Treatment Focus:</td>
            <td><asp:Label runat="server" ID="lblVoiceTreatmentFocusText"></asp:Label></td>
        </tr>
        <tr id="trTransitioningTreatmentFocus" runat="server">
            <td>Transitioning Treatment Focus:</td>
            <td><asp:Label runat="server" ID="lblTransitioningTreatmentFocusText"></asp:Label></td>
        </tr>
        <tr id="trSwallowingTreatmentFocus" runat="server">
            <td>Swallowing Treatment Focus:</td>
            <td><asp:Label runat="server" ID="lblSwallowingTreatmentFocusText"></asp:Label></td>
        </tr>
    </table>
    <table style="width: 100%">

        <!-- Skilled Services -->
        <tr id="trSkilledServicesHdr" runat="server">
            <th colspan="2">Skilled Services</th>
        </tr>
        <tr id="trCognitiveDirect" runat="server">
            <td>Cognitive Direct:</td>
            <td><asp:Label runat="server" ID="lblCognitiveDirectText"></asp:Label></td>
        </tr>
        <tr id="trCognitiveIndirect" runat="server">
            <td>Cognitive Indirect:</td>
            <td><asp:Label runat="server" ID="lblCognitiveIndirectText"></asp:Label></td>
        </tr>
        <tr id="trLanguageDirect" runat="server">
            <td>Language Direct:</td>
            <td><asp:Label runat="server" ID="lblLanguageDirectText"></asp:Label></td>
        </tr>
        <tr id="trLanguageIndirect" runat="server">
            <td>Language Indirect:</td>
            <td><asp:Label runat="server" ID="lblLanguageIndirectText"></asp:Label></td>
        </tr>
        <tr id="trSpeechDirect" runat="server">
            <td>Speech Direct:</td>
            <td><asp:Label runat="server" ID="lblSpeechDirectText"></asp:Label></td>
        </tr>
        <tr id="trSpeechIndirect" runat="server">
            <td>Speech Indirect:</td>
            <td><asp:Label runat="server" ID="lblSpeechIndirectText"></asp:Label></td>
        </tr>
        <tr id="trSwallowingDirect" runat="server">
            <td>Swallowing Direct:</td>
            <td><asp:Label runat="server" ID="lblSwallowingDirectText"></asp:Label></td>
        </tr>
        <tr id="trSwallowingIndirect" runat="server">
            <td>Swallowing Indirect:</td>
            <td><asp:Label runat="server" ID="lblSwallowingIndirectText"></asp:Label></td>
        </tr>
        <tr id="trVoiceDirect" runat="server">
            <td>Voice Direct:</td>
            <td><asp:Label runat="server" ID="lblVoiceDirectText"></asp:Label></td>
        </tr>
        <tr id="trVoiceIndirect" runat="server">
            <td>Voice Indirect:</td>
            <td><asp:Label runat="server" ID="lblVoiceIndirectText"></asp:Label></td>
        </tr>
        <tr id="trSkilledServicesComments" runat="server">
            <td>Skilled Services Comments:</td>
            <td><asp:Label runat="server" ID="lblSkilledServicesComments"></asp:Label></td>
        </tr>

        <!-- Treatment -->
        <tr id="trTreatmentPlan" runat="server">
            <th id="thTreatment" colspan="2">Treatment</th>
        </tr>
        <tr id="trTreatment" runat="server">
            <td colspan="2">
                <table class="DocumentViewerSubtable">
                    <tr id="trfrequency" runat="server">
                        <td id="tdFrequencyLabel" runat="server">Frequency:
                        </td>
                        <td id="tdFrequency" runat="server">
                            <asp:Label runat="server" ID="lblFrequency"></asp:Label>
                        </td>

                    </tr>
                    <tr id="trFrequencyNotes" runat="server">
                        <td>Frequency Notes:</td>
                        <td>
                            <asp:Label runat="server" ID="lblFrequencyNotes"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trDuration" runat="server">
                        <td id="tdDurationLabel" runat="server">Duration:</td>
                        <td id="tdDuration" runat="server">
                            <asp:Label runat="server" ID="lblDuration"></asp:Label>
                            <asp:Label runat="server" ID="lblDurationUnits"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trNumberVisits" runat="server">
                        <td>Number of Visits:
                        </td>
                        <td id="tdNumberOfVisits" runat="server">
                            <asp:Label runat="server" ID="lblNumberOfVisits"></asp:Label>
                        </td>

                    </tr>
                </table>
            </td>
        </tr>

        <!-- Certification -->
        <tr id="trCertificationheader" runat="server">
            <th colspan="2">Certification</th>
        </tr>
        <tr id="trCertification" runat="server">            
            <td><span>From:</span><asp:Label runat="server" ID="lblCertificationFrom"></asp:Label></td>            
            <td><span>To:</span><asp:Label runat="server" ID="lblCertificationTo"></asp:Label>
            </td>
        </tr>

        <!-- Speech/Language/Cognitive Recommendations -->
        <tr id="trSlcRecommendationsHdr" runat="server">
            <th id="thSlcRecommendations" colspan="2">Speech/Language/Cognitive Recommendations</th>
        </tr>
        <tr id="trIntelligibilityStrategies" runat="server">
            <td>Most Effective Intelligibility Strategies:</td>
            <td><asp:Label runat="server" ID="lblIntelligibilityStrategiesText"></asp:Label>
            </td>
        </tr>
        <tr id="trExpressiveModalities" runat="server">
            <td>Most Effective Expressive Modalities:</td>
            <td><asp:Label runat="server" ID="lblExpressiveModalitiesText"></asp:Label></td>
        </tr>
        <tr id="trReceptiveCommunicationStrategies" runat="server">
            <td>Most Effective Receptive Communication Strategies:</td>
            <td><asp:Label runat="server" ID="lblReceptiveCommunicationStrategiesText"></asp:Label></td>
        </tr>
         <tr id="trMostEfffectiveOutpatient" runat="server">
            <td>Most Effective Cognitive Strategies:</td>
            <td><asp:Label runat="server" ID="lblMostEfffectiveOutpatient"></asp:Label></td>
        </tr>
        <tr id="trCommunicationPrecautions" runat="server">
            <td>Communication Precautions:</td>
            <td><asp:Label runat="server" ID="lblCommunicationPrecautionsText"></asp:Label></td>
        </tr>
        <tr id="trCommunicationStrategiesPrecautionsComments" runat="server">
            <td>Communication Strategies and Precautions Comments</td>
            <td><asp:Label runat="server" ID="lblCommunicationStrategiesPrecautionsComments"></asp:Label></td>
        </tr>

        <!-- Cognitive Precautions -->
        <tr id="trPrecautionshdr" runat="server">
            <th id="thPrecautions" colspan="2">Cognitive Precautions</th>
        </tr>
        <tr id="trPrecautions" runat="server">
            <td>Cognitive Precautions:</td>
            <td><asp:Label runat="server" ID="lblPrecautionText"></asp:Label></td>
        </tr>
        <tr id="trCognitivePrecautions" runat="server">
            <td>Cognitive Strategies and Precautions:</td>
            <td><asp:Label runat="server" ID="lblCognitivePrecautions"></asp:Label></td>
        </tr>
         <tr id="trMostEffective" runat="server">
            <td>Most Effective Cognitive Strategies:</td>
            <td><asp:Label runat="server" ID="lblMostEffective"></asp:Label></td>
        </tr>
        <tr id="trPrecautionsComments" runat="server">
            <td>Cognitive Precaution Comments:</td>
            <td><asp:Label runat="server" ID="lblPrecautionComments"></asp:Label></td>
        </tr>
        <tr id="trCognitivePrecautionsComments" runat="server">
            <td>Cognitive Strategies and Precautions Comments:</td>
            <td><asp:Label runat="server" ID="lblCognitivePrecautionsComments"></asp:Label></td>
        </tr>

        <!-- Swallowing Recommendations -->
        <tr id="trSwallowingRecommendationsHdr" runat="server">
            <th id="thSwallowingRecommendations" colspan="2">Swallowing Recommendations</th>
        </tr>
        <tr id="trMethodIntake" runat="server">
            <td>Method of Intake:</td>
            <td><asp:Label runat="server" ID="lblMethodIntake"></asp:Label></td>
        </tr>
        <%-- Depreciated fields- diet texture section --%>
        <tr id="trDietTextureHdrOld" runat="server">
            <td colspan="2">Diet Texture</td>
        </tr>
        <tr id="trNpo" runat="server">
            <td>NPO with alternative nutrition method:</td>
            <td><asp:Label runat="server" ID="lblAllow"></asp:Label></td>
        </tr>

        <!-- Alternative nutrition method with pleasure feedings -->
        <tr id="trAlternativeHdr" runat="server">
            <th colspan="2">Alternative nutrition method with pleasure feedings:</th>
        </tr>
        <tr id="trSolids" runat="server">
            <td style="padding-left: 20px">
                <asp:Label runat="server" ID="lblSolidsType"></asp:Label>
                <span id="spnSolidsCrushMeds" runat="server">- Crush medications</span>
            </td>
        </tr>
        <tr id="trLiquids" runat="server">
            <td style="padding-left: 20px">
                <asp:Label runat="server" ID="lblLiquidsType"></asp:Label>
                <span id="spnLiquidsFreeWater" runat="server">- Free water protocol</span>
            </td>
        </tr>
        <tr id="trDietTextureComments" runat="server">
            <td>Diet Texture Comments:</td>
            <td><asp:Label runat="server" ID="lblDietTextureComments"></asp:Label></td>
        </tr>

        <%-- End Depreciated fields- diet texture section --%>
        <tr id="trDietTexture" runat="server">
            <td>Diet Texture:</td>
            <td><asp:Label runat="server" ID="lblDietTexture"></asp:Label></td>
        </tr>

        <tr id="trLiquidConsistency" runat="server">
            <td>Liquid Consistency:</td>
            <td><asp:Label runat="server" ID="lblLiquidConsistency"></asp:Label></td>
        </tr>
        <tr id="trPositioning" runat="server">
            <td>Positioning:</td>
            <td><asp:Label runat="server" ID="lblPositioningText"></asp:Label></td>
        </tr>
        <tr id="trMedPrecautions" runat="server">
            <td>Med Precautions:</td>
            <td><asp:Label runat="server" ID="lblMedPrecautions"></asp:Label></td>
        </tr>
        <tr id="trOralCare" runat="server">
            <td>Oral Care:</td>
            <td><asp:Label runat="server" ID="lblOralCare"></asp:Label></td>
        </tr>
        <tr id="trCompensatoryTechniques" runat="server">
            <td>Compensatory Techniques:</td>
            <td><asp:Label runat="server" ID="lblCompensatoryTechniquesText"></asp:Label></td>
        </tr>
        <tr id="trOtherPrecautions" runat="server">
            <td>Other Precautions:</td>
            <td><asp:Label runat="server" ID="lblOtherPrecautionsText"></asp:Label></td>
        </tr>
         <tr id="trDyshagiaExercises" runat="server">
            <td>Dysphagia Exercises:</td>
            <td><asp:Label runat="server" ID="lblDyshagiaExercises"></asp:Label></td>
        </tr>
        <tr id="trSwallowingRecommedationsComments" runat="server">
            <td>Swallowing Recommendations and Precautions Comments:</td>
            <td><asp:Label runat="server" ID="lblSwallowingRecommedationsComments"></asp:Label></td>
        </tr>

        <%-- Depreciated fields- Supervision section --%>
        <tr id="trSupervisionHdr" runat="server">
            <th colspan="2">Supervision</th>
        </tr>
        <tr id="trSupervision" runat="server">
            <td>Supervision:</td>
            <td><asp:Label runat="server" ID="lblSupervision"></asp:Label></td>
        </tr>
        <tr id="trSupervisionComments" runat="server">
            <td>Supervision Comments:</td>
            <td><asp:Label runat="server" ID="lblSupervisionComments"></asp:Label></td>
        </tr>
        <tr id="trPresentation" runat="server">
            <td>Presentation</td>
            <td><asp:Label runat="server" ID="lblPresentationText"></asp:Label></td>
        </tr>
        <%--End Depreciated fields- Supervission section --%>
        <!-- Passy Muir Recommendations -->
        <tr id="trPassyMuirRecommendations" runat="server">
            <th id="thPassyMuir" colspan="2">Passy Muir Recommendations</th>
        </tr>
        <tr id="trPassyMuirEvaluation" runat="server">
            <td>
                <asp:Label ID="lblhdrPassyMuir" runat="server">Passy Muir Recommendations:</asp:Label>
            </td>
            <td><asp:Label runat="server" ID="lblPassyMuirEvaluationText"></asp:Label></td>
        </tr>
        <tr id="trPmvManagement" runat="server">
            <td> 
                <asp:label ID="lblhdrPmvManagment" runat="server">PMV Management:</asp:label>
            </td>
            <td><asp:Label runat="server" ID="lblPmvManagement"></asp:Label></td>
        </tr>
         <tr id="trSpeakingValveComments" runat="server">
            <td>Speaking Valve Recommendations and Management Comments:</td>
            <td><asp:Label runat="server" ID="lblSpeakingValveComments"></asp:Label></td>
        </tr>

        <!-- Referral -->
        <tr id="trReferralHdr" runat="server">
            <th colspan="2">Referral</th>
        </tr>
        <tr id="trReferredTo" runat="server">
            <td>Referred To:</td>
            <td><asp:Label runat="server" ID="lblReferredToText"></asp:Label></td>
        </tr>
        <tr id="trRecommendedProcedures" runat="server">
            <td>Recommended Procedures</td>
            <td><asp:Label runat="server" ID="lblRecommendedProceduresText"></asp:Label></td>
        </tr>

        <tr id="trRecommendedAssessments" runat="server">
            <td>Recommended Assessments:</td>
            <td><asp:Label runat="server" ID="lblRecommendedAssessmentsText"></asp:Label></td>
        </tr>
        <tr id="trReferralComments" runat="server">
            <td>Referral Comments:</td>
            <td><asp:Label runat="server" ID="lblReferralComments"></asp:Label></td>
        </tr>
    </table>

    <!-- Other Clinical Recommendations -->
    <table id="tblOtherClinicalRecommendations" style="width: 100%" runat="server">
        <tr id="trOtherClinicalRecommendationsHdr" runat="server">
            <th colspan="2">Other Clinical Recommendations</th>
        </tr>
        <tr id="trRecommendedAssessmentsInpatient" runat="server">
            <td>Recommended Assessments:</td>
            <td><asp:Label runat="server" ID="lblRecommendedAssessmentsInpatientText"></asp:Label></td>
        </tr>
        <tr id="trOtherClinicalRecommendations" runat="server">
            <td>Other Clinical Recommendations:</td>
            <td><asp:Label runat="server" ID="lblOtherClinicalRecommendations"></asp:Label></td>
        </tr>
    </table>

    <table id="tblPtOtPrecautions" runat="server">
        <!-- PT/OT acute Precautions -->
        <tr id="trPtOtPrecautions" runat="server">
            <th colspan="2">Precautions</th>
        </tr>
        <tr id="trPhysicalPrecautions" runat="server">
            <td>Physical Precautions:</td>
            <td><asp:Label runat="server" ID="lblPhysicalPrecautions"></asp:Label></td>
        </tr>
        <tr id="trBehavioralPrecautions" runat="server">
            <td>Behavioral Precautions:</td>
            <td><asp:Label runat="server" ID="lblBehavioralPrecautions"></asp:Label></td>
        </tr>
        <tr id="trPhysicalPrecautionsComments" runat="server">
            <td>Precautions Comments:</td>
            <td><asp:Label runat="server" ID="lblPhysicalPrecautionsComments"></asp:Label></td>
        </tr>
    </table>

    <table style="width: 100%">
        <!-- Equipment Needs -->
        <tr id="trEquipmentHdr" runat="server">
            <th id="thEquipmentNeeds" colspan="2">Equipment Needs</th>
        </tr>
        <tr id="trEquipment" runat="server">
            <td>Equipment:</td>
            <td><asp:Label runat="server" ID="lblEquipmentText"></asp:Label></td>
        </tr>
    </table>

    <table id="tblOtherRecommendations" runat="server">
        <!-- Other Recommendations -->
        <tr id="trOtherRecommendationsHdr" runat="server">
            <th colspan="2">Other Recommendations</th>
        </tr>
        <tr id="trOtherRecommendations" runat="server">
            <td>Other Recommendations:</td>
            <td><asp:Label runat="server" ID="lblOtherRecommendation"></asp:Label></td>
        </tr>
        <tr id="trPlanForNextVisit" runat="server">
            <td>Plan for Next Visit:</td>
            <td><asp:Label runat="server" ID="lblPlanForNextVisit"></asp:Label></td>
        </tr>
        <tr id="trDischargePlans" runat="server">
            <td>Discharge Plans:</td>
            <td><asp:Label runat="server" ID="lblDischargePlanText"></asp:Label></td>
        </tr>
        <tr id="trDischargeInstructions" runat="server">
            <td>Discharge Instructions:</td>
            <td><asp:Label runat="server" ID="lblDischargeInstructions"></asp:Label></td>
        </tr>
        <tr id="trDischargePlanComments" runat="server">
            <td>Discharge Plan Comments:</td>
            <td><asp:Label runat="server" ID="lblDischargePlanComments"></asp:Label></td>
        </tr>
    </table>

    <table id="tblTreatmentEquipmentNeeds" runat="server">
        <!-- PT/OT acute Treatment Equipment needs-->
        <tr id="trTreatmentEquipmentNeeds" runat="server">
            <th colspan="2">Treatment Equipment Needs</th>
        </tr>
        <tr id="trStandardEquipment" runat="server">
            <td>Standard Equipment:</td>
            <td><asp:Label ID="lblStandardEquipment" runat="server"></asp:Label></td>
        </tr>
        <tr id="trBariatricEquipment" runat="server">
            <td>Bariatric Equipment:</td>
            <td><asp:Label ID="lblBariatricEquipment" runat="server"></asp:Label></td>
        </tr>
        <tr id="trTreatmentEquipment" runat="server">
            <td>Treatment Equipment:</td>
            <td><asp:Label runat="server" ID="lblTreatmentEquipment"></asp:Label></td>
        </tr>
    </table>
    <table id="tblPatientReturnedTo" runat="server" style="padding-top: 10px">
        <tr id="trPatientReturnedTo" runat="server">
            <td>Patient returned To:</td>
            <td><asp:Label ID="lblPatientReturnedTo" runat="server"></asp:Label></td>
        </tr>
        <tr id="trPatientLeftWith" runat="server">
            <td>Patient left with:</td>
            <td><asp:Label ID="lblPatientLeftWith" runat="server"></asp:Label></td>
        </tr>
        <tr id="trNeedsWithinReach" runat="server">
            <td>Needs Within Reach:</td>
            <td><asp:Label ID="lblNeedsWithinReach" runat="server"></asp:Label></td>
        </tr>
        <tr id="trNursingInformedStatus" runat="server">
            <td>Nursing Informed of Status:</td>
            <td><asp:Label ID="lblNursingInformedStatus" runat="server"></asp:Label></td>
        </tr>
    </table>
</div>
