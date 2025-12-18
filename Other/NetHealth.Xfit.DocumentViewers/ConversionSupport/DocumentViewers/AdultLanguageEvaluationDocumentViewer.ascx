<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_AdultLanguageEvaluationDocumentViewer" Codebehind="AdultLanguageEvaluationDocumentViewer.ascx.cs" %>
<style>
    .adultLanguageEvalDivider {
        margin-top: 10px;
        margin-bottom: 10px;
        height: 3px;
        background-color: black;
    }
</style>

<div id="divExpressiveLanguage" runat="server">
    <h3>Expressive Language</h3>

    <div id="divVerbalExpression" runat="server">
        <h3 style="font-style: italic;">Verbal Expression</h3>
        <div id="divVerbalRepetition" runat="server" style="margin-top: 5px;">
            <span><strong>Repetition</strong></span><br />
            <span id="spnVerbalRepetition" runat="server"></span>
        </div>
        <div id="divVerbalWordRetrieval" runat="server" style="margin-top: 5px;">
            <span><strong>Word Retrieval</strong></span><br />
            <span id="spnVerbalWordRetrieval" runat="server"></span>
        </div>
        <div id="divVerbalFormulation" runat="server" style="margin-top: 5px;">
            <span><strong>Formulation</strong></span><br />
            <span id="spnVerbalFormulation" runat="server"></span>
        </div>
        <div id="divVerbalOrganization" runat="server" style="margin-top: 5px;">
            <span><strong>Organization</strong></span><br />
            <span id="spnVerbalOrganization" runat="server"></span>
        </div>
        <div id="divVerbalPragmatics" runat="server" style="margin-top: 5px;">
            <span><strong>Pragmatics</strong></span><br />
            <span id="spnVerbalPragmatics" runat="server"></span>
        </div>
        <div id="divVerbalAdditional" runat="server">
            <h3>Additional Characteristics</h3>
            <span id="spnVerbalAdditional" runat="server"></span>
        </div>
        <div id="divVerbalBreakdown" runat="server" style="margin-top: 5px;">
            <span><strong>Point of Breakdown</strong></span><br />
            <span id="spnVerbalBreakdown" runat="server"></span>
        </div>
        <div id="divVerbalParaphasic" runat="server" style="margin-top: 5px;">
            <span><strong>Paraphasic Errors</strong></span><br />
            <span id="spnVerbalParaphasic" runat="server"></span>
        </div>
        <div id="divVerbalAwareness" runat="server" style="margin-top: 5px;">
            <span><strong>Error Awareness/Self-Monitoring</strong></span><br />
            <span id="spnVerbalAwareness" runat="server"></span>
        </div>
        <div id="divVerbalInterference" runat="server" style="margin-top: 5px;">
            <span><strong>Cognitive Interference</strong></span><br />
            <span id="spnVerbalInterference" runat="server"></span>
        </div>
        <div id="divVerbalCues" runat="server" style="margin-top: 5px;">
            <span><strong>Cues that Facilitate Performance</strong></span><br />
            <span id="spnVerbalCues" runat="server"></span>
        </div>
        <div id="divVerbalEffectiveness" runat="server" style="margin-top: 5px;">
            <span><strong>Overall Communicative Effectiveness</strong></span><br />
            <span id="spnVerbalEffectiveness" runat="server"></span>
        </div>

        <div id="divVerbalExpressionComments" runat="server" style="margin-top: 5px;">
            <span><strong>Verbal Expression Comments</strong></span><br />
            <span id="spnVerbalExpressionComments" runat="server"></span>
        </div>
    </div>
    <div id="divWrittenExpression" runat="server">
        <h3 style="font-style: italic;">Written Expression</h3>
        <div id="divWrittenMechanics" runat="server" style="margin-top: 5px;">
            <span><strong>Mechanics</strong></span><br />
            <span id="spnWrittenMechanics" runat="server"></span>
        </div>
        <div id="divWrittenWordRetrieval" runat="server" style="margin-top: 5px;">
            <span><strong>Word Retrieval</strong></span><br />
            <span id="spnWrittenWordRetrieval" runat="server"></span>
        </div>
        <div id="divWrittenFormulation" runat="server" style="margin-top: 5px;">
            <span><strong>Formulation</strong></span><br />
            <span id="spnWrittenFormulation" runat="server"></span>
        </div>
        <div id="divWrittenOrganization" runat="server" style="margin-top: 5px;">
            <span><strong>Organization</strong></span><br />
            <span id="spnWrittenOrganization" runat="server"></span>
        </div>
        <div id="divWrittenLegibility" runat="server" style="margin-top: 5px;">
            <span><strong>Legibility</strong></span><br />
            <span id="spnWrittenLegibility" runat="server"></span>
        </div>

        <div id="divWrittenAdditional" runat="server">
            <h3>Additional Characteristics</h3>
        </div>
        <div id="divWrittenBreakdown" runat="server" style="margin-top: 5px;">
            <span><strong>Point of Breakdown</strong></span><br />
            <span id="spnWrittenBreakdown" runat="server"></span>
        </div>
        <div id="divWrittenParaphasic" runat="server" style="margin-top: 5px;">
            <span><strong>Paraphasic Errors</strong></span><br />
            <span id="spnWrittenParaphasic" runat="server"></span>
        </div>
        <div id="divWrittenAwareness" runat="server" style="margin-top: 5px;">
            <span><strong>Error Awareness/Self-Monitoring</strong></span><br />
            <span id="spnWrittenAwareness" runat="server"></span>
        </div>
        <div id="divWrittenInterference" runat="server" style="margin-top: 5px;">
            <span><strong>Cognitive Interference</strong></span><br />
            <span id="spnWrittenInterference" runat="server"></span>
        </div>
        <div id="divWrittenCues" runat="server" style="margin-top: 5px;">
            <span><strong>Cues that Facilitate Performance</strong></span><br />
            <span id="spnWrittenCues" runat="server"></span>
        </div>
        <div id="divWrittenEffectiveness" runat="server" style="margin-top: 5px;">
            <span><strong>Overall Communicative Effectiveness</strong></span><br />
            <span id="spnWrittenEffectiveness" runat="server"></span>
        </div>

        <div id="divWrittenExpressionComments" runat="server" style="margin-top: 5px;">
            <span><strong>Written Expression Comments</strong></span><br />
            <span id="spnWrittenExpressionComments" runat="server"></span>
        </div>
    </div>

    <hr class="adultLanguageEvalDivider" />
