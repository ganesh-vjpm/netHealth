<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSApolloMedicalSupplyCompressionSectionViewer" CodeBehind="WPSApolloMedicalSupplyCompressionSectionViewer.ascx.cs" %>

<div id="divWPSCompressionWrapDetails" runat="server" class="Section">
    <table style="width: 100%;">
        <tr>
            <td class="TwoCells" align="left" valign="top" style="border-bottom: 1px solid black;" colspan="3">
                <asp:Label ID="lblCompressionDetailsText" runat="server" />
            </td>
        </tr>
    </table>
</div>
<div id="divWPSCompressionMeasurementsDetails" runat="server" class="Section centered">
    <table style="width: 50%;">
        <tr id="trCompressionOrder" runat="server">
            <td style="width: 50%;">
                <asp:Label ID="lblCompressionOrderText" runat="server"></asp:Label>
            </td>
            <td style="text-align: left;">
                <asp:Label ID="lblCompressionOrder" runat="server">
                </asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblCompressionMeasurementsDetails" runat="server" visible="false" style="width: 100%;">
        <tr runat="server" id="trCompressionMeasurements">
            <td class="TwoCells" valign="top" align="left" runat="server" id="tdCompressionMeasurementsLeft" style="width: 50%;">
                <table style="width: 100%;">
                    <tr runat="server" id="trLeftAnkleMeasurement">
                        <td style="width: 50%;">
                            <asp:Label ID="lblLeftAnkleMeasurementText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblLeftAnkleMeasurement" runat="server" />
                            <%= CompressionMeasurementUnit %>
                        </td>
                    </tr>
                    <tr runat="server" id="trLeftCalfMeasurement">
                        <td>
                            <asp:Label ID="lblLeftCalfMeasurementText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblLeftCalfMeasurement" runat="server" />
                            <%= CompressionMeasurementUnit %>
                        </td>
                    </tr>
                    <tr runat="server" id="trLeftLengthOfHeelToKnee">
                        <td>
                            <asp:Label ID="lblLeftLengthOfHeelToKneeText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblLeftLengthOfHeelToKnee" runat="server" />
                            <%= CompressionMeasurementUnit %>
                        </td>
                    </tr>
                </table>
            </td>
            <td class="vd">&nbsp;
            </td>
            <td class="TwoCells" style="vertical-align: top;" align="left">
                <table style="width: 100%;">
                    <tr runat="server" id="trRightAnkleMeasurement">
                        <td style="width: 50%;">
                            <asp:Label ID="lblRightAnkleMeasurementText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblRightAnkleMeasurement" runat="server" />
                            <%= CompressionMeasurementUnit %>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightCalfMeasurement">
                        <td style="width: 50%;">
                            <asp:Label ID="lblRightCalfMeasurementText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblRightCalfMeasurement" runat="server" />
                            <%= CompressionMeasurementUnit %>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightLengthOfHeelToKnee">
                        <td style="width: 50%;">
                            <asp:Label ID="lblRightLengthOfHeelToKneeText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblRightLengthOfHeelToKnee" runat="server" />
                            <%= CompressionMeasurementUnit %>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trCompressionMmHg" visible="false" runat="server">
            <td colspan="3" style="text-align: left;" >
                <asp:Label ID="lblCompressionMmHgText" runat="server"></asp:Label>
                 <asp:Label ID="lblCompressionMmHg" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</div>
