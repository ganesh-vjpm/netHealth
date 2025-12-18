<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionTactileOrderingSection" Codebehind="CompressionTactileOrderingSection.ascx.cs" %>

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
  <table class="DefaultWidth">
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
      <td style="padding-left:25px;">
          <asp:Label runat="server" ID="lblContraindications" CssClass="CallOut"></asp:Label><br />
      </td>
    </tr>
    <tr>
      <td style="padding-left:25px;">
          <asp:Label runat="server" ID="lblPatientHasContraindications" />&nbsp;&nbsp;<WoundExpert:DropDownList runat="server" ID="ddlPatientHasContraindications" />
      </td>
    </tr>
    <tr id="trPhysicianWishesToProceed" runat="server">
      <td style="padding-left:25px;">
          <asp:Label runat="server" ID="lblPhysicianWishesToProceed" />&nbsp;&nbsp;<WoundExpert:CheckBox runat="server" ID="chkPhysicianWishesToProceed" />
      </td>
    </tr>
  </table>
  <table class="DefaultWidth" id="tblBasicPump" runat="server" style="padding-left:25px;">
    <tr>
      <td><asp:Label runat="server" ID="lblTriedBasicPump" Text="Has patient tried a basic pump?" />&nbsp;&nbsp;<WoundExpert:DropDownList runat="server" ID="ddlTriedBasicPump" /></td>
      <td><span class="CallOut">Basic pump defined as a non-calibrated pressure pump (E0651).</span></td>
    </tr>
  </table>
  <asp:Label runat="server" ID="lblPumpNotAppropriate" Text="A basic pump was/is not appropriate for this patient because? (select all that apply)" />
  <table class="DefaultWidth" id="tblPumpNotAppropriate" runat="server" style="padding-left:50px;">
    <tr>
      <td><WoundExpert:CheckBox ID="chkUnableToTolerate" Text="Unable to tolerate" runat="server" /></td>
      <td><WoundExpert:CheckBox ID="chkGenitalEdema" Text="Genital edema" runat="server" /></td>
    </tr>
    <tr>
      <td><WoundExpert:CheckBox ID="chkExacerbatedSymptoms" Text="Exacerbated symptoms" runat="server" /></td>
      <td><WoundExpert:CheckBox ID="chkCompromisedSkinIntegrity" Text="Compromised Skin Integrity" runat="server" /></td>
    </tr>
    <tr>
      <td><WoundExpert:CheckBox ID="chkDevelopedFibroticCuff" Text="Developed fibrotic cuff" runat="server" /></td>
      <td><WoundExpert:CheckBox ID="chkTruncalEdema" Text="Truncal edema" runat="server" /></td>
    </tr>
    <tr>
      <td><WoundExpert:CheckBox ID="chkUnableToAccomodateSize" Text="Unable to accomodate size" runat="server" /></td>
      <td><WoundExpert:CheckBox ID="chkNoClinicalImprovement" Text="No clinical improvement" runat="server" /></td>
    </tr>
  </table>
  <br />
  <table class="DefaultWidth" id="tblE0651OrderDetails" runat="server">
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table width="100%;" id="tblOrderDetails">
          <tr>
            <td colspan="2" style="padding-left:10px;"><asp:Label runat="server" Text="Intermittent Compression Mode:" style="font-weight:bold;" />                
            </td>
          </tr>
          <tr runat="server" id="trIntermittentTreatmentPressure">
            <td style="padding-left:25px; width:165px;"><asp:Label runat="server" ID="lblIntermittentTreatmentPressureText" Text="Treatment Pressure:" /></td>
            <td>
              <asp:Label runat="server" ID="lblIntermittentTreatmentPressure" Text="50mmHg foot, ankle; 45mmHg mid-calf; 40mmHg upper calf" />
            </td>
          </tr>
          <tr runat="server" id="trIntermittentDuration">
            <td style="padding-left:25px;"><asp:Label runat="server" ID="lblIntermittentDurationText" Text="Duration:"/><span id="spnIntermittentDuration" style="display:inline;" class="CallOut">*</span></td>
            <td>
              <asp:RadioButton runat="server" ID="rblIntermittentDuration2hours1day" Text="2 hours, 1x per day" /><br />
              <asp:RadioButton runat="server" ID="rblIntermittentDuration1hour2days" Text="1 hour, 2x per day" /><br />
              <asp:RadioButton runat="server" ID="rblIntermittentDurationOther" Text="Other" />&nbsp;&nbsp;<WoundExpert:TextBox runat="server" ID="tbxOtherIntermittentDuration" Width="50" style="display:none;" />
            </td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top" class="TwoCells">
        <table width="100%;" id="tblOrderDetails2">
          <tr>
            <td colspan="2" style="padding-left:10px;"><asp:Label runat="server" Text="Sustained Compression Mode:" style="font-weight:bold;" /></td>
          </tr>
          <tr runat="server" id="trSustainedTreatmentPressure">
            <td style="padding-left:25px; width:165px;"><asp:Label runat="server" ID="lblSustainedTreatmentPressureText" Text="Treatment Pressure:" />                
            </td>
            <td>
              <asp:Label runat="server" ID="lblSustainedTreatmentPressure" Text="40mmHg foot, ankle; 30mmHg mid-calf; 20mmHg upper calf" /> 
            </td>
          </tr>
          <tr runat="server" id="trSustainedDuration">
            <td style="padding-left:25px;"><asp:Label runat="server" ID="lblSustainedDurationText" Text="Duration:" />
                <span id="spnSustainedDuration" style="display:inline;" class="CallOut">*</span>
            </td>
            <td>
              <asp:RadioButton runat="server" ID="rblSustainedDuration10" Text="10 hours" /><br />
              <asp:RadioButton runat="server" ID="rblSustainedDurationOther" Text="Other" />&nbsp;&nbsp;<WoundExpert:TextBox runat="server" ID="tbxOtherSustainedDuration" Width="50" style="display:none;" />
            </td>
          </tr>
          <tr runat="server" id="trLifetimePurchase">
            <td style="padding-left:25px; vertical-align:top;"><asp:Label runat="server" ID="lblLifetimePurchaseText" Text="Lifetime Purchase?" /></td>
            <td><WoundExpert:DropDownList runat="server" ID="ddlLifetimePurchase" /></td>
          </tr>
        </table>
      </td>
    </tr>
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
    <tr style="height:10px;"></tr>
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
    <table runat="server" class="DefaultWidth" id="tblProgramDetails" style="padding-left:10px;">
      <tr>
        <td style="vertical-align:top" class="TwoCells">
          <table width="100%;">
            <tr runat="server" id="trProgramFrequencyText">
              <td colspan="2"><asp:Label runat="server" ID="lblProgramFrequencyText" Text="Select Frequency:" /></td>
            </tr>
            <tr runat="server" id="tr1xDaily">
              <td>
                <asp:RadioButton runat="server" ID="rbl_1xDaily" />
              </td>
              <td style="text-align:left;">
                <asp:Label runat="server" ID="lbl_1xDaily" AssociatedControlID="rbl_1xDaily" />
              </td>
            </tr>
            <tr runat="server" id="tr2xDaily">
              <td>
                <asp:RadioButton runat="server" ID="rbl_2xDaily" />
              </td>
              <td>
                <asp:Label runat="server" ID="lbl_2xDaily" AssociatedControlID="rbl_2xDaily" />
              </td>
            </tr>
            <tr runat="server" id="trTreatmentsPerWeek">
              <td>
                <asp:RadioButton runat="server" ID="rbl_TreatmentsPerWeek" />
              </td>
              <td>
                <asp:TextBox ID="tbxTreatments" runat="server" Width="20" /><asp:Label ID="lblTreatments" runat="server" /><asp:Label runat="server" ID="lbl_TreatmentsPerWeek" AssociatedControlID="rbl_TreatmentsPerWeek" Text=" treatment(s) for" /> 
                <asp:TextBox ID="tbxWeeks" runat="server" Width="20" /><asp:Label ID="lblWeeks" runat="server" /><asp:Label runat="server" ID="lbl_TreatmentsPerWeek2" AssociatedControlID="rbl_TreatmentsPerWeek" Text=" weeks, 1x daily thereafter" /> 
              </td>
            </tr>
            <tr runat="server" id="tr2_Extremities_AlternateAMPM">
              <td>
                <asp:RadioButton runat="server" ID="rbl_2_Extremities_AlternateAMPM" />
              </td>
              <td>
                <asp:Label runat="server" ID="lbl_2_Extremities_AlternateAMPM" AssociatedControlID="rbl_2_Extremities_AlternateAMPM" />
              </td>
            </tr>
            <tr runat="server" id="tr2_Extremities_AlternateDaily">
              <td>
                <asp:RadioButton runat="server" ID="rbl_2_Extremities_AlternateDaily" />
              </td>
              <td>
                <asp:Label runat="server" ID="lbl_2_Extremities_AlternateDaily" AssociatedControlID="rbl_2_Extremities_AlternateDaily" />
              </td>
            </tr>
            <tr runat="server" id="trOpposite_Extremities_AlternateAMPM">
              <td>
                <asp:RadioButton runat="server" ID="rbl_Opposite_Extremities_AlternateAMPM" />
              </td>
              <td>
                <asp:Label runat="server" ID="lbl_Opposite_Extremities_AlternateAMPM" AssociatedControlID="rbl_Opposite_Extremities_AlternateAMPM" />
              </td>
            </tr>
            <tr runat="server" id="trOpposite_Extremities_AlternateDaily">
              <td>
                <asp:RadioButton runat="server" ID="rbl_Opposite_Extremities_AlternateDaily" />
              </td>
              <td>
                <asp:Label runat="server" ID="lbl_Opposite_Extremities_AlternateDaily" AssociatedControlID="rbl_Opposite_Extremities_AlternateDaily" />
              </td>
            </tr>
            <tr runat="server" id="tr4_Limbs">
              <td>
                <asp:RadioButton runat="server" ID="rbl_4_Limbs" />
              </td>
              <td>
                <asp:Label runat="server" ID="lbl_4_Limbs" AssociatedControlID="rbl_4_Limbs" /><br />
                <asp:Label runat="server" ID="lbl3LimbsWarningText" CssClass="CallOut" Text="If only 3 limbs are affected disregard the 4th treatment." style="display:none;" />
              </td>
            </tr>
          </table>
          <table width="100%;">
            <tr runat="server" id="trDistalPressure">
              <td><asp:Label runat="server" ID="lblDistalPressureText" Text="Distal Pressure:" /></td>
              <td>
                <WoundExpert:DropDownList runat="server" ID="ddlDistalPressure" />
              </td>
            </tr>
          </table>
        </td>
        <td class="vd">&nbsp;</td>
        <td style="vertical-align:top" class="TwoCells">
          <table width="100%;">
            <tr runat="server" id="trProgramLifetimePurchase">
              <td style="vertical-align:top;"><asp:Label runat="server" ID="lblProgramLifetimePurchaseText" Text="Lifetime Purchase?" /></td>
              <td><WoundExpert:DropDownList runat="server" ID="ddlProgramLifetimePurchase" /></td>
            </tr>
          </table>
        </td>
      </tr>
      <tr style="height:10px;"></tr>
    </table>
    <div id="divRequiresSupplementalProgram" runat="server">
      <asp:Label style="padding-left:10px;" runat="server" ID="lblRequiresSupplementalProgram" Text="Does patient require supplemental program?" />&nbsp;&nbsp;<WoundExpert:DropDownList ID="ddlRequiresSupplementalProgram" runat="server" />
    </div>
    <br />
    <table id="tblSupplementalLowerExtremityPrograms" class="grid black DefaultWidth" style="padding-left:10px;" cellpadding="0" cellspacing="0" runat="server"> 
      <tr id="trSupplementalLowerExtremityProgramsHeader" class="gridHeader gridRow">
        <td class="gridCell" style="width:125px;">Select As Needed</td>
        <td class="gridCell" style="width:250px;">Treatment Area</td>
        <td class="gridCell" style="width:150px;">Program</td>
        <td class="gridCell">Duration</td>
      </tr>
      <tr class="even gridRow">
        <td class="gridCell"><WoundExpert:CheckBox ID="chkL2SupplementalProgram" runat="server" /></td>
        <td class="gridCell">Trunk</td>
        <td class="gridCell">L2</td>
        <td class="gridCell">15 minutes</td>
      </tr>
      <tr class="odd gridRow">
        <td class="gridCell"><WoundExpert:CheckBox ID="chkL3SupplementalProgram" runat="server" /></td>
        <td class="gridCell">Trunk and Thigh</td>
        <td class="gridCell">L3</td>
        <td class="gridCell">30 minutes</td>
      </tr>
      <tr class="even gridRow">
        <td class="gridCell"><WoundExpert:CheckBox ID="chkL6SupplementalProgram" runat="server" /></td>
        <td class="gridCell">Foot Only</td>
        <td class="gridCell">L6</td>
        <td class="gridCell">15 minutes</td>
      </tr>
      <tr class="odd gridRow">
        <td class="gridCell"><WoundExpert:CheckBox ID="chkL7SupplementalProgram" runat="server" /></td>
        <td class="gridCell">Calf/Foot</td>
        <td class="gridCell">L7</td>
        <td class="gridCell">30 minutes</td>
      </tr>
      <tr style="height:10px;"></tr>
    </table>
    <br />
    <table runat="server" class="DefaultWidth" id="tblSupplementalProgramDetails" style="padding-left:10px;">
      <tr runat="server" id="trSupplementalProgramFrequency"> 
        <td colspan="2"><asp:Label runat="server" ID="lblSupplementalProgramFrequencyText" Text="Frequency:" /></td>
      </tr>
      <tr>
        <td>
          <asp:RadioButton runat="server" ID="rblDailyWithPrimaryProgram" />
        </td>
        <td>
          <asp:Label runat="server" ID="lblDailyWithPrimaryProgram" AssociatedControlID="rblDailyWithPrimaryProgram" Text="Daily With Primary Program" />
        </td>
      </tr>
      <tr>
        <td>
          <asp:RadioButton runat="server" ID="rblXPerWeek" />
        </td>
        <td>
          <asp:TextBox ID="tbxXPerWeek" runat="server" Width="20" Enabled="false" />
          <asp:Label runat="server" ID="lblXPerWeek" AssociatedControlID="rblXPerWeek" Text="x/week" />
        </td>
      </tr>
      <tr>
        <td>
          <asp:RadioButton runat="server" ID="rblAsNeeded" />
        </td>
        <td>
          <asp:Label runat="server" ID="lblAsNeeded" AssociatedControlID="rblAsNeeded" Text="As Needed" />
        </td>
      </tr>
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
  </div>

  <div id="divFloorToPoplitealTendon" style="display: none; width: 500px;" class="PopUp">
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('divFloorToPoplitealTendon');">
      <img src="../images/btn_close.gif" alt="close" />
    </a>
  </div>
  <h2>
    Floor To Popliteal Tendon Definition
  </h2>
  <div class="PopUpBody">
    <div>
      Have patient seated in chair, without shoes, feet flat on the floor, with knees bent forming a 90 degree angle. Measure from floor to point on side of leg where knee bend takes place.
    </div>
  </div>
  <br />
  <div class="PopUpFooter">
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('divFloorToPoplitealTendon');">
      <img src="../images/btn_close_large.gif" alt="Close" /></a>
  </div>
