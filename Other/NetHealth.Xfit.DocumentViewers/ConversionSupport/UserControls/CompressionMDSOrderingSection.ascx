<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionMDSOrderingSection" Codebehind="CompressionMDSOrderingSection.ascx.cs" %>

<link rel="Stylesheet" href="../Styles/DateControl.css" type="text/css" />
<link rel="stylesheet" type="text/css" href="../Styles/ConsoleGrid.css" />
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
.Recommended
{
  background-color:rgb(255, 204, 153);
}
.Required
{
  background-color:rgb(255, 153, 153);
}
</style>
<asp:HiddenField ID="hdnRemainingCounter" runat="server" Value="150" />
<WoundExpert:ContentGroup ID="cgProductOrdering" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG" Title="Product Ordering">
<%--  <table class="DefaultWidth">
    <tr id="trHCPCS" runat="server">
      <td colspan="2" style="padding-top:15px;">
        <asp:Label ID="lblHCPCSText" runat="server" CssClass="SubHeading" />
        <div style="padding-left:10px;" id="divHCPCS">
          <div runat="server" id="divHCPCS_E0651"><asp:RadioButton runat="server" ID="rblHCPCS_E0651" /> </div>
          <div runat="server" id="divHCPCS_E0652"><asp:RadioButton runat="server" ID="rblHCPCS_E0652" Checked="false" /> </div>
        </div>
      </td>
    </tr>
    <tr>
