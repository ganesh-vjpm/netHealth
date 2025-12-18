using System.Linq;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_PerceptualAnalysisOfVoiceDocumentViewer : DocumentViewer<PerceptualAnalysisOfVoiceDocument>
{
    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    private void BindLabels()
    {
        lblVocalTasks.Text = string.Join(", ", Document.VocalTasks.Select(x => x.Text).ToList());

        lblRoughnessDetails.Text = Formatting.CheckboxAnswers(
            Document.RoughnessQualityIndicator.HasValue, getQualityIndicatorText(Document.RoughnessQualityIndicator),
            Document.RoughnessSeverityRating.HasValue, getSeverityRatingsText(Document.RoughnessSeverityRating)
            );
        lblRoughnessComments.Text = getCleanComments(Document.RoughnessComments);

        lblBreathinessDetails.Text = Formatting.CheckboxAnswers(
            Document.BreathinessQualityIndicator.HasValue, getQualityIndicatorText(Document.BreathinessQualityIndicator),
            Document.BreathinessSeverityRating.HasValue, getSeverityRatingsText(Document.BreathinessSeverityRating)
            );
        lblBreathinessComments.Text = getCleanComments(Document.BreathinessComments);

        lblStrainDetails.Text = Formatting.CheckboxAnswers(
            Document.StrainQualityIndicator.HasValue, getQualityIndicatorText(Document.StrainQualityIndicator),
            Document.StrainSeverityRating.HasValue, getSeverityRatingsText(Document.StrainSeverityRating)
            );
        lblStrainComments.Text = getCleanComments(Document.StrainComments);

        lblPitchDetails.Text = Formatting.CheckboxAnswers(
            Document.PitchQualityIndicator.HasValue, getQualityIndicatorText(Document.PitchQualityIndicator),
            Document.PitchSeverityRating.HasValue, getSeverityRatingsText(Document.PitchSeverityRating),
            Document.PitchFalsetto, "Falsetto",
            Document.PitchGlotallFry, "Glottal fry",
            Document.PitchTremor, "Tremor",
            Document.PitchModulationDifficulty, "Modulation difficulty"
            );
        lblPitchComments.Text = getCleanComments(Document.PitchComments);

        lblLoudnessDetails.Text = Formatting.CheckboxAnswers(
            Document.LoudnessQualityIndicator.HasValue, getQualityIndicatorText(Document.LoudnessQualityIndicator),
            Document.LoudnessSeverityRating.HasValue, getSeverityRatingsText(Document.LoudnessSeverityRating),
            Document.LoudnessHypophonic, "Hypophonic",
            Document.LoudnessExcessiveLoudness, "Excessive loudness",
            Document.LoudnessModulationDifficulty, "Modulation difficulty"
            );
        lblLoudnessComments.Text = getCleanComments(Document.LoudnessComments);

        lblResonanceDetails.Text = Formatting.CheckboxAnswers(
            Document.ResonanceQualityIndicator.HasValue, getQualityIndicatorText(Document.ResonanceQualityIndicator),
            Document.ResonanceSeverityRating.HasValue, getSeverityRatingsText(Document.ResonanceSeverityRating),
            Document.ResonanceHyponasal, "Hyponasal",
            Document.ResonanceHypernasal, "Hypernasal",
            Document.ResonanceMixedNasality, "Mixed nasality",
            Document.ResonanceNasalEmission, "Nasal emission",
            Document.ResonanceNasalTurbulence, "Nasal turbulence",
            Document.ResonanceCompensatoryArticulationErrors, "Compensatory articulation errors",
            Document.ResonanceCulDeSacResonance, "Cul de Sac Resonance"
            );
        lblResonanceComments.Text = getCleanComments(Document.ResonanceComments);

        lblVoicingDetails.Text = Formatting.CheckboxAnswers(
            Document.VoicingQualityIndicator.HasValue, getQualityIndicatorText(Document.VoicingQualityIndicator),
            Document.VoicingSeverityRating.HasValue, getSeverityRatingsText(Document.VoicingSeverityRating),
            Document.VoicingDelayedOnset, "Delayed Onset",
            Document.VoicingWetGurgly, "Wet/Gurgly",
            Document.VoicingPhonationBreaks, "Phonation Breaks",
            Document.VoicingDiplophonia, "Diplophonia",
            Document.VoicingVocalDecay, "Vocal Decay"
            );
        lblVoicingComments.Text = getCleanComments(Document.VoicingComments);

        lblOverallDetails.Text = Formatting.CheckboxAnswers(
            Document.OverallQualityIndicator.HasValue, getQualityIndicatorText(Document.OverallQualityIndicator),
            Document.OverallSeverityRating.HasValue, getSeverityRatingsText(Document.OverallSeverityRating)
            );
        lblOverallComments.Text = getCleanComments(Document.OverallComments);

        lblPerceptualAnalysisOfVoiceComments.Text = getCleanComments(Document.PerceptualAnalysisOfVoiceComments);
    }

    private void HideAnswers()
    {
        divAudioRecordingCaptured.Visible = Document.AudioRecordingCaptured == true;

        divPatientIsAphonic.Visible = Document.PatientAphonic == true;

        divVocalTasks.Visible = lblVocalTasks.Text.HasValue();

        divRoughness.Visible = lblRoughnessDetails.Text.HasValue();
        spnRoughnessComments.Visible = lblRoughnessComments.Text.HasValue();

        divBreathiness.Visible = lblBreathinessDetails.Text.HasValue();
        spnBreathinessComments.Visible = lblBreathinessComments.Text.HasValue();

        divStrain.Visible = lblStrainDetails.Text.HasValue();
        spnStrainComments.Visible = lblStrainComments.Text.HasValue();

        divPitch.Visible = lblPitchDetails.Text.HasValue();
        spnPitchComments.Visible = lblPitchComments.Text.HasValue();

        divLoudness.Visible = lblLoudnessDetails.Text.HasValue();
        spnLoudnessComments.Visible = lblLoudnessComments.Text.HasValue();

        divResonance.Visible = lblResonanceDetails.Text.HasValue();
        spnResonanceComments.Visible = lblResonanceComments.Text.HasValue();

        divVoicing.Visible = lblVoicingDetails.Text.HasValue();
        spnVoicingComments.Visible = lblVoicingComments.Text.HasValue();

        divOverall.Visible = lblOverallDetails.Text.HasValue();
        spnOverallComments.Visible = lblOverallComments.Text.HasValue();

        divQualityIndicators.Visible = divRoughness.Visible ||
                                       divBreathiness.Visible ||
                                       divStrain.Visible ||
                                       divPitch.Visible ||
                                       divLoudness.Visible ||
                                       divResonance.Visible ||
                                       divVoicing.Visible ||
                                       divOverall.Visible;

        divPerceptualAnalysisOfVoiceComments.Visible = lblPerceptualAnalysisOfVoiceComments.Text.HasValue();
    }

    private string getQualityIndicatorText(int? value)
    {
        var text = string.Empty;
        switch (value)
        {
            case 1:
                text = "No deviation";
                break;
            case 2:
                text = "Consistent";
                break;
            case 3:
                text = "Intermittent";
                break;
        }

        return text;
    }

    private string getSeverityRatingsText(int? value)
    {
        var text = string.Empty;
        switch (value)
        {
            case 1:
                text = "Mild";
                break;
            case 2:
                text = "Mild to Moderate";
                break;
            case 3:
                text = "Moderate";
                break;
            case 4:
                text = "Moderate to Severe";
                break;
            case 5:
                text = "Severe";
                break;
        }

        return text;
    }

    private string getCleanComments(string comments)
    {
        return comments.HasValue() ? Formatting.ReplaceLineBreaksForHTML(comments).Sanitize() : string.Empty;
    }
}