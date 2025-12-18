<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionWCSOrderingSection" Codebehind="CompressionWCSOrderingSection.ascx.cs" %>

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
    <tr runat="server" id="trPneumaticPumpInfo">
      <td colspan="2">
        <asp:Label ID="lblPnuematicPumpInfoText" runat="server" CssClass="SubHeading" Text="Pneumatic Pump Information:" />
      </td>
    </tr>
    <tr runat="server" id="trDevice">
      <td><asp:Label runat="server" ID="lblDeviceText" /></td>
      <td><asp:TextBox runat="server" ID="tbxDevice" Width="500" /></td>
    </tr>
    <tr id="trHCPCS" runat="server">
      <td colspan="2" style="padding-top:15px;">
        <asp:Label ID="lblHCPCSText" runat="server" CssClass="SubHeading" />
        <div style="padding-left:25px;" id="divHCPCS">
          <div runat="server" id="divHCPCS_Unsure"><asp:RadioButton runat="server" ID="rblHCPCS_Unsure" Checked="true" /></div>
          <div runat="server" id="divHCPCS_Message" style="padding:5px 0px 5px 0px"><asp:Label ID="lblHCPCS_Message" runat="server"></asp:Label></div>
          <div runat="server" id="divHCPCS_E0650"><asp:RadioButton runat="server" ID="rblHCPCS_E0650" /></div>
          <div runat="server" id="divHCPCS_E0651"><asp:RadioButton runat="server" ID="rblHCPCS_E0651" Checked="false" /> </div>
          <div runat="server" id="divHCPCS_E0652"><asp:RadioButton runat="server" ID="rblHCPCS_E0652" Checked="false" /> </div>
        </div>
        <br />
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
                <asp:TextBox runat="server" ID="tbxTreatmentPressure1" MaxLength="10" CssClass="ProductOrderingInfoTextBox" />  <span id="spnTreatment1Label" runat="server">mm/Hg</span>
                <span id="spnTreatmentPressureRange" runat="server"> to 
                  <asp:TextBox runat="server" ID="tbxTreatmentPressure2" MaxLength="10" CssClass="ProductOrderingInfoTextBox" /> mm/Hg
                </span>
            </td>
          </tr>
          <tr runat="server" id="trFrequency">
            <td><asp:Label runat="server" ID="lblFrequencyText" /></td>
            <td>
              <asp:TextBox runat="server" ID="tbxFrequency" MaxLength="50" CssClass="ProductOrderingInfoTextBox" /> <span id="spnFrequencyLabel" runat="server">/Day</span>
            </td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top" class="TwoCells">
        <table width="100%;" id="tblOrderDetails2">
          <tr runat="server" id="trDuration">
            <td><asp:Label runat="server" ID="lblDurationText" /></td>
            <td>
              <asp:TextBox runat="server" ID="tbxDuration" MaxLength="10" CssClass="ProductOrderingInfoTextBox" /> <asp:Label runat="server" ID="lblDurationUnits" />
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
  <table id="tblSegmentalAppliances" runat="server">
    <tr>
      <td colspan="3" runat="server" id="trAdditionalProduct">
        <asp:Label ID="lblAdditionalProductText" runat="server" CssClass="SubHeading" Text="Additional Product Information:" />
      </td>
    </tr>
    <tr runat="server" id="trSegmentalAppliances">
      <td style="vertical-align:top;"><asp:Label runat="server" ID="lblSegmentalAppliancesText" /></td>
      <td style="vertical-align:top;">
        <div style="width:65px;">
          <WoundExpert:CheckBox runat="server" ID="chkLegs" Text="Legs" />
          <div style="padding-left:15px; display:none;" id="divLegs" runat="server">
            <WoundExpert:CheckBox runat="server" ID="chkLegsLeft" Text="Left" />
            <br />
            <WoundExpert:CheckBox runat="server" ID="chkLegsRight" Text="Right" />
          </div>
        </div>
      </td>
      <td style="vertical-align:top;">
        <div style="width:65px;">
          <WoundExpert:CheckBox runat="server" ID="chkArms" Text="Arms" />
          <div style="padding-left:15px; display:none;" id="divArms" runat="server">
            <WoundExpert:CheckBox runat="server" ID="chkArmsLeft" Text="Left" />
            <br />
            <WoundExpert:CheckBox runat="server" ID="chkArmsRight" Text="Right" />
          </div>
        </div>
      </td>
    </tr>
  </table>
  <table runat="server" id="tblShoulderAttachment">
    <tr runat="server" id="trShoulderAttachment">
      <td><asp:Label runat="server" ID="lblShoulderAttachmentText" /></td>
      <td><WoundExpert:DropDownList runat="server" ID="ddlShoulderAttachment" /></td>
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

</script>