</table>
  <table id="tblPatientRequiresTreatmentFor" runat="server">
    <tr>
      <td colspan="3" runat="server" id="trPatientRequiresTreatmentFor">
        <asp:Label ID="lblPatientRequiresTreatmentForText" runat="server" CssClass="SubHeading" Text="Patient Requires Treatment For:" />
      </td>
    </tr>
    <tr>
      <td colspan="3" runat="server" id="trE0651Warning">
        <asp:Label runat="server" CssClass="CallOut" Text="Insurance will only cover one E0651 (ActiTouch) system for patients who meet criteria" />
      </td>
    </tr>
    <tr runat="server" id="trExtremities">
      <td style="vertical-align:top;">
        <div style="padding-left:10px;">
          <asp:Label runat="server" style="font-weight:bold;" ID="lblLowerExtremityText" Text="Lower Extremity" />
          <div id="divLeft" runat="server">
            <WoundExpert:CheckBox runat="server" ID="chkLowerLeft" Text="Left" />
            <br />
            <WoundExpert:CheckBox runat="server" ID="chkLowerRight" Text="Right" />
          </div>
        </div>
      </td>
    </tr>
    </table>          
    
    <div id="divE0652Programs">
        <table id="tblLowerExtremityPrograms" class="grid black DefaultWidth" style="padding-left:10px;" cellpadding="0" cellspacing="0" runat="server"> 
          <tr id="trLowerExtremityProgramsHeader" class="gridHeader gridRow">
            <td class="gridCell" style="width:125px;">Select One</td>
            <td class="gridCell" style="width:250px;">Treatment Area</td>
            <td class="gridCell" style="width:150px;">Program</td>
            <td class="gridCell">Duration</td>
          </tr>
          <tr class="even gridRow">
            <td class="gridCell"><WoundExpert:CheckBox ID="chkL1Program" runat="server" /></td>
            <td class="gridCell">Full Leg and Core</td>
            <td class="gridCell">L1</td>
            <td class="gridCell">60 minutes</td>
          </tr>
          <tr class="odd gridRow">
            <td class="gridCell"><WoundExpert:CheckBox ID="chkL8Program" runat="server" /></td>
            <td class="gridCell">Full Leg</td>
            <td class="gridCell">L8</td>
            <td class="gridCell">45 minutes</td>
          </tr>
          <tr class="even gridRow">
            <td class="gridCell"><WoundExpert:CheckBox ID="chkL4Program" runat="server" /></td>
            <td class="gridCell">Full Leg Plus</td>
            <td class="gridCell">L4</td>
            <td class="gridCell">45 minutes</td>
          </tr>
          <tr class="odd gridRow">
            <td class="gridCell"><WoundExpert:CheckBox ID="chkL7Program" runat="server" /></td>
            <td class="gridCell">Half Leg</td>
            <td class="gridCell">L7</td>
            <td class="gridCell">30 minutes</td>
          </tr>
          <tr class="even gridRow">
            <td class="gridCell"><WoundExpert:CheckBox ID="chkL5Program" runat="server" /></td>
            <td class="gridCell">Half Leg Plus</td>
            <td class="gridCell">L5</td>
            <td class="gridCell">30 minutes</td>
          </tr>
          <tr style="height:10px;"></tr>
        </table>
    </div>

  <table runat="server" class="DefaultWidth" id="tblE0651LowerExtremityMeasurements" style="padding-left:10px;">
    <tr>
      <td><asp:Label runat="server" ID="lblE0651LowerExtremityMeasurementsText" Text="Lower Extremity Measurements:" style="font-weight:bold" /></td>
    </tr>
    <tr>
      <td valign="top" class="TwoCells" id="tdE0651LowerExtremityMeasurementsLeft" runat="server">
        <table style="width:100%;">
          <tr runat="server" id="trShoeSize">
            <td style="width:250px; height:50px;"><asp:Label ID="lblShoeSize" runat="server" Text="Shoe Size:" /></td>
            <td><asp:Textbox ID="tbxShoeSize" Width="35" MaxLength="4" runat="server" /></td>
          </tr>
          <tr>
            <td colspan="2">
              <asp:CustomValidator ID="valShoeSize" runat="server" ClientValidationFunction="CheckShoeSize" Display="dynamic" CssClass="CallOut" ControlToValidate="tbxShoeSize"
                      Text = "* Shoe Size must be a number between 4 and 18 that is divisible by .5"
                      ErrorMessage="Shoe Size must be a number between 4 and 18 that is divisible by .5"></asp:CustomValidator>
            </td>
          </tr>
          <tr runat="server" id="trFloorToKneeMeasurement">
            <td style="width:250px; height:50px;">
              <a href="javascript:void(null);" onclick="ShowCenteredDiv('divFloorToPoplitealTendon',true,0,0,true,false);">Floor to popliteal tendon:</a>
            </td>
            <td><asp:Textbox ID="tbxFloorToKneeMeasurement" Width="35" MaxLength="5" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
          </tr>
          <tr>
            <td colspan="2">
              <asp:Label ID="lblFloorToKneeWarningText" runat="server" style="display:none;" CssClass="CallOut" />
              <asp:CompareValidator ID="valFloorToKneeMeasurement" ControlToValidate="tbxFloorToKneeMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Floor to popliteal tendon must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
        </table>
      </td>
      <td class="vd" style="width:10px;">
        &nbsp;
      </td>
      <td valign="top" class="TwoCells">
        <table style="width:100%;">
            <tr runat="server" id="trLeftCalfMeasurement">
            <td style="width:250px; height:50px;"><asp:Label ID="lblLeftCalfMeasurement" runat="server" Text="Left Calf Widest Circumference: (if applicable)" /></td>
            <td><asp:Textbox ID="tbxLeftCalfMeasurement" Width="35" MaxLength="5" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
          </tr>
          <tr>
            <td colspan="2">
              <asp:Label ID="lblLeftCalfWarningText" runat="server" style="display:none;" CssClass="CallOut" />
              <asp:CompareValidator ID="valLeftCalfMeasurement" ControlToValidate="tbxLeftCalfMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Left Calf Circumference must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trRightCalfMeasurement">
            <td style="width:250px; height:50px;"><asp:Label ID="lblRightCalfMeasurement" runat="server" Text="Right Calf Widest Circumference: (if applicable)" /></td>
            <td><asp:Textbox ID="tbxRightCalfMeasurement" Width="35" MaxLength="5" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
          </tr>
          <tr>
            <td colspan="2">
              <asp:Label ID="lblRightCalfWarningText" runat="server" style="display:none;" CssClass="CallOut" />
              <asp:CompareValidator ID="valRightCalfMeasurement" ControlToValidate="tbxRightCalfMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Right Widest Calf Circumference must be a decimal number"></asp:CompareValidator>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
  <div id="divE0652Measurements">
    <table runat="server" class="DefaultWidth" id="tblE0652LowerExtremityMeasurements" style="padding-left:10px;">
      <tr>
        <td><asp:Label runat="server" ID="lblE0652LowerExtremityMeasurementsText" Text="Lower Extremity Measurements:" style="font-weight:bold" /></td>
      </tr>
      <tr>
        <td valign="top" class="TwoCells" id="tdE0652LowerExtremityMeasurementsLeft" runat="server">
          <table style="width:100%;">
            <tr runat="server" id="trE0652LegInseamMeasurement">
              <td><asp:Label ID="lblE0652LegInseamMeasurement" runat="server" Text="Leg Inseam:" /></td>
              <td><asp:Textbox ID="tbxE0652LegInseamMeasurement" Width="35" MaxLength="5" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr>
              <td colspan="2">
                <asp:CompareValidator ID="valE0652LegInseamMeasurement" ControlToValidate="tbxE0652LegInseamMeasurement" CssClass="CallOut"
                        runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                        ErrorMessage="Leg Inseam must be a decimal number"></asp:CompareValidator>
              </td>
            </tr>
            <tr runat="server" id="trE0652LeftThighMeasurement">
              <td><asp:Label ID="lblE0652LeftThighMeasurement" runat="server" Text="Left Thigh: (if applicable)" /></td>
              <td><asp:Textbox ID="tbxE0652LeftThighMeasurement" Width="35" MaxLength="5" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr>
              <td colspan="2">
                <asp:CompareValidator ID="valE0652LeftThighMeasurement" ControlToValidate="tbxE0652LeftThighMeasurement" CssClass="CallOut"
                        runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                        ErrorMessage="Left Thigh must be a decimal number"></asp:CompareValidator>
              </td>
            </tr>
            <tr runat="server" id="trE0652LeftCalfMeasurement">
              <td><asp:Label ID="lblE0652LeftCalfMeasurement" runat="server" Text="Left Calf: (if applicable)" /></td>
              <td><asp:Textbox ID="tbxE0652LeftCalfMeasurement" Width="35" MaxLength="5" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr>
              <td colspan="2">
                <asp:CompareValidator ID="valE0652LeftCalfMeasurement" ControlToValidate="tbxE0652LeftCalfMeasurement" CssClass="CallOut"
                        runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                        ErrorMessage="Left Calf must be a decimal number"></asp:CompareValidator>
              </td>
            </tr>
          </table>
        </td>
        <td class="vd" style="width:10px;">
          &nbsp;
        </td>
        <td valign="top" class="TwoCells" runat="server">
          <table style="width:100%;">
            <tr runat="server" id="trE0652HipsMeasurement">
              <td><asp:Label ID="lblE0652HipsMeasurement" runat="server" Text="Hips:" /></td>
              <td><asp:Textbox ID="tbxE0652HipsMeasurement" Width="35" MaxLength="5" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr>
              <td colspan="2">
                <asp:CompareValidator ID="valE0652HipsMeasurement" ControlToValidate="tbxE0652HipsMeasurement" CssClass="CallOut"
                        runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                        ErrorMessage="Hips must be a decimal number"></asp:CompareValidator>
              </td>
            </tr>
            <tr runat="server" id="trE0652RightThighMeasurement">
              <td><asp:Label ID="lblE0652RightThighMeasurement" runat="server" Text="Right Thigh: (if applicable)" /></td>
              <td><asp:Textbox ID="tbxE0652RightThighMeasurement" Width="35" MaxLength="5" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr>
              <td colspan="2">
                <asp:CompareValidator ID="valE0652RightThighMeasurement" ControlToValidate="tbxE0652RightThighMeasurement" CssClass="CallOut"
                        runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                        ErrorMessage="Right Thigh must be a decimal number"></asp:CompareValidator>
              </td>
            </tr>
            <tr runat="server" id="trE0652RightCalfMeasurement">
              <td><asp:Label ID="lblE0652RightCalfMeasurement" runat="server" Text="Right Calf: (if applicable)" /></td>
              <td><asp:Textbox ID="tbxE0652RightCalfMeasurement" Width="35" MaxLength="5" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr>
              <td colspan="2">
                <asp:CompareValidator ID="valE0652RightCalfMeasurement" ControlToValidate="tbxE0652RightCalfMeasurement" CssClass="CallOut"
                        runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                        ErrorMessage="Right Calf must be a decimal number"></asp:CompareValidator>
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </div>--%>


    <table class="DefaultWidth">
    <tr id="trDoNotSubstitute" runat="server">
      <td style="padding-top:15px;">
            <asp:Label runat="server" id="lblPrescriptionInformation"><u>Prescription Information</u></asp:Label>&nbsp;
           <WoundExpert:CheckBox runat="server" ID="chkDoNotSubstitute" Text="Do not substitute" />
      </td>
    </tr>
    <tr id="trVenaPro" runat="server">
      <td style="padding-top:15px;">
           <WoundExpert:CheckBox runat="server" ID="chkVenaPro" Text="VenaPro (50mm Hg, 1 min. cycle)" />
            
            <table runat="server" id="tblVenaProSerialNumber" style="display:none">
                <tr runat="server" id="trVenaProSerialNumber">
                    <td>
                        Serial Number (if dispensed in clinic):&nbsp;
                        <asp:Textbox runat="server" id="tbxVenaProSerialNumber" maxlength="50"></asp:Textbox>
                    </td>
                </tr>
            </table>
      </td>
    </tr>
    <tr id="trAeroWrap" runat="server">
      <td style="padding-top:15px;">
           <WoundExpert:CheckBox runat="server" ID="chkAeroWrap" Text="Aero-Wrap" />
            
            <table runat="server" id="tblAeroWrap" style="display:none">
                <tr runat="server" id="trAeroWrapQuantity">
                    <td style="padding-left:10px;">
                        Quantity:&nbsp;
                        <asp:DropDownList runat="server" id="ddlAaeroWrapQuantity">
                            <asp:listitem Text="1" Value="1" Selected="True"></asp:listitem>
                            <asp:listitem Text="2" Value="2"></asp:listitem>
                        </asp:DropDownList>
                    </td>
                    <td colspan="2"></td>
                </tr>
                <tr>
                    <td valign="top" class="TwoCells" id="tdCompressionMeasurementsLeft" runat="server" style="padding-left:20px;">
                      <table style="width:100%;">
                        <tr runat="server" id="trCompressionMeasurementsLeftLegSection">
                          <td><font style="text-decoration: underline;"><asp:Label ID="lblCompressionMeasurementsLeftLegSection" runat="server" Text="Leg 1:" /></font></td>
                        </tr>
                            <tr runat="server" id="trLeftCalfMeasurement">
                          <td><asp:Label ID="lblLeftCalfMeasurement" runat="server" Text="Calf Circumference:" /></td>
                          <td><asp:Textbox ID="tbxLeftCalfMeasurement" Width="50" runat="server" />  <% Response.Write(MeasurementUnit); %></td>
                        </tr>
                        <tr>
                          <td>
                            <asp:CompareValidator ID="valGarmentCML" ControlToValidate="tbxLeftCalfMeasurement" CssClass="CallOut"
                                    runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                    ErrorMessage="Left Calf Circumference must be a decimal number"></asp:CompareValidator>
                          </td>
                        </tr>
                        <tr runat="server" id="trLeftAnkleMeasurement">
                          <td><asp:Label ID="lblLeftAnkleMeasurement" runat="server" Text="Ankle Circumference:" /></td>
                          <td><asp:Textbox ID="tbxLeftAnkleMeasurement" Width="50" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
                        </tr>
                        <tr>
                          <td>
                            <asp:CompareValidator ID="valGarmentAML" ControlToValidate="tbxLeftAnkleMeasurement" CssClass="CallOut"
                                    runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                    ErrorMessage="Left Ankle Circumference must be a decimal number"></asp:CompareValidator>
                          </td>
                        </tr>                        
                        <tr runat="server" id="trLeftFootMeasurement">
                          <td><asp:Label ID="lblLeftFootMeasurement" runat="server" Text="Foot Circumference:" /></td>
                          <td><asp:Textbox ID="tbxLeftFootMeasurement" Width="50" runat="server" />  <% Response.Write(MeasurementUnit); %></td>
                        </tr>
                        <tr>
                          <td>
                            <asp:CompareValidator ID="valLeftFootMeasurement" ControlToValidate="tbxLeftFootMeasurement" CssClass="CallOut"
                                    runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                    ErrorMessage="Foot Circumference must be a decimal number"></asp:CompareValidator>
                          </td>
                        </tr>
                      </table>
                    </td>
                    <td class="vd" style="width:10px;">
                      &nbsp;
                    </td>
                    <td valign="top" class="TwoCells">
                      <table style="width:100%;" id="tblCompressionMeasurementsRight" runat="server">
                        <tr runat="server" id="trCompressionMeasurementsRightLegSection">
                          <td><font style="text-decoration: underline;"><asp:Label ID="lblCompressionMeasurementsRightLegSection" runat="server" Text="Leg 2:" /></font></td>
                        </tr>
                           <tr runat="server" id="trRightCalfMeasurement">
                          <td><asp:Label ID="lblRightCalfMeasurement" runat="server" Text="Calf Circumference:" /></td>
                          <td><asp:Textbox ID="tbxRightCalfMeasurement" Width="50" runat="server" />  <% Response.Write(MeasurementUnit); %></td>
                        </tr>
                        <tr>
                          <td>
                            <asp:CompareValidator ID="valGarmentCMR" ControlToValidate="tbxRightCalfMeasurement" CssClass="CallOut"
                                    runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                    ErrorMessage="Right Calf Circumference must be a decimal number"></asp:CompareValidator>
                          </td>
                        </tr>
                        <tr runat="server" id="trRightAnkleMeasurement">
                          <td><asp:Label ID="lblRightAnkleMeasurement" runat="server" Text="Ankle Circumference:" /></td>
                          <td><asp:Textbox ID="tbxRightAnkleMeasurement" Width="50" runat="server" />  <% Response.Write(MeasurementUnit); %></td>
                        </tr>
                        <tr>
                          <td>
                            <asp:CompareValidator ID="valGarmentAMR" ControlToValidate="tbxRightAnkleMeasurement" CssClass="CallOut"
                                    runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                    ErrorMessage="Right Ankle Circumference must be a decimal number"></asp:CompareValidator>
                          </td>
                        </tr>                         
                        <tr runat="server" id="trRightFootMeasurement">
                          <td><asp:Label ID="lblRightFootMeasurement" runat="server" Text="Foot Circumference:" /></td>
                          <td><asp:Textbox ID="tbxRightFootMeasurement" Width="50" runat="server" />  <% Response.Write(MeasurementUnit); %></td>
                        </tr>
                        <tr>
                          <td>
                            <asp:CompareValidator ID="valRightFootMeasurement" ControlToValidate="tbxRightFootMeasurement" CssClass="CallOut"
                                    runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                    ErrorMessage="Foot Circumference must be a decimal number"></asp:CompareValidator>
                          </td>
                        </tr>
                      </table>
                    </td>
                </tr>
            </table>
      </td>
    </tr>
    <tr id="trOtherIPCDevice" runat="server">
      <td style="padding-top:15px;">
           <WoundExpert:CheckBox runat="server" ID="chkOtherIPCDevice" Text="Other IPC Device" />

            <table runat="server" id="tblOtherIPCDeviceSerialNumber" style="display:none">
                <tr runat="server" id="trOtherIPCDeviceSerialNumber">
                    <td>
                        Serial Number (if dispensed in clinic):&nbsp;
                        <asp:Textbox runat="server" id="tbxOtherIPCDeviceSerialNumber" maxlength="50"></asp:Textbox>
                    </td>
                </tr>
            </table>
      </td>
    </tr>
    <tr id="trOtherMDS" runat="server">
      <td style="padding-top:15px;">
           <WoundExpert:CheckBox runat="server" ID="chkOtherMDS" Text="Other"/>

            <asp:Textbox runat="server" id="tbxOtherMDSSpecify" maxlength="200" style="display:none"></asp:Textbox>
            <table runat="server" id="tblOtherMDSSerialNumber" style="display:none">
                <tr runat="server" id="trOtherMDSSerialNumber">
                    <td>
                        Serial Number (if dispensed in clinic):&nbsp;
                        <asp:Textbox runat="server" id="tbxOtherMDSSerialNumber" maxlength="50"></asp:Textbox>
                    </td>
                </tr>
            </table>
      </td>
    </tr>
    </table>
