<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CompressionTactileOrderingSectionViewer" Codebehind="CompressionTactileOrderingSectionViewer.ascx.cs" %>

<table style="width: 100%;">
  <tr>
    <td class="TwoCells" style="border-bottom: 1px solid black;" colspan="3">
      <asp:Label ID="lblProductOrderingText" runat="server" class="SectionHeading" />
    </td>
  </tr>
  <tr id="trHCPCS" runat="server">
    <td colspan="2">
      <asp:Label ID="lblHCPCSText" runat="server" />
      <div style="padding-left:25px;">
        <asp:Label ID="lblHCPCS" runat="server" />
      </div>
    </td>
  </tr>
  <tr>
    <td>
      <asp:Label runat="server" ID="lblPatientHasContraindicationsWarningText"></asp:Label>
    </td>
  </tr>
  <tr>
    <td>
        <asp:Label runat="server" ID="lblPatientHasContraindicationsText" Text="Does patient have any of the above contraindications?" />&nbsp;&nbsp;
        <asp:Label runat="server" ID="lblPatientHasContraindications" />
    </td>
  </tr>
  <tr id="trPhysicianWishesToProceed" runat="server">
    <td>
        <asp:Label runat="server" ID="lblPhysicianWishesToProceedText" />&nbsp;&nbsp;
        <asp:Image ID="imgPhysicianWishesToProceed" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
    </td>
  </tr>
