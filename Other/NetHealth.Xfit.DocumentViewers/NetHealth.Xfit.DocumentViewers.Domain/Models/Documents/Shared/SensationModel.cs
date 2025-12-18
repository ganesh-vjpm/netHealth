using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class SensationModel
    {
        public bool? SensationIsWithinFunctionalLimits { get; set; }
        [Display(Name = "Light Touch")]
        public string LightTouch { get; set; }
        [Display(Name = "Deep Touch")]
        public string DeepTouch { get; set; }
        [Display(Name = "2 Point Discrimination")]
        public string TwoPointDiscrimination { get; set; }
        [Display(Name = "Stereognosis")]
        public string Stereognosis { get; set; }
        [Display(Name = "Sensation Comments")]
        public string SensationComments { get; set; }

        public bool SectionExists
        {
            get
            {
                return !string.IsNullOrEmpty(SensationComments) || SensationIsWithinFunctionalLimits.HasValue || !string.IsNullOrEmpty(LightTouch) || !string.IsNullOrEmpty(DeepTouch) || !string.IsNullOrEmpty(TwoPointDiscrimination) || !string.IsNullOrEmpty(Stereognosis);
            }
        }

    }
}

