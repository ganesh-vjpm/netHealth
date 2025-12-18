<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_MentalStatusDocumentViewer" Codebehind="MentalStatusDocumentViewer.ascx.cs" %>
<style type="text/css">
    .bold {
        font-weight: bold;
    }
    .padding-10-top {
        padding-top: 10px !important;
    }
</style>
<table style="width: 100%;" id="tblMentalStatus" runat="server">
    <tr id="trLevelOfConsciousness" runat="server">
        <td style="width: 30%;">
            <span class="bold">Level of Consciousness</span>
        </td>
        <td>
            <asp:Label runat="server" ID="lblLevelofConsciousness"></asp:Label>
        </td>
    </tr>
    <tr id="trAttention" runat="server">
        <td style="width: 30%;">
            <span class="bold">Attention</span>
        </td>
        <td>
            <asp:Label runat="server" ID="lblAttention"></asp:Label>
        </td>
    </tr>
    <tr id="trOrientation" runat="server">
        <td style="width: 30%;">
            <span class="bold">Orientation</span>
        </td>
        <td>
            <asp:Label runat="server" ID="lblOrientation"></asp:Label>
        </td>
    </tr>
    <tr id="trCommunication" runat="server">
        <td style="width: 30%;">
            <span class="bold">Communication</span>
        </td>
        <td>
            <asp:Label runat="server" ID="lblCommunication"></asp:Label>
        </td>
    </tr>
    <tr id="trMoodAndAffect" runat="server">
        <td style="width: 30%;">
            <span class="bold">Mood and Affect</span>
        </td>
        <td>
            <asp:Label runat="server" ID="lblMoodandAffect"></asp:Label>
        </td>
    </tr>
    <tr id="trcomments" runat="server" >
        <td colspan="2" class="padding-10-top bold">
            Mental Status Comments
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:Label runat="server" ID="lblMentalStatusComments"></asp:Label>
        </td>
    </tr>
        
</table>
