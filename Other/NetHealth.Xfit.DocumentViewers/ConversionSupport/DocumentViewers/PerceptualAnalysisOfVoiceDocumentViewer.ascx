<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PerceptualAnalysisOfVoiceDocumentViewer" Codebehind="PerceptualAnalysisOfVoiceDocumentViewer.ascx.cs" %>

<div id="divAudioRecordingCaptured" runat="server">
    <span class="bold">Audio Recording Captured</span>
</div>

<div id="divPatientIsAphonic" runat="server">
    <span class="bold">Patient is Aphonic</span>
</div>

<div id="divVocalTasks" runat="server">
    <span class="bold">Vocal Tasks:</span>
    <asp:Label runat="server" ID="lblVocalTasks"></asp:Label>
</div>

<div id="divQualityIndicators" runat="server">
    <span class="bold">Quality Indicators</span>

    <div id="divRoughness" runat="server">
        <asp:Label runat="server" ID="lblRoughness"><span class="bold">Roughness</span> (Perceived Irregularity in the Voice Source): </asp:Label>
        <asp:Label runat="server" ID="lblRoughnessDetails"></asp:Label><br />
        <span id="spnRoughnessComments" runat="server"><span class="bold">Roughness Comments:</span> <asp:Label runat="server" ID="lblRoughnessComments"></asp:Label></span>
    </div>

    <div id="divBreathiness" runat="server">
        <asp:Label runat="server" ID="lblBreathiness"><span class="bold">Breathiness</span> (Audible Air Escape in the Voice): </asp:Label>
        <asp:Label runat="server" ID="lblBreathinessDetails"></asp:Label><br />
        <span id="spnBreathinessComments" runat="server"><span class="bold">Breathiness Comments:</span> <asp:Label runat="server" ID="lblBreathinessComments"></asp:Label></span>
    </div>

    <div id="divStrain" runat="server">
        <asp:Label runat="server" ID="lblStrain"><span class="bold">Strain</span> (Perceived excessive vocal effort): </asp:Label>
        <asp:Label runat="server" ID="lblStrainDetails"></asp:Label><br />
        <span id="spnStrainComments" runat="server"><span class="bold">Strain Comments:</span> <asp:Label runat="server" ID="lblStrainComments"></asp:Label></span>
    </div>

    <div id="divPitch" runat="server">
        <asp:Label runat="server" ID="lblPitch"><span class="bold">Pitch</span> (Perceptual correlate of fundamental frequency): </asp:Label> 
        <asp:Label runat="server" ID="lblPitchDetails"></asp:Label><br />
        <span id="spnPitchComments" runat="server"><span class="bold">Pitch Comments:</span> <asp:Label runat="server" ID="lblPitchComments"></asp:Label></span>
    </div>

    <div id="divLoudness" runat="server">
        <asp:Label runat="server" ID="lblLoudness"><span class="bold">Loudness</span> (Perceptual correlate of sound intensity): </asp:Label>
        <asp:Label runat="server" ID="lblLoudnessDetails"></asp:Label><br />
        <span id="spnLoudnessComments" runat="server"><span class="bold">Loudness Comments:</span> <asp:Label runat="server" ID="lblLoudnessComments"></asp:Label></span>
    </div>

    <div id="divResonance" runat="server">
        <asp:Label runat="server" ID="lblResonance"><span class="bold">Resonance</span> (Perception of nasality): </asp:Label>
        <asp:Label runat="server" ID="lblResonanceDetails"></asp:Label><br />
        <span id="spnResonanceComments" runat="server"><span class="bold">Resonance Comments:</span> <asp:Label runat="server" ID="lblResonanceComments"></asp:Label></span>
    </div>

    <div id="divVoicing" runat="server">
        <asp:Label runat="server" ID="lblVoicing"><span class="bold">Voicing</span> (Glottal contact): </asp:Label>
        <asp:Label runat="server" ID="lblVoicingDetails"></asp:Label><br />
        <span id="spnVoicingComments" runat="server"><span class="bold">Voicing Comments:</span> <asp:Label runat="server" ID="lblVoicingComments"></asp:Label></span>
    </div>

    <div id="divOverall" runat="server">
        <asp:Label runat="server" ID="lblOverall"><span class="bold">Overall Severity</span></asp:Label>
        <asp:Label runat="server" ID="lblOverallDetails"></asp:Label><br />
        <span id="spnOverallComments" runat="server"><span class="bold">Overall Severity Comments:</span> <asp:Label runat="server" ID="lblOverallComments"></asp:Label></span>
    </div>

</div>

<div id="divPerceptualAnalysisOfVoiceComments" runat="server">
    <span class="bold">Perceptual Analysis Of Voice Comments</span><br />
    <asp:Label runat="server" ID="lblPerceptualAnalysisOfVoiceComments"></asp:Label>
</div>