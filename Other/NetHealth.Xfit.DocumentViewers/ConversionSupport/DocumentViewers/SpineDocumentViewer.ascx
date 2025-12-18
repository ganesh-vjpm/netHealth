<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_SpineDocumentViewer" Codebehind="SpineDocumentViewer.ascx.cs" %>
<%@ Register Src="../UserControls/JointObservationOverviewViewer.ascx" TagName="JointObservationOverviewViewer" TagPrefix="WoundExpert" %>
<%@ Register Src="~/UserControls/SpecialTestsViewer.ascx" TagPrefix="WoundExpert" TagName="SpecialTestsViewer" %>
<%@ Register Src="~/UserControls/SegmentalMobilityTestViewer.ascx" TagPrefix="WoundExpert" TagName="SegmentalMobilityTestViewer" %>



<style>
    .borderTable td {
        border: 1px solid black;
        border-collapse: collapse;
    }

    td.medicalConcernsLeftColumn {
        width: 50%;
    }

    td.medicalConcernsRightColumn {
        padding-left: 15px;
    }

    div.section {
        width: 100%;
    }

    .tblStaticRepeatedMotion td {
        vertical-align: top;
    }

    .tblMotionInitial th, .tblMotionRepeated th {
        padding: 0 5px 8px 5px !important;
    }

    .tblMotionInitial td, .tblMotionInitial th, .tblMotionRepeated td, .tblMotionRepeated th {
        text-align: center;
    }

    .tblMotionInitial td, .tblMotionRepeated td {
        height: 1.5em;
    }

    .tblMotionInitial td:first-child {
        text-align: right;
    }

    .ROM-TwoCells {
        width: 45%;
        vertical-align: top;
    }

    .ROM-table {
        width: 100%;
        border-collapse: collapse;
    }

    .ROM-table td:nth-child(1) {
        width: 150px;
    }

</style>

<%-- SPINE OVERVIEW START --%>
<WoundExpert:JointObservationOverviewViewer ID="jointObservationOverview" runat="server" JointDisplayName="Spine" />

<%-- SPINE OVERVIEW END --%>

<%-- SPINE RANGE OF MOTION START --%>
<span class="bold" id="ROMHeader" runat="server">Range of Motion/Strength</span>

<table style="width: 100%;" id="tblCervicalRangeOfMotion" runat="server">
    <tr>
        <td class="ROM-TwoCells">
            <table class="borderTable ROM-table">
                <tr>
                    <td colspan="3" style="border: 0;">
                        <b>Cervical Range of Motion</b>
                    </td>
                </tr>
                <tr id="trCervicalFlexionHeader" runat="server">
                    <td style="font-weight: bold;" class="leftColumn">Flexion
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trCervicalFlexionInitial" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalFlexionInitialArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalFlexionInitialProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalFlexionCurrent" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalFlexionCurrentArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalFlexionCurrentProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalFlexionGoal" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalFlexionGoalArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalFlexionGoalProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalLateralFlexionRightHeader" runat="server">
                    <td style="font-weight: bold;">Right Lateral Flexion
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trCervicalLateralFlexionInitialRight" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralFlexionInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralFlexionInitialPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalLateralFlexionCurrentRight" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralFlexionCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralFlexionCurrentPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalLateralFlexionGoalRight" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralFlexionGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralFlexionGoalPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalLateralRotationRightHeader" runat="server">
                    <td style="font-weight: bold;">Right Lateral Rotation
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trCervicalLateralRotationInitialRight" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralRotationInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralRotationInitialPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalLateralRotationCurrentRight" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralRotationCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralRotationCurrentPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalLateralRotationGoalRight" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralRotationGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralRotationGoalPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trProtractionHeader" runat="server">
                    <td style="font-weight: bold;">Protraction
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trProtractionInitial" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblProtractionInitialArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblProtractionInitialProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trProtractionCurrent" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblProtractionCurrentArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblProtractionCurrentProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trProtractionGoal" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblProtractionGoalArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblProtractionGoalProm"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
        <td></td>
        <td class="ROM-TwoCells">
            <table class="borderTable ROM-table">
                <tr>
                    <td colspan="3" style="border: 0;">&nbsp;
                    </td>
                </tr>
                <tr id="trCervicalExtensionHeader" runat="server">
                    <td style="font-weight: bold;">Extension
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trCervicalExtensionInitial" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalExtensionInitialArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalExtensionInitialProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalExtensionCurrent" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalExtensionCurrentArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalExtensionCurrentProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalExtensionGoal" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalExtensionGoalArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalExtensionGoalProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalLateralFlexionLeftHeader" runat="server">
                    <td style="font-weight: bold;">Left Lateral Flexion
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trCervicalLateralFlexionInitialLeft" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralFlexionInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralFlexionInitialPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalLateralFlexionCurrentLeft" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralFlexionCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralFlexionCurrentPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalLateralFlexionGoalLeft" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralFlexionGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralFlexionGoalPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalLateralRotationLeftHeader" runat="server">
                    <td style="font-weight: bold;">Left Lateral Rotation
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trCervicalLateralRotationInitialLeft" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralRotationInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralRotationInitialPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalLateralRotationCurrentLeft" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralRotationCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralRotationCurrentPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trCervicalLateralRotationGoalLeft" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralRotationGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblCervicalLateralRotationGoalPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trRetractionHeader" runat="server">
                    <td style="font-weight: bold;">Retraction
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trRetractionInitial" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRetractionInitialArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRetractionInitialProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trRetractionCurrent" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRetractionCurrentArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRetractionCurrentProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trRetractionGoal" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRetractionGoalArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRetractionGoalProm"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>