</div>
</WoundExpert:ContentGroup>

<script type="text/javascript">

  $(document).ready(function () {
    if (!$('#<%= chkLowerLeft.ClientID %>').is(':checked')) {
      $('#<%= tbxLeftCalfMeasurement.ClientID %>').attr('keepDisabled', 'true');
        $('#<%= tbxLeftCalfMeasurement.ClientID %>').removeClass('Required');
      $('#<%= tbxE0652LeftCalfMeasurement.ClientID %>').attr('keepDisabled', 'true');
        $('#<%= tbxE0652LeftCalfMeasurement.ClientID %>').removeClass('Recommended');
      $('#<%= tbxE0652LeftThighMeasurement.ClientID %>').attr('keepDisabled', 'true');
        $('#<%= tbxE0652LeftThighMeasurement.ClientID %>').removeClass('Recommended');
    }

    if (!$('#<%= chkLowerRight.ClientID %>').is(':checked')) {
      $('#<%= tbxRightCalfMeasurement.ClientID %>').attr('keepDisabled', 'true');
        $('#<%= tbxRightCalfMeasurement.ClientID %>').removeClass('Required');
      $('#<%= tbxE0652RightCalfMeasurement.ClientID %>').attr('keepDisabled', 'true');
        $('#<%= tbxE0652RightCalfMeasurement.ClientID %>').removeClass('Recommended');
      $('#<%= tbxE0652RightThighMeasurement.ClientID %>').attr('keepDisabled', 'true');
        $('#<%= tbxE0652RightThighMeasurement.ClientID %>').removeClass('Recommended');
    }

    if (!$('#<%= rbl_TreatmentsPerWeek.ClientID %>').is(':checked')) {
      $('#<%= tbxTreatments.ClientID %>').attr('keepDisabled', 'true');
      $('#<%= tbxWeeks.ClientID %>').attr('keepDisabled', 'true');
    }

    if (!$('#<%= rblXPerWeek.ClientID %>').is(':checked')) {
      $('#<%= tbxXPerWeek.ClientID %>').attr('keepDisabled', 'true');
    }

    ToggleCalfWarning($('#<%= tbxLeftCalfMeasurement.ClientID %>'), $('#<%= lblLeftCalfWarningText.ClientID %>'));
    ToggleCalfWarning($('#<%= tbxRightCalfMeasurement.ClientID %>'), $('#<%= lblRightCalfWarningText.ClientID %>'));
    ToggleFloorToKneeWarning();
    ToggleFrequencyRBs();

    if ($('#<%= rblHCPCS_E0651.ClientID %>').prop('checked'))
        BindToggleCheckBoxes(GetLowerExtremityCheckBoxes());    
  });

  function Tactile_HCPCS_Changed($rb) {
    UncheckLowerExtremityCheckboxes();

    if ($rb.attr('id').indexOf('rblHCPCS_E0651') != -1) {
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
                                                      ' of suspected acute deep vein thrombosis (DVT) or pulmonary embolism, Pulmonary edema, Acute thrombophlebitis, Leg gangrene, Any lower limb malignancy.');

      var lowerExtremityCheckboxes = GetLowerExtremityCheckBoxes();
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
        if($('#<%= ddlRequiresSupplementalProgram.ClientID %> option:selected').text() == 'Yes'){
          $('#<%= tblSupplementalLowerExtremityPrograms.ClientID %>').show();
          $('#<%= tblSupplementalProgramDetails.ClientID %>').show();
        }
      }

      $('#<%= lblContraindications.ClientID %>').text('Contraindications: Infections/Inflammation, Deep Vein Thrombosis (DVT), Increased Lymphatic Return is undesirable, Acute Cancer,' +
                                                      ' Thrombophlebitis, Episodes of Pulmonary Embolism, Congestive Heart Failure (CHF), Pulmonary Edema.');
      UnbindToggleCheckBoxes(GetLowerExtremityCheckBoxes());      
    }

    ClearInvalidFields();
  }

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
  
  function ToggleHCPCS($rb) {
    var $trHCPCS = $('#<%= trHCPCS.ClientID %>');
    $('input[type=radio]', $trHCPCS).each(function () {
      if ($rb.attr('id') != $(this).attr('id')) {
        $(this).removeAttr('checked');
      }
    });
  }

  function ToggleProgramFrequency($rb) {
    var $tblProgramDetails = $('#<%= tblProgramDetails.ClientID %>');
    if (!$rb.attr('id').endsWith('TreatmentsPerWeek')) {
      $('#<%= tbxWeeks.ClientID %>').attr('disabled', 'disabled');
      $('#<%= tbxTreatments.ClientID %>').attr('disabled', 'disabled');
      $('#<%= tbxWeeks.ClientID %>').val('');
      $('#<%= tbxTreatments.ClientID %>').val('');
    }
    else {
      $('#<%= tbxWeeks.ClientID %>').removeAttr('disabled');
      $('#<%= tbxTreatments.ClientID %>').removeAttr('disabled');
    }
    $('input[type=radio]', $tblProgramDetails).each(function () {
      if ($rb.attr('id') != $(this).attr('id')) {
        $(this).removeAttr('checked');
      }
    });
  }

  function ToggleLowerExtremityPrograms($chk) {
    var $tblLowerExtremityPrograms = $('#<%= tblLowerExtremityPrograms.ClientID %>');
    $('input[type=checkbox]', $tblLowerExtremityPrograms).each(function () {
      if ($chk.attr('id') != $(this).attr('id')) {
        $(this).removeAttr('checked');
      }
    });
  }

  function ToggleDuration($tr, $rb, showOtherTbx, $otherTextBox) {
    $('input[type=radio]', $tr).each(function () {
      if ($rb.attr('id') != $(this).attr('id')) {
        $(this).removeAttr('checked');
      }
    });

    if (showOtherTbx)
      $otherTextBox.show();
    else
      $otherTextBox.hide();
  }

  function ToggleProgramList($chk) {
    if ($('#<%= rblHCPCS_E0652.ClientID %>').is(':checked')) {
      
      if (!$('#<%= chkLowerLeft.ClientID %>').is(':checked') && !$('#<%= chkLowerRight.ClientID %>').is(':checked')) {
        $('#<%= tblLowerExtremityPrograms.ClientID %>').hide();
        $('#<%= tblE0652LowerExtremityMeasurements.ClientID %>').hide();
        $('#<%= tblProgramDetails.ClientID %>').hide();
        $('#<%= divRequiresSupplementalProgram.ClientID %>').hide();
        $('#<%= ddlRequiresSupplementalProgram.ClientID %>').val('');
      }
      else if ($chk.is(':checked')) {
        $('#<%= tblLowerExtremityPrograms.ClientID %>').show();
        $('#<%= tblE0652LowerExtremityMeasurements.ClientID %>').show();
        $('#<%= tblProgramDetails.ClientID %>').show();
        $('#<%= divRequiresSupplementalProgram.ClientID %>').show();
      }

      ToggleSupplementalProgram($('#<%= ddlRequiresSupplementalProgram.ClientID %>'));
    }
  }

  function ToggleSupplementalProgram($ddl) {
    if ($ddl) {
      if ($ddl.find('option:selected').val() == 'Yes') {
        if ($('#<%= chkLowerLeft.ClientID %>').is(':checked') || $('#<%= chkLowerRight.ClientID %>').is(':checked')) {
          $('#<%= tblSupplementalProgramDetails.ClientID %>').show();
          $('#<%= tblSupplementalLowerExtremityPrograms.ClientID %>').show();
        }
      }
      else {
        $('#<%= tblSupplementalLowerExtremityPrograms.ClientID %>').hide();
        $('#<%= tblSupplementalProgramDetails.ClientID %>').hide();
      }
    }
  }

  function CheckShoeSize(source, arguments) {
    var shoeSize = $('#<%= tbxShoeSize.ClientID %>').val();

    if (shoeSize >= 4 && shoeSize <= 18 && (shoeSize * 2) % 1 == 0) {
      arguments.IsValid = true;
    }
    else {
      arguments.IsValid = false;
    }
  }

  function ToggleCalfWarning($tbx, $tbxWarning) {
    var unit = '<% Response.Write(MeasurementUnit); %>';
    if (!$.isNumeric($tbx.val())) {
      $tbxWarning.hide();
    }
    else {
      if (unit == '(mm)' && ($tbx.val() < 220 || $tbx.val() > 600)) {
        $tbxWarning.show();
      }
      else if (unit == '(mm)' && ($tbx.val() >= 220 && $tbx.val() <= 600)) {
        $tbxWarning.hide();
      }
      else if (unit == '(cm)' && ($tbx.val() < 22 || $tbx.val() > 60)) {
        $tbxWarning.show();
      }
      else if (unit == '(cm)' && ($tbx.val() >= 22 && $tbx.val() <= 60)) {
       $tbxWarning.hide();
      }
    }
  }

  function ToggleFloorToKneeWarning() {
    var unit = '<% Response.Write(MeasurementUnit); %>';
    if (!$.isNumeric($('#<%= tbxFloorToKneeMeasurement.ClientID %>').val())) {
      $('#<%= lblFloorToKneeWarningText.ClientID %>').hide();
    }
    else {
      if (unit == '(mm)' && $('#<%= tbxFloorToKneeMeasurement.ClientID %>').val() < 350) {
        $('#<%= lblFloorToKneeWarningText.ClientID %>').show();
      }
      else if (unit == '(mm)' && $('#<%= tbxFloorToKneeMeasurement.ClientID %>').val() >= 350) {
        $('#<%= lblFloorToKneeWarningText.ClientID %>').hide();
      }
      else if (unit == '(cm)' && ($('#<%= tbxFloorToKneeMeasurement.ClientID %>').val() < 35)) {
        $('#<%= lblFloorToKneeWarningText.ClientID %>').show();
      }
      else if (unit == '(cm)' && ($('#<%= tbxFloorToKneeMeasurement.ClientID %>').val() >= 35)) {
        $('#<%= lblFloorToKneeWarningText.ClientID %>').hide();
      }
    }
  }

  function ToggleFrequencyRBs() {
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
  }

  function ToggleSupplementalProgramFrequency($rb) {
    var $tblSupplementalProgramDetails = $('#<%= tblSupplementalProgramDetails.ClientID %>');
    if (!$rb.attr('id').endsWith('XPerWeek')) {
      $('#<%= tbxXPerWeek.ClientID %>').attr('disabled', 'disabled');
      $('#<%= tbxXPerWeek.ClientID %>').val('');
    }
    else {
      $('#<%= tbxXPerWeek.ClientID %>').removeAttr('disabled');
    }
    $('input[type=radio]', $tblSupplementalProgramDetails).each(function () {
      if ($rb.attr('id') != $(this).attr('id')) {
        $(this).removeAttr('checked');
      }
    });
  }

  function UncheckLowerExtremityCheckboxes() {
    UncheckCheckbox(document.getElementById('<%= chkLowerLeft.ClientID %>'));
    UncheckCheckbox(document.getElementById('<%= chkLowerRight.ClientID %>'));
  }

  function GetLowerExtremityCheckBoxes() {
    var $chkLeft = $('#<%= chkLowerLeft.ClientID %>');
    var $chkRight = $('#<%= chkLowerRight.ClientID %>');
    var chkArray = [];
    
    chkArray.push($chkLeft);
    chkArray.push($chkRight);

    return chkArray;
  }

  function checkExtremitiesRequiredField() {
    return $('#<%=chkLowerLeft.ClientID %>').is(':checked') || $('#<%=chkLowerRight.ClientID %>').is(':checked');
  }
    function CheckACTitouchIntermittentCompressionRequiredFields() {
        if ($('#<%= rblHCPCS_E0651.ClientID %>').prop('checked')) {
            if (!$('#<%= rblIntermittentDuration2hours1day.ClientID %>').prop('checked') && !$('#<%= rblIntermittentDuration1hour2days.ClientID %>').prop('checked') && !$('#<%= rblIntermittentDurationOther.ClientID %>').prop('checked'))
                return true;
            else
                return false;
        }
        else{
            return false;
        }
    }

    function CheckACTitouchSustainedCompressionRequiredFields() {
        if ($('#<%= rblHCPCS_E0651.ClientID %>').prop('checked')) {
            if (!$('#<%= rblSustainedDuration10.ClientID %>').prop('checked') && !$('#<%= rblSustainedDurationOther.ClientID %>').prop('checked'))
                return true;
            else
                return false;
        }
        else {
            return false;
        }
    }

  function ClearInvalidFields() {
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
  }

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