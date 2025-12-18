<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_FamilyHistoryDocumentViewer" Codebehind="FamilyHistoryDocumentViewer.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgInfoObtained" runat="server" Title="Information Obtained From" BodyCSSClass="cgBodyNoBGNoPad">
    <asp:Label ID="lblInformationObtained" runat="server"></asp:Label><asp:Label ID="lblUnableToObtainDetail" runat="server"></asp:Label>
</WoundExpert:ContentGroup>

  <table id="tblPastFamilyHistory" runat="server" width="100%">
    <tr>
      <td id="tdMainPastFamilyHistory" runat="server" />
    </tr>
  </table>
