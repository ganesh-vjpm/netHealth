<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_WristDocumentViewer" Codebehind="WristDocumentViewer.ascx.cs" %>
<%@ Register Src="../UserControls/JointObservationOverviewViewer.ascx" TagName="JointObservationOverviewViewer" TagPrefix="WoundExpert" %>
<%@ Register Src="~/UserControls/SpecialTestsViewer.ascx" TagPrefix="WoundExpert" TagName="SpecialTestsViewer" %>

<style>
     .borderTable td {
         border: 1px solid black;
         border-collapse: collapse;
     }
</style>

<%-- WRIST: OVERVIEW START --%>

<WoundExpert:JointObservationOverviewViewer ID="jointObservationOverview" runat="server" JointDisplayName="Wrist" />

<%-- WRIST: OVERVIEW END --%>

<%-- WRIST: RANGE OF MOTION START --%>
<span class="bold" id="hdrROM" runat="server">Range of Motion/Strength</span>
<table style="width: 100%;">
    <tr>
        <td style="width: 50%; vertical-align: top;" id="tdRightWrist" runat="server">
            <table class="borderTable" style="border-collapse: collapse; width: 90%;">
                <tr id="trRightHeader" runat="server">
                    <td colspan="4" style="border: 0;">
                        <b>RIGHT</b>
                    </td>
                </tr>
                <tr id="trFlexionHeaderRight" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Flexion
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        PROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        Strength
                    </td>
                </tr>
                <tr id="trFlexionInitialRight" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionInitialPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionInitialStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trFlexionCurrentRight" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionCurrentPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionCurrentStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trFlexionGoalRight" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionGoalPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionGoalStrengthRight"></asp:Label>
                    </td>
                </tr>
                
                <tr id="trExtensionHeaderRight" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Extension
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        PROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        Strength
                    </td>
                </tr>
                <tr id="trExtensionInitialRight" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionInitialPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionInitialStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trExtensionCurrentRight" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionCurrentPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionCurrentStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trExtensionGoalRight" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionGoalPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionGoalStrengthRight"></asp:Label>
                    </td>
                </tr>

                <tr id="trUlnarDeviationHeaderRight" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Ulnar Deviation
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        PROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        Strength
                    </td>
                </tr>
                <tr id="trUlnarDeviationInitialRight" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationInitialPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationInitialStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trUlnarDeviationCurrentRight" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationCurrentPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationCurrentStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trUlnarDeviationGoalRight" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationGoalPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationGoalStrengthRight"></asp:Label>
                    </td>
                </tr>
                
                <tr id="trRadialDeviationHeaderRight" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Radial Deviation
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        PROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        Strength
                    </td>
                </tr>
                <tr id="trRadialDeviationInitialRight" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationInitialPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationInitialStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trRadialDeviationCurrentRight" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationCurrentPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationCurrentStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trRadialDeviationGoalRight" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationGoalPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationGoalStrengthRight"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
        <td style="width: 50%; vertical-align: top;" id="tdLeftWrist" runat="server">
            <table class="borderTable" style="border-collapse: collapse; width: 90%;">
                <tr id="trLeftHeader" runat="server">
                    <td colspan="4" style="border: 0;">
                        <b>LEFT</b>
                    </td>
                </tr>
                <tr id="trFlexionHeaderLeft" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Flexion
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        PROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        Strength
                    </td>
                </tr>
                <tr id="trFlexionInitialLeft" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionInitialPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionInitialStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trFlexionCurrentLeft" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionCurrentPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionCurrentStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trFlexionGoalLeft" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionGoalPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionGoalStrengthLeft"></asp:Label>
                    </td>
                </tr>
                
                <tr id="trExtensionHeaderLeft" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Extension
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        PROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        Strength
                    </td>
                </tr>
                <tr id="trExtensionInitialLeft" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionInitialPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionInitialStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trExtensionCurrentLeft" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionCurrentPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionCurrentStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trExtensionGoalLeft" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionGoalPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionGoalStrengthLeft"></asp:Label>
                    </td>
                </tr>

                <tr id="trUlnarDeviationHeaderLeft" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Ulnar Deviation
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        PROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        Strength
                    </td>
                </tr>
                <tr id="trUlnarDeviationInitialLeft" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationInitialPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationInitialStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trUlnarDeviationCurrentLeft" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationCurrentPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationCurrentStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trUlnarDeviationGoalLeft" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationGoalPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblUlnarDeviationGoalStrengthLeft"></asp:Label>
                    </td>
                </tr>
                
                <tr id="trRadialDeviationHeaderLeft" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Radial Deviation
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        AROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        PROM
                    </td>
                    <td style="text-align: center; font-weight: bold;">
                        Strength
                    </td>
                </tr>
                <tr id="trRadialDeviationInitialLeft" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationInitialPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationInitialStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trRadialDeviationCurrentLeft" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationCurrentPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationCurrentStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trRadialDeviationGoalLeft" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationGoalPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRadialDeviationGoalStrengthLeft"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>

<table id="tblRangeOfMotionComments" runat="server">
    <tr>
        <td style="padding-right: 5px;">
            <b>Range of Motion and Strength Comments</b>
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblRangeOfMotionComments"></asp:Label>
        </td>
    </tr>
</table>

<%-- WRIST: RANGE OF MOTION END --%>

<%-- WRIST: EDEMA & SPECIAL TESTS START --%>
<span class="bold" id="hdrEdema" runat="server">Special Tests</span>
<WoundExpert:SpecialTestsViewer runat="server" ID="specialTestsViewer" />

<%-- WRIST: EDEMA & SPECIAL TESTS END --%>
