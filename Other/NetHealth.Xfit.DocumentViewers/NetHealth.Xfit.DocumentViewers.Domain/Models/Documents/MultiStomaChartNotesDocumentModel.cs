using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class MultiStomaChartNotesDocumentModel : BaseDocumentModel
    {
        public int? MultiStomaChartNotesID { get; set; }
        public List<StomaAssessmentDocumentModel> StomaAssessments { get; set; }
        public VitalSignsDocumentModel VitalSigns { get; set; }
        public List<StomaTreatmentNotesDocumentModel> TreatmentNotes { get; set; }

        public MultiStomaChartNotesDocumentModel()
        {
            StomaAssessments = new List<StomaAssessmentDocumentModel>();
            VitalSigns = new VitalSignsDocumentModel();
            TreatmentNotes = new List<StomaTreatmentNotesDocumentModel>();
        }
    }
}
