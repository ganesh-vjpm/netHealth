<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_OswestryDisabilityIndexViewer" Codebehind="OswestryDisabilityIndexDocumentViewer.ascx.cs" %>
<style>
    .viewerOswestry .permissionText {
        font-style: italic;
    }

    .viewerOswestry .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerOswestry .scoreTable > tbody > tr > td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
        max-width: 180px;
    }
</style>

<div class="viewerOswestry">

    <table>
        <tr style="font-weight: bold;">
            <td>Oswestry Disability Index Score
            </td>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblOverallScore"></asp:Label>
                / 
                <asp:Label runat="server" Font-Bold="True" ID="lblPossibleScore"></asp:Label>
            </td>
            <td style="width: 10px;"></td>
            <td>Your ODI
            </td>
            <td style="width: 10px;"></td>
            <td>
                <asp:Label runat="server" ID="lblOverallIndex"></asp:Label>%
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
                <td>Walking</td>
                <td>
                    <asp:Label runat="server" ID="lblWalking"></asp:Label></td>
            </tr>

            <tr>
                <td>5.</td>
                <td>Sitting</td>
                <td>
                    <asp:Label runat="server" ID="lblSitting"></asp:Label></td>
            </tr>

            <tr>
                <td>6.</td>
                <td>Standing</td>
                <td>
                    <asp:Label runat="server" ID="lblStanding"></asp:Label></td>
            </tr>

            <tr>
                <td>7.</td>
                <td>Sleeping</td>
                <td>
                    <asp:Label runat="server" ID="lblSleeping"></asp:Label></td>
            </tr>

            <tr>
                <td>8.</td>
                <td>Sex Life (if applicable)</td>
                <td>
                    <asp:Label runat="server" ID="lblSexLife"></asp:Label></td>
            </tr>

            <tr>
                <td>9.</td>
                <td>Social Life</td>
                <td>
                    <asp:Label runat="server" ID="lblSocialLife"></asp:Label></td>
            </tr>

            <tr>
                <td>10.</td>
                <td>Traveling</td>
                <td>
                    <asp:Label runat="server" ID="lblTraveling"></asp:Label></td>
            </tr>


        </table>
        <table style="width: 100%; font-weight: bold;">
            <tr>
                <td style="text-align: right;">Total Score &nbsp;&nbsp;
                </td>
                <td style="width: 60px;">
                    <asp:Label runat="server" ID="lblTotalScore"></asp:Label>
                    / 
                    <asp:Label runat="server" ID="lblPossibleScore1"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">Your ODI &nbsp;&nbsp;
                </td>
                <td>
                    <asp:Label runat="server" ID="lblTotalIndex"></asp:Label>%
                </td>
            </tr>
        </table>
    </div>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">Oswestry Disability Index Comments</span>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblOswestryDisabilityIndexComments"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        ODI &copy; Jeremy Fairbank, 1980, All Rights Reserved<br />
        MAPI Research Trust, Lyon, France E-mail, contact@mapi-trust.org - Internet www.mapi-trust.org<br />
        Fairbank J, Pynsent PB, The Oswestry Disability Index Spine 2000, 25(22) 2940-2953<br />
        <br />
        The inclusion of the ODI in this program does not imply permission for any other uses. It is the<br />
        users' responsibility to contact MAPI Research Trust to find out if there are any restrictions or<br />
        fees applicable on the use of the ODI. Please check with MAPI Research Trust for the conditions<br />
        of use of the ODI for all other projects using the ODI. http://www.mapi-trust.org.
    </div>

</div>
