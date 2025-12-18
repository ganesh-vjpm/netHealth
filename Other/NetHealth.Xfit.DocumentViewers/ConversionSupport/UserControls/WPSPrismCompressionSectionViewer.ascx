<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSPrismCompressionSectionViewer" Codebehind="WPSPrismCompressionSectionViewer.ascx.cs" %>

<div id="divWPSCompressionWrapDetails" runat="server" class="Section">
    <table width="100%">
      <tr>
        <td class="TwoCells" align="left" valign="top" style="border-bottom: 1px solid black;">
          <asp:Label ID="lblCompressionDetailsText" runat="server" />
        </td>
      </tr>
    </table>
</div>
<div id="divWPSCompressionMeasurementsDetails" runat="server" class="Section centered">
<table runat="server" id="tblCompressionMeasurementsUnitOfMeasure" style="width:100%;">
    <tr>
      <td valign="top" class="TwoCells" id="tdCompressionMeasurementsUnitOfMeasure" runat="server">
        <table>
            <tr runat="server" id="trCompressionMeasurementsUnitOfMeasureSection">
                <td>
                    <asp:Label ID="lblCompressionMeasurementsUnitOfMeasure" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Image ID="imgCentimeters" runat="server" ImageUrl="~/images/radio_unchecked.gif" /> centimeters &nbsp;
                    <asp:Image ID="imgInches" runat="server" ImageUrl="~/images/radio_unchecked.gif" /> inches
                </td>
            </tr>
        </table>
       </td>
      <td style="width:10px;">
        &nbsp;
      </td>
      <td valign="top" class="TwoCells">
        <table>
             <tr runat="server" id="trProductTypeOrBrandName">
                <td style="text-align:left;">
                    <asp:Label ID="lblProductTypeOrBrandNameText" runat="server"></asp:Label>
                </td>
                <td style="text-align:left;">
                    <asp:Label ID="lblProductTypeOrBrandName" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
      </td>
    </tr>
  </table>
    <table id="tblCompressionMeasurementsDetails" runat="server" style="width:100%;">
        <tr runat="server" id="trCompressionMeasurements">
            <td class="TwoCells" valign="top" align="left" runat="server" id="tdCompressionMeasurementsLeft">
                <table>
                    <!-- Compression Measurements Section Properties | Column 2-->
                    <tr runat="server" id="trLeftAnkleMeasurement">
                        <td>
                            <asp:Label ID="lblLeftAnkleMeasurementText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblLeftAnkleMeasurement" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
                        </td>
                    </tr>
                    <tr runat="server" id="trLeftCalfMeasurement">
                        <td>
                            <asp:Label ID="lblLeftCalfMeasurementText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblLeftCalfMeasurement" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
                        </td>
                    </tr>
                    <tr runat="server" id="trLeftLengthOfHeelToKnee">
                        <td>
                            <asp:Label ID="lblLeftLengthOfHeelToKneeText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblLeftLengthOfHeelToKnee" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
                        </td>
                    </tr>
                    <tr id="trCompressionMmHg" runat="server">
                        <td>
                            <asp:Label ID="lblCompressionMmHgText" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblCompressionMmHg" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
            <td class="vd">
                &nbsp;
            </td>
            <td class="TwoCells" valign="top" align="left">
                <table>
                    <!-- Compression Measurements Section Properties | Column 1 -->
                    <tr runat="server" id="trRightAnkleMeasurement">
                        <td>
                            <asp:Label ID="lblRightAnkleMeasurementText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblRightAnkleMeasurement" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightCalfMeasurement">
                        <td>
                            <asp:Label ID="lblRightCalfMeasurementText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblRightCalfMeasurement" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightLengthOfHeelToKnee">
                        <td>
                            <asp:Label ID="lblRightLengthOfHeelToKneeText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblRightLengthOfHeelToKnee" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</div>