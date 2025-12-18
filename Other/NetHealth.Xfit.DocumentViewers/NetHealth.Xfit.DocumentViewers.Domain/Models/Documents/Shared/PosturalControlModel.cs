using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class PosturalControlModel
    {
        public bool? PosturalControlWFL { get; set; }
        [Display(Name = "Head Control")]
        public string HeadControl { get; set; }
        [Display(Name = "Trunk Control")]
        public string TrunkControl { get; set; }
        [Display(Name = "Static Sitting Balance")]
        public string StaticSittingBalance { get; set; }
        [Display(Name = "Dynamic Sitting Balance")]
        public string DynamicSittingBalance { get; set; }
        [Display(Name = "Static Standing Balance")]
        public string StaticStanding { get; set; }
        [Display(Name = "Dynamic Standing Balance")]
        public string StandingBalance { get; set; }

        [Display(Name = "Postural Control Comments")]
        public string PosturalControlComments { get; set; }

        public bool SectionExists
        {
            get
            {
                return !string.IsNullOrEmpty(PosturalControlComments) || PosturalControlWFL.HasValue || !string.IsNullOrEmpty(HeadControl) || !string.IsNullOrEmpty(TrunkControl) || !string.IsNullOrEmpty(StaticSittingBalance) || !string.IsNullOrEmpty(DynamicSittingBalance) || !string.IsNullOrEmpty(StaticStanding) || !string.IsNullOrEmpty(StandingBalance);
            }
        }

    }
}
