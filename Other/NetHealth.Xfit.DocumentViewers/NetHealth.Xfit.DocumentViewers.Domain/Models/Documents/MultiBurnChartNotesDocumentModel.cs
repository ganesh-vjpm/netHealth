
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{

   
    public class MultiBurnChartNotesDocumentModel : BaseDocumentModel
    {
        public int? MultiBurnChartNotesID { get; set; }
        public List<BurnAssessmentDocumentModel> BurnAssessments { get; set; }
        public VitalSignsDocumentModel VitalSigns { get; set; }
        public List<BurnTreatmentNotesDocumentModel> TreatmentNotes { get; set; }

        public MultiBurnChartNotesDocumentModel()
        {
            BurnAssessments = new List<BurnAssessmentDocumentModel>();
            VitalSigns = new VitalSignsDocumentModel();
            TreatmentNotes = new List<BurnTreatmentNotesDocumentModel>();
        }    
    }
}
