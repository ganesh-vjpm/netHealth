<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSBioHorizonCompressionSectionViewer" Codebehind="WPSBioHorizonCompressionSectionViewer.ascx.cs" %>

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
              <asp:Image ID="imgA6545" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblA6545Text" runat="server" /><br />
              <asp:Image ID="imgA6531" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblA6531Text" runat="server" /><br />
              <asp:Image ID="imgNone" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblNoneText" runat="server" /><br />
            </div>
          </div>
        </td>
      </tr>
    </table>
    <table id="tblCompressionWrapProducts" runat="server">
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