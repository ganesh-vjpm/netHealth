<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_FearAvoidanceDocumentViewer" Codebehind="FearAvoidanceDocumentViewer.ascx.cs" %>

<style>
    .viewerFearAvoidance .permissionText {
        font-style: italic;
    }

    .viewerFearAvoidance .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerFearAvoidance .scoreTable > tbody > tr > td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
    }


    .viewerFearAvoidance .sectionHeader {
        font-weight: bold;
        margin-left: 3px;
        border-bottom: 1px solid black;
    }
</style>

<div class="viewerFearAvoidance">
    <table id="tblScore" runat="server" width="500px">
        <tr>
            <td style="width: 50%;" id="tdPAscore" runat="server"><b>Physical Activity Score&nbsp;&nbsp;<asp:Label ID="lblPAManualScore" runat="server"></asp:Label>
                / 24</b>
            </td>
            <td style="width: 50%;" id="tdWorkScore" runat="server">
                <b>Work Score&nbsp;&nbsp;<asp:Label ID="lblWorkManualScore" runat="server"></asp:Label>&nbsp;/&nbsp;42</b>
            </td>
        </tr>
    </table>

    <div id="divPhysicalActivityWorksheet" runat="server">
        <div class="sectionHeader">
            <table style="width: 100%; padding-bottom: 0;">
                <tr>
                    <td>Physical Activity (FABQPA)
                    </td>
                    <td style="text-align: right">
                        <b>Physical Activity Score &nbsp;&nbsp;
                        <asp:Label ID="lblPATotalScore" runat="server"></asp:Label>/24</b>
                    </td>
                </tr>
            </table>
        </div>
        <table class="scoreTable" runat="server">
            <tr>
                <td>1.</td>
                <td>My pain was caused by physical activity</td>
                <td>
                    <asp:Label runat="server" ID="lblScore1"></asp:Label></td>
            </tr>
            <tr>
                <td>2.</td>
                <td>Physical activity makes my pain worse</td>
                <td>
                    <asp:Label runat="server" ID="lblScore2"></asp:Label></td>
            </tr>
            <tr>
                <td>3.</td>
                <td>Physical activity might harm my back</td>
                <td>
                    <asp:Label runat="server" ID="lblScore3"></asp:Label></td>
            </tr>
            <tr>
                <td>4.</td>
                <td>I should not do physical activities which (might) make my pain worse</td>
                <td>
                    <asp:Label runat="server" ID="lblScore4"></asp:Label></td>
            </tr>
            <tr>
                <td>5.</td>
                <td>I cannot do physical activities which (might) make my pain worse</td>
                <td>
                    <asp:Label runat="server" ID="lblScore5"></asp:Label></td>
            </tr>
        </table>
    </div>

    <div id="divWorkWorksheet" runat="server">
        <div class="sectionHeader">
            <table style="width: 100%; padding-bottom: 0;">
                <tr>
                    <td>Work (FABQW)
                    </td>
                    <td style="text-align: right">
                        <b>Work Score &nbsp;&nbsp;
                        <asp:Label ID="lblWorkTotal" runat="server"></asp:Label>/42</b>
                    </td>
                </tr>
            </table>
        </div>
        <table class="scoreTable" runat="server">
            <tr>
                <td>6.</td>
                <td>My pain was caused by my work or by an accident at work</td>
                <td>
                    <asp:Label runat="server" ID="lblScore6"></asp:Label></td>
            </tr>
            <tr>
                <td>7.</td>
                <td>My work aggravated my pain</td>
                <td>
                    <asp:Label runat="server" ID="lblScore7"></asp:Label></td>
            </tr>
            <tr>
                <td>8.</td>
                <td>I have a claim for compensation for my pain</td>
                <td>
                    <asp:Label runat="server" ID="lblScore8"></asp:Label></td>
            </tr>
            <tr>
                <td>9.</td>
                <td>My work is too heavy for me</td>
                <td>
                    <asp:Label runat="server" ID="lblScore9"></asp:Label></td>
            </tr>
            <tr>
                <td>10.</td>
                <td>My work makes or would make my pain worse</td>
                <td>
                    <asp:Label runat="server" ID="lblScore10"></asp:Label></td>
            </tr>
            <tr>
                <td>11.</td>
                <td>My work might harm my back</td>
                <td>
                    <asp:Label runat="server" ID="lblScore11"></asp:Label></td>
            </tr>
            <tr>
                <td>12.</td>
                <td>I should not do my normal work with my present pain</td>
                <td>
                    <asp:Label runat="server" ID="lblScore12"></asp:Label></td>
            </tr>
            <tr>
                <td>13.</td>
                <td>I cannot do my normal work with my present pain</td>
                <td>
                    <asp:Label runat="server" ID="lblScore13"></asp:Label></td>
            </tr>
            <tr>
                <td>14.</td>
                <td>I cannot do my normal work until my pain is treated</td>
                <td>
                    <asp:Label runat="server" ID="lblScore14"></asp:Label></td>
            </tr>
            <tr>
                <td>15.</td>
                <td>I do not think that I will be back to my normal work within 3 months</td>
                <td>
                    <asp:Label runat="server" ID="lblScore15"></asp:Label></td>
            </tr>
            <tr>
                <td>16.</td>
                <td>I do not think that I will ever be able to go back to that work</td>
                <td>
                    <asp:Label runat="server" ID="lblScore16"></asp:Label></td>
            </tr>
        </table>
    </div>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">FABQ Test Comments</span>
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
        Used with permission from G. Waddell
    </div>
</div>



