<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_CompressionTherapyDocumentViewer" Codebehind="CompressionTherapyDocumentViewer.ascx.cs" %>
<table style="width: 100%;" class="vtAllTD">
  <tr>
    <td style="width: 330px;">
      Compression Therapy Performed for Wound Assessment:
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
  <tr id="trCompressionType" runat="server">
    <td>
      Compression Type:
    </td>
    <td>
      <asp:Label ID="lblCompressionType" runat="server" />
    </td>
  </tr>
  <tr id="trPreTreatmentABI" runat="server">
    <td>
      Pre Treatment ABI:
    </td>
    <td>
      <asp:Label ID="lblPreTreatmentABI" runat="server" />
    </td>
  </tr>
</table>