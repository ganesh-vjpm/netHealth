<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_LowerExtremityScaleDocumentViewer" Codebehind="LowerExtremityScaleDocumentViewer.ascx.cs" %>
<style>
    .viewerLowerExtremityScale .permissionText {
        font-style: italic;
    }

    .viewerLowerExtremityScale .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerLowerExtremityScale .scoreTable > tbody > tr > td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
    }

    .viewerLowerExtremityScale .scoreTable > tbody > tr > td:nth-child(3) {
        max-width: 340px;
    }
</style>

<div class="viewerLowerExtremityScale">
    <table id="tblScore" runat="server">
        <tr>
            <td style="font-weight: bold;">Lower Extremity Functional Scale Score</td>
            <td style="padding-left: 10px; font-weight: bold;">
                <asp:Label ID="lblLefManualScaleScore" runat="server"></asp:Label>
                / 80
            </td>
        </tr>
    </table>

    <div id="divWorksheet" runat="server">
        <table runat="server" class="scoreTable">
            <tr>
                <td colspan="3" style="text-align: left">Today, do you or would you have any difficulty at all with</td>
            </tr>
            <tr>
                <td>1.</td>
                <td>Any of your usual work, housework, or school activities</td>
                <td>
                    <asp:Label runat="server" ID="lblUsualWorkActivities"></asp:Label></td>
            </tr>
            <tr>
                <td>2.</td>
                <td>Your usual hobbies, recreational or sporting activities</td>
                <td>
                    <asp:Label runat="server" ID="lblUsualHobbyActivities"></asp:Label></td>
            </tr>
            <tr>
                <td>3.</td>
                <td>Getting into or out the bath</td>
                <td>
                    <asp:Label runat="server" ID="lblInOutBath"></asp:Label></td>
            </tr>
            <tr>
                <td>4.</td>
                <td>Walking between rooms</td>
                <td>
                    <asp:Label runat="server" ID="lblWalkBetweenRoom"></asp:Label></td>
            </tr>
            <tr>
                <td>5.</td>
                <td>Putting on your shoes or socks</td>
                <td>
                    <asp:Label runat="server" ID="lblShoesSocksOn"></asp:Label></td>
            </tr>
            <tr>
                <td>6.</td>
                <td>Squatting</td>
                <td>
                    <asp:Label runat="server" ID="lblSquatting"></asp:Label></td>
            </tr>
            <tr>
                <td>7.</td>
                <td>Lifting an object like a bag of groceries from the floor</td>
                <td>
                    <asp:Label runat="server" ID="lblLiftingObject"></asp:Label></td>
            </tr>
            <tr>
                <td>8.</td>
                <td>Performing light activities around your home</td>
                <td>
                    <asp:Label runat="server" ID="lblLightHomeActivities"></asp:Label></td>
            </tr>
            <tr>
                <td>9.</td>
                <td>Performing heavy activities around you home</td>
                <td>
                    <asp:Label runat="server" ID="lblHeavyHomeActivities"></asp:Label></td>
            </tr>
            <tr>
                <td>10.</td>
                <td>Getting into or out of a car</td>
                <td>
                    <asp:Label runat="server" ID="lblInOutCar"></asp:Label></td>
            </tr>
            <tr>
                <td>11.</td>
                <td>Walking 2 blocks</td>
                <td>
                    <asp:Label runat="server" ID="lblWalk2Blocks"></asp:Label></td>
            </tr>
            <tr>
                <td>12.</td>
                <td>Walking a mile</td>
                <td>
                    <asp:Label runat="server" ID="lblWalkMile"></asp:Label></td>
            </tr>
            <tr>
                <td>13.</td>
                <td>Going up or down 10 stairs (about 1 flight of stairs)</td>
                <td>
                    <asp:Label runat="server" ID="lblUpDownStairs"></asp:Label></td>
            </tr>
            <tr>
                <td>14.</td>
                <td>Standing for 1 hour</td>
                <td>
                    <asp:Label runat="server" ID="lblStanding1Hour"></asp:Label></td>
            </tr>
            <tr>
                <td>15.</td>
                <td>Sitting for 1 hour</td>
                <td>
                    <asp:Label runat="server" ID="lblSitting1Hour"></asp:Label></td>
            </tr>
            <tr>
                <td>16.</td>
                <td>Running on even ground</td>
                <td>
                    <asp:Label runat="server" ID="lblRunEvenGround"></asp:Label></td>
            </tr>
            <tr>
                <td>17.</td>
                <td>Running on uneven ground</td>
                <td>
                    <asp:Label runat="server" ID="lblRunUnevenGround"></asp:Label></td>
            </tr>
            <tr>
                <td>18.</td>
                <td>Making sharp turns while running fast</td>
                <td>
                    <asp:Label runat="server" ID="lblSharpTurns"></asp:Label></td>
            </tr>
            <tr>
                <td>19.</td>
                <td>Hopping</td>
                <td>
                    <asp:Label runat="server" ID="lblHopping"></asp:Label></td>
            </tr>
            <tr>
                <td>20.</td>
                <td>Rolling over in bed</td>
                <td>
                    <asp:Label runat="server" ID="lblRollingInBed"></asp:Label></td>
            </tr>
        </table>
        <table style="width: 100%;">
            <tr>
                <td style="text-align: right; font-weight: bold;">Total Score  &nbsp;&nbsp; 
            <asp:Label runat="server" ID="lblLefTotalScaleScore"></asp:Label>
                    / 80</td>
            </tr>
        </table>
    </div>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">Lower Extremity Functional Scale Comments</span>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblLowerExtremityComment"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        &copy; 1996 JM Binkley (reprinted with permission)
    </div>
</div>
