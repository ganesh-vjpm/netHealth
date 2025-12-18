<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionWrightTherapyOrderingSection" Codebehind="CompressionWrightTherapyOrderingSection.ascx.cs" %>

<link rel="Stylesheet" href="../Styles/DateControl.css" type="text/css" />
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
<asp:HiddenField ID="hdnRemainingCounter" runat="server" Value="150" />
<WoundExpert:ContentGroup ID="cgProductOrdering" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG" Title="Product Ordering">
  <table class="DefaultWidth">
    <tr id="trHCPCS" runat="server">
      <td colspan="2" style="padding-top:15px;">
        <asp:Label ID="lblHCPCSText" runat="server" CssClass="SubHeading" />
        <div style="padding-left:25px;" id="divHCPCS">
          <div runat="server" id="divHCPCS_E0651"><asp:RadioButton runat="server" ID="rblHCPCS_E0651" Checked="false" /> </div>
          <div runat="server" id="divHCPCS_E0652"><asp:RadioButton runat="server" ID="rblHCPCS_E0652" Checked="false" /> </div>
        </div>
        <br />
        <asp:Label runat="server" ID="lblHCPCSRequiredWarning" CssClass="CallOut" Text="Selecting a HCPCS code is required for this vendor"></asp:Label>
      </td>
    </tr>
  </table>
  <br />
  <table class="DefaultWidth">
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table width="100%;" id="tblOrderDetails">
          <tr runat="server" id="trTreatmentPressure">
            <td style="width:125px;"><asp:Label runat="server" ID="lblTreatmentPressureText" /></td>
            <td>
                <asp:DropDownList ID="ddlTreatmentPressure" runat="server"></asp:DropDownList><br runat="server" id="brTreatmentPressure" visible="false" style="display:none"/>
                <asp:TextBox runat="server" ID="tbxTreatmentPressure1" MaxLength="10" CssClass="ProductOrderingInfoTextBox" />  <span id="spnTreatment1Label" runat="server">mm/Hg</span>
                <span id="spnTreatmentPressureRange" runat="server"> to 
                  <asp:TextBox runat="server" ID="tbxTreatmentPressure2" MaxLength="10" CssClass="ProductOrderingInfoTextBox" /> mm/Hg
                </span>
            </td>
          </tr>
          <tr runat="server" id="trFrequency">
            <td><asp:Label runat="server" ID="lblFrequencyText" /></td>
            <td>
              <asp:DropDownList ID="ddlFrequency" runat="server" Visible="false"></asp:DropDownList>
            </td>
          </tr>
          <tr runat="server" id="trQuantity">
            <td><asp:Label runat="server" ID="lblQuantityText" /></td>
            <td><asp:TextBox runat="server" ID="tbxQuantity" MaxLength="20" Width="25" /></td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top" class="TwoCells">
        <table width="100%;" id="tblOrderDetails2">
          <tr runat="server" id="trDuration">
            <td><asp:Label runat="server" ID="lblDurationText" /></td>
            <td>
              <asp:DropDownList ID="ddlDuration" runat="server" Visible="false"></asp:DropDownList>
            </td>
          </tr>
          <tr runat="server" id="trLengthOfNecessity">
            <td style="vertical-align:top;"><asp:Label runat="server" ID="lblLengthOfNecessityText" /></td>
            <td><asp:TextBox runat="server" ID="tbxLengthOfNecessity" MaxLength="2" CssClass="ProductOrderingInfoTextBox" /> months <div class="CallOut" id="divLifetimeMessage" runat="server"></div></td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
  <table id="tblApplianceSelection" runat="server">
    <tr id="trApplianceSelection">
      <td>
        <asp:Label ID="lblApplianceSelectionText" runat="server" CssClass="SubHeading" Text="Appliance Selection:" />
      </td>
    </tr>
    <tr runat="server" id="trSegmentalAppliances2">
      <td style="vertical-align:top;">
        <div style="padding-left:25px;">
          <div id="divE0667"><WoundExpert:CheckBox runat="server" ID="chkE0667" Checked="false" /></div>
          <table runat="server" id="tblLeftRightDetails_E0667" style="display: none; padding: 0px 25px 0px 25px;">
            <tr id="trChkLeft_E0667" runat="server">
              <td><WoundExpert:CheckBox runat="server" ID="chkLeft_E0667" Text="Left" /></td>
            </tr>
            <tr id="trChkRight_E0667" runat="server">
              <td><WoundExpert:CheckBox runat="server" ID="chkRight_E0667" Text="Right" /></td>
            </tr>
            <tr id="trQuantity_E0667" runat="server">
              <td style="width:250px;"><asp:Label ID="lblQuantityText_E0667" runat="server" /></td>
              <td><WoundExpert:TextBox ID="tbxQuantity_E0667" runat="server" MaxLength="2" Width="20" /></td>
            </tr>
            <tr id="trTreatedSimultaneously_E0667" runat="server" style="display: none;">
              <td style="width:250px;"><asp:Label ID="lblTreatedSimultaneouslyText_E0667" runat="server" /></td>
              <td><WoundExpert:DropDownList ID="ddlTreatedSimultaneously_E0667" runat="server"/></td>
            </tr>
          </table>
          <div id="divE0668"><WoundExpert:CheckBox runat="server" ID="chkE0668" Checked="false" /></div>
          <table runat="server" id="tblLeftRightDetails_E0668" style="display: none; padding: 0px 25px 0px 25px;">
            <tr id="trChkLeft_E0668" runat="server">
              <td><WoundExpert:CheckBox runat="server" ID="chkLeft_E0668" Text="Left" /></td>
            </tr>
            <tr id="trChkRight_E0668" runat="server">
              <td><WoundExpert:CheckBox runat="server" ID="chkRight_E0668" Text="Right" /></td>
            </tr>
            <tr id="trQuantity_E0668" runat="server">
              <td style="width:250px;"><asp:Label ID="lblQuantityText_E0668" runat="server" /></td>
              <td><WoundExpert:TextBox ID="tbxQuantity_E0668" runat="server" MaxLength="2" Width="20" /></td>
            </tr>
            <tr id="trTreatedSimultaneously_E0668" runat="server" style="display: none;">
              <td style="width:250px;"><asp:Label ID="lblTreatedSimultaneouslyText_E0668" runat="server" /></td>
              <td><WoundExpert:DropDownList ID="ddlTreatedSimultaneously_E0668" runat="server"/></td>
            </tr>
          </table>
        </div>
      </td>
    </tr>
  </table>
  <table id="tblAdditionalProducts" runat="server">
    <tr runat="server" id="trAdditionalProducts">
      <td><asp:Label runat="server" ID="lblAdditionalProductsText" />&nbsp;&nbsp;<WoundExpert:DropDownList runat="server" ID="ddlAdditionalProducts" /></td>
    </tr>
    <tr runat="server" id="trAdditionalProductsDetails">
      <td>
        <WoundExpert:TextBox ID="tbxAdditionalProductsDetails" style="max-width:none; color:Gray" runat="server" TextMode="MultiLine" Rows="2" Columns="84" MaxLength="150" Width="700px" onfocus="ClearDefaultText(this);" onblur="RestoreDefaultText(this);">Please indicate the additional products you would like to order.</WoundExpert:TextBox>
        <WoundExpert:LengthValidator ID="valComplicatingFactorsLength" runat="server" 
                                                              ControlToValidate="tbxAdditionalProductsDetails" MaximumLength="150" CssClass="CallOut" 
                                                              Display="None"
                                                              ErrorMessage="Additional product details may be no more than 150 characters long." 
                                                              ErrorFormatString="" />
				<div id="counter" style="width: 680px; margin: 0 auto; text-align: right;">
					<asp:Label ID="lblRemainingCounter" runat="server" Text="150"></asp:Label>
					<asp:Label ID="lblRemainingCounterText" runat="server" Text="of 150 characters remaining."></asp:Label>
					<div id="overLimit" class="CallOut" style="display: none;">
						<asp:Label ID="lblOverLimitText1" runat="server" Text="Please remove "></asp:Label>
						<asp:Label ID="lblOverLimitValue" runat="server"></asp:Label>
						<asp:Label ID="lblOverLimitText2" runat="server" Text=" character(s) before submitting feedback."></asp:Label>		
					</div>
				</div> 
      </td>
    </tr>
  </table>
  <table id="tblPumpWithoutSupervision" runat="server" align="center">
    <tr>
      <td>
        <WoundExpert:CheckBox ID="chkPumpWithoutSupervision" runat="server" Text="Patient capable of using pump at home without supervision" /><br />
        <span class="CallOut" style="display:none" id="spnPumpWithoutSupervisionWarning" runat="server">Please indicate caregiver in Notes field.</span>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>

