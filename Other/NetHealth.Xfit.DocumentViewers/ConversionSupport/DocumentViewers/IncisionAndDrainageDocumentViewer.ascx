<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_IncisionAndDrainageDocumentViewer" Codebehind="IncisionAndDrainageDocumentViewer.ascx.cs" %>
<table style="width: 100%;" class="vtAllTD">
  <tr>
    <td style="width: 200px;">
      Incision And Drainage Performed for:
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
  <tr id="trIncisionAndDrainageType" runat="server">
    <td>
      Incision And Drainage Type:
    </td>
    <td>
      <asp:Label ID="lblIncisionAndDrainageType" runat="server" />
    </td>
  </tr>
  <tr id="trLocation" runat="server">
    <td>
      Location:
    </td>
    <td>
      <asp:Label ID="lblLocation" runat="server" />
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
  <tr id="trPainControl" runat="server">
    <td>
      Pain Control:
    </td>
    <td>
      <asp:Label ID="lblPainControl" runat="server" />
    </td>
  </tr>
  <tr id="trDrainage" runat="server">
    <td>
      Drainage Of:
    </td>
    <td>
      <asp:Label ID="lblDrainage" runat="server" />
    </td>
  </tr>
  <tr id="trInstrument" runat="server">
    <td>
      Instrument:
    </td>
    <td>
      <asp:Label ID="lblInstrument" runat="server" />
    </td>
  </tr>
  <tr id="trBleeding" runat="server">
    <td>
      Bleeding:
    </td>
    <td>
      <asp:Label ID="lblBleeding" runat="server" />
    </td>
  </tr>
  <tr id="trHemostasisAchieved" runat="server">
    <td>
      Hemostasis Achieved:
    </td>
    <td>
      <asp:Label ID="lblHemostasisAchieved" runat="server" />
    </td>
  </tr>
  <tr id="trCultureSent" runat="server">
    <td>
      Culture Sent:
    </td>
    <td>
      <asp:Label ID="lblCultureSent" runat="server" />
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