</WoundExpert:ContentGroup>

<script type="text/javascript">

  $(document).ready(function () {
<%--    if (!$('#<%= chkVenaPro.ClientID %>').is(':checked')) {
      $('#<%= tbxVenaProSerialNumber.ClientID %>').attr('keepDisabled', 'true');
    }
      if (!$('#<%= chkOtherMDS.ClientID %>').is(':checked')) {
          $('#<%= tbxOtherMDSSerialNumber.ClientID %>').attr('keepDisabled', 'true');
      }--%>
<%--      if ($('#<%= rblHCPCS_E0651.ClientID %>').prop('checked'))
          BindToggleCheckBoxes(GetLowerExtremityCheckBoxes());--%>
  });

    function toggleSerialNumbers($chk, $tbl, $tbx)
    {
        if ($chk.is(':checked')) 
            $tbl.show();                 
        else 
            $tbl.hide();
        AaeroWrapQuantityChange();
    }

    var ddlAaeroWrapQuantityID = '#<%= ddlAaeroWrapQuantity.ClientID%>';
    var tblCompressionMeasurementsRightID = '#<%= tblCompressionMeasurementsRight.ClientID%>';
    $(ddlAaeroWrapQuantityID).change(AaeroWrapQuantityChange);
    function AaeroWrapQuantityChange() {
        var selectedItem = $(ddlAaeroWrapQuantityID + " option:selected").text();
        if (selectedItem == "2")
            $(tblCompressionMeasurementsRightID).show();
        else
            $(tblCompressionMeasurementsRightID).hide();
    }
    //tdCompressionMeasurementsLeft
    //tblCompressionMeasurementsRight

