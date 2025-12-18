<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_EpidermalAutograftProcedureDocumentViewer" Codebehind="EpidermalAutograftProcedureDocumentViewer.ascx.cs" %>
<table style="width: 100%;" class="vtAllTD">
  <tr>
    <td style="width: 325px;">
      Application for Assessment:
    </td>
    <td>
      <asp:Label ID="lblPerformedOnWound" runat="server" />
    </td>
  </tr>
  <tr>
    <td>
      Autograft Product:
    </td>
    <td>
      <asp:Label ID="lblProduct" runat="server" />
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
  <tr id="trTimeOutTaken" runat="server">
    <td>
      Time-Out Taken:
    </td>
    <td>
      <asp:Label ID="lblTimeOutTaken" runat="server" />
    </td>
  </tr>
  <tr id="trSitePrepLocation" runat="server">
    <td runat="server">
      Location of Recipient Application:
    </td>
    <td>
      <asp:Label ID="lblSitePrepLocation" runat="server" />
    </td>
  </tr>
  <tr id="trApplicationArea" runat="server">
    <td>      
        Application Recipient Area Size (sq cm):
    </td>
    <td>
      <asp:Label ID="lblApplicationArea" runat="server" />
    </td>
  </tr>  
  <tr id="trDonorSitePrep" runat="server">
    <td>      
      Donor Site Preparation:
    </td>
    <td>
      <asp:Label ID="lblDonorSitePrep" runat="server" />&nbsp;&nbsp;<asp:Label ID="lblDonorSitePrepOther" runat="server" />
    </td>
  </tr>
  <tr id="trHarvesterPlacement" runat="server">
    <td>
      Harvester Placement Location:
    </td>
    <td>
      <asp:Label ID="lblHarvesterPlacement" runat="server" />&nbsp;&nbsp;<asp:Label ID="lblHarvesterPlacementOther" runat="server" />
    </td>
  </tr>
  <tr id="trHarvesterApplicationTimeInMinutes" runat="server">
    <td>      
      Harvester Application Time (minutes):
    </td>
    <td>
      <asp:Label ID="lblHarvesterApplicationTimeInMinutes" runat="server" />
    </td>
  </tr>
  <tr id="trMicrodomeVerification" runat="server">
    <td>
      Microdome Verification:
    </td>
    <td>
      <asp:Label ID="lblMicrodomeVerification" runat="server" />
    </td>
  </tr>
  <tr id="trMicrodomeVerificationDetails" runat="server">
    <td>
      <asp:Label ID="lblMicrodomeVerificationDetailsLabel" runat="server" />
    </td>
    <td>
      <asp:Label ID="lblMicrodomeVerificationDetails" runat="server" />
    </td>
  </tr>
  <tr id="trMicrodomeAssessment" runat="server">
    <td>
      Microdome Assessment after Harvest (select majority):
    </td>
    <td>
      <asp:Label ID="lblMicrodomeAssessment" runat="server" />
    </td>
  </tr>
  <tr id="trTransferDrapeMaterial" runat="server">
    <td>
      Transfer Drape Material:
    </td>
    <td>
      <asp:Label ID="lblTransferDrapeMaterial" runat="server" />&nbsp;&nbsp;<asp:Label ID="lblTransferDrapeMaterialOther" runat="server" />
    </td>
  </tr>
  <tr id="trTransferDrapePerforated" runat="server">
    <td>
      Transfer Drape Perforated/Meshed:
    </td>
    <td>
      <asp:Label ID="lblTransferDrapePerforated" runat="server" />
    </td>
  </tr>
  <tr id="trGraftSecured" runat="server">
    <td>
      Graft Secured:
    </td>
    <td>
      <asp:Label ID="lblGraftSecured" runat="server" />
    </td>
  </tr>
  <tr id="trGraftSecuredWith" runat="server">
    <td>
      Graft Secured With:
    </td>
    <td>
      <asp:Label ID="lblGraftSecuredWith" runat="server" />&nbsp;&nbsp;<asp:Label ID="lblGraftSecuredWithOther" runat="server" />
    </td>
  </tr>
  <tr id="trDonorSiteAssessment" runat="server">
    <td>
      Donor Site Assessment:
    </td>
    <td>
      <asp:Label ID="lblDonorSiteAssessment" runat="server" />
    </td>
  </tr>
  <tr id="trBleeding" runat="server">
    <td>
      Bleeding (Donor Site):
    </td>
    <td>
      <asp:Label ID="lblBleeding" runat="server" />
    </td>
  </tr>
  <tr id="trHemostasisAcheivedWith" runat="server">
    <td>
      Hemostasis Achieved:
    </td>
    <td>
      <asp:Label ID="lblHemostasisAcheivedWith" runat="server" />
    </td>
  </tr>
  <tr id="trDonorSiteDressing" runat="server">
    <td>
      Donor Site Dressing:
    </td>
    <td>
      <asp:Label ID="lblDonorSiteDressing" runat="server" />&nbsp;&nbsp;<asp:Label ID="lblDonorSiteDressingOther" runat="server" />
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
    <td>
      Comments:
    </td>
    <td>
      <asp:Label ID="lblNegativeTreatmentResponseReason" runat="server" />
    </td>
  </tr>
  <tr id="divGuidelinesFollowed" align="center" visible="false" runat="server">
    <td colspan="2">
        <asp:Label ID="lblGuidelinesFollowed" runat="server" Text="<br />The manufacturer instructions and guidelines were followed throughout the procedure." />
    </td>
  </tr>
</table>