<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionMDSOrderingSectionViewer" Codebehind="CompressionMDSOrderingSectionViewer.ascx.cs" %>

  <table class="DefaultWidth">
  <tr>
      <td class="TwoCells" style="border-bottom: 1px solid black;" colspan="3">
          <asp:Label ID="lblProductOrderingText" runat="server" class="SectionHeading" />
      </td>
  </tr>
    <tr id="trDoNotSubstitute" runat="server">
      <td colspan="2" style="padding-top:15px;">  
          <asp:Label runat="server" id="lblPrescriptionInformation"><u>Prescription Information</u></asp:Label>&nbsp;
           <asp:Image ID="imgDoNotSubstitute" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
          <asp:Label runat="server" ID="lblDoNotSubstituteText" Text="Do not substitute"></asp:Label>
      </td>
    </tr>
    <tr id="trVenaPro" runat="server">
      <td colspan="2" style="padding-top:15px;">
          <asp:Image ID="imgVenaPro" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
           <asp:Label runat="server" ID="lblVenaProText" Text="VenaPro (50mm Hg, 1 min. cycle)"></asp:Label>
            
            <table runat="server" id="tblVenaProSerialNumber" style="display:none">
                <tr runat="server" id="trVenaProSerialNumber">
                    <td>
                        <asp:Label runat="server" id="lblVenaProSerialNumberText" Text="Serial Number (if dispensed in clinic):"></asp:Label>&nbsp;
                        <asp:Label runat="server" id="lblVenaProSerialNumber"></asp:Label>
                    </td>
                </tr>
            </table>
      </td>
    </tr>
    <tr>
        <td colspan="2" style="padding-top:15px;">
            <asp:Image ID="imgAeroWrap" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
            <asp:Label runat="server" ID="lblAeroWrap" Text="AeroWrap"></asp:Label>
        </td>
    </tr>
      <tr id="trAeroWrapQuantity" runat="server">
          <td style="padding-left:20px;">
              Quantity:&nbsp;<asp:Label runat="server" ID="lblAeroWrapQuantity"></asp:Label>
          </td>
      </tr>
      <tr>
          <td colspan="2">
              <div id="divCompressionMeasurementsDetails" runat="server" class="Section centered">
				<table id="tblCompressionMeasurementsDetails" runat="server" style="width: 100%;">
					<tr runat="server" id="trCompressionMeasurements">
						<td class="TwoCells" valign="top" align="left" runat="server" id="tdCompressionMeasurementsLeft">
							<table style="width: 100%;">
								<!-- Compression Measurements Section Properties | Column 2-->
								<tr runat="server" id="trGarmentLeftCalfMeasurement">
									<td>
										<asp:Label ID="lblGarmentLeftCalfMeasurementText" runat="server" Text="Leg 1 Calf Circumference:" />
									</td>
									<td>
										<asp:Label ID="lblGarmentLeftCalfMeasurement" runat="server" />
										<% Response.Write(MeasurementUnit); %>
									</td>
								</tr>

                                <tr runat="server" id="trGarmentLeftAnkleMeasurement">
									<td>
										<asp:Label ID="lblGarmentLeftAnkleMeasurementText" runat="server" Text="Leg 1 Ankle Circumference:" />
									</td>
									<td>
										<asp:Label ID="lblGarmentLeftAnkleMeasurement" runat="server" />
										<% Response.Write(MeasurementUnit); %>
									</td>
								</tr>
								
								<tr runat="server" id="trGarmentLeftLengthOfHeelToKnee">
									<td>
										<asp:Label ID="lblGarmentLeftLengthOfHeelToKneeText" runat="server" Text="Leg 1 Foot Circumference:"  />
									</td>
									<td>
										<asp:Label ID="lblGarmentLeftFootMeasurement" runat="server" />
										<% Response.Write(MeasurementUnit); %>
									</td>
								</tr>
							</table>
						</td>
						<td class="vd">
							&nbsp;
						</td>
						<td class="TwoCells" valign="top" align="left">
							<table style="width: 100%;" id="tblCompressionMeasurementsRight" runat="server">
								<!-- Compression Measurements Section Properties | Column 1 -->
									<tr runat="server" id="trGarmentRightCalfMeasurement">
									<td>
										<asp:Label ID="lblGarmentRightCalfMeasurementText" runat="server" Text="Leg 2 Calf Circumference:" />
									</td>
									<td>
										<asp:Label ID="lblGarmentRightCalfMeasurement" runat="server" />
										<% Response.Write(MeasurementUnit); %>
									</td>
								</tr>
                                <tr runat="server" id="trGarmentRightAnkleMeasurement">
									<td>
										<asp:Label ID="lblGarmentRightAnkleMeasurementText" runat="server" Text="Leg 2 Ankle Circumference:" />
									</td>
									<td>
										<asp:Label ID="lblGarmentRightAnkleMeasurement" runat="server" />
										<% Response.Write(MeasurementUnit); %>
									</td>
								</tr>							
								<tr runat="server" id="trGarmentRightLengthOfHeelToKnee">
									<td>
										<asp:Label ID="lblGarmentRightLengthOfHeelToKneeText" runat="server" Text="Leg 2 Foot Circumference:"  />
									</td>
									<td>
										<asp:Label ID="lblGarmentRightFootMeasurement" runat="server" />
										<% Response.Write(MeasurementUnit); %>
									</td>
								</tr>
							</table>
						</td>
					</tr>
				</table>
			</div>
          </td>
      </tr>
    <tr id="trOtherIPCDevice" runat="server">
      <td colspan="2" style="padding-top:15px;">
          <asp:Image ID="imgOtherIPCDevice" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
           <asp:Label runat="server" ID="lblOtherIPCDeviceText" Text="Other IPC Device"></asp:Label>

            <table runat="server" id="tblOtherIPCDeviceSerialNumber" style="display:none">
                <tr runat="server" id="trOtherIPCDeviceSerialNumber">
                    <td>
                        <asp:Label runat="server" id="lblOtherIPCDeviceSerialNumberText" Text="Serial Number (if dispensed in clinic):"></asp:Label>&nbsp;
                        <asp:Label runat="server" id="lblOtherIPCDeviceSerialNumber"></asp:Label>
                    </td>
                </tr>
            </table>
      </td>
    </tr>
    <tr id="trOtherMDS" runat="server">
      <td colspan="2" style="padding-top:15px;">
          <asp:Image ID="imgOtherMDS" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
           <asp:Label runat="server" ID="lblOtherMDSText" Text="Other"></asp:Label>

            <asp:Label runat="server" id="lblOtherMDSSpecify" style="display:none"></asp:Label>
            <table runat="server" id="tblOtherMDSSerialNumber" style="display:none">
                <tr runat="server" id="trOtherMDSSerialNumber">
                    <td>
                        <asp:Label runat="server" id="lblOtherMDSSerialNumberText" Text="Serial Number (if dispensed in clinic):"></asp:Label>&nbsp;
                        <asp:Label runat="server" id="lblOtherMDSSerialNumber"></asp:Label>
                    </td>
                </tr>
            </table>
      </td>
    </tr>
    </table>