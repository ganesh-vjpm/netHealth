<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ApligrafDocumentViewer" Codebehind="ApligrafDocumentViewer.ascx.cs" %>
<table style="width: 100%;" class="vtAllTD">
  <tr>
    <td style="width: 170px;">
      Apligraf Application for Assessment:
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
  <tr id="trApplicationNumber" runat="server" visible="false">
    <td>
      Application #:
    </td>
    <td>
      <asp:Label ID="lblApplicationNumber" runat="server" />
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
      <asp:Label ID="lblSitePrepProvidedLabel" runat="server" />
    </td>
    <td>
      <asp:Label ID="lblSitePrepProvided" runat="server" />
    </td>
  </tr>
  <tr id="trSitePrepLocation" runat="server">
    <td runat="server" id="trSitePrepLocationSubItem">
      Location:
    </td>
    <td>
      <asp:Label ID="lblSitePrepLocation" runat="server" />
    </td>
  </tr>
  <tr id="trSize" runat="server">
    <td>      
      <asp:Label ID="lblSizeLabel" runat="server" />
    </td>
    <td>
      <asp:Label ID="lblSize" runat="server" />
    </td>
  </tr>  
  <tr id="trProductApplied" runat="server" visible="false">
    <td>
      Product Applied (sq cm):
    </td>
    <td>
      <asp:Label ID="lblProductApplied" runat="server" />
    </td>
  </tr>
  <tr id="trWaste" runat="server">
    <td>      
      <asp:Label ID="lblWasteLabel" runat="server" />
    </td>
    <td>
      <asp:Label ID="lblWaste" runat="server" />
    </td>
  </tr>
  <tr id="trWasteReason" runat="server">
    <td>
      Waste Reason:
    </td>
    <td>
      <asp:Label ID="lblWasteReason" runat="server" />
    </td>
  </tr>
  <tr id="trLotNum" runat="server">
    <td>
      Lot #:
    </td>
    <td>
      <asp:Label ID="lblLotNum" runat="server" />
    </td>
  </tr>
  <tr id="trOrderNum" runat="server">
    <td>
      Order #:
    </td>
    <td>
      <asp:Label ID="lblOrderNum" runat="server" />
    </td>
  </tr>
  <tr id="trExpDate" runat="server">
    <td>
      Expiration Date:
    </td>
    <td>
      <asp:Label ID="lblExpDate" runat="server" />
    </td>
  </tr>
  <tr id="trFenestrated" runat="server">
    <td>
      Fenestrated:
    </td>
    <td>
      <asp:Label ID="lblFenestrated" runat="server" />
    </td>
  </tr>
  <tr id="trInstrument" runat="server">
    <td class="subItem">
      Instrument:
    </td>
    <td>
      <asp:Label ID="lblInstrument" runat="server" />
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
      Dressing Applied to Apligraf:
    </td>
    <td>
      <asp:Label ID="lblDressingApplied" runat="server" />
    </td>
  </tr>
  <tr id="trDressingAppliedComments" runat="server">
    <td class="subItem">
      Dressing Applied:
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
