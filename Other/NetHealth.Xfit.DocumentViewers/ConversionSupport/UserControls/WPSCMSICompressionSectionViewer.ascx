<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSCMSICompressionSectionViewer" Codebehind="WPSCMSICompressionSectionViewer.ascx.cs" %>

<div id="divWPSCompressionWrapDetails" runat="server" class="Section">
    <table width="100%">
      <tr>
        <td class="TwoCells" align="left" valign="top" style="border-bottom: 1px solid black;">
          <asp:Label ID="lblCompressionDetailsText" runat="server" />
        </td>
      </tr>
    </table>
      <table id="tblOpenVenousUlcer" runat="server">
            <tr id="trOpenVenousUlcer" runat="server">
                <td>
                    <asp:Label runat="server" id="lblOpenVenousUlcerQuestionText" Text="Open venous ulcer?"></asp:Label>
                </td>
                <td>
                    <asp:Label runat="server" id="lblOpenVenousUlcer"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Label runat="server" id="lblOpenVenousUlcerTxt" Text="Patient must have open venous ulcer to qualify. Include wound assessment to correspond to appropriate leg."></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Label runat="server" id="lblOvenVenousSelfPayTxt" Text="When no ulcer is present, American Wound Care will call patient for self-pay option."></asp:Label>
                </td>
            </tr>
        </table>
    <table id="tblCompressionWrapSystem" runat="server">
      <tr runat="server" id="trCompressionWrapOptions">
        <td style="vertical-align:top;">
          <asp:Label runat="server" ID="lblCompressionWrapQuestion" Text="<u>Select Garment</u>:"></asp:Label>
          <div style="padding-left:25px;">
            <div runat="server" id="CompressionWrapSystemDetails">
              <asp:Image ID="imgJuxtaLite" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblJuxtaLite" runat="server" /><br />
                <div runat="server" id="divAnklet" style="margin-left:25px">
                    <asp:Image ID="imgAnkletS" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblAnkletS" runat="server" /><br />
                    <asp:Image ID="imgAnkletL" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblAnkletL" runat="server" /><br />
                </div>
              <asp:Image ID="imgMediUlcerKit" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblMediUlcerKit" runat="server" /><br />
                <asp:Image ID="imgCaralon" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblCaralon" runat="server" /><br />
                <asp:Image ID="imgFarrowMed" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblFarrowMed" runat="server" /><br />
                <asp:Image ID="imgJobstUlcerCare" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblJobstUlcerCare" runat="server" /><br />
                <div runat="server" id="divZipper" style="margin-left:25px">
                    Zipper: <asp:Label ID="lblZipperText" runat="server" /> <asp:Label runat="server" id="lblZipper"></asp:Label>
                </div>
              <asp:Image ID="imgOther" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblOther" runat="server" />&nbsp;&nbsp;<asp:Label ID="lblOtherText" runat="server" /><br />
              <asp:Image ID="imgNone" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblNone" runat="server" /><br />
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