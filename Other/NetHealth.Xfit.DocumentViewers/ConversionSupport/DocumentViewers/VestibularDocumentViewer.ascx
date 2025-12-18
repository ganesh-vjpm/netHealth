<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_VestibularDocumentViewer" Codebehind="VestibularDocumentViewer.ascx.cs" %>
<style>
    .oculomotor td > .imgCheck {
        padding-left: 10px;
    }
     .PTAOTA{        
        width: 100%;
        padding-left: 10px;
    } 
    .PTAOTAMinutes{        
        width: 10%;        
        text-align:right !important;
    }  
    .PTAOTADescription{        
        width: 90%;
        text-align:left !important;
    }
</style>

 <div id="divPTAOTAVestibularAssitant" runat="server" class="divPTAOTASection" visible="true">
    <span id="spanPTAOTAAssitant" runat="server"><%= PTAOTAAssitantLabel %></span>       
    <asp:Repeater runat="server"  ID="rptVestibularCpt4CodeGroupAssistant" OnItemDataBound="rptVestibularCpt4CodeGroupAssistant_OnItemDataBound">
        <HeaderTemplate>
            <table class="PTAOTA">
                <thead>
                    <tr>
                        <th class="PTAOTADescription"><%= PTAOTADescriptionHeader %></th>
                        <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                    </tr>
                </thead>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <asp:Label ID="lblVestibularCpt4CodeGroupAssistantCPT4Description" runat="server"></asp:Label>
                </td>
                <td style="text-align: center; float: right;">
                    <asp:Label ID="lblVestibularCpt4CodeGroupAssistantNumberOfMinutes" runat="server"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>        
</div>
    <div id="divPTAOTAVestibular" runat="server" class="divPTAOTASection" visible="true">
    <span id="spnPTAOTAVestibular" runat="server"><%= PTAOTALabel %></span>        
    <asp:Repeater runat="server" ID="rptVestibularCpt4CodeGroup" OnItemDataBound="rptVestibularCpt4CodeGroup_OnItemDataBound">
        <HeaderTemplate>
            <table class="PTAOTA">
                <thead>
                    <tr>
                        <th class="PTAOTADescription"><%= PTAOTADescriptionHeader %></th>
                        <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                    </tr>
                </thead>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <asp:Label ID="lblVestibularCpt4CodeGroupCPT4Description" runat="server"></asp:Label>
                </td>
                <td style="text-align: center; float: right;">
                    <asp:Label ID="lblVestibularCpt4CodeGroupNumberOfMinutes" runat="server"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>            
</div>

<span class="bold" id="headerVestibularSymptoms" runat="server">Vestibular Symptoms</span>

<div id="divPrimaryComplaints" runat="server">
    <span><strong>Primary Complaints</strong></span><br />
    <div>
        <table style="width: 100%; margin-bottom: 0; border: none">
            <tr>
                <td>
                    <asp:Label runat="server" ID="lblPrimaryComplaints"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
</div>
<div id="divNatureOfOnset" runat="server">
    <label>
        <span><strong>Nature Of Onset</strong></span><br />
        <asp:Label runat="server" ID="lblNatureOfOnset"></asp:Label>
    </label>
</div>
<div id="divExacerbatingFactors" runat="server">
    <div>
        <span>
            <strong>Exacerbating Factors</strong>
        </span>
    </div>
    <div>
        <table style="width: 100%; margin-bottom: 0; border: none">
            <tr>
                <td>
                    <asp:Label runat="server" ID="lblExacerbatingFactors"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
</div>
<div runat="server" id="divDurationFrequency">
    <table style="width: 100%; margin-bottom: 0; border: none">
        <tr>
            <td id="tdDuration" runat="server">
                <asp:Label runat="server" ID="lblDuration"></asp:Label>
            </td>
            <td id="tdFrequency" runat="server">
                <asp:Label runat="server" ID="lblFrequency"></asp:Label>
            </td>
        </tr>
    </table>
</div>
<div id="divExacerbatingFactorComments" runat="server">
    <label>
        <span><strong>Exacerbating Factor Comments</strong></span><br />
        <asp:Label runat="server" ID="lblExacerbatingFactorComments"></asp:Label>
    </label>
</div>
<div id="divRelievingFactors" runat="server">
    <div>
        <span>
            <strong>Relieving Factors</strong>
        </span>
    </div>
    <div>
        <table style="width: 100%; margin-bottom: 0; margin-top: -3px; border: none">
            <tr>
                <td>
                    <asp:Label runat="server" ID="lblRelievingFactors"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
