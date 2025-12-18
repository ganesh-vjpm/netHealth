<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_BergBalanceTestDocumentViewer" Codebehind="BergBalanceTestDocumentViewer.ascx.cs" %>
<style>
    .viewerBergBalance .permissionText {
        font-style: italic;
    }

    .viewerBergBalance .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerBergBalance .scoreTable > tbody > tr > td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
        width: 40%;        
    }
</style>

<div class="viewerBergBalance">
    <table>
        <tr>
            <td style="font-weight: bold;">Berg Balance Assessment Score
            </td>
            <td style="padding-left: 10px; font-weight: bold;">
                <asp:Label runat="server" ID="lblOverallScore"></asp:Label>
                / 56
            </td>
        </tr>
    </table>

    <div id="divWorksheet" runat="server">
        <table class="scoreTable">
            <tr>
                <td>1.</td>
                <td>Sitting to Standing</td>
                <td>
                    <asp:Label runat="server" ID="lblSittingToStanding"></asp:Label></td>
            </tr>

            <tr>
                <td>2.</td>
                <td>Standing Unsupported</td>
                <td>
                    <asp:Label runat="server" ID="lblStandingUnsupported"></asp:Label></td>
            </tr>

            <tr>
                <td>3.</td>
                <td>Sitting with Back Unsupported but Feet Supported on the Floor or on a Stool</td>
                <td>
                    <asp:Label runat="server" ID="lblSittingBackUnsupportedFeetSupported"></asp:Label></td>
            </tr>

            <tr>
                <td>4.</td>
                <td>Standing to Sitting</td>
                <td>
                    <asp:Label runat="server" ID="lblStandingToSitting"></asp:Label></td>
            </tr>

            <tr>
                <td>5.</td>
                <td>Transfers</td>
                <td>
                    <asp:Label runat="server" ID="lblTransfers"></asp:Label></td>
            </tr>

            <tr>
                <td>6.</td>
                <td>Standing Unsupported with Eyes Closed</td>
                <td>
                    <asp:Label runat="server" ID="lblStandingUnsupportedEyesClosed"></asp:Label></td>
            </tr>

            <tr>
                <td>7.</td>
                <td>Standing Unsupported with Feet Together</td>
                <td>
                    <asp:Label runat="server" ID="lblStandingUnsupportedFeetTogether"></asp:Label></td>
            </tr>

            <tr>
                <td>8.</td>
                <td>Reaching Forward with Outstretched Arm while Standing</td>
                <td>
                    <asp:Label runat="server" ID="lblReachingForwardOutstretchedArmStanding"></asp:Label></td>
            </tr>

            <tr>
                <td>9.</td>
                <td>Pick up Object from the Floor from a Standing Position</td>
                <td>
                    <asp:Label runat="server" ID="lblPickUpObjectFromFloorStanding"></asp:Label></td>
            </tr>

            <tr>
                <td>10.</td>
                <td>Turning to Look Behind over Left Shoulder and Right Shoulder while Standing</td>
                <td>
                    <asp:Label runat="server" ID="lblTurningLookBehindLeftShoulder"></asp:Label></td>
            </tr>

            <tr>
                <td>11.</td>
                <td>Turn 360 Degrees</td>
                <td>
                    <asp:Label runat="server" ID="lblTurn360Degrees"></asp:Label></td>
            </tr>

            <tr>
                <td>12.</td>
                <td>Placing Alternate Foot on Step or Stool while Standing Unsupported</td>
                <td>
                    <asp:Label runat="server" ID="lblPlacingAlternateFootStandingUnsupported"></asp:Label></td>
            </tr>

            <tr>
                <td>13.</td>
                <td>Standing Unsupported One Foot in Front</td>
                <td>
                    <asp:Label runat="server" ID="lblStandingUnsupportedOneFoot"></asp:Label></td>
            </tr>

            <tr>
                <td>14.</td>
                <td>Standing on one leg</td>
                <td>
                    <asp:Label runat="server" ID="lblStandingOnOneLeg"></asp:Label></td>
            </tr>



        </table>
        <table style="width: 100%;">
            <tr>
                <td style="text-align: right; font-weight: bold;">Total Score &nbsp;&nbsp; 
                <asp:Label runat="server" ID="lblTotalScore"></asp:Label>
                    / 56
                </td>
            </tr>
        </table>
    </div>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">Berg Balance Scale Comments</span>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblBergBalanceScaleComments"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        Used with permission from Katherine Berg
    </div>
</div>

