

using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{

    public class MissedVisitReportDocumentModel : BaseDocumentModel
    {
        public MissedVisitReportDocumentModel()
        {
            Diagnoses = new List<DiagnosisTOModel>();
        }

        public int? ReasonCancelled { get; set; }

        public string ReasonCancelledValue { get; set; }

        public string ReasonCancelledOther { get; set; }

        public int? CancelledPlan { get; set; }

        public string CancelledPlanValue { get; set; }

        public string CancelledComment { get; set; }

        public string ReasonForTreatment { get; set; }

        public List<DiagnosisTOModel> Diagnoses { get; set; }

        public override bool ShowLicenseNumber => true;
    }
}
