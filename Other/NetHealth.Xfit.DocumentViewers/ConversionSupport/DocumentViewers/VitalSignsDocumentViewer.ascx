<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_VitalSignsDocumentViewer" Codebehind="VitalSignsDocumentViewer.ascx.cs" %>

<div>
    <table style="width: 100%; margin-top: 10px;">
        <tr>
            <td class="TwoCells">
                <table width="100%" class="details">
                    <tr id="trTimeTaken" runat="server">
                        <td>Time Taken:
                        </td>
                        <td>
                            <asp:Label ID="lblTimeTaken" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr id="trStatusWhenVitalsTaken" runat="server" visible="false">
                        <td>Status when Vitals Taken:
                        </td>
                        <td>
                            <asp:Label ID="lblStatusWhenVitalsTaken" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trPositionWhenVitalsTaken" runat="server" visible="false">
                        <td>Position when Vitals Taken:
                        </td>
                        <td>
                            <asp:Label ID="lblPositionWhenVitalsTaken" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trHeight" runat="server">
                        <td>Height/Length (in):
                        </td>
                        <td>
                            <asp:Label ID="lblHeight" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr id="trHeightMetric" runat="server">
                        <td>Height/Length (cm):
                        </td>
                        <td>
                            <asp:Label ID="lblMetricHeightConverted" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr id="trWeight" runat="server">
                        <td>Weight (lbs):
                        </td>
                        <td>
                            <asp:Label ID="lblWeight" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr id="trWeightMetric" runat="server">
                        <td>Weight (kgs):
                        </td>
                        <td>
                            <asp:Label ID="lblMetricWeightConverted" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr id="trBMI" runat="server">
                        <td>Body Mass Index (BMI):
                        </td>
                        <td>
                            <asp:Label ID="lblBMI" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trWeightForHeightAgePercentile" runat="server">
                        <td>Pediatric Weight-for-Length Percentile (%):
                        </td>
                        <td>
                            <asp:Label ID="lblWeightForHeightAgePercentile" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trBMIPercentile" runat="server">
                        <td>Pediatric BMI Percentile (%):
                        </td>
                        <td>
                            <asp:Label ID="lblBMIPercentile" runat="server"></asp:Label>
                        </td>
                    </tr>
                     <tr id="trHeadCircumference" runat="server">
                        <td>Pediatric Head Circumference (cm):
                        </td>
                        <td>
                            <asp:Label ID="lblHeadCircumference" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trHeadCircumferencePercentile" runat="server">
                        <td>Pediatric Head Circumference Percentile (%):
                        </td>
                        <td>
                            <asp:Label ID="lblHeadCircumferencePercentile" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trUnableToObtain" runat="server">
                        <td>Unable to obtain height and weight:
                        </td>
                        <td>
                            <asp:Label ID="lblUnableToObtain" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trTemperature" runat="server">
                        <td>Temperature (&#176;F):
                        </td>
                        <td>
                            <asp:Label ID="lblTemperature" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr id="trTemperatureMetric" runat="server">
                        <td>Temperature (&#176;C):
                        </td>
                        <td>
                            <asp:Label ID="lblMetricTempConverted" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
            <td class="vd">&nbsp;</td>
            <td class="TwoCells">
                <table width="100%" class="details">
                    <tr id="trPulse" runat="server">
                        <td>Pulse (bpm):
                        </td>
                        <td>
                            <asp:Label ID="lblPulse" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr id="trRespiratoryRate" runat="server">
                        <td>Respiratory Rate (breaths/min):
                        </td>
                        <td>
                            <asp:Label ID="lblRespiratoryRate" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr id="trBloodPressure" runat="server">
                        <td>Blood Pressure (mmHg):
                        </td>
                        <td>
                            <asp:Label ID="lblBloodPressure" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr id="trUnableToObtainBP" runat="server">
                        <td>Unable to obtain blood pressure:
                        </td>
                        <td>
                            <asp:Label ID="lblUnableToObtainBP" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trCapillaryBloodGlucose" runat="server">
                        <td>Capillary Blood Glucose (mg/dl):
                        </td>
                        <td>
                            <asp:Label ID="lblCapillaryBloodGlucose" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr id="trReferenceRange" runat="server" visible="false">
                        <td>Reference Range:
                        </td>
                        <td>
                            <asp:Label ID="lblReferenceRange" runat="server" />
                        </td>
                    </tr>
                    <tr id="trPulseOximetry" runat="server">
                        <td>Pulse Oximetry (%):
                        </td>
                        <td>
                            <asp:Label ID="lblPulseOximetry" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trEncounterNotForTestOrProcedure" runat="server">
                        <td>Patient's encounter today is not for the sole purpose of having a diagnostic test or surgical procedure:
                        </td>
                        <td>
                            <asp:Label ID="lblEncounterNotForTestOrProcedure" runat="server" />
                        </td>
                    </tr>
                    <tr id="trHomeCare" runat="server" visible="false" >
                        <td>Home Care:
                        </td>
                        <td>
                            <asp:Label ID="lblHomeCare" runat="server" />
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
    <asp:Repeater ID="rptAdditionalVitals" runat="server" OnItemDataBound="rptAdditionalVitals_OnItemDataBound" Visible="false">
        <HeaderTemplate></HeaderTemplate>
        <FooterTemplate></FooterTemplate>
        <ItemTemplate>
            <table style="width: 100%; margin-top: 10px;">
                <tr>
                    <td class="TwoCells">
                        <table width="100%" class="details">
                            <tr id="trTimeTaken" runat="server">
                                <td>Time Taken:
                                </td>
                                <td>
                                    <asp:Label ID="lblTimeTaken" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trStatusWhenVitalsTaken" runat="server">
                                <td>Status when Vitals Taken:
                                </td>
                                <td>
                                    <asp:Label ID="lblStatusWhenVitalsTaken" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr id="trPositionWhenVitalsTaken" runat="server">
                                <td>Position when Vitals Taken:
                                </td>
                                <td>
                                    <asp:Label ID="lblPositionWhenVitalsTaken" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr id="trTemperature" runat="server">
                                <td>Temperature (&#176;F):
                                </td>
                                <td>
                                    <asp:Label ID="lblTemperature" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trTemperatureMetric" runat="server">
                                <td>Temperature (&#176;C):
                                </td>
                                <td>
                                    <asp:Label ID="lblMetricTempConverted" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td class="vd">&nbsp;</td>
                    <td class="TwoCells">
                        <table width="100%" class="details">
                            <tr id="trPulse" runat="server">
                                <td>Pulse (bpm):
                                </td>
                                <td>
                                    <asp:Label ID="lblPulse" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trRespiratoryRate" runat="server">
                                <td>Respiratory Rate (breaths/min):
                                </td>
                                <td>
                                    <asp:Label ID="lblRespiratoryRate" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trBloodPressure" runat="server">
                                <td>Blood Pressure (mmHg):
                                </td>
                                <td>
                                    <asp:Label ID="lblBloodPressure" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trUnableToObtainBP" runat="server">
                                <td>Unable to obtain blood pressure:
                                </td>
                                <td>
                                    <asp:Label ID="lblUnableToObtainBP" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr id="trCapillaryBloodGlucose" runat="server">
                                <td>Capillary Blood Glucose (mg/dl):
                                </td>
                                <td>
                                    <asp:Label ID="lblCapillaryBloodGlucose" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trReferenceRange" runat="server" visible="false">
                                <td>Reference Range:
                                </td>
                                <td>
                                    <asp:Label ID="lblReferenceRange" runat="server" />
                                </td>
                            </tr>
                            <tr id="trPulseOximetry" runat="server">
                                <td>Pulse Oximetry (%):
                                </td>
                                <td>
                                    <asp:Label ID="lblPulseOximetry" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </ItemTemplate>
    </asp:Repeater>
</div>
