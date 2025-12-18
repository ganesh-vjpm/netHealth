<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSCardinalHealthCompressionSectionViewer" Codebehind="WPSCardinalHealthCompressionSectionViewer.ascx.cs" %>
<style type="text/css">
    .CardinalHealthCompressionSubSection {
        padding-left: 20px;
    }

    .CompressionProduct {
        text-align: left;
    }
</style>

<div id="divWPSCompressionWrapDetails" runat="server" class="Section">
    <table width="100%">
        <tr>
            <td class="TwoCells" align="left" valign="top" style="border-bottom: 1px solid black;">
                <asp:Label ID="lblCompressionDetailsText" runat="server" />
            </td>
        </tr>
        <tr>
            <td class="TwoCells" align="left">
                <asp:Label ID="lblIsOrderForCompressionGarment" runat="server" />
            </td>
        </tr>
    </table>
</div>

<div id="divWPSCompressionMeasurementsDetails" runat="server" class="Section centered" visible="false">
    <table id="tblCompressionMeasurementsDetails" runat="server" style="width: 100%;">
        <tr runat="server" id="trCompressionMeasurements">
            <td class="TwoCells" valign="top" align="left" runat="server" id="tdCompressionMeasurementsLeft">
                <table style="width: 100%;">
                    <!-- Compression Measurements Section Properties | Column 2-->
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
                </table>
            </td>
            <td class="vd">&nbsp;
            </td>
            <td class="TwoCells" valign="top" align="left">
                <table style="width: 100%;">
                    <!-- Compression Measurements Section Properties | Column 1 -->
                    <tr runat="server" id="trRightAnkleMeasurement">
                        <td>
                            <asp:Label ID="lblRightAnkleMeasurementText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblRightAnkleMeasurement" runat="server" />
                            <% Response.Write(CompressionMeasurementUnit); %>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightCalfMeasurement">
                        <td>
                            <asp:Label ID="lblRightCalfMeasurementText" runat="server" />
                        </td>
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
        <tr id="trCompressionmmHg" runat="server" visible="false">
            <td colspan="3" class="CompressionProduct">
                <asp:Label ID="lblCompressionmmHgText" runat="server"></asp:Label>
                <asp:Label ID="lblCompressionmmHg" runat="server">
                </asp:Label>
            </td>
        </tr>
    </table>
</div>
