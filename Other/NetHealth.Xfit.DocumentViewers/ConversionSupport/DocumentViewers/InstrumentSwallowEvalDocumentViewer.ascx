<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="InstrumentSwallowEvalDocumentViewer.ascx.cs" Inherits="WebApplication.DocumentViewers.InstrumentSwallowEvalDocumentViewer" %>
<style type="text/css">
    .InstrumentSwallowEval table > tbody > tr > th {
        color: rgb(85,85,85);
        font-weight: bold;
        font-size: 15px !important;
        text-align: left;
        padding: 10px !important;
        border-bottom: 1px solid rgb(153,153,153);
        white-space: nowrap;
        margin:5px;
    }

    .InstrumentSwallowEval table > tbody > tr > td {
        padding-bottom: 10px;
    }

   .InstrumentSwallowEval table > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        padding-left: 10px;
        padding-right: 10px;
        max-width: 200px;
   }

   .subtable > tbody > tr > td:nth-child(n+2) {
        font-weight:normal;
        padding-right:10px;
    }
   .InstrumentSwallowEval {
       max-width: 680px;
   }
   .subtable.white-space > tbody > tr > th{
       white-space: pre-wrap;
   }
</style>
<div class="InstrumentSwallowEval">
    <table style="width: 100%">
         <tr id="trEvaluationTypeHeader" runat="server">
            <th colspan="2">Evaluation Type </th>
        </tr>
        <tr id="trEvaluationType" runat="server">
            <td>Evaluation Type</td>
            <td><asp:Label ID="lblEvaluationType" runat="server"></asp:Label></td>
        </tr>
        <tr id="trModifiedBariumSwallowSection" runat="server" visible="false">
            <td colspan="2">Modified Barium Swallow Study
                <br />
                <table class="subtable"style="padding-left: 10px;">
                    <tr id="trViews" runat="server">
                        <td>Views: </td>
                        <td><asp:Label id="lblViews" runat="server"></asp:Label> </td>
                    </tr>
                    <tr id="trBariumPosition" runat="server">
                        <td>Position:</td>
                        <td><asp:Label id="lblBariumPosition" runat="server"></asp:Label> </td>
                    </tr>
                 </table>
            </td>
        </tr>
          <tr id="trFlexibleEndoscopeSection" runat="server" visible="false">
            <td colspan="2">Flexible Endoscopic Evaluation of Swallowing
                  <br />
                <table class="subtable"style="padding-left: 10px;">
                    <tr id="trScopeNum" runat="server">
                        <td>Scope #: </td>
                        <td><asp:Label id="lblScopeNum" runat="server"></asp:Label> </td>
                    </tr>
                    <tr id="trEntry" runat="server">
                        <td>Entry:</td>
                        <td><asp:Label id="lblEntry" runat="server"></asp:Label> </td>
                    </tr>
                 </table>
            </td>
        </tr>
        
        <tr id="trComplexPatientCareNeedsHeader" runat="server">
            <th colspan="2">Complex Patient Care Needs </th>
        </tr>
        <tr id="trPresent" runat="server">
            <td>Present</td>
            <td>
                <asp:Label ID="lblPresent" runat="server"></asp:Label></td>
        </tr>
        <tr id="trVentSettings" runat="server">
            <td style="padding-left: 10px;" colspan="2">Vent Settings</td>
        </tr>
        <tr>
            <td colspan="2">
                <table class="subtable" style="padding-left: 15px;">
                    <tr id="trTidalVolume" runat="server">
                        <td>Tidal Volume</td>
                        <td class="normal-element">
                            <asp:Label ID="lblTidalVolume" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trFiO2" runat="server">
                        <td>FiO2</td>
                        <td class="normal-element">
                            <asp:Label ID="lblFiO2" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trPeep" runat="server">
                        <td>PEEP</td>
                        <td class="normal-element">
                            <asp:Label ID="lblPeep" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trRr" runat="server">
                        <td>RR</td>
                        <td class="normal-element">
                            <asp:Label ID="lblRr" runat="server"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trVapothermSettings" runat="server">
            <td>Vapotherm Settings</td>
            <td>
                <asp:Label ID="lblVapothermSettings" runat="server"></asp:Label></td>
        </tr>
        <tr id="trNumberOfChestTubes" runat="server">
            <td>Number of Chest Tubes</td>
            <td>
                <asp:Label ID="lblNumberOfChestTubes" runat="server"></asp:Label></td>
        </tr>
        <tr id="trDrainsLocation" runat="server">
            <td>Drains Location</td>
            <td>
                <asp:Label ID="lblDrainsLocation" runat="server"></asp:Label></td>
        </tr>
        <tr id="trWoundVacLocation" runat="server">
            <td>Wound Vac Location</td>
            <td>
                <asp:Label ID="lblWoundVacLocation" runat="server"></asp:Label></td>
        </tr>
        <tr id="trNutrition" runat="server">
            <td>Nutrition</td>
            <td>
                <asp:Label ID="lblNutrition" runat="server"></asp:Label></td>
        </tr>
        <tr id="trComplexPatientCareComments" runat="server">
            <td>Complex Patient Care Needs Comments</td>
            <td>
                <asp:Label ID="lblComplexPatientCareComments" runat="server"></asp:Label></td>
        </tr>
          <%--   Vitals/Pain--%>
        <tr id="trVitalPainHeader" runat="server">
            <th colspan="3">Vitals/Pain</th>
        </tr>
        <tr>
            <td colspan="3">
                <table>
                    <tr id="trPreTreatmentHeader" runat="server">
                        <th colspan="3">Pre-Treatment</th>
                        <th colspan="3">During Treatment</th>
                        <th colspan="3">Post-Treatment</th>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <table class="subtable">
                                 <tr id="trPreTreatmentPosition" runat="server">
                                    <td>Position</td>
                                    <td >
                                        <asp:Label ID="lblPreTreatmentPosition" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentBPPosition" runat="server">
                                    <td>BP</td>
                                    <td >
                                        <asp:Label ID="lblPreTreatmentBPPosition" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentHr" runat="server">
                                    <td>HR</td>
                                    <td >
                                        <asp:Label ID="lblPreTreatmentHr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentRr" runat="server">
                                    <td>RR</td>
                                    <td >
                                        <asp:Label ID="lblPreTreatmentRr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentO2Sat" runat="server">
                                    <td>O2 Sat</td>
                                    <td >
                                        <asp:Label ID="lblPreTreatmentO2Sat" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentSupplementalO2" runat="server">
                                    <td>Supplemental O2</td>
                                    <td >
                                        <asp:Label ID="lblPreTreatmentSupplementalO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentLitersO2" runat="server">
                                    <td>Liters O2</td>
                                    <td >
                                        <asp:Label ID="lblPreTreatmentLitersO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentPain" runat="server">
                                    <td>Pain</td>
                                    <td >
                                        <asp:Label ID="lblPreTreatmentPain" runat="server"></asp:Label>
                                    </td>
                                </tr>

                            </table>
                        </td>
                         <td colspan="3">
                            <table class="subtable">
                                
                                <tr id="trDuringTreatmentPosition" runat="server">
                                    <td>Position</td>
                                    <td>
                                        <asp:Label ID="lblDuringTreatmentPosition" runat="server"></asp:Label>
                                    </td>
                                </tr>

                                <tr id="trDuringTreatmentBPPosition" runat="server">
                                    <td>BP</td>
                                    <td>
                                        <asp:Label ID="lblDuringTreatmentBPPosition" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDuringTreatmentHr" runat="server">
                                    <td>HR</td>
                                    <td>
                                        <asp:Label ID="lblDuringTreatmentHr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDuringTreatmentRr" runat="server">
                                    <td>RR</td>
                                    <td>
                                        <asp:Label ID="lblDuringTreatmentRr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDuringTreatmentO2Sat" runat="server">
                                    <td>O2 Sat</td>
                                    <td >
                                        <asp:Label ID="lblDuringTreatmentO2Sat" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDuringTreatmentSupplementalO2" runat="server">
                                    <td>Supplemental O2</td>
                                    <td>
                                        <asp:Label ID="lblDuringTreatmentSupplementalO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDuringTreatmentLitersO2" runat="server">
                                    <td>Liters O2</td>
                                    <td>
                                        <asp:Label ID="lblDuringTreatmentLitersO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDuringTreatmentPain" runat="server">
                                    <td>Pain</td>
                                    <td>
                                        <asp:Label ID="lblDuringTreatmentPain" runat="server"></asp:Label>
                                    </td>
                                </tr>

                            </table>
                        </td>

                        <td colspan="3">
                            <table class="subtable">
                                  <tr id="trPostTreatmentPosition" runat="server">
                                    <td>Position</td>
                                    <td >
                                        <asp:Label ID="lblPostTreatmentPosition" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostTreatmentBPPosition" runat="server">
                                    <td>BP</td>
                                    <td >
                                        <asp:Label ID="lblPostTreatmentBPPosition" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostTreatmentHr" runat="server">
                                    <td>HR</td>
                                    <td >
                                        <asp:Label ID="lblPostTreatmentHr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostTreatmentRr" runat="server">
                                    <td>RR</td>
                                    <td>
                                        <asp:Label ID="lblPostTreatmentRr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostTreatmentO2Sat" runat="server">
                                    <td>O2 Sat</td>
                                    <td >
                                        <asp:Label ID="lblPostTreatmentO2Sat" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostTreatmentSupplementalO2" runat="server">
                                    <td>Supplemental O2</td>
                                    <td >
                                        <asp:Label ID="lblPostTreatmentSupplementalO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostTreatmentLitersO2" runat="server">
                                    <td>Liters O2</td>
                                    <td >
                                        <asp:Label ID="lblPostTreatmentLitersO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostTreatmentPain" runat="server">
                                    <td>Pain</td>
                                    <td>
                                        <asp:Label ID="lblPostTreatmentPain" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                </table>
            </td>
        </tr>
      
        <tr id="trVitalsPainComments" runat="server">
            <td>Vitals Pain Comments</td>
            <td>
                <asp:Label ID="lblVitalsPainComments" runat="server"></asp:Label></td>
        </tr>
        <%--   Mental Status--%>
        <tr id="trFunctionalCognitionAndCommunication" runat="server">
            <th colspan="2">Mental Status And Communication</th>
        </tr>
        <tr id="trCCWFL" runat="server">
            <td>Cognition and communication are WFL</td>
            <td><asp:Label ID="lblCCWFL" runat="server"></asp:Label></td>
        </tr>

        <tr id="trMentalStatus" runat="server">
            <td>Mental Status</td>
            <td>
                <asp:Label ID="lblMentalStatus" runat="server"></asp:Label></td>
        </tr>
        <tr id="trEngagement" runat="server">
            <td>Engagement</td>
            <td>
                <asp:Label ID="lblEngagement" runat="server"></asp:Label></td>
        </tr>
        <tr id="trCommunication" runat="server">
            <td>Communication</td>
            <td>
                <asp:Label ID="lblCommunication" runat="server"></asp:Label></td>
        </tr>
        <tr id="trFunctionalCognitionAndCommunicationComments" runat="server">
            <td>Mental Status and Communication Comments</td>
            <td>
                <asp:Label ID="lblFunctionalCognitionAndCommunicationComments" runat="server"></asp:Label></td>
        </tr>
     <%--   Oral Mech Exam--%>
         <tr id="tr1OralMechExamHeader" runat="server">
            <th colspan="3">Oral Mech Exam</th>
        </tr>
         <tr id="trLaryngealAnatomy" runat="server">
            <td>Pharyngeal, Laryngeal Anatomy from Superior View</td>
            <td><asp:Label ID="lblLaryngealAnatomy" runat="server"></asp:Label></td>
        </tr>
        <tr id="trOralMechExamISUnremarkable" runat="server">
            <td>Oral mech exam is unremarkable</td>
            <td><asp:Label ID="lblOralMechExamIsUnremarkable" runat="server"></asp:Label></td>
        </tr>
        <tr id="trFacialSymmetry" runat="server">
            <td>Facial Symmetry</td>
            <td><asp:Label ID="lblFacialSymmetry" runat="server"></asp:Label></td>
        </tr>
        <tr id="trNaturalDentitionIntact" runat="server">
            <td>Natural Dentition Intact</td>
            <td>
                <asp:Label ID="lblNaturalDentitionIntact" runat="server"></asp:Label></td>
        </tr>
         <tr id="trNaturalDentition" runat="server">
            <td>Natural Dentition</td>
            <td>
                <asp:Label ID="lblNaturalDentition" runat="server"></asp:Label></td>
        </tr>


        <tr id="trLabialIntact" runat="server">
            <td>Labial ROM/Strength/Coordination intact</td>
            <td>
                <asp:Label ID="lblLabialIntact" runat="server"></asp:Label></td>
        </tr>
            <tr id="trLabialRom" runat="server">
            <td>Labial ROM</td>
            <td>
                <asp:Label ID="lblLabialRom" runat="server"></asp:Label></td>
        </tr>
        <tr id="trLabialStrength" runat="server">
            <td>Labial Strength</td>
            <td>
                <asp:Label ID="lblLabialStrength" runat="server"></asp:Label></td>
        </tr>
            <tr id="trLabialCoordination" runat="server">
            <td>Labial Coordination</td>
            <td>
                <asp:Label ID="lblLabialCoordination" runat="server"></asp:Label></td>
        </tr>
            <tr id="trLingualIntact" runat="server">
            <td>Lingual ROM/Strength/Coordination intact</td>
            <td>
                <asp:Label ID="lblLingualIntact" runat="server"></asp:Label></td>
        </tr>
            <tr id="trLingualRom" runat="server">
            <td>Lingual ROM</td>
            <td>
                <asp:Label ID="lblLingualRom" runat="server"></asp:Label></td>
        </tr>
        <tr id="trLingualStrength" runat="server">
            <td>Lingual Strength</td>
            <td>
                <asp:Label ID="lblLingualStrength" runat="server"></asp:Label></td>
        </tr>
            <tr id="trLingualCoordination" runat="server">
            <td>Lingual Coordination</td>
            <td>
                <asp:Label ID="lblLingualCoordination" runat="server"></asp:Label></td>
        </tr>
            <tr id="trVelarFunctionIntact" runat="server">
            <td>Velar function intact</td>
            <td>
                <asp:Label ID="lblVelarFunctionIntact" runat="server"></asp:Label></td>
        </tr>

        <tr id="trVelarElevation" runat="server">
            <td>Velar Elevation</td>
            <td>
                <asp:Label ID="lblVelarElevation" runat="server"></asp:Label></td>
        </tr>
         <tr id="trVocalQualityWFL" runat="server">
            <td>Vocal Quality is WFL</td>
            <td><asp:Label ID="lblVocalQualityWFL" runat="server"></asp:Label></td>
        </tr>
        <tr id="trVocalQuality" runat="server">
            <td>Vocal Quality</td>
            <td><asp:Label ID="lblVocalQuality" runat="server"></asp:Label></td>
        </tr>
               
           <tr id="trOralMechComments" runat="server">
            <td>Oral mech comments</td>
            <td>
                <asp:Label ID="lblOralMechComments" runat="server"></asp:Label></td>
        </tr>


        <%--  PO Trials--%>
        <tr id="trPOTrialsHeader" runat="server">
            <th colspan="3">PO Trials</th>
        </tr>
       
        <tr id="trSolidConsistenciesPresented" runat="server">
            <td>Solid consistencies presented</td>
            <td>
                <asp:Label ID="lblSolidConsistenciesPresented" runat="server"></asp:Label></td>
        </tr>

        <tr id="trSolidConsistenciesSection" runat="server">
            <td colspan="4">
                <table class="subtable white-space">
                    <tr>
                    <th>Consistency Presented</th>
                    <th>Presented By</th>
                    <th>Method of Presentation</th>
                    <th>Amount</th>
                    <th>Penetration-Aspiration Scale**</th>
                    </tr>
                    <tr id="trRegularSolidConsistancy" runat="server">
                        <td id="tdRegularSolidConsistancy" runat="server">Regular (7)</td>
                        <td> <asp:Label ID="lblRegularPresentedBy" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblRegularMethod" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblRegularAmount" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblRegularPAS" runat="server"></asp:Label></td>
                    </tr>
                     <tr id="trSoftSolidConsistancy" runat="server">
                        <td id="tdSoftSolidConsistancy" runat="server">Mechanical soft/Soft & bite-sized (6)</td>
                        <td> <asp:Label ID="lblSoftPresentedBy" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblSoftMethod" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblSoftAmount" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblSoftPAS" runat="server"></asp:Label></td>
                    </tr>
                     <tr id="trGroundSolidConsistancy" runat="server">
                        <td id="tdGroundSolidConsistancy" runat="server">Moist & minced (5)</td>
                        <td> <asp:Label ID="lblGroundPresentedBy" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblGroundMethod" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblGroundAmount" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblGroundPAS" runat="server"></asp:Label></td>
                    </tr>
                     <tr id="trPureeSolidConsistancy" runat="server">
                        <td id="tdPureeSolidConsistancy" runat="server">Pureed (4)</td>
                        <td> <asp:Label ID="lblPureePresentedBy" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblPureeMethod" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblPureeAmount" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblPureePAS" runat="server"></asp:Label></td>
                    </tr>
                     <tr id="trLiquidizedSolidConsistancy" runat="server">
                        <td>Liquidized (3)</td>
                        <td> <asp:Label ID="lblLiquidizedPresentedBy" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblLiquidizedMethod" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblLiquidizedAmount" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblLiquidizedPAS" runat="server"></asp:Label></td>
                    </tr>
                     <tr id="trOtherSolidConsistancy" runat="server">
                        <td> <asp:Label ID="lblOtherSolidConsistancy" runat="server"></asp:Label></td>
                        <td> <asp:Label ID="lblOtherPresentedBy" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblOtherMethod" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblOtherAmount" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblOtherPAS" runat="server"></asp:Label></td>
                    </tr>              

                </table>
            </td>
        </tr>
          <tr id="trSolidConsistancyBehaviourResponse" runat="server">
            <td>Behaviorial Response for Solid Consistencies</td>
            <td >
                <asp:Label ID="lblSolidConsistancyBehaviourResponse" runat="server"></asp:Label>
            </td>
        </tr>

         <tr id="trLiquidConsistanciesPresented" runat="server">
            <td>Liquid consistencies presented</td>
            <td>
                <asp:Label ID="lblLiquidConsistanciesPresented" runat="server"></asp:Label></td>
        </tr>
           <tr id="trLiquidConsistenciesSection" runat="server">
            <td colspan="4">
                <table class="subtable white-space">
                    <tr>
                        <th>Consistency Presented</th>
                        <th>Presented By</th>
                        <th>Method of Presentation</th>
                        <th>Amount</th>
                        <th>Penetration-Aspiration Scale**</th>
                    </tr>
                    <tr id="trThinLiquidConsistancy" runat="server">
                        <td id="tdThinLiquidConsistancy" runat="server">Thin (0)</td>
                        <td> <asp:Label ID="lblThinLiquidPresentedBy" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblThinLiquidMethod" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblThinLiquidAmount" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblThinLiquidPAS" runat="server"></asp:Label></td>
                     </tr>
                     <tr id="trSlightlyThickConsistancy" runat="server">
                        <td>Slightly thick (1)</td>
                        <td> <asp:Label ID="lblSlightlyThickPresentedBy" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblSlightlyThickMethod" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblSlightlyThickAmount" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblSlightlyThickPAS" runat="server"></asp:Label></td>
                     </tr>
                     <tr  id="trMildLiquidConsistancy" runat="server">
                        <td id="tdMildLiquidConsistancy" runat="server">Mildly thick/Nectar thick (2)</td>
                        <td> <asp:Label ID="lblMildPresentedBy" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblMildMethod" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblMildAmount" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblMildLiquidPAS" runat="server"></asp:Label></td>
                     </tr>
                     <tr  id="trModerateThickConsistancy" runat="server">
                        <td id="tdModerateThickConsistancy" runat="server">Moderately thick/Honey thick (3)</td>
                        <td><asp:Label ID="lblModerateThickPresentedBy" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblModerateThickMethod" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblModerateThickAmount" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblModerateThickPAS" runat="server"></asp:Label></td>
                    </tr>
                     <tr  id="trExtremelyThickConsistancy" runat="server">
                        <td>Extremely thick / Pudding thick (4)</td>
                        <td><asp:Label ID="lblExtremelyThickPresentedBy" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblExtremelyThickMethod" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblExtremelyThickAmount" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblExtremelyThickPAS" runat="server"></asp:Label></td>
                    </tr>
                     <tr  id="trOtherLiquidConsistancy" runat="server">
                        <td> <asp:Label ID="lblOtherLiquidConsistancy" runat="server"></asp:Label></td>
                        <td> <asp:Label ID="lblOtherLiquidPresentedBy" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblOtherLiquidMethod" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblOtherLiquidAmount" runat="server"></asp:Label></td>
                        <td><asp:Label ID="lblOtherLiquidPAS" runat="server"></asp:Label></td>
                    </tr>              
                </table>
            </td>
        </tr>
        <tr id="trLiquidConsistancyBehaviourResponse" runat="server">
            <td>Behaviorial Response for Liquid Consistencies</td>
            <td >
                <asp:Label ID="lblLiquidConsistancyBehaviourResponse" runat="server"></asp:Label>
            </td>
        </tr>
          <tr id="trStructuralAbnormalities" runat="server">
            <td>Structural Abnormalities:</td>
            <td><asp:Label ID="lblStructuralAbnormalities" runat="server"></asp:Label></td>
        </tr>
          <tr id="trCompensatoryStrategies" runat="server">
              <td>Compensatory Strategies Used:</td>
           
            <td><asp:Label ID="lblCompensatoryStrategies" runat="server"></asp:Label></td>
        </tr>      
         <tr id="trOPComponentsHeader" runat="server">
              <th colspan="3">Swallowing Phases</th>
         </tr>
         <tr id="trOPComponents" runat="server">
            <td>Oral/Pharyngeal Phase Comments:</td>
            <td><asp:Label ID="lblOPComponents" runat="server"></asp:Label></td>
        </tr>
         <tr id="trEPComponents" runat="server">
           <td>Esophageal Phase Comments:</td>
           <td><asp:Label ID="lblEPComponents" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td colspan="2" style="font-weight:normal;"><b>**</b>Used with permission: Rosenbek, JC, Robbins, J, Roecker EV, Coyle, JL, & Woods, JL. "A Penetration - Aspiration Scale". Dysphagia 11:93-98, 1996.</td>
        </tr>
    </table>
</div>
