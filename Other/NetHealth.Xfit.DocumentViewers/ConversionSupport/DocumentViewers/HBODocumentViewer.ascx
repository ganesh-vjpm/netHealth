<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_HBODocumentViewer" Codebehind="HBODocumentViewer.ascx.cs" %>
<%@ Register Src="~/UserControls/MedicationsViewer.ascx" TagName="Medications" TagPrefix="WoundExpert" %>
    <WoundExpert:ContentGroup ID="cgTreatmentCourseDetails" runat="server" Title="HBO Treatment Course Details">
        <div id="divTreatmentCourseDetails" runat="server">
            <table width="100%">
                <tr>
                    <td class="TwoCells">
                        <table id="tblTreatmentCourseLeft" runat="server" style="width: 100%;">
                            <tr id="trTreatmentCourseNumber" runat="server">
                                <td style="width: 160px;">
                                    Treatment Course Number:
                                </td>
                                <td>
                                    <asp:Label ID="lblTreatmentCourseNumber" runat="server" />
                                </td>
                            </tr>
                            <tr id="trHBOTreatmentTitle" runat="server">
                                <td>
                                    Treatment Name/Title:
                                </td>
                                <td>
                                    <asp:Label ID="lblHBOTreatmentTitle" runat="server" />
                                </td>
                            </tr>
                            <tr id="trHBOTreatmentsOrdered" runat="server">
                                <td>
                                    Total Treatments Ordered:
                                </td>
                                <td>
                                    <asp:Label ID="lblHBOTreatmentsOrdered" runat="server" />
                                </td>
                            </tr>
                            <tr id="trDiagnosis" runat="server">
                                <td>
                                    <asp:Label ID="lblDiagnosisTitle" runat="server" text = "Diagnosis:"/>
                                </td>
                                <td>
                                    <asp:Label ID="lblDiagnosis" runat="server" />
                                </td>
                            </tr>
                            <tr id="trCode" runat="server">
                                <td>
                                    Code:
                                </td>
                                <td>
                                    <asp:Label ID="lblCode" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td class="vd">
                        &nbsp;
                    </td>
                    <td class="TwoCells">
                        <table id="tblTreatmentCourseRight" runat="server" style="width: 100%;">
                            <tr id="trOrderingPhysician" runat="server">
                                <td>
                                    Ordering Physician:
                                </td>
                                <td>
                                    <asp:Label ID="lblOrderingPhysician" runat="server" />
                                </td>
                            </tr>
                            <tr id="trHBOTreatmentStartDate" runat="server">
                                <td>
                                    HBO Treatment Start Date:
                                </td>
                                <td>
                                    <asp:Label ID="lblHBOTreatmentStartDate" runat="server" />
                                </td>
                            </tr>
                            <tr id="trHBOTreatmentEndDate" runat="server">
                                <td>
                                    HBO Treatment End Date:
                                </td>
                                <td>
                                    <asp:Label ID="lblHBOTreatmentEndDate" runat="server" />
                                </td>
                            </tr>
                            <tr id="trDischargeOutCome" runat="server">
                                <td>
                                    HBO Discharge Outcome:
                                </td>
                                <td>
                                    <asp:Label ID="lblDischargeOutcome" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="cgHBOInfo" runat="server" Title="HBO Treatment Details">
        <table width="100%">
            <tr>
                <td class="TwoCells">
                    <table id="tblHBOInfoLeft" runat="server" style="width: 100%;">
                        <tr id="trTreatmentNumber" runat="Server">
                            <td>
                                Treatment Number:
                            </td>
                            <td>
                                <asp:Label ID="lblTreatmentNumber" runat="server" />
                            </td>
                        </tr>
                        <tr id="trTreatmentLength" runat="server">
                            <td>
                                Treatment Length:
                            </td>
                            <td>
                                <asp:Label ID="lblTreatmentLength" runat="server" />
                                (minutes)
                            </td>
                        </tr>
                        <tr id="trChamberType" runat="server">
                            <td>
                                Chamber Type:
                            </td>
                            <td>
                                <asp:Label ID="lblChamberType" runat="server" />
                            </td>
                        </tr>
                    </table>
                </td>
                <td class="vd">
                    &nbsp;
                </td>
                <td class="TwoCells" valign="top">
                    <table id="tblHBOInfoRight" runat="server" style="width: 100%;">
                        <tr id="trInPatientVisit" runat="server">
                            <td>
                                In-Patient Visit:
                            </td>
                            <td>
                                <asp:Label ID="lblInPatientVisit" runat="server" />
                            </td>
                        </tr>
                        <tr id="trChamberSerial" runat="server">
                            <td>
                                Chamber #:
                            </td>
                            <td>
                                <asp:Label ID="lblChamberSerial" runat="server" />
                            </td>
                        </tr>
                        <tr id="trHBODiveLog" runat="server">
                            <td>
                                HBO Dive Log #:
                            </td>
                            <td>
                                <asp:Label ID="lblHBODiveLog" runat="server" />
                            </td>
                        </tr>
                        <tr id="trNeuroScalePre" runat="server">
                            <td>
                                Neuropsychometic scale:
                            </td>
                            <td>
                                <asp:Label ID="lblNeuroScalePre" runat="server" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <table width="100%">
            <tr id="trTreatmentProtocol" runat="server">
                <td>
                    Treatment Protocol:
                </td>
                <td>
                    <asp:Label ID="lblTreatmentProtocol" runat="server" />
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="cgTreatmentDetails" runat="server" Title="Treatment Details">
        <table id="tblTreatmentDetails" runat="server" style="width: 100%;">
            <tr>
                <td class="TwoCells">
                    <table id="divDiveRateDown" runat="server" style="width: 100%;">
                        <tr id="trDiveRateDown" runat="server">
                            <td>
                                Dive Rate Down:</td>
                            <td>
                                <asp:Label ID="lblDiveRateDown" runat="server" />                                    
                            </td>
                        </tr>
                    </table>
                </td>
                <td class="vd">
                    &nbsp;
                </td>
                <td class="TwoCells">
                    <table id="divDiveRateUp" runat="server" style="width: 100%;">
                        <tr id="trDiveRateUp" runat="server">
                            <td style="white-space: nowrap;">
                                Dive Rate Up:</td>
                            <td>
                                <asp:Label ID="lblDiveRateUp" runat="server" />                                    
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <table class="treatmentDetails">
            <tr>
                <td style="border: none;">
                    &nbsp;</td>
                <th style="width: 55px;">Compress Begins</th>
                <th><span style="white-space: nowrap; width: 55px;">Tx Pressure</span><br />
                    Reached</th>
                <th colspan="6" style="width: 45%;">Air breaks and breathing periods<br />
                    (leave unused spaces blank)</th>
                <th>Decompress<br />
                    Begins</th>
                <th>Decompress<br />
                    Ends</th>
            </tr>
            <tr>
                <th style="white-space: nowrap;">Chamber Pressure</th>
                <td>
                    <asp:Label ID="txt_CompressBeginPressure" runat="server" Text="1 ATA"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_PressureReachedPressure" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_FirstBreakPressure" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_SecondBreakPressure" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_ThirdBreakPressure" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_FourthBreakPressure" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_FifthBreakPressure" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_SixthBreakPressure" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_DecompressBeginPressure" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_DecompressEndPressure" runat="server" Text="1 ATA"></asp:Label></td>
            </tr>
            <tr>
                <th style="white-space: nowrap;">Clock Time (24 hr)</th>
                <td>
                    <asp:Label ID="txt_CompressBeginTime" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_PressureReachedTime" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_FirstBreakTime" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_SecondBreakTime" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_ThirdBreakTime" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_FourthBreakTime" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_FifthBreakTime" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_SixthBreakTime" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_DecompressBeginTime" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="txt_DecompressEndTime" runat="server"></asp:Label></td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="cgOldMedications" runat="server" Title="Medications From Old System"
        Visible="False">
        <table width="100%" cellspacing="0">
            <tr class="z">
                <td>
                    <b>#.</b>
                </td>
                <td>
                    <b>Time</b>
                </td>
                <td>
                    <b>Medication</b>
                </td>
                <td>
                    <b>Route / Rate</b>
                </td>
                <td>
                    <b>Dose</b>
                </td>
                <td>
                    <b>Response</b>
                </td>
            </tr>
            <tr id="trOldMed1" runat="server" class="z">
                <td>
                    1.
                </td>
                <td>
                    <asp:Label ID="lblMATime1" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAMedication1" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMARoute1" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMADose1" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAResponse1" runat="server" />
                </td>
            </tr>
            <tr id="trOldMed2" runat="server" class="x">
                <td>
                    2.
                </td>
                <td>
                    <asp:Label ID="lblMATime2" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAMedication2" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMARoute2" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMADose2" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAResponse2" runat="server" />
                </td>
            </tr>
            <tr id="trOldMed3" runat="server" class="z">
                <td>
                    3.
                </td>
                <td>
                    <asp:Label ID="lblMATime3" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAMedication3" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMARoute3" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMADose3" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAResponse3" runat="server" />
                </td>
            </tr>
            <tr id="trOldMed4" runat="server" class="x">
                <td>
                    4.
                </td>
                <td>
                    <asp:Label ID="lblMATime4" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAMedication4" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMARoute4" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMADose4" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAResponse4" runat="server" />
                </td>
            </tr>
            <tr id="trOldMed5" runat="server" class="z">
                <td>
                    5.
                </td>
                <td>
                    <asp:Label ID="lblMATime5" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAMedication5" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMARoute5" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMADose5" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAResponse5" runat="server" />
                </td>
            </tr>
            <tr id="trOldMed6" runat="server" class="x">
                <td>
                    6.
                </td>
                <td>
                    <asp:Label ID="lblMATime6" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAMedication6" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMARoute6" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMADose6" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAResponse6" runat="server" />
                </td>
            </tr>
            <tr id="trOldMed7" runat="server" class="z">
                <td>
                    7.
                </td>
                <td>
                    <asp:Label ID="lblMATime7" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAMedication7" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMARoute7" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMADose7" runat="server" />
                </td>
                <td>
                    <asp:Label ID="lblMAResponse7" runat="server" />
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="cgMedications" runat="server" Title="Patient Medications" BodyCSSClass="cgBodyNoBGNoPad" Visible="false">
    </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="divVitals" runat="server" Title="Vital Signs">
        <table width="100%">
            <tr id="trGlucloseHBOReferenceRange" runat="server" visible="false">
                <td align="center">
                    <asp:Label ID="lblGlucloseHBOReferenceRange" runat="server" />
                </td>
            </tr>
            <tr>
                <td style="width: 100%;">
                    <table id="divPretreatment" style="width: 100%;">
                        <tr id="mainVitalsRow">
                            <td colspan="9">
                                <table id="tblVitalsrows" runat="server" style="width: 100%;">
                                    <tbody>
                                        <tr style="text-align: center; font-size: 9px;">
                                            <td>
                                                <b>Type:</b>
                                            </td>
                                            <td id="tdHBOVitalsTime" runat="server">
                                                <b>Time Vitals<br />
                                                    Taken:</b>
                                            </td>
                                            <td>
                                                <b>Blood<br />
                                                    Pressure (mmHg):</b>
                                            </td>
                                            <td>
                                                <b>Pulse (bpm):</b>
                                            </td>
                                            <td>
                                                <b>Respiratory<br />
                                                    Rate (breaths/min):</b>
                                            </td>
                                            <td style="padding: 0;">
                                                <b>Temperature (°F):</b>
                                            </td>
                                            <td style="padding: 0;">
                                                <b>Capillary Blood<br />
                                                    Glucose (mg/dl):</b>
                                            </td>
                                            <td id="tdHBOGlucose" runat="server">
                                                <b>Glucose<br />
                                                    Meter #:</b>
                                            </td>
                                            <td id="tdPulseOximetry" runat="server">
                                                <b>Pulse<br />
                                                   Oximetry (%)</b>
                                            </td>
                                            <td>
                                                <b>Action<br />
                                                    Taken:</b>
                                            </td>
                                            <td>
                                                <b>Pain:</b>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td width="20%">
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>        
    <WoundExpert:ContentGroup ID="cgEar" runat="server" Title="Ear Evaluations">
            <table width="100%">
                <tr>
                    <td class="TwoCells">
                        <table id="tblLeftEar" style="width: 100%;" runat="server">
                            <tr>
                                <td colspan="2" align="center" style="font-weight: bold;">
                                    <u>Left</u>
                                </td>
                            </tr>
                            <tr>    
                              <td />
                              <td ><u>Pre</u></td>
                              <td ><u>Post</u></td>
                            </tr>
                            <tr id="trLeftEarClear" runat="server">
                                <td>
                                    Clear:</td>
                                <td>
                                    <asp:Label ID="lblLeftEarClear" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblLeftEarClearPost" runat="server" />
                                </td>
                            </tr>
                            <tr id="trLeftEarIntact" runat="server">
                                <td>
                                    Intact:</td>
                                <td>
                                    <asp:Label ID="lblLeftEarIntact" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblLeftEarIntactPost" runat="server" />
                                </td>
                            </tr>
                            <tr id="trLeftEarColor" runat="server">
                                <td>
                                    Color:</td>
                                <td>
                                    <asp:Label ID="lblLeftEarColor" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblLeftEarColorPost" runat="server" />
                                </td>
                            </tr>
                            <tr id="trLeftPETubes" runat="server">
                                <td>
                                    PE Tubes inserted:</td>
                                <td>
                                    <asp:Label ID="lblLeftPETubes" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblLeftPETubesPost" runat="server" />
                                </td>
                            </tr>
                            <tr id="trLeftIrrigated" runat="server">
                                <td>
                                    Irrigated:</td>
                                <td>
                                    <asp:Label ID="lblLeftIrrigated" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblLeftIrrigatedPost" runat="server" />
                                </td>
                            </tr>
                            <tr id="trLeftMyringotomy" runat="server">
                                <td>
                                    Myringotomy performed:</td>
                                <td>
                                    <asp:Label ID="lblLeftMyringotomy" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblLeftMyringotomyPost" runat="server" />
                                </td>
                            </tr>
                            <tr id="trLeftTeedScale" runat="server">
                                <td>
                                    Left Teed Scale:
                                </td>
                                <td>
                                    <asp:Label ID="lblLeftTeedScale" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblLeftTeedScalePost" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td class="vd">
                        &nbsp;</td>
                    <td class="TwoCells" valign="top">
                        <table id="tblRightEar" style="width: 100%;" runat="server">
                            <tr>
                                <td colspan="2" align="center" style="font-weight: bold;">
                                    <u>Right</u>
                                </td>
                            </tr>
                            <tr>    
                              <td />
                              <td ><u>Pre</u></td>
                              <td ><u>Post</u></td>
                            </tr>
                            <tr id="trRightEarClear" runat="server">
                                <td>
                                    Clear:</td>
                                <td>
                                    <asp:Label ID="lblRightEarClear" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblRightEarClearPost" runat="server" />
                                </td>
                            </tr>
                            <tr id="trRightEarIntact" runat="server">
                                <td>
                                    Intact:</td>
                                <td>
                                    <asp:Label ID="lblRightEarIntact" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblRightEarIntactPost" runat="server" />
                                </td>
                            </tr>
                            <tr id="trRightEarColor" runat="server">
                                <td>
                                    Color:</td>
                                <td>
                                    <asp:Label ID="lblRightEarColor" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblRightEarColorPost" runat="server" />
                                </td>
                            </tr>
                            <tr id="trRightPETubes" runat="server">
                                <td>
                                    PE Tubes inserted:</td>
                                <td>
                                    <asp:Label ID="lblRightPETubes" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblRightPETubesPost" runat="server" />
                                </td>
                            </tr>
                            <tr id="trRightIrrigated" runat="server">
                                <td>
                                    Irrigated:</td>
                                <td>
                                    <asp:Label ID="lblRightIrrigated" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblRightIrrigatedPost" runat="server" />
                                </td>
                            </tr>
                            <tr id="trRightMyringotomy" runat="server">
                                <td>
                                    Myringotomy performed:</td>
                                <td>
                                    <asp:Label ID="lblRightMyringotomy" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblRightMyringotomyPost" runat="server" />
                                </td>
                            </tr>
                            <tr id="trRightTeedScale" runat="server">
                                <td>
                                    Right Teed Scale:
                                </td>
                                <td>
                                    <asp:Label ID="lblRightTeedScale" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblRightTeedScalePost" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="cgLungEvaluations" runat="server" Title="Lung Evaluations">
        <table style="width: 100%;">
            <tr>
                <td class="TwoCells" valign="top">                    
                     <table id="tblLungPre" style="width: 100%;" runat="server">
                        <tr>
                            <td colspan="2" align="center" style="font-weight: bold;">
                                <u>Pre</u>
                            </td>
                        </tr>
                        <tr id="trLungPreClear" runat="server">
                            <td>
                                Clear:</td>
                            <td>
                                <asp:Label ID="lblLungPreClear" runat="server" />
                            </td>
                        </tr>
                        <tr id="trLungPreCough" runat="server">
                            <td>
                                Cough:</td>
                            <td>
                                <asp:Label ID="lblLungPreCough" runat="server" />
                            </td>
                        </tr>
                        <tr id="trLungPreHemoptysis" runat="server">
                            <td>
                                Hemoptysis:</td>
                            <td>
                                <asp:Label ID="lblLungPreHemoptysis" runat="server" />
                            </td>
                        </tr>
                        <tr id="trLungPreSOB" runat="server">
                            <td>
                                SOB:</td>
                            <td>
                                <asp:Label ID="lblLungPreSOB" runat="server" />
                            </td>
                        </tr>
                        <tr id="trLungPreWheezing" runat="server">
                            <td>
                                Wheezing:</td>
                            <td>
                                <asp:Label ID="lblLungPreWheezing" runat="server" />
                            </td>
                        </tr>
                        <tr id="trLungPreOther" runat="server">
                            <td>
                                Other:</td>
                            <td>
                                <asp:Label ID="lblLungPreOther" runat="server" />
                            </td>
                        </tr>
                     </table>
                </td>
                <td class="vd">
                    &nbsp;</td>
                <td class="TwoCells" valign="top">
                     <table id="tblLungPost" style="width: 100%;" runat="server">
                        <tr>
                            <td colspan="2" align="center" style="font-weight: bold;">
                                <u>Post</u>
                            </td>
                        </tr>
                        <tr id="trLungPostClear" runat="server">
                            <td>
                                Clear:</td>
                            <td>
                                <asp:Label ID="lblLungPostClear" runat="server" />
                            </td>
                        </tr>
                        <tr id="trLungPostCough" runat="server">
                            <td>
                                Cough:</td>
                            <td>
                                <asp:Label ID="lblLungPostCough" runat="server" />
                            </td>
                        </tr>
                        <tr id="trLungPostHemoptysis" runat="server">
                            <td>
                                Hemoptysis:</td>
                            <td>
                                <asp:Label ID="lblLungPostHemoptysis" runat="server" />
                            </td>
                        </tr>
                        <tr id="trLungPostSOB" runat="server">
                            <td>
                                SOB:</td>
                            <td>
                                <asp:Label ID="lblLungPostSOB" runat="server" />
                            </td>
                        </tr>
                        <tr id="trLungPostWheezing" runat="server">
                            <td>
                                Wheezing:</td>
                            <td>
                                <asp:Label ID="lblLungPostWheezing" runat="server" />
                            </td>
                        </tr>
                        <tr id="trLungPostOther" runat="server">
                            <td>
                                Other:</td>
                            <td>
                                <asp:Label ID="lblLungPostOther" runat="server" />
                            </td>
                        </tr>
                     </table>
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="cgTreatmentResponse" runat="server" Title="Treatment Response">
        <table id="Table12" style="width: 100%;" runat="server">
            <tr>
                <td class="TwoCells">
                    <table id="tblComplicationsLeftSide" runat="server" style="width: 100%;">
                        <tr id="trComplications" runat="server">
                            <td>
                                Adverse Events:
                            </td>
                            <td>
                                <asp:Label ID="lblComplications" runat="server" />
                            </td>
                        </tr>
                        <tr id="trVisualChange" runat="server" class="complication">
                            <td>
                                Visual Change:
                            </td>
                            <td>
                                <asp:Label ID="lblVisualChange" runat="server" />
                            </td>
                        </tr>
                        <tr id="trEarPain" runat="server" class="complication">
                            <td>
                                Ear pain:
                            </td>
                            <td>
                                <asp:Label ID="lblEarPain" runat="server" />
                            </td>
                        </tr>
                        <tr id="trTeedScale" runat="server" class="complication">
                            <td>
                                Teed Scale:
                            </td>
                            <td>
                                <asp:Label ID="lblTeedScale" runat="server" />
                            </td>
                        </tr>
                        <tr id="trSinusPain" runat="server" class="complication">
                            <td>
                                Sinus Pain:
                            </td>
                            <td>
                                <asp:Label ID="lblSinusPain" runat="server" />
                            </td>
                        </tr>
                        <tr id="trChestPain" runat="server" class="complication">
                            <td>
                                Chest pain:
                            </td>
                            <td>
                                <asp:Label ID="lblChestPain" runat="server" />
                            </td>
                        </tr>
                        <tr id="trShortBreath" runat="server" class="complication">
                            <td>
                                Shortness of Breath:
                            </td>
                            <td>
                                <asp:Label ID="lblShortBreath" runat="server" />
                            </td>
                        </tr>
                    </table>
                </td>
                <td class="vd">
                    &nbsp;</td>
                <td class="TwoCells">
                    <table id="tblComplicationsRightSide" runat="server" style="width: 100%;">
                        <tr id="trAborted" runat="server">
                            <td>
                                Treatment Aborted:
                            </td>
                            <td>
                                <asp:Label ID="lblAborted" runat="server" />
                            </td>
                        </tr>
                        <tr id="trPulmonaryBarotrauma" runat="server" class="complication">
                            <td>
                                Pulmonary Barotrauma:
                            </td>
                            <td>
                                <asp:Label ID="lblPulmonaryBarotrauma" runat="server" />
                            </td>
                        </tr>
                        <tr id="trConfinementAnxiety" runat="server" class="complication">
                            <td>
                                Confinement Anxiety:
                            </td>
                            <td>
                                <asp:Label ID="lblConfinementAnxiety" runat="server" />
                            </td>
                        </tr>
                        <tr id="trSeizure" runat="server" class="complication">
                            <td>
                                Seizure:
                            </td>
                            <td>
                                <asp:Label ID="lblSeizure" runat="server" />
                            </td>
                        </tr>
                        <tr id="trHypoglycemic" runat="server" class="complication">
                            <td>
                                Hypoglycemic Event:
                            </td>
                            <td>
                                <asp:Label ID="lblHypoglycemic" runat="server" />
                            </td>
                        </tr>
                        <tr id="trOccurenceReport" runat="server" class="complication">
                            <td>
                                Occurence Report Generated:
                            </td>
                            <td>
                                <asp:Label ID="lblOccurenceReport" runat="server" />
                            </td>
                        </tr>
                        <tr id="trOther" runat="server" class="complication">
                            <td>
                                Other:
                            </td>
                            <td>
                                <asp:Label ID="lblOther" runat="server" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>

    <WoundExpert:ContentGroup ID="cgTreatmentNotes" runat="server" Title="Treatment Notes">
        <asp:Label ID="lblTreatmentNotes" runat="server" />
    </WoundExpert:ContentGroup>

    <WoundExpert:ContentGroup ID="cgPhysicianNotes" runat="server" Title="Physician Notes">
              <div id="divAccelecareMessage" runat="server" >
                <br /><br />
                <table>
                    <tr>
                        <td>By signing this form, I certify that I provided direct supervision and was immediately available for this treatment</td>
                    </tr>
                    <tr><td colspan=2><br /></td></tr>
                </table>
              </div>
        <asp:Label ID="lblPhysicianNotes" runat="server" />
    </WoundExpert:ContentGroup> 