<%--    function MDS_HCPCS_Changed($rb) {
        //UncheckLowerExtremityCheckboxes();

        //if ($rb.attr('id').indexOf('rblHCPCS_E0651') != -1) {
            $('#<%= tblBasicPump.ClientID %>').hide();
            $('#<%= lblPumpNotAppropriate.ClientID %>').hide();
            $('#<%= tblPumpNotAppropriate.ClientID %>').hide();
            $('#<%= divRequiresSupplementalProgram.ClientID %>').hide();
            $('#<%= tblSupplementalLowerExtremityPrograms.ClientID %>').hide();
            $('#<%= tblProgramDetails.ClientID %>').hide();
            $('#<%= tblSupplementalProgramDetails.ClientID %>').hide();
            $('#<%= tblLowerExtremityPrograms.ClientID %>').hide();
            $('#<%= tblE0652LowerExtremityMeasurements.ClientID %>').hide();

            $('#<%= ddlRequiresSupplementalProgram.ClientID %>').val('');

            $('#<%= tblE0651OrderDetails.ClientID %>').show();
            $('#<%= trE0651Warning.ClientID %>').show();
            $('#<%= tblE0651LowerExtremityMeasurements.ClientID %>').show();

            $('#<%= lblContraindications.ClientID %>').text('Contraindications: An ankle brachial pressure index <0.8, Decompensated/congestive cardiac failure, Severe arteriosclerosis or other' +
                                                            ' ischemic vascular disease, Diabetes in association with peripheral disease, Acute infection of the skin such as cellulitis, Diagnosis' +
                                                            ' of suspected acute deep vein thrombosis (DVT) or pulmonary embolism, Pulmonary edema, Acute thrombophlebitis, Leg gangrene, Any lower limb malignancy.');--%>

<%---            var lowerExtremityCheckboxes = GetLowerExtremityCheckBoxes();
            UnbindToggleCheckBoxes(lowerExtremityCheckboxes);
            BindToggleCheckBoxes(lowerExtremityCheckboxes);
        }
        else if ($rb.attr('id').indexOf('rblHCPCS_E0652') != -1) {
            $('#<%= tblE0651OrderDetails.ClientID %>').hide();
            $('#<%= trE0651Warning.ClientID %>').hide();
            $('#<%= tblE0651LowerExtremityMeasurements.ClientID %>').hide();

            $('#<%= tblBasicPump.ClientID %>').show();
            $('#<%= lblPumpNotAppropriate.ClientID %>').show();
            $('#<%= tblPumpNotAppropriate.ClientID %>').show();

            if ($('#<%= chkLowerLeft.ClientID %>').is(':checked') || $('#<%= chkLowerRight.ClientID %>').is(':checked')) {
                $('#<%= tblLowerExtremityPrograms.ClientID %>').show();
                $('#<%= tblProgramDetails.ClientID %>').show();
                $('#<%= divRequiresSupplementalProgram.ClientID %>').show();
                $('#<%= tblE0652LowerExtremityMeasurements.ClientID %>').show();
                if ($('#<%= ddlRequiresSupplementalProgram.ClientID %> option:selected').text() == 'Yes') {
                    $('#<%= tblSupplementalLowerExtremityPrograms.ClientID %>').show();
                    $('#<%= tblSupplementalProgramDetails.ClientID %>').show();
                }
            

            $('#<%= lblContraindications.ClientID %>').text('Contraindications: Infections/Inflammation, Deep Vein Thrombosis (DVT), Increased Lymphatic Return is undesirable, Acute Cancer,' +
                                                                ' Thrombophlebitis, Episodes of Pulmonary Embolism, Congestive Heart Failure (CHF), Pulmonary Edema.');
            UnbindToggleCheckBoxes(GetLowerExtremityCheckBoxes());
        }

    ClearInvalidFields();
    }--%>

    function EnableDisableItemFromCheckbox($chk, $itemToToggle, $itemValidator, status) {
        if ($chk && $itemToToggle) {
            if ($chk.is(':checked')) {
                $itemToToggle.removeAttr('disabled');
                if (status == 'Required')
                    $itemToToggle.addClass('Required');
                else if (status = 'Recommended') {
                    $itemToToggle.addClass('Recommended');
                }
            }
            else {
                $itemToToggle.attr('disabled', 'disabled');
                $itemToToggle.val('');
                if (status == 'Required')
                    $itemToToggle.removeClass('Required');
                if (status == 'Recommended')
                    $itemToToggle.removeClass('Recommended');
                if ($itemValidator)
                    $itemValidator.hide();
            }
        }
    }

