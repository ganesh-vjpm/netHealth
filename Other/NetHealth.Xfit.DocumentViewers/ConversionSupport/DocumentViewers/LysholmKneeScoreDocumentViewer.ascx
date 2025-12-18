<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_LysholmKneeScoreDocumentViewer" Codebehind="LysholmKneeScoreDocumentViewer.ascx.cs" %>
<style>
    .viewerLysholm .permissionText {
        font-style: italic;
    }

    .viewerLysholm .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerLysholm .scoreTable > tbody > tr > td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
    }
</style>

<div class="viewerLysholm">
    <table>
        <tr>
            <td style="font-weight: bold;">Lysholm Knee Scale Score
            </td>
            <td style="padding-left: 10px; font-weight: bold;">
                <asp:Label runat="server" ID="lblOverallScore"></asp:Label>
                / 100
            </td>
        </tr>
    </table>

    <div id="divWorksheet" runat="server">
        <table class="scoreTable">

            <tr>
                <td>1.</td>
                <td>Limp</td>
                <td>
                    <asp:Label runat="server" ID="lblLimp"></asp:Label></td>
            </tr>

            <tr>
                <td>2.</td>
                <td>Support</td>
                <td>
                    <asp:Label runat="server" ID="lblSupport"></asp:Label></td>
            </tr>

            <tr>
                <td>3.</td>
                <td>Locking</td>
                <td>
                    <asp:Label runat="server" ID="lblLocking"></asp:Label></td>
            </tr>

            <tr>
                <td>4.</td>
                <td>Instability</td>
                <td>
                    <asp:Label runat="server" ID="lblInstability"></asp:Label></td>
            </tr>

            <tr>
                <td>5.</td>
                <td>Pain</td>
                <td>
                    <asp:Label runat="server" ID="lblPain"></asp:Label></td>
            </tr>

            <tr>
                <td>6.</td>
                <td>Swelling</td>
                <td>
                    <asp:Label runat="server" ID="lblSwelling"></asp:Label></td>
            </tr>

            <tr>
                <td>7.</td>
                <td>Stairs</td>
                <td>
                    <asp:Label runat="server" ID="lblStairs"></asp:Label></td>
            </tr>

            <tr>
                <td>8.</td>
                <td>Squatting</td>
                <td>
                    <asp:Label runat="server" ID="lblSquatting"></asp:Label></td>
            </tr>


        </table>
        <table style="width: 100%;">
            <tr>
                <td style="text-align: right; font-weight: bold;">Total Score &nbsp;&nbsp; 
                <asp:Label runat="server" ID="lblTotalScore"></asp:Label>
                    / 100
                </td>
            </tr>
        </table>
    </div>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">Lysholm Knee Scale Comments</span>
                <asp:Label runat="server" ID="lblComments"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        Used with permission from Y. Tegner
    </div>
</div>
