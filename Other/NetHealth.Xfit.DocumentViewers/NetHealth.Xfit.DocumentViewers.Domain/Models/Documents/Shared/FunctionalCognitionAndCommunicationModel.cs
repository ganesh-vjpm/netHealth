using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class FunctionalCognitionAndCommunicationModel
    {
        public bool? CognitionAndCommunicationWFL { get; set; }
        public List<OptionListBaseModel> MentalStatus { get; set; }
        public List<OptionListBaseModel> Engagement { get; set; }
        public List<OptionListBaseModel> Affect { get; set; }
		[Display(Name = "Affect")]
		public string AffectOrtho { get; set; }
        public List<OptionListBaseModel> Communication { get; set; }
        [Display(Name = "Primary Means of Communication")]
        public List<OptionListBaseModel> PrimaryMeansOfCommunication { get; set; }
        public List<OptionListBaseModel> ShortTermMemory { get; set; }
        public List<OptionListBaseModel> LongTermMemory { get; set; }
        public List<OptionListBaseModel> Safety { get; set; }
        [Display(Name = "Functional Cognition and Communication Comments")]
        public string FunctionalCognitionAndCommunicationComments { get; set; }        public bool SectionExists
        {
            get
            {
                return !string.IsNullOrEmpty(FunctionalCognitionAndCommunicationComments) || CognitionAndCommunicationWFL.HasValue || MentalStatus.Any() || Engagement.Any() && Affect.Any() || Communication.Any() || PrimaryMeansOfCommunication.Any() || ShortTermMemory.Any() || LongTermMemory.Any() || Safety.Any();
            }
        }

        public FunctionalCognitionAndCommunicationModel()
        {
            MentalStatus = new List<OptionListBaseModel>();
            Engagement = new List<OptionListBaseModel>();
            Affect = new List<OptionListBaseModel>();
            Communication = new List<OptionListBaseModel>();
            PrimaryMeansOfCommunication = new List<OptionListBaseModel>();
            ShortTermMemory = new List<OptionListBaseModel>();
            LongTermMemory = new List<OptionListBaseModel>();
            Safety = new List<OptionListBaseModel>();
        }
    }
}
