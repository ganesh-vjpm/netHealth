<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_DermalMatrixSubstituteDocumentViewer" Codebehind="DermalMatrixSubstituteDocumentViewer.ascx.cs" %>
<table style="width: 100%;" class="vtAllTD">
  <tr>
    <td style="width: 240px;">
      Dermal Matrix Substitute Applied for Wound Assessment:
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
  <tr id="trDermalMatrixSubstituteType" runat="server">
    <td>
      Dermal Matrix Substitute:
    </td>
    <td>
      <asp:Label ID="lblDermalMatrixSubstituteType" runat="server" />
    </td>
  </tr>
  <tr id="trTimeOutTaken" runat="server">
    <td>
      Time-Out Taken:
    </td>
    <td>
      <asp:Label ID="lblTimeOutTaken" runat="server" />
    </td>
  </tr>
  <tr id="trSitePrepProvided" runat="server">
    <td>
      Site Prep Provided:
    </td>
    <td>
      <asp:Label ID="lblSitePrepProvided" runat="server" />
    </td>
  </tr>
  <tr id="trSize" runat="server">
    <td>
      Size (sq cm):
    </td>
    <td>
      <asp:Label ID="lblSize" runat="server" />
    </td>
  </tr>
  <tr id="trWaste" runat="server">
    <td>
      Waste Product (sq cm):
    </td>
    <td>
      <asp:Label ID="lblWaste" runat="server" />
    </td>
  </tr>
  <tr id="trSecured" runat="server">
    <td>
      Secured:
    </td>
    <td>
      <asp:Label ID="lblSecured" runat="server" />
    </td>
  </tr>
  <tr id="trSecuredWith" runat="server">
    <td class="subItem">
      Secured With:
    </td>
    <td>
      <asp:Label ID="lblSecuredWith" runat="server" />
    </td>
  </tr>
  <tr id="trDressingApplied" runat="server">
    <td>
      Dressing Applied:
    </td>
    <td>
      <asp:Label ID="lblDressingApplied" runat="server" />
    </td>
  </tr>
  <tr id="trDressingAppliedComments" runat="server">
    <td class="subItem">
      Comments:
    </td>
    <td>
      <asp:Label ID="lblDressingAppliedComments" runat="server" />
    </td>
  </tr>
  <tr id="divProcPain" runat="server">
    <td>
      Procedural Pain:
    </td>
    <td>
      <asp:Label ID="lblProceduralPain" runat="server" />
    </td>
  </tr>
  <tr id="divPostProcPain" runat="server">
    <td>
      Post Procedural Pain:
    </td>
    <td>
      <asp:Label ID="lblPostProceduralPain" runat="server" />
    </td>
  </tr>
  <tr id="divTreatmentResponse" runat="server">
    <td>
      Response to Treatment:
    </td>
    <td>
      <asp:Label ID="lblTreatmentResponse" runat="server" />
    </td>
  </tr>
  <tr id="divTreatmentResponseReason" runat="server">
    <td class="subItem">
      Comments:
    </td>
    <td>
      <asp:Label ID="lblNegativeTreatmentResponseReason" runat="server" />
    </td>
  </tr>
</table>