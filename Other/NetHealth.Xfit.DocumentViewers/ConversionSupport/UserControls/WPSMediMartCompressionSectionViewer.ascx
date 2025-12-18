<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WPSMediMartCompressionSectionViewer.ascx.cs" Inherits="WebApplication.UserControls.WPSMediMartCompressionSectionViewer" %>

<div id="divWPSCompressionWrapDetails" runat="server" class="Section">
<table width="100%">
      <tr>
        <td class="TwoCells" align="left" valign="top" style="border-bottom: 1px solid black;">
          <asp:Label ID="lblCompressionDetailsText" runat="server" />
        </td>
      </tr>
    </table>
<table runat="server" id="tblCompressionMeasurementsUnitOfMeasure">
        <tr>
            <td valign="top" class="TwoCells" id="tdCompressionMeasurementsUnitOfMeasure" runat="server">
                <table>
                    <tr runat="server" id="trCompressionMeasurementsUnitOfMeasureSection">
                        <td>
                            <asp:Label ID="lblIncludeCompressionOrderText" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblIncludeCompressionOrder" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
</table>

<table runat="server" id="tblCompressionMeasurements">
        <tr runat="server" id="trIsCustomGarmentCompression">
            <td colspan="3">
                <asp:Label ID="lblIsCustomGarmentCompression" runat="server"></asp:Label>
                <asp:CheckBox runat="server" ID="cbIsCustomGarmentCompression" /><br />
                <asp:Label ID="lblCustomGarmentNotification" runat="server" Visible="false" CssClass="CallOut" ></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" class="TwoCells" id="tdCompressionMeasurementsLeft" runat="server">
                <table style="width: 100%;">
                    <tr runat="server" id="trLeftAnkleMeasurement">
                        <td>
                            <asp:Label ID="lblLeftAnkleMeasurementText" runat="server" />

                        </td>
                        <td>
                            <asp:Label ID="lblLeftAnkleMeasurement" runat="server" />
                            <% Response.Write(CompressionMeasurementUnit); %>
                        </td>
                    </tr>
                    <tr runat="server" id="trLeftCalfMeasurement">
                        <td>
                            <asp:Label ID="lblLeftCalfMeasurementText" runat="server" />

                        </td>
                        <td>
                            <asp:Label ID="lblLeftCalfMeasurement" runat="server" />
                            <% Response.Write(CompressionMeasurementUnit); %>
                        </td>
                    </tr>
                    <tr runat="server" id="trLeftLengthOfHeelToKnee">
                        <td>
                            <asp:Label ID="lblLeftLengthOfHeelToKneeText" runat="server" />

                        </td>
                        <td>
                            <asp:Label ID="lblLeftLengthOfHeelToKnee" runat="server" />
                            <% Response.Write(CompressionMeasurementUnit); %>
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
            <td class="vd" style="width: 10px;">&nbsp;
            </td>
            <td valign="top" class="TwoCells">
                <table style="width: 100%;">
                    <tr runat="server" id="trRightAnkleMeasurement">
                        <td>
                            <asp:Label ID="lblRightAnkleMeasurementText" runat="server" /></td>
                        <td>
                            <asp:Label ID="lblRightAnkleMeasurement" runat="server" />
                            <% Response.Write(CompressionMeasurementUnit); %>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightCalfMeasurement">
                        <td>
                            <asp:Label ID="lblRightCalfMeasurementText" runat="server" /></td>
                        <td>
                            <asp:Label ID="lblRightCalfMeasurement" runat="server" />
                            <% Response.Write(CompressionMeasurementUnit); %>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightLengthOfHeelToKnee">
                        <td>
                            <asp:Label ID="lblRightLengthOfHeelToKneeText" runat="server" />

                        </td>
                        <td>
                            <asp:Label ID="lblRightLengthOfHeelToKnee" runat="server" />
                            <% Response.Write(CompressionMeasurementUnit); %>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
</table>

</div>