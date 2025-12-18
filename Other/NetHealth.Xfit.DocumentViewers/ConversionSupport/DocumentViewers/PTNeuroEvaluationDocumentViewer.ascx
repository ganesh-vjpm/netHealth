<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PTNeuroEvaluationDocumentViewer.ascx.cs" Inherits="DocumentViewers_PTNeuroEvaluationDocumentViewer" %>
<%@ Register Src="~/DocumentViewers/LowerExtremityViewer.ascx" TagPrefix="WoundExpert" TagName="LowerExtremityViewer" %>
<%@ Register Src="~/DocumentViewers/UpperExtremityViewer.ascx" TagPrefix="WoundExpert" TagName="UpperExtremityViewer" %>



<style type="text/css">
    .ptNeuroEvaluation table > tbody > tr > th {
        color: rgb(85,85,85);
        font-weight: bold;
        font-size: 15px !important;
        text-align: left;
        padding-top: 10px;
        border-bottom: 1px solid rgb(153,153,153);
    }

    .ptNeuroEvaluation table {
        width: 100%;
        max-width:100%;
    }

    .ptNeuroEvaluation table td.no-pad {
        padding: 0 !important;
    }

    .ptNeuroEvaluation table > tbody > tr > td {
        padding-bottom: 10px;
    }

    .ptNeuroEvaluation table > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        padding-left: 10px;
        padding-right: 10px;
        max-width: 200px;
    }

    .subtable > tbody > tr > td:nth-child(n+2) {
        font-weight: normal;
        padding-right: 10px;
    }

    .fixedTable {
        table-layout: fixed;
    }

    .ptNeuroEvaluation table > tbody > tr > td.extremityData {
        font-weight: normal;
    }

    .ptNeuroEvaluation .extremityData p {
        margin: 0 0 10px;
    }

    .ptNeuroEvaluation .extremityData h4 {
        margin: 10px 0 0;
    }