<table style="width: 100%;" id="tblThoracicRangeOfMotion" runat="server">
    <tr>
        <td class="ROM-TwoCells">
            <table class="borderTable ROM-table">
                <tr>
                    <td colspan="3" style="border: 0;">
                        <b>Thoracic Range of Motion</b>
                    </td>
                </tr>
                <tr id="trThoracicFlexionHeader" runat="server">
                    <td style="font-weight: bold;">Flexion
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trThoracicFlexionInitial" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicFlexionInitialArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicFlexionInitialProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicFlexionCurrent" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicFlexionCurrentArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicFlexionCurrentProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicFlexionGoal" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicFlexionGoalArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicFlexionGoalProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicLateralFlexionRightHeader" runat="server">
                    <td style="font-weight: bold;">Right Lateral Flexion
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trThoracicLateralFlexionInitialRight" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralFlexionInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralFlexionInitialPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicLateralFlexionCurrentRight" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralFlexionCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralFlexionCurrentPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicLateralFlexionGoalRight" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralFlexionGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralFlexionGoalPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicLateralRotationRightHeader" runat="server">
                    <td style="font-weight: bold;">Right Lateral Rotation
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trThoracicLateralRotationInitialRight" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralRotationInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralRotationInitialPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicLateralRotationCurrentRight" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralRotationCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralRotationCurrentPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicLateralRotationGoalRight" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralRotationGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralRotationGoalPromRight"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
        <td></td>
        <td class="ROM-TwoCells">
            <table class="borderTable ROM-table">
                <tr>
                    <td colspan="3" style="border: 0;">&nbsp;
                    </td>
                </tr>
                <tr id="trThoracicExtensionHeader" runat="server">
                    <td style="font-weight: bold;">Extension
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trThoracicExtensionInitial" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicExtensionInitialArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicExtensionInitialProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicExtensionCurrent" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicExtensionCurrentArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicExtensionCurrentProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicExtensionGoal" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicExtensionGoalArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicExtensionGoalProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicLateralFlexionLeftHeader" runat="server">
                    <td style="font-weight: bold;">Left Lateral Flexion
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trThoracicLateralFlexionInitialLeft" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralFlexionInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralFlexionInitialPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicLateralFlexionCurrentLeft" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralFlexionCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralFlexionCurrentPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicLateralFlexionGoalLeft" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralFlexionGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralFlexionGoalPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicLateralRotationLeftHeader" runat="server">
                    <td style="font-weight: bold;">Left Lateral Rotation
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trThoracicLateralRotationInitialLeft" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralRotationInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralRotationInitialPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicLateralRotationCurrentLeft" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralRotationCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralRotationCurrentPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trThoracicLateralRotationGoalLeft" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralRotationGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblThoracicLateralRotationGoalPromLeft"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>

