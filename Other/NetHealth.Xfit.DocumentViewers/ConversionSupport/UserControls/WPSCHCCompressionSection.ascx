<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSCHCCompressionSection" Codebehind="WPSCHCCompressionSection.ascx.cs" %>


<script type="text/javascript">
    var ddlCompressionOrder = '#<%= ddlCompressionOrder.ClientID %>';
    var tblCompressionMeasurements = '#<%= tblCompressionMeasurements.ClientID %>';
    var trCompressionMmHg = '#<%= trCompressionMmHg.ClientID %>';

    $(document).ready(function () {        
        $(ddlCompressionOrder).change(function () {
            toggleCHCCompressionSection();
        });
        toggleCHCCompressionSection();
    });

    function toggleCHCCompressionSection() {
        if ($(ddlCompressionOrder).val() === "Yes") {
            $(trCompressionMmHg).show();
            $(tblCompressionMeasurements).show();
        } else {
            $(trCompressionMmHg).hide();
            $(tblCompressionMeasurements).hide();
        }
    }

</script>



<style type="text/css">
.SubHeading
{
  text-decoration:underline; 
  font-size:15px;
}
.ProductOrderingInfoTextBox
{
  width:40px;
}
.DefaultWidth
{
  width:705px;
}
</style>

<asp:HiddenField runat='server' ID='hdnCompressionMeasurementUnit' Value='' />
<WoundExpert:ContentGroup ID="cgCompressionMeasurements" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG">
     <table id="tblCompressionWrapSystem" runat="server">
          <tr id="trCompressionOrder" runat="server">
              <td>
                  <asp:label ID="lblCompressionOrder" runat="server"></asp:label>
              </td>
            <td style="text-align:left;width:50%;padding-left:60px;">
                <WoundExpert:DropDownList ID="ddlCompressionOrder" runat="server">
                </WoundExpert:DropDownList>
            </td>
        </tr>
         <tr id="trCompressionMmHg" runat="server" style="display:none;">
            <td>
                <asp:Label ID="lblCompressionMmHg" runat="server"></asp:Label>
            </td>
            <td>
                <WoundExpert:DropDownList ID="ddlCompressionMmHg" runat="server">
                </WoundExpert:DropDownList>
            </td>
        </tr>        
      </table>
    <table runat="server" id="tblCompressionMeasurements" style="display:none;">        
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
        <tr>
            <td colspan="3">
                <br />
                <asp:Label runat="server" ID="lblCompressionStatement" Text="If ordering a gradient compression stocking for Medicare patients diagnosis must be an open venous stasis ulcer."></asp:Label>
            </td>
        </tr>
    </table>

</WoundExpert:ContentGroup>