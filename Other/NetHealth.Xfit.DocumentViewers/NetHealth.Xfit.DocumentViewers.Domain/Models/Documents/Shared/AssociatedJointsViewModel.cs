using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared
{
    public class AssociatedJointsViewModel
    {
        public List<AssociatedJointModel> AssociatedJoints { get; set; }
        
        public string JointDisplayName { get; set; }
        
        [Display(Name = "Screening Comments")]
        public string ScreeningComments { get; set; }
        
        [Display(Name = "Observations")]
        public string Observations { get; set; }
        
        [Display(Name = "Palpation")]
        public string Palpation { get; set; }
    }
}
