<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_TotalContactCastDocumentViewer" Codebehind="TotalContactCastDocumentViewer.ascx.cs" %>
<table style="width: 100%;" class="vtAllTD">
  <tr>
    <td style="width: 304px;">
      Total Contact Cast Applied for Wound Assessment:
    </td>
    <td>
      <asp:Label ID="lblPerformedOnWound" runat="server" />
    </td>
  </tr>
  <tr id="trPerformedBy" runat="server">
    <td>
      Performed By:
    </td>
    <td>
      <asp:Label ID="lblPerformedBy" runat="server" />
    </td>
  </tr>
</table>