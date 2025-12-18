<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SLPPassyMuirEvaluationDocumentViewer.ascx.cs" Inherits="WebApplication.DocumentViewers.SLPPassyMuirEvaluationDocumentViewer" %>
<style type="text/css">
    .slpPassyMuirEvaluation table > tbody > tr > th {
        color: rgb(85,85,85);
        font-weight: bold;
        font-size: 15px !important;
        text-align: left;
        padding-top: 10px;
        border-bottom: 1px solid rgb(153,153,153);
    }

    .slpPassyMuirEvaluation table > tbody > tr > td {
        padding-bottom: 10px;
    }

        .slpPassyMuirEvaluation table > tbody > tr > td:nth-child(1) {
            font-weight: bold;
            padding-left: 10px;
            padding-right: 10px;
        }

    .normal-element {
        font-weight: normal
    }

    .full-width {
        width: 100%;
        max-width: 100%;
    }

    table.fixed-table {
        width: 100%;
        max-width: 100%;
        table-layout: fixed;
    }

    .slpPassyMuirEvaluation table.vitals-table > tbody > tr > td:first-child {
        max-width: 125px;
    }
</style>
<div class="slpPassyMuirEvaluation">
    <table class="full-width">
        <tr id="trComplexPatientCareNeedsHeader" runat="server">
            <th colspan="2">Complex Patient Care Needs </th>
        </tr>
        <tr id="trPresent" runat="server">
            <td>Present</td>
            <td>
                <asp:Label ID="lblPresent" runat="server"></asp:Label></td>
        </tr>
        <tr id="trTrachStatusHeader" runat="server">
            <th colspan="2">Trach Status</th>
        </tr>
        <tr id="trDateofOriginalTrachPlacement" runat="server">
            <td>Date of Original Trach Placement</td>
            <td>
                <asp:Label ID="lblDateofOriginalTrachPlacement" runat="server"></asp:Label></td>
        </tr>
        <tr id="trDateofMostRecentTrachChange" runat="server">
            <td>Date of Most Recent Trach Change</td>
            <td>
                <asp:Label ID="lblDateofMostRecentTrachChange" runat="server"></asp:Label></td>
        </tr>
        <tr id="trTrachTubeType" runat="server">
            <td>Trach Tube Type</td>
            <td>
                <asp:Label ID="lblTrachTubeType" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSize" runat="server">
            <td>Size</td>
            <td>
                <asp:Label ID="lblSize" runat="server"></asp:Label></td>
        </tr>
        <tr id="trCuffDetails" runat="server">
            <td>Cuff Details</td>
            <td>
                <asp:Label ID="lblCuffDetails" runat="server"></asp:Label></td>
        </tr>
        <tr id="trTrachCollar" runat="server">
            <td>Trach Collar</td>
            <td>
                <asp:Label ID="lblTrachCollar" runat="server"></asp:Label></td>
        </tr>
        <tr id="trTrachComments" runat="server">
            <td>Trach Comments</td>
            <td>
                <asp:Label ID="lblTrachComments" runat="server"></asp:Label></td>
        </tr>     
        <tr id="trMechanicalVentilationHeader" runat="server">
            <th colspan="2">Mechanical Ventilation</th>
        </tr>
        <tr id="trNeedforMechanicalVentilation" runat="server">
            <td>Need for Mechanical Ventilation</td>
            <td>
                <asp:Label ID="lblNeedforMechanicalVentilation" runat="server"></asp:Label></td>
        </tr>
        <tr id="trHme" runat="server">
            <td>HME</td>
            <td>
                <asp:Label ID="lblHme" runat="server"></asp:Label></td>
        </tr>
        <tr id="trHmeComments" runat="server">
            <td>HME Comments</td>
            <td>
                <asp:Label ID="lblHmeComments" runat="server"></asp:Label></td>
        </tr>
                <tr id="trVentSettingsHeader" runat="server">
            <td colspan="2">Vent Settings</td>
        </tr>
                <tr id="trVentSettings" runat="server">
            <td colspan="2">
                <table style="padding-left: 15px;">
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
        <tr id="trVentComments" runat="server">
            <td>Vent Comments</td>
            <td>
                <asp:Label ID="lblVentComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSuctioningHeader" runat="server">
            <th colspan="2">Suctioning</th>
        </tr>
        <tr id="trSuctioningPerformed" runat="server">
            <td>Suctioning Performed</td>
            <td>
                <asp:Label ID="lblSuctioningPerformed" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSuctioningPerformedBy" runat="server">
            <td>Suctioning Performed By</td>
            <td> 
                <asp:Label ID="lblSuctioningPerformedBy" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSecretionsDescription" runat="server">
            <td>Secretions Description</td>
            <td>
                <asp:Label ID="lblSecretionsDescription" runat="server"></asp:Label></td>
        </tr>
        <tr id="trOtherCriticalCareDetailsHeader" runat="server">
            <th colspan="2">Other Critical Care Details</th>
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
        <tr id="trcomplexPatientCareNeedsComments" runat="server">
            <td>Complex Patient Care Needs Comments</td>
            <td>
                <asp:Label ID="lblcomplexPatientCareNeedsComments" runat="server"></asp:Label></td>
        </tr>      
