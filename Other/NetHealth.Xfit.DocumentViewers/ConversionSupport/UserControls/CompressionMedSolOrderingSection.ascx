<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionMedSolOrderingSection" Codebehind="CompressionMedSolOrderingSection.ascx.cs" %>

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
          <div runat="server" id="divVenousLymphatic"><asp:RadioButton runat="server" ID="rblVenousLymphatic" Checked="false" /></div>
          <div runat="server" id="divArtAssist"><asp:RadioButton runat="server" ID="rblArtAssist" Checked="false" /></div>
        </div>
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
        <td style="vertical-align:top;">
        <div style="width:130px;">
          <WoundExpert:CheckBox runat="server" ID="chkAbdominal" Text="Pants/Abdominal" />
        </div>
      </td>
        <td style="vertical-align:top;">
        <div style="width:130px;">
          <WoundExpert:CheckBox runat="server" ID="chkChest" Text="Chest/Trunk" />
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
  <table runat="server" id="tblNeedsAmputeeCuff">
    <tr runat="server" id="trNeedsAmputeeCuff">
      <td><asp:Label runat="server" ID="lblNeedsAmputeeCuffText" /></td>
      <td><WoundExpert:DropDownList runat="server" ID="ddlNeedsAmputeeCuff" /></td>
    </tr>
  </table>

  <table runat="server" id="tblSeverityOfPitting" visible="false">
    <tr>
      <td><asp:Label runat="server" ID="lblSeverityOfPittingText" /></td>
      <td><WoundExpert:DropDownList runat="server" ID="ddlSeverityOfPitting" /></td>
    </tr>
  </table>
  <asp:HiddenField ID="hdnHasLEA" Value="false" runat="server" Visible="false" />
  <table runat="server" id="tblLEA" visible="false">
    <tr>
      <td><span class="SubHeading">Lower Extremity Measurements:</span></td>
    </tr>
    <tr id="trCalfMeasurement" runat="server">
      <td colspan="3" class="PaddingLeft PaddingRight">
          <span style="text-decoration:underline;">Calf</span>
          <table style="width: 100%;">
              <tr id="trPointOfMeasurementCalf" runat="server">
                  <td style="width: 217px;" id="tdcalfPoint1" runat="server">
                      Point of Measurement:
                      <WoundExpert:TextBox ID="txtCalfPointOfMeasurementDistance" runat="server" Width="35px"
                          TabIndex="103"></WoundExpert:TextBox>
                      <% Response.Write(MeasurementUnit); %>
                  </td>
                  <td style="width: 175px;" id="tdcalfPoint2" runat="server">
                      From:
                      <WoundExpert:TextBox ID="txtCalfPointOfMeasurementReference" Width="100px" TabIndex="104"
                          runat="server"></WoundExpert:TextBox>
                  </td>
                  <td style="width: 140px;">
                      Left:
                      <asp:TextBox ID="txtLeftCalfMeasurement" runat="server" Width="35px" TabIndex="105"></asp:TextBox>
                      <% Response.Write(MeasurementUnit); %>
                  </td>
                  <td>
                      Right:
                      <asp:TextBox ID="txtRightCalfMeasurement" Width="35px" runat="server" TabIndex="106"></asp:TextBox>
                      <% Response.Write(MeasurementUnit); %>
                  </td>
              </tr>
              <tr id="trCalfValidators">
                <td>
                  <asp:CompareValidator ID="valCPM" Display="dynamic" ControlToValidate="txtCalfPointOfMeasurementDistance"
                      CssClass="CallOut" runat="server" Type="double" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Calf Point of Measurement must be a decimal number"></asp:CompareValidator></td>
                <td>
                  <WoundExpert:LengthValidator ID="valCalfReference" runat="server" ControlToValidate="txtCalfPointOfMeasurementReference"
                      MaximumLength="100" Text="* over 100 characters long" ErrorMessage="Calf 'From' may not have more than 100 characters."
                      Display="dynamic" CssClass="CallOut"></WoundExpert:LengthValidator>
                </td>
                <td>
                  <asp:CompareValidator ID="valCML" ControlToValidate="txtLeftCalfMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Calf Measurement Left must be a decimal number"></asp:CompareValidator></td>
                <td>
                  <asp:CompareValidator ID="valCMR" ControlToValidate="txtRightCalfMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Calf Measurement Right must be a decimal number"></asp:CompareValidator></td>
              </tr>
          </table>
      </td>
    </tr>
    <tr id="trAnkleMeasurement" runat="server">
        <td colspan="3" class="PaddingLeft PaddingRight">
            <span style="text-decoration:underline;">Ankle</span>
            <table style="width: 100%;">
              <tr id="trPointOfMeasurementAnkle" runat="server">
                  <td style="width: 217px;" id="tdAnklePoint1" runat="server">
                      Point of Measurement:
                      <WoundExpert:TextBox ID="txtAnklePointOfMeasurementDistance" runat="server" Width="35px"
                          TabIndex="120" ></WoundExpert:TextBox>
                      <% Response.Write(MeasurementUnit); %>
                  </td>
                  <td style="width: 175px;" id="tdAnklePoint2" runat="server">
                      From:
                      <WoundExpert:TextBox ID="txtAnklePointOfMeasurementReference" Width="100px" TabIndex="121"
                          runat="server"></WoundExpert:TextBox>
                  </td>
                  <td style="width: 140px;">
                      Left:
                      <asp:TextBox ID="txtLeftAnkleMeasurement" runat="server" Width="35px"
                          TabIndex="122"></asp:TextBox>
                      <% Response.Write(MeasurementUnit); %>
                  </td>
                  <td>
                      Right:
                      <asp:TextBox ID="txtRightAnkleMeasurement" Width="35px" runat="server"
                          TabIndex="123"></asp:TextBox>
                      <% Response.Write(MeasurementUnit); %>
                  </td>
              </tr>
              <tr id="trAnkleValidators">
                  <td>
                      <asp:CompareValidator ID="valAPM" Display="dynamic" ControlToValidate="txtAnklePointOfMeasurementDistance"
                          CssClass="CallOut" runat="server" Type="double" Operator="dataTypeCheck" Text="* Invalid Number"
                          ErrorMessage="Ankle Point of Measurement must be a decimal number"></asp:CompareValidator></td>
                  <td>
                      <WoundExpert:LengthValidator ID="valAnkleReference" runat="server" ControlToValidate="txtAnklePointOfMeasurementReference"
                          MaximumLength="100" Text="* over 100 characters long" ErrorMessage="Ankle 'From' may not have more than 100 characters."
                          Display="dynamic" CssClass="CallOut"></WoundExpert:LengthValidator>
                  </td>
                  <td>
                      <asp:CompareValidator ID="valAML" ControlToValidate="txtLeftAnkleMeasurement" CssClass="CallOut"
                          runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                          ErrorMessage="Ankle Measurement Left must be a decimal number"></asp:CompareValidator></td>
                  <td>
                      <asp:CompareValidator ID="valAMR" ControlToValidate="txtRightAnkleMeasurement" CssClass="CallOut"
                          runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                          ErrorMessage="Ankle Measurement Right must be a decimal number"></asp:CompareValidator></td>
              </tr>
            </table>
        </td>
    </tr>
    <tr id="trFootMeasurement" runat="server">
        <td colspan="3" class="PaddingLeft PaddingRight">
            <span style="text-decoration:underline;">Foot</span>
            <table style="width: 100%;">
              <tr id="trPointOfMeasurementFoot" runat="server">
                  <td style="width: 217px;" id="tdFootPoint1" runat="server">
                      Point of Measurement:
                      <WoundExpert:TextBox ID="txtFootPointOfMeasurementDistance" runat="server" Width="35px"
                          TabIndex="130"></WoundExpert:TextBox>
                      <% Response.Write(MeasurementUnit); %>
                  </td>
                  <td style="width: 175px;" id="tdFootPoint2" runat="server">
                      From:
                      <WoundExpert:TextBox ID="txtFootPointOfMeasurementReference" Width="100px" TabIndex="131"
                          runat="server"></WoundExpert:TextBox>
                  </td>
                  <td style="width: 140px;">
                      Left:
                      <asp:TextBox ID="txtLeftFootMeasurement" runat="server" Width="35px" TabIndex="132"></asp:TextBox>
                      <% Response.Write(MeasurementUnit); %>
                  </td>
                  <td>
                      Right:
                      <asp:TextBox ID="txtRightFootMeasurement" Width="35px" runat="server" TabIndex="133"></asp:TextBox>
                      <% Response.Write(MeasurementUnit); %>
                  </td>
              </tr>
              <tr id="trFootValidators">
                  <td>
                      <asp:CompareValidator ID="valFPM" Display="dynamic" ControlToValidate="txtFootPointOfMeasurementDistance"
                          CssClass="CallOut" runat="server" Type="double" Operator="dataTypeCheck" Text="* Invalid Number"
                          ErrorMessage="Foot Point of Measurement must be a decimal number"></asp:CompareValidator></td>
                  <td>
                      <WoundExpert:LengthValidator ID="valFootReference" runat="server" ControlToValidate="txtFootPointOfMeasurementReference"
                          MaximumLength="100" Text="* over 100 characters long" ErrorMessage="Foot 'From' may not have more than 100 characters."
                          Display="dynamic" CssClass="CallOut"></WoundExpert:LengthValidator>
                  </td>
                  <td>
                      <asp:CompareValidator ID="valFML" ControlToValidate="txtLeftFootMeasurement" CssClass="CallOut"
                          runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                          ErrorMessage="Foot Measurement Left must be a decimal number"></asp:CompareValidator></td>
                  <td>
                      <asp:CompareValidator ID="valFMR" ControlToValidate="txtRightFootMeasurement" CssClass="CallOut"
                          runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                          ErrorMessage="Foot Measurement Right must be a decimal number"></asp:CompareValidator></td>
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

  function MedSol_PumpInformation_Changed($rb) {
    if ($rb.attr('id').indexOf('rblVenousLymphatic') != -1) {
      // update product ordering
      $('#<%= tbxTreatmentPressure1.ClientID %>').val('40');
      $('#<%= tbxFrequency.ClientID %>').val('3');
      $('#<%= tbxDuration.ClientID %>').val('1');
      $('#<%= tbxLengthOfNecessity.ClientID %>').val('');

      $('#<%= tblNeedsAmputeeCuff.ClientID %>').hide();
      $('#<%= tblShoulderAttachment.ClientID %>').show();
    }
    else if ($rb.attr('id').indexOf('rblArtAssist') != -1) {
      // update product ordering
      $('#<%= tbxTreatmentPressure1.ClientID %>').val('120');
      $('#<%= tbxFrequency.ClientID %>').val('3');
      $('#<%= tbxDuration.ClientID %>').val('1');
      $('#<%= tbxLengthOfNecessity.ClientID %>').val('');

      $('#<%= tblShoulderAttachment.ClientID %>').hide();
      $('#<%= tblNeedsAmputeeCuff.ClientID %>').show();
    }

    // update med necessity
    MedSol_UpdateMedNecessityTab($rb);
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