<table style="width: 100%;" id="tblLumbarRangeOfMotion" runat="server">
    <tr>
        <td class="ROM-TwoCells">
            <table class="borderTable ROM-table">
                <tr>
                    <td colspan="3" style="border: 0;">
                        <b>Lumbar Range of Motion</b>
                    </td>
                </tr>
                <tr id="trLumbarFlexionHeader" runat="server">
                    <td style="font-weight: bold;">Flexion
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trLumbarFlexionInitial" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarFlexionInitialArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarFlexionInitialProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarFlexionCurrent" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarFlexionCurrentArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarFlexionCurrentProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarFlexionGoal" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarFlexionGoalArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarFlexionGoalProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarLateralFlexionRightHeader" runat="server">
                    <td style="font-weight: bold;">Right Lateral Flexion
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trLumbarLateralFlexionInitialRight" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralFlexionInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralFlexionInitialPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarLateralFlexionCurrentRight" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralFlexionCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralFlexionCurrentPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarLateralFlexionGoalRight" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralFlexionGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralFlexionGoalPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarLateralRotationRightHeader" runat="server">
                    <td style="font-weight: bold;">Right Lateral Rotation
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trLumbarLateralRotationInitialRight" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralRotationInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralRotationInitialPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarLateralRotationCurrentRight" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralRotationCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralRotationCurrentPromRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarLateralRotationGoalRight" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralRotationGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralRotationGoalPromRight"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
        <td></td>
        <td class="ROM-TwoCells">
            <table class="borderTable ROM-table">
                <tr>
                    <td colspan="3" style="border: 0;">&nbsp;
                    </td>
                </tr>
                <tr id="trLumbarExtensionHeader" runat="server">
                    <td style="font-weight: bold;">Extension
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trLumbarExtensionInitial" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarExtensionInitialArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarExtensionInitialProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarExtensionCurrent" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarExtensionCurrentArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarExtensionCurrentProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarExtensionGoal" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarExtensionGoalArom"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarExtensionGoalProm"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarLateralFlexionLeftHeader" runat="server">
                    <td style="font-weight: bold;">Left Lateral Flexion
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trLumbarLateralFlexionInitialLeft" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralFlexionInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralFlexionInitialPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarLateralFlexionCurrentLeft" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralFlexionCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralFlexionCurrentPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarLateralFlexionGoalLeft" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralFlexionGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralFlexionGoalPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarLateralRotationLeftHeader" runat="server">
                    <td style="font-weight: bold;">Left Lateral Rotation
                    </td>
                    <td style="text-align: center; font-weight: bold;">AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">PROM
                    </td>
                </tr>
                <tr id="trLumbarLateralRotationInitialLeft" runat="server">
                    <td>Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralRotationInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralRotationInitialPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarLateralRotationCurrentLeft" runat="server">
                    <td>Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralRotationCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralRotationCurrentPromLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trLumbarLateralRotationGoalLeft" runat="server">
                    <td>Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralRotationGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblLumbarLateralRotationGoalPromLeft"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
<table id="tblRangeOfMotionComments" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">Range of Motion Comments
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblRangeOfMotionComments"></asp:Label>
        </td>
    </tr>
</table>
<table id="tblSpinalStrengthHdr" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">Spinal Strength
        </td>
    </tr>
</table>
<table id="tblSpinalStrength" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">Cervical Strength Comments
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblCervicalStrengthComments"></asp:Label>
        </td>
    </tr>
</table>
<table id="tblTrunkStrength" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">Trunk Strength
        </td>
    </tr>
    <tr id="trTrunkStrengthAbdominals" runat="server">
        <td style="padding-right: 15px;">Abdominals &nbsp;&nbsp;&nbsp;
            <asp:Label runat="server" ID="lblTrunkStrengthAbdominals"></asp:Label>
        </td>
    </tr>
    <tr id="trTrunkStrengthSpinalExtensors" runat="server">
        <td style="padding-right: 15px;">Spinal Extensors &nbsp;&nbsp;&nbsp;
            <asp:Label runat="server" ID="lblTrunkStrengthSpinalExtensors"></asp:Label>
        </td>
    </tr>
</table>

<table id="tblFunctionalCoreAndStrengthComments" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">Functional Core and Strength Comments
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblFunctionalCoreAndStrengthComments"></asp:Label>
        </td>
    </tr>
</table>
<%-- SPINE RANGE OF MOTION END --%>

<%-- SPINE STATIC & REPEATED MOTION TESTING START --%>

<span class="bold" id="H1" runat="server">Static & Repeated Motion Testing</span>

