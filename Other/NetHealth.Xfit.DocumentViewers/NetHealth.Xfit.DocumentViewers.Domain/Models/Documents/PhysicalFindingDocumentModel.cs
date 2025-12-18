using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class PhysicalFindingDocumentModel : BaseDocumentModel
    {
        #region Muscle Tension Evaluation Properties
        
        [Display(Name = "Muscle Tension Evaluation is Unremarkable")]
        public bool? MTEMuscleTensionEvaluationIsUnremarkable { get; set; }
        
        public List<MuscleTensionObservedModel> MuscleTensionObserveds { get; set; } = new List<MuscleTensionObservedModel>();
        
        [Display(Name = "Muscle Tension Comments")]
        public string MTEMuscleTensionComments { get; set; }
        
        public int? MTELaryngealCarriageAtRest { get; set; }
        
        [Display(Name = "Laryngeal Carriage at Rest")]
        public string MTELaryngealCarriageAtRestText => MTELaryngealCarriageAtRest switch
        {
            1 => "Neutral",
            2 => "High", 
            3 => "Low",
            _ => null
        };
        
        [Display(Name = "Laryngeal Palpation Findings")]
        public string MTELaryngealCarriageFindings { get; set; }
        
        #endregion
        
        #region Respiratory System Properties
        
        public int? RSSufficientToSupportAudibleSpeech { get; set; }
        
        [Display(Name = "Sufficient to Support Audible Speech")]
        public string RSSufficientToSupportAudibleSpeechText => RSSufficientToSupportAudibleSpeech switch
        {
            1 => "No",
            2 => "Yes",
            _ => null
        };
        
        public List<ObservedBreathingPatternModel> ObservedBreathingPatterns { get; set; } = new List<ObservedBreathingPatternModel>();
        
        public int? RSSpeaksOnResidualAir { get; set; }
        
        [Display(Name = "Speaks on Residual Air")]
        public bool? RSSpeaksOnResidualAirBool => RSSpeaksOnResidualAir switch
        {
            1 => false,
            2 => true,
            _ => null
        };
        
        public int? RSInspiratoryStridor { get; set; }
        
        [Display(Name = "Inspiratory Stridor")]
        public bool? RSInspiratoryStridorBool => RSInspiratoryStridor switch
        {
            1 => false,
            2 => true,
            _ => null
        };
        
        public int? RSExpiratoryStridor { get; set; }
        
        [Display(Name = "Expiratory Stridor")]
        public bool? RSExpiratoryStridorBool => RSExpiratoryStridor switch
        {
            1 => false,
            2 => true,
            _ => null
        };
        
        public int? RSShortPhrasing { get; set; }
        
        [Display(Name = "Short Phrasing")]
        public bool? RSShortPhrasingBool => RSShortPhrasing switch
        {
            1 => false,
            2 => true,
            _ => null
        };
        
        [Display(Name = "Respiratory System Comments")]
        public string RSRespiratorySystemComments { get; set; }
        
        #endregion
        
        #region Postural Alignment Properties
        
        public List<PosturalDeviationModel> PosturalDeviations { get; set; } = new List<PosturalDeviationModel>();
        
        [Display(Name = "Postural Alignment Comments")]
        public string PAPosturalAlignmentComments { get; set; }
        
        #endregion
        
        #region Conditional Visibility Properties
        
        public bool ShouldShowMTESection => 
            MTEMuscleTensionEvaluationIsUnremarkable == true ||
            MuscleTensionObserveds?.Any() == true ||
            !string.IsNullOrWhiteSpace(MTEMuscleTensionComments) ||
            MTELaryngealCarriageAtRest.HasValue ||
            !string.IsNullOrWhiteSpace(MTELaryngealCarriageFindings);
            
        public bool ShouldShowRSSection =>
            (RSSufficientToSupportAudibleSpeech.HasValue && RSSufficientToSupportAudibleSpeech.Value != 0) ||
            ObservedBreathingPatterns?.Any() == true ||
            (RSSpeaksOnResidualAir.HasValue && RSSpeaksOnResidualAir.Value != 0) ||
            (RSInspiratoryStridor.HasValue && RSInspiratoryStridor.Value != 0) ||
			(RSExpiratoryStridor.HasValue && RSExpiratoryStridor.Value != 0) ||
            (RSShortPhrasing.HasValue && RSShortPhrasing.Value != 0) ||
            !string.IsNullOrWhiteSpace(RSRespiratorySystemComments);
            
        #endregion
    }
    
    public class MuscleTensionObservedModel
    {
        public int MuscleTensionObservedID { get; set; }
        public int PhysicalFindingPatientInstanceID { get; set; }
        
        [Display(Name = "Muscle Tension Observed")]
        public string MuscleTensionObservedText { get; set; }
    }
    
    public class ObservedBreathingPatternModel
    {
        public int ObservedBreathingPatternID { get; set; }
        public int PhysicalFindingPatientInstanceID { get; set; }
        
        [Display(Name = "Observed Breathing Pattern")]
        public string ObservedBreathingPatternText { get; set; }
        
        [Display(Name = "At Rest")]
        public bool AtRest { get; set; }
        
        [Display(Name = "Sustained Phonation")]
        public bool SustainedPhonation { get; set; }
        
        [Display(Name = "Conversation")]
        public bool Conversation { get; set; }
        
        [Display(Name = "Comments")]
        public string Comments { get; set; }
    }
    
    public class PosturalDeviationModel
    {
        public int PosturalDeviationID { get; set; }
        public int PhysicalFindingPatientInstanceID { get; set; }
        
        [Display(Name = "Postural Deviation")]
        public string PosturalDeviationText { get; set; }
        
        [Display(Name = "Comments")]
        public string PosturalDeviationOptionComments { get; set; }
    }
}
