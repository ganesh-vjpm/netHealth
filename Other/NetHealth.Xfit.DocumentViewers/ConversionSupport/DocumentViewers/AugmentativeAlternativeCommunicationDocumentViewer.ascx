<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_AugmentativeAlternativeCommunicationDocumentViewer" Codebehind="AugmentativeAlternativeCommunicationDocumentViewer.ascx.cs" %>

<div id="divAugmentative" runat="server">
    <h3>Augmentative and Alternative Communication</h3>

    <div id="divNoTech" runat="server">
        <h3 style="font-style: italic;">No Tech</h3>

        <div id="divNoTechGestures" runat="server" style="margin-top: 5px;">
            <span><strong>Gestures</strong></span><br />
            <span id="spnNoTechGestures" runat="server"></span>
        </div>
        <div id="divNoTechSignLanguage" runat="server" style="margin-top: 5px;">
            <span><strong>Sign Language</strong></span><br />
            <span id="spnNoTechSignLanguage" runat="server"></span>
        </div>
        <div id="divNoTechEyeGaze" runat="server" style="margin-top: 5px;">
            <span><strong>Eye Gaze</strong></span><br />
            <span id="spnNoTechEyeGaze" runat="server"></span>
        </div>
        <div id="divNoTechOther" runat="server" style="margin-top: 5px;">
            <strong><span id="spnNoTechOtherLabel" runat="server"></span></strong><br />
            <span id="spnNoTechOther" runat="server"></span>
        </div>
    </div>
    <div id="divLowTech" runat="server">
        <h3 style="font-style: italic;">Low Tech</h3>

        <div id="divLowTechDrawing" runat="server" style="margin-top: 5px;">
            <span><strong>Drawing</strong></span><br />
            <span id="spnLowTechDrawing" runat="server"></span>
        </div>
        <div id="divLowTechWriting" runat="server" style="margin-top: 5px;">
            <span><strong>Writing</strong></span><br />
            <span id="spnLowTechWriting" runat="server"></span>
        </div>
        <div id="divLowTechAlphabetBoard" runat="server" style="margin-top: 5px;">
            <span><strong>Alphabet Board</strong></span><br />
            <span id="spnLowTechAlphabetBoard" runat="server"></span>
        </div>
        <div id="divLowTechEyeGazeBoard" runat="server" style="margin-top: 5px;">
            <span><strong>Eye Gaze Board</strong></span><br />
            <span id="spnLowTechEyeGazeBoard" runat="server"></span>
        </div>
        <div id="divLowTechPictureWordSystem" runat="server" style="margin-top: 5px;">
            <span><strong>Picture/Word Communication System</strong></span><br />
            <span id="spnLowTechPictureWordSystem" runat="server"></span>
        </div>
        <div id="divLowTechVisualSchedules" runat="server" style="margin-top: 5px;">
            <span><strong>Visual Schedules</strong></span><br />
            <span id="spnLowTechVisualSchedules" runat="server"></span>
        </div>
        <div id="divLowTechOther" runat="server" style="margin-top: 5px;">
            <strong><span id="spnLowTechOtherLabel" runat="server"></span></strong><br />
            <span id="spnLowTechOther" runat="server"></span>
        </div>
    </div>
    <div id="divHighTech" runat="server">
        <h3 style="font-style: italic;">High Tech</h3>

        <div id="divHighTechVoiceAmplification" runat="server" style="margin-top: 5px;">
            <span><strong>Voice Amplification System</strong></span><br />
            <span id="spnHighTechVoiceAmplification" runat="server"></span>
        </div>
        <div id="divHighTechSimpleVoiceOutput" runat="server" style="margin-top: 5px;">
            <span><strong>Simple Voice Output Device</strong></span><br />
            <span id="spnHighTechSimpleVoiceOutput" runat="server"></span>
        </div>
        <div id="divHighTechSpeechSequencer" runat="server" style="margin-top: 5px;">
            <span><strong>Speech Sequencer Device</strong></span><br />
            <span id="spnHighTechSpeechSequencer" runat="server"></span>
        </div>
        <div id="divHighTechVoiceToText" runat="server" style="margin-top: 5px;">
            <span><strong>Voice to Text Software</strong></span><br />
            <span id="spnHighTechVoiceToText" runat="server"></span>
        </div>
        <div id="divHighTechOther" runat="server" style="margin-top: 5px;">
            <strong><span id="spnHighTechOtherLabel" runat="server"></span></strong><br />
            <span id="spnHighTechOther" runat="server"></span>
        </div>
    </div>

    <div id="divAugmentativeComments" runat="server" style="margin-top: 5px;">
        <span><strong>Augmentative and Alternative Comments</strong></span><br />
        <span id="spnAugmentativeComments" runat="server"></span>
    </div>
</div>