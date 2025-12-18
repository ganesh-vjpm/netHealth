<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionWrightTherapyOrderingSectionViewer" Codebehind="CompressionWrightTherapyOrderingSectionViewer.ascx.cs" %>

<table style="width: 100%;">
  <tr>
      <td class="TwoCells" style="border-bottom: 1px solid black;" colspan="3">
          <asp:Label ID="lblProductOrderingText" runat="server" class="SectionHeading" />
      </td>
  </tr>
  <tr>
      <td>
      <table style="width:100%;">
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
						        <span id="spnWrightTreatmentPressureMinLabel" visible="false" runat="server"><asp:Label runat="server" ID="lblWrightTreatmentPressureMin" /> mm/Hg</span>
                    <span id="spnTreatmentPressureMaxLabel" runat="server"> to <asp:Label runat="server" ID="lblTreatmentPressureMax" /> mm/Hg</span>
                  </td>
              </tr>
              <tr runat="server" id="trFrequency">
                <td><asp:Label runat="server" ID="lblFrequencyText" /></td>
                <td><asp:Label runat="server" ID="lblFrequency" /></td>
              </tr>
					    <tr runat="server" id="trQuantity">
					      <td><asp:Label runat="server" ID="lblQuantityText" /></td>
					      <td><asp:Label runat="server" ID="lblQuantity" /></td>
					    </tr>
            </table>
          </td>
          <td class="vd">&nbsp;</td>
          <td style="vertical-align:top" class="TwoCells">
            <table width="100%;">
              <tr runat="server" id="trDuration">
                <td><asp:Label runat="server" ID="lblDurationText" /></td>
                <td><asp:Label runat="server" ID="lblDuration" /></td>
              </tr>
              <tr runat="server" id="trLengthOfNecessity">
                <td style="vertical-align:top;"><asp:Label runat="server" ID="lblLengthOfNecessityText" /></td>
                <td><asp:Label runat="server" ID="lblLengthOfNecessity" /> months <div id="divRentalLabel" runat="server">99 months = lifetime</div></td>
              </tr>
            </table>
          </td>
        </tr>
      </table>
      
			<table id="tblApplianceSelection" runat="server">
			  <tr id="trApplianceSelection">
				<td colspan="3" runat="server">
				  <asp:Label ID="lblApplianceSelectionText" runat="server" CssClass="SubHeading" Text="Appliance Selection:" />
				</td>
			  </tr>
			  <tr runat="server" id="trSegmentalAppliances2">
				<td style="vertical-align:top;" colspan="3">
				  <div style="padding-left:25px;">
					<div id="divE0667" runat="server"><asp:Image ID="imgE0667" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblE0667Text" runat="server" /></div>
					<div style="padding-left:15px; display:none;" runat="server" id="divE0667Details">
					  <asp:Image ID="imgUnilateral_E0667" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblUnilateral_E0667Text" Text="Unilateral" runat="server" />&nbsp;&nbsp;
					  <asp:Image ID="imgBilateral_E0667" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblBilateral_E0667Text" Text="Bilateral" runat="server" />
					</div>
					<table runat="server" id="tblLeftRightDetails_E0667" style="display: none; padding: 0px 25px 0px 25px;">
					  <tr>
						<td><asp:Image runat="server" ID="chkLeft_E0667" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="chkLeft_E0667Text" runat="server" Text="Left" /></td>
					  </tr>
					  <tr>
						<td><asp:Image runat="server" ID="chkRight_E0667" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="chkRight_E0667Text" runat="server" Text="Right" /></td>
					  </tr>
					  <tr id="trQuantity_E0667" runat="server">
						<td style="width:250px;"><asp:Label ID="lblQuantityText_E0667" runat="server" /></td>
						<td><asp:Label ID="lblQuantity_E0667" runat="server" /></td>
					  </tr>
					  <tr id="trTreatedSimultaneously_E0667" runat="server">
						<td style="width:250px;"><asp:Label ID="lblTreatedSimultaneouslyText_E0667" runat="server" /></td>
						<td><asp:Label ID="lblTreatedSimultaneously_E0667" runat="server" /></td>
					  </tr>
					</table>
					<div id="divE0668" runat="server"><asp:Image ID="imgE0668" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblE0668Text" runat="server" /></div>
					<div style="padding-left:15px; display:none;" runat="server" id="divE0668Details">
					  <asp:Image ID="imgUnilateral_E0668" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblUnilateral_E0668Text" Text="Unilateral" runat="server" />&nbsp;&nbsp;
					  <asp:Image ID="imgBilateral_E0668" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblBilateral_E0668Text" Text="Bilateral" runat="server" />
					</div>
					<table runat="server" id="tblLeftRightDetails_E0668" style="display: none; padding: 0px 25px 0px 25px;">
					  <tr>
						<td><asp:Image runat="server" ID="chkLeft_E0668" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="chkLeft_E0668Text" runat="server" Text="Left" /></td>
					  </tr>
					  <tr>
						<td><asp:Image runat="server" ID="chkRight_E0668" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="chkRight_E0668Text" runat="server" Text="Right" /></td>
					  </tr>
					  <tr id="trQuantity_E0668" runat="server">
						<td style="width:250px;"><asp:Label ID="lblQuantityText_E0668" runat="server" /></td>
						<td><asp:Label ID="lblQuantity_E0668" runat="server" /></td>
					  </tr>
					  <tr id="trTreatedSimultaneously_E0668" runat="server">
						<td style="width:250px;"><asp:Label ID="lblTreatedSimultaneouslyText_E0668" runat="server" /></td>
						<td><asp:Label ID="lblTreatedSimultaneously_E0668" runat="server" /></td>
					  </tr>
					</table>
				</td>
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
			<table id="tblPumpWithoutSupervision" style="display:none" runat="server">
			  <tr>
				<td align="center"><asp:Image ID="imgPumpWithoutSupervision" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblPumpWithoutSupervisionText" Text="Patient capable of using pump at home without supervision" runat="server" /></td>
			  </tr>
			</table>
    </td>
  </tr>
</table>