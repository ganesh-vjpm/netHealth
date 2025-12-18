
using System.Collections.Generic;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class CustomFormDocumentBaseModel : BaseDocumentModel
    {
        public string PlanOfCare { get; set; }
        public List<CustomFormItemModel> AssessmentItems { get; set; }

        public CustomFormDocumentBaseModel()
        {
            PlanOfCare = string.Empty;
            AssessmentItems = new List<CustomFormItemModel>();
        }
    }
}
