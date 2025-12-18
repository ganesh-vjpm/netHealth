<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionSpectrumOrderingSectionViewer" Codebehind="CompressionSpectrumOrderingSectionViewer.ascx.cs" %>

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
                <td><asp:Label runat="server" ID="lblLengthOfNecessity" /> months <div id="divRentalLabel" runat="server">99 months = lifetime rental</div></td>
              </tr>
            </table>
          </td>
        </tr>
      </table>
      <br />
      <span class="ProductOrderSubHeading">Additional Product Information</span> <br />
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
					<table runat="server" id="tblPatientSizeDetails_E0667" style="display: none; padding: 0px 25px 0px 25px;">
					  <tr>
						<td style="vertical-align:top" class="TwoCells">
						  <table width="100%">
							<tr runat="server" id="trCalfCircumference_E0667">
							  <td><asp:Label ID="lblCalfCircumferenceText_E0667" runat="server" /></td>
							  <td><asp:Label ID="lblCalfCircumference_E0667" runat="server" /> cm</td>
							</tr>
							<tr runat="server" id="trThighCircumference_E0667">
							  <td><asp:Label ID="lblThighCircumferenceText_E0667" runat="server" /></td>
							  <td><asp:Label ID="lblThighCircumference_E0667" runat="server" /> cm</td>
							</tr>
							<tr runat="server" id="trInseam_E0667">
							  <td><asp:Label ID="lblInseamText_E0667" runat="server" /></td>
							  <td><asp:Label ID="lblInseam_E0667" runat="server" /> cm</td>
							</tr>
						  </table>
						</td>
						<td class="vd">&nbsp;</td>
						<td style="vertical-align:top" class="TwoCells">
						  <table width="100%">
							<tr runat="server" id="trPatientHeight_E0667">
							  <td><asp:Label ID="lblPatientHeightText_E0667" runat="server" /></td>
							  <td><asp:Label ID="lblPatientHeight_E0667" runat="server" /> inches</td>
							</tr>
							<tr runat="server" id="trPatientWeight_E0667">
							  <td><asp:Label ID="lblPatientWeightText_E0667" runat="server" /></td>
							  <td><asp:Label ID="lblPatientWeight_E0667" runat="server" /> lbs</td>
							</tr>
						  </table>
						</td>
					  </tr>
					</table>
          <div id="divE0669" runat="server"><asp:Image ID="imgE0669" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblE0669Text" runat="server" /></div>
					  <div style="padding-left:15px; display:none;" runat="server" id="divE0669Details">
					    <asp:Image ID="imgUnilateral_E0669" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblUnilateral_E0669Text" Text="Unilateral" runat="server" />&nbsp;&nbsp;
					    <asp:Image ID="imgBilateral_E0669" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblBilateral_E0669Text" Text="Bilateral" runat="server" />
					  </div>
				  </div>
				</td>
			  </tr>
			</table>
			<table runat="server" id="tblPatientSizeDetails" style="display: none; padding: 0px 25px 0px 25px;">
			  <tr>
				<td style="vertical-align:top" class="TwoCells">
				  <table width="100%">
					<tr runat="server" id="trCalfCircumference">
					  <td><asp:Label ID="lblCalfCircumferenceText" runat="server" /></td>
					  <td><asp:Label ID="lblCalfCircumference" runat="server" /> cm</td>
					</tr>
					<tr runat="server" id="trThighCircumference">
					  <td><asp:Label ID="lblThighCircumferenceText" runat="server" /></td>
					  <td><asp:Label ID="lblThighCircumference" runat="server" /> cm</td>
					</tr>
					<tr runat="server" id="trInseam">
					  <td><asp:Label ID="lblInseamText" runat="server" /></td>
					  <td><asp:Label ID="lblInseam" runat="server" /> cm</td>
					</tr>
				  </table>
				</td>
				<td class="vd">&nbsp;</td>
				<td style="vertical-align:top" class="TwoCells">
				  <table width="100%">
					<tr runat="server" id="trPatientHeight">
					  <td><asp:Label ID="lblPatientHeightText" runat="server" /></td>
					  <td><asp:Label ID="lblPatientHeight" runat="server" /> inches</td>
					</tr>
					<tr runat="server" id="trPatientWeight">
					  <td><asp:Label ID="lblPatientWeightText" runat="server" /></td>
					  <td><asp:Label ID="lblPatientWeight" runat="server" /> lbs</td>
					</tr>
				  </table>
				</td>
			  </tr>
			</table>

			<table id="tblCompressionWrapSystem" runat="server" style="padding: 0px 25px 0px 25px;">
			  <tr id="trCompressionWrapSystem">
				<td>
				  <asp:Label ID="lblCompressionWrapSystemText" runat="server" Text="Select a Compression Wrap System if necessary:" />
				</td>
			  </tr>
			  <tr runat="server" id="trCompressionWrapSystem2">
				<td style="vertical-align:top;">
				  <div style="padding-left:25px;">
					<div runat="server" id="CompressionWrapSystemDetails">
					  <asp:Image ID="imgJuxtaLite" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblJuxtaLite_E0669Text" Text="JuxtaLite" runat="server" /><br />
					  <asp:Image ID="imgCompreFitBK" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblCompreFitBKText" Text="CompreFit BK" runat="server" /><br />
					  <asp:Image ID="imgFarrowWrap" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblFarrowWrapText" Text="FarrowWrap" runat="server" /><br />
					  <asp:Image ID="imgNone" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblNoneText" Text="None" runat="server" />
					</div>
				  </div>
				</td>
			  </tr>
			</table>
			<table id="tblCompressionWrapSystemMeasurements" runat="server" style="display: none; padding: 0px 25px 0px 25px;">
			  <tr>
				<td style="vertical-align:top">
				  <table width="100%">
					<tr runat="server" id="trMidCalfCircumference">
					  <td><asp:Label ID="lblMidCalfCircumferenceText" runat="server" /></td>
					  <td><asp:Label ID="lblMidCalfCircumference" runat="server" /> inches</td>
					</tr>
					<tr runat="server" id="trFootLength">
					  <td><asp:Label ID="lblFootLengthText" runat="server" /></td>
					  <td><asp:Label ID="lblFootLength" runat="server" /> inches</td>
					</tr>
					<tr runat="server" id="trAnkleCircumference">
					  <td><asp:Label ID="lblAnkleCircumferenceText" runat="server" /></td>
					  <td><asp:Label ID="lblAnkleCircumference" runat="server" /> inches</td>
					</tr>
					<tr runat="server" id="trKneeToFloorLength">
					  <td><asp:Label ID="lblKneeToFloorLengthText" runat="server" /></td>
					  <td><asp:Label ID="lblKneeToFloorLength" runat="server" /> inches</td>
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
    </td>
  </tr>
</table>