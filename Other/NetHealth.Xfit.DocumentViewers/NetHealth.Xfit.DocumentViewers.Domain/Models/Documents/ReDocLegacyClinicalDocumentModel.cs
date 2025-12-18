


using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ReDocLegacyClinicalDocumentModel : BaseDocumentModel
    {
        [Display(Name = "ReDoc Legacy Clinical ID")]
        public int? ReDocLegacyClinicalId { get; set; }

        [Display(Name = "Clinical XML Content")]
        public string ClinicalXml { get; set; }
    }
}