<div id="divCervical" runat="server">
    <strong>Cervical Static and Repeated Motion Testing</strong>
    <table id="tblCervical" class="tblStaticRepeatedMotion" runat="server">
        <tr>
            <td id="tdCervicalInitial" runat="server">
                <table id="tblCervicalInitial" class="tblMotionInitial" runat="server">
                    <tr>
                        <th></th>
                        <th>Initial Symptom Response</th>
                    </tr>
                    <tr id="trCervicalInitialFlexion" runat="server">
                        <td>Flexion</td>
                        <td><asp:Label runat="server" ID="lblCervicalInitialFlexion"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalInitialExtension" runat="server">
                        <td>Extension</td>
                        <td><asp:Label runat="server" ID="lblCervicalInitialExtension"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalInitialRotationRight" runat="server">
                        <td>Rotation Right</td>
                        <td><asp:Label runat="server" ID="lblCervicalInitialRotationRight"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalInitialRotationLeft" runat="server">
                        <td>Rotation Left</td>
                        <td><asp:Label runat="server" ID="lblCervicalInitialRotationLeft"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalInitialSidebendingRight" runat="server">
                        <td>Sidebending Right</td>
                        <td><asp:Label runat="server" ID="lblCervicalInitialSidebendingRight"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalInitialSidebendingLeft" runat="server">
                        <td>Sidebending Left</td>
                        <td><asp:Label runat="server" ID="lblCervicalInitialSidebendingLeft"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalInitialProtraction" runat="server">
                        <td>Protraction</td>
                        <td><asp:Label runat="server" ID="lblCervicalInitialProtraction"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalInitialRetraction" runat="server">
                        <td>Retraction</td>
                        <td><asp:Label runat="server" ID="lblCervicalInitialRetraction"></asp:Label></td>
                    </tr>
                </table>

            </td>
            <td id="tdCervicalRepeated" runat="server">
                <table id="tblCervicalRepeated" class="tblMotionRepeated" runat="server">
                    <tr>
                        <th>Repeated Motion Symptom Response</th>
                        <th># Reps</th>
                    </tr>
                    <tr id="trCervicalRepeatedFlexion" runat="server">
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedFlexion"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedRepsFlexion"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalRepeatedExtension" runat="server">
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedExtension"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedRepsExtension"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalRepeatedRotationRight" runat="server">
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedRotationRight"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedRepsRotationRight"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalRepeatedRotationLeft" runat="server">
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedRotationLeft"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedRepsRotationLeft"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalRepeatedSidebendingRight" runat="server">
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedSidebendingRight"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedRepsSidebendingRight"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalRepeatedSidebendingLeft" runat="server">
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedSidebendingLeft"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedRepsSidebendingLeft"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalRepeatedProtraction" runat="server">
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedProtraction"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedRepsProtraction"></asp:Label></td>
                    </tr>

                    <tr id="trCervicalRepeatedRetraction" runat="server">
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedRetraction"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblCervicalRepeatedRepsRetraction"></asp:Label></td>
                    </tr>
                </table>

            </td>
        </tr>
    </table>
    <div id="divCervicalSrmComments" runat="server">
        <div class="bold">Cervical Static and Repeated Motion Comments</div>
        <asp:Label runat="server" ID="lblCervicalSrmComments"></asp:Label>
    </div>
