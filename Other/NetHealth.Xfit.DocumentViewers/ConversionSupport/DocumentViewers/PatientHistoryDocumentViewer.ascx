<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PatientHistoryDocumentViewer.ascx.cs" Inherits="WebApplication.DocumentViewers.PatientHistoryDocumentViewer" %>

<style type="text/css">
    .PatientHistory table > tbody > tr > th {
        color: rgb(85,85,85);
        font-weight: bold;
        font-size: 15px !important;
        text-align: left;
        padding-top: 10px;
        border-bottom: 1px solid rgb(153,153,153);
    }

    .PatientHistory table > tbody > tr > td {
        padding-bottom: 10px;
    }

        .PatientHistory table > tbody > tr > td:nth-child(1) {
            font-weight: bold;
            padding-left: 10px;
            padding-right: 10px;
            max-width: 200px;
        }

    .normal-element {
        font-weight: normal
    }
</style>

<div class="PatientHistory" id="divReasonforReferralHeader" runat="server">
    <table style="width: 100%">
        <tr id="trReasonforReferral" runat="server">
            <th colspan="2">Referral Details</th>
        </tr>
        <tr id="trSpecificOrders" runat="server">
            <td>Specific Orders</td>
            <td>
                <asp:Label ID="lblSpecificOrders" runat="server"></asp:Label></td>
        </tr>
        <tr id="trHistoryOfCurrentIllness" runat="server">
            <td>History Of Current Illness</td>
            <td>
                <asp:Label ID="lblHistoryOfCurrentIllness" runat="server"></asp:Label></td>
        </tr>
        <tr id="trOnsetOfSwallowingProblem" runat="server">
            <td>Onset of Swallowing Problem and Related Complaints</td>
            <td>
                <asp:Label ID="lblOnsetOfSwallowingProblem" runat="server"></asp:Label></td>
        </tr>
        <tr id="trImagingFindings" runat="server">
            <td>Imaging Findings</td>
            <td>
                <asp:Label ID="lblImagingFindings" runat="server"></asp:Label></td>
        </tr>
        <tr id="trAdmittedFrom" runat="server">
            <td>Admitted From</td>
            <td>
                <asp:Label ID="lblAdmittedFrom" runat="server"></asp:Label></td>
        </tr>
        <tr id="trLocation" runat="server">
            <td>Hospital Location</td>
            <td>
                <asp:Label ID="lblLocation" runat="server"></asp:Label></td>
        </tr>
    </table>
</div>

<div class="PatientHistory" id="divPastMedicalHistory" runat="server">
    <table style="width: 100%">
        <tr id="trPastMedicalHistoryHeader" runat="server">
            <th colspan="2">Past Medical History</th>
        </tr>
        <tr id="trPastMedicalHistory" runat="server">
            <td>Past Medical History</td>
            <td>
                <asp:Label ID="lblPastMedicalHistory" runat="server"></asp:Label></td>
        </tr>
        <tr id="trAdditionalHistoryComments" runat="server">
            <td>Additional History Comments</td>
            <td>
                <asp:Label ID="lblAdditionalHistoryComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trPreviousTherapeuticInterventions" runat="server">
            <td>Previous Therapeutic Interventions</td>
            <td>
                <asp:Label ID="lblPreviousTherapeuticInterventions" runat="server"></asp:Label></td>
        </tr>

    </table>
</div>