</div>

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

    <hr class="adultLanguageEvalDivider" />
</div>

<div id="divReceptiveLanguage" runat="server">
    <h3>Receptive Language</h3>

    <div id="divAuditoryProcessing" runat="server">
        <h3 style="font-style: italic;">Auditory Processing</h3>
        <div id="divAuditorySpeed" runat="server" style="margin-top: 5px;">
            <span><strong>Speed</strong></span><br />
            <span id="spnAuditorySpeed" runat="server"></span>
        </div>
        <div id="divAuditoryCapacity" runat="server" style="margin-top: 5px;">
            <span><strong>Capacity</strong></span><br />
            <span id="spnAuditoryCapacity" runat="server"></span>
        </div>
        <div id="divAuditoryBreakdown" runat="server" style="margin-top: 5px;">
            <span><strong>Point of Breakdown</strong></span><br />
            <span id="spnAuditoryBreakdown" runat="server"></span>
        </div>
        <div id="divAuditoryAwareness" runat="server" style="margin-top: 5px;">
            <span><strong>Error Awareness/Self-Monitoring</strong></span><br />
            <span id="spnAuditoryAwareness" runat="server"></span>
        </div>
        <div id="divAuditoryInterference" runat="server" style="margin-top: 5px;">
            <span><strong>Cognitive Interference</strong></span><br />
            <span id="spnAuditoryInterference" runat="server"></span>
        </div>
        <div id="divAuditoryCues" runat="server" style="margin-top: 5px;">
            <span><strong>Cues that Facilitate Performance</strong></span><br />
            <span id="spnAuditoryCues" runat="server"></span>
        </div>

        <div id="divAuditoryProcessingComments" runat="server" style="margin-top: 5px;">
            <span><strong>Auditory Processing Comments</strong></span><br />
            <span id="spnAuditoryProcessingComments" runat="server"></span>
        </div>
    </div>
    <div id="divReadingComprehension" runat="server">
        <h3 style="font-style: italic;">Reading Comprehension</h3>
        <div id="divReadingRate" runat="server" style="margin-top: 5px;">
            <span><strong>Reading Rate</strong></span><br />
            <span id="spnReadingRate" runat="server"></span>
        </div>
        <div id="divReadingCapacity" runat="server" style="margin-top: 5px;">
            <span><strong>Capacity</strong></span><br />
            <span id="spnReadingCapacity" runat="server"></span>
        </div>
        <div id="divReadingBreakdown" runat="server" style="margin-top: 5px;">
            <span><strong>Point of Breakdown</strong></span><br />
            <span id="spnReadingBreakdown" runat="server"></span>
        </div>
        <div id="divReadingAwareness" runat="server" style="margin-top: 5px;">
            <span><strong>Error Awareness/Self-Monitoring</strong></span><br />
            <span id="spnReadingAwareness" runat="server"></span>
        </div>
        <div id="divReadingInterference" runat="server" style="margin-top: 5px;">
            <span><strong>Cognitive Interference</strong></span><br />
            <span id="spnReadingInterference" runat="server"></span>
        </div>
        <div id="divReadingCues" runat="server" style="margin-top: 5px;">
            <span><strong>Cues that Facilitate Performance</strong></span><br />
            <span id="spnReadingCues" runat="server"></span>
        </div>

        <div id="divReadingComprehensionComments" runat="server" style="margin-top: 5px;">
            <span><strong>Reading Comprehension Comments</strong></span><br />
            <span id="spnReadingComprehensionComments" runat="server"></span>
        </div>
    </div>
</div>


