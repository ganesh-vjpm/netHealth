<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_MotionSensitivityScoreDocumentViewer" Codebehind="MotionSensitivityScoreDocumentViewer.ascx.cs" %>
<style>
    .viewerMotionSensitivity .permissionText {
        font-style: italic;
    }

    .viewerMotionSensitivity .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerMotionSensitivity .scoreTable > tbody > tr > td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
        max-width: 300px;
    }

    .viewerMotionSensitivity .scoreTable > tbody > tr > td:nth-child(3) {
        max-width: 120px;
        text-align: center;
    }

    .viewerMotionSensitivity .scoreTable > tbody > tr > td:nth-child(4) {
        max-width: 190px;
        padding-left: 100px !important;
    }

    .viewerMotionSensitivity .scoreTable > tbody > tr > td:nth-child(5) {
        text-align: center;
    }

    .viewerMotionSensitivity .duration {
        text-align: left;
        padding-left: 35px !important;
    }

    .viewerMotionSensitivity .note {
        font-weight: normal !important;
        font-style: italic;
        font-size: 0.9em !important;
        text-align: left;
    }
</style>

<div class="viewerMotionSensitivity">

    <table>
        <tr>
            <td style="font-weight: bold;">Motion Sensitivity Quotient</td>
            <td style="padding-left: 10px; font-weight: bold;">
                <asp:Label ID="lblManualQuotient" runat="server"></asp:Label>%
            </td>
        </tr>
        <tr>
            <td colspan="2" id="tdBaseline" runat="server"><span style="font-weight: bold">Baseline Symptom Intensity</span><span class="note">*</span> &nbsp;&nbsp;<asp:Label ID="lblBaseline" runat="server"></asp:Label>
            </td>
        </tr>
    </table>

    <div id="divWorksheet" runat="server">
        <table runat="server" class="scoreTable">
            <tr style="font-weight: bold;">
                <td></td>
                <td>Position Change</td>
                <td>Symptom<br />
                    &nbsp; Intensity<span class="note">*</span></td>
                <td style="text-align: center; padding: 0 !important;">Symptom Duration<br />
                    (seconds)</td>
                <td>Score</td>
            </tr>
            <tr>
                <td>1.</td>
                <td>Sitting to supine</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion1"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion1"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore1"></asp:Label></td>
            </tr>
            <tr>
                <td>2.</td>
                <td>Supine to left side</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion2"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion2"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore2"></asp:Label></td>
            </tr>
            <tr>
                <td>3.</td>
                <td>Supine to right side</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion3"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion3"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore3"></asp:Label></td>
            </tr>
            <tr>
                <td>4.</td>
                <td>Supine to sitting</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion4"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion4"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore4"></asp:Label></td>
            </tr>
            <tr>
                <td>5.</td>
                <td>Left Dix-Hallpike</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion5"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion5"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore5"></asp:Label></td>
            </tr>
            <tr>
                <td>6.</td>
                <td>Up from left</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion6"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion6"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore6"></asp:Label></td>
            </tr>
            <tr>
                <td>7.</td>
                <td>Right Dix-Hallpike</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion7"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion7"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore7"></asp:Label></td>
            </tr>
            <tr>
                <td>8.</td>
                <td>Up from right</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion8"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion8"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore8"></asp:Label></td>
            </tr>
            <tr>
                <td>9.</td>
                <td>Sitting, Nose to left knee</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion9"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion9"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore9"></asp:Label></td>
            </tr>
            <tr>
                <td>10.</td>
                <td>Head up from left knee</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion10"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion10"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore10"></asp:Label></td>
            </tr>
            <tr>
                <td>11.</td>
                <td>Sitting, Nose to right knee</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion11"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion11"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore11"></asp:Label></td>
            </tr>
            <tr>
                <td>12.</td>
                <td>Head up from right knee</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion12"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion12"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore12"></asp:Label></td>
            </tr>
            <tr>
                <td>13.</td>
                <td>Sitting head turns (5)</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion13"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion13"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore13"></asp:Label></td>
            </tr>
            <tr>
                <td>14.</td>
                <td>Sitting, Neck flexion and extension</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion14"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion14"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore14"></asp:Label></td>
            </tr>
            <tr>
                <td>15.</td>
                <td>180 degree turn to the right</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion15"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion15"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore15"></asp:Label></td>
            </tr>
            <tr>
                <td>16.</td>
                <td>180 degree turn to the left</td>
                <td>
                    <asp:Label runat="server" ID="lblSymptomIntensityQuestion16"></asp:Label></td>
                <td class="duration">
                    <asp:Label runat="server" ID="lblSymptomDurationQuestion16"></asp:Label></td>
                <td style="text-align: center;">
                    <asp:Label runat="server" ID="lblScore16"></asp:Label></td>
            </tr>
        </table>
        <table style="width: 100%; text-align: right; font-weight: bold;">
            <tr>
                <td style="padding-right: 18px">Total Score &nbsp;&nbsp; 
                <asp:Label runat="server" ID="lblMotionSensitivityTotalScore"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>Motion Sensitivity Quotient &nbsp;&nbsp;<asp:Label runat="server" ID="lblMotionQuotientTotal"></asp:Label>%
                </td>
            </tr>
        </table>
        <div class="note noteText">
            *0 = None and 5 = Severe
        </div>
    </div>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">Motion Sensitivity Quotient Comments</span>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblMotionSensitivityComments"></asp:Label>
            </td>
        </tr>
    </table>

</div>
