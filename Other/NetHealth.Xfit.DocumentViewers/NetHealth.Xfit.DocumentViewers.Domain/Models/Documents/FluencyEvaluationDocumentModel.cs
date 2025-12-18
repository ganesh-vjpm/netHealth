
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class FluencyEvaluationDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Fluency Evaluation ID")]
        public int? FluencyEvaluationId { get; set; }

        [Display(Name = "History of Onset")]
        public string HistoryOfOnset { get; set; }
        [Display(Name = "Pertinent Family History of Fluency Disorders")]
        public string PertinentFamilyHistory { get; set; }
        [Display(Name = "Previous Therapy/Focus")]
        public string PreviousTherapyFocus { get; set; }
        [Display(Name = "Concomitant Speech and Language Behaviors/Disorders")]
        public string ConcomitantSpeechLanguage { get; set; }

        [Display(Name = "Speech Samples Obtained")]
        [UIHint("OptionListBaseModelList")]
        public List<OptionListBaseModel> SpeechSamplesObtained { get; set; }
        [Display(Name = "Measures Applied")]
        [UIHint("OptionListBaseModelList")]
        public List<OptionListBaseModel> MeasuresApplied { get; set; }
        [Display(Name = "Formal Text")]
        public string FormalText { get; set; }
        [Display(Name = "Recording Audio")]
        public bool? RecordingAudio { get; set; }
        [Display(Name = "Recording Visual")]
        public bool? RecordingVisual { get; set; }
        [Display(Name = "Self-Assessment")]
        public string SelfAssessment { get; set; }
        [Display(Name = "Self-Assessment Severity Rating ID")]
        public int? SelfAssessmentSeverityRatingId { get; set; }
        [Display(Name = "Self-Assessment Severity Rating")]
        public string SelfAssessmentSeverityRating { get; set; }
        [Display(Name = "Other-Assessment")]
        public string OtherAssessment { get; set; }
        [Display(Name = "Other-Assessment Severity Rating ID")]
        public int? OtherAssessmentSeverityRatingId { get; set; }
        [Display(Name = "Other-Assessment Severity Rating")]
        public string OtherAssessmentSeverityRating { get; set; }

        [Display(Name = "Frequency")]
        public string Frequency { get; set; }
        [Display(Name = "Duration")]
        public string Duration { get; set; }
        [Display(Name = "Fluency Severity Rating ID")]
        public int? FluencySeverityRatingId { get; set; }
        [Display(Name = "Fluency Severity Rating")]
        public string FluencySeverityRating { get; set; }
        [Display(Name = "Typical Disfluency")]
        [UIHint("OptionListBaseModelList")]
        public List<OptionListBaseModel> DisfluencyTypical { get; set; }
        [Display(Name = "Atypical Disfluency")]
        [UIHint("OptionListBaseModelList")]
        public List<OptionListBaseModel> DisfluencyAtypical { get; set; }
        [Display(Name = "Secondary Characteristics")]
        [UIHint("OptionListBaseModelList")]
        public List<OptionListBaseModel> SecondaryCharacteristics { get; set; }
        [Display(Name = "Speech Naturalness")]
        public string SpeechNaturalness { get; set; }
        [Display(Name = "Exacerbating Contexts/Factors")]
        [UIHint("OptionListBaseModelList")]
        public List<OptionListBaseModel> ExacerbatingContextsFactors { get; set; }
        [Display(Name = "Speech Rate")]
        public string SpeechRate { get; set; }

        [Display(Name = "Patient")]
        public string Patient { get; set; }
        [Display(Name = "Family")]
        public string Family { get; set; }
        [Display(Name = "Social and Emotional Impact of Stuttering")]
        [UIHint("OptionListBaseModelList")]
        public List<OptionListBaseModel> SocialEmotionalImpactStuttering { get; set; }

        [Display(Name = "Continuous Phonation ID")]
        public int? ContinuousPhonationId { get; set; }
        [Display(Name = "Continuous Phonation")]
        public string ContinuousPhonation { get; set; }
        [Display(Name = "Continuous Phonation Comments")]
        public string ContinuousPhonationComments { get; set; }
        [Display(Name = "Gentle Onset ID")]
        public int? GentleOnsetId { get; set; }
        [Display(Name = "Gentle Onset")]
        public string GentleOnset { get; set; }
        [Display(Name = "Gentle Onset Comments")]
        public string GentleOnsetComments { get; set; }
        [Display(Name = "Easy Starts ID")]
        public int? EasyStartsId { get; set; }
        [Display(Name = "Easy Starts")]
        public string EasyStarts { get; set; }
        [Display(Name = "Easy Starts Comments")]
        public string EasyStartsComments { get; set; }
        [Display(Name = "Sound Stretching ID")]
        public int? SoundStretchingId { get; set; }
        [Display(Name = "Sound Stretching")]
        public string SoundStretching { get; set; }
        [Display(Name = "Sound Stretching Comments")]
        public string SoundStretchingComments { get; set; }
        [Display(Name = "Light Contacts ID")]
        public int? LightContactsId { get; set; }
        [Display(Name = "Light Contacts")]
        public string LightContacts { get; set; }
        [Display(Name = "Light Contacts Comments")]
        public string LightContactsComments { get; set; }
        [Display(Name = "Pausing/Chunking/Phrasing ID")]
        public int? PausingChunkingPhrasingId { get; set; }
        [Display(Name = "Pausing/Chunking/Phrasing")]
        public string PausingChunkingPhrasing { get; set; }
        [Display(Name = "Pausing/Chunking/Phrasing Comments")]
        public string PausingChunkingPhrasingComments { get; set; }
        [Display(Name = "Management of Fear/Avoidance ID")]
        public int? FearAvoidanceId { get; set; }
        [Display(Name = "Management of Fear/Avoidance")]
        public string FearAvoidance { get; set; }
        [Display(Name = "Management of Fear/Avoidance Comments")]
        public string FearAvoidanceComments { get; set; }
        [Display(Name = "Preparatory Set ID")]
        public int? PreparatorySetId { get; set; }
        [Display(Name = "Preparatory Set")]
        public string PreparatorySet { get; set; }
        [Display(Name = "Preparatory Set Comments")]
        public string PreparatorySetComments { get; set; }
        [Display(Name = "Cancellation ID")]
        public int? CancellationId { get; set; }
        [Display(Name = "Cancellation")]
        public string Cancellation { get; set; }
        [Display(Name = "Cancellation Comments")]
        public string CancellationComments { get; set; }
        [Display(Name = "Pull-out ID")]
        public int? PullOutId { get; set; }
        [Display(Name = "Pull-out")]
        public string PullOut { get; set; }
        [Display(Name = "Pull-out Comments")]
        public string PullOutComments { get; set; }
        [Display(Name = "Breathing Techniques ID")]
        public int? BreathingTechniquesId { get; set; }
        [Display(Name = "Breathing Techniques")]
        public string BreathingTechniques { get; set; }
        [Display(Name = "Breathing Techniques Comments")]
        public string BreathingTechniquesComments { get; set; }
        [Display(Name = "Rate Control ID")]
        public int? RateControlId { get; set; }
        [Display(Name = "Rate Control")]
        public string RateControl { get; set; }
        [Display(Name = "Rate Control Comments")]
        public string RateControlComments { get; set; }

        // Computed properties for stimulability testing display
        [Display(Name = "Continuous Phonation")]
        public string ContinuousPhonationDisplay => GetStimulabilityText("Continuous Phonation: ", ContinuousPhonation, ContinuousPhonationComments);

        [Display(Name = "Gentle Onset")]
        public string GentleOnsetDisplay => GetStimulabilityText("Gentle Onset: ", GentleOnset, GentleOnsetComments);

        [Display(Name = "Easy Starts")]
        public string EasyStartsDisplay => GetStimulabilityText("Easy Starts: ", EasyStarts, EasyStartsComments);

        [Display(Name = "Sound Stretching")]
        public string SoundStretchingDisplay => GetStimulabilityText("Sound Stretching: ", SoundStretching, SoundStretchingComments);

        [Display(Name = "Light Contacts")]
        public string LightContactsDisplay => GetStimulabilityText("Light Contacts: ", LightContacts, LightContactsComments);

        [Display(Name = "Pausing/Chunking/Phrasing")]
        public string PausingChunkingPhrasingDisplay => GetStimulabilityText("Pausing/chunking/phrasing: ", PausingChunkingPhrasing, PausingChunkingPhrasingComments);

        [Display(Name = "Management of Fear/Avoidance")]
        public string FearAvoidanceDisplay => GetStimulabilityText("Management of fear/avoidance: ", FearAvoidance, FearAvoidanceComments);

        [Display(Name = "Preparatory Set")]
        public string PreparatorySetDisplay => GetStimulabilityText("Preparatory set: ", PreparatorySet, PreparatorySetComments);

        [Display(Name = "Cancellation")]
        public string CancellationDisplay => GetStimulabilityText("Cancellation: ", Cancellation, CancellationComments);

        [Display(Name = "Pull-out")]
        public string PullOutDisplay => GetStimulabilityText("Pull-out: ", PullOut, PullOutComments);

        [Display(Name = "Breathing Techniques")]
        public string BreathingTechniquesDisplay => GetStimulabilityText("Breathing Techniques: ", BreathingTechniques, BreathingTechniquesComments);

        [Display(Name = "Rate Control")]
        public string RateControlDisplay => GetStimulabilityText("Rate control: ", RateControl, RateControlComments);

        // Computed property for Recording Method
        [Display(Name = "Recording Method")]
        public string RecordingMethodDisplay => GetRecordingMethodDisplay();

        // Computed property for MeasuresApplied with FormalText
        [Display(Name = "Measures Applied")]
        public string MeasuresAppliedDisplay => GetMeasuresAppliedDisplay();

        private string GetStimulabilityText(string label, string change, string comments)
        {
            if (!string.IsNullOrWhiteSpace(change) || !string.IsNullOrWhiteSpace(comments))
            {
                string stimulabilityText = (label + change + ", " + comments);
                return stimulabilityText.Trim(new char[] { ',', ' ' });
            }
            return string.Empty;
        }

        private string GetRecordingMethodDisplay()
        {
            var results = new List<string>();
            if (RecordingAudio == true) results.Add("Audio");
            if (RecordingVisual == true) results.Add("Visual");
            return string.Join(", ", results);
        }

        private string GetMeasuresAppliedDisplay()
        {
            if (MeasuresApplied?.Any() != true) return string.Empty;
            
            var results = MeasuresApplied.Select(f =>
            {
                var text = f.OptionText;
                if (text?.Equals("Formal", StringComparison.OrdinalIgnoreCase) == true && !string.IsNullOrWhiteSpace(FormalText))
                {
                    text += "(" + FormalText + ")";
                }
                return text;
            }).Where(t => !string.IsNullOrWhiteSpace(t));
            
            return string.Join(", ", results);
        }

        // Section visibility properties (based on WebForms logic)
        public bool ShouldShowFluencyCharacteristics
        {
            get
            {
                return !string.IsNullOrWhiteSpace(Frequency) ||
                       !string.IsNullOrWhiteSpace(Duration) ||
                       !string.IsNullOrWhiteSpace(FluencySeverityRating) ||
                       (DisfluencyTypical?.Any(d => !string.IsNullOrWhiteSpace(d?.OptionText)) == true) ||
                       (DisfluencyAtypical?.Any(d => !string.IsNullOrWhiteSpace(d?.OptionText)) == true) ||
                       (SecondaryCharacteristics?.Any(s => !string.IsNullOrWhiteSpace(s?.OptionText)) == true) ||
                       !string.IsNullOrWhiteSpace(SpeechNaturalness) ||
                       (ExacerbatingContextsFactors?.Any(e => !string.IsNullOrWhiteSpace(e?.OptionText)) == true) ||
                       !string.IsNullOrWhiteSpace(SpeechRate);
            }
        }

        public bool ShouldShowFeelingsAndAttitudes
        {
            get
            {
                return !string.IsNullOrWhiteSpace(Patient) ||
                       !string.IsNullOrWhiteSpace(Family);
            }
        }

        public bool ShouldShowStimulabilityTesting
        {
            get
            {
                return !string.IsNullOrWhiteSpace(GetStimulabilityText("", ContinuousPhonation, ContinuousPhonationComments)) ||
                       !string.IsNullOrWhiteSpace(GetStimulabilityText("", GentleOnset, GentleOnsetComments)) ||
                       !string.IsNullOrWhiteSpace(GetStimulabilityText("", EasyStarts, EasyStartsComments)) ||
                       !string.IsNullOrWhiteSpace(GetStimulabilityText("", SoundStretching, SoundStretchingComments)) ||
                       !string.IsNullOrWhiteSpace(GetStimulabilityText("", LightContacts, LightContactsComments)) ||
                       !string.IsNullOrWhiteSpace(GetStimulabilityText("", PausingChunkingPhrasing, PausingChunkingPhrasingComments)) ||
                       !string.IsNullOrWhiteSpace(GetStimulabilityText("", FearAvoidance, FearAvoidanceComments)) ||
                       !string.IsNullOrWhiteSpace(GetStimulabilityText("", PreparatorySet, PreparatorySetComments)) ||
                       !string.IsNullOrWhiteSpace(GetStimulabilityText("", Cancellation, CancellationComments)) ||
                       !string.IsNullOrWhiteSpace(GetStimulabilityText("", PullOut, PullOutComments)) ||
                       !string.IsNullOrWhiteSpace(GetStimulabilityText("", BreathingTechniques, BreathingTechniquesComments)) ||
                       !string.IsNullOrWhiteSpace(GetStimulabilityText("", RateControl, RateControlComments));
            }
        }

        public bool ShouldShowSelfAssessment
        {
            get
            {
                return !string.IsNullOrWhiteSpace(SelfAssessment) ||
                       !string.IsNullOrWhiteSpace(SelfAssessmentSeverityRating);
            }
        }

        public bool ShouldShowOtherAssessment
        {
            get
            {
                return !string.IsNullOrWhiteSpace(OtherAssessment) ||
                       !string.IsNullOrWhiteSpace(OtherAssessmentSeverityRating);
            }
        }

        public bool ShouldShowTypesOfDisfluency
        {
            get
            {
                return (DisfluencyTypical?.Any(d => !string.IsNullOrWhiteSpace(d?.OptionText)) == true) ||
                       (DisfluencyAtypical?.Any(d => !string.IsNullOrWhiteSpace(d?.OptionText)) == true);
            }
        }


        public FluencyEvaluationDocumentModel()
        {
            SpeechSamplesObtained = new List<OptionListBaseModel>();
            MeasuresApplied = new List<OptionListBaseModel>();
            DisfluencyTypical = new List<OptionListBaseModel>();
            DisfluencyAtypical = new List<OptionListBaseModel>();
            SecondaryCharacteristics = new List<OptionListBaseModel>();
            ExacerbatingContextsFactors = new List<OptionListBaseModel>();
            SocialEmotionalImpactStuttering = new List<OptionListBaseModel>();
        }

    }
}