</div>
<div id="divThoracic" runat="server">
    <strong>Thoracic Static and Repeated Motion Testing</strong>
    <table id="tblThoracic" class="tblStaticRepeatedMotion" runat="server">
        <tr>
            <td id="tdThoracicInitial" runat="server">
                <table id="tblThoracicInitial" class="tblMotionInitial" runat="server">
                    <tr>
                        <th></th>
                        <th>Initial Symptom Response</th>
                    </tr>
                    <tr id="trThoracicInitialFlexion" runat="server">
                        <td>Flexion</td>
                        <td><asp:Label runat="server" ID="lblThoracicInitialFlexion"></asp:Label></td>
                    </tr>

                    <tr id="trThoracicInitialExtension" runat="server">
                        <td>Extension</td>
                        <td><asp:Label runat="server" ID="lblThoracicInitialExtension"></asp:Label></td>
                    </tr>

                    <tr id="trThoracicInitialRotationRight" runat="server">
                        <td>Rotation Right</td>
                        <td><asp:Label runat="server" ID="lblThoracicInitialRotationRight"></asp:Label></td>
                    </tr>

                    <tr id="trThoracicInitialRotationLeft" runat="server">
                        <td>Rotation Left</td>
                        <td><asp:Label runat="server" ID="lblThoracicInitialRotationLeft"></asp:Label></td>
                    </tr>

                    <tr id="trThoracicInitialSidebendingRight" runat="server">
                        <td>Sidebending Right</td>
                        <td><asp:Label runat="server" ID="lblThoracicInitialSidebendingRight"></asp:Label></td>
                    </tr>

                    <tr id="trThoracicInitialSidebendingLeft" runat="server">
                        <td>Sidebending Left</td>
                        <td><asp:Label runat="server" ID="lblThoracicInitialSidebendingLeft"></asp:Label></td>
                    </tr>

                </table>

            </td>
            <td id="tdThoracicRepeated" runat="server">
                <table id="tblThoracicRepeated" class="tblMotionRepeated" runat="server">
                    <tr>
                        <th>Repeated Motion Symptom Response</th>
                        <th># Reps</th>
                    </tr>
                    <tr id="trThoracicRepeatedFlexion" runat="server">
                        <td><asp:Label runat="server" ID="lblThoracicRepeatedFlexion"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblThoracicRepeatedRepsFlexion"></asp:Label></td>
                    </tr>

                    <tr id="trThoracicRepeatedExtension" runat="server">
                        <td><asp:Label runat="server" ID="lblThoracicRepeatedExtension"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblThoracicRepeatedRepsExtension"></asp:Label></td>
                    </tr>

                    <tr id="trThoracicRepeatedRotationRight" runat="server">
                        <td><asp:Label runat="server" ID="lblThoracicRepeatedRotationRight"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblThoracicRepeatedRepsRotationRight"></asp:Label></td>
                    </tr>

                    <tr id="trThoracicRepeatedRotationLeft" runat="server">
                        <td><asp:Label runat="server" ID="lblThoracicRepeatedRotationLeft"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblThoracicRepeatedRepsRotationLeft"></asp:Label></td>
                    </tr>

                    <tr id="trThoracicRepeatedSidebendingRight" runat="server">
                        <td><asp:Label runat="server" ID="lblThoracicRepeatedSidebendingRight"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblThoracicRepeatedRepsSidebendingRight"></asp:Label></td>
                    </tr>

                    <tr id="trThoracicRepeatedSidebendingLeft" runat="server">
                        <td><asp:Label runat="server" ID="lblThoracicRepeatedSidebendingLeft"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblThoracicRepeatedRepsSidebendingLeft"></asp:Label></td>
                    </tr>

                </table>

            </td>
        </tr>
    </table>
    <div id="divThoracicSrmComments" runat="server">
        <div class="bold">Thoracic Static and Repeated Motion Comments</div>
        <asp:Label runat="server" ID="lblThoracicSrmComments"></asp:Label>
    </div>
</div>

