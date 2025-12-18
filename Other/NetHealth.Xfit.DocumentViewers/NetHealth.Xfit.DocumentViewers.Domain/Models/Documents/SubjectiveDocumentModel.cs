using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SubjectiveDocumentModel : BaseDocumentModel
    {
        public int? SubjectiveId { get; set; }
        
        [Display(Name = "Nature of Complaint/Subjective Report")]
        [UIHint("Multiline")]
        public string NatureOfComplaint { get; set; }
        
        [Display(Name = "Observations")]
        [UIHint("Multiline")]
        public string Observations { get; set; }
        
        [Display(Name = "Mood/Affect")]
        public List<BehaviorOptionModel> BehaviorMoodAffect { get; set; }
        
        [Display(Name = "Receptiveness to Treatment")]
        public List<BehaviorOptionModel> BehaviorReceptivenessToTreatment { get; set; }
        
        [Display(Name = "Activity Level")]
        public List<BehaviorOptionModel> BehaviorActivityLevel { get; set; }
        
        [Display(Name = "Behavior Comments")]
        [UIHint("Multiline")]
        public string BehaviorComments { get; set; }
        
        [Display(Name = "Pain level at beginning of visit")]
        [UIHint("Int")]
        public int? PainLevelIn { get; set; }

        // Computed property to determine if Behavior section should be visible
        public bool HasBehaviorData
        {
            get
            {
                return (BehaviorMoodAffect?.Any() == true) ||
                       (BehaviorReceptivenessToTreatment?.Any() == true) ||
                       (BehaviorActivityLevel?.Any() == true) ||
                       !string.IsNullOrWhiteSpace(BehaviorComments);
            }
        }

        // Helper methods to format behavior options as comma-separated text
        public string GetBehaviorMoodAffectText()
        {
            return FormatBehaviorOptions(BehaviorMoodAffect);
        }

        public string GetBehaviorReceptivenessToTreatmentText()
        {
            return FormatBehaviorOptions(BehaviorReceptivenessToTreatment);
        }

        public string GetBehaviorActivityLevelText()
        {
            return FormatBehaviorOptions(BehaviorActivityLevel);
        }

        private string FormatBehaviorOptions(List<BehaviorOptionModel> behaviors)
        {
            if (behaviors == null || !behaviors.Any())
                return string.Empty;

            return string.Join(", ", behaviors
                .Where(b => !string.IsNullOrWhiteSpace(b.Text))
                .Select(b => b.Text));
        }

        public SubjectiveDocumentModel()
        {
            BehaviorMoodAffect = new List<BehaviorOptionModel>();
            BehaviorReceptivenessToTreatment = new List<BehaviorOptionModel>();
            BehaviorActivityLevel = new List<BehaviorOptionModel>();
        }
    }

    public class BehaviorOptionModel
    {
        public int? OptionId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? Code { get; set; }
        public string Text { get; set; }
    }
}
