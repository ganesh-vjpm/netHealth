<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_NonComplianceDocumentViewer" Codebehind="NonComplianceDocumentViewer.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgItems" runat="server">
  <table id="tblMain" runat="server" width="100%">
    <tr>
      <td class="TwoCells">
        <table id="tblLeft" runat="server" style="width: 100%;">
          <tr id="trWound" runat="server">
            <td>
              Wound Visits:
            </td>
            <td>
              <asp:Label ID="lblWoundVisits" runat="server" />
            </td>
          </tr>
          <tr id="trHBO" runat="server">
            <td>
              HBO Visits:
            </td>
            <td>
              <asp:Label ID="lblHBOVisits" runat="server" />
            </td>
          </tr>
          <tr id="trGeneralCompliance" runat="server">
            <td>
              General Compliance:
            </td>
            <td>
              <asp:Label ID="lblGeneralCompliance" runat="server" />
            </td>
          </tr>
          <tr id="trCompression" runat="server">
            <td>
              Compression:
            </td>
            <td>
              <asp:Label ID="lblCompression" runat="server" />
            </td>
          </tr>
          <tr id="trDiet" runat="server">
            <td>
              Diet / Supplements:
            </td>
            <td>
              <asp:Label ID="lblDiet" runat="server" />
            </td>
          </tr>
          <tr id="trDressing" runat="server">
            <td>
              Dressing Changes:
            </td>
            <td>
              <asp:Label ID="lblDressingChanges" runat="server" />
            </td>
          </tr>
          <tr id="trExcercise" runat="server">
            <td>
              Exercise:
            </td>
            <td>
              <asp:Label ID="lblExercise" runat="server" />
            </td>
          </tr>
          <tr id="trGlucoseControl" runat="server">
            <td>
              Glucose Control:
            </td>
            <td>
              <asp:Label ID="lblGlucoseControl" runat="server" />
            </td>
          </tr>
        </table>
      </td>
      <td class="vd">
        &nbsp;
      </td>
      <td class="TwoCells">
        <table id="tblRight" runat="server" style="width: 100%;">
          <tr id="trLimb" runat="server">
            <td>
              Limb Elevation:
            </td>
            <td>
              <asp:Label ID="lblLimbElevation" runat="server" />
            </td>
          </tr>
          <tr id="trMedication" runat="server">
            <td>
              Medication:
            </td>
            <td>
              <asp:Label ID="lblMedication" runat="server" />
            </td>
          </tr>
          <tr id="trOffLoading" runat="server">
            <td>
              Off-Loading / Protection:
            </td>
            <td>
              <asp:Label ID="lblOffloadingProtection" runat="server" />
            </td>
          </tr>
          <tr id="trSmoking" runat="server">
            <td>
              Smoking Cessation:
            </td>
            <td>
              <asp:Label ID="lblSmokingCessation" runat="server" />
            </td>
          </tr>
          <tr id="trCompletion" runat="server">
            <td>
              Completion of Ordered Tests / Studies:
            </td>
            <td>
              <asp:Label ID="lblTestCompletion" runat="server" />
            </td>
          </tr>
          <tr id="trOther" runat="server">
            <td>
              Other:
            </td>
            <td>
              <asp:Label ID="lblOther" runat="server" />
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