<%--    function ToggleHCPCS($rb) {
        var $trHCPCS = $('#<%= trHCPCS.ClientID %>');
        $('input[type=radio]', $trHCPCS).each(function () {
            if ($rb.attr('id') != $(this).attr('id')) {
                $(this).removeAttr('checked');
            }
        });
    }--%>

<%--    function ToggleLowerExtremityPrograms($chk) {
        var $tblLowerExtremityPrograms = $('#<%= tblLowerExtremityPrograms.ClientID %>');
        $('input[type=checkbox]', $tblLowerExtremityPrograms).each(function () {
            if ($chk.attr('id') != $(this).attr('id')) {
                $(this).removeAttr('checked');
            }
        });
    }--%>

<%--    function UncheckLowerExtremityCheckboxes() {
        UncheckCheckbox(document.getElementById('<%= chkLowerLeft.ClientID %>'));
        UncheckCheckbox(document.getElementById('<%= chkLowerRight.ClientID %>'));
    }--%>

<%--    function GetLowerExtremityCheckBoxes() {
        var $chkLeft = $('#<%= chkLowerLeft.ClientID %>');
        var $chkRight = $('#<%= chkLowerRight.ClientID %>');
        var chkArray = [];

        chkArray.push($chkLeft);
        chkArray.push($chkRight);

        return chkArray;
    }--%>

