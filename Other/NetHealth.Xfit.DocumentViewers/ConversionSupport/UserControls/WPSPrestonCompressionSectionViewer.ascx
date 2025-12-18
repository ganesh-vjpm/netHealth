<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSPrestonCompressionSectionViewer" Codebehind="WPSPrestonCompressionSectionViewer.ascx.cs" %>

<style type="text/css">
    .PrestonCompressionSubSection{
        padding-left:20px;
    }
    .CompressionProduct{
        text-align:left;
    }
</style>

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
    <table>
           <tr>
                <td class="CompressionProduct">
                    <asp:Image ID="imgBrandJuxtaLite" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                    <asp:Label ID="lblBrandJuxtaLiteText" runat="server" />
                </td>
            </tr>
             <tr id="trDualLayerJuxaLite" runat="server" visible="false">
                 <td class="PrestonCompressionSubSection">
                    <asp:Label ID="lblDualLayerJuxaLiteText" runat="server"></asp:Label>
                     <asp:Label ID="lblDualLayerJuxaLite" runat="server">
                     </asp:Label>
                 </td>
             </tr>
            <tr>
                <td class="CompressionProduct">
                    <asp:Image ID="imgFarrowWrap" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                    <asp:Label ID="lblFarrowWrap" runat="server"></asp:Label>
                </td>
            </tr>
            <tr id="trFarrowWrap"  runat="server" visible="false">
                 <td class="PrestonCompressionSubSection">
                     <asp:Label ID="lblDualLayerFarrowWrapText" runat="server"></asp:Label>
                     <asp:Label ID="lblDualLayerFarrowWrap" runat="server">
                     </asp:Label>
                 </td>
             </tr>
            <tr>
                <td class="CompressionProduct">
                    <asp:Image ID="imgSingleLayerStocking" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                    <asp:Label ID="lblSingleLayerStocking" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="CompressionProduct">
                    <asp:Image ID="imgDualLayerStocking" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                    <asp:Label ID="lblDualLayerStocking" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="CompressionProduct">
                    <asp:Image ID="imgCompreFlexLITE" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                    <asp:Label ID="lblCompreFlexLITE" runat="server"></asp:Label>                                       
                </td>
            </tr>
            <tr id="trCompreFlexLITE"  runat="server" visible="false">
                 <td class="PrestonCompressionSubSection">
                     <asp:Label ID="lblDualLayerCompreFlexLITEText" runat="server"></asp:Label>
                     <asp:Label ID="lblDualLayerCompreFlexLITE" runat="server"></asp:Label>
                 </td>
             </tr>
            <tr>
                <td class="CompressionProduct">
                    <asp:Image ID="imgOther" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                    <asp:Label ID="lblOther" runat="server"></asp:Label>
                    <asp:Label ID="lblOtherText" runat="server" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr id="trOther"  runat="server" visible="false">
                 <td class="PrestonCompressionSubSection">
                     <asp:Label ID="lblDualLayerOtherText" runat="server"></asp:Label>
                     <asp:Label ID="lblDualLayerOther" runat="server">
                     </asp:Label>
                 </td>
             </tr>
            <tr>
                <td class="CompressionProduct">
                    <asp:Image ID="imgNone" runat="server" CssClass="imgCheck" ImageUrl="~/images/radio_unchecked.gif" />
                    <asp:Label ID="lblNone" runat="server"></asp:Label>
                </td>
            </tr>
    </table>
    <table id="tblCompressionMeasurementsDetails" runat="server" style="width: 100%;" visible="false">
        <tr runat="server" id="trCompressionMeasurements">
            <td class="TwoCells" valign="top" align="left" runat="server" id="tdCompressionMeasurementsLeft">
                <table style="width: 100%;">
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
                </table>
            </td>
            <td class="vd">
                &nbsp;
            </td>
            <td class="TwoCells" valign="top" align="left">
                <table style="width: 100%;">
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