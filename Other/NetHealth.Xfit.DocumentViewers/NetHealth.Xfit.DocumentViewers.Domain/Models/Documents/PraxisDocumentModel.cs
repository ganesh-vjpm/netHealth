using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PraxisDocumentModel : BaseDocumentModel
    {
        public int? PraxisId { get; set; }
        
        [Display(Name = "Normal Praxis across Domain")]
        public bool NormalPraxisAcrossDomain { get; set; }
        
        [Display(Name = "Praxis Comments")]
        public string PraxisComments { get; set; }

        #region Speech
        public List<FindingsModel> SpeechPositiveFindings { get; set; }
        public List<FindingsModel> SpeechNegativeFindings { get; set; }
        
        [Display(Name = "Speech Comments")]
        public string SpeechComments { get; set; }
        #endregion

        #region Ideational
        public List<FindingsModel> IdeationalPositiveFindings { get; set; }
        public List<FindingsModel> IdeationalNegativeFindings { get; set; }
        
        [Display(Name = "Ideational Comments")]
        public string IdeationalComments { get; set; }
        #endregion

        #region IdeomotorLimb
        public List<FindingsModel> IdeomotorLimbPositiveFindings { get; set; }
        public List<FindingsModel> IdeomotorLimbNegativeFindings { get; set; }
        
        [Display(Name = "Ideomotor/Limb Comments")]
        public string IdeomotorLimbComments { get; set; }
        #endregion
        
        // Conditional visibility properties based on WebForms logic
        public bool ShouldShowNormalPraxisDomain => NormalPraxisAcrossDomain;
        
        public bool ShouldShowDetailedSections => !NormalPraxisAcrossDomain;
        
        public bool ShouldShowSpeechSection => !NormalPraxisAcrossDomain && 
                                               (SpeechPositiveFindings?.Any() == true || 
                                                SpeechNegativeFindings?.Any() == true || 
                                                !string.IsNullOrWhiteSpace(SpeechComments));
        
        public bool ShouldShowIdeationalSection => !NormalPraxisAcrossDomain && 
                                                   (IdeationalPositiveFindings?.Any() == true || 
                                                    IdeationalNegativeFindings?.Any() == true || 
                                                    !string.IsNullOrWhiteSpace(IdeationalComments));
        
        public bool ShouldShowIdeomotorLimbSection => !NormalPraxisAcrossDomain && 
                                                      (IdeomotorLimbPositiveFindings?.Any() == true || 
                                                       IdeomotorLimbNegativeFindings?.Any() == true || 
                                                       !string.IsNullOrWhiteSpace(IdeomotorLimbComments));
        
        public bool ShouldShowPraxisComments => !NormalPraxisAcrossDomain && !string.IsNullOrWhiteSpace(PraxisComments);

        public PraxisDocumentModel()
        {
            SpeechPositiveFindings = new List<FindingsModel>();
            SpeechNegativeFindings = new List<FindingsModel>();
            IdeationalPositiveFindings = new List<FindingsModel>();
            IdeationalNegativeFindings = new List<FindingsModel>();
            IdeomotorLimbPositiveFindings = new List<FindingsModel>();
            IdeomotorLimbNegativeFindings = new List<FindingsModel>();
        }
    }

    public class FindingsModel
    {
        public int? FindingId { get; set; }
        public int? FindingCode { get; set; }
        
        [Display(Name = "Finding")]
        public string FindingText { get; set; }
        
        public int? PraxisId { get; set; }
    }
}