<div id="divLumbar" runat="server">
    <strong>Lumbar Static and Repeated Motion Testing</strong>
    <table id="tblLumbar" class="tblStaticRepeatedMotion" runat="server">
        <tr>
            <td id="tdLumbarInitial" runat="server">
                <table id="tblLumbarInitial" class="tblMotionInitial" runat="server">
                    <tr>
                        <th></th>
                        <th>Initial Symptom Response</th>
                    </tr>
                    <tr id="trLumbarInitialStandingFlexion" runat="server">
                        <td>StandingFlexion</td>
                        <td><asp:Label runat="server" ID="lblLumbarInitialStandingFlexion"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarInitialStandingExtension" runat="server">
                        <td>StandingExtension</td>
                        <td><asp:Label runat="server" ID="lblLumbarInitialStandingExtension"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarInitialRotationRight" runat="server">
                        <td>Rotation Right</td>
                        <td><asp:Label runat="server" ID="lblLumbarInitialRotationRight"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarInitialRotationLeft" runat="server">
                        <td>Rotation Left</td>
                        <td><asp:Label runat="server" ID="lblLumbarInitialRotationLeft"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarInitialSidebendingRight" runat="server">
                        <td>Sidebending Right</td>
                        <td><asp:Label runat="server" ID="lblLumbarInitialSidebendingRight"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarInitialSidebendingLeft" runat="server">
                        <td>Sidebending Left</td>
                        <td><asp:Label runat="server" ID="lblLumbarInitialSidebendingLeft"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarInitialSupineFlexion" runat="server">
                        <td>SupineFlexion</td>
                        <td><asp:Label runat="server" ID="lblLumbarInitialSupineFlexion"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarInitialProneExtension" runat="server">
                        <td>ProneExtension</td>
                        <td><asp:Label runat="server" ID="lblLumbarInitialProneExtension"></asp:Label></td>
                    </tr>


                </table>

            </td>
            <td id="tdLumbarRepeated" runat="server">
                <table id="tblLumbarRepeated" class="tblMotionRepeated" runat="server">
                    <tr>
                        <th>Repeated Motion Symptom Response</th>
                        <th># Reps</th>
                    </tr>
                    <tr id="trLumbarRepeatedStandingFlexion" runat="server">
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedStandingFlexion"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedRepsStandingFlexion"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarRepeatedStandingExtension" runat="server">
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedStandingExtension"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedRepsStandingExtension"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarRepeatedRotationRight" runat="server">
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedRotationRight"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedRepsRotationRight"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarRepeatedRotationLeft" runat="server">
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedRotationLeft"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedRepsRotationLeft"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarRepeatedSidebendingRight" runat="server">
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedSidebendingRight"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedRepsSidebendingRight"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarRepeatedSidebendingLeft" runat="server">
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedSidebendingLeft"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedRepsSidebendingLeft"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarRepeatedSupineFlexion" runat="server">
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedSupineFlexion"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedRepsSupineFlexion"></asp:Label></td>
                    </tr>

                    <tr id="trLumbarRepeatedProneExtension" runat="server">
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedProneExtension"></asp:Label></td>
                        <td><asp:Label runat="server" ID="lblLumbarRepeatedRepsProneExtension"></asp:Label></td>
                    </tr>
                </table>

            </td>
        </tr>
    </table>
    <div id="divLumbarSrmComments" runat="server">
        <div class="bold">Lumbar Static and Repeated Motion Comments</div>
        <asp:Label runat="server" ID="lblLumbarSrmComments"></asp:Label>
    </div>
</div>


<%-- SPINE STATIC & REPEATED MOTION TESTING END --%>

<%-- SPINE Mobility Testing START --%>
<span class="bold" id="spanMobilityTesting" runat="server">Spine Mobility Testing</span>
<WoundExpert:SegmentalMobilityTestViewer runat="server" ID="segmentalMobilityTestViewer" />

<span class="bold" id="SpineMotionHeader" runat="server">Spinal Loss of Range of Motion</span>

<table id="tblCervicalLoss" runat="server">
    <tr>
        <td style="width: 5%;"></td>
        <td style="text-align: left;" colspan="2"><b>Cervical Loss of Range of Motion</b></td>
    </tr>
    <tr id="trCerivalFlexion" runat="server">
        <td></td>
        <td style="width: 160px;">Flexion</td>
        <td><asp:Label runat="server" ID="lblCerivalFlexion"></asp:Label></td>
    </tr>
    <tr id="trCerivalExtension" runat="server">
        <td></td>
        <td style="width: 160px;">Extension</td>
        <td><asp:Label runat="server" ID="lblCerivalExtension"></asp:Label></td>
    </tr>
    <tr id="trCerivalRotationRight" runat="server">
        <td></td>
        <td style="width: 160px;">Rotation Right</td>
        <td><asp:Label runat="server" ID="lblCerivalRotationRight"></asp:Label></td>
    </tr>
    <tr id="trCerivalRotationLeft" runat="server">
        <td></td>
        <td style="width: 160px;">Rotation Left</td>
        <td><asp:Label runat="server" ID="lblCerivalRotationLeft"></asp:Label></td>
    </tr>
    <tr id="trCerivalSideRight" runat="server">
        <td></td>
        <td style="width: 160px;">Sidebending Right</td>
        <td><asp:Label runat="server" ID="lblCerivalSideRight"></asp:Label></td>
    </tr>
    <tr id="trCerivalSideLeft" runat="server">
        <td></td>
        <td style="width: 160px;">Sidebending Left</td>
        <td><asp:Label runat="server" ID="lblCerivalSideLeft"></asp:Label></td>
    </tr>
    <tr id="trCerivalProtraction" runat="server">
        <td></td>
        <td style="width: 160px;">Protraction</td>
        <td><asp:Label runat="server" ID="lblCerivalProtraction"></asp:Label></td>
    </tr>
    <tr id="trCerivalRetraction" runat="server">
        <td></td>
        <td style="width: 160px;">Retraction</td>
        <td><asp:Label runat="server" ID="lblCerivalRetraction"></asp:Label></td>
    </tr>
</table>

