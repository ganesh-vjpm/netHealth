using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared
{
    public class MentalStatusCommunicationModel
    {
        [Display(Name = "Mental Status")]
        public List<OptionListBaseModel> MentalStatus { get; set; }
        
        [Display(Name = "Engagement")]
        public List<OptionListBaseModel> Engagement { get; set; }
        
        [Display(Name = "Present Means Of Communication")]
        public List<OptionListBaseModel> PresentMeansOfCommunication { get; set; }
        
        [Display(Name = "Mental Status and Communication Comments")]
        public string MentalStatusAndCommunicationComments { get; set; }

        public MentalStatusCommunicationModel()
        {
            MentalStatus = new List<OptionListBaseModel>();
            Engagement = new List<OptionListBaseModel>();
            PresentMeansOfCommunication = new List<OptionListBaseModel>();
        }
    }
}
