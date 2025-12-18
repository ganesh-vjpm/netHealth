<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_FunctionalGaitAssessmentDocumentViewer" Codebehind="FunctionalGaitAssessmentDocumentViewer.ascx.cs" %>
<style>
    .viewerFunctionalGait .permissionText {
        font-style: italic;
    }

    .viewerFunctionalGait .scoreTable tr td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerFunctionalGait .scoreTable tr td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
        width: 170px;
    }
</style>
<div class="viewerFunctionalGait">
    <table>
        <tr>
            <td style="font-weight: bold;">Functional Gait Assessment Score
            </td>
            <td style="padding-left: 10px; font-weight: bold;">
                <asp:Label runat="server" ID="lblOverallScore"></asp:Label>
                / 30
            </td>
        </tr>
    </table>

    <div id="divWorksheet" runat="server">
        <table class="scoreTable">
            <tr>
                <td>1.</td>
                <td>Gait Level Surface</td>
                <td>
                    <asp:Label runat="server" ID="lblGaitLevelSurface"></asp:Label></td>
            </tr>

            <tr>
                <td>2.</td>
                <td>Change in Gait Speed</td>
                <td>
                    <asp:Label runat="server" ID="lblChangeInGaitSpeed"></asp:Label></td>
            </tr>

            <tr>
                <td>3.</td>
                <td>Gait with Horizontal Head Turns</td>
                <td>
                    <asp:Label runat="server" ID="lblGaitWithHorizontalHeadTurns"></asp:Label></td>
            </tr>

            <tr>
                <td>4.</td>
                <td>Gait with Vertical Head Turns</td>
                <td>
                    <asp:Label runat="server" ID="lblGaitWithVerticalHeadTurns"></asp:Label></td>
            </tr>

            <tr>
                <td>5.</td>
                <td>Gait and Pivot Turn</td>
                <td>
                    <asp:Label runat="server" ID="lblGaitAndPivotTurn"></asp:Label></td>
            </tr>

            <tr>
                <td>6.</td>
                <td>Step over Obstacle</td>
                <td>
                    <asp:Label runat="server" ID="lblStepOverObstacle"></asp:Label></td>
            </tr>

            <tr>
                <td>7.</td>
                <td>Gait with Narrow Base of Support</td>
                <td>
                    <asp:Label runat="server" ID="lblGaitWithNarrowBaseOfSupport"></asp:Label></td>
            </tr>

            <tr>
                <td>8.</td>
                <td>Gait with Eyes Closed</td>
                <td>
                    <asp:Label runat="server" ID="lblGaitWithEyesClosed"></asp:Label></td>
            </tr>

            <tr>
                <td>9.</td>
                <td>Ambulating Backwards</td>
                <td>
                    <asp:Label runat="server" ID="lblAmbulatingBackwards"></asp:Label></td>
            </tr>

            <tr>
                <td>10.</td>
                <td>Steps</td>
                <td>
                    <asp:Label runat="server" ID="lblSteps"></asp:Label></td>
            </tr>

        </table>
        <table style="width: 100%;">
            <tr>
                <td style="text-align: right; font-weight: bold;">Total Score &nbsp;&nbsp; 
            <asp:Label runat="server" ID="lblTotalScore"></asp:Label>
                    / 30
                </td>
            </tr>
        </table>
    </div>

    <table runat="server" id="tblAssistiveDeviceUsedDuringTest">
        <tr>
            <td style="font-weight: bold;">Assistive Device Used During Test
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblAssistiveDeviceUsedDuringTest"></asp:Label>
            </td>
        </tr>
    </table>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">Functional Gait Assessment Comments</span>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblFunctionalGaitAssessmentComments"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        Used with permission from Anne Shumway-Cook
    </div>
</div>
