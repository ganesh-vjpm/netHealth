<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionSpectrumOrderingSection" Codebehind="CompressionSpectrumOrderingSection.ascx.cs" %>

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
          <div runat="server" id="divHCPCS_E0650"><asp:RadioButton runat="server" ID="rblHCPCS_E0650" /></div>
          <div runat="server" id="divHCPCS_E0651"><asp:RadioButton runat="server" ID="rblHCPCS_E0651" /> </div>
          <div runat="server" id="divHCPCS_E0652"><asp:RadioButton runat="server" ID="rblHCPCS_E0652" Checked="false" /> </div>
          <div runat="server" id="divHCPCS_E0675"><asp:RadioButton runat="server" ID="rblHCPCS_E0675" Checked="false" /> </div>
          <div runat="server" id="divHCPCS_E0676"><asp:RadioButton runat="server" ID="rblHCPCS_E0676" Checked="false" /> </div>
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
          <div style="padding-left:15px; display:none;" runat="server" id="divE0667Details">
            <asp:RadioButton runat="server" ID="rbUnilateral_E0667" Text="Unilateral" Checked="true" /> &nbsp;
            <asp:RadioButton runat="server" ID="rbBilateral_E0667" Text="Bilateral" />
          </div>
          <table runat="server" id="tblPatientSizeDetails_E0667" style="display: none; padding: 0px 25px 0px 25px;">
            <tr>
              <td style="vertical-align:top" class="TwoCells">
                <table width="100%">
                  <tr runat="server" id="trCalfCircumference_E0667">
                    <td><asp:Label ID="lblCalfCircumferenceText_E0667" runat="server" /></td>
                    <td>
                      <WoundExpert:TextBox ID="tbxCalfCircumference_E0667" runat="server" MaxLength="3" CssClass="ProductOrderingInfoTextBox" /> cm
                      <asp:CompareValidator ID="valtbxCalfCircumference_E0667" runat="server" ControlToValidate="tbxCalfCircumference_E0667" Type="double" EnableClientScript="true"
                        CssClass="CallOut" Display="Dynamic" Text="*<br />Numeric values only" Operator="datatypecheck" ErrorMessage="You must enter a numeric value for Widest Calf Circumference"></asp:CompareValidator>                    
                    </td>
                  </tr>
                  <tr runat="server" id="trThighCircumference_E0667">
                    <td><asp:Label ID="lblThighCircumferenceText_E0667" runat="server" /></td>
                    <td>
                      <WoundExpert:TextBox ID="tbxThighCircumference_E0667" runat="server" MaxLength="3" CssClass="ProductOrderingInfoTextBox" /> cm
                      <asp:CompareValidator ID="valtbxThighCircumference_E0667" runat="server" ControlToValidate="tbxThighCircumference_E0667" Type="double" EnableClientScript="true"
                        CssClass="CallOut" Display="Dynamic" Text="*<br />Numeric values only" Operator="datatypecheck" ErrorMessage="You must enter a numeric value for Widest Thigh Circumference"></asp:CompareValidator>
                    </td>
                  </tr>
                  <tr runat="server" id="trInseam_E0667">
                    <td><asp:Label ID="lblInseamText_E0667" runat="server" /></td>
                    <td>
                      <WoundExpert:TextBox ID="tbxInseam_E0667" runat="server" MaxLength="3" CssClass="ProductOrderingInfoTextBox" /> cm
                      <asp:CompareValidator ID="valtbxInseam_E0667" runat="server" ControlToValidate="tbxInseam_E0667" Type="double" EnableClientScript="true"
                        CssClass="CallOut" Display="Dynamic" Text="*<br />Numeric values only" Operator="datatypecheck" ErrorMessage="You must enter a numeric value for Inseam"></asp:CompareValidator>
                    </td>
                  </tr>
                </table>
              </td>
              <td class="vd">&nbsp;</td>
              <td style="vertical-align:top" class="TwoCells">
                <table width="100%">
                  <tr runat="server" id="trPatientHeight_E0667">
                    <td><asp:Label ID="lblPatientHeightText_E0667" runat="server" /></td>
                    <td><WoundExpert:TextBox ID="tbxPatientHeight_E0667" runat="server" MaxLength="2" CssClass="ProductOrderingInfoTextBox" /> inches</td>
                  </tr>
                  <tr runat="server" id="trPatientWeight_E0667">
                    <td><asp:Label ID="lblPatientWeightText_E0667" runat="server" /></td>
                    <td><WoundExpert:TextBox ID="tbxPatientWeight_E0667" runat="server" MaxLength="3" CssClass="ProductOrderingInfoTextBox" /> lbs</td>
                  </tr>
                </table>
              </td>
            </tr>
          </table>
          <div id="divE0669"><WoundExpert:CheckBox runat="server" ID="chkE0669" Checked="false" /></div>
          <div style="padding-left:15px; display:none;" runat="server" id="divE0669Details">
            <asp:RadioButton runat="server" ID="rbUnilateral_E0669" Text="Unilateral" Checked="true" /> &nbsp;
            <asp:RadioButton runat="server" ID="rbBilateral_E0669" Text="Bilateral" />
          </div>
          <table runat="server" id="tblPatientSizeDetails" style="display: none; padding: 0px 25px 0px 25px;">
            <tr>
              <td style="vertical-align:top" class="TwoCells">
                <table width="100%">
                  <tr runat="server" id="trCalfCircumference">
                    <td><asp:Label ID="lblCalfCircumferenceText" runat="server" /></td>
                    <td>
                      <WoundExpert:TextBox ID="tbxCalfCircumference" runat="server" MaxLength="3" CssClass="ProductOrderingInfoTextBox" /> cm
                      <asp:CompareValidator ID="valtbxCalfCircumference" runat="server" ControlToValidate="tbxCalfCircumference" Type="double" EnableClientScript="true"
                        CssClass="CallOut" Display="Dynamic" Text="*<br />Numeric values only" Operator="datatypecheck" ErrorMessage="You must enter a numeric value for Widest Calf Circumference"></asp:CompareValidator>                    
                    </td>
                  </tr>
                  <tr runat="server" id="trThighCircumference">
                    <td><asp:Label ID="lblThighCircumferenceText" runat="server" /></td>
                    <td>
                      <WoundExpert:TextBox ID="tbxThighCircumference" runat="server" MaxLength="3" CssClass="ProductOrderingInfoTextBox" /> cm
                      <asp:CompareValidator ID="valtbxThighCircumference" runat="server" ControlToValidate="tbxThighCircumference" Type="double" EnableClientScript="true"
                        CssClass="CallOut" Display="Dynamic" Text="*<br />Numeric values only" Operator="datatypecheck" ErrorMessage="You must enter a numeric value for Widest Thigh Circumference"></asp:CompareValidator>
                    </td>
                  </tr>
                  <tr runat="server" id="trInseam">
                    <td><asp:Label ID="lblInseamText" runat="server" /></td>
                    <td>
                      <WoundExpert:TextBox ID="tbxInseam" runat="server" MaxLength="3" CssClass="ProductOrderingInfoTextBox" /> cm
                      <asp:CompareValidator ID="valtbxInseam" runat="server" ControlToValidate="tbxInseam" Type="double" EnableClientScript="true"
                        CssClass="CallOut" Display="Dynamic" Text="*<br />Numeric values only" Operator="datatypecheck" ErrorMessage="You must enter a numeric value for Inseam"></asp:CompareValidator>
                    </td>
                  </tr>
                </table>
              </td>
              <td class="vd">&nbsp;</td>
              <td style="vertical-align:top" class="TwoCells">
                <table width="100%">
                  <tr runat="server" id="trPatientHeight">
                    <td><asp:Label ID="lblPatientHeightText" runat="server" /></td>
                    <td><WoundExpert:TextBox ID="tbxPatientHeight" runat="server" MaxLength="2" CssClass="ProductOrderingInfoTextBox" /> inches</td>
                  </tr>
                  <tr runat="server" id="trPatientWeight">
                    <td><asp:Label ID="lblPatientWeightText" runat="server" /></td>
                    <td><WoundExpert:TextBox ID="tbxPatientWeight" runat="server" MaxLength="3" CssClass="ProductOrderingInfoTextBox" /> lbs</td>
                  </tr>
                </table>
              </td>
            </tr>
          </table>
        </div>
      </td>
    </tr>
  </table>
  <br />
  <table id="tblCompressionWrapSystem" runat="server" style="padding: 0px 25px 0px 25px;">
    <tr id="trCompressionWrapSystem">
      <td>
        <asp:Label ID="lblCompressionWrapSystemText" runat="server" Text="Select a Compression Wrap System if necessary:" />
      </td>
    </tr>
    <tr runat="server" id="trCompressionWrapSystem2">
      <td style="vertical-align:top;">
        <div style="padding-left:25px;">
          <div runat="server" id="CompressionWrapSystemDetails">
            <asp:RadioButton runat="server" ID="rbJuxtaLite" Text="JuxtaLite" /> <br />
            <asp:RadioButton runat="server" ID="rbCompreFitBK" Text="CompreFit BK" /> <br />
            <asp:RadioButton runat="server" ID="rbFarrowWrap" Text="FarrowWrap" /> <br />
            <asp:RadioButton runat="server" ID="rbNone" Text="None" />
          </div>
        </div>
      </td>
    </tr>
  </table>
  <table id="tblCompressionWrapSystemMeasurements" runat="server" style="display: none; padding: 0px 25px 0px 25px;">
    <tr>
      <td style="vertical-align:top">
        <table width="100%">
          <tr runat="server" id="trMidCalfCircumference">
            <td><asp:Label ID="lblMidCalfCircumferenceText" runat="server" /></td>
            <td>
              <WoundExpert:TextBox ID="tbxMidCalfCircumference" runat="server" MaxLength="3" CssClass="ProductOrderingInfoTextBox" /> inches
              <asp:CompareValidator ID="valtbxMidCalfCircumference" runat="server" ControlToValidate="tbxMidCalfCircumference" Type="double" EnableClientScript="true"
                CssClass="CallOut" Display="Dynamic" Text="*<br />Numeric values only" Operator="datatypecheck" ErrorMessage="You must enter a numeric value for Circumference of Mid-Calf"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trFootLength">
            <td><asp:Label ID="lblFootLengthText" runat="server" /></td>
            <td>
              <WoundExpert:TextBox ID="tbxFootLength" runat="server" MaxLength="3" CssClass="ProductOrderingInfoTextBox" /> inches
              <asp:CompareValidator ID="valtbxFootLength" runat="server" ControlToValidate="tbxFootLength" Type="double" EnableClientScript="true"
                CssClass="CallOut" Display="Dynamic" Text="*<br />Numeric values only" Operator="datatypecheck" ErrorMessage="You must enter a numeric value for Length of Foot"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trAnkleCircumference">
            <td><asp:Label ID="lblAnkleCircumferenceText" runat="server" /></td>
            <td>
              <WoundExpert:TextBox ID="tbxAnkleCircumference" runat="server" MaxLength="3" CssClass="ProductOrderingInfoTextBox" /> inches
              <asp:CompareValidator ID="valtbxAnkleCircumference" runat="server" ControlToValidate="tbxAnkleCircumference" Type="double" EnableClientScript="true"
                CssClass="CallOut" Display="Dynamic" Text="*<br />Numeric values only" Operator="datatypecheck" ErrorMessage="You must enter a numeric value for Circumference of Ankle"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trKneeToFloorLength">
            <td><asp:Label ID="lblKneeToFloorLengthText" runat="server" /></td>
            <td>
              <WoundExpert:TextBox ID="tbxKneeToFloorLength" runat="server" MaxLength="3" CssClass="ProductOrderingInfoTextBox" /> inches
              <asp:CompareValidator ID="valtbxKneeToFloorLength" runat="server" ControlToValidate="tbxKneeToFloorLength" Type="double" EnableClientScript="true"
                CssClass="CallOut" Display="Dynamic" Text="*<br />Numeric values only" Operator="datatypecheck" ErrorMessage="You must enter a numeric value for Length from Back of Knee to Floor"></asp:CompareValidator>
            </td>
          </tr>
        </table>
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
</WoundExpert:ContentGroup>
<script type="text/javascript">

  $(document).ready(function () {
    $("#<%= tbxAdditionalProductsDetails.ClientID %>").keyup(CalculateRemainingCharacters);
    if(typeof(isModify) != 'undefined' && isModify)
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
  }

  function ToggleHCPCS($rb, showOtherTbx) {
    var $trHCPCS = $('#<%= trHCPCS.ClientID %>');
    $('input[type=radio]', $trHCPCS).each(function () {
      if ($rb.attr('id') != $(this).attr('id')) {
        $(this).removeAttr('checked');
      }
    });

    $('#<%= tbxTreatmentPressure1.ClientID %>').val('60');
    $('#<%= tbxFrequency.ClientID %>').val('2');
    $('#<%= tbxDuration.ClientID %>').val('1-2');
    $('#<%= tbxLengthOfNecessity.ClientID %>').val('');

    if (showOtherTbx)
      $trHCPCS.find('input[id$=tbxHCPCS_Other]').show();
    else
      $trHCPCS.find('input[id$=tbxHCPCS_Other]').hide();
  }

  function ToggleCompressionWrap($rb) {
    var $trCompressionWrap = $('#<%= trCompressionWrapSystem2.ClientID %>');
    $('input[type=radio]', $trCompressionWrap).each(function () {
      if ($rb.attr('id') != $(this).attr('id')) {
        $(this).removeAttr('checked');
      }
    });
  }

  function ClearInvalidFields($input) {
    if ($input.attr('id').indexOf('chkE0667') != -1 && !$('#<%= tblPatientSizeDetails_E0667.ClientID %>').is(":visible")) {
      var calfCirumference_E0667 = document.getElementById('<%= valtbxCalfCircumference_E0667.ClientID %>')
      if (!calfCirumference_E0667.isvalid) {
        $('#<%= tbxCalfCircumference_E0667.ClientID %>').val('');
        ValidatorValidate(calfCirumference_E0667);
      }
      var thighCirumference_E0667 = document.getElementById('<%= valtbxThighCircumference_E0667.ClientID %>')
      if (!thighCirumference_E0667.isvalid) {
        $('#<%= tbxThighCircumference_E0667.ClientID %>').val('');
        ValidatorValidate(thighCirumference_E0667);
      }
      var inseam_E0667 = document.getElementById('<%= valtbxInseam_E0667.ClientID %>')
      if (!inseam_E0667.isvalid) {
        $('#<%= tbxInseam_E0667.ClientID %>').val('');
        ValidatorValidate(inseam_E0667);
      }
    }
    else if ($input.attr('id').indexOf('chkE0669') != -1 && !$('#<%= tblPatientSizeDetails.ClientID %>').is(":visible")) {
      var calfCirumference = document.getElementById('<%= valtbxCalfCircumference.ClientID %>')
      if (!calfCirumference.isvalid) {
        $('#<%= tbxCalfCircumference.ClientID %>').val('');
        ValidatorValidate(calfCirumference);
      }
      var thighCirumference = document.getElementById('<%= valtbxThighCircumference.ClientID %>')
      if (!thighCirumference.isvalid) {
        $('#<%= tbxThighCircumference.ClientID %>').val('');
        ValidatorValidate(thighCirumference);
      }
      var inseam = document.getElementById('<%= valtbxInseam.ClientID %>')
      if (!inseam.isvalid) {
        $('#<%= tbxInseam.ClientID %>').val('');
        ValidatorValidate(inseam);
      }
    }
    else if ($input.attr('id').indexOf('rbNone') != -1 && !$('#<%= tblCompressionWrapSystemMeasurements.ClientID %>').is(":visible")) {
      var midCalfCirumference = document.getElementById('<%= valtbxMidCalfCircumference.ClientID %>')
      if (!midCalfCirumference.isvalid) {
        $('#<%= tbxMidCalfCircumference.ClientID %>').val('');
        ValidatorValidate(midCalfCirumference);
      }
      var footLength = document.getElementById('<%= valtbxFootLength.ClientID %>')
      if (!footLength.isvalid) {
        $('#<%= tbxFootLength.ClientID %>').val('');
        ValidatorValidate(footLength);
      }
      var ankleCircumference = document.getElementById('<%= valtbxAnkleCircumference.ClientID %>')
      if (!ankleCircumference.isvalid) {
        $('#<%= tbxAnkleCircumference.ClientID %>').val('');
        ValidatorValidate(ankleCircumference);
      }
      var kneeToFloorLength = document.getElementById('<%= valtbxKneeToFloorLength.ClientID %>')
      if (!kneeToFloorLength.isvalid) {
        $('#<%= tbxKneeToFloorLength.ClientID %>').val('');
        ValidatorValidate(kneeToFloorLength);
      }
    }
  }
</script>