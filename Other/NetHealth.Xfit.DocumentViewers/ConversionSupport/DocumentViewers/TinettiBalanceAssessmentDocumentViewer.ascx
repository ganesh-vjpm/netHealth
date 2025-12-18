<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_TinettiBalanceAssessmentDocumentViewer" Codebehind="TinettiBalanceAssessmentDocumentViewer.ascx.cs" %>
<style>
    .tinettiBalanceTable tr td {
        padding-bottom: 5px !important;
    }

    td .radioCell {
        width: 3%;
        vertical-align: top;
    }

    td .tinettiBalanceQuestionCell {
        width: 97%;
    }

    .tinettiBalance .permissionText {
        font-style: italic;
    }

    .tinettiBalance .scoreTable {
        width: 100%;
        max-width: 100%;
    }

    .tinettiBalance .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
        max-width: 30px;
    }

    .tinettiBalance .scoreTable > tbody > tr > td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
        max-width: 210px;
    }

    .tinettiBalance .scoreSummary {
        font-weight: bold;
        max-width: 100%;
        text-align: center;
    }

    .tinettiBalance .scoreSummary tbody > tr > td:nth-child(1) {
        max-width: 120px;
    }

    .tinettiBalance .scoreSummary tbody > tr > td:nth-child(3) {
        max-width: 280px;
    }

    .tinettiBalance div.subSection {
        border-bottom: 1px solid black;
        margin-bottom: 5px;
    }

    .tinettiBalance td.subSection {
        font-weight: bold;
        font-style: italic;
    }
</style>

<div class="tinettiBalance">
    <table class="scoreSummary">
        <tr>
            <td>Balance Score</td>
            <td>Gait Score</td>
            <td>Tinetti Balance Assessment Tool Score</td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblBalanceOverallScore"></asp:Label>
                / 16

            </td>
            <td>
                <asp:Label runat="server" ID="lblGaitOverallScore"></asp:Label>
                / 12

            </td>
            <td>
                <asp:Label runat="server" ID="lblOverallScore"></asp:Label>
                / 28
            </td>
        </tr>
    </table>

    <div id="divWorksheet" runat="server">
        <div class="subSection">
            <table style="width: 100%; padding-bottom: 0;">
                <tr>
                    <td class="subSection">Balance Section (Patient is seated in a hard, armless chair)
                    </td>
                    <td style="text-align: right; font-weight: bold;">Balance Score &nbsp;&nbsp; 
                        <asp:Label runat="server" ID="lblBalanceScore"></asp:Label>/ 16
                    </td>
                </tr>
            </table>
        </div>
        <table class="scoreTable">
            <tr>
                <td>1.</td>
                <td>Sitting Balance</td>
                <td>
                    <asp:Label ID="lblSittingBalance" runat="server" /></td>
            </tr>

            <tr>
                <td>2.</td>
                <td>Rises from Chair</td>
                <td>
                    <asp:Label ID="lblRisesFromChair" runat="server" /></td>
            </tr>

            <tr>
                <td>3.</td>
                <td>Attempts to Rise</td>
                <td>
                    <asp:Label ID="lblAttemptsToRise" runat="server" /></td>
            </tr>

            <tr>
                <td>4.</td>
                <td>Immediate Standing Balance</td>
                <td>
                    <asp:Label ID="lblImmediateStandingBalance" runat="server" /></td>
            </tr>

            <tr>
                <td>5.</td>
                <td>Standing Balance</td>
                <td>
                    <asp:Label ID="lblStandingBalance" runat="server" /></td>
            </tr>

            <tr>
                <td>6.</td>
                <td>Nudged</td>
                <td>
                    <asp:Label ID="lblNudged" runat="server" /></td>
            </tr>

            <tr>
                <td>7.</td>
                <td>Eyes Closed</td>
                <td>
                    <asp:Label ID="lblEyesClosed" runat="server" /></td>
            </tr>

            <tr>
                <td>8.</td>
                <td>Turning 360 Degrees</td>
                <td>
                    <div>
                        <asp:Label ID="lblTurn360DegreesA" runat="server" />
                    </div>
                    <div>
                        <asp:Label ID="lblTurn360DegreesB" runat="server" />
                    </div>
                </td>
            </tr>

            <tr>
                <td>9.</td>
                <td>Sitting Down</td>
                <td>
                    <asp:Label ID="lblSittingDown" runat="server" /></td>
            </tr>


        </table>

        <div class="subSection">
            <table style="width: 100%; padding-bottom: 0;">
                <tr>
                    <td class="subSection">Gait Section (Patient stands with therapist, walks across room (+/- aids),
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td class="subSection">first at usual pace, then at rapid pace.)
                    </td>
                    <td style="text-align: right; font-weight: bold;">Gait Score &nbsp;&nbsp; 
                        <asp:Label runat="server" ID="lblGaitScore"></asp:Label>/ 12
                    </td>
                </tr>
            </table>
        </div>
        <table class="scoreTable">
            <tr>
                <td>10.</td>
                <td>Initiation of Gait</td>
                <td>
                    <asp:Label ID="lblInitiationOfGait" runat="server" /></td>
            </tr>

            <tr>
                <td style="padding-bottom: 0;">11.</td>
                <td style="padding-bottom: 0;">Step Length and Height</td>
            </tr>

            <tr>
                <td></td>
                <td>
                    <div style="margin-left: 15px;">a. Right Foot Swing</div>
                </td>
                <td>
                    <div>
                        <asp:Label ID="lblStepLengthAndHeightRight1" runat="server" />
                    </div>
                    <div>
                        <asp:Label ID="lblStepLengthAndHeightRight2" runat="server" />
                    </div>
                </td>
            </tr>

            <tr>
                <td></td>
                <td>
                    <div style="margin-left: 15px;">b. Left Foot Swing</div>
                </td>
                <td>
                    <div>
                        <asp:Label ID="lblStepLengthAndHeightLeft1" runat="server" />
                    </div>
                    <div>
                        <asp:Label ID="lblStepLengthAndHeightLeft2" runat="server" />
                    </div>
                </td>
            </tr>

            <tr>
                <td>12.</td>
                <td>Step Symmetry</td>
                <td>
                    <asp:Label ID="lblStepSymmetry" runat="server" /></td>
            </tr>

            <tr>
                <td>13.</td>
                <td>Step Continuity</td>
                <td>
                    <asp:Label ID="lblStepContinuity" runat="server" /></td>
            </tr>

            <tr>
                <td>14.</td>
                <td>Path</td>
                <td>
                    <asp:Label ID="lblPath" runat="server" /></td>
            </tr>

            <tr>
                <td>15.</td>
                <td>Trunk</td>
                <td>
                    <asp:Label ID="lblTrunk" runat="server" /></td>
            </tr>

            <tr>
                <td>16.</td>
                <td>Walking Stance</td>
                <td>
                    <asp:Label ID="lblWalkingStance" runat="server" /></td>
            </tr>

        </table>

        <table style="width: 100%;">
            <tr>
                <td style="text-align: right; font-weight: bold;">Tinetti Balance Assessment Tool Score &nbsp;&nbsp; 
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
                <asp:Label runat="server" ID="lblAssistiveDeviceUsed"></asp:Label>
            </td>
        </tr>
    </table>

    <table runat="server" id="tblComments">
        <tr>
            <td style="font-weight: bold; padding-right: 10px">Tinetti Balance Scale Comments
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblTinettiBalanceScaleComments"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        Used with permission from Mary E. Tinetti, MD
    </div>

</div>
