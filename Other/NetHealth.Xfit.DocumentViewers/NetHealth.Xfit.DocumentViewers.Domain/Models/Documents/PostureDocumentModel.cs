


using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PostureDocumentModel : BaseDocumentModel
    {
        public int? PostureId { get; set; }

        public int? SittingPosture { get; set; }
        
        [Display(Name = "Sitting Posture")]
        public string SittingPostureText { get; set; }
        
        public int? StandingPosture { get; set; }
        
        [Display(Name = "Standing Posture")]
        public string StandingPostureText { get; set; }
        
        public int? Lordosis { get; set; }
        
        [Display(Name = "Lordosis")]
        public string LordosisText { get; set; }
        
        public int? LateralShift { get; set; }
        
        [Display(Name = "Lateral Shift")]
        public string LateralShiftText { get; set; }
        
        public int? CorrectionSymptoms { get; set; }
        
        [Display(Name = "Symptoms with Correction")]
        public string CorrectionSymptomsText { get; set; }
        
        public bool PosturalDeviationSitting { get; set; }
        
        [Display(Name = "Postural Observations")]
        public string PosturalSittingObservations { get; set; }
        
        public bool PosturalDeviationStanding { get; set; }
        
        [Display(Name = "Postural Observations")]
        public string PosturalStandingObservations { get; set; }
        
        [Display(Name = "Posture Comments")]
        public string PostureComments { get; set; }
        
        [Display(Name = "Ergonomic Assessment")]
        public string ErgonomicAssessmentComments { get; set; }
        
        // Conditional visibility properties
        [Display(Name = "Postural deviations appear unrelated to condition being treated.")]
        public bool PosturalDeviationSittingBool => PosturalDeviationSitting;
        
        [Display(Name = "Postural deviations appear unrelated to condition being treated.")]
        public bool PosturalDeviationStandingBool => PosturalDeviationStanding;
        
        // Section visibility properties
        public bool ShouldShowGeneralPosturalAssessment => SittingPosture.HasValue || StandingPosture.HasValue || 
                                                           Lordosis.HasValue || LateralShift.HasValue || CorrectionSymptoms.HasValue;
        
        public bool ShouldShowSittingSection => PosturalDeviationSitting || !string.IsNullOrWhiteSpace(PosturalSittingObservations);
        
        public bool ShouldShowStandingSection => PosturalDeviationStanding || !string.IsNullOrWhiteSpace(PosturalStandingObservations);
        
        public bool ShouldShowPostureComments => !string.IsNullOrWhiteSpace(PostureComments);
        
        public bool ShouldShowErgonomicAssessment => !string.IsNullOrWhiteSpace(ErgonomicAssessmentComments);

        public PostureDocumentModel()
        {
            SittingPostureText = string.Empty;
            StandingPostureText = string.Empty;
            LordosisText = string.Empty;
            LateralShiftText = string.Empty;
            CorrectionSymptomsText = string.Empty;
            PosturalSittingObservations = string.Empty;
            PosturalStandingObservations = string.Empty;
            PostureComments = string.Empty;
            ErgonomicAssessmentComments = string.Empty;
        }
    }
}
