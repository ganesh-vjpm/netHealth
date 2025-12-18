<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSByramCompressionSection" Codebehind="WPSByramCompressionSection.ascx.cs" %>

<script type="text/javascript">
    var ddlCompressionMmHg = '#<%= ddlCompressionMmHg.ClientID %>';
    var trCompressionWarning = '#<%= trCompressionWarning.ClientID %>';
    $(document).ready(function () {        
        $(ddlCompressionMmHg).change(function(){
            if ($(ddlCompressionMmHg).val() === "30-40 mmHg") {
                $(trCompressionWarning).show();
            } else {
                $(trCompressionWarning).hide();
            }
        });
    });

</script>

<asp:HiddenField ID="hdnCompressionMeasurementUnit" runat="server"/>
<WoundExpert:ContentGroup ID="cgCompressionMeasurements" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG">
    <table style="width:100%;">
        <tr id="trCompressionMmHg" runat="server">
            <td style="text-align:right;width:50%;padding-right:60px;">
                <asp:Label ID="lblCompressionMmHg" runat="server"></asp:Label>
            </td>
            <td style="text-align:left;width:50%;padding-left:60px;">
                <WoundExpert:DropDownList ID="ddlCompressionMmHg" runat="server">
                </WoundExpert:DropDownList>
            </td>
        </tr>
        <tr id="trCompressionWarning" runat="server" style="display:none;">
            <td colspan="5" style="text-align:center;">
                <asp:Label ID="lblCompressionWarning" runat="server" CssClass="CallOut">An open venous stasis ulcer is required for coverage by Medicare.</asp:Label>
            </td>
        </tr>
    </table>             
  <table id="tblCompressionMeasurements" runat="server" style="width:100%;">
    <tr>
      <td valign="top" class="TwoCells" id="tdCompressionMeasurementsLeft" runat="server">
        <table style="width:100%;">
          <tr runat="server" id="trCompressionMeasurementsLeftLegSection">
            <td style="text-decoration:underline">
                <asp:Label ID="lblCompressionMeasurementsLeftLegSection" runat="server" />               
            </td>
          </tr>
          <tr runat="server" id="trLeftAnkleMeasurement">
            <td>
                <asp:Label ID="lblLeftAnkleMeasurement" runat="server" />
            </td>
            <td>
              <asp:Textbox ID="tbxLeftAnkleMeasurement" Width="50" runat="server" />  <%= CompressionMeasurementUnit %>
                <asp:CompareValidator ID="valGarmentAML" ControlToValidate="tbxLeftAnkleMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="*<br/>Invalid Number"
                      ErrorMessage="Left Ankle Circumference must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trLeftCalfMeasurement">
            <td>
                <asp:Label ID="lblLeftCalfMeasurement" runat="server" />
            </td>
            <td>
              <asp:Textbox ID="tbxLeftCalfMeasurement" Width="50" runat="server" /> <%= CompressionMeasurementUnit %>
                <asp:CompareValidator ID="valGarmentCML" ControlToValidate="tbxLeftCalfMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="*<br/>Invalid Number"
                      ErrorMessage="Left Calf Circumference must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trLeftLengthOfHeelToKnee">
            <td>
                <asp:Label ID="lblLeftLengthOfHeelToKnee" runat="server" />
            </td>
            <td>
              <asp:Textbox ID="tbxLeftLengthOfHeelToKnee" Width="50" runat="server" /> <%= CompressionMeasurementUnit %>
                <asp:CompareValidator ID="valGarmentLeftLengthOfHeelToKnee" ControlToValidate="tbxLeftLengthOfHeelToKnee" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="*<br/>Invalid Number"
                      ErrorMessage="Length from knee crease to floor must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
        </table>
        <table style="width:100%;">
          <tr>
              <td style="text-decoration:underline;">
                  <asp:Label ID="lblStyle" runat="server" Text="Style:"></asp:Label>
              </td>
          </tr>
            <tr>
                <td style="width:33%;">
                     <asp:RadioButtonList ID="rblAboveBelow" runat="server" RepeatDirection="Vertical">                       
                     </asp:RadioButtonList>
                </td>
                <td style="width:33%;">
                    <asp:RadioButtonList ID="rblAnkeCalf" runat="server" RepeatDirection="Vertical">                                            
                     </asp:RadioButtonList>
                </td>
                <td style="width:33%;">
                    <asp:RadioButtonList ID="rblOpenClosed" runat="server" RepeatDirection="Vertical">
                     </asp:RadioButtonList>
                </td>
            </tr>
             <tr>
              <td style="text-decoration:underline;">
                  <asp:Label ID="Label1" runat="server" Text="Brand:"></asp:Label>
              </td>
          </tr>
            <tr>
                <td colspan="4">
                    <asp:RadioButtonList ID="rbBrand" runat="server" RepeatDirection="Horizontal" RepeatColumns="2" Width="100%">
                    </asp:RadioButtonList>
                </td>
            </tr>
        </table>
      </td>
      <td class="vd" style="width:10px;">
        &nbsp;
      </td>
      <td class="TwoCells" style="vertical-align:top;">
        <table style="width:100%;">
          <tr runat="server" id="trCompressionMeasurementsRightLegSection">
            <td style="text-decoration:underline;">
                <asp:Label ID="lblCompressionMeasurementsRightLegSection" runat="server" />
            </td>
          </tr>
          <tr runat="server" id="trRightAnkleMeasurement">
            <td>
                <asp:Label ID="lblRightAnkleMeasurement" runat="server" />
            </td>
            <td>
              <asp:Textbox ID="tbxRightAnkleMeasurement" Width="50" runat="server" /> <%= CompressionMeasurementUnit %>
                 <asp:CompareValidator ID="valGarmentAMR" ControlToValidate="tbxRightAnkleMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="*<br/>Invalid Number"
                      ErrorMessage="Right Ankle Circumference must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trRightCalfMeasurement">
            <td>
                <asp:Label ID="lblRightCalfMeasurement" runat="server" />
            </td>
            <td>
              <asp:Textbox ID="tbxRightCalfMeasurement" Width="50" runat="server" /> <%= CompressionMeasurementUnit %>
                <asp:CompareValidator ID="valGarmentCMR" ControlToValidate="tbxRightCalfMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="*<br/>Invalid Number"
                      ErrorMessage="Right Calf Circumference must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trRightLengthOfHeelToKnee">
            <td>
                <asp:Label ID="lblRightLengthOfHeelToKnee" runat="server" />
            </td>
            <td>
              <asp:Textbox ID="tbxRightLengthOfHeelToKnee" Width="50" runat="server" /> <%= CompressionMeasurementUnit %>
                 <asp:CompareValidator ID="valGarmentRightLengthOfHeelToKnee" ControlToValidate="tbxRightLengthOfHeelToKnee" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="*<br/>Invalid Number"
                      ErrorMessage="Length from knee crease to floor must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>