using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class VisualPerceptionModel
    {
        public bool? VisualPerceptualskillsAreWithinFunctionalLimits { get; set; }
        [Display(Name = "Scanning")]
        public string Scanning { get; set; }
        [Display(Name = "Field Deficit")]
        public string FieldDeficit { get; set; }
        [Display(Name = "Neglect")]
        public string Neglect { get; set; }
        [Display(Name = "Quick Localization")]
        public string QuickLocalization { get; set; }
        [Display(Name = "Discrimination")]
        public string Discrimination { get; set; }
        [Display(Name = "Visual Perception Comments")]
        public string VisualPerceptionComments { get; set; }

        public bool SectionExists
        {
            get
            {
                return !string.IsNullOrEmpty(VisualPerceptionComments) || VisualPerceptualskillsAreWithinFunctionalLimits.HasValue || !string.IsNullOrEmpty(Scanning) || !string.IsNullOrEmpty(FieldDeficit) || !string.IsNullOrEmpty(Neglect) || !string.IsNullOrEmpty(QuickLocalization) || !string.IsNullOrEmpty(Discrimination);
            }
        }

    }
}


