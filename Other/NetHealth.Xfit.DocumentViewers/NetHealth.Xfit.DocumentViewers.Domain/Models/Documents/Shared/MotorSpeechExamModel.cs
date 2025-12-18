using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared
{
    /// <summary>
    /// Shared model for Motor Speech Examination used in Speech-Language documents
    /// </summary>
    public class MotorSpeechExamModel
    {
        [Display(Name = "Motor Speech Exam and Intelligibility are WFL")]
        public bool? IsMotorSpeechExamInNormalLimits { get; set; }

        // Respiration
        [Display(Name = "Respiration WFL")]
        public bool? RespirationWfl { get; set; }

        [Display(Name = "Respiration Comments")]
        public string RespirationWflComments { get; set; }

        // Phonation
        [Display(Name = "Phonation WFL")]
        public bool? PhonationWfl { get; set; }

        [Display(Name = "Phonation Comments")]
        public string PhonationWflComments { get; set; }

        // Resonance
        [Display(Name = "Resonance WFL")]
        public bool? ResonanceWfl { get; set; }

        [Display(Name = "Resonance Comments")]
        public string ResonanceWflComments { get; set; }

        // Articulation
        [Display(Name = "Articulation WFL")]
        public bool? ArticulationWfl { get; set; }

        [Display(Name = "Articulation Comments")]
        public string ArticulationWflComments { get; set; }

        // Prosody
        [Display(Name = "Prosody WFL")]
        public bool? ProsodyWfl { get; set; }

        [Display(Name = "Prosody Comments")]
        public string ProsodyWflComments { get; set; }

        // Speech Intelligibility
        [Display(Name = "Speech Intelligibility WFL")]
        public bool? SpeechIntelligibilityWfl { get; set; }

        [Display(Name = "Speech Intelligibility Comments")]
        public string SpeechIntelligibilityWflComments { get; set; }

        // Dysarthria
        [Display(Name = "Dysarthria Type")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> DysarthriaType { get; set; }

        // Apraxia
        [Display(Name = "Apraxia characterized by")]
        [UIHint("Multiline")]
        public string ApraxiaComments { get; set; }

        // Oral Agility
        [Display(Name = "Oral Agility: Diadochokinetic Rates")]
        public bool? OralAgilityDiadochokineticRates { get; set; }

        [Display(Name = "Oral Agility Comments")]
        [UIHint("Multiline")]
        public string OralAgilityComments { get; set; }

        [Display(Name = "Motor Speech Exam Comments")]
        [UIHint("Multiline")]
        public string MotorExamComments { get; set; }

        public MotorSpeechExamModel()
        {
            DysarthriaType = new List<OptionListBaseModel>();
        }

        /// <summary>
        /// Determines if the Motor Speech Exam section should be displayed
        /// </summary>
        public bool HasMotorSpeechExamData =>
            IsMotorSpeechExamInNormalLimits.HasValue ||
            RespirationWfl.HasValue ||
            !string.IsNullOrWhiteSpace(RespirationWflComments) ||
            PhonationWfl.HasValue ||
            !string.IsNullOrWhiteSpace(PhonationWflComments) ||
            ResonanceWfl.HasValue ||
            !string.IsNullOrWhiteSpace(ResonanceWflComments) ||
            ArticulationWfl.HasValue ||
            !string.IsNullOrWhiteSpace(ArticulationWflComments) ||
            ProsodyWfl.HasValue ||
            !string.IsNullOrWhiteSpace(ProsodyWflComments) ||
            SpeechIntelligibilityWfl.HasValue ||
            !string.IsNullOrWhiteSpace(SpeechIntelligibilityWflComments) ||
            DysarthriaType?.Any() == true ||
            !string.IsNullOrWhiteSpace(ApraxiaComments) ||
            OralAgilityDiadochokineticRates.HasValue ||
            !string.IsNullOrWhiteSpace(OralAgilityComments) ||
            !string.IsNullOrWhiteSpace(MotorExamComments);
    }
}
