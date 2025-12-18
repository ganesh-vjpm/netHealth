using System;
using System.Linq;
using System.Text;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using System.Web.UI.HtmlControls;


public partial class DocumentViewers_FluencyEvaluationDocumentViewer : DocumentViewer<FluencyEvaluationDocument>
{

    #region overrides

    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        lblSpeechSamples.Text = string.Join(", ", Document.SpeechSamplesObtained.Select(f => f.OptionText.Sanitize()).ToList());
        
        lblHistoryOfOnset.Text = Formatting.ReplaceLineBreaksForHTML(Document.HistoryOfOnset).Sanitize();
        lblPertinentFamilyHistory.Text = Formatting.ReplaceLineBreaksForHTML(Document.PertinentFamilyHistory).Sanitize();
        lblPreviousTherapyFocus.Text = Formatting.ReplaceLineBreaksForHTML(Document.PreviousTherapyFocus).Sanitize();
        lblConcomitantSpeechLanguage.Text = Formatting.ReplaceLineBreaksForHTML(Document.ConcomitantSpeechLanguage).Sanitize();

        lblMeasuresApplied.Text = string.Join(", ", Document.MeasuresApplied.Select((f) => {
            f.OptionText.Sanitize();
            if (f.OptionText.Equals("Formal") && Document.FormalText.HasValue())
                f.OptionText += "(" + Document.FormalText.Sanitize() + ")";
            return f.OptionText;
        }).ToList());

        lblRecordingMethod.Text = Formatting.CheckboxAnswers(Document.RecordingAudio, "Audio", Document.RecordingVisual, "Visual");

        lblSelfAssessment.Text = Formatting.ReplaceLineBreaksForHTML(Document.SelfAssessment).Sanitize();
        lblSelfAssessmentSeverity.Text = Document.SelfAssessmentSeverityRating;

        lblOtherAssessment.Text = Formatting.ReplaceLineBreaksForHTML(Document.OtherAssessment).Sanitize();
        lblOtherAssessmentSeverity.Text = Document.OtherAssessmentSeverityRating;

        lblFrequency.Text = Document.Frequency.Sanitize();
        lblDuration.Text = Document.Duration.Sanitize();
        lblFluencySeverityRating.Text = Document.FluencySeverityRating.Sanitize();

        lblTypical.Text = string.Join(", ", Document.DisfluencyTypical.Select(f => f.OptionText.Sanitize()).ToList());

        lblAtypical.Text = string.Join(", ", Document.DisfluencyAtypical.Select(f => f.OptionText.Sanitize()).ToList());

        lblSecondaryCharacteristics.Text = string.Join(", ", Document.SecondaryCharacteristics.Select(f => f.OptionText.Sanitize()).ToList());

        lblSpeechNaturalness.Text = Document.SpeechNaturalness.Sanitize();

        lblExacerbatingContextsFactors.Text = string.Join(", ", Document.ExacerbatingContextsFactors.Select(f => f.OptionText.Sanitize()).ToList());

        lblSpeechRate.Text = Document.SpeechRate.Sanitize();
        lblPatient.Text = Formatting.ReplaceLineBreaksForHTML(Document.Patient).Sanitize();
        lblFamily.Text = Formatting.ReplaceLineBreaksForHTML(Document.Family).Sanitize();

        lblSocialEmotionalImpact.Text = string.Join(", ", Document.SocialEmotionalImpactStuttering.Select(f => f.OptionText.Sanitize()).ToList());

