<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionWCSOrderingSectionViewer" Codebehind="CompressionWCSOrderingSectionViewer.ascx.cs" %>

<table style="width: 100%;">
  <tr>
      <td class="TwoCells" style="border-bottom: 1px solid black;" colspan="3">
          <asp:Label ID="lblProductOrderingText" runat="server" class="SectionHeading" />
      </td>
  </tr>
  <tr>
      <td>
      <table style="width:100%;">
        <tr runat="server" id="trPneumaticPumpInfo">
          <td colspan="2">
            <asp:Label ID="lblPnuematicPumpInfoText" runat="server" CssClass="ProductOrderSubHeading" Text="Pneumatic Pump Information:" />
          </td>
        </tr>
        <tr runat="server" id="trDevice">
          <td><asp:Label runat="server" ID="lblDeviceText" /></td>
          <td><asp:Label runat="server" ID="lblDevice" Width="500" /></td>
        </tr>
        <tr id="trHCPCS" runat="server">
          <td colspan="2">
            <asp:Label ID="lblHCPCSText" runat="server" />
            <div style="padding-left:25px;">
              <asp:Label ID="lblHCPCS" runat="server" />
            </div>
          </td>
        </tr>
      </table>
      <table style="width:100%;">
        <tr>
          <td style="vertical-align:top" class="TwoCells">
            <table width="100%;">
              <tr runat="server" id="trTreatmentPressureMin">
                <td><asp:Label runat="server" ID="lblTreatmentPressureText" /></td>
                <td><asp:Label runat="server" ID="lblTreatmentPressureMin" /> <span id="spnTreatmentPressureMinLabel" runat="server">mm/Hg</span></td>
              </tr>
              <tr runat="server" id="trTreatmentPressureMax">
                  <td></td>
                  <td>
                    <span id="spnTreatmentPressureMaxLabel" runat="server"> to <asp:Label runat="server" ID="lblTreatmentPressureMax" /> mm/Hg</span>
                  </td>
              </tr>
              <tr runat="server" id="trFrequency">
                <td><asp:Label runat="server" ID="lblFrequencyText" /></td>
                <td><asp:Label runat="server" ID="lblFrequency" /> <span id="spnFrequencyLabel" runat="server">/Day</span></td>
              </tr>
            </table>
          </td>
          <td class="vd">&nbsp;</td>
          <td style="vertical-align:top" class="TwoCells">
            <table width="100%;">
              <tr runat="server" id="trDuration">
                <td><asp:Label runat="server" ID="lblDurationText" /></td>
                <td><asp:Label runat="server" ID="lblDuration" /> <asp:Label runat="server" ID="lblDurationUnits" /></td>
              </tr>
              <tr runat="server" id="trLengthOfNecessity">
                <td style="vertical-align:top;"><asp:Label runat="server" ID="lblLengthOfNecessityText" /></td>
                <td><asp:Label runat="server" ID="lblLengthOfNecessity" /> months <div id="divRentalLabel" runat="server">99 months = lifetime purchase</div></td>
              </tr>
            </table>
          </td>
        </tr>
      </table>
      <br />
      <span class="ProductOrderSubHeading">Additional Product Information</span> <br />
      <table id="tblSegmentalAppliances" runat="server">
        <tr runat="server" id="trSegmentalAppliances">
          <td style="vertical-align:top;"><asp:Label runat="server" ID="lblSegmentalAppliancesText" /></td>
          <td style="vertical-align:top;">
            <asp:Image ID="imgLegs" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /> Legs
            <div style="padding-left:15px;">
              <asp:Image ID="imgLegsLeft" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /> Left
              <br />
              <asp:Image ID="imgLegsRight" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /> Right
            </div>
          </td>
          <td style="vertical-align:top;">
            <asp:Image ID="imgArms" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /> Arms
            <div style="padding-left:15px;">
              <asp:Image ID="imgArmsLeft" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /> Left
              <br />
              <asp:Image ID="imgArmsRight" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /> Right
            </div>
          </td>
        </tr>
      </table>
			<table runat="server" id="tblShoulderAttachment">
			  <tr runat="server" id="trShoulderAttachment">
				<td><asp:Label runat="server" ID="lblShoulderAttachmentText" /></td>
				<td><asp:Label runat="server" ID="lblShoulderAttachment" /></td>
			  </tr>
			</table>
      <table id="tblAdditionalProducts" runat="server">
        <tr runat="server" id="trAdditionalProducts">
          <td><asp:Label runat="server" ID="lblAdditionalProductsText" />&nbsp;&nbsp;<asp:Label runat="server" ID="lblAdditionalProducts" /></td>
        </tr>
        <tr runat="server" id="trAdditionalProductsDetails" style="display:none;">
          <td>
            <asp:Label runat="server" ID="lblAdditionalProductsDetails" />
          </td>
        </tr>
      </table>
    </td>
  </tr>
</table>