<div class="PatientHistory" id="divpreviousLevelOfFunctionHeader" runat="server">
    <table style="width: 100%">
        <tr id="trHeader_PreAdmissionStatus" runat="server">
            <th colspan="2">Previous Level Of Function - Pre-Admission Status</th>
        </tr>
        <!--
        <tr id="trModifiedDiet" runat="server">
            <td>Modified Diet</td>
            <td>
                <asp:Label ID="lblModifiedDiet" runat="server"></asp:Label>
            </td>
        </tr>
        -->
        <tr id="trpreviousLevelOfFunction" runat="server">
            <td>Previous Level Of Function</td>
            <td>
                <asp:Label ID="lblpreviousLevelOfFunction" runat="server"></asp:Label></td>
        </tr>
        <tr id="trpreAdmissionLivingSetting" runat="server">
            <td>Pre-Admission Living Setting</td>
            <td>
                <asp:Label ID="lblpreAdmissionLivingSetting" runat="server"></asp:Label></td>
        </tr>
        <tr id="tremploymentStatus" runat="server">
            <td>Employment Status</td>
            <td>
                <asp:Label ID="lblemploymentStatus" runat="server"></asp:Label></td>
        </tr>
        <tr id="trDrives" runat="server">
            <td>Drives</td>
            <td>
                <asp:Label ID="lblDrives" runat="server"></asp:Label></td>
        </tr>
        <tr id="trDrivesComments" runat="server">
            <td>Drives Comments</td>
            <td>
                <asp:Label ID="lblDrivesComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trHeader_HomeEnvironment" runat="server">
            <th colspan="2">Previous Level Of Function - Home Environment</th>
        </tr>
        <tr id="trstairsToEnter" runat="server">
            <td>Stairs To Enter</td>
            <td>
                <asp:Label ID="lblstairsToEnter" runat="server"></asp:Label></td>
        </tr>
        <tr id="trramp" runat="server">
            <td>Ramp</td>
            <td>
                <asp:Label ID="lblramp" runat="server"></asp:Label></td>
        </tr>
        <tr id="trhandRail" runat="server">
            <td>Handrail</td>
            <td>
                <asp:Label ID="lblhandRail" runat="server"></asp:Label></td>
        </tr>
        <tr id="trpreviousShowerTubSetup" runat="server">
            <td>Previous Shower/Tub Setup</td>
            <td>
                <asp:Label ID="lblpreviousShowerTubSetup" runat="server"></asp:Label></td>
        </tr>
        <tr id="trhomeEnvironmentComments" runat="server">
            <td>Home Environment Comments</td>
            <td>
                <asp:Label ID="lblhomeEnvironmentComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trHeader_PreviousEquipment" runat="server">
            <th colspan="2">Previous Level Of Function - Previous Equipment</th>
        </tr>
        <tr id="trpreviousToiletBathEquipment" runat="server">
            <td>Previous Toilet/Bath Equipment</td>
            <td>
                <asp:Label ID="lblpreviousToiletBathEquipment" runat="server"></asp:Label></td>
        </tr>
        <tr id="trpreviousMobilityDevice" runat="server">
            <td>Previous Mobility Device</td>
            <td>
                <asp:Label ID="lblpreviousMobilityDevice" runat="server"></asp:Label></td>
        </tr>
        <tr id="trpreviousOrthoticsProstheticsUse" runat="server">
            <td>Previous Orthotics/Prosthetics Use</td>
            <td>
                <asp:Label ID="lblpreviousOrthoticsProstheticsUse" runat="server"></asp:Label></td>
        </tr>
        <tr id="trHeader_SensoryFunction" runat="server">
            <th colspan="2">Previous Level Of Function - Sensory Function/Communication</th>
        </tr>
        <tr id="trvision" runat="server">
            <td>Vision</td>
            <td>
                <asp:Label ID="lblvision" runat="server"></asp:Label></td>
        </tr>
        <tr id="trhearing" runat="server">
            <td>Hearing</td>
            <td>
                <asp:Label ID="lblhearing" runat="server"></asp:Label></td>
        </tr>
        <tr id="trenglishProficiency" runat="server">
            <td>English Proficiency</td>
            <td>
                <asp:Label ID="lblenglishProficiency" runat="server"></asp:Label></td>
        </tr>
        <tr id="trHandedness" runat="server">
            <td>Handedness</td>
            <td>
                <asp:Label ID="lblHandedness" runat="server"></asp:Label></td>
        </tr>
        <tr id="trLiteracy" runat="server">
            <td>Literacy</td>
            <td>
                <asp:Label ID="lblLiteracy" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trHeader_PreviousLevelComments" runat="server">
            <th colspan="2">Previous Level Of Function - Comments</th>
        </tr>
        <tr id="trpreviousLevelofFunctionComments" runat="server">
            <td>Previous Level of Function Comments</td>
            <td>
                <asp:Label ID="lblpreviousLevelofFunctionComments" runat="server"></asp:Label></td>
        </tr>
    </table>
</div>
<div class="PatientHistory" id="divKnownPrecautions" runat="server">
    <table style="width: 100%">
        <tr id="trKnowPrecautionsHeader" runat="server">
            <th colspan="2">Known Precautions</th>
        </tr>
        <tr id="trDnrStatus" runat="server">
            <td>DNR Status</td>
            <td><asp:Label ID="lblDnrStatus" runat="server"></asp:Label></td>
        </tr>
        <tr id="trFullWeightBearingStatus" runat="server">
            <td>Full weight-bearing status all 4 extremities</td>
            <td><asp:Label ID="lblFullWeightBearingStatus" runat="server"></asp:Label></td>
        </tr>
        <tr id="trWeightBearingExtremityOptions" runat="server">
            <td colspan="5">
                <table style="width:100%;">
                    <thead>
                        <tr>
                            <td>&nbsp;</td>
                            <td>Left</td>
                            <td>Right</td>
                        </tr>
                    </thead>
                    <tbody>
                         <tr>
                            <td>Upper Extremity</td>
                            <td><asp:Label ID="lblUpperExtremityLeft" runat="server" CssClass="normal-element"></asp:Label></td>
                            <td><asp:Label ID="lblUpperExtremityRight" runat="server" CssClass="normal-element"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>Lower Extremity</td>
                            <td><asp:Label ID="lblLowerExtremityLeft" runat="server" CssClass="normal-element"></asp:Label></td>
                            <td><asp:Label ID="lblLowerExtremityRight" runat="server" CssClass="normal-element"></asp:Label></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr id="trOtherPrecautions" runat="server">
            <td>Other Precautions</td>
            <td><asp:Label ID="lblOtherPrecautions" runat="server"></asp:Label></td>
        </tr>
         <tr id="trTransferPrecautions" runat="server">
            <td>Transfer Precautions (people required for transfer)</td>
            <td><asp:Label ID="lblTransferPrecautions" runat="server"></asp:Label></td>
        </tr>
         <tr id="trPrecautionsComments" runat="server">
            <td>Known Precautions Comments</td>
            <td><asp:Label ID="lblPrecautionsComments" runat="server"></asp:Label></td>
        </tr>
    </table>
</div>
