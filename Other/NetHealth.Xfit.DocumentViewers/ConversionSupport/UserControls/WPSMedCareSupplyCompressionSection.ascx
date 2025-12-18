<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSMedCareSupplyCompressionSection" Codebehind="WPSMedCareSupplyCompressionSection.ascx.cs" %>


<script type="text/javascript">
    var ddlCompressionOrder = '#<%= ddlIsOrderForCompressionGarment.ClientID %>';
    var tblCompressionMeasurements = '#<%= tblCompressionMeasurements.ClientID %>';

    $(document).ready(function () {        
        $(ddlCompressionOrder).change(function () {
            toggleCompressionSection();
        });
        toggleCompressionSection();
    });

    function toggleCompressionSection() {
        if ($(ddlCompressionOrder).val() === "1") {
            $(tblCompressionMeasurements).show();
        } else {            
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
<table>
    <tr runat="server" id="trIsOrderForCompressionGarment">
        <td><asp:Label ID="lblIsOrderForCompressionGarment" runat="server" /></td>
      <td style="vertical-align:top;">
        <WoundExpert:DropDownList ID="ddlIsOrderForCompressionGarment" runat="server"/>
      </td>
    </tr>
</table>
  <table runat="server" width="100%" id="tblCompressionMeasurements" style="display:none">
    <tr>
      <td valign="top" class="TwoCells" id="tdCompressionMeasurementsLeft" runat="server">
        <table style="width:100%;">
          <tr runat="server" id="trCompressionMeasurementsLeftLegSection">
            <td><font style="text-decoration: underline;"><asp:Label ID="lblCompressionMeasurementsLeftLegSection" runat="server" /></font></td>
          </tr>
          <tr runat="server" id="trLeftAnkleMeasurement">
            <td><asp:Label ID="lblLeftAnkleMeasurement" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxLeftAnkleMeasurement" Width="50" runat="server" />  <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="valGarmentAML" ControlToValidate="tbxLeftAnkleMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Left Ankle Circumference must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trLeftCalfMeasurement">
            <td><asp:Label ID="lblLeftCalfMeasurement" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxLeftCalfMeasurement" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="valGarmentCML" ControlToValidate="tbxLeftCalfMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Left Calf Circumference must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trLeftLengthOfHeelToKnee">
            <td><asp:Label ID="lblLeftLengthOfHeelToKnee" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxLeftLengthOfHeelToKnee" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="valGarmentLeftLengthOfHeelToKnee" ControlToValidate="tbxLeftLengthOfHeelToKnee" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Length from knee crease to floor must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
                <tr runat="server" id="trCompressionMmHg">
                    <td>
                        <asp:Label ID="lblCompressionMmHg" runat="server" />
                    </td>
                    <td>
                        <WoundExpert:DropDownList ID="ddlCompressionMmHg" runat="server"></WoundExpert:DropDownList>
                    </td>
                </tr>
        </table>
      </td>
      <td class="vd" style="width:10px;">
        &nbsp;
      </td>
      <td valign="top" class="TwoCells">
        <table style="width:100%;">
          <tr runat="server" id="trCompressionMeasurementsRightLegSection">
            <td><font style="text-decoration: underline;"><asp:Label ID="lblCompressionMeasurementsRightLegSection" runat="server" /></font></td>
          </tr>
          <tr runat="server" id="trRightAnkleMeasurement">
            <td><asp:Label ID="lblRightAnkleMeasurement" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxRightAnkleMeasurement" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="valGarmentAMR" ControlToValidate="tbxRightAnkleMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Right Ankle Circumference must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trRightCalfMeasurement">
            <td><asp:Label ID="lblRightCalfMeasurement" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxRightCalfMeasurement" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="valGarmentCMR" ControlToValidate="tbxRightCalfMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Right Calf Circumference must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trRightLengthOfHeelToKnee">
            <td><asp:Label ID="lblRightLengthOfHeelToKnee" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxRightLengthOfHeelToKnee" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="valGarmentRightLengthOfHeelToKnee" ControlToValidate="tbxRightLengthOfHeelToKnee" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Length from knee crease to floor must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>