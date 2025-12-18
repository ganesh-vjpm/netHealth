using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class MultiScarChartNotesDocumentModel : BaseDocumentModel
    {
        public int? MultiScarChartNotesID { get; set; }
        public List<ScarAssessmentDocumentModel> ScarAssessments { get; set; }
        public VitalSignsDocumentModel VitalSigns { get; set; }
        public List<ScarTreatmentNotesDocumentModel> TreatmentNotes { get; set; }

        public MultiScarChartNotesDocumentModel()
        {
            ScarAssessments = new List<ScarAssessmentDocumentModel>();
            VitalSigns = new VitalSignsDocumentModel();
            TreatmentNotes = new List<ScarTreatmentNotesDocumentModel>();
        }
    }
}