        lblContinuousPhonation.Text = GetStimulabilityText("Continuous Phonation: ", Document.ContinuousPhonation, Document.ContinuousPhonationComments);
        lblGentleOnset.Text = GetStimulabilityText("Gentle Onset: ", Document.GentleOnset, Document.GentleOnsetComments);
        lblEasyStarts.Text = GetStimulabilityText("Easy Starts: ", Document.EasyStarts, Document.EasyStartsComments);
        lblSoundStretching.Text = GetStimulabilityText("Sound Stretching: ", Document.SoundStretching, Document.SoundStretchingComments);
        lblLightContacts.Text = GetStimulabilityText("Light Contacts: ", Document.LightContacts, Document.LightContactsComments);
        lblPausingChunkingPhrasing.Text = GetStimulabilityText("Pausing/chunking/phrasing: ", Document.PausingChunkingPhrasing, Document.PausingChunkingPhrasingComments);
        lblManagementOfFearAvoidance.Text = GetStimulabilityText("Management of fear/avoidance: ", Document.FearAvoidance, Document.FearAvoidanceComments);
        lblPreparatorySet.Text = GetStimulabilityText("Preparatory set: ", Document.PreparatorySet, Document.PreparatorySetComments);
        lblCancellation.Text = GetStimulabilityText("Cancellation: ", Document.Cancellation, Document.CancellationComments);
        lblPullout.Text = GetStimulabilityText("Pull-out: ", Document.PullOut, Document.PullOutComments);
        lblBreathingTechniques.Text = GetStimulabilityText("Breathing Techniques: ", Document.BreathingTechniques, Document.BreathingTechniquesComments);
        lblRateControl.Text = GetStimulabilityText("Rate control: ", Document.RateControl, Document.RateControlComments);
    
    }

    private string GetStimulabilityText(string label, string change, string comments) 
    { 
        if(change.HasValue() || comments.HasValue()) 
        {
            string stimulabilityText = (label + change + ", " + comments);
            return stimulabilityText.Trim(new char[] { ',', ' ' });
        }
        else
            return "";
    }

    private void HideAnswers()
    {        
        divHistoryOfOnset.Visible = lblHistoryOfOnset.Text.HasValue();
        divPertinentFamilyHistory.Visible = lblPertinentFamilyHistory.Text.HasValue();
        divPreviousTherapyFocus.Visible = lblPreviousTherapyFocus.Text.HasValue();
        divConcomitantSpeechLanguage.Visible = lblConcomitantSpeechLanguage.Text.HasValue();

        divSpeechSamples.Visible = lblSpeechSamples.Text.HasValue();
        divMeasuresApplied.Visible = lblMeasuresApplied.Text.HasValue();

        divRecordingMethod.Visible = lblRecordingMethod.Text.HasValue();

        divSelfAssessmentComment.Visible = lblSelfAssessment.Text.HasValue();
        divSelfAssessmentSeverity.Visible = lblSelfAssessmentSeverity.Text.HasValue();
        divSelfAssessment.Visible = divSelfAssessmentComment.Visible || divSelfAssessmentSeverity.Visible;

        divOtherAssessmentComment.Visible = lblOtherAssessment.Text.HasValue();
        divOtherAssessmentSeverity.Visible = lblOtherAssessmentSeverity.Text.HasValue();
        divOtherAssessment.Visible = divOtherAssessmentComment.Visible || divOtherAssessmentSeverity.Visible;

        divFrequency.Visible = lblFrequency.Text.HasValue();
        divDuration.Visible = lblDuration.Text.HasValue();
        divFluencySeverityRating.Visible = lblFluencySeverityRating.Text.HasValue();

        divTypical.Visible = lblTypical.Text.HasValue();
        divAtypical.Visible = lblAtypical.Text.HasValue();
        divTypesOfDisfluency.Visible = divTypical.Visible || divAtypical.Visible;

        divSecondaryCharacteristics.Visible = lblSecondaryCharacteristics.Text.HasValue();

        divSpeechNaturalness.Visible = lblSpeechNaturalness.Text.HasValue();

        divExacerbatingContextsFactors.Visible = lblExacerbatingContextsFactors.Text.HasValue();

        divSpeechRate.Visible = lblSpeechRate.Text.HasValue();

        divFluencyCharacteristics.Visible =
            divFrequency.Visible ||
            divDuration.Visible ||
            divFluencySeverityRating.Visible ||
            divTypesOfDisfluency.Visible ||
            divSecondaryCharacteristics.Visible ||
            divSpeechNaturalness.Visible ||
            divExacerbatingContextsFactors.Visible ||
            divSpeechRate.Visible;

        divPatient.Visible = lblPatient.Text.HasValue();
        divFamily.Visible = lblFamily.Text.HasValue();
        divFeelingsAndAttitudes.Visible = divPatient.Visible || divFamily.Visible;

        divSocialEmotionalImpact.Visible = lblSocialEmotionalImpact.Text.HasValue();

        divContinuousPhonation.Visible = lblContinuousPhonation.Text.HasValue();
        divGentleOnset.Visible = lblGentleOnset.Text.HasValue();
        divEasyStarts.Visible = lblEasyStarts.Text.HasValue();
        divSoundStretching.Visible = lblSoundStretching.Text.HasValue();
        divLightContacts.Visible = lblLightContacts.Text.HasValue();
        divPausingChunkingPhrasing.Visible = lblPausingChunkingPhrasing.Text.HasValue();
        divManagementOfFearAvoidance.Visible = lblManagementOfFearAvoidance.Text.HasValue();
        divPreparatorySet.Visible = lblPreparatorySet.Text.HasValue();
        divCancellation.Visible = lblCancellation.Text.HasValue();
        divPullout.Visible = lblPullout.Text.HasValue();
        divBreathingTechniques.Visible = lblBreathingTechniques.Text.HasValue();
        divRateControl.Visible = lblRateControl.Text.HasValue();
        divStimulabilityTesting.Visible = 
            divContinuousPhonation.Visible ||
            divGentleOnset.Visible ||
            divEasyStarts.Visible ||
            divSoundStretching.Visible ||
            divLightContacts.Visible ||
            divPausingChunkingPhrasing.Visible ||
            divManagementOfFearAvoidance.Visible ||
            divPreparatorySet.Visible ||
            divCancellation.Visible ||
            divPullout.Visible ||
            divBreathingTechniques.Visible ||
            divRateControl.Visible;
        
         
    }

#endregion
}