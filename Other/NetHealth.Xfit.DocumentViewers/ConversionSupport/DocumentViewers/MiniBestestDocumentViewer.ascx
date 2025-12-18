<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_MiniBESTestDocumentViewer" Codebehind="MiniBESTestDocumentViewer.ascx.cs" %>
<style>
    .viewerMiniBest .permissionText {
        font-style: italic;
    }

    .viewerMiniBest .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerMiniBest .scoreTable > tbody > tr > td:nth-child(2) {
        padding-right: 10px;
        max-width: 190px;
    }

    .viewerMiniBest .subScore {
        font-weight: bold !important;
        text-align: left !important;
        font-style: italic !important;
        border-bottom: 1px solid black !important;
    }
</style>

<div class="viewerMiniBest">
    <table>
        <tr>
            <td style="font-weight: bold;">Mini BESTest of DYNAMIC BALANCE Score 
            </td>
            <td style="padding-left: 10px; font-weight: bold;">
                <asp:Label runat="server" ID="lblOverallScore"></asp:Label>
                / 28
            </td>
        </tr>
    </table>

    <div id="divWorksheet" runat="server">
        <table class="scoreTable" style="width: 100%">
            <%-- ANTICIPATORY --%>
            <tr>
                <td colspan="3" class="subScore">ANTICIPATORY
            <span style="float: right;">Sub Score &nbsp; &nbsp;  
                <asp:Label runat="server" ID="lblAnticipatorySubScore"></asp:Label>
                / 6</span>
                </td>
            </tr>

            <tr>
                <td>1.</td>
                <td>Sit to Stand</td>
                <td>
                    <asp:Label runat="server" ID="lblSitToStand"></asp:Label></td>
            </tr>

            <tr>
                <td>2.</td>
                <td>Rise to Toes</td>
                <td>
                    <asp:Label runat="server" ID="lblRiseToToes"></asp:Label></td>
            </tr>

            <tr>
                <td>3.</td>
                <td>Stand on Left Leg</td>
                <td>
                    <asp:Label runat="server" ID="lblStandOnLeftLeg"></asp:Label>
                    <asp:Label runat="server" ID="lblStandOnLeftLegTrial"></asp:Label>
                </td>
            </tr>

            <tr>
                <td></td>
                <td>Stand on Right Leg</td>
                <td>
                    <asp:Label runat="server" ID="lblStandOnRightLeg"></asp:Label>
                    <asp:Label runat="server" ID="lblStandOnRightLegTrial"></asp:Label>
                </td>
            </tr>

            <%-- REACTIVE POSTURAL CONTROL --%>
            <tr>
                <td colspan="3" class="subScore">REACTIVE POSTURAL CONTROL
            <span style="float: right;">Sub Score &nbsp; &nbsp;  
                <asp:Label runat="server" ID="lblReactivePosturalControlSubScore"></asp:Label>
                / 6</span>
                </td>
            </tr>

            <tr>
                <td>4.</td>
                <td>Compensatory Stepping Correction - Forward</td>
                <td>
                    <asp:Label runat="server" ID="lblCompensatorySteppingCorrectionForward"></asp:Label></td>
            </tr>

            <tr>
                <td>5.</td>
                <td>Compensatory Stepping Correction - Backward</td>
                <td>
                    <asp:Label runat="server" ID="lblCompensatorySteppingCorrectionBackward"></asp:Label></td>
            </tr>

            <tr>
                <td>6.</td>
                <td>Compensatory Stepping Correction - Lateral Left</td>
                <td>
                    <asp:Label runat="server" ID="lblCompensatorySteppingCorrectionLateralLeft"></asp:Label></td>
            </tr>

            <tr>
                <td></td>
                <td>Compensatory Stepping Correction - Lateral Right</td>
                <td>
                    <asp:Label runat="server" ID="lblCompensatorySteppingCorrectionLateralRight"></asp:Label></td>
            </tr>

            <%-- SENSORY ORIENTATION --%>
            <tr>
                <td colspan="3" class="subScore">SENSORY ORIENTATION
            <span style="float: right;">Sub Score &nbsp; &nbsp;  
                <asp:Label runat="server" ID="lblSensoryOrientationSubScore"></asp:Label>
                / 6</span>
                </td>
            </tr>

            <tr>
                <td>7.</td>
                <td>Stance (Feet Together); Eyes Open, Firm Surface</td>
                <td>
                    <asp:Label runat="server" ID="lblEyesOpenFirmSurface"></asp:Label>
                    <asp:Label runat="server" ID="lblEyesOpenFirmSurfaceTime"></asp:Label>
                </td>
            </tr>

            <tr>
                <td>8.</td>
                <td>Stance (Feet Together); Eyes Closed, Firm Surface</td>
                <td>
                    <asp:Label runat="server" ID="lblEyesClosedFirmSurface"></asp:Label>
                    <asp:Label runat="server" ID="lblEyesClosedFirmSurfaceTime"></asp:Label>
                </td>
            </tr>

            <tr>
                <td>9.</td>
                <td>Incline - Eyes Closed</td>
                <td>
                    <asp:Label runat="server" ID="lblInclineEyesClosed"></asp:Label>
                    <asp:Label runat="server" ID="lblInclineEyesClosedTime"></asp:Label>
                </td>
            </tr>

            <%-- DYNAMIC GAIT --%>
            <tr>
                <td colspan="3" class="subScore">DYNAMIC GAIT
            <span style="float: right;">Sub Score &nbsp; &nbsp;  
                <asp:Label runat="server" ID="lblDynamicGaitSubScore"></asp:Label>
                / 10</span>
                </td>
            </tr>

            <tr>
                <td>10.</td>
                <td>Change in Gait Speed</td>
                <td>
                    <asp:Label runat="server" ID="lblChangeInGaitSpeed"></asp:Label></td>
            </tr>

            <tr>
                <td>11.</td>
                <td>Walking with Head Turns - Horizontal</td>
                <td>
                    <asp:Label runat="server" ID="lblWalkingWithHeadTurnsHorizontal"></asp:Label></td>
            </tr>

            <tr>
                <td>12.</td>
                <td>Walk with Pivot Turns</td>
                <td>
                    <asp:Label runat="server" ID="lblWalkWithPivotTurns"></asp:Label></td>
            </tr>

            <tr>
                <td>13.</td>
                <td>Steps over Obstacles</td>
                <td>
                    <asp:Label runat="server" ID="lblStepsOverObstacles"></asp:Label></td>
            </tr>

            <tr>
                <td>14.</td>
                <td>Timed Up & Go with Dual Task [3 Meter Walk]</td>
                <td>
                    <asp:Label runat="server" ID="lblTimedUpandGowithDualTasks"></asp:Label></td>
            </tr>

        </table>
        <table style="width: 100%">
            <tr>
                <td style="text-align: right; font-weight: bold; font-style: italic">Total Score &nbsp; &nbsp; 
                <asp:Label runat="server" ID="lblTotalScore"></asp:Label>
                    / 28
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
                <span style="font-weight: bold; padding-right: 10px">Mini-BESTest Comments</span>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblBesComments"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        Used with permission from Faye Horak, PHD, PT
    </div>

</div>
