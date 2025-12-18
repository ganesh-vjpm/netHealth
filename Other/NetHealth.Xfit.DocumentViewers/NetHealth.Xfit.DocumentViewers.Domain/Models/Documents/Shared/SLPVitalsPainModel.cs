using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared
{
    public class SLPVitalsPainModel : VitalsPainModel
    {
        [Display(Name = "Vital Signs remained stable throughout speaking valve trials")]
        public bool? VitalSignsRemainedStable { get; set; }

        // Override the base VitalsPainComments to have SLP-specific display name
        [Display(Name = "Vitals/Pain Comments")]
        public new string VitalsPainComments { get; set; }

        public SLPVitalsPainModel() : base()
        {
        }
    }
}
