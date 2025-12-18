<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CompressionLymphacareOrderingSection.ascx.cs" Inherits="UserControls_CompressionLymphacareOrderingSection" %>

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
    <hr />
    <table class="DefaultWidth">
     <tr runat="server" id="trMFGPreference">
            <td style="width:30%;vertical-align:middle"><asp:Label runat="server" ID="lblMFGPreferenceText" Text="MFG Preference :"/><span id="spnMFGPreference" style="display:inline;" class="CallOut">*</span></td>
            <td>
                 <asp:RadioButtonList ID="rbMFGPreference" runat="server" RepeatDirection="Horizontal" onclick="ToggleMFGPreference();" style="display:inline"></asp:RadioButtonList>
                 <WoundExpert:TextBox runat="server" ID="tbxOtherMFGPreference" Width="100" MaxLength="50"   style="display:none; vertical-align:5px;" />
            </td>
          </tr>
    </table>
    <hr />
    <table class="DefaultWidth">
    <tr id="trHCPCS" runat="server">
      <td colspan="2" style="padding-top:15px;">
        <asp:Label ID="lblHCPCSText" runat="server" CssClass="SubHeading" />
        <div style="padding-left:25px;" id="divHCPCS">
          <div runat="server" id="divSegmentalNonGradient"><asp:RadioButton runat="server" ID="rblSegmentalNonGradient" Checked="false" /></div>
          <div runat="server" id="divSegmentalGradient"><asp:RadioButton runat="server" ID="rblSegmentalGradient" Checked="false" /></div>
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
                <asp:TextBox runat="server" ID="tbxTreatmentPressure1" MaxLength="50" CssClass="ProductOrderingInfoTextBox" />  <span id="spnTreatment1Label" runat="server">mm/Hg</span>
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
        <div style="width:100px;">
          <WoundExpert:CheckBox runat="server" ID="chkLegs" Text="Legs" />
          <div style="padding-left:15px; display:none;" id="divLegs" runat="server">
            <WoundExpert:CheckBox runat="server" ID="chkLegsLeft" Text="Left" />
            <br />
            <WoundExpert:CheckBox runat="server" ID="chkLegsRight" Text="Right" />
             <br />
            <WoundExpert:CheckBox runat="server" ID="chkBilateral" Text="Bilateral" />
          </div>
        </div>
      </td>
      <td style="vertical-align:top;">
        <div style="width:100px;">
          <WoundExpert:CheckBox runat="server" ID="chkArms" Text="Arms" />
          <div style="padding-left:15px; display:none;" id="divArms" runat="server">
            <WoundExpert:CheckBox runat="server" ID="chkArmsLeft" Text="Left" />
            <br />
            <WoundExpert:CheckBox runat="server" ID="chkArmsRight" Text="Right" />
            <br />
            <WoundExpert:CheckBox runat="server" ID="chkShoulder" Text="Shoulder" />
          </div>
        </div>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
<script type="text/javascript">

  $(document).ready(function () {
  });

  function PumpInformation_Changed($rb) {
      if ($rb.attr('id').indexOf('rblSegmentalNonGradient') != -1) {
      // update product ordering
          $('#<%= tbxTreatmentPressure1.ClientID %>').val('45,45,45,45,45,45');
      $('#<%= tbxFrequency.ClientID %>').val('2');
      $('#<%= tbxDuration.ClientID %>').val('1');
      $('#<%= tbxLengthOfNecessity.ClientID %>').val('99');
    }
      else if ($rb.attr('id').indexOf('rblSegmentalGradient') != -1) {
      // update product ordering
      $('#<%= tbxTreatmentPressure1.ClientID %>').val('50,47,45,42,39,36,34,30');
      $('#<%= tbxFrequency.ClientID %>').val('2');
      $('#<%= tbxDuration.ClientID %>').val('1');
      $('#<%= tbxLengthOfNecessity.ClientID %>').val('99');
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

    function ToggleMFGPreference() {
        var showOtherTbx = $('#<%= tbxOtherMFGPreference.ClientID %>');
        $('#<%= rbMFGPreference.ClientID %> input:checked').val() == "Other" ? showOtherTbx.show() : showOtherTbx.hide();
    }

    function CheckMFGPreferenceRequiredFields() {
        var rbMFGPreference = $('#<%= rbMFGPreference.ClientID %> input:checked');
        if (!rbMFGPreference.val() || (rbMFGPreference.val() == "Other" && $('#<%= tbxOtherMFGPreference.ClientID %>').val() == "")) {
            return true;
        }
        else 
            return false;
     }
</script>