</table>
  <table class="DefaultWidth" id="tblBasicPump" runat="server">
    <tr>
      <td>
        <asp:Label runat="server" ID="lblTriedBasicPumpText" Text="Has patient tried a basic pump?" />&nbsp;&nbsp;
        <asp:Label runat="server" ID="lblTriedBasicPump" />
      </td>
    </tr>
  </table>
  <table class="DefaultWidth" id="tblPumpNotAppropriate" runat="server">
    <tr>
      <td colspan="2" style="text-align:left;"><asp:Label runat="server" ID="lblPumpNotAppropriate" Text="A basic pump was/is not appropriate for this patient because? (select all that apply)" /></td>
    </tr>
    <tr>
      <td style="padding-left:25px;"><asp:Image CssClass="imgCheck" ID="imgUnableToTolerate" runat="server" ImageUrl="~/images/checkbox_unchecked.gif" /> Unable to tolerate</td>
      <td><asp:Image CssClass="imgCheck" ID="imgGenitalEdema" runat="server" ImageUrl="~/images/checkbox_unchecked.gif" /> Genital edema</td>
    </tr>
    <tr>
      <td style="padding-left:25px;"><asp:Image CssClass="imgCheck" ID="imgExacerbatedSymptoms" runat="server" ImageUrl="~/images/checkbox_unchecked.gif" /> Exacerbated symptoms</td>
      <td><asp:Image CssClass="imgCheck" ID="imgCompromisedSkinIntegrity" runat="server" ImageUrl="~/images/checkbox_unchecked.gif" /> Compromised Skin Integrity</td>
    </tr>
    <tr>
      <td style="padding-left:25px;"><asp:Image CssClass="imgCheck" ID="imgDevelopedFibroticCuff" runat="server" ImageUrl="~/images/checkbox_unchecked.gif" /> Developed fibrotic cuff</td>
      <td><asp:Image CssClass="imgCheck" ID="imgTruncalEdema" runat="server" ImageUrl="~/images/checkbox_unchecked.gif" /> Truncal edema</td>
    </tr>
    <tr>
      <td style="padding-left:25px;"><asp:Image CssClass="imgCheck" ID="imgUnableToAccomodateSize" runat="server" ImageUrl="~/images/checkbox_unchecked.gif" /> Unable to accomodate size</td>
      <td><asp:Image CssClass="imgCheck" ID="imgNoClinicalImprovement" runat="server" ImageUrl="~/images/checkbox_unchecked.gif" /> No clinical improvement</td>
    </tr>
  </table>
  <br />
  <table class="DefaultWidth" id="tblE0651OrderDetails" runat="server">
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table width="100%;" id="tblOrderDetails">
          <tr>
            <td colspan="2" style="padding-left:10px;"><asp:Label runat="server" Text="Intermittent Compression Mode:" style="font-weight:bold;" /></td>
          </tr>
          <tr runat="server" id="trIntermittentTreatmentPressure">
            <td style="padding-left:25px; width:165px;"><asp:Label runat="server" ID="lblIntermittentTreatmentPressureText" Text="Treatment Pressure:" /></td>
            <td>
              <asp:Label runat="server" ID="lblIntermittentTreatmentPressure" Text="50mmHg foot, ankle; 45mmHg mid-calf; 40mmHg upper calf" />
            </td>
          </tr>
          <tr runat="server" id="trIntermittentDuration">
            <td style="padding-left:25px;"><asp:Label runat="server" ID="lblIntermittentDurationText" Text="Duration:" /></td>
            <td>
              <asp:Label runat="server" ID="lblIntermittentDuration" />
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
            <td style="padding-left:25px; width:165px;"><asp:Label runat="server" ID="lblSustainedTreatmentPressureText" Text="Treatment Pressure:" /></td>
            <td>
              <asp:Label runat="server" ID="lblSustainedTreatmentPressure" Text="40mmHg foot, ankle; 30mmHg mid-calf; 20mmHg upper calf" />
            </td>
          </tr>
          <tr runat="server" id="trSustainedDuration">
            <td style="padding-left:25px;"><asp:Label runat="server" ID="lblSustainedDurationText" Text="Duration:" /></td>
            <td>
              <asp:Label runat="server" ID="lblSustainedDuration" />
            </td>
          </tr>
          <tr runat="server" id="trLifetimePurchase">
            <td style="padding-left:25px; vertical-align:top;"><asp:Label runat="server" ID="lblLifetimePurchaseText" Text="Lifetime Purchase?" /></td>
            <td><asp:Label runat="server" ID="lblLifetimePurchase" /></td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
  <table id="tblPatientRequiresTreatmentFor" runat="server" style="width:100%">
    <tr>
      <td colspan="3" runat="server" id="trPatientRequiresTreatmentFor">
        <asp:Label ID="lblPatientRequiresTreatmentForText" runat="server" CssClass="ProductOrderSubHeading" Text="Patient Requires Treatment For:" />
      </td>
    </tr>
    <tr runat="server" id="trExtremities">
      <td style="vertical-align:top; width:125px;">
        <div style="padding-left:10px;">
          <asp:Label runat="server" style="font-weight:bold;" ID="lblLowerExtremityText" Text="Lower Extremity" />
          <div id="divLeft" runat="server">
            <asp:Image CssClass="imgCheck" runat="server" ID="imgLowerLeft" ImageUrl="~/images/checkbox_unchecked.gif" /> Left
            <br />
            <asp:Image CssClass="imgCheck" runat="server" ID="imgLowerRight" ImageUrl="~/images/checkbox_unchecked.gif" /> Right
          </div>
        </div>
      </td>
    </tr>
    <tr style="height:10px;"></tr>
  </table> 
  <div id="divE0652Programs" runat="server">
    <table id="tblLowerExtremityPrograms" class="DefaultWidth" style="padding-left:10px;" cellpadding="0" cellspacing="0" runat="server">  
      <tr id="trLowerExtremityPrograms" runat="server">
        <td colspan="2">
          <asp:Label ID="lblLowerExtremityProgramText" runat="server" CssClass="ProductOrderSubHeading" Text="Lower Extremity Program:" />
          <div style="padding-left:25px;">
            <asp:Label ID="lblLowerExtremityProgram" runat="server" />
          </div>
        </td>
      </tr>
    </table>
    <table runat="server" class="DefaultWidth" id="tblProgramDetails" style="padding-left:10px;">
      <tr>
        <td style="vertical-align:top" class="TwoCells">
          <table width="100%;">
            <tr runat="server" id="trProgramFrequency">
              <td style="width:115px;"><asp:Label runat="server" ID="lblProgramFrequencyText" Text="Select Frequency:" /></td>
              <td>
                <asp:Label runat="server" ID="lblProgramFrequency" />
              </td>
            </tr>
            <tr runat="server" id="trDistalPressure">
              <td><asp:Label runat="server" ID="lblDistalPressureText" Text="Distal Pressure:" /></td>
              <td>
                <asp:Label runat="server" ID="lblDistalPressure" />
              </td>
            </tr>
          </table>
        </td>
        <td class="vd">&nbsp;</td>
        <td style="vertical-align:top" class="TwoCells">
          <table width="100%;">
            <tr runat="server" id="trProgramLifetimePurchase">
              <td style="vertical-align:top;"><asp:Label runat="server" ID="lblProgramLifetimePurchaseText" Text="Lifetime Purchase?" /></td>
              <td><asp:Label runat="server" ID="lblProgramLifetimePurchase" /></td>
            </tr>
          </table>
        </td>
      </tr>
      <tr style="height:10px;"></tr>
    </table>
    <div id="divRequiresSupplementalProgram" runat="server" style="text-align:left;">
      <asp:Label style="padding-left:10px;" runat="server" ID="lblRequiresSupplementalProgramText" Text="Does patient require supplemental program?" />&nbsp;&nbsp;
      <asp:Label ID="lblRequiresSupplementalProgram" runat="server" />
    </div>
    <br />
    <table id="tblSupplementalLowerExtremityPrograms" class="DefaultWidth" style="padding-left:10px;" cellpadding="0" cellspacing="0" runat="server"> 
      <tr id="trSupplementalLowerExtremityPrograms" runat="server">
        <td colspan="2">
          <asp:Label ID="lblSupplementalLowerExtremityProgramText" runat="server" CssClass="ProductOrderSubHeading" Text="Supplemental Lower Extremity Program(s):" />
          <div style="padding-left:25px;">
            <asp:Label ID="lblSupplementalLowerExtremityProgram" runat="server" />
          </div>
        </td>
      </tr>
    </table>
    <table runat="server" class="DefaultWidth" id="tblSupplementalProgramDetails" style="padding-left:10px;">
      <tr runat="server" id="trSupplementalProgramFrequency"> 
        <td style="width:165px;"><asp:Label runat="server" ID="lblSupplementalProgramFrequencyText" Text="Frequency:" /></td>
        <td>
          <asp:Label runat="server" ID="lblSupplementalProgramFrequency" />
        </td>
      </tr>
    </table>
    <br />
  </div>
  <table runat="server" class="DefaultWidth" id="tblE0651LowerExtremityMeasurements" style="padding-left:10px;">
    <tr>
      <td><asp:Label runat="server" ID="lblE0651LowerExtremityMeasurementsText" Text="Lower Extremity Measurements:" style="font-weight:bold" /></td>
    </tr>
    <tr>
      <td valign="top" class="TwoCells" id="tdE0651LowerExtremityMeasurementsLeft" runat="server">
        <table style="width:100%;">
          <tr runat="server" id="trShoeSize">
            <td><asp:Label ID="lblShoeSizeText" runat="server" Text="Shoe Size:" /></td>
            <td><asp:Label ID="lblShoeSize" runat="server" /></td>
          </tr>
          <tr runat="server" id="trFloorToKneeMeasurement">
            <td>
              <asp:Label runat="server" ID="lblFloorToKneeMeasurementText" Text="Floor to Popliteal Tendon:" /><br />
            </td>
            <td><asp:Label ID="lblFloorToKneeMeasurement" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
          </tr>
        </table>
      </td>
      <td class="vd" style="width:10px;">
        &nbsp;
      </td>
      <td valign="top" class="TwoCells">
        <table style="width:100%;">
            <tr runat="server" id="trLeftCalfMeasurement">
            <td><asp:Label ID="lblLeftCalfMeasurementText" runat="server" Text="Left Calf Widest Circumference: (if applicable)" /></td>
            <td><asp:Label ID="lblLeftCalfMeasurement" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
          </tr>
          <tr runat="server" id="trRightCalfMeasurement">
            <td><asp:Label ID="lblRightCalfMeasurementText" runat="server" Text="Right Calf Widest Circumference: (if applicable)" /></td>
            <td><asp:Label ID="lblRightCalfMeasurement" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
  <div id="divE0652Measurements" runat="server">
    <table runat="server" class="DefaultWidth" id="tblE0652LowerExtremityMeasurements" style="padding-left:10px;">
      <tr>
        <td><asp:Label runat="server" ID="lblE0652LowerExtremityMeasurementsText" Text="Lower Extremity Measurements:" style="font-weight:bold" /></td>
      </tr>
      <tr>
        <td valign="top" class="TwoCells" id="tdE0652LowerExtremityMeasurementsLeft" runat="server">
          <table style="width:100%;">
            <tr runat="server" id="trE0652LegInseamMeasurement">
              <td><asp:Label ID="lblE0652LegInseamMeasurementText" runat="server" Text="Leg Inseam:" /></td>
              <td><asp:Label ID="lblE0652LegInseamMeasurement" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr runat="server" id="trE0652LeftThighMeasurement">
              <td><asp:Label ID="lblE0652LeftThighMeasurementText" runat="server" Text="Left Thigh: (if applicable)" /></td>
              <td><asp:Label ID="lblE0652LeftThighMeasurement" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr runat="server" id="trE0652LeftCalfMeasurement">
              <td><asp:Label ID="lblE0652LeftCalfMeasurementText" runat="server" Text="Left Calf: (if applicable)" /></td>
              <td><asp:Label ID="lblE0652LeftCalfMeasurement" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
          </table>
        </td>
        <td class="vd" style="width:10px;">
          &nbsp;
        </td>
        <td valign="top" class="TwoCells" runat="server">
          <table style="width:100%;">
            <tr runat="server" id="trE0652HipsMeasurement">
              <td><asp:Label ID="lblE0652HipsMeasurementText" runat="server" Text="Hips:" /></td>
              <td><asp:Label ID="lblE0652HipsMeasurement" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr runat="server" id="trE0652RightThighMeasurement">
              <td><asp:Label ID="lblE0652RightThighMeasurementText" runat="server" Text="Right Thigh: (if applicable)" /></td>
              <td><asp:Label ID="lblE0652RightThighMeasurement" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
            <tr runat="server" id="trE0652RightCalfMeasurement">
              <td><asp:Label ID="lblE0652RightCalfMeasurementText" runat="server" Text="Right Calf: (if applicable)" /></td>
              <td><asp:Label ID="lblE0652RightCalfMeasurement" runat="server" /> <% Response.Write(MeasurementUnit); %></td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </div>