<table id="tblThoracicLoss" runat="server">
    <tr>
        <td style="width: 5%;"></td>
        <td style="text-align: left;" colspan="2"><b>Thoracic Loss of Range of Motion</b></td>
    </tr>
    <tr id="trThoracicFlexion" runat="server">
        <td></td>
        <td style="width: 160px;">Flexion</td>
        <td><asp:Label runat="server" ID="lblThoracicFlexion"></asp:Label></td>
    </tr>
    <tr id="trThoracicExtension" runat="server">
        <td></td>
        <td style="width: 160px;">Extension</td>
        <td><asp:Label runat="server" ID="lblThoracicExtension"></asp:Label></td>
    </tr>
    <tr id="trThoracicRotationRight" runat="server">
        <td></td>
        <td style="width: 160px;">Rotation Right</td>
        <td><asp:Label runat="server" ID="lblThoracicRotationRight"></asp:Label></td>
    </tr>
    <tr id="trThoracicRotationLeft" runat="server">
        <td></td>
        <td style="width: 160px;">Rotation Left</td>
        <td><asp:Label runat="server" ID="lblThoracicRotationLeft"></asp:Label></td>
    </tr>
    <tr id="trThoracicSideRight" runat="server">
        <td></td>
        <td style="width: 160px;">Sidebending Right</td>
        <td><asp:Label runat="server" ID="lblThoracicSideRight"></asp:Label></td>
    </tr>
    <tr id="trThoracicSideLeft" runat="server">
        <td></td>
        <td style="width: 160px;">Sidebending Left</td>
        <td><asp:Label runat="server" ID="lblThoracicSideLeft"></asp:Label></td>
    </tr>
</table>

<table id="tblLumbarLoss" runat="server">
    <tr>
        <td style="width: 5%;"></td>
        <td style="text-align: left;" colspan="2"><b>Lumbar Loss of Range of Motion</b></td>
    </tr>
    <tr id="trLumbarFlexion" runat="server">
        <td></td>
        <td style="width: 160px;">Flexion</td>
        <td><asp:Label runat="server" ID="lblLumbarFlexion"></asp:Label></td>
    </tr>
    <tr id="trLumbarExtension" runat="server">
        <td></td>
        <td style="width: 160px;">Extension</td>
        <td><asp:Label runat="server" ID="lblLumbarExtension"></asp:Label></td>
    </tr>
    <tr id="trLumbarRotationRight" runat="server">
        <td></td>
        <td style="width: 160px;">Rotation Right</td>
        <td><asp:Label runat="server" ID="lblLumbarRotationRight"></asp:Label></td>
    </tr>
    <tr id="trLumbarRotationLeft" runat="server">
        <td></td>
        <td style="width: 160px;">Rotation Left</td>
        <td><asp:Label runat="server" ID="lblLumbarRotationLeft"></asp:Label></td>
    </tr>
    <tr id="trLumbarSideRight" runat="server">
        <td></td>
        <td style="width: 160px;">Sidebending Right</td>
        <td><asp:Label runat="server" ID="lblLumbarSideRight"></asp:Label></td>
    </tr>
    <tr id="trLumbarSideLeft" runat="server">
        <td></td>
        <td style="width: 160px;">Sidebending Left</td>
        <td><asp:Label runat="server" ID="lblLumbarSideLeft"></asp:Label></td>
    </tr>
    <tr id="trLumbarSideGlideRight" runat="server">
        <td></td>
        <td style="width: 160px;">Side Gliding Right</td>
        <td><asp:Label runat="server" ID="lblLumbarSideGlideRight"></asp:Label></td>
    </tr>
    <tr id="trLumbarSideglideLeft" runat="server">
        <td></td>
        <td style="width: 160px;">Side Gliding Left</td>
        <td><asp:Label runat="server" ID="lblLumbarSideglideLeft"></asp:Label></td>
    </tr>
</table>
<table id="tblMobilityComments" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">Loss of Motion Comments
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblLossofMotionComments"></asp:Label>
        </td>
    </tr>
</table>

<%-- SPINE Mobility Testing END --%>

<%-- SPINE Neuro & Special Tests START --%>

<span class="bold" id="NeuroSpecialTestsHeader" runat="server">Neuro & Special Tests</span>

