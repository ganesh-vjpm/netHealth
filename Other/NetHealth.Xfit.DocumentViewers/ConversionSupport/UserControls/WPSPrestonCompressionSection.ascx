<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSPrestonCompressionSection" Codebehind="WPSPrestonCompressionSection.ascx.cs" %>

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
.PrestonCompressionSubSection{
    padding-left:20px;
}
</style>

<script type="text/javascript">
    var initial = false;
    $(document).ready(function () {
        $('.PrestonCompressionProduct').click(function (){
            ToggleCompressionProductChildSection(this, true);
        });
        $('.PrestonCompressionMeasurements').hide();
        $('.PrestonCompressionOther').hide();
        $('.PrestonCompressionProduct').each(function () {
            ToggleCompressionProductChildSection(this, false);
        });
    });
</script>

<asp:HiddenField runat='server' ID='hdnCompressionMeasurementUnit' Value='' />
       
<WoundExpert:ContentGroup ID="cgCompressionMeasurements" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG">
     <table style="width:100%;">
            <tr>
                <td data-child-id="trDualLayerJuxaLite">
                    <asp:RadioButton ID="rbJuxtaLite" runat="server" GroupName="PrestonCompressionSection" CssClass="PrestonCompressionProduct"></asp:RadioButton>
                </td>
            </tr>
             <tr id="trDualLayerJuxaLite" class="DualLayer" style="display:none;">
                 <td class="PrestonCompressionSubSection">
                     <asp:Label ID="lblDualLayerJuxaLite" runat="server"></asp:Label>
                     <asp:DropDownList ID="ddlDualLayerJuxaLite" runat="server" CssClass="DualLayerDropDown">
                         <asp:ListItem Text="" Value=""></asp:ListItem>
                         <asp:ListItem Text="Yes" Value="1" />
                         <asp:ListItem Text="No" Value="0"/>
                     </asp:DropDownList>
                 </td>
             </tr>
            <tr>
                <td data-child-id="trFarrowWrap">
                    <asp:RadioButton ID="rbFarrowWrap" runat="server" GroupName="PrestonCompressionSection" CssClass="PrestonCompressionProduct"></asp:RadioButton>
                </td>
            </tr>
            <tr id="trFarrowWrap" class="DualLayer" style="display:none;">
                 <td class="PrestonCompressionSubSection">
                     <asp:Label ID="lblFarrowWrap" runat="server"></asp:Label>
                     <asp:DropDownList ID="ddlFarrowWrap" runat="server" CssClass="DualLayerDropDown">
                         <asp:ListItem Text="" Value=""></asp:ListItem>
                         <asp:ListItem Text="Yes" Value="1" />
                         <asp:ListItem Text="No" Value="0"/>
                     </asp:DropDownList>
                 </td>
             </tr>
            <tr>
                <td data-child-id="">
                    <asp:RadioButton ID="rbSingleLayerStocking" runat="server" GroupName="PrestonCompressionSection" CssClass="PrestonCompressionProduct"></asp:RadioButton>
                </td>
            </tr>
            <tr>
                <td data-child-id="">
                    <asp:RadioButton ID="rbDualLayerStocking" runat="server" GroupName="PrestonCompressionSection" CssClass="PrestonCompressionProduct"></asp:RadioButton>
                </td>
            </tr>
            <tr>
                <td data-child-id="trCompreFlexLITE">
                    <asp:RadioButton ID="rbCompreFlexLITE" runat="server" GroupName="PrestonCompressionSection" CssClass="PrestonCompressionProduct"></asp:RadioButton>                                       
                </td>
            </tr>
            <tr id="trCompreFlexLITE" class="DualLayer" style="display:none;">
                 <td class="PrestonCompressionSubSection">
                     <asp:Label ID="lblCompreFlexLITE" runat="server"></asp:Label>
                     <asp:DropDownList ID="ddlCompreFlexLITE" runat="server" CssClass="DualLayerDropDown">
                         <asp:ListItem Text="" Value=""></asp:ListItem>
                         <asp:ListItem Text="Yes" Value="1" />
                         <asp:ListItem Text="No" Value="0"/>
                     </asp:DropDownList>
                 </td>
             </tr>
            <tr>
                <td data-child-id="trOther">
                    <asp:RadioButton ID="rbOther" runat="server" GroupName="PrestonCompressionSection" CssClass="PrestonCompressionProduct"></asp:RadioButton>
                    <asp:TextBox ID="txtOther" runat="server" CssClass="PrestonCompressionOther"></asp:TextBox>
                </td>
            </tr>
            <tr id="trOther" class="DualLayer" style="display:none;">
                 <td class="PrestonCompressionSubSection">
                     <asp:Label ID="lblDualLayerOther" runat="server"></asp:Label>
                     <asp:DropDownList ID="ddlDualLayerOther" runat="server" CssClass="DualLayerDropDown">
                         <asp:ListItem Text="" Value=""></asp:ListItem>
                         <asp:ListItem Text="Yes" Value="1" />
                         <asp:ListItem Text="No" Value="0"/>
                     </asp:DropDownList>
                 </td>
             </tr>
            <tr>
                <td data-child-id="">
                    <asp:RadioButton ID="rbNone" runat="server" GroupName="PrestonCompressionSection" CssClass="PrestonCompressionProduct"></asp:RadioButton>
                </td>
            </tr>
        </table>
  <table runat="server" id="tblCompressionMeasurements" class="PrestonCompressionMeasurements">
    <tr>
      <td valign="top" class="TwoCells" id="tdCompressionMeasurementsLeft" runat="server">
        <table style="width:100%;">
          <tr runat="server" id="trCompressionMeasurementsLeftLegSection">
            <td><font style="text-decoration: underline;"><asp:Label ID="lblCompressionMeasurementsLeftLegSection" runat="server" /></font></td>
          </tr>
          <tr runat="server" id="trLeftAnkleMeasurement">
            <td><asp:Label ID="lblLeftAnkleMeasurement" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxLeftAnkleMeasurement" Width="50" runat="server" CssClass="PrestonMeasurementText"/>  <% Response.Write(CompressionMeasurementUnit); %>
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
              <asp:Textbox ID="tbxLeftCalfMeasurement" Width="50" runat="server" CssClass="PrestonMeasurementText"/> <% Response.Write(CompressionMeasurementUnit); %>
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
              <asp:Textbox ID="tbxLeftLengthOfHeelToKnee" Width="50" runat="server" CssClass="PrestonMeasurementText"/> <% Response.Write(CompressionMeasurementUnit); %>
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
              <asp:Textbox ID="tbxRightAnkleMeasurement" Width="50" runat="server" CssClass="PrestonMeasurementText"/> <% Response.Write(CompressionMeasurementUnit); %>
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
              <asp:Textbox ID="tbxRightCalfMeasurement" Width="50" runat="server" CssClass="PrestonMeasurementText"/> <% Response.Write(CompressionMeasurementUnit); %>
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
              <asp:Textbox ID="tbxRightLengthOfHeelToKnee" Width="50" runat="server" CssClass="PrestonMeasurementText"/> <% Response.Write(CompressionMeasurementUnit); %>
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