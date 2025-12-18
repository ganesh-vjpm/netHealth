<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_GeneralAssessmentDocumentViewer" Codebehind="GeneralAssessmentDocumentViewer.ascx.cs" %>

<div id="divGeneralObservations" runat="server">
    <span class="bold">General Observations</span>

    <table id="tblGeneralObservations" runat="server">
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblGeneralObservations"></asp:Label>
            </td>
        </tr>
    </table>
</div>
<div id="divGrossMuscleStrength" runat="server">
    <span class="bold">Gross Muscle Strength</span>
    <table>
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblGrossMuscleStrengthFunctional"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblGrossMuscleStrength" runat="server">
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblGrossMuscleStrengthRightUpper"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblGrossMuscleStrengthLeftUpper"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblGrossMuscleStrengthRightLower"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblGrossMuscleStrengthLeftLower"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblGrossMuscleStrengthComments" runat="server">
        <tr>
            <td>
                <b>Gross Muscle Strength Comments</b>
            </td>
        </tr>
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblGrossMuscleStrengthComments"></asp:Label>
            </td>
        </tr>
    </table>
</div>
<div id="divFlexibility" runat="server">
    <span class="bold">Flexibility</span>
    <table>
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblFlexibilityFunctional"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblFlexibility" runat="server">
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblFlexibilityRightUpper"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblFlexibilityLeftUpper"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblFlexibilityRightLower"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblFlexibilityLeftLower"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblFlexibilityComments" runat="server">
        <tr>
            <td>
                <b>Flexibility Comments</b>
            </td>
        </tr>
        <tr>
            <td style="padding-left: 10px;">
                <asp:Label runat="server" ID="lblFlexibilityComments"></asp:Label>
            </td>
        </tr>
    </table>
</div>

