<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionMedSolOrderingSectionViewer" Codebehind="CompressionMedSolOrderingSectionViewer.ascx.cs" %>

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
		  <td style="vertical-align:top;">
            <asp:Image ID="imgAbdominal" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /> Pants/Abdominal
          </td>
		  <td style="vertical-align:top;">
            <asp:Image ID="imgChest" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /> Chest/Trunk
          </td>
        </tr>
      </table>
			<table runat="server" id="tblShoulderAttachment">
			  <tr runat="server" id="trShoulderAttachment">
				<td><asp:Label runat="server" ID="lblShoulderAttachmentText" /></td>
				<td><asp:Label runat="server" ID="lblShoulderAttachment" /></td>
			  </tr>
			</table>
			<table runat="server" id="tblNeedsAmputeeCuff">
			  <tr runat="server" id="trNeedsAmputeeCuff">
				<td><asp:Label runat="server" ID="lblNeedsAmputeeCuffText" /></td>
				<td><asp:Label runat="server" ID="lblNeedsAmputeeCuff" /></td>
			  </tr>
			</table>
			<table runat="server" id="tblSeverityOfPitting" visible="false">
			  <tr runat="server" id="trSeverityOfPitting">
				<td><asp:Label runat="server" ID="lblSeverityOfPittingText" /></td>
				<td><asp:Label runat="server" ID="lblSeverityOfPitting" /></td>
			  </tr>
			</table>
			<table runat="server" id="tblLEA" visible="false">
			  <tr>
				<td><span class="ProductOrderSubHeading">Lower Extremity Measurements:</span></td>
			  </tr>
			  <tr id="trCalfPoint" runat="server">
				  <td colspan="3" style="padding-left:15px;">
					  <span style="text-decoration:underline;">Calf</span>
					  <table style="width: 100%;"> 
						  <tr>
							  <td style="width: 217px;" id="tdCalfPoint" runat="server">
								  Point of Measurement:
								  <asp:Label ID="lblCalfPointOfMeasurementDistance" runat="server"></asp:Label>
								  <% Response.Write(MeasurementUnit); %>
							  </td>
							  <td style="width: 175px;" id="tdCalfReference" runat="server">
								  From:
								  <asp:Label ID="lblCalfPointOfMeasurementReference" runat="server"></asp:Label>
							  </td>
							  <td style="width: 140px;">
								  Left:
								  <asp:Label ID="lblLeftCalfMeasurement" runat="server"></asp:Label>
								  <% Response.Write(MeasurementUnit); %>
							  </td>
							  <td>
								  Right:
								  <asp:Label ID="lblRightCalfMeasurement" runat="server"></asp:Label>
								  <% Response.Write(MeasurementUnit); %>
							  </td>
						  </tr>
					  </table>
				  </td>
			  </tr>
			  <tr id="trAnklePoint" runat="server">
				  <td colspan="3" style="padding-left:15px;">
					  <span style="text-decoration:underline;">Ankle</span>
					  <table style="width: 100%;">
						  <tr>
							  <td style="width: 217px;" id="tdAnklePoint" runat="server">
								  Point of Measurement:
								  <asp:Label ID="lblAnklePointOfMeasurementDistance" runat="server"></asp:Label>
								  <% Response.Write(MeasurementUnit); %>
							  </td>
							  <td style="width: 175px;" id="tdAnkleReference" runat="server">
								  From:
								  <asp:Label ID="lblAnklePointOfMeasurementReference" runat="server"></asp:Label>
							  </td>
							  <td style="width: 140px;">
								  Left:
								  <asp:Label ID="lblLeftAnkleMeasurement" runat="server"></asp:Label>
								  <% Response.Write(MeasurementUnit); %>
							  </td>
							  <td>
								  Right:
								  <asp:Label ID="lblRightAnkleMeasurement" runat="server"></asp:Label>
								  <% Response.Write(MeasurementUnit); %>
							  </td>
						  </tr>
					  </table>
				  </td>
			  </tr>
			  <tr id="trFootPoint" runat="server">
				  <td colspan="3" style="padding-left:15px;">
					  <span style="text-decoration:underline;">Foot</span>
					  <table style="width: 100%;">
						  <tr>
							  <td style="width: 217px;" id="tdFootPoint" runat="server">
								  Point of Measurement:
								  <asp:Label ID="lblFootPointOfMeasurementDistance" runat="server"></asp:Label>
								  <% Response.Write(MeasurementUnit); %>
							  </td>
							  <td style="width: 175px;" id="tdFootReference" runat="server">
								  From:
								  <asp:Label ID="lblFootPointOfMeasurementReference" runat="server"></asp:Label>
							  </td>
							  <td style="width: 140px;">
								  Left:
								  <asp:Label ID="lblLeftFootMeasurement" runat="server"></asp:Label>
								  <% Response.Write(MeasurementUnit); %>
							  </td>
							  <td>
								  Right:
								  <asp:Label ID="lblRightFootMeasurement" runat="server"></asp:Label>
								  <% Response.Write(MeasurementUnit); %>
							  </td>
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