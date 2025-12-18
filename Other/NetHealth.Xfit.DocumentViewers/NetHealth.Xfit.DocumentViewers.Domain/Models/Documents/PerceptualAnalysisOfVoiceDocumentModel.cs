using System.Collections.Generic;
using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PerceptualAnalysisOfVoiceDocumentModel : BaseDocumentModel
    {
        public int? PerceptualAnalysisOfVoiceId { get; set; }
        public bool? AudioRecordingCaptured { get; set; }
        public bool? PatientAphonic { get; set; }
        public List<PerceptualAnalysisOfVoiceOptionModel> VocalTasks { get; set; }
        public int? RoughnessQualityIndicator { get; set; }
        public int? RoughnessSeverityRating { get; set; }
        public string RoughnessComments { get; set; }
        public int? BreathinessQualityIndicator { get; set; }
        public int? BreathinessSeverityRating { get; set; }
        public string BreathinessComments { get; set; }
        public int? StrainQualityIndicator { get; set; }
        public int? StrainSeverityRating { get; set; }
        public string StrainComments { get; set; }
        public int? PitchQualityIndicator { get; set; }
        public int? PitchSeverityRating { get; set; }
        public string PitchComments { get; set; }
        public bool? PitchFalsetto { get; set; }
        public bool? PitchGlotallFry { get; set; }
        public bool? PitchTremor { get; set; }
        public bool? PitchModulationDifficulty { get; set; }
        public int? LoudnessQualityIndicator { get; set; }
        public int? LoudnessSeverityRating { get; set; }
        public string LoudnessComments { get; set; }
        public bool? LoudnessHypophonic { get; set; }
        public bool? LoudnessExcessiveLoudness { get; set; }
        public bool? LoudnessModulationDifficulty { get; set; }
        public int? ResonanceQualityIndicator { get; set; }
        public int? ResonanceSeverityRating { get; set; }
        public string ResonanceComments { get; set; }
        public bool? ResonanceHyponasal { get; set; }
        public bool? ResonanceHypernasal { get; set; }
        public bool? ResonanceMixedNasality { get; set; }
        public bool? ResonanceNasalEmission { get; set; }
        public bool? ResonanceNasalTurbulence { get; set; }
        public bool? ResonanceCompensatoryArticulationErrors { get; set; }
        public bool? ResonanceCulDeSacResonance { get; set; }
        public int? VoicingQualityIndicator { get; set; }
        public int? VoicingSeverityRating { get; set; }
        public string VoicingComments { get; set; }
        public bool? VoicingDelayedOnset { get; set; }
        public bool? VoicingWetGurgly { get; set; }
        public bool? VoicingPhonationBreaks { get; set; }
        public bool? VoicingDiplophonia { get; set; }
        public bool? VoicingVocalDecay { get; set; }
        public int? OverallQualityIndicator { get; set; }
        public int? OverallSeverityRating { get; set; }
        public string OverallComments { get; set; }
        public string PerceptualAnalysisOfVoiceComments { get; set; }

        // Visibility properties  
        public bool HasAudioRecording => AudioRecordingCaptured.HasValue || PatientAphonic.HasValue || VocalTasks?.Any() == true;

        public bool HasRoughnessQuality => RoughnessQualityIndicator.HasValue || RoughnessSeverityRating.HasValue || 
                                           !string.IsNullOrEmpty(RoughnessComments);

        public bool HasBreathinessQuality => BreathinessQualityIndicator.HasValue || BreathinessSeverityRating.HasValue ||
                                             !string.IsNullOrEmpty(BreathinessComments);

        public bool HasStrainQuality => StrainQualityIndicator.HasValue || StrainSeverityRating.HasValue ||
                                        !string.IsNullOrEmpty(StrainComments);

        public bool HasPitchQuality => PitchQualityIndicator.HasValue || PitchSeverityRating.HasValue ||
                                       !string.IsNullOrEmpty(PitchComments) || PitchFalsetto.HasValue || 
                                       PitchGlotallFry.HasValue || PitchTremor.HasValue || PitchModulationDifficulty.HasValue;

        public bool HasLoudnessQuality => LoudnessQualityIndicator.HasValue || LoudnessSeverityRating.HasValue ||
                                          !string.IsNullOrEmpty(LoudnessComments) || LoudnessHypophonic.HasValue ||
                                          LoudnessExcessiveLoudness.HasValue || LoudnessModulationDifficulty.HasValue;

        public bool HasResonanceQuality => ResonanceQualityIndicator.HasValue || ResonanceSeverityRating.HasValue ||
                                           !string.IsNullOrEmpty(ResonanceComments) || ResonanceHyponasal.HasValue ||
                                           ResonanceHypernasal.HasValue || ResonanceMixedNasality.HasValue ||
                                           ResonanceNasalEmission.HasValue || ResonanceNasalTurbulence.HasValue ||
                                           ResonanceCompensatoryArticulationErrors.HasValue || ResonanceCulDeSacResonance.HasValue;

        public bool HasVoicingQuality => VoicingQualityIndicator.HasValue || VoicingSeverityRating.HasValue ||
                                         !string.IsNullOrEmpty(VoicingComments) || VoicingDelayedOnset.HasValue ||
                                         VoicingWetGurgly.HasValue || VoicingPhonationBreaks.HasValue ||
                                         VoicingDiplophonia.HasValue || VoicingVocalDecay.HasValue;

        public bool HasOverallQuality => OverallQualityIndicator.HasValue || OverallSeverityRating.HasValue ||
                                         !string.IsNullOrEmpty(OverallComments);

        public bool HasQualityIndicators => HasRoughnessQuality || HasBreathinessQuality || HasStrainQuality ||
                                            HasPitchQuality || HasLoudnessQuality || HasResonanceQuality ||
                                            HasVoicingQuality || HasOverallQuality;

        public bool HasPitchSubItems => PitchFalsetto == true || PitchGlotallFry == true || 
                                        PitchTremor == true || PitchModulationDifficulty == true;

        public bool HasLoudnessSubItems => LoudnessHypophonic == true || LoudnessExcessiveLoudness == true || 
                                           LoudnessModulationDifficulty == true;

        public bool HasResonanceSubItems => ResonanceHyponasal == true || ResonanceHypernasal == true || 
                                            ResonanceMixedNasality == true || ResonanceNasalEmission == true || 
                                            ResonanceNasalTurbulence == true || ResonanceCompensatoryArticulationErrors == true || 
                                            ResonanceCulDeSacResonance == true;

        public bool HasVoicingSubItems => VoicingDelayedOnset == true || VoicingWetGurgly == true || 
                                          VoicingPhonationBreaks == true || VoicingDiplophonia == true || 
                                          VoicingVocalDecay == true;

        // Helper methods for formatting quality indicators and severity ratings
        public string GetQualityIndicatorText(int? value)
        {
            return value switch
            {
                1 => "No deviation",
                2 => "Consistent",
                3 => "Intermittent",
                _ => string.Empty
            };
        }

        public string GetSeverityRatingText(int? value)
        {
            return value switch
            {
                1 => "Mild",
                2 => "Mild to Moderate",
                3 => "Moderate",
                4 => "Moderate to Severe",
                5 => "Severe",
                _ => string.Empty
            };
        }

        public string GetFormattedQualityAndSeverity(int? qualityIndicator, int? severityRating)
        {
            var qualityText = GetQualityIndicatorText(qualityIndicator);
            var severityText = GetSeverityRatingText(severityRating);

            if (!string.IsNullOrEmpty(qualityText) && !string.IsNullOrEmpty(severityText))
            {
                return $"{qualityText}, {severityText}";
            }
            else if (!string.IsNullOrEmpty(qualityText))
            {
                return qualityText;
            }
            else if (!string.IsNullOrEmpty(severityText))
            {
                return severityText;
            }
            
            return string.Empty;
        }

        // Specific formatted properties for each quality indicator
        public string RoughnessFormattedQualityAndSeverity => GetFormattedQualityAndSeverity(RoughnessQualityIndicator, RoughnessSeverityRating);
        public string BreathinessFormattedQualityAndSeverity => GetFormattedQualityAndSeverity(BreathinessQualityIndicator, BreathinessSeverityRating);
        public string StrainFormattedQualityAndSeverity => GetFormattedQualityAndSeverity(StrainQualityIndicator, StrainSeverityRating);
        public string PitchFormattedQualityAndSeverity => GetFormattedQualityAndSeverity(PitchQualityIndicator, PitchSeverityRating);
        public string LoudnessFormattedQualityAndSeverity => GetFormattedQualityAndSeverity(LoudnessQualityIndicator, LoudnessSeverityRating);
        public string ResonanceFormattedQualityAndSeverity => GetFormattedQualityAndSeverity(ResonanceQualityIndicator, ResonanceSeverityRating);
        public string VoicingFormattedQualityAndSeverity => GetFormattedQualityAndSeverity(VoicingQualityIndicator, VoicingSeverityRating);
        public string OverallFormattedQualityAndSeverity => GetFormattedQualityAndSeverity(OverallQualityIndicator, OverallSeverityRating);

        public PerceptualAnalysisOfVoiceDocumentModel()
        {
            VocalTasks = new List<PerceptualAnalysisOfVoiceOptionModel>();
        }
    }

    public class PerceptualAnalysisOfVoiceOptionModel
    {
        public int? OptionId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? Code { get; set; }
        public string Text { get; set; }
    }
}