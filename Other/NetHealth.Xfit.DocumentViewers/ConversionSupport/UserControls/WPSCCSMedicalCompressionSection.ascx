<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSCCSMedicalCompressionSection" Codebehind="WPSCCSMedicalCompressionSection.ascx.cs" %>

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
    <tr runat="server" id="trCompressionWrapOptions">
      <td style="vertical-align:top;">
        <asp:Label runat="server" ID="lblCompressionWrapQuestion" Text="Select a compression garment if applicable:"></asp:Label>
        <div style="padding-left:25px;">
          <div runat="server" id="CompressionWrapSystemDetails">
            <asp:RadioButton runat="server" ID="rbMedivenDualLayerStockingSystem" /> <br />
            <asp:RadioButton runat="server" ID="rbMedivenPlus" /> <br />
            <asp:RadioButton runat="server" ID="rbCircaidJuxtaLite" /> <br />
            <asp:RadioButton runat="server" ID="rbCaralon" /> <br />
            <asp:RadioButton runat="server" ID="rbOther" /><br />
              <table runat="server" id="tblOtherBrandType">
                <tr runat="server" id="trOtherBrand">
                    <td style="padding-left:25px;">
                        <asp:Label runat="server" id="lblOtherBrandText"></asp:Label> 
                    </td>
                    <td>    
                        <WoundExpert:TextBox runat="server" ID="tbxOtherBrandText" MaxLength="100" />
                    </td>
                </tr>
                <tr runat="server" id="trOtherType">
                    <td style="padding-left:25px;">
                        <asp:Label runat="server" id="lblOtherTypeText"></asp:Label> 
                    </td>
                    <td>    
                        <WoundExpert:TextBox runat="server" ID="tbxOtherTypeText" MaxLength="100" />
                    </td>
                </tr>    
                <tr runat="server" id="trMaySubstitute">
                    <td style="padding-left:25px;" colspan="2"><WoundExpert:CheckBox runat="server" ID="chkMaySubstitute" /></td>
                </tr>    
              </table>
            <asp:RadioButton runat="server" ID="rbNone" />
          </div>
        </div>
      </td>
    </tr>
  </table>
  <table runat="server" width="100%" id="tblCompressionMeasurements">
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
                    <WoundExpert:DropDownList ID="ddlCompressionMmHg" runat="server"></WoundExpert:DropDownList><br />
                    <asp:TextBox ID="txtCompressionMmHgOtherText" runat="server" MaxLength="50"></asp:TextBox>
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
<script type="text/javascript">

  function ToggleCompressionWrap($rb) {
    var $trCompressionWrap = $('#<%= trCompressionWrapOptions.ClientID %>');
    $('input[type=radio]', $trCompressionWrap).each(function () {
      if ($rb.attr('id') != $(this).attr('id')) {
        $(this).removeAttr('checked');
      }
    });
    if($('#<%= rbNone.ClientID %>').is(':checked'))
      $('#<%= tblCompressionMeasurements.ClientID %>').hide();
    else
        $('#<%= tblCompressionMeasurements.ClientID %>').show();

      ToggleOtherBrandTypes();
  }

  function CompressionWrapProductsSelected() {
    return !$('#<%= rbNone.ClientID %>').is(':checked');
  }

  function CheckNoneChecked() {
    return $('#<%= rbNone.ClientID %>').is(':checked');
  }

    function ToggleCompressionMmHgOtherText() {
        if($('#<%= ddlCompressionMmHg.ClientID %>').val() === 'Other')
            $('#<%= txtCompressionMmHgOtherText.ClientID %>').show();
        else
            $('#<%= txtCompressionMmHgOtherText.ClientID %>').hide();

    }

    function ToggleOtherBrandTypes() {
        if ($('#<%= rbOther.ClientID %>').is(':checked'))
            $('#<%= tblOtherBrandType.ClientID %>').show();
        else {
            $('#<%= tblOtherBrandType.ClientID %>').hide();
            $('#<%= tbxOtherBrandText.ClientID %>').val('');
            $('#<%= tbxOtherTypeText.ClientID %>').val('');
            $('#<%= chkMaySubstitute.ClientID %>').removeAttr('checked');
        }
    }

</script>