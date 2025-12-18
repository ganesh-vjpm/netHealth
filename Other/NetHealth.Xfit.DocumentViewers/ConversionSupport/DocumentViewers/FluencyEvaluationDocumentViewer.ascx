<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_FluencyEvaluationDocumentViewer" Codebehind="FluencyEvaluationDocumentViewer.ascx.cs" %>


<style>
    .viewerFluencyEvaluation {
        padding: 5px !important;
    }

        .viewerFluencyEvaluation .contentDiv {
            padding-bottom: 5px !important;
            font-size: 1em !important;
        }

        .viewerFluencyEvaluation .answerDiv {
            padding-top: 5px !important;
            font-size: 1em !important;
        }

        .viewerFluencyEvaluation .headerDiv {
            padding-bottom: 1px !important;
            font-weight: bold !important;
        }

        .viewerFluencyEvaluation .sectionTitleDiv {
            padding-bottom: 10px !important;
            padding-top: 10px !important;
            font-weight: bold !important;
            font-size: 1.2em !important;
        }

        .viewerFluencyEvaluation .subTitle {
            padding-bottom: 10px !important;
            padding-top: 5px !important;
            font-weight: bold !important;
            font-size: 1.1em !important;
        }
</style>

<div id="divFluencyEvaluation" class="viewerFluencyEvaluation" runat="server">
    <div id="divHistoryOfOnset" runat="server" class="contentDiv">
        <div id="divHistoryOfOnsetHdr" class="headerDiv">History of Onset</div>
        <asp:Label ID="lblHistoryOfOnset" runat="server"></asp:Label>
    </div>
    <div id="divPertinentFamilyHistory" runat="server" class="contentDiv">
        <div id="divPertinentFamilyHistoryHdr" class="headerDiv">Pertinent Family History of Fluency Disorders</div>
        <asp:Label ID="lblPertinentFamilyHistory" runat="server"></asp:Label>
    </div>
    <div id="divPreviousTherapyFocus" runat="server" class="contentDiv">
        <div id="divPreviousTherapyFocusHdr" class="headerDiv">Previous Therapy/Focus</div>
        <asp:Label ID="lblPreviousTherapyFocus" runat="server"></asp:Label>
    </div>
    <div id="divConcomitantSpeechLanguage" runat="server" class="contentDiv">
        <div id="divConcomitantSpeechLanguageHdr" class="headerDiv">Concomitant Speech and Language Behaviors/Disorders</div>
        <asp:Label ID="lblConcomitantSpeechLanguage" runat="server"></asp:Label>
    </div>
    <div id="divSpeechSamples" runat="server" class="contentDiv">
        <span id="spnSpeechSamplesHdr" class="headerDiv">Speech Samples Obtained: </span>
        <asp:Label ID="lblSpeechSamples" runat="server"></asp:Label>
    </div>
    <div id="divMeasuresApplied" runat="server" class="contentDiv">
        <span id="spnMeasuresAppliedHdr" class="headerDiv">Measures Applied: </span>
        <asp:Label ID="lblMeasuresApplied" runat="server"></asp:Label>
    </div>
    <div id="divRecordingMethod" runat="server" class="contentDiv">
        <span id="spnRecordingMethodHdr" class="headerDiv">Recording Method: </span>
        <asp:Label ID="lblRecordingMethod" runat="server"></asp:Label>
    </div>
    <div id="divSelfAssessment" runat="server">
        <div id="divSelfAssessmentComment" runat="server" class="contentDiv">
            <div id="divSelfAssessmentHdr" class="headerDiv">Self-Assessment</div>
            <asp:Label ID="lblSelfAssessment" runat="server"></asp:Label>
        </div>
        <div id="divSelfAssessmentSeverity" runat="server" class="contentDiv">
            <span id="spnSelfAssessmentSeverityHdr" class="headerDiv">Self-Assessment Severity Rating: </span>
            <asp:Label ID="lblSelfAssessmentSeverity" runat="server"></asp:Label>
        </div>
    </div>
    <div id="divOtherAssessment" runat="server">
        <div id="divOtherAssessmentComment" runat="server" class="contentDiv">
            <div id="divOtherAssessmentHdr" class="headerDiv" runat="server">Other-Assessment</div>
            <asp:Label ID="lblOtherAssessment" runat="server"></asp:Label>
        </div>
        <div id="divOtherAssessmentSeverity" runat="server" class="contentDiv">
            <span id="spnOtherAssessmentSeverityHdr" class="headerDiv">Other-Assessment Severity Rating: </span>
            <asp:Label ID="lblOtherAssessmentSeverity" runat="server"></asp:Label>
        </div>
    </div>
    <div id="divFluencyCharacteristics" runat="server" class="contentDiv">
        <div id="divFluencyCharacteristicsHdr" class="sectionTitleDiv" runat="server">Fluency Characteristics</div>
        <div id="divFrequency" runat="server" class="contentDiv">
            <span id="spnFrequencyHdr" class="headerDiv">Frequency: </span>
            <asp:Label ID="lblFrequency" runat="server"></asp:Label>
        </div>
        <div id="divDuration" runat="server" class="contentDiv">
            <span id="spnDurationHdr" class="headerDiv">Duration: </span>
            <asp:Label ID="lblDuration" runat="server"></asp:Label>
        </div>
        <div id="divFluencySeverityRating" runat="server" class="contentDiv">
            <span id="spnFluencySeverityRatingHdr" class="headerDiv">Fluency Severity Rating: </span>
            <asp:Label ID="lblFluencySeverityRating" runat="server"></asp:Label>
        </div>
        <div id="divTypesOfDisfluency" runat="server" class="contentDiv">
            <div id="divTypesOfDisfluencyHdr" class="subTitle">Types of Disfluency(ies)</div>
            <div id="divTypical" runat="server" class="contentDiv">
                <span id="spnTypicalHdr" class="headerDiv">Typical: </span>
                <asp:Label ID="lblTypical" runat="server"></asp:Label>
            </div>
            <div id="divAtypical" runat="server" class="contentDiv subDiv">
                <span id="spnAtypicalHdr" class="headerDiv">Atypical: </span>
                <asp:Label ID="lblAtypical" runat="server"></asp:Label>
            </div>
        </div>
        <div id="divSecondaryCharacteristics" runat="server" class="contentDiv">
            <span id="spnSecondaryCharacteristicsHdr" class="headerDiv">Secondary Characteristics: </span>
            <asp:Label ID="lblSecondaryCharacteristics" runat="server"></asp:Label>
        </div>
        <div id="divSpeechNaturalness" runat="server" class="contentDiv">
            <span id="spnSpeechNaturalnessHdr" class="headerDiv">Speech Naturalness: </span>
            <asp:Label ID="lblSpeechNaturalness" runat="server"></asp:Label>
        </div>
        <div id="divExacerbatingContextsFactors" runat="server" class="contentDiv">
            <span id="spnExacerbatingContextsFactorsHdr" class="headerDiv">Exacerbating Contexts/Factors: </span>
            <asp:Label ID="lblExacerbatingContextsFactors" runat="server"></asp:Label>
        </div>
        <div id="divSpeechRate" runat="server" class="contentDiv">
            <span id="spnSpeechRateHdr" class="headerDiv">Speech Rate: </span>
            <asp:Label ID="lblSpeechRate" runat="server"></asp:Label>
        </div>
    </div>
    <div id="divFeelingsAndAttitudes" runat="server">
        <div id="divFeelingsAttitudes" class="sectionTitleDiv">Feelings and Attitudes towards Stuttering</div>
        <div id="divPatient" runat="server" class="contentDiv">
            <div id="divPatientHdr" class="headerDiv">Patient</div>
            <asp:Label ID="lblPatient" runat="server"></asp:Label>
        </div>
        <div id="divFamily" runat="server" class="contentDiv">
            <div id="divFamilyHdr" class="headerDiv">Family</div>
            <asp:Label ID="lblFamily" runat="server"></asp:Label>
        </div>
    </div>
    <div id="divSocialEmotionalImpact" runat="server">
        <span id="spnSocialEmotionalImpactHdr" class="headerDiv">Social and Emotional Impact of Stuttering: </span>
        <asp:Label ID="lblSocialEmotionalImpact" runat="server"></asp:Label>
    </div>
    <div id="divStimulabilityTesting" runat="server">
        <div id="divStimulabilityTestingHdr" class="sectionTitleDiv">Stimulability Testing of Fluency Strategies</div>
        <div id="divContinuousPhonation" runat="server">
            <asp:Label ID="lblContinuousPhonation" runat="server"></asp:Label>
        </div>
        <div id="divGentleOnset" runat="server">
            <asp:Label ID="lblGentleOnset" runat="server"></asp:Label>
        </div>
        <div id="divEasyStarts" runat="server">
            <asp:Label ID="lblEasyStarts" runat="server"></asp:Label>
        </div>
        <div id="divSoundStretching" runat="server">
            <asp:Label ID="lblSoundStretching" runat="server"></asp:Label>
        </div>
        <div id="divLightContacts" runat="server">
            <asp:Label ID="lblLightContacts" runat="server"></asp:Label>
        </div>
        <div id="divPausingChunkingPhrasing" runat="server">
            <asp:Label ID="lblPausingChunkingPhrasing" runat="server"></asp:Label>
        </div>
        <div id="divManagementOfFearAvoidance" runat="server">
            <asp:Label ID="lblManagementOfFearAvoidance" runat="server"></asp:Label>
        </div>
        <div id="divPreparatorySet" runat="server">
            <asp:Label ID="lblPreparatorySet" runat="server"></asp:Label>
        </div>
        <div id="divCancellation" runat="server">
            <asp:Label ID="lblCancellation" runat="server"></asp:Label>
        </div>
        <div id="divPullout" runat="server">
            <asp:Label ID="lblPullout" runat="server"></asp:Label>
        </div>
        <div id="divBreathingTechniques" runat="server">
            <asp:Label ID="lblBreathingTechniques" runat="server"></asp:Label>
        </div>
        <div id="divRateControl" runat="server">
            <asp:Label ID="lblRateControl" runat="server"></asp:Label>
        </div>
    </div>
</div>
