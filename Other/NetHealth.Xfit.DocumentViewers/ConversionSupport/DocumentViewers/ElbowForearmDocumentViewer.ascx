<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ElbowForearmDocumentViewer" Codebehind="ElbowForearmDocumentViewer.ascx.cs" %>
<%@ Register Src="../UserControls/JointObservationOverviewViewer.ascx" TagName="JointObservationOverviewViewer" TagPrefix="WoundExpert" %>
<%@ Register Src="~/UserControls/SpecialTestsViewer.ascx" TagPrefix="WoundExpert" TagName="SpecialTestsViewer" %>

<style>
     .borderTable td {
         border: 1px solid black;
         border-collapse: collapse;
     }
</style>

<%-- ELBOW/FOREARM: OVERVIEW START --%>

<WoundExpert:JointObservationOverviewViewer ID="jointObservationOverview" runat="server" JointDisplayName="Elbow/Forearm" />

<%-- ELBOW/FOREARM: OVERVIEW END --%>

<%-- ELBOW/FOREARM: RANGE OF MOTION START --%>
<span class="bold" id="hdrROM" runat="server">Range of Motion/Strength</span>

<table id="tblROM" runat="server" style="width: 100%;">
    <tr>
        <td style="width: 50%; vertical-align: top;" id="tdRightElbowForearm" runat="server">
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

                <tr id="trSupinationHeaderRight" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Supination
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
                <tr id="trSupinationInitialRight" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationInitialPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationInitialStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trSupinationCurrentRight" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationCurrentPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationCurrentStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trSupinationGoalRight" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationGoalPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationGoalStrengthRight"></asp:Label>
                    </td>
                </tr>
                
                <tr id="trPronationHeaderRight" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Pronation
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
                <tr id="trPronationInitialRight" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationInitialAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationInitialPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationInitialStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trPronationCurrentRight" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationCurrentAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationCurrentPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationCurrentStrengthRight"></asp:Label>
                    </td>
                </tr>
                <tr id="trPronationGoalRight" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationGoalAromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationGoalPromRight"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationGoalStrengthRight"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
        <td style="width: 50%; vertical-align: top;" id="tdLeftElbowForearm" runat="server">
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

                <tr id="trSupinationHeaderLeft" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Supination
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
                <tr id="trSupinationInitialLeft" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationInitialPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationInitialStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trSupinationCurrentLeft" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationCurrentPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationCurrentStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trSupinationGoalLeft" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationGoalPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblSupinationGoalStrengthLeft"></asp:Label>
                    </td>
                </tr>
                
                <tr id="trPronationHeaderLeft" runat="server">
                    <td style="text-align: center; font-weight: bold;">
                        Pronation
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
                <tr id="trPronationInitialLeft" runat="server">
                    <td>
                        Initial
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationInitialAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationInitialPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationInitialStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trPronationCurrentLeft" runat="server">
                    <td>
                        Current
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationCurrentAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationCurrentPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationCurrentStrengthLeft"></asp:Label>
                    </td>
                </tr>
                <tr id="trPronationGoalLeft" runat="server">
                    <td>
                        Goal
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationGoalAromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationGoalPromLeft"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblPronationGoalStrengthLeft"></asp:Label>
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

<%-- ELBOW/FOREARM: RANGE OF MOTION END --%>

<%-- ELBOW/FOREARM: EDEMA & SPECIAL TESTS START --%>
<span class="bold" id="hdrEdema" runat="server">Special Tests</span>
<WoundExpert:SpecialTestsViewer runat="server" ID="specialTestsViewer" />

<%-- ELBOW/FOREARM: EDEMA & SPECIAL TESTS END --%>
