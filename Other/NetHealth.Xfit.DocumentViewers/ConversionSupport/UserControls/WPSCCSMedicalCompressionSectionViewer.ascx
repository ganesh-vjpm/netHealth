<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSCCSMedicalCompressionSectionViewer" Codebehind="WPSCCSMedicalCompressionSectionViewer.ascx.cs" %>

<div id="divWPSCompressionWrapDetails" runat="server" class="Section">
    <table width="100%">
      <tr>
        <td class="TwoCells" align="left" valign="top" style="border-bottom: 1px solid black;">
          <asp:Label ID="lblCompressionDetailsText" runat="server" />
        </td>
      </tr>
    </table>
    <table id="tblCompressionWrapSystem" runat="server">
      <tr runat="server" id="trCompressionWrapOptions">
        <td style="vertical-align:top;">
          <asp:Label runat="server" ID="lblCompressionWrapQuestion" Text="Select a compression garment if applicable:"></asp:Label>
          <div style="padding-left:25px;">
            <div runat="server" id="CompressionWrapSystemDetails">
              <asp:Image ID="imgMedivenDualLayerStockingSystem" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblMedivenDualLayerStockingSystemText" runat="server" /><br />
              <asp:Image ID="imgMedivenPlus" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblMedivenPlusText" runat="server" /><br />
              <asp:Image ID="imgCircaidJuxtaLite" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblCircaidJuxtaLiteText" runat="server" /><br />
              <asp:Image ID="imgCaralon" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblCaralonText" runat="server" /><br />
              <asp:Image ID="imgOther" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblOtherText" runat="server" /><br />
              <table runat="server" id="tblOtherBrandType" visible="false">
                <tr runat="server" id="trOtherBrand">
                    <td style="padding-left:25px;">
                        <asp:Label runat="server" id="lblOtherBrandText"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblOtherBrand" ></asp:Label>
                    </td>
                </tr>
                <tr runat="server" id="trOtherType">
                    <td style="padding-left:25px;">    
                        <asp:Label runat="server" id="lblOtherTypeText"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblOtherType" ></asp:Label>
                    </td>
                </tr>      
                <tr runat="server" id="trMaySubstitute">
                    <td colspan="2" style="padding-left:25px;">
                        <asp:Image ID="imgMaySubstitute" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblMaySubstitute" runat="server" />
                    </td>        
                </tr>
              </table>              
              <asp:Image ID="imgNone" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblNoneText" runat="server" /><br /> 
            </div>
          </div>
        </td>
      </tr>
    </table>
</div>
<div id="divWPSCompressionMeasurementsDetails" runat="server" class="Section centered">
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
                    <tr runat="server" id="trCompressionMmHg">
                        <td>
                            <asp:Label ID="lblCompressionMmHgText" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblCompressionMmHg" runat="server" />
                            <asp:Label ID="lblCompressionMmHgOtherText" runat="server" />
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