<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_VitalSigns" Codebehind="VitalSigns.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgVitals" runat="server" Title="Vital Signs">
  <table runat="server" width="100%" id="tblVitals" class="vtAllTD">
    <tr>
      <td  valign="top" width="49%">
        <table style="width: 100%;">
          <tr runat="server" id="trHeight">
            <td><span>Height/Length (in):</span> </td>
            <td>
              <asp:Label ID="lblHeight" runat="server"></asp:Label>
            </td>
          </tr>
          <tr runat="server" id="trHeightMetric">
            <td><span>Height/Length (cm):</span> </td>
            <td>
              <asp:Label ID="lblMetricHeightConverted" runat="server"></asp:Label>
            </td>
          </tr>
          <tr runat="server" id="trWeight">
            <td><span>Weight (lbs):</span> </td>
            <td>
              <asp:Label ID="lblWeight" runat="server"></asp:Label>
            </td>
          </tr>
          <tr runat="server" id="trWeightMetric">
            <td><span>Weight (kgs):</span> </td>
            <td>
              <asp:Label ID="lblMetricWeightConverted" runat="server"></asp:Label>
            </td>
          </tr>
          <tr runat="server" id="trTemperature">
            <td><span>Temperature (°F):</span> </td>
            <td>
              <asp:Label ID="lblTemp" runat="server" />
            </td>
          </tr>
          <tr runat="server" id="trTemperatureMetric">
            <td><span>Temperature (°C):</span> </td>
            <td>
              <asp:Label ID="lblMetricTempConverted" runat="server" />
            </td>
          </tr>
          <tr runat="server" id="trRespiratoryRate">
            <td><span style="white-space:nowrap;">Respiratory Rate (breaths/min):</span> </td>
            <td>
              <asp:Label ID="lblRespiratoryRate" runat="server" />
            </td>
          </tr>
          <tr runat="server" id="trCapillaryBloodGlucose">
            <td><span style="white-space:nowrap;">Capillary Blood Glucose (mg/dl):</span> </td>
            <td>
              <asp:Label ID="lblBloodGlucose" runat="server" />
            </td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td valign="top" width="49%">
        <table style="width: 100%;">
          <tr runat="server" id="trPulse">
            <td><span style="white-space:nowrap;">Pulse (bpm):</span></td>
            <td>
              <asp:Label ID="lblPulse" runat="server" />
            </td>
          </tr>
          <tr>
            <td runat="server" id="trBloodPressure"><span style="white-space:nowrap;">Blood Pressure (mmHg):</span></td>
            <td>
              <asp:Label ID="lblBloodPressure" runat="server" />
            </td>
          </tr>
          <tr id="trUnableToObtainBP" runat="server">
              <td>
                  <span>Unable to obtain blood pressure:</span>
              </td>
              <td>
                  <asp:Label ID="lblUnableToObtainBP" runat="server"></asp:Label>
              </td>
          </tr>
          <tr runat="server" id="trBMI">
            <td><span>Body Mass Index (BMI):</span> </td>
            <td>
              <asp:Label ID="lblBMI" runat="server"></asp:Label>
            </td>
          </tr>
          <tr runat="server" id="trPulseOximetry">
            <td><span style="white-space:nowrap;">Pulse Oximetry (%):</span> </td>
            <td>
              <asp:Label ID="lblPulseOximetry" runat="server" />
            </td>
          </tr>
          <tr runat="server" id="trInhaledOxygenConcentrationLMin" visible="false">
            <td><span style="white-space:nowrap;">Inhaled Oxygen Concentration (L/min):</span></td>
            <td>
              <asp:Label ID="lblInhaledOxygenConcentrationLMin" runat="server" />
            </td>
          </tr>
          <tr runat="server" id="trInhaledOxygenConcentrationFiO2" visible="false">
            <td><span style="white-space:nowrap;">Inhaled Oxygen Concentration (FiO₂):</span></td>
            <td>
              <asp:Label ID="lblInhaledOxygenConcentrationFiO2" runat="server" />
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>