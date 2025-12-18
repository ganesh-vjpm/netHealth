using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class ActivityTreatmentToleranceModel
    {
     
        public List<OptionListBaseModel> ActivityTreatmentTolerance { get; set; }
        [Display(Name = "Activity/Treatment Tolerance Comments")]
        public string ActivityTreatmentToleranceComments { get; set; }

        public bool SectionExists
        {
            get
            {
                return !(string.IsNullOrEmpty(ActivityTreatmentToleranceComments) && ActivityTreatmentTolerance.Count <= 0 );
            }
        }

        public ActivityTreatmentToleranceModel()
        {
            ActivityTreatmentTolerance = new List<OptionListBaseModel>();
         
        }
    }
}
