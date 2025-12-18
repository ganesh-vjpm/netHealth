<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_AudiometryExamDocumentViewer" Codebehind="AudiometryExamDocumentViewer.ascx.cs" %>

<style>  
    .strong {
         font-weight: bold;
    }

    h3.ContentGroupTitle {
        margin-bottom: 0;
    }

    table.fullWidth {
        width: 100%;
    }
    table.borderCollapse {
        border-collapse: collapse;
    }
    table.borderCollapse td {
        padding: 0.15em;
    }
    table .headerCell {
        font-weight: bold;
    }
    table .valignMid {
        vertical-align: middle;
    }
    table .borderAll {
        border: 1px solid black;
    }
    table .borderNone {
        border: none;
        border-top: none;
        border-bottom: none;
        border-left: none;
        border-right: none;
    }
    table .spacer-small {
        min-width: 0.5em;
    }
    table .spacer-medium {
        min-width: 1.0em;
    }
    table .spacer-large {
        min-width: 2.0em;
    }
</style>

<div class="document_AudiometryExam editor-inline">

    <div id="divGeneral" runat="server">
        <h3 class="ContentGroupTitle">General
        </h3>
        <hr />
        <table id="AudiometryExamGeneral">
            <tr>
                <td class="strong" id="tdTestDate" runat="server">Test Date:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblTestDate"></asp:Label>
                </td>
                <td class="strong" id="tdPatientAge" runat="server">Patient Age:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblPatientAge"></asp:Label>
                </td>
                <td class="strong" id="tdAudiometerName" runat="server">Audiometer:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblAudiometerName"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="strong" id="tdExaminer" runat="server">Examiner:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblExaminer"></asp:Label>
                </td>

                <td class="strong" id="tdCaohcNumber" runat="server">Caohc Number:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblCaohcNumber"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="strong">Test Type:
                </td>
                <td class="small-2 columns end">
                    <asp:Label runat="server" ID="lblTestType"></asp:Label>
                </td>
                <td class="strong">
                    <asp:Label ID="lblEarBaselineForLabel" runat="server"></asp:Label>
                </td>
                <td class="small-2 columns end">
                    <asp:Label ID="lblEarBaselineFor" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="strong">STS Occured:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblSTSOccured"></asp:Label>
                </td>
                <td class="strong">OSHA Recordable Shift:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblOshaRecordableShift"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="strong">Override:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblOshaRecordableShiftOverride"></asp:Label>
                </td>

                <td class="strong" id="tdOverrideReasonLabel" runat="server">Override Reason:
                </td>
                <td class="small-2 columns end">
                    <asp:Label runat="server" ID="lblOshaRecordableShiftOverrideReason"></asp:Label>
                </td>
            </tr>
        </table>
        <br />
    </div>

    <div id="divHearingTestRestults" runat="server">
        <h3 class="ContentGroupTitle">Hearing Test Results</h3>
        <hr />
        <table id="HearingTestResults" class="fullWidth borderCollapse">
            <thead>
                <tr>
                    <td colspan="10" class="borderNone"></td>
                    <td colspan="2" class="alignC headerCell borderAll">2k-4k Shift</td>
                </tr>
            </thead>
            <tr>
                <td colspan="2"></td>
                <td class="alignC headerCell borderAll">500</td>
                <td class="alignC headerCell borderAll">1000</td>
                <td class="alignC headerCell borderAll">2000</td>
                <td class="alignC headerCell borderAll">3000</td>
                <td class="alignC headerCell borderAll">4000</td>
                <td class="alignC headerCell borderAll">6000</td>
                <td class="alignC headerCell borderAll">8000</td>
                <td class="borderNone spacer-large"></td>
                <td class="alignC headerCell borderAll">Actual</td>
                <td class="alignC headerCell borderAll">Age Cor</td>
            </tr>
            <tr>
                <td rowspan="2" class="headerCell valignMid borderAll">Current</td>
                <td class="headerCell internalHeader borderAll">Left</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft500" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft1000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft2000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft3000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft4000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft6000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft8000" runat="server"></asp:Label>
                </td>
                <td class="borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeftActualShift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeftAgeCorrectedShift" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="headerCell internalHeader v borderAll">Right</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight500" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight1000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight2000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight3000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight4000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight6000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight8000" runat="server"></asp:Label>
                </td>
                <td class="borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRightActualShift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRightAgeCorrectedShift" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="9" class="spacer borderNone">&nbsp;</td>
                <td class="spacer borderNone"></td>
                <td class="spacer borderNone"></td>
                <td class="spacer borderNone"></td>
            </tr>
            <tr>
                <td rowspan="2" class="headerCell valignMid borderAll">Baseline</td>
                <td class="headerCell internalHeader  borderAll">Left</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineLeft500" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineLeft1000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineLeft2000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineLeft3000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineLeft4000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineLeft6000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineLeft8000" runat="server"></asp:Label>
                </td>
                <td class="borderNone"></td>
                <td>
                    Baseline Age
                </td>
                <td class="alignC">
                    <asp:Label ID="lblLeftBaselineAge" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="headerCell internalHeader borderAll">Right</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineRight500" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineRight1000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineRight2000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineRight3000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineRight4000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineRight6000" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblBaselineRight8000" runat="server"></asp:Label>
                </td>
                <td class="borderNone"></td>
                <td>
                    Baseline Age
                </td>
                <td class="alignC">
                    <asp:Label ID="lblRightBaselineAge" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
        <br />
    </div>

    <div id="divAnalysis" runat="server">
        <h3 class="ContentGroupTitle">Analysis</h3>
        <hr />
        <table id="HearingTestAnalysis" class="fullWidth borderCollapse">
            <thead>
                <tr>
                    <td class="spacer borderNone" style="width:15%;"></td>
                    <td colspan="2" class="borderAll headerCell alignC" style="width:27.6%;">Current Test</td>
                    <td class="spacer borderNone" style="width:1%;"></td>
                    <td colspan="2" class="borderAll headerCell alignC" style="width:27.6%;">Baseline</td>
                    <td class="spacer borderNone" style="width:1%;"></td>
                    <td colspan="2" class="borderAll headerCell alignC" style="width:27.6%;">Shifts</td>
                </tr>
            </thead>
            <tr>
                <td class="spacer borderNone"></td>
                <td class="borderAll headerCell alignC">Left</td>
                <td class="borderAll headerCell alignC">Right</td>
                <td class="spacer borderNone"></td>
                <td class="borderAll headerCell alignC">Left</td>
                <td class="borderAll headerCell alignC">Right</td>
                <td class="spacer borderNone"></td>
                <td class="borderAll headerCell alignC">Left</td>
                <td class="borderAll headerCell alignC">Right</td>
            </tr>
            <tr>
                <td class="borderAll headerCell">500 Hz</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft500Current" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight500Current" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft500Baseline" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight500Baseline" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft500Shift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight500Shift" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="borderAll headerCell">1000 Hz</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft1000Current" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight1000Current" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft1000Baseline" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight1000Baseline" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft1000Shift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight1000Shift" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="borderAll headerCell">2000 Hz</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft2000Current" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight2000Current" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft2000Baseline" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight2000Baseline" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft2000Shift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight2000Shift" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="borderAll headerCell">3000 Hz</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft3000Current" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight3000Current" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft3000Baseline" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight3000Baseline" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft3000Shift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight3000Shift" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="borderAll headerCell">4000 Hz</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft4000Current" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight4000Current" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft4000Baseline" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight4000Baseline" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft4000Shift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight4000Shift" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="borderAll headerCell">6000 Hz</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft6000Current" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight6000Current" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft6000Baseline" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight6000Baseline" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft6000Shift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight6000Shift" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="borderAll headerCell">8000 Hz</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft8000Current" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight8000Current" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft8000Baseline" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight8000Baseline" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft8000Shift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight8000Shift" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="3" class="spacer borderNone"></td>
                <td class="spacer borderNone"></td>
                <td colspan="2" class="spacer borderNone"></td>
                <td class="spacer borderNone"></td>
                <td colspan="2" class="spacer borderNone"></td>
            </tr>
            <tr>
                <td class="borderAll headerCell">Speech</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeftSpeechCurrent" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRightSpeechCurrent" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeftSpeechBaseline" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRightSpeechBaseline" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeftSpeechShift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRightSpeechShift" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="borderAll headerCell">2k-4k</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft2k4kCurrent" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight2k4kCurrent" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft2k4kBaseline" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight2k4kBaseline" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeft2k4kShift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRight2k4kShift" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="borderAll headerCell">High Freq</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeftHighFreqCurrent" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRightHighFreqCurrent" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeftHighFreqBaseline" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRightHighFreqBaseline" runat="server"></asp:Label>
                </td>
                <td class="spacer borderNone"></td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeftHighFreqShift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRightHighFreqShift" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
        <br />

        <table id="HearingTestAnalysis-Classifications" class="fullWidth borderCollapse">
            <thead>
                <tr>
                    <td class="spacer-large borderNone" style="width:15%;"></td>
                    <td class="spacer-large borderNone" style="width:13.8%"></td>
                    <td class="borderAll headerCell alignC" style="width:14.3%;">Left</td>
                    <td class="borderAll headerCell alignC" style="width:14.3%;">Right</td>
                    <td class="spacer-large borderNone"></td>
                    <td class="borderNone" style="width:13.8%"></td>
                    <td class="borderNone" style="width:13.8%"></td>
                </tr>
            </thead>
            <tr>
                <td rowspan="3" class="borderAll headerCell valignMid">Classifications</td>
                <td class="borderAll headerCell valignMid">Speech</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblSpeechClassificationLeft" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblSpeechClassificationRight" runat="server"></asp:Label>
                </td>
                <td class="spacer-large"></td>
                <td class="borderAll headerCell valignMid">Asymmetry</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblAsymmetry" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="borderAll headerCell valignMid">High Freq</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblHighFreqClassificationLeft" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblHighFreqClassificationRight" runat="server"></asp:Label>
                </td>
                <td class="spacer-large"></td>
                <td class="borderAll headerCell valignMid">Referral</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblReferral" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="borderAll headerCell valignMid">STS Shift</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblLeftSTSShift" runat="server"></asp:Label>
                </td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblRightSTSShift" runat="server"></asp:Label>
                </td>
                <td class="spacer-large"></td>
                <td class="borderAll headerCell valignMid">PBI</td>
                <td class="alignC borderAll">
                    <asp:Label ID="lblPBI" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
        <br />
    </div>

    <div id="divReference" runat="server">
        <h3 class="ContentGroupTitle">Reference</h3>
        <hr />
        <table>
            <tr id="trAcousticCalibrationDate" runat="server">
                <td class="strong">Acoustic Calibration Date:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblAcousticCalibrationDate"></asp:Label>
                </td>

            </tr>
            <tr id="trExhaustCalibrationDate" runat="server">
                <td class="strong">Exhaust Calibration Date:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblExhaustCalibrationDate"></asp:Label>
                </td>
            </tr>
            <tr id="trReadingDate" runat="server">
                <td class="strong">Reading Date:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblReadingDate"></asp:Label>
                </td>
            </tr>
            <tr id="trSoundReading" runat="server">
                <td class="strong">Sound Reading:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblSoundReading"></asp:Label>
                </td>
            </tr>
            <tr id="trCheckedBy" runat="server">
                <td class="strong">Checked By:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblCheckedBy"></asp:Label>
                </td>
            </tr>
            <tr id="trResultCode" runat="server">
                <td class="strong">Result
                </td>
                <td>
                    <asp:Label runat="server" ID="lblResultCode"></asp:Label>
                </td>
            </tr>
            <tr id="trNextDueDate" runat="server">
                <td class="strong">Next Due Date:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblNextDueDate"></asp:Label>
                </td>
            </tr>
        </table>
        <br />
    </div>
</div>