<%--    function ClearInvalidFields() {
        if (!$('#<%= tblE0651LowerExtremityMeasurements.ClientID %>').is(":visible")) {
            var shoeSize = document.getElementById('<%= valShoeSize.ClientID %>')
            if (!shoeSize.isvalid) {
                $('#<%= tbxShoeSize.ClientID %>').val('');
                ValidatorValidate(shoeSize);
            }
            var floorToKneeMeasurement = document.getElementById('<%= valFloorToKneeMeasurement.ClientID %>')
            if (!floorToKneeMeasurement.isvalid) {
                $('#<%= tbxFloorToKneeMeasurement.ClientID %>').val('');
                ValidatorValidate(floorToKneeMeasurement);
            }
            var leftCalfMeasurement = document.getElementById('<%= valLeftCalfMeasurement.ClientID %>')
            if (!leftCalfMeasurement.isvalid) {
                $('#<%= tbxLeftCalfMeasurement.ClientID %>').val('');
                ValidatorValidate(leftCalfMeasurement);
            }
            var rightCalfMeasurement = document.getElementById('<%= valRightCalfMeasurement.ClientID %>')
            if (!rightCalfMeasurement.isvalid) {
                $('#<%= tbxRightCalfMeasurement.ClientID %>').val('');
                ValidatorValidate(rightCalfMeasurement);
            }
        }
        if (!$('#<%= tblE0652LowerExtremityMeasurements.ClientID %>').is(":visible")) {
            var E0652LegInseamMeasurement = document.getElementById('<%= valE0652LegInseamMeasurement.ClientID %>')
            if (!E0652LegInseamMeasurement.isvalid) {
                $('#<%= tbxE0652LegInseamMeasurement.ClientID %>').val('');
                ValidatorValidate(E0652LegInseamMeasurement);
            }
            var E0652LeftThighMeasurement = document.getElementById('<%= valE0652LeftThighMeasurement.ClientID %>')
            if (!E0652LeftThighMeasurement.isvalid) {
                $('#<%= tbxE0652LeftThighMeasurement.ClientID %>').val('');
                ValidatorValidate(E0652LeftThighMeasurement);
            }
            var E0652LeftCalfMeasurement = document.getElementById('<%= valE0652LeftCalfMeasurement.ClientID %>')
            if (!E0652LeftCalfMeasurement.isvalid) {
                $('#<%= tbxE0652LeftCalfMeasurement.ClientID %>').val('');
                ValidatorValidate(E0652LeftCalfMeasurement);
            }
            var E0652RightThighMeasurement = document.getElementById('<%= valE0652RightThighMeasurement.ClientID %>')
            if (!E0652RightThighMeasurement.isvalid) {
                $('#<%= tbxE0652RightThighMeasurement.ClientID %>').val('');
                ValidatorValidate(E0652RightThighMeasurement);
            }
            var E0652RightCalfMeasurement = document.getElementById('<%= valE0652RightCalfMeasurement.ClientID %>')
            if (!E0652RightCalfMeasurement.isvalid) {
                $('#<%= tbxE0652RightCalfMeasurement.ClientID %>').val('');
                ValidatorValidate(E0652RightCalfMeasurement);
            }
            var E0652HipsMeasurement = document.getElementById('<%= valE0652HipsMeasurement.ClientID %>')
            if (!E0652HipsMeasurement.isvalid) {
                $('#<%= tbxE0652HipsMeasurement.ClientID %>').val('');
                ValidatorValidate(E0652HipsMeasurement);
            }
        }
    }--%>