</table>
</div>

<div class="slpPassyMuirEvaluation">
    <table class="full-width" id="tblVitalsPain" runat="server">
        <tr id="trVitalPainHeader" runat="server">
            <th colspan="2">Vitals/Pain</th>
        </tr>
        <tr id="trVitalsPain" runat="server">
            <td colspan="2">
                <table class="fixed-table">
                    <tr id="trPrePlacementHeader">
                        <th>Pre-Placement</th>
                        <th>During Placement</th>
                        <th>Post-Placement</th>
                    </tr>
                    <tr>
                        <td>
                            <table class="vitals-table">
                                <tr id="trPreTreatmentPosition" runat="server">
                                    <td>Position</td>
                                    <td>
                                        <asp:Label ID="lblPreTreatmentPosition" runat="server"></asp:Label></td>
                                </tr>
                                <tr id="trPrePlacementBPPosition" runat="server">
                                    <td>BP</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPrePlacementBPPosition" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPrePlacementHr" runat="server">
                                    <td>HR</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPrePlacementHr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPrePlacementRr" runat="server">
                                    <td>RR</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPrePlacementRr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPrePlacementO2Sat" runat="server">
                                    <td>O2 Sat</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPrePlacementO2Sat" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPrePlacementSupplementalO2" runat="server">
                                    <td>Supplemental O2</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPrePlacementSupplementalO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPrePlacementLitersO2" runat="server">
                                    <td>Liters O2</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPrePlacementLitersO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPrePlacementPain" runat="server">
                                    <td>Pain</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPrePlacementPain" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td>
                            <table class="vitals-table">
                                <tr id="trDuringTreatmentPosition" runat="server">
                                    <td>Position</td>
                                    <td>
                                        <asp:Label ID="lblDuringTreatmentPosition" runat="server"></asp:Label></td>
                                </tr>
                                <tr id="trDuringPlacementBPPosition" runat="server">
                                    <td>BP</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblDuringPlacementBPPosition" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDuringPlacementHr" runat="server">
                                    <td>HR</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblDuringPlacementHr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDuringPlacementRr" runat="server">
                                    <td>RR</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblDuringPlacementRr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDuringPlacementO2Sat" runat="server">
                                    <td>O2 Sat</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblDuringPlacementO2Sat" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDuringPlacementSupplementalO2" runat="server">
                                    <td>Supplemental O2</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblDuringPlacementSupplementalO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDuringPlacementLitersO2" runat="server">
                                    <td>Liters O2</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblDuringPlacementLitersO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDuringPlacementPain" runat="server">
                                    <td>Pain</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblDuringPlacementPain" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td>
                            <table class="vitals-table">
                                <tr id="trPostTreatmentPosition" runat="server">
                                    <td>Position</td>
                                    <td>
                                        <asp:Label ID="lblPostTreatmentPosition" runat="server"></asp:Label></td>
                                </tr>
                                <tr id="trPostPlacementBPPosition" runat="server">
                                    <td>BP</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPostPlacementBPPosition" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostPlacementHr" runat="server">
                                    <td>HR</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPostPlacementHr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostPlacementRr" runat="server">
                                    <td>RR</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPostPlacementRr" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostPlacementO2Sat" runat="server">
                                    <td>O2 Sat</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPostPlacementO2Sat" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostPlacementSupplementalO2" runat="server">
                                    <td>Supplemental O2</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPostPlacementSupplementalO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostPlacementLitersO2" runat="server">
                                    <td>Liters O2</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPostPlacementLitersO2" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPostPlacementPain" runat="server">
                                    <td>Pain</td>
                                    <td class="normal-element">
                                        <asp:Label ID="lblPostPlacementPain" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trVitalSignsRemainedStable" runat="server">
             <td>Vital Signs remained stable throughout speaking valve trials</td>
            <td>
                <asp:Label ID="lblVitalSignsRemainedStable" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trVitalsPainComments" runat="server">
            <td>Vitals Pain Comments</td>
            <td>
                <asp:Label ID="lblVitalsPainComments" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div class="slpPassyMuirEvaluation">
    <table class="full-width">
          <tr id="trMentalStatusHeader" runat="server">
            <th colspan="2">Mental Status and Communication</th>
        </tr>
        <tr id="trMentalStatus" runat="server">
            <td>Mental Status</td>
            <td>
                <asp:Label ID="lblMentalStatus" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trEngagment" runat="server">
            <td>Engagement</td>
            <td>
                <asp:Label ID="lblEngagement" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trPresentMeansOfCommunication" runat="server">
            <td>Present Means Of Communication</td>
            <td>
                <asp:Label ID="lblPresentMeansOfCommunication" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trMentalStatusAndCommunicationComments" runat="server">
            <td>Mental Status and Communication Comments</td>
            <td>
                <asp:Label ID="lblMentalStatusAndCommunicationComments" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div class="slpPassyMuirEvaluation">
    <table class="full-width">
        <tr id="trSpeakingValveTrailsHeader" runat="server">
            <th colspan="2">Speaking Valve Trials</th>
        </tr>
        <tr id="trRespiratoryTherapistPresent" runat="server">
            <td>Respiratory Therapist Present</td>
            <td><asp:Label ID="lblRespiratoryTherapistPresent" runat="server"></asp:Label></td>
        </tr>
        <tr id="trPmvAndPatientPosition" runat="server">
            <td id="tdPmvType" runat="server" style="width:50%;padding:0;">
                <table>
                    <tr>
                        <td>PMV Type</td>
                        <td><asp:Label ID="lblPmvType" runat="server" CssClass="normal-element"></asp:Label></td>
                    </tr>                    
                </table>
            </td>
            <td id="tdPatientPosition" runat="server" style="width:50%;padding:0;">
                  <table>
                    <tr>
                        <td style="padding-left:0;">Patient Position</td>
                        <td><asp:Label ID="lblPatientPosition" runat="server" CssClass="normal-element"></asp:Label></td>
                    </tr>                   
                </table>
            </td>
        </tr>
        <tr id="trVoicingSuccess" runat="server">
            <td>Voicing Success</td>
            <td><asp:Label ID="lblVoicingSuccess" runat="server"></asp:Label></td>
        </tr>
        <tr id="trVoicingComments" runat="server">
            <td>Voicing Comments</td>
            <td><asp:Label ID="lblVoicingComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trToleranceHeader" runat="server">
            <th colspan="2">Tolerance</th>
        </tr>
        <tr id="trSignsofDistress" runat="server">
            <td>Signs of Distress</td>
            <td><asp:Label ID="lblSignsofDistress" runat="server"></asp:Label></td>
        </tr>
        <tr id="trOverallToleranceofTrials" runat="server">
            <td>Overall Tolerance of Trials</td>
            <td><asp:Label ID="lblOverallToleranceofTrials" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSignsofDistressComments" runat="server">
            <td>Tolerance Comments</td>
            <td><asp:Label ID="lblSignsofDistressComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trDurationofTrials" runat="server">
            <td>Duration of Trials</td>
            <td><asp:Label ID="lblDurationofTrials" runat="server"></asp:Label></td>
        </tr>
         <tr id="trSpeakingValveTrialsComments" runat="server">
            <td>Speaking Valve Trials Comments</td>
            <td><asp:Label ID="lblSpeakingValveTrialsComments" runat="server"></asp:Label></td>
        </tr>
    </table>
</div>