<script type="text/javascript">

  $(document).ready(function () {
    $("#<%= tbxAdditionalProductsDetails.ClientID %>").keyup(CalculateRemainingCharacters);
    if (typeof (AdditionalProductsTextUpdated) != 'undefined' && AdditionalProductsTextUpdated)
      CalculateRemainingCharacters();
  });

  function CalculateRemainingCharacters() {
    var maxCount = 150;  //constant max count variable

    // Replace Line Break with 2 characters (jquery only realizes LF, not CRLF which is 2 characters in validation)
    var curLength = $("#<%= tbxAdditionalProductsDetails.ClientID %>").val().replace(/\n/g, "  ").length;

    $("#<%= lblRemainingCounter.ClientID %>").text(maxCount - curLength);

    if (curLength > maxCount) {
      $("#counter").addClass('CallOut');

      $("#<%= lblOverLimitValue.ClientID %>").text(Math.abs(maxCount - curLength));
      $("#overLimit").show();
    }
    else {
      $("#counter").removeClass('CallOut');
      $("#overLimit").hide();
    }

    $("#<%= hdnRemainingCounter.ClientID %>").val(maxCount - curLength);
  }

  function ToggleHCPCS($rb, showOtherTbx) {
    var $trHCPCS = $('#<%= trHCPCS.ClientID %>');
    $('input[type=radio]', $trHCPCS).each(function () {
      if ($rb.attr('id') != $(this).attr('id')) {
        $(this).removeAttr('checked');
      }
    });

    if (showOtherTbx)
      $trHCPCS.find('input[id$=tbxHCPCS_Other]').show();
    else
      $trHCPCS.find('input[id$=tbxHCPCS_Other]').hide();
  }

  function EnableDDLs($rb) {
    if ($rb.is(':checked')) {
      $('#<%= ddlTreatmentPressure.ClientID %>').removeAttr('disabled');
      $('#<%= ddlFrequency.ClientID %>').removeAttr('disabled');
      $('#<%= ddlDuration.ClientID %>').removeAttr('disabled');
    }
  }

  function WrightTherapy_HCPCS_Changed($rb) {
    if ($rb.attr('id').indexOf('rblHCPCS_E0652') != -1) {
      $('#tblOrderDetails select option[value="Medium - 60"]').remove();
      $('#tblOrderDetails select option[value="Low - 40"]').remove();
      $('#tblOrderDetails select option[value="Medium - 60-20"]').remove();
      $('#tblOrderDetails select option[value="Low - 40-20"]').remove();
      $('#tblOrderDetails select option[value="Other"]').remove();
      $('#tblOrderDetails select option[value=""]').remove();
      $('#tblOrderDetails2 select option[value=""]').remove();
      $('#<%= ddlTreatmentPressure.ClientID %>').append($('<option></option>').val('Medium - 60-20').html('Medium - 60-20'));
      $('#<%= ddlTreatmentPressure.ClientID %>').append($('<option></option>').val('Low - 40-20').html('Low - 40-20'));
      $('#<%= ddlTreatmentPressure.ClientID %>').append($('<option></option>').val('Other').html('Other'));
      $('#<%= ddlTreatmentPressure.ClientID %>').val('Medium - 60-20');
      $('#<%= ddlFrequency.ClientID %>').val('1x day');
      $('#<%= ddlDuration.ClientID %>').val('1 hour');
      $('#<%= tbxQuantity.ClientID %>').val('1');
      $('#<%= tbxLengthOfNecessity.ClientID %>').val('');
      $('#<%= tbxTreatmentPressure1.ClientID %>').hide();
      $('#<%= spnTreatment1Label.ClientID %>').hide();
      $('#<%= spnTreatmentPressureRange.ClientID %>').hide();
    }
    else if ($rb.attr('id').indexOf('rblHCPCS_E0651') != -1) {
      $('#tblOrderDetails select option[value="Medium - 60"]').remove();
      $('#tblOrderDetails select option[value="Low - 40"]').remove();
      $('#tblOrderDetails select option[value="Medium - 60-20"]').remove();
      $('#tblOrderDetails select option[value="Low - 40-20"]').remove();
      $('#tblOrderDetails select option[value="Other"]').remove();
      $('#tblOrderDetails select option[value=""]').remove();
      $('#tblOrderDetails2 select option[value=""]').remove();
      $('#<%= ddlTreatmentPressure.ClientID %>').append($('<option></option>').val('Medium - 60').html('Medium - 60'));
      $('#<%= ddlTreatmentPressure.ClientID %>').append($('<option></option>').val('Low - 40').html('Low - 40'));
      $('#<%= ddlTreatmentPressure.ClientID %>').append($('<option></option>').val('Other').html('Other'));
      $('#<%= ddlTreatmentPressure.ClientID %>').val('Medium - 60');
      $('#<%= ddlFrequency.ClientID %>').val('1x day');
      $('#<%= ddlDuration.ClientID %>').val('1 hour');
      $('#<%= tbxQuantity.ClientID %>').val('1');
      $('#<%= tbxLengthOfNecessity.ClientID %>').val('');
      $('#<%= tbxTreatmentPressure1.ClientID %>').hide();
      $('#<%= spnTreatment1Label.ClientID %>').hide();
      $('#<%= spnTreatmentPressureRange.ClientID %>').hide();
    }
  }


  function WrightTherapy_Populate_TreatmentPressureDDL($rb0651, $rb0652) {
    if ($rb0651.is(':checked')) {
      var selectedValue = $('#<%= ddlTreatmentPressure.ClientID %>').val();
      $('#tblOrderDetails select option[value="Medium - 60"]').remove();
      $('#tblOrderDetails select option[value="Low - 40"]').remove();
      $('#tblOrderDetails select option[value="Medium - 60-20"]').remove();
      $('#tblOrderDetails select option[value="Low - 40-20"]').remove();
      $('#tblOrderDetails select option[value="Other"]').remove();
      $('#tblOrderDetails select option[value=""]').remove();
      $('#tblOrderDetails2 select option[value=""]').remove();
      $('#<%= ddlTreatmentPressure.ClientID %>').append($('<option></option>').val('Medium - 60').html('Medium - 60'));
      $('#<%= ddlTreatmentPressure.ClientID %>').append($('<option></option>').val('Low - 40').html('Low - 40'));
      $('#<%= ddlTreatmentPressure.ClientID %>').append($('<option></option>').val('Other').html('Other'));
      $('#<%= ddlTreatmentPressure.ClientID %>').val(selectedValue);
    }
    else if ($rb0652.is(':checked')) {
      var selectedValue = $('#<%= ddlTreatmentPressure.ClientID %>').val();
      $('#tblOrderDetails select option[value="Medium - 60"]').remove();
      $('#tblOrderDetails select option[value="Low - 40"]').remove();
      $('#tblOrderDetails select option[value="Medium - 60-20"]').remove();
      $('#tblOrderDetails select option[value="Low - 40-20"]').remove();
      $('#tblOrderDetails select option[value="Other"]').remove();
      $('#tblOrderDetails select option[value=""]').remove();
      $('#tblOrderDetails2 select option[value=""]').remove();
      $('#<%= ddlTreatmentPressure.ClientID %>').append($('<option></option>').val('Medium - 60-20').html('Medium - 60-20'));
      $('#<%= ddlTreatmentPressure.ClientID %>').append($('<option></option>').val('Low - 40-20').html('Low - 40-20'));
      $('#<%= ddlTreatmentPressure.ClientID %>').append($('<option></option>').val('Other').html('Other'));
      $('#<%= ddlTreatmentPressure.ClientID %>').val(selectedValue);
    }
  }

  function checkHCPCSRequiredField() {
    return $('#<%=rblHCPCS_E0651.ClientID %>').is(':checked') || $('#<%=rblHCPCS_E0652.ClientID %>').is(':checked');
  }


</script>