<%--    function ToggleProgramList($chk) {
        if ($('#<%= rblHCPCS_E0652.ClientID %>').is(':checked')) {

            if (!$('#<%= chkLowerLeft.ClientID %>').is(':checked') && !$('#<%= chkLowerRight.ClientID %>').is(':checked')) {
                $('#<%= tblLowerExtremityPrograms.ClientID %>').hide();
                $('#<%= tblE0652LowerExtremityMeasurements.ClientID %>').hide();
            }
            else if ($chk.is(':checked')) {
                $('#<%= tblLowerExtremityPrograms.ClientID %>').show();
                $('#<%= tblE0652LowerExtremityMeasurements.ClientID %>').show();
            }
        }
    }--%>

<%--    function ToggleFrequencyRBs() {
        var lowerLeftChecked = $('#<%= chkLowerLeft.ClientID %>').is(':checked');
        var lowerRightChecked = $('#<%= chkLowerRight.ClientID %>').is(':checked');
        if ((lowerLeftChecked && !lowerRightChecked) ||
            (!lowerLeftChecked && lowerRightChecked)) {
            $('#<%= tr1xDaily.ClientID %>').show();
            $('#<%= tr2xDaily.ClientID %>').show();
            $('#<%= trTreatmentsPerWeek.ClientID %>').show();
            $('#<%= tr2_Extremities_AlternateAMPM.ClientID %>').hide();
            $('#<%= tr2_Extremities_AlternateDaily.ClientID %>').hide();
            $('#<%= trOpposite_Extremities_AlternateAMPM.ClientID %>').hide();
            $('#<%= trOpposite_Extremities_AlternateDaily.ClientID %>').hide();
            $('#<%= tr4_Limbs.ClientID %>').hide();

            if (!$('#<%= rbl_TreatmentsPerWeek.ClientID %>').is(':checked')) {
                $('#<%= tbxWeeks.ClientID %>').attr('disabled', 'disabled');
                $('#<%= tbxTreatments.ClientID %>').attr('disabled', 'disabled');
                $('#<%= tbxWeeks.ClientID %>').val('');
                $('#<%= tbxTreatments.ClientID %>').val('');
            }
            else {
                $('#<%= tbxWeeks.ClientID %>').removeAttr('disabled');
                $('#<%= tbxTreatments.ClientID %>').removeAttr('disabled');
            }
            $('#<%= rbl_2_Extremities_AlternateAMPM.ClientID %>').removeAttr('checked');
            $('#<%= rbl_2_Extremities_AlternateDaily.ClientID %>').removeAttr('checked');
            $('#<%= rbl_Opposite_Extremities_AlternateAMPM.ClientID %>').removeAttr('checked');
            $('#<%= rbl_Opposite_Extremities_AlternateDaily.ClientID %>').removeAttr('checked');
            $('#<%= rbl_4_Limbs.ClientID %>').removeAttr('checked');
        }
        else if (lowerLeftChecked && lowerRightChecked) {
            $('#<%= tr1xDaily.ClientID %>').hide();
            $('#<%= tr2xDaily.ClientID %>').hide();
            $('#<%= trTreatmentsPerWeek.ClientID %>').hide();
            $('#<%= tr2_Extremities_AlternateAMPM.ClientID %>').show();
            $('#<%= tr2_Extremities_AlternateDaily.ClientID %>').show();
            $('#<%= trOpposite_Extremities_AlternateAMPM.ClientID %>').hide();
            $('#<%= trOpposite_Extremities_AlternateDaily.ClientID %>').hide();
            $('#<%= tr4_Limbs.ClientID %>').hide();

            $('#<%= tbxWeeks.ClientID %>').attr('disabled', 'disabled');
            $('#<%= tbxTreatments.ClientID %>').attr('disabled', 'disabled');
            $('#<%= tbxWeeks.ClientID %>').val('');
            $('#<%= tbxTreatments.ClientID %>').val('');

            $('#<%= rbl_1xDaily.ClientID %>').removeAttr('checked');
            $('#<%= rbl_2xDaily.ClientID %>').removeAttr('checked');
            $('#<%= rbl_TreatmentsPerWeek.ClientID %>').removeAttr('checked');
            $('#<%= rbl_Opposite_Extremities_AlternateAMPM.ClientID %>').removeAttr('checked');
            $('#<%= rbl_Opposite_Extremities_AlternateDaily.ClientID %>').removeAttr('checked');
        }
        else if (!lowerLeftChecked && !lowerRightChecked) {
            $('#<%= rbl_1xDaily.ClientID %>').removeAttr('checked');
            $('#<%= rbl_2xDaily.ClientID %>').removeAttr('checked');
            $('#<%= rbl_TreatmentsPerWeek.ClientID %>').removeAttr('checked');
            $('#<%= rbl_2_Extremities_AlternateAMPM.ClientID %>').removeAttr('checked');
            $('#<%= rbl_2_Extremities_AlternateDaily.ClientID %>').removeAttr('checked');
            $('#<%= rbl_Opposite_Extremities_AlternateAMPM.ClientID %>').removeAttr('checked');
            $('#<%= rbl_Opposite_Extremities_AlternateDaily.ClientID %>').removeAttr('checked');
            $('#<%= rbl_4_Limbs.ClientID %>').removeAttr('checked');
            $('#<%= tbxWeeks.ClientID %>').attr('disabled', 'disabled');
            $('#<%= tbxTreatments.ClientID %>').attr('disabled', 'disabled');
            $('#<%= tbxWeeks.ClientID %>').val('');
            $('#<%= tbxTreatments.ClientID %>').val('');
        }
    }--%>

    function UnbindToggleCheckBoxes(chkArray) {
        $.each(chkArray, function (index, Element) {
            chkArray[index].off('change.Toggle');
        });
    }

    function BindToggleCheckBoxes(chkArray) {
        $.each(chkArray, function (index, Element) {
            var cloneArray = chkArray.slice();
            cloneArray.splice(index, 1);
            chkArray[index].on('change.Toggle', function () {
                ToggleCheckBoxes.apply(this, cloneArray);
            });
        });
    }

    function ToggleCheckBoxes(chkBxArray) {
        if (this.checked) {
            $.each(chkBxArray, function () {
                UncheckCheckbox(this);
            });
        }
    }

    function UncheckCheckbox(chk) {
        if (chk.checked) {
            chk.checked = false;
            chk.onclick();
        }
    }
</script>