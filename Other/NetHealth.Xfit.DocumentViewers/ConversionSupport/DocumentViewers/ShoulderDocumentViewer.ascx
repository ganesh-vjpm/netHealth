<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ShoulderDocumentViewer" Codebehind="ShoulderDocumentViewer.ascx.cs" %>
<%@ Register Src="../UserControls/JointObservationOverviewViewer.ascx" TagName="JointObservationOverviewViewer" TagPrefix="WoundExpert" %>
<%@ Register Src="~/UserControls/SpecialTestsViewer.ascx" TagPrefix="WoundExpert" TagName="SpecialTestsViewer" %>

<style>
     .borderTable td {
         border: 1px solid black;
         border-collapse: collapse;
     }
</style>

<%-- SHOULDER: OVERVIEW START --%>

<WoundExpert:JointObservationOverviewViewer ID="jointObservationOverview" runat="server" JointDisplayName="Shoulder" />

<%-- SHOULDER: OVERVIEW END --%>

<%-- SHOULDER: RANGE OF MOTION START --%>
<span class="bold" id="hdrROM" runat="server">Range of Motion/Strength</span>
<table style="padding-top: 5px; width: 100%;">
    <tr>
        <td style="width: 50%; vertical-align: top;" id="tdRightShoulder" runat="server">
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

                <tr id="trAbductionHeaderRight" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Abduction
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
                <tr id="trAbductionInitialRight" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionInitialPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionInitialStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trAbductionCurrentRight" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionCurrentPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionCurrentStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trAbductionGoalRight" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionGoalPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionGoalStrengthRight"></asp:Label>
                    </td>
                </tr>
                
                <tr id="trHorizontalAbductionHeaderRight" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Horizontal Abduction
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
                <tr id="trHorizontalAbductionInitialRight" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionInitialPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionInitialStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trHorizontalAbductionCurrentRight" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionCurrentPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionCurrentStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trHorizontalAbductionGoalRight" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionGoalPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionGoalStrengthRight"></asp:Label>
                    </td>
                </tr>
                
                <tr id="trHorizontalAdductionHeaderRight" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Horizontal Adduction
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
                <tr id="trHorizontalAdductionInitialRight" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionInitialPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionInitialStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trHorizontalAdductionCurrentRight" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionCurrentPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionCurrentStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trHorizontalAdductionGoalRight" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionGoalPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionGoalStrengthRight"></asp:Label>
                    </td>
                </tr>

                <tr id="trInternalRotationHeaderRight" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Internal Rotation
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
                <tr id="trInternalRotationInitialRight" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationInitialPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationInitialStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trInternalRotationCurrentRight" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationCurrentPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationCurrentStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trInternalRotationGoalRight" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationGoalPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationGoalStrengthRight"></asp:Label>
                    </td>
                </tr>

                <tr id="trExternalRotationHeaderRight" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        External Rotation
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
                <tr id="trExternalRotationInitialRight" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationInitialPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationInitialStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trExternalRotationCurrentRight" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationCurrentPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationCurrentStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trExternalRotationGoalRight" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationGoalPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationGoalStrengthRight"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
        <td style="width: 50%; vertical-align: top;" id="tdLeftShoulder" runat="server">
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

                <tr id="trAbductionHeaderLeft" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Abduction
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
                <tr id="trAbductionInitialLeft" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionInitialPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionInitialStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trAbductionCurrentLeft" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionCurrentPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionCurrentStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trAbductionGoalLeft" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionGoalPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblAbductionGoalStrengthLeft"></asp:Label>
                    </td>
                </tr>
                
                <tr id="trHorizontalAbductionHeaderLeft" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Horizontal Abduction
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
                <tr id="trHorizontalAbductionInitialLeft" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionInitialPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionInitialStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trHorizontalAbductionCurrentLeft" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionCurrentPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionCurrentStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trHorizontalAbductionGoalLeft" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionGoalPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAbductionGoalStrengthLeft"></asp:Label>
                    </td>
                </tr>
                
                <tr id="trHorizontalAdductionHeaderLeft" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Horizontal Adduction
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
                <tr id="trHorizontalAdductionInitialLeft" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionInitialPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionInitialStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trHorizontalAdductionCurrentLeft" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionCurrentPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionCurrentStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trHorizontalAdductionGoalLeft" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionGoalPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblHorizontalAdductionGoalStrengthLeft"></asp:Label>
                    </td>
                </tr>

                <tr id="trInternalRotationHeaderLeft" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Internal Rotation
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
                <tr id="trInternalRotationInitialLeft" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationInitialPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationInitialStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trInternalRotationCurrentLeft" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationCurrentPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationCurrentStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trInternalRotationGoalLeft" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationGoalPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblInternalRotationGoalStrengthLeft"></asp:Label>
                    </td>
                </tr>

                <tr id="trExternalRotationHeaderLeft" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        External Rotation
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
                <tr id="trExternalRotationInitialLeft" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationInitialPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationInitialStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trExternalRotationCurrentLeft" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationCurrentPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationCurrentStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trExternalRotationGoalLeft" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationGoalPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblExternalRotationGoalStrengthLeft"></asp:Label>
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

<%-- SHOULDER: RANGE OF MOTION END --%>

<%-- SHOULDER: EDEMA & SPECIAL TESTS START --%>
<span class="bold" id="hdrEdema" runat="server">Special Tests</span>
<WoundExpert:SpecialTestsViewer runat="server" ID="specialTestsViewer" />

<%-- SHOULDER: EDEMA & SPECIAL TESTS END --%>
