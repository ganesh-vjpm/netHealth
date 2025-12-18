<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WPSAHWCSCompressionSectionViewer.ascx.cs" Inherits="UserControls_WPSAHWCSCompressionSectionViewer" %>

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
    <table style="width: 100%;">
        <tr id="trCompressionMmHg" visible="false" runat="server">
            <td style="text-align:right;width:50%;padding-right:60px;" >
                <asp:Label ID="lblCompressionMmHgText" runat="server"></asp:Label>
            </td>
            <td style="text-align:left;width:50%;padding-left:60px;" colspan="2">
                <asp:Label ID="lblCompressionMmHg" runat="server"></asp:Label>
                <asp:Label ID="lblCompressionMmHgOther" runat="server" />
            </td>
        </tr>
    </table>
    <table id="tblCompressionMeasurementsDetails" runat="server" visible="false" style="width: 100%;">
        <tr runat="server" id="trCompressionMeasurements">
            <td class="TwoCells" valign="top" align="left" runat="server" id="tdCompressionMeasurementsLeft">
                <table style="width: 100%;">
                    <tr runat="server" id="trLeftAnkleMeasurement">
                        <td style="width: 64%">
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
                                        <tr>
                      <td style="text-decoration:underline;">
                          <asp:Label ID="lblStyle" runat="server" Text="Style:"></asp:Label>
                      </td>
                  </tr>
                      <tr>
                        <td colspan="4">
                            <table style="border-collapse: separate; border-spacing: 10px;">
                                <tr>
                                    <td>
                                        <asp:Image ID="imgStyleAbove" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                                        <asp:Label ID="lblStyleAboveText" runat="server" />
                                    </td>
                                    <td>
                                        <asp:Image ID="imgStyleAnkle" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                                        <asp:Label ID="lblStyleAnkleText" runat="server" />
                                    </td>
                                    
                                    <td>
                                        <asp:Image ID="imgStyleOpen" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                                        <asp:Label ID="lblStyleOpenText" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Image ID="imgStyleBelow" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                                        <asp:Label ID="lblStyleBelowText" runat="server" />
                                    </td>
                                    <td>
                                        <asp:Image ID="imgStyleCalf" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                                        <asp:Label ID="lblStyleCalfText" runat="server" />
                                    </td>
                                    <td>
                                        <asp:Image ID="imgStyleClosed" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                                        <asp:Label ID="lblStyleClosedText" runat="server" />
                                    </td>
                                </tr>
                            </table>                                                                                                                                                 
                        </td>
                    </tr>
                     <tr>
                      <td style="text-decoration:underline;">
                          <asp:Label ID="lblBrand" runat="server" Text="Brand:"></asp:Label>
                      </td>
                  </tr>
                    <tr>
                        <td colspan="4">
                            <table style="border-collapse: separate; width: 100%;">
                                <tr>
                                    <td style="width: 40%;">
                                        <asp:Image ID="imgBrandJuxtaLite" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                                        <asp:Label ID="lblBrandJuxtaLiteText" runat="server" />
                                    </td>
                                    <td style="width: 60%;">
                                         <asp:Image ID="imgBrandMedi" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                                        <asp:Label ID="lblBrandMediText" runat="server" />
                                    </td>
                                    
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Image ID="imgBrandCarolon" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                                        <asp:Label ID="lblBrandCarolonText" runat="server" />
                                    </td>
                                    <td>
                                        <asp:Image ID="imgBrandJobst" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                                        <asp:Label ID="lblBrandJobstText" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Image ID="imgBrandSigvaris" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                                        <asp:Label ID="lblBrandSigvarisText" runat="server" />
                                    </td>
                                    <td>
                                        <asp:Image ID="imgBrandCompreFlexLite" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                                        <asp:Label ID="lblBrandCompreFlexLiteText" runat="server" />
                                    </td>
                                </tr>
                            </table>        
                        </td>
                    </tr>
                </table>
            </td>
            <td class="vd">&nbsp;
            </td>
            <td class="TwoCells" style="vertical-align: top;" align="left">
                <table style="width: 100%;">
                    <tr runat="server" id="trRightAnkleMeasurement">
                        <td style="width: 65%">
                            <asp:Label ID="lblRightAnkleMeasurementText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblRightAnkleMeasurement" runat="server" />
                            <%= CompressionMeasurementUnit %>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightCalfMeasurement">
                        <td>
                            <asp:Label ID="lblRightCalfMeasurementText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblRightCalfMeasurement" runat="server" />
                            <%= CompressionMeasurementUnit %>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightLengthOfHeelToKnee">
                        <td>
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
        
    </table>
</div>