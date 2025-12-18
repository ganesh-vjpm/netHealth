<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSMedlineCompressionSectionViewer" Codebehind="WPSMedlineCompressionSectionViewer.ascx.cs" %>
<div id="divWPSCompressionWrapDetails" runat="server" class="Section">
    <table width="100%">
      <tr>
        <td class="TwoCells" align="left" valign="top" style="border-bottom: 1px solid black;">
          <asp:Label ID="lblCompressionDetailsText" runat="server" />
        </td>
      </tr>
    </table>
    <table id="tblCompressionWrapSystem" runat="server">
      <tr runat="server" id="trIncludesCompression">
        <td style="vertical-align: top;">
          <table>
              <tr>
                  <td style="width: 350px">Does this order include Compression?</td>
                  <td><asp:Label runat="server" id="lblIncludesCompression" /></td>
              </tr>
          </table>
        </td>
      </tr>
      <tr runat="server" id="trCompressionWrapOptions">
        <td style="vertical-align:top;">
          <asp:Label runat="server" ID="lblCompressionWrapQuestion" Text="<u>Select Compression Garment</u>:"></asp:Label>
          <div style="padding-left:25px;">
            <div runat="server" id="CompressionWrapSystemDetails">
              <asp:Image ID="imgOther" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblOther" runat="server" /><br />
              <asp:Image ID="imgComprecares" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" /><asp:Label ID="lblComprecares" runat="server" /><br />
            </div>
          </div>
        </td>
      </tr>
    </table>
</div>
<div id="divWPSCompressionMeasurementsDetails" runat="server" class="Section centered">
    <table id="tblCompressionMeasurementsDetails" runat="server" style="width: 100%;">
        <tr id="trCompressionMmHg" runat="server">
            <td style="text-align:left" colspan="3">
                <asp:Label ID="lblCompressionMmHgText" runat="server"></asp:Label>: 
                <asp:Label ID="lblCompressionMmHg" runat="server"></asp:Label>
            </td>
        </tr>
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
                     <tr>
                        <td colspan="4">
                            <table style="border-collapse: separate; border-spacing: 10px;">
                                <tr>
                                    <td>
                                        <asp:Image ID="imgStyleAbove" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
                                        <asp:Label ID="lblStyleAboveText" runat="server" />
                                    </td>
                                    <td>
                                        <asp:Image ID="imgStyleCalf" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
                                        <asp:Label ID="lblStyleCalfText" runat="server" />
                                    </td>
                                    <td>
                                        <asp:Image ID="imgStyleOpen" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
                                        <asp:Label ID="lblStyleOpenText" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Image ID="imgStyleBelow" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
                                        <asp:Label ID="lblStyleBelowText" runat="server" />
                                    </td>
                                    <td>
                                        <asp:Image ID="imgStyleAnkle" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
                                        <asp:Label ID="lblStyleAnkleText" runat="server" />
                                    </td>
                                    <td>
                                        <asp:Image ID="imgStyleClosed" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
                                        <asp:Label ID="lblStyleClosedText" runat="server" />
                                    </td>
                                </tr>
                            </table>                                                                                                                                                 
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
    <table id="tblComprecaresCompressionMeasurementsDetails" runat="server" width="100%" style="text-align: left;">
        <tr>
            <td colspan="2"><asp:Label runat="server" ID="lblComprecaresLeft" /></td>
            <td colspan="2"><asp:Label runat="server" ID="lblComprecaresRight" /></td>
        </tr>
        <tr>
            <td style="width: 10%;">A:</td>
            <td style="width: 40%;"><asp:Label runat="server" ID="lblComprecaresLeftA" /></td>
            <td style="width: 10%;">A:</td>
            <td style="width: 40%;"><asp:Label runat="server" ID="lblComprecaresRightA" /></td>
        </tr>
        <tr>
            <td>B:</td>
            <td><asp:Label runat="server" ID="lblComprecaresLeftB" /></td>
            <td>B:</td>
            <td><asp:Label runat="server" ID="lblComprecaresRightB" /></td>
        </tr>
        <tr>
            <td>C:</td>
            <td><asp:Label runat="server" ID="lblComprecaresLeftC" /></td>
            <td>C:</td>
            <td><asp:Label runat="server" ID="lblComprecaresRightC" /></td>
        </tr>
        <tr>
            <td>C1:</td>
            <td><asp:Label runat="server" ID="lblComprecaresLeftC1" /></td>
            <td>C1:</td>
            <td><asp:Label runat="server" ID="lblComprecaresRightC1" /></td>
        </tr>
        <tr>
            <td>G:</td>
            <td><asp:Label runat="server" ID="lblComprecaresLeftG" /></td>
            <td>G:</td>
            <td><asp:Label runat="server" ID="lblComprecaresRightG" /></td>
        </tr>
    </table>
</div>