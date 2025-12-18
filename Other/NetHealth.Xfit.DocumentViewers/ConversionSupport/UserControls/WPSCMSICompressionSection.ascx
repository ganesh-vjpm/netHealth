<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSCMSICompressionSection" Codebehind="WPSCMSICompressionSection.ascx.cs" %>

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
  <table id="tblOpenVenousUlcer" runat="server">
        <tr id="trOpenVenousUlcer" runat="server">
            <td>
                <asp:Label runat="server" id="lblOpenVenousUlcerQuestion" Text="Open venous ulcer?"></asp:Label>
            </td>
            <td>
                <WoundExpert:RadioButtonList runat="server" id="rblOpenVenousUlcer" RepeatDirection="Horizontal"></WoundExpert:RadioButtonList>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Label runat="server" id="lblOpenVenousUlcerTxt" Text="Patient must have open venous ulcer to qualify. Include wound assessment to correspond to appropriate leg."></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Label runat="server" id="lblOvenVenousSelfPayTxt" Text="When no ulcer is present, Amercian Wound Care will call patient for self-pay option."></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblCompressionWrapSystem" runat="server">
    <tr runat="server" id="trCompressionWrapOptions">
      <td style="vertical-align:top;">
        <asp:Label runat="server" ID="lblCompressionWrapQuestion" Text="<u>Select Garment</u>:"></asp:Label>
        <div style="padding-left:25px;">
          <div runat="server" id="CompressionWrapSystemDetails">
            <asp:RadioButton runat="server" ID="rbJuxtaLite" /><br />
              <div runat="server" id="divAnklet" style="margin-left:25px;">
                  <asp:RadioButton runat="server" ID="rbAnkletS" GroupName="Anklet" /><br />
                  <asp:RadioButton runat="server" ID="rbAnkletL" GroupName="Anklet" />
              </div>
            <asp:RadioButton runat="server" ID="rbMediUlcerKit" /><br />
            <asp:RadioButton runat="server" ID="rbCaralon" /><br />
            <asp:RadioButton runat="server" ID="rbFarrowMed" /><br />
            <asp:RadioButton runat="server" ID="rbJobstUlcerCare" /><br />
              <div runat="server" id="divZipper" style="margin-left:25px;">
                 Zipper: <WoundExpert:DropDownList runat="server" id="ddlZipper"></WoundExpert:DropDownList>
              </div>
            <asp:RadioButton runat="server" ID="rbOther" />&nbsp;&nbsp;<WoundExpert:TextBox runat="server" ID="tbxOtherText" /><br />
            <asp:RadioButton runat="server" ID="rbNone" /><br />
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
    if (!$('#<%= rbJuxtaLite.ClientID %>').is(':checked'))
    {
        $('#<%= divAnklet.ClientID %>').hide();
        $('#<%= rbAnkletS.ClientID %>').prop('checked',false);
        $('#<%= rbAnkletL.ClientID %>').prop('checked',false);
    }
    else 
        $('#<%= divAnklet.ClientID %>').show();
    
    if (!$('#<%= rbJobstUlcerCare.ClientID %>').is(':checked')) {
        $('#<%= divZipper.ClientID %>').hide();
        $('#<%= ddlZipper.ClientID %>').val('');
    }
    else
        $('#<%= divZipper.ClientID %>').show();

    
    if ($('#<%= rbNone.ClientID %>').is(':checked'))
        $('#<%= tblCompressionMeasurements.ClientID %>').hide();
    else
        $('#<%= tblCompressionMeasurements.ClientID %>').show();
  }

  function CompressionWrapProductsSelected() {
    return !$('#<%= rbNone.ClientID %>').is(':checked');
  }

  function CheckNoneChecked() {
    return $('#<%= rbNone.ClientID %>').is(':checked');
  }

</script>