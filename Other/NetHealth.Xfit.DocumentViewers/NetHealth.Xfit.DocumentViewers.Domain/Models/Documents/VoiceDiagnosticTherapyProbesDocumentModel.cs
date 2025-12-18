


using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class VoiceDiagnosticTherapyProbesDocumentModel : BaseDocumentModel
    {
        public int? VoiceDiagnosticTherapyProbesId { get; set; }
        public int? VegetativeVocalization { get; set; }
		[Display(Name = "Vegetative Vocalization")]
		public string VegetativeVocalizationText { get; set; }
        public int? LoudnessAdjustment { get; set; }
		[Display(Name = "Loudness Adjustment")]
		public string LoudnessAdjustmentText { get; set; }
        public int? PitchAdjustment { get; set; }
		[Display(Name = "Pitch Adjustment")]
		public string PitchAdjustmentText { get; set; }
        public int? ManualLaryngealManipulation { get; set; }
		[Display(Name = "Manual Manipulation: Laryngeal")]
		public string ManualLaryngealManipulationText { get; set; }
        public int? ManualOrofacialManipulation { get; set; }
		[Display(Name = "Manual Manipulation: Orofacial")]
		public string ManualOrofacialManipulationText { get; set; }
        public int? CuedSelfEvaluation { get; set; }
		[Display(Name = "Cued Self-evaluation/Self-correction")]
		public string CuedSelfEvaluationText { get; set; }
        public int? EasyOnset { get; set; }
		[Display(Name = "Easy Onset")]
		public string EasyOnsetText { get; set; }
        public int? ShiftingToneFocus { get; set; }
		[Display(Name = "Shifting Tone Focus")]
        public string ShiftingToneFocusText { get; set; }
        public int? HardGlottalOnset { get; set; }
		[Display(Name = "Hard Glottal Onset")]
		public string HardGlottalOnsetText { get; set; }
        public int? PosturalAdjustment { get; set; }
		[Display(Name = "Postural Adjustment")]
		public string PosturalAdjustmentText { get; set; }
        public int? BreathingPatternModification { get; set; }
		[Display(Name = "Breathing Pattern Modification")]
		public string BreathingPatternModificationText { get; set; }
        public int? PushPull { get; set; }
		[Display(Name = "Push/Pull")]
		public string PushPullText { get; set; }
        public int? YawnSigh { get; set; }
		[Display(Name = "Yawn/Sigh")]
		public string YawnSighText { get; set; }
        public int? CuedRelaxation { get; set; }
		[Display(Name = "Cued Relaxation")]
		public string CuedRelaxationText { get; set; }
        public int? ChewingTechnique { get; set; }
		[Display(Name = "Chewing Technique")]
		public string ChewingTechniqueText { get; set; }
		[Display(Name = "Diagnostic Therapy Probe Comments")]
		public string DiagnosticTherapyProbeComments { get; set; }
    }
}
