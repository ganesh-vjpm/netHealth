<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_NPWTApplicationDocumentViewer" Codebehind="NPWTApplicationDocumentViewer.ascx.cs" %>
<table style="width: 100%;" class="vtAllTD">
  <tr>
    <td style="width: 240px;">
      NPWT Application Performed for:
    </td>
    <td>
      <asp:Label ID="lblPerformedOnWound" runat="server" />
    </td>
  </tr>
  <tr id="trCoversAdditionalWounds" runat="server">
    <td>
      Additional Injuries Covered:
    </td>
    <td>
      <asp:Label ID="lblAdditionalWoundsCovered" runat="server"></asp:Label>
    </td>
  </tr>
  <tr id="trAdditionalWounds" runat="server">
    <td>
      Additional Injuries:
    </td>
    <td>
      <asp:Label ID="lblAdditionalWounds" runat="server"></asp:Label>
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
  <tr id="trType" runat="server">
    <td>
      Type:
    </td>
    <td>
      <asp:Label ID="lblType" runat="server" />
    </td>
  </tr>
  <tr id="trCoverageSize" runat="server">
    <td>
      Coverage Size (sq cm):
    </td>
    <td>
      <asp:Label ID="lblCoverageSize" runat="server" />
    </td>
  </tr>
  <tr id="trPressureType" runat="server">
    <td>
      Pressure Type:
    </td>
    <td>
      <asp:Label ID="lblPressureType" runat="server" />
    </td>
  </tr>
  <tr id="trPressureSetting" runat="server">
    <td>
      Pressure Setting:
    </td>
    <td>
      <asp:Label ID="lblPressureSetting" runat="server" />
    </td>
  </tr>
  <tr id="trDrainType" runat="server">
    <td>
      Drain Type:
    </td>
    <td>
      <asp:Label ID="lblDrainType" runat="server" />
    </td>
  </tr>
  <tr id="trSpongeType" runat="server">
    <td>
      Sponge Type:
    </td>
    <td>
      <asp:Label ID="lblSpongeType" runat="server" />
    </td>
  </tr>
  <tr id="trSpongeSize" runat="server">
    <td>
      Sponge Size:
    </td>
    <td>
      <asp:Label ID="lblSpongeSize" runat="server" />
    </td>
  </tr>
  <tr id="trSpongeUsedPrior" runat="server">
    <td>
      Total number of sponges removed prior to the application:
    </td>
    <td>
      <asp:Label ID="lblSpongeUsedPrior" runat="server" />
    </td>
  </tr>
  <tr id="trSpongeUsed" runat="server">
    <td>
      Total number of sponges used for this application:
    </td>
    <td>
      <asp:Label ID="lblSpongeUsed" runat="server" />
    </td>
  </tr>
  <tr id="trDateInitiated" runat="server">
    <td>
      Date Initiated:
    </td>
    <td>
      <asp:Label ID="lblDateInitiated" runat="server" />
    </td>
  </tr>
  <tr id="trDailyHours" runat="server">
    <td>
      Daily Hours of Therapy:
    </td>
    <td>
      <asp:Label ID="lblDailyHours" runat="server" />
    </td>
  </tr>
  <tr id="trResetClock" runat="server">
    <td>
      Set Clock to 0 Hours:
    </td>
    <td>
      <asp:Label ID="lblResetClock" runat="server" />
    </td>
  </tr>
</table>