<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ActivitiesBalanceConfidenceDocumentViewer" Codebehind="ActivitiesBalanceConfidenceDocumentViewer.ascx.cs" %>

<style>
    .viewerAbcScale .permissionText {
        font-style: italic;
    }

    .viewerAbcScale .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerAbcScale .scoreTable > tbody > tr > td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
    }
</style>

<div class="viewerAbcScale">
    <table id="tblManualScore" runat="server" style="font-weight: bold">
        <tr>
            <td>ABC Scale Score &nbsp;
                <asp:Label runat="server" ID="lblManualScore"></asp:Label>%</td>
        </tr>
    </table>

    <div id="divWorksheet" runat="server">
        <div id="divQuestion" runat="server">
            <label><strong>How confident are you that you can maintain your balance and remain steady when you.&hellip;</strong></label>
        </div>

        <table id="tblABCScore" class="scoreTable" runat="server">
            <tr>
                <th></th>
                <th></th>
                <th style="width: 35px; text-align: right;">Score</th>
            </tr>

            <tbody>
                <tr>
                    <td>1.</td>
                    <td>walk around the house?</td>
                    <td id="tdWalkAroundHouse" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblWalkAroundHouse"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>2.</td>
                    <td>walk up or down stairs?</td>
                    <td id="tdwalkUpordownStairs" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblwalkUpordownStairs"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>3.</td>
                    <td>bend over and pick up a slipper from the front of a closet floor?</td>
                    <td id="tdBendOver" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblBendOver"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>4.</td>
                    <td>reach for a small can off a shelf at eye level?</td>
                    <td id="tdReachFor" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblReachFor"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>5.</td>
                    <td>stand on your tip toes and reach for something above your head?</td>
                    <td id="tdStandTipToes" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblStandTipToes"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>6.</td>
                    <td>stand on a chair and reach for something?</td>
                    <td id="tdStandOnChair" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblStandOnChair"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>7.</td>
                    <td>sweep the floor?</td>
                    <td id="tdSweepFloor" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblSweepFloor"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>8.</td>
                    <td>walk outside the house to a car parked in the driveway?</td>
                    <td id="tdWalkOutside" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblWalkOutside"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>9.</td>
                    <td>get into or out of a car?</td>
                    <td id="tdGetIntoCar" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblGetIntoCar"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>10.</td>
                    <td>walk across a parking lot to the mall?</td>
                    <td id="tdWalkAcorss" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblWalkAcorss"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>11.</td>
                    <td>walk up or down a ramp?</td>
                    <td id="tdWalkDownRamp" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblWalkDownRamp"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>12.</td>
                    <td>walk in a crowded mall where people rapidly walk past you?</td>
                    <td id="tdWalkInCrowd" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblWalkInCrowd"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>13.</td>
                    <td>are bumped into by people as you walk through the mall?</td>
                    <td id="tdBumpedbyPeople" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblBumpedbyPeople"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>14.</td>
                    <td>step onto or off of an escalator while you are holding onto a railing?</td>
                    <td id="tdStepwithRailing" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblStepwithRailing"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>15.</td>
                    <td>step onto or off an escalator while holding onto parcels such that you cannot hold onto the railing?</td>
                    <td id="tdStepwithoutRailing" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblStepwithoutRailing"></asp:Label>%</td>
                </tr>
                <tr>
                    <td>16.</td>
                    <td>walk outside on icy sidewalks?</td>
                    <td id="tdWalkonIcySidewalk" runat="server" style="text-align: right;">
                        <asp:Label runat="server" ID="lblWalkonIcySidewalk"></asp:Label>%</td>
                </tr>
            </tbody>
        </table>

        <table style="width: 100%;">
            <tr>
                <td id="tdScore" runat="server" style="text-align: right; font-weight: bold;">Total Score &nbsp;&nbsp; 
                    <asp:Label runat="server" ID="lblScore"></asp:Label>%</td>
            </tr>
        </table>
    </div>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">ABC Scale Comments</span>

            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblComments"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        Used with permission from &copy; Dr. Anita M. Myers. University of Waterloo, Waterloo, Ontario, Canada.
    </div>
    <br />
    <div>
        Citations:
        <ol>
            <li>Powell LE & Myers AM.  The Activities-specific Balance Confidence (ABC) Scale. J Gerontol Med Sci 1995; 50 (1):M28-34.</li>
            <li>Myers AM, Powell LE, Maki BE et al. Psychological indicators of balance confidence: Relationship to actual and perceived abilities. J Gerontol Med Sci 1996; 51A: M37-43.</li>
            <li>Myers AM, Fletcher PC, Myers AH & Sherk W. Discriminative and evaluative properties of the Activities-specific Balance Confidence (ABC) Scale. J Gerontol Med Sci 1998; 53A: M287-M294</li>
        </ol>
    </div>
</div>
