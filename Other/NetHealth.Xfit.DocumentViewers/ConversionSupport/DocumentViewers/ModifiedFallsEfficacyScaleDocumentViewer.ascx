<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ModifiedFallsEfficacyScaleDocumentViewer" Codebehind="ModifiedFallsEfficacyScaleDocumentViewer.ascx.cs" %>
<style>
    .viewerModifiedFalls .permissionText {
        font-style: italic;
    }

    .viewerModifiedFalls .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerModifiedFalls .scoreTable > tbody > tr > td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
    }

    .viewerModifiedFalls .scoreTable > tbody > tr > td:nth-child(3) {
        text-align: center;
    }

    .viewerModifiedFalls .note {
        font-style: italic;
        font-size: 0.9em !important;
        font-weight: normal !important;
    }
</style>

<div class="viewerModifiedFalls">
    <table>
        <tr>
            <td style="font-weight: bold;">Modified Falls Efficacy Scale Score<span class="note">*</span></td>
            <td style="padding-left: 10px; font-weight: bold;">
                <asp:Label ID="lblFallsEfficacyManualScore" runat="server"></asp:Label>
                / 10
            </td>
        </tr>
    </table>

    <div id="divWorksheet" runat="server">
        <table runat="server" style="width: 500px;" class="scoreTable">
            <tr>
                <td></td>
                <td>Activities</td>
                <td style="font-weight: bold;" class="modifiedFallsScaleScore">Score<span class="note">*</span></td>
            </tr>

            <tr>
                <td>1.</td>
                <td>Get dressed and undressed</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion1"></asp:Label></td>
            </tr>
            <tr>
                <td>2.</td>
                <td>Prepare a simple meal</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion2"></asp:Label></td>
            </tr>
            <tr>
                <td>3.</td>
                <td>Take a bath or a shower</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion3"></asp:Label></td>
            </tr>
            <tr>
                <td>4.</td>
                <td>Get in/out of a chair</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion4"></asp:Label></td>
            </tr>
            <tr>
                <td>5.</td>
                <td>Get in/out of bed</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion5"></asp:Label></td>
            </tr>
            <tr>
                <td>6.</td>
                <td>Answer the door or telephone</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion6"></asp:Label></td>
            </tr>
            <tr>
                <td>7.</td>
                <td>Walk around the inside of your house</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion7"></asp:Label></td>
            </tr>
            <tr>
                <td>8.</td>
                <td>Reach into cabinets or closet</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion8"></asp:Label></td>
            </tr>
            <tr>
                <td>9.</td>
                <td>Light housekeeping</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion9"></asp:Label></td>
            </tr>
            <tr>
                <td>10.</td>
                <td>Simple shopping</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion10"></asp:Label></td>
            </tr>
            <tr>
                <td>11.</td>
                <td>Using public transport</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion11"></asp:Label></td>
            </tr>
            <tr>
                <td>12.</td>
                <td>Crossing roads</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion12"></asp:Label></td>
            </tr>
            <tr>
                <td>13.</td>
                <td>Light gardening or hanging out the washing</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion13"></asp:Label></td>
            </tr>
            <tr>
                <td>14.</td>
                <td>Using front or rear steps at home</td>
                <td>
                    <asp:Label runat="server" ID="lblFallsEfficacyQuestion14"></asp:Label></td>
            </tr>
        </table>
        <table style="width: 500px; font-weight: bold;">
            <tr>
                <td style="text-align: right;">Total Score<span class="note">*</span> &nbsp;&nbsp; 
             <asp:Label runat="server" ID="lblFallsEfficacyTotalScore"></asp:Label>
                    / 10
                </td>
            </tr>
        </table>
    </div>

    <div class="note noteText">
        *0 = Not Confident at All, 5 = Fairly Confident and 10 = Completely Confident   
    </div>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">Modified Falls Efficacy Comments</span>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblFallsEfficacyComments"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        Used with permission from Mary E. Tinetti, M.D.
    </div>

</div>
