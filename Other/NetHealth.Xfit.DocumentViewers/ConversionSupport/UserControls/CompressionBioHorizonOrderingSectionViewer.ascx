<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionBioHorizonOrderingSectionViewer" Codebehind="CompressionBioHorizonOrderingSectionViewer.ascx.cs" %>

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

      <div id="divCompressionGarmentDetails" runat="server" class="Section">
				<table width="100%">
				  <tr>
					<td class="TwoCells" align="left" valign="top">
					  <asp:Label ID="lblCompressionGarmentDetailsText" CssClass="SubHeading" runat="server" Text="Compression Garments:" />
					</td>
				  </tr>
				</table>
				<table id="tblCompressionGarment" runat="server">
				  <tr runat="server" id="trCompressionWrapOptions">
					<td style="vertical-align:top;">
					  <asp:Label runat="server" ID="lblCompressionGarmentQuestion" Text="Select a compression garment if applicable:"></asp:Label>
					  <div style="padding-left:25px;">
						<div runat="server" id="CompressioGarmentDetails">
						  <asp:Image ID="imgGarmentA6545" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblA6545Text" runat="server" /><br />
						  <asp:Image ID="imgGarmentA6531" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblA6531Text" runat="server" /><br />
						  <asp:Image ID="imgGarmentNone" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblGarmentNoneText" runat="server" /><br />
						</div>
					  </div>
					</td>
				  </tr>
				</table>
				<table id="tblCompressionGarmentProducts" runat="server">
				  <tr runat="server" id="trCircAidMediJuxtaLite">
					<td style="padding-left:50px;">
					  <asp:Image ID="imgCircAidMediJuxtaLite" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblCircAidMediJuxtaLiteText" runat="server" /><br />
					</td>
				  </tr>
				  <tr runat="server" id="trMediUlcerKit">
					<td style="padding-left:50px;">
					  <asp:Image ID="imgMediUlcerKit" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblMediUlcerKitText" runat="server" /><br />
					</td>
				  </tr>
				</table>  
			</div>
			<div id="divCompressionMeasurementsDetails" runat="server" class="Section centered">
				<table id="tblCompressionMeasurementsDetails" runat="server" style="width: 100%;">
					<tr runat="server" id="trCompressionMeasurements">
						<td class="TwoCells" valign="top" align="left" runat="server" id="tdCompressionMeasurementsLeft">
							<table style="width: 100%;">
								<!-- Compression Measurements Section Properties | Column 2-->
								<tr runat="server" id="trGarmentLeftAnkleMeasurement">
									<td>
										<asp:Label ID="lblGarmentLeftAnkleMeasurementText" runat="server" Text="Left Ankle Circumference:" />
									</td>
									<td>
										<asp:Label ID="lblGarmentLeftAnkleMeasurement" runat="server" />
										<% Response.Write(MeasurementUnit); %>
									</td>
								</tr>
								<tr runat="server" id="trGarmentLeftCalfMeasurement">
									<td>
										<asp:Label ID="lblGarmentLeftCalfMeasurementText" runat="server" Text="Left Calf Circumference:" />
									</td>
									<td>
										<asp:Label ID="lblGarmentLeftCalfMeasurement" runat="server" />
										<% Response.Write(MeasurementUnit); %>
									</td>
								</tr>
								<tr runat="server" id="trGarmentLeftLengthOfHeelToKnee">
									<td>
										<asp:Label ID="lblGarmentLeftLengthOfHeelToKneeText" runat="server" Text="Length from knee crease to floor:"  />
									</td>
									<td>
										<asp:Label ID="lblGarmentLeftLengthOfHeelToKnee" runat="server" />
										<% Response.Write(MeasurementUnit); %>
									</td>
								</tr>
							</table>
						</td>
						<td class="vd">
							&nbsp;
						</td>
						<td class="TwoCells" valign="top" align="left">
							<table style="width: 100%;">
								<!-- Compression Measurements Section Properties | Column 1 -->
								<tr runat="server" id="trGarmentRightAnkleMeasurement">
									<td>
										<asp:Label ID="lblGarmentRightAnkleMeasurementText" runat="server" Text="Right Ankle Circumference:" />
									</td>
									<td>
										<asp:Label ID="lblGarmentRightAnkleMeasurement" runat="server" />
										<% Response.Write(MeasurementUnit); %>
									</td>
								</tr>
								<tr runat="server" id="trGarmentRightCalfMeasurement">
									<td>
										<asp:Label ID="lblGarmentRightCalfMeasurementText" runat="server" Text="Right Calf Circumference:" />
									</td>
									<td>
										<asp:Label ID="lblGarmentRightCalfMeasurement" runat="server" />
										<% Response.Write(MeasurementUnit); %>
									</td>
								</tr>
								<tr runat="server" id="trGarmentRightLengthOfHeelToKnee">
									<td>
										<asp:Label ID="lblGarmentRightLengthOfHeelToKneeText" runat="server" Text="Length from knee crease to floor:"  />
									</td>
									<td>
										<asp:Label ID="lblGarmentRightLengthOfHeelToKnee" runat="server" />
										<% Response.Write(MeasurementUnit); %>
									</td>
								</tr>
							</table>
						</td>
					</tr>
				</table>
			</div>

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