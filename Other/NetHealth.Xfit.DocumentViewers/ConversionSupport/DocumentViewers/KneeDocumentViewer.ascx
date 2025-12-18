<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_KneeDocumentViewer" Codebehind="KneeDocumentViewer.ascx.cs" %>
<%@ Register Src="~/UserControls/JointObservationOverviewViewer.ascx" TagPrefix="WoundExpert" TagName="JointObservationOverviewViewer" %>
<%@ Register Src="~/UserControls/SpecialTestsViewer.ascx" TagPrefix="WoundExpert" TagName="SpecialTestsViewer" %>


<style>
    .borderTable td {
        border: 1px solid black;
        border-collapse: collapse;
    }
</style>

<WoundExpert:JointObservationOverviewViewer runat="server" ID="jointObservationOverview" JointDisplayName="Knee" />

<span class="bold" id="hdrROM" runat="server">Range of Motion/Strength</span>

<table id="tblStrength" runat="server" style="width: 100%;">
    <tr>
        <td id="tdRight" runat="server" style="width:50%;"><b>
            <asp:Label runat="server" ID="lblRight"></asp:Label></b></td>
        <td id="tdLeft" runat="server" style="width:50%;"><b>
            <asp:Label runat="server" ID="lblLeft"></asp:Label></b></td>
    </tr>
    <tr>
        <td id="tdFlexionRight" runat="server" style="border: 0; vertical-align: top; width:50%;">
            <table id="tblFlexionRight" runat="server" class="borderTable" style="border-collapse: collapse;width: 90%;">
                <tr id="trFlexionRight" runat="server" style="border: 0; text-align: center; font-weight: bolder;">
                    <td>&nbsp;Flexion&nbsp;</td>
                    <td>&nbsp;AROM&nbsp;</td>
                    <td>&nbsp;PROM&nbsp;</td>
                    <td>&nbsp;Strength&nbsp;</td>
                </tr>
                <tr id="trFlexionRightInitial" runat="server">
                    <td>Initial</td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionRightInitialArom"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionRightInitialProm"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionRightInitialStrength"></asp:Label></td>
                </tr>
                <tr id="trFlexionRightCurrent" runat="server">
                    <td>Current</td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionRightCurrentArom"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionRightCurrentProm"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionRightCurrentStrength"></asp:Label></td>
                </tr>
                <tr id="trFlexionRightGoal" runat="server">
                    <td>Goal</td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionRightGoalArom"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionRightGoalProm"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionRightGoalStrength"></asp:Label></td>
                </tr>
                <tr id="trExtensionRight" runat="server" style="border: 0; text-align: center; font-weight: bolder;">
                    <td>&nbsp;Extension&nbsp;</td>
                    <td>&nbsp;AROM&nbsp;</td>
                    <td>&nbsp;PROM&nbsp;</td>
                    <td>&nbsp;Strength&nbsp;</td>
                </tr>
                <tr id="trExtensionRightInitial" runat="server">
                    <td>Initial</td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionRightInitialArom"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionRightInitialProm"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionRightInitialStrength"></asp:Label></td>
                </tr>
                <tr id="trExtensionRightCurrent" runat="server">
                    <td>Current</td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionRightCurrentArom"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionRightCurrentProm"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionRightCurrentStrength"></asp:Label></td>
                </tr>
                <tr id="trExtensionRightGoal" runat="server">
                    <td>Goal</td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionRightGoalArom"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionRightGoalProm"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionRightGoalStrength"></asp:Label></td>
                </tr>
            </table>
        </td>
        <td id="tdFlexionLeft" runat="server" style="border: 0; vertical-align: top; width:50%;">
            <table id="tblFlexionLeft" runat="server" class="borderTable" style="border-collapse: collapse; width: 90%;">
                <tr id="trFlexionLeft" runat="server" style="border: 0; text-align: center; font-weight: bolder;">
                    <td>&nbsp;Flexion&nbsp;</td>
                    <td>&nbsp;AROM&nbsp;</td>
                    <td>&nbsp;PROM&nbsp;</td>
                    <td>&nbsp;Strength&nbsp;</td>
                </tr>
                <tr id="trFlexionLeftInitial" runat="server">
                    <td>Initial</td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionLeftInitialArom"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionLeftInitialProm"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionLeftInitialStrength"></asp:Label></td>
                </tr>
                <tr id="trFlexionLeftCurrent" runat="server">
                    <td>Current</td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionLeftCurrentArom"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionLeftCurrentProm"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionLeftCurrentStrength"></asp:Label></td>
                </tr>
                <tr id="trFlexionLeftGoal" runat="server">
                    <td>Goal</td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionLeftGoalArom"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionLeftGoalProm"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFlexionLeftGoalStrength"></asp:Label></td>
                </tr>
                <tr id="trExtensionLeft" runat="server" style="border: 0; text-align: center; font-weight: bolder;">
                    <td>&nbsp;Extension&nbsp;</td>
                    <td>&nbsp;AROM&nbsp;</td>
                    <td>&nbsp;PROM&nbsp;</td>
                    <td>&nbsp;Strength&nbsp;</td>
                </tr>
                <tr id="trExtensionLeftInitial" runat="server">
                    <td>Initial</td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionLeftInitialArom"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionLeftInitialProm"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionLeftInitialStrength"></asp:Label></td>
                </tr>
                <tr id="trExtensionLeftCurrent" runat="server">
                    <td>Current</td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionLeftCurrentArom"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionLeftCurrentProm"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionLeftCurrentStrength"></asp:Label></td>
                </tr>
                <tr id="trExtensionLeftGoal" runat="server">
                    <td>Goal</td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionLeftGoalArom"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionLeftGoalProm"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblExtensionLeftGoalStrength"></asp:Label></td>
                </tr>
            </table>
        </td>
    </tr>
    <tr></tr>
    <tr></tr>
    <tr>
        <td id="tdExtensionRight" runat="server" style="border: 0; vertical-align: top;"></td>
        <td style="width: 5%;"></td>
        <td id="tdExtensionLeft" runat="server" style="border: 0; vertical-align: top;"></td>
    </tr>
</table>
<div id="divStrengthComments" runat="server">
    <label>
        <span><strong>Range of Motion and Strength Comments</strong></span><br />
        <asp:Label runat="server" ID="lblStrengthComments"></asp:Label>
    </label>
</div>
<span class="bold" id="hdrEdema" runat="server">Special Tests</span>
<WoundExpert:SpecialTestsViewer runat="server" ID="specialTestsViewer" />
