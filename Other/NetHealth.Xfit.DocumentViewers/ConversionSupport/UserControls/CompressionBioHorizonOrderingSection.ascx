<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionBioHorizonOrderingSection" Codebehind="CompressionBioHorizonOrderingSection.ascx.cs" %>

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
    <tr id="trHCPCS" runat="server">
      <td colspan="2" style="padding-top:15px;">
        <asp:Label ID="lblHCPCSText" runat="server" CssClass="SubHeading" />
        <div style="padding-left:25px;" id="divHCPCS">
          <div runat="server" id="divHCPCS_E0651"><asp:RadioButton runat="server" ID="rblHCPCS_E0651" /> </div>
          <div runat="server" id="divHCPCS_E0652"><asp:RadioButton runat="server" ID="rblHCPCS_E0652" Checked="false" /> </div>
          <div runat="server" id="divHCPCS_E0675"><asp:RadioButton runat="server" ID="rblHCPCS_E0675" Checked="false" /> </div>
        </div>
        <br />
        <asp:Label runat="server" ID="lblHCPCSRequiredWarning" CssClass="CallOut" Visible="false" Text="Selecting a HCPCS code is required for this vendor"></asp:Label>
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

  <div id="divCompressionGarment" runat="server" visible="false">
    <table id="tblCompressionGarment" runat="server">
      <tr id="trCompressionGarmentSelection">
        <td>
          <asp:Label ID="lblCompressionGarmentSelectionText" runat="server" CssClass="SubHeading" Text="Compression Garments:" />
        </td>
      </tr>
      <tr runat="server" id="trCompressionGarmentOptions">
        <td style="vertical-align:top;">
          <asp:Label runat="server" ID="lblCompressioGarmentQuestion" Text="Select a compression garment if applicable:"></asp:Label>
          <div style="padding-left:25px;">
            <div runat="server" id="CompressionGarmentDetails">
              <asp:RadioButton runat="server" ID="rbGarmentA6545" /> <br />
              <asp:RadioButton runat="server" ID="rbGarmentA6531" /> <br />
              <asp:RadioButton runat="server" ID="rbGarmentNone" /> <br />
            </div>
          </div>
        </td>
      </tr>
    </table>
    <table id="tblCompressionGarmentProducts" runat="server">
      <tr runat="server" id="trCircAidMediJuxtaLite">
        <td style="padding-left:50px;">
          <asp:CheckBox runat="server" ID="chkCircAidMediJuxtaLite" />
        </td>
      </tr>
      <tr runat="server" id="trMediUlcerKit">
        <td style="padding-left:50px;">
          <asp:CheckBox runat="server" ID="chkMediUlcerKit" />
        </td>
      </tr>
    </table>  
    <table runat="server" width="100%" id="tblCompressionMeasurements">
      <tr>
        <td valign="top" class="TwoCells" id="tdCompressionMeasurementsLeft" runat="server">
          <table style="width:100%;">
            <tr runat="server" id="trCompressionMeasurementsLeftLegSection">
              <td><font style="text-decoration: underline;"><asp:Label ID="lblCompressionMeasurementsLeftLegSection" runat="server" Text="Left Leg:" /></font></td>
            </tr>
            <tr runat="server" id="trLeftAnkleMeasurement">
              <td><asp:Label ID="lblLeftAnkleMeasurement" runat="server" Text="Left Ankle Circumference:" /></td>
              <td><asp:Textbox ID="tbxLeftAnkleMeasurement" Width="50" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr>
              <td>
                <asp:CompareValidator ID="valGarmentAML" ControlToValidate="tbxLeftAnkleMeasurement" CssClass="CallOut"
                        runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                        ErrorMessage="Left Ankle Circumference must be a decimal number"></asp:CompareValidator>
              </td>
            </tr>
              <tr runat="server" id="trLeftCalfMeasurement">
              <td><asp:Label ID="lblLeftCalfMeasurement" runat="server" Text="Left Calf Circumference:" /></td>
              <td><asp:Textbox ID="tbxLeftCalfMeasurement" Width="50" runat="server" />  <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr>
              <td>
                <asp:CompareValidator ID="valGarmentCML" ControlToValidate="tbxLeftCalfMeasurement" CssClass="CallOut"
                        runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                        ErrorMessage="Left Calf Circumference must be a decimal number"></asp:CompareValidator>
              </td>
            </tr>
            <tr runat="server" id="trLeftLengthOfHeelToKnee">
              <td><asp:Label ID="lblLeftLengthOfHeelToKnee" runat="server" Text="Length from knee crease to floor:" /></td>
              <td><asp:Textbox ID="tbxLeftLengthOfHeelToKnee" Width="50" runat="server" />  <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr>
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
              <td><font style="text-decoration: underline;"><asp:Label ID="lblCompressionMeasurementsRightLegSection" runat="server" Text="Right Leg:" /></font></td>
            </tr>
            <tr runat="server" id="trRightAnkleMeasurement">
              <td><asp:Label ID="lblRightAnkleMeasurement" runat="server" Text="Right Ankle Circumference:" /></td>
              <td><asp:Textbox ID="tbxRightAnkleMeasurement" Width="50" runat="server" />  <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr>
              <td>
                <asp:CompareValidator ID="valGarmentAMR" ControlToValidate="tbxRightAnkleMeasurement" CssClass="CallOut"
                        runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                        ErrorMessage="Right Ankle Circumference must be a decimal number"></asp:CompareValidator>
              </td>
            </tr>
              <tr runat="server" id="trRightCalfMeasurement">
              <td><asp:Label ID="lblRightCalfMeasurement" runat="server" Text="Right Calf Circumference:" /></td>
              <td><asp:Textbox ID="tbxRightCalfMeasurement" Width="50" runat="server" />  <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr>
              <td>
                <asp:CompareValidator ID="valGarmentCMR" ControlToValidate="tbxRightCalfMeasurement" CssClass="CallOut"
                        runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                        ErrorMessage="Right Calf Circumference must be a decimal number"></asp:CompareValidator>
              </td>
            </tr>
            <tr runat="server" id="trRightLengthOfHeelToKnee">
              <td><asp:Label ID="lblRightLengthOfHeelToKnee" runat="server" Text="Length from knee crease to floor:" /></td>
              <td><asp:Textbox ID="tbxRightLengthOfHeelToKnee" Width="50" runat="server" />  <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr>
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
  </div>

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
					<asp:HiddenField ID="hdnRemainingCounter" runat="server" Value="150" />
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
    $("#<%= hdnRemainingCounter.ClientID %>").val(maxCount - curLength);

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

    if (showOtherTbx)
      $trHCPCS.find('input[id$=tbxHCPCS_Other]').show();
    else
      $trHCPCS.find('input[id$=tbxHCPCS_Other]').hide();
  }

  function ToggleCompressionGarment($rb) {
    var $trCompressionWrap = $('#<%= trCompressionGarmentOptions.ClientID %>');
    $('input[type=radio]', $trCompressionWrap).each(function () {
      if ($rb.attr('id') != $(this).attr('id')) {
        $(this).removeAttr('checked');
      }
    });
    var $tblCompressionWrapProducts = $('#<%= tblCompressionGarmentProducts.ClientID %>');
    $('input[type=checkbox]', $tblCompressionWrapProducts).each(function () {
      $(this).removeAttr('checked');
    });
    $('#<%= tblCompressionMeasurements.ClientID %>').hide();
  }

  function ToggleCompressionGarmentProducts($chk) {
    var $tblCompressionWrapProducts = $('#<%= tblCompressionGarmentProducts.ClientID %>');
    $('input[type=checkbox]', $tblCompressionWrapProducts).each(function () {
      if ($chk.attr('id') != $(this).attr('id')) {
        $(this).removeAttr('checked');
      }
    });
  }

  function CompressionGarmentProductsSelected() {
    var productChecked = false;
    var $tblCompressionWrapProducts = $('#<%= tblCompressionGarmentProducts.ClientID %>');
    $('input[type=checkbox]', $tblCompressionWrapProducts).each(function () {
      if ($(this).is(':checked'))
        productChecked = true;
    });
    return productChecked;
  }

  function BioHorizon_HCPCS_Changed($rb) {
    if ($rb.attr('id').indexOf('rblHCPCS_E0651') != -1 || $rb.attr('id').indexOf('rblHCPCS_E0652') != -1) {
      // update product ordering
      $('#<%= spnTreatmentPressureRange.ClientID %>').show();

      if (!isModify) {
        $('#<%= tbxTreatmentPressure1.ClientID %>').val('45');
        $('#<%= tbxTreatmentPressure2.ClientID %>').val('55');
        $('#<%= tbxFrequency.ClientID %>').val('1-2');
        $('#<%= tbxDuration.ClientID %>').val('1-2');
        $('#<%= tbxLengthOfNecessity.ClientID %>').val('');
      }

      if ($('#<%= chkE0669.ClientID %>').is(':checked'))
        $('#<%= chkE0669.ClientID %>').removeAttr('checked').click().removeAttr('checked');

      $('#divE0669').hide();
      $('#divE0667').show();
    }
    else if ($rb.attr('id').indexOf('rblHCPCS_E0675') != -1) {
      // upate product ordering
      $('#<%= spnTreatmentPressureRange.ClientID %>').hide();

      if (!isModify) {
        $('#<%= tbxTreatmentPressure1.ClientID %>').val('120');
        $('#<%= tbxTreatmentPressure2.ClientID %>').val('');
        $('#<%= tbxFrequency.ClientID %>').val('3-4');
        $('#<%= tbxDuration.ClientID %>').val('1-2');
        $('#<%= tbxLengthOfNecessity.ClientID %>').val('');
      }

      if ($('#<%= chkE0667.ClientID %>').is(':checked'))
        $('#<%= chkE0667.ClientID %>').removeAttr('checked').click().removeAttr('checked');

      $('#divE0667').hide();
      $('#divE0669').show();
    }

    // update med necessity tab
    BioHorizon_HCPCS_Changed_UpdateMedNecessity($rb);
  }

  // submit methods
  function BioHorizon_CompressionGarments_IsValid() {
    return !(($('#<%= rbGarmentA6545.ClientID %>').is(':checked') || $('#<%= rbGarmentA6531.ClientID %>').is(':checked')) && !CompressionGarmentProductsSelected());
  }

  function ClearInvalidFields() {
    if (!$('#<%= tblCompressionMeasurements.ClientID %>').is(":visible")) {
      var leftAnkle = document.getElementById('<%= valGarmentAML.ClientID %>')
      if (!leftAnkle.isvalid) {
        $('#<%= tbxLeftAnkleMeasurement.ClientID %>').val('');
        ValidatorValidate(leftAnkle);
      }
      var leftCalf = document.getElementById('<%= valGarmentCML.ClientID %>')
      if (!leftCalf.isvalid) {
        $('#<%= tbxLeftCalfMeasurement.ClientID %>').val('');
        ValidatorValidate(leftCalf);
      }
      var leftHeelToKnee = document.getElementById('<%= valGarmentLeftLengthOfHeelToKnee.ClientID %>')
      if (!leftHeelToKnee.isvalid) {
        $('#<%= tbxLeftLengthOfHeelToKnee.ClientID %>').val('');
        ValidatorValidate(leftHeelToKnee);
      }
      var rightAnkle = document.getElementById('<%= valGarmentAMR.ClientID %>')
      if (!rightAnkle.isvalid) {
        $('#<%= tbxRightAnkleMeasurement.ClientID %>').val('');
        ValidatorValidate(rightAnkle);
      }
      var rightCalf = document.getElementById('<%= valGarmentCMR.ClientID %>')
      if (!rightCalf.isvalid) {
        $('#<%= tbxRightCalfMeasurement.ClientID %>').val('');
        ValidatorValidate(rightCalf);
      }
      var rightHeelToKnee = document.getElementById('<%= valGarmentRightLengthOfHeelToKnee.ClientID %>')
      if (!rightHeelToKnee.isvalid) {
        $('#<%= tbxRightLengthOfHeelToKnee.ClientID %>').val('');
        ValidatorValidate(rightHeelToKnee);
      }
    }
    if (!$('#<%= tblPatientSizeDetails.ClientID %>').is(":visible")) {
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
  }
</script>