</div>
<div id="divRelievingFactorsComments" runat="server">
    <label>
        <span><strong>Relieving Factor Comments</strong></span><br />
        <asp:Label runat="server" ID="lblRelievingFactorsComments"></asp:Label>
    </label>
</div>
<div id="divConcurrentComplaints" runat="server">
    <div>
        <span><strong>Concurrent Complaints</strong></span>
    </div>
    <div>
        <table style="margin-bottom: 0; border: none">
            <tbody>
                <tr>
                    <td>
                        <asp:Label runat="server" ID="lblConcurrentComplaints"></asp:Label>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</div>
<div id="divConcurrentComplaintComments" runat="server">
    <label>
        <span><strong>Concurrent Factor Comments</strong></span><br />
        <asp:Label runat="server" ID="lblConcurrentComplaintComments"></asp:Label>
    </label>
</div>

<div id="divSymptomRatingVisualAnalogScales" runat="server">
    <div>
        <span><strong>Symptom Rating Visual Analog Scales</strong></span>
    </div>
    <table style="width: 60%">
        <tr>
            <td id="tdSymptomRatingVertigo" runat="server">Vertigo: &nbsp;
                <asp:Label runat="server" ID="lblSymptomRatingVertigo"></asp:Label>
            </td>
            <td id="tdSymptomRatingDysequilibrium" runat="server">Dysequilibrium: &nbsp;
                <asp:Label runat="server" ID="lblSymptomRatingDysequilibrium"></asp:Label>
            </td>
            <td id="tdSymptomRatingOscillopsia" runat="server">Oscillopsia: &nbsp;
                <asp:Label runat="server" ID="lblSymptomRatingOscillopsia"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div class="oculomotor" runat="server" id="divOculomotor">
    <span class="bold">Oculomotor Function</span>
    <table>
        <tr id="trSpontaneousNystagmusRoomlight" runat="server">
            <td style="width: 300px;">Spontaneous Nystagmus Room Light
            </td>
            <td>
                <asp:Label runat="server" ID="lblSpontaneousNystagmusRoomlight"></asp:Label>
            </td>
        </tr>
        <tr id="trSpontaneousNystagmusSuppress" runat="server">
            <td>Spontaneous Nystagmus Vision Suppressed
            </td>
            <td>
                <asp:Label runat="server" ID="lblSpontaneousNystagmusSuppress"></asp:Label>
            </td>
        </tr>
        <tr id="trGazeHoldingRoomlight" runat="server">
            <td>Gaze Holding Nystagmus Room Light
            </td>
            <td>
                <asp:Label runat="server" ID="lblGazeHoldingRoomlight"></asp:Label>
            </td>
        </tr>
        <tr id="trGazeHoldingNystagmusVisionSupressed" runat="server">
            <td>Gaze Holding Nystagmus Vision Suppressed
            </td>
            <td>
                <asp:Label runat="server" ID="lblGazeHoldingNystagmusVisionSupressed"></asp:Label>
            </td>
        </tr>
    </table>
    <table style="width: 100%;">
        <tr id="trSkewDeviation" runat="server">
            <td style="width: 300px;">Skew Deviation Room Light
            </td>
            <td>
                <asp:Label runat="server" ID="lblSkewDeviation"></asp:Label>
            </td>
        </tr>
        <tr id="trSmoothPursuit" runat="server">
            <td>Smooth Pursuit
            </td>
            <td>
                <asp:Label runat="server" ID="lblSmoothPursuit"></asp:Label>
            </td>
        </tr>
        <tr id="trSaccadesRoomLight" runat="server">
            <td>Saccades Room Light
            </td>
            <td>
                <asp:Label runat="server" ID="lblSaccadesRoomLight"></asp:Label>
            </td>
        </tr>
    </table>
    <table>
        <tr id="trAssessmentMethods" runat="server">
            <td colspan="2">
                <div><b>Vestibular Ocular Reflex:  Assessment Methods</b></div>
            </td>
        </tr>
        <tr id="trHorizontalHeadImpulseTest" runat="server">
            <td style="width: 300px;">Horizontal Head Impulse Test
            </td>
            <td>
                <asp:Label ID="lblHorizontalHeadImpulseTest" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trVerticalHeadImpulseTest" runat="server">
            <td>Vertical Head Impulse Test
            </td>
            <td>
                <asp:Label ID="lblVerticalHeadImpulseTest" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trSnellenChart" runat="server">
            <td>Snellen Chart
            </td>
            <td>
                <asp:Label ID="lblSnellenChart" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trHeadShakingNystagmus" runat="server">
            <td>Head Shaking Nystagmus
            </td>
            <td>
                <asp:Label ID="lblHeadShakingNystagmus" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <table>
        <tr id="trVORCancellation" runat="server">
            <td style="width: 300px;">VOR Cancellation
            </td>
            <td>
                <asp:Label ID="lblVORCancellation" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <table>
        <tr id="trStaticVisualAcuity" runat="server">
            <td colspan="2">
                <div>
                    <b>Static Visual Acuity 20/<asp:Label ID="lblStaticVisualAcuity" runat="server"></asp:Label></b>
                </div>
            </td>
        </tr>
        <tr>
            <td id="tdDynamicVisualAcuityHorizontal" runat="server" style="width: 300px;">
                <div>
                    <b>Dynamic Visual Acuity Horizontal 20/<asp:Label ID="lblDynamicVisualAcuityHorizontal" runat="server"></asp:Label></b>
                </div>
            </td>
            <td id="tdDynamicVisualAcuityVertical" runat="server">
                <div>
                    <b>Dynamic Visual Acuity Vertical 20/<asp:Label ID="lblDynamicVisualAcuityVertical" runat="server"></asp:Label></b>
                </div>
            </td>
        </tr>
        <tr id="trDynamicVisualAcuityActivity" runat="server">
            <td>
                <asp:Label ID="lblDynamicVisualAcuityHorizontalActivity" runat="server"></asp:Label>
            </td>
            <td>
                <asp:Label ID="lblDynamicVisualAcuityVerticalActivity" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trLogMAText" runat="server" visible="false">
            <td colspan="2" style="text-align: center;"><span style="color: darksalmon">(.2 LogMA or less or 2 lines on Snellen Chart or less are normal findings)</span>
            </td>
        </tr>
    </table>
    <table>
        <tr id="trPressureTestinRoomLight" runat="server">
            <td style="width: 300px;">Pressure Test in Room Light
            </td>
            <td>
                <asp:Label ID="lblPressureTestinRoomLight" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trPressureTestwithVisionSuppressed" runat="server">
            <td>Pressure Test with Vision Suppressed
            </td>
            <td>
                <asp:Label ID="lblPressureTestwithVisionSuppressed" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trHyperventilationTestinRoomLight" runat="server">
            <td>Hyperventilation Test in Room Light
            </td>
            <td>
                <asp:Label ID="lblHyperventilationTestinRoomLight" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trHyperventilationTestwithVisionSupressed" runat="server">
            <td>Hyperventilation Test with Vision Suppressed
            </td>
            <td>
                <asp:Label ID="lblHyperventilationTestwithVisionSupressed" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblOcularComments" runat="server">
        <tr>
            <td>
                <b>Oculomotor and Vestibular Ocular Comments</b>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblOcularComments"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblCerviogenicComments" runat="server">
        <tr>
            <td>
                <b>Cervicogenic Assessment</b>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblCervicogenicAssessment"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<span class="bold" id="headerVestibularPositionalTests" runat="server">Vestibular Positonal Tests</span>
