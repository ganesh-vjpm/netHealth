<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_NeckDisabilityIndexViewer" Codebehind="NeckDisabilityIndexDocumentViewer.ascx.cs" %>
<style>
    .viewerNeckDisability .permissionText {
        font-style: italic;
    }

    .viewerNeckDisability .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerNeckDisability .scoreTable > tbody > tr > td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
        max-width: 180px;
    }
</style>

<div class="viewerNeckDisability">

    <table>
        <tr style="font-weight: bold;">
            <td>Neck Disability Index Score
            </td>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblOverallScore"></asp:Label>
                / 
                <asp:Label runat="server" ID="lblPossibleScore"></asp:Label>
            </td>
        </tr>
    </table>

    <div id="divWorksheet" runat="server">
        <table class="scoreTable">
            <tr>
                <td>1.</td>
                <td>Pain Intensity</td>
                <td>
                    <asp:Label runat="server" ID="lblPainIntensity"></asp:Label></td>
            </tr>

            <tr>
                <td>2.</td>
                <td>Personal Care (washing, dressing, etc.)</td>
                <td>
                    <asp:Label runat="server" ID="lblPersonalCare"></asp:Label></td>
            </tr>

            <tr>
                <td>3.</td>
                <td>Lifting</td>
                <td>
                    <asp:Label runat="server" ID="lblLifting"></asp:Label></td>
            </tr>

            <tr>
                <td>4.</td>
                <td>Reading</td>
                <td>
                    <asp:Label runat="server" ID="lblReading"></asp:Label></td>
            </tr>

            <tr>
                <td>5.</td>
                <td>Headaches</td>
                <td>
                    <asp:Label runat="server" ID="lblHeadaches"></asp:Label></td>
            </tr>

            <tr>
                <td>6.</td>
                <td>Concentration</td>
                <td>
                    <asp:Label runat="server" ID="lblConcentration"></asp:Label></td>
            </tr>

            <tr>
                <td>7.</td>
                <td>Work</td>
                <td>
                    <asp:Label runat="server" ID="lblWork"></asp:Label></td>
            </tr>

            <tr>
                <td>8.</td>
                <td>Driving</td>
                <td>
                    <asp:Label runat="server" ID="lblDriving"></asp:Label></td>
            </tr>

            <tr>
                <td>9.</td>
                <td>Sleeping</td>
                <td>
                    <asp:Label runat="server" ID="lblSleeping"></asp:Label></td>
            </tr>

            <tr>
                <td>10.</td>
                <td>Recreation</td>
                <td>
                    <asp:Label runat="server" ID="lblRecreation"></asp:Label></td>
            </tr>




        </table>
        <table style="width: 100%;">
            <tr>
                <td style="text-align: right; font-weight: bold;">Total Score &nbsp;&nbsp; 
                <asp:Label runat="server" ID="lblTotalScore"></asp:Label>
                    / 
                <asp:Label runat="server" ID="lblPossibleScore1"></asp:Label>
                </td>
            </tr>
        </table>
    </div>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">Neck Disability Index Comments</span>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblNeckDisabilityIndexComments"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        NDI developed by: Vernon, H. & Mior, S. (1991). The Neck Disability Index: A study of reliability and validity.
        Journal of Manipulative and Physiological Therapeutics. 14, 409-415
    </div>
</div>