</style>
<div class="ptNeuroEvaluation">
    <table style="width: 100%">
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
                <table style="padding-left: 15px;" class="subtable">
                    <tr id="trTidalVolume" runat="server">
                        <td>Tidal Volume</td>
                        <td>
                            <asp:Label ID="lblTidalVolume" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trFiO2" runat="server">
                        <td>FiO2</td>
                        <td>
                            <asp:Label ID="lblFiO2" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trPeep" runat="server">
                        <td>PEEP</td>
                        <td>
                            <asp:Label ID="lblPeep" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trRr" runat="server">
                        <td>RR</td>
                        <td>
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
        <tr id="trCriticalCareComments" runat="server">
            <td>Complex Patient Care Needs Comments</td>
            <td>
                <asp:Label ID="lblCriticalCareComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trVitalPainHeader" runat="server">
            <th colspan="2">Vitals/Pain</th>
        </tr>
        <tr>
            <td colspan="2">
                <table>
                    <tr id="trPreTreatmentHeader" runat="server">
                        <th colspan="2">Pre-Treatment</th>
                        <th colspan="2">During-Treatment</th>
                        <th colspan="2">Post-Treatment</th>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <table class="subtable">
                                   <tr id="trPreTreatmentPosition" runat="server">
                                    <td>Position</td>
                                    <td>
                                        <asp:Label ID="lblPreTreatmentPosition" runat="server"></asp:Label></td>
                                </tr>
                                <tr id="trPreTreatmentBPPosition" runat="server">
                                    <td>BP</td>
                                    <td>
                                        <asp:Label ID="lblPreTreatmentBPPosition" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentHr" runat="server">
                                    <td>HR</td>
                                    <td>
                                        <asp:Label ID="lblPreTreatmentHr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentRr" runat="server">
                                    <td>RR</td>
                                    <td>
                                        <asp:Label ID="lblPreTreatmentRr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentO2Sat" runat="server">
                                    <td>O2 Sat</td>
                                    <td>
                                        <asp:Label ID="lblPreTreatmentO2Sat" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentSupplementalO2" runat="server">
                                    <td>Supplemental O2</td>
                                    <td>
                                        <asp:Label ID="lblPreTreatmentSupplementalO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentLitersO2" runat="server">
                                    <td>Liters O2</td>
                                    <td>
                                        <asp:Label ID="lblPreTreatmentLitersO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPreTreatmentPain" runat="server">
                                    <td>Pain</td>
                                    <td>
                                        <asp:Label ID="lblPreTreatmentPain" runat="server"></asp:Label>
                                    </td>
                                </tr>

                            </table>
                        </td>
                        <td colspan="2">
                            <table class="subtable">
                                 <tr id="trDuringTreatmentPosition" runat="server">
                                    <td>Position</td>
                                    <td>
                                        <asp:Label ID="lblDuringTreatmentPosition" runat="server"></asp:Label></td>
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
                        <td colspan="2">
                           <table  class="subtable">
                                     <tr id="trPostTreatmentPosition" runat="server">
                                    <td>Position</td>
                                    <td>
                                        <asp:Label ID="lblPostTreatmentPosition" runat="server"></asp:Label></td>
                                </tr>
                                <tr id="trPostTreatmentBPPosition" runat="server">
                                    <td>BP</td>
                                    <td>
                                        <asp:Label ID="lblPostTreatmentBPPosition" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostTreatmentHr" runat="server">
                                    <td>HR</td>
                                    <td>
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
                                    <td>
                                        <asp:Label ID="lblPostTreatmentO2Sat" runat="server"></asp:Label>
                                    </td>
                                </tr>
                               <tr id="trPostTreatmentSupplementalO2" runat="server">
                                    <td>Supplemental O2</td>
                                    <td>
                                        <asp:Label ID="lblPostTreatmentSupplementalO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                               <tr id="trPostTreatmentLitersO2" runat="server">
                                    <td>Liters O2</td>
                                   <td>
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
        <tr id="trFunctionalCognitionAndCommunication" runat="server">
            <th colspan="2">Functional Cognition and Communication </th>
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
        <tr id="trPrimaryMeansOfCommunication" runat="server">
            <td>Primary Means of Communication</td>
            <td>
                <asp:Label ID="lblPrimaryMeansOfCommunication" runat="server"></asp:Label></td>
        </tr>
        <tr id="trFunctionalCognitionAndCommunicationComments" runat="server">
            <td>Functional Cognition and Communication Comments</td>
            <td>
                <asp:Label ID="lblFunctionalCognitionAndCommunicationComments" runat="server"></asp:Label></td>
        </tr>
          <tr id="trActivityTreatmentToleranceHeader" runat="server">
            <th colspan="2">Activity/Treatment Tolerance</th>
        </tr>
        <tr id="trActivityTreatmentTolerance" runat="server">
            <td>Activity/Treatment Tolerance</td>
            <td>
                <asp:Label ID="lblActivityTreatmentTolerance" runat="server"></asp:Label></td>
        </tr>
        <tr id="trActivityTreatmentToleranceComments" runat="server">
            <td>Activity/Treatment Tolerance Comments</td>
            <td>
                <asp:Label ID="lblActivityTreatmentToleranceComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trCurrentFunctionalMobilityStatusHeader" runat="server">
            <th colspan="2">Current Functional Mobility Status </th>
        </tr>
          <tr Id="trCurrentMobilityTransfer" runat="server">
            <td colspan="2">
                <table class="subtable " Id="tblCurrentMobilityTransfer" runat="server">
                     <tr><td>&nbsp;</td><td>&nbsp;</td><th>Transfer Requirements (people)</th></tr>
                     <tr id="trBedMobility" runat="server">
                        <td>Bed Mobility</td>
                        <td>
                            <asp:Label ID="lblBedMobility" runat="server"></asp:Label></td>

                        <td>
                            <asp:Label ID="lblBedMobilityTransferRequirements" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trSupineTransfer" runat="server">
                        <td>Supine/Sit Transfer</td>
                        <td>
                            <asp:Label ID="lblSupineTransfer" runat="server"></asp:Label></td>

                        <td>
                            <asp:Label ID="lblSupineTransferRequirements" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trStandTransfer" runat="server">
                        <td>Sit/Stand Transfer</td>
                        <td>
                            <asp:Label ID="lblStandTransfer" runat="server"></asp:Label></td>

                        <td>
                            <asp:Label ID="lblStandTransferRequirements" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trBedChairTransfer" runat="server">
                        <td>Bed/Chair Transfer</td>
                        <td>
                            <asp:Label ID="lblBedChairTransfer" runat="server"></asp:Label></td>
                        <td>
                            <asp:Label ID="lblBedChairTransferRequirements" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trStairsTransfer" runat="server">
                        <td>Stairs Transfer</td>
                        <td>
                            <asp:Label ID="lblStairsTransfer" runat="server"></asp:Label></td>
                        <td>
                            <asp:Label ID="lblStairsTransferRequirements" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trCarTransfer" runat="server">
                        <td>Car Transfer</td>
                        <td>
                            <asp:Label ID="lblCarTransfer" runat="server"></asp:Label></td>
                        <td>
                            <asp:Label ID="lblCarTransferRequirements" runat="server"></asp:Label></td>
                    </tr>

                </table>
            </td>
        </tr>
           <tr id="trGait" runat="server">
            <td colspan="2">
                <table class="subtable" id="tblGait" runat="server">
                    <tr  id="trGaitHeader" runat="server"><td>&nbsp;</td><td>&nbsp;</td><th style="padding-right:10px !important;" >Distance(ft)</th><th>Observation</th></tr>
                    <tr >
                        <td>Gait</td>
                        <td>
                            <asp:Label ID="lblGaitTransfer" runat="server"></asp:Label></td>
                        <td>
                            <asp:Label ID="lblGaitDistance" runat="server"></asp:Label></td>
                         <td>
                            <asp:Label ID="lblGaitObservations" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trGaitAmbulationDevice" runat="server">
                        <td>Gait Ambulation device</td>
                        <td colspan="3">
                            <asp:Label ID="lblGaitAmbulationDevice" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="trOrthoticsProsthetics" runat="server">
                        <td>Orthotics/Prosthetics</td>
                        <td colspan="3">
                            <asp:Label ID="lblOrthoticsProsthetics" runat="server"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trFunctionalMobilityComments" runat="server">
            <td>Functional Mobility Comments</td>
            <td>
                <asp:Label ID="lblFunctionalMobilityComments" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td class="no-pad" colspan="2">
                <WoundExpert:LowerExtremityViewer runat="server" ID="ucLowerExtremityViewer" />
                <WoundExpert:UpperExtremityViewer runat="server" ID="ucUpperExtremityViewer" />
            </td>
        </tr>
        <tr id="trEnduranceHeader" runat="server">
            <th colspan="2">Endurance</th>
        </tr>
        <tr id="trEnduranceLevel" runat="server">
            <td>Endurance Level</td>
            <td>
                <asp:Label ID="lblEnduranceLevel" runat="server"></asp:Label></td>
        </tr>
         <tr id="trEnduranceComments" runat="server">
            <td>Endurance Comments</td>
            <td>
                <asp:Label ID="lblEnduranceComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSensation" runat="server">
            <th colspan="2">Sensation</th>
        </tr>
        <tr id="trSensationIsWithinFunctionalLimits" runat="server">
            <td>Sensation is within functional limits.</td>
            <td>
                <asp:Label ID="lblSensationIsWithinFunctionalLimits" runat="server"></asp:Label></td>
        </tr>
        <tr id="trLightTouch" runat="server">
            <td>Light Touch</td>
            <td>
                <asp:Label ID="lblLightTouch" runat="server"></asp:Label></td>
        </tr>
        <tr id="trDeepTouch" runat="server">
            <td>Deep Touch</td>
            <td>
                <asp:Label ID="lblDeepTouch" runat="server"></asp:Label></td>
        </tr>
        <tr id="trTwoPointDiscrimination" runat="server">
            <td>2 Point Discrimination</td>
            <td>
                <asp:Label ID="lblTwoPointDiscrimination" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSensationComments" runat="server">
            <td>Sensation Comments</td>
            <td>
                <asp:Label ID="lblSensationComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trPosturalControlHeader" runat="server">
            <th colspan="2">Postural Control</th>
        </tr>
        <tr id="trPosturalControlWFL" runat="server">
            <td>Postural control is within functional limits.</td>
            <td>
                <asp:Label ID="lblPosturalControlWFL" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trHeadControl" runat="server">
            <td>Head Control</td>
            <td>
                <asp:Label ID="lblHeadControl" runat="server"></asp:Label></td>
        </tr>
        <tr id="trStaticStanding" runat="server">
            <td>Static Standing</td>
            <td>
                <asp:Label ID="lblStaticStanding" runat="server"></asp:Label></td>
        </tr>
        <tr id="trDynamicStanding" runat="server">
            <td>Dynamic Standing</td>
            <td>
                <asp:Label ID="lblDynamicStanding" runat="server"></asp:Label></td>
        </tr>
        <tr id="trTrunkControl" runat="server">
            <td>Trunk Control</td>
            <td>
                <asp:Label ID="lblTrunkControl" runat="server"></asp:Label></td>
        </tr>
        <tr id="trStaticSittingBalance" runat="server">
            <td>Static Sitting Balance</td>
            <td>
                <asp:Label ID="lblStaticSittingBalance" runat="server"></asp:Label></td>
        </tr>
        <tr id="trDynamicSittingBalance" runat="server">
            <td>Dynamic Sitting Balance</td>
            <td>
                <asp:Label ID="lblDynamicSittingBalance" runat="server"></asp:Label></td>
        </tr>
        <tr id="trPosturalControlComments" runat="server">
            <td>Postural Control Comments</td>
            <td>
                <asp:Label ID="lblPosturalControlComments" runat="server"></asp:Label></td>
        </tr>

    </table>
</div>