<div>
    <table style="width: 100%; margin: 0; border: none;" id="tblOrthostaticHypotension" runat="server">
        <tr>
            <td style="width: 300px">
                Orthostatic Hypotension
            </td>
            <td>
                <asp:Label runat="server" id="lblOrthostaticHypotension"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                (Systolic drop of at least 20 mmHg within 3 minutes of standing and patient is symptomatic)
            </td>
        </tr>
    </table>
    <table style="width: 100%; margin: 0; border: none;" id="tblSupineToStanding" runat="server">
        <tr>
            <td id="tdSupineFiveMinutes" runat="server" style="width: 300px;">
                Supine 5 minutes: BP <asp:Label runat="server" id="lblSupineFiveMinutes"></asp:Label>
            </td>
            <td id="tdSupineToStanding" runat="server">
                Supine to standing: BP <asp:Label runat="server" id="lblSupineToStanding"></asp:Label>
            </td>
        </tr>
        <tr>
            <td></td>
            <td>
                (Within 1-2 minutes of standing)
            </td>
        </tr>
    </table>
</div>
<div id="divVertebralArteryScreen" runat="server">
    <table style="width: 100%; margin: 0; border: none;">
        <tr id="trVertebralArteryScreen" runat="server">
            <td style="width: 300px">
                Vertebral Artery Screen
            </td>
            <td>
                <asp:Label runat="server" id="lblVertebralArteryScreen"></asp:Label>
            </td>
        </tr>
        <tr id="trSharpPurserTest" runat="server">
            <td style="width: 300px">
                Sharp-Purser Test
            </td>
            <td>
                <asp:Label runat="server" id="lblSharpPurserTest"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div id="divDixHallpike" runat="server">
    <table style="width: 100%; margin: 0; border: none;">
        <tr id="trDixHallpikeLeft" runat="server">
            <td style="width: 300px;">
                Dix-Hallpike Left
            </td>
            <td>
                <asp:Label runat="server" id="lblDixHallpikeLeft"></asp:Label>
            </td>
            <td id="tdLeftLatency" runat="server">
                Latency: <asp:Label runat="server" id="lblLeftLatency"></asp:Label>
            </td>
            <td id="tdLeftDuration" runat="server">
                Duration: <asp:Label runat="server" id="lblLeftDuration"></asp:Label>
            </td>
            <td id="tdLeftRebound" runat="server">
                Rebound: <asp:Label runat="server" id="lblLeftRebound"></asp:Label>
            </td>
        </tr>
        <tr id="trNystagmusLeft" runat="server">
            <td style="width: 300px;">
                Nystagmus
            </td>
            <td id="tdLeftTorsional" runat="server">
                <asp:Label runat="server" id="lblLeftTorsional"></asp:Label>
            </td>
            <td id="tdLeftUpbeating" runat="server">
                <asp:Label runat="server" id="lblLeftUpbeating"></asp:Label>
            </td>
            <td id="tdLeftDownbeating" runat="server">
                <asp:Label runat="server" id="lblLeftDownbeating"></asp:Label>
            </td>
        </tr>
        <tr></tr>
        <tr id="trDixhallpikeRight" runat="server">
            <td style="width: 300px;">
                Dix-Hallpike Right
            </td>
            <td>
                <asp:Label runat="server" id="lblDixhallpikeRight"></asp:Label>
            </td>
            <td id="tdRightLatency" runat="server">
                Latency: <asp:Label runat="server" id="lblRightLatency"></asp:Label>
            </td>
            <td id="tdRightDuration" runat="server">
                Duration: <asp:Label runat="server" id="lblRightDuration"></asp:Label>
            </td>
            <td id="tdRightRebound" runat="server">
                Rebound: <asp:Label runat="server" id="lblRightRebound"></asp:Label>
            </td>
        </tr>
        <tr id="trNystagmusRight" runat="server">
            <td style="width: 300px;">
                Nystagmus
            </td>
            <td id="tdRightTorsional" runat="server">
                <asp:Label runat="server" id="lblRightTorsional"></asp:Label>
            </td>
            <td id="tdRightUpbeating" runat="server">
                <asp:Label runat="server" id="lblRightUpbeating"></asp:Label>
            </td>
            <td id="tdRightDownbeating" runat="server">
                 <asp:Label runat="server" id="lblRightDownbeating"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div id="divRollTest" runat="server">
    <table style="width: 100%; margin: 0; border: none;">
        <tr id="trRollTestLeft" runat="server">
            <td style="width: 300px;">
                Roll Test Left
            </td>
            <td>
                 <asp:Label runat="server" id="lblRollTestLeft"></asp:Label>
            </td>
            <td id="tdRollTestLeftGeotropic" runat="server">
                 <asp:Label runat="server" id="lblRollTestLeftGeotropic"></asp:Label>
            </td>
            <td id="tdRollTestLeftDuration" runat="server">
                Duration: <asp:Label ID="lblRollTestLeftDuration" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trRollTestRight" runat="server">
            <td>
                Roll Test Right
            </td>
            <td>
                 <asp:Label runat="server" id="lblRollTestRight"></asp:Label>
            </td>
            <td id="tdRollTestRightGeotropic" runat="server">
                 <asp:Label runat="server" id="lblRollTestRightGeotropic"></asp:Label>
            </td>
            <td id="tdRollTestRightDuration" runat="server">
                Duration: <asp:Label ID="lblRollTestRightDuration" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <table style="width: 100%; margin: 0; border: none;" id="tblAffectedSideTreatment" runat="server">
        <tr>
            <td style="width: 300px;">
                Affected side for treatment
            </td>
            <td>
                 <asp:Label runat="server" id="lblAffectedSideTreatment"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div id="divPositionalTestingComments" runat="server">
    <label>
        <span><strong>Positional Testing Comments</strong></span><br />
        <asp:Label runat="server" ID="lblPositionalTestingComments"></asp:Label>
    </label>
</div>