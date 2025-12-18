using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared
{
    public class SpeakingValveTrialsModel
    {
        [Display(Name = "Respiratory Therapist Present")]
        public bool? RespiratoryTherapistPresent { get; set; }
        
        [Display(Name = "PMV Type")]
        public List<OptionListBaseModel> PmvType { get; set; }
        
        [Display(Name = "Patient Position")]
        public List<OptionListBaseModel> PatientPosition { get; set; }
        
        [Display(Name = "Voicing Success")]
        public List<OptionListBaseModel> VoicingSuccess { get; set; }
        
        [Display(Name = "Voicing Comments")]
        public string VoicingComments { get; set; }
        
        [Display(Name = "Signs of Distress")]
        public List<OptionListBaseModel> SignsofDistress { get; set; }
        
        [Display(Name = "Tolerance Comments")]
        public string SignsofDistressComments { get; set; }
        
        [Display(Name = "Overall Tolerance of Trials")]
        public List<OptionListBaseModel> OverallToleranceofTrials { get; set; }
        
        [Display(Name = "Duration of Trials")]
        public List<string> DurationofTrials { get; set; }
        
        [Display(Name = "Speaking Valve Trials Comments")]
        public string SpeakingValveTrialsComments { get; set; }

        // Computed properties for section visibility
        public bool ToleranceSectionExists =>
            SignsofDistress?.Any() == true ||
            !string.IsNullOrWhiteSpace(SignsofDistressComments) ||
            OverallToleranceofTrials?.Any() == true ||
            !string.IsNullOrWhiteSpace(SpeakingValveTrialsComments);

        public SpeakingValveTrialsModel()
        {
            PmvType = new List<OptionListBaseModel>();
            PatientPosition = new List<OptionListBaseModel>();
            VoicingSuccess = new List<OptionListBaseModel>();
            SignsofDistress = new List<OptionListBaseModel>();
            OverallToleranceofTrials = new List<OptionListBaseModel>();
            DurationofTrials = new List<string>();
        }
    }
}