<div class="section" id="divMyotomes" runat="server">
    <span id="spnMyotomes" runat="server" style="font-weight: bold;">Myotomes</span>
    <asp:Repeater runat="server" ID="rptMyotomes" OnItemDataBound="rptMyotomes_OnItemDataBound">
        <HeaderTemplate>
            <table style="width: 100%;">
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="width: 15%; padding-right: 10px; padding-left: 10px;">
                    <asp:Label runat="server" ID="lblSpinalLevelText"></asp:Label>
                </td>
                <td style="width: 85%;">
                    <asp:Label runat="server" ID="lblResponseText"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>

<div class="section" id="divDermatomes" runat="server">
    <span id="spnDermatomes" runat="server" style="font-weight: bold;">Dermatomes</span>
    <asp:Repeater runat="server" ID="rptDermatomes" OnItemDataBound="rptDermatomes_OnItemDataBound">
        <HeaderTemplate>
            <table style="width: 100%;">
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="width: 15%; padding-right: 10px; padding-left: 10px;">
                    <asp:Label runat="server" ID="lblSpinalLevelText"></asp:Label>
                </td>
                <td style="width: 85%;">
                    <asp:Label runat="server" ID="lblResponseText"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>

<div class="section" id="divDeepTendonReflexes" runat="server">
    <span id="spnDeepTendonReflexes" runat="server" style="font-weight: bold;">Deep Tendon Reflexes</span>

    <asp:Repeater runat="server" ID="rptDeepTendonReflexes" OnItemDataBound="rptDeepTendonReflexes_OnItemDataBound">
        <HeaderTemplate>
            <table style="width: 100%;">
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="width: 20%; padding-right: 10px; padding-left: 10px;">
                    <asp:Label runat="server" ID="lblSpinalLevelText"></asp:Label>
                </td>
                <td style="width: 80%;">
                    <asp:Label runat="server" ID="lblResponseText"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>

    <table id="tblNeurologicComments" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Neurologic Comments
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblNeurologicComments"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div class="section" id="divMedicalConcerns" runat="server">

    <span id="spnMedicalConcerns" runat="server" style="font-weight: bold;">Medical Concerns</span>

    <table id="tblMedicalConcerns" runat="server">
        <tr runat="server" id="trSaddleAnesthesia">
            <td class="medicalConcernsLeftColumn">Saddle Anesthesia
            </td>
            <td class="medicalConcernsRightColumn">
                <asp:Label runat="server" ID="lblSaddleAnesthesia"></asp:Label>
            </td>
        </tr>
        <tr runat="server" id="trBladderIncontinence">
            <td class="medicalConcernsLeftColumn">Bladder incontinence or urgency
            </td>
            <td class="medicalConcernsRightColumn">
                <asp:Label runat="server" ID="lblBladderIncontinence"></asp:Label>
            </td>
        </tr>
        <tr runat="server" id="trBowelIncontinence">
            <td class="medicalConcernsLeftColumn">Bowel incontinence or urgency
            </td>
            <td class="medicalConcernsRightColumn">
                <asp:Label runat="server" ID="lblBowelIncontinence"></asp:Label>
            </td>
        </tr>
        <tr runat="server" id="trPainWorseAtNight">
            <td class="medicalConcernsLeftColumn">Pain worse at night
            </td>
            <td class="medicalConcernsRightColumn">
                <asp:Label runat="server" ID="lblPainWorseAtNight"></asp:Label>
            </td>
        </tr>
        <tr runat="server" id="trUnexplainedWeightLoss">
            <td class="medicalConcernsLeftColumn">Unexplained weight loss
            </td>
            <td class="medicalConcernsRightColumn">
                <asp:Label runat="server" ID="lblUnexplainedWeightLoss"></asp:Label>
            </td>
        </tr>
        <tr runat="server" id="trDifficultySwallowing">
            <td class="medicalConcernsLeftColumn">Difficulty swallowing
            </td>
            <td class="medicalConcernsRightColumn">
                <asp:Label runat="server" ID="lblDifficultySwallowing"></asp:Label>
            </td>
        </tr>
    </table>

    <table id="tblMedicalConcernsComments" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Medical Concerns Comments
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblMedicalConcernsComments"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div class="section" id="divSpecialTests" runat="server">
    <span id="spnSplTests" runat="server" style="font-weight: bold;">Special Tests</span>
    <WoundExpert:SpecialTestsViewer runat="server" ID="specialTestsViewer" />

    <table id="tblSpinalTestingComments" runat="server" style="margin-top: 5px;">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Spinal Testing Comments
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblSpinalTestingComments"></asp:Label>
            </td>
        </tr>
    </table>
</div>
<%-- SPINE Neuro & Special Tests END --%>

