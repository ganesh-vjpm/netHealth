<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_SpirometryExamDocumentViewer" Codebehind="SpirometryExamDocumentViewer.ascx.cs" %>
<style>
    .strong {
        font-weight: bold;
    }

    .borderTable table {
        border-collapse: collapse;
        border-spacing: 0;
    }

    .borderTable td {
        border: 1px solid black;
        padding: 5px;
    }
</style>

<div class="document_SpirometryExam editor-inline">

    <h3 class="ContentGroupTitle">General
    </h3>
    <hr />
    <table id="SpirometryExamGeneral" style="width: 100%;" class="borderTable">
        <tr>
            <td class="strong" style="width: 200px; border: 1px solid black;">Test Date:
            </td>
            <td style="border: 1px solid black;">
                <asp:Label runat="server" ID="lblTestDate"></asp:Label>
            </td>

            <td class="strong">Test Time:
            </td>
            <td>
                <asp:Label runat="server" ID="lbTestTime"></asp:Label>
            </td>

            <td class="strong">Patient Age:
            </td>
            <td>
                <asp:Label runat="server" ID="lblPatientAge"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="strong" style="width: 200px;">Spirometer:
            </td>
            <td>
                <asp:Label runat="server" ID="lblSpirometerName"></asp:Label>
            </td>

            <td class="strong">Examiner:
            </td>
            <td>
                <asp:Label runat="server" ID="lblExaminer"></asp:Label>
            </td>

            <td class="strong">Baseline Test:
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineTest"></asp:Label>
            </td>
        </tr>
    </table>

    <div id="divSpirometryExamGeneralVales" runat="server">
        <table id="SpirometryExamGeneralVales" style="width: 100%;" class="borderTable" runat="server">
            <thead>
                <tr>
                    <td class="strong"></td>
                    <td class="strong">Best (Actual)</td>
                    <td class="strong">Predicted</td>
                    <td class="strong">Percent</td>
                </tr>
            </thead>
            <tr id="trFVC" runat="server">
                <td class="strong" style="width: 200px;">FVC:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblFVC"></asp:Label>
                </td>
                <td>
                    <asp:Label runat="server" ID="lblFVCPred"></asp:Label>
                </td>
                <td>
                    <asp:Label runat="server" ID="lblFVCPercent"></asp:Label></td>
            </tr>
            <tr id="trFEV1" runat="server">
                <td class="strong" style="width: 200px;">FEV1:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblFEV1"></asp:Label>
                </td>
                <td>
                    <asp:Label runat="server" ID="lblFEV1Pred"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblFEV1Percent"></asp:Label></td>
            </tr>
            <tr id="trFEV1FVC" runat="server">
                <td class="strong" style="width: 200px;">FEV1/FVC:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblFEV1FVC"></asp:Label>
                </td>
                <td>
                    <asp:Label runat="server" ID="lblFEV1FVCPred"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblFEV1FVCPercent"></asp:Label></td>
            </tr>
            <tr id="trFEF2575" runat="server">
                <td class="strong" style="width: 200px;">FEF 25-75%:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblFEF2575"></asp:Label>

                </td>
                <td>
                    <asp:Label runat="server" ID="lblFEF2575Pred"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblFEF2575Percent"></asp:Label></td>
            </tr>
            <tr id="trPEFR" runat="server">
                <td class="strong" style="width: 200px;">PEFR:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblPEFR"></asp:Label>
                </td>
                <td>
                    <asp:Label runat="server" ID="lblPEFRPred"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblPEFRPercent"></asp:Label></td>
            </tr>
            <tr id="trPostTest" runat="server">
                <td class="strong" style="width: 200px;">Post Test:
                </td>
                <td colspan="3">
                    <asp:Label runat="server" ID="lblPostTest"></asp:Label>
                </td>
            </tr>
            <tr id="trBestTestEver" runat="server">
                <td class="strong" style="width: 200px;">Best Test Ever:
                </td>
                <td colspan="3">
                    <asp:Label runat="server" ID="lblBestTestEver"></asp:Label>
                </td>
            </tr>
        </table>
        <br />
    </div>

    <h3 class="ContentGroupTitle">Trials
    </h3>
    <hr />
    <table id="SpirometryExamTrials" style="width: 100%;" class="borderTable">
        <thead>
            <tr>
                <td></td>
                <td class="strong" style="width: 200px;">Best Test</td>
                <td class="strong" style="width: 200px;">2nd Test</td>
                <td class="strong" style="width: 200px;">3rd Test</td>
            </tr>
        </thead>
        <tr>
            <td class="strong" style="width: 200px;">FVC
            </td>
            <td>
                <asp:Label runat="server" ID="lblBestFVC"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl2BestFVC"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl3BestFVC"></asp:Label>
            </td>
        </tr>

        <tr>
            <td class="strong" style="width: 200px;">FEV1
            </td>
            <td>
                <asp:Label runat="server" ID="lblBestFev1"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl2BestFEV1"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl3BestFEV1"></asp:Label>
            </td>
        </tr>

        <tr>
            <td class="strong" style="width: 200px;">FEV1/FVC
            </td>
            <td>
                <asp:Label runat="server" ID="lblBestFEV1FVC"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl2BestFEV1FVC"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl3BestFEV1FVC"></asp:Label>
            </td>
        </tr>

        <tr>
            <td class="strong" style="width: 200px;">FEF25-75%
            </td>
            <td>
                <asp:Label runat="server" ID="lblBestFEF2575"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl2BestFEF2575"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl3BestFEF2575"></asp:Label>
            </td>
        </tr>

        <tr>
            <td class="strong" style="width: 200px;">PEFR
            </td>
            <td>
                <asp:Label runat="server" ID="lblBestPEFR"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl2BestPEFR"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl3BestPEFR"></asp:Label>
            </td>
        </tr>

        <tr>
            <td class="strong" style="width: 200px;">Trial Number
            </td>
            <td>
                <asp:Label runat="server" ID="lblBestTrialNumber"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl2BestTrialNumber"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl3BestTrialNumber"></asp:Label>
            </td>
        </tr>

        <tr>
            <td class="strong" style="width: 200px;">Acceptable Test
            </td>
            <td>
                <asp:Label runat="server" ID="lblBestAcceptableTest"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl2BestAcceptableTest"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lbl3BestAcceptableTest"></asp:Label>
            </td>
        </tr>
    </table>

    <h3 class="ContentGroupTitle">Analysis
    </h3>
    <hr />
    <table id="SpirometryExamAnalysis" style="width: 100%;" class="borderTable">
        <thead>
            <tr>
                <td></td>
                <td colspan="3" class="strong">Current Test</td>
                <td colspan="3" class="strong">Baseline</td>
                <td class="strong">Change</td>
            </tr>
        </thead>
        <tr>
            <td class="strong" style="width: 200px;">Date of Test
            </td>
            <td colspan="3">
                <asp:Label runat="server" ID="lblCurrentDateofTest"></asp:Label>
            </td>
            <td colspan="3">
                <asp:Label runat="server" ID="lblBaselineDateofTest"></asp:Label>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="strong" style="width: 200px;">Age of Patient During Test
            </td>
            <td colspan="3">
                <asp:Label runat="server" ID="lblCurrentAge"></asp:Label>
            </td>
            <td colspan="3">
                <asp:Label runat="server" ID="lblBaselineAge"></asp:Label>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td></td>
            <td class="strong">Actual</td>
            <td class="strong">Predicted</td>
            <td class="strong">%Pred</td>
            <td class="strong">Actual</td>
            <td class="strong">Predicted</td>
            <td class="strong">%Pred</td>
            <td class="strong">%</td>
        </tr>

        <tr>
            <td class="strong" style="width: 200px;">FVC
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentFVC"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentFVCPred"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentFVCPercent"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineFVC"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineFVCPred"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineFVCPercent"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFVCChange"></asp:Label>
            </td>
        </tr>

        <tr>
            <td class="strong" style="width: 200px;">FEV1
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentFev1"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentFEV1Pred"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentFEV1Percent"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineFEV1"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineFEV1Pred"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineFEV1Percent"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFEV1Change"></asp:Label>
            </td>
        </tr>

        <tr>
            <td class="strong" style="width: 200px;">FEV1/FVC
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentFEV1FVC"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentFEV1FVCPred"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentFEV1FVCPercent"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineFEV1FVC"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineFEV1FVCPred"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineFEV1FVCPercent"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFEV1FVCChange"></asp:Label>
            </td>
        </tr>



        <tr>
            <td class="strong" style="width: 200px;">FEF25-75%
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentFEF2575"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentFEF2575Pred"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentFEF2575Percent"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineFEF2575"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineFEF2575Pred"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselineFEF2575Percent"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFEF2575Change"></asp:Label>
            </td>
        </tr>

        <tr>
            <td class="strong" style="width: 200px;">PEFR
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentPEFR"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentPEFRPred"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblCurrentPEFRPercent"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselinePEFR"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselinePEFRPred"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblBaselinePEFRPercent"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblPEFRChange"></asp:Label>
            </td>
        </tr>
    </table>
    <br />
    <h4 class="ContentGroupTitle">Classification:
    </h4>
    <table id="SpirometryExamAnalysisClassification" style="width: 100%;" class="borderTable">
        <tr>
            <td class="strong" style="width: 200px;">FVC (Restrictive) Classification:
            </td>
            <td>
                <asp:Label runat="server" ID="lblFVCRestrictiveClassification"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="strong" style="width: 200px;">FEV1 (Obstructive) Classification:
            </td>
            <td>
                <asp:Label runat="server" ID="lblFEV1ObstructiveClassification"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="strong" style="width: 200px;">NIOSH Respirator Classification:
            </td>
            <td>
                <asp:Label runat="server" ID="lblNIOSHRespiratorClassification"></asp:Label>
            </td>
        </tr>
    </table>

    <div runat="server" id="divDemographics">
        <h3 class="ContentGroupTitle">Demographics
        </h3>
        <hr />
        <table id="Demographics" style="width: 100%;" class="borderTable" runat="server">
            <tr id="trSex">
                <td class="strong" style="width: 200px;">Sex:
                </td>
                <td colspan="2">
                    <asp:Label runat="server" ID="lblSex"></asp:Label>
                </td>
            </tr>
            <tr id="trRace">
                <td class="strong" style="width: 200px;">Race:
                </td>
                <td colspan="2">
                    <asp:Label runat="server" ID="lblRace"></asp:Label>
                </td>
            </tr>
            <tr id="trCorrectionPercent">
                <td class="strong" style="width: 200px;">Correction Percent:
                </td>
                <td colspan="2">
                    <asp:Label runat="server" ID="lblCorrectionPercent"></asp:Label>
                </td>
            </tr>
            <tr id="trHeight" runat="server">
                <td class="strong" style="width: 200px;">Height:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblHeightIn"></asp:Label>
                </td>
                <td>
                    <asp:Label runat="server" ID="lblHeightCM"></asp:Label>
                </td>
            </tr>
            <tr id="trWeight" runat="server">
                <td class="strong" style="width: 200px;">Weight:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblWeightLB"></asp:Label>
                </td>
                <td>
                    <asp:Label runat="server" ID="lblWeightKG"></asp:Label>
                </td>
            </tr>
            <tr id="trBMI" runat="server">
                <td class="strong" style="width: 200px;">BMI:
                </td>
                <td colspan="2">
                    <asp:Label runat="server" ID="lblBMI"></asp:Label>
                </td>
            </tr>
            <tr id="trRoomTemp" runat="server">
                <td class="strong" style="width: 200px;">Room Temp:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblTempF"></asp:Label>
                </td>
                <td>
                    <asp:Label runat="server" ID="lblTempC"></asp:Label>
                </td>
            </tr>
            <tr id="trBarometric" runat="server">
                <td class="strong" style="width: 200px;">Barometric:
                </td>
                <td colspan="2">
                    <asp:Label runat="server" ID="lblBarometric"></asp:Label>
                </td>
            </tr>
            <tr id="trBTPS" runat="server">
                <td class="strong" style="width: 200px;">BTPS:
                </td>
                <td colspan="2">
                    <asp:Label runat="server" ID="lblBTPS"></asp:Label>
                </td>
            </tr>
        </table>
    </div>

    <div runat="server" id="divReference">
        <h3 class="ContentGroupTitle">Reference
        </h3>
        <hr />
        <table id="SpirometryExamReference" style="width: 100%;" class="borderTable" runat="server">
            <tr id="trPredictedValuesMethod" runat="server">
                <td class="strong" style="width: 200px;">Predicted Values Method:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblPredictedValuesMethod"></asp:Label>
                </td>
            </tr>
            <tr id="trCalibrationDate" runat="server">
                <td class="strong" style="width: 200px;">Calibration Date:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblCalibrationDate"></asp:Label>
                </td>
            </tr>
            <tr id="trCalibrationTime" runat="server">
                <td class="strong" style="width: 200px;">Calibration Time:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblCalibrationTime"></asp:Label>
                </td>
            </tr>
            <tr id="trCalibrationBy" runat="server">
                <td class="strong" style="width: 200px;">Calibration By:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblCalibrationBy"></asp:Label>
                </td>
            </tr>
        </table>
    </div>

    <div runat="server" id="divResult">
        <h3 class="ContentGroupTitle">Result
        </h3>
        <hr />
        <table id="SpirometryExamResult" style="width: 100%;" class="borderTable" runat="server">
            <tr>
                <td class="strong" style="width: 200px;">Results:
                </td>
                <td>
                    <asp:Label runat="server" ID="lblResults"></asp:Label>
                </td>
            </tr>
            <tr id="trNextDue">
                <td class="strong" style="width: 200px;">Next Due:
                </td>
                <td colspan="2">
                    <asp:Label runat="server" ID="lblNextDue"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
</div>
