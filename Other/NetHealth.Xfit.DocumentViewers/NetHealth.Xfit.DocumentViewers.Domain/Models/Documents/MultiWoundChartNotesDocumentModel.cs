using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{

    public class WoundChartWoundAssessmentsModel
    {
        public WoundAssessmentDocumentModel WoundAssessment { get; set; }
        public WoundChartDebridementModel WoundDebridement { get; set; }
        public WoundChartWoundModel WoundInformation { get; set; }

        public WoundChartWoundAssessmentsModel()
        {
            WoundDebridement = new WoundChartDebridementModel();
            WoundAssessment = new WoundAssessmentDocumentModel();
            WoundInformation = new WoundChartWoundModel();
        }
    }

    public class WoundChartVitalSignsModel
    {
        public VitalSignsDocumentModel VitalSigns { get; set; }

        public WoundChartVitalSignsModel()
        {
            VitalSigns = new VitalSignsDocumentModel();
        }
    }

    public class WoundChartDebridementModel
    {
        public DebridementDocumentModel Debridement { get; set; }

        public WoundChartDebridementModel()
        {
            Debridement = new DebridementDocumentModel();
        }
    }

    ///Class to contain information specific to the wound on the multi wound chart
    public class WoundChartWoundModel
    {
        public string AcquiredAtFacility { get; set; }
        public int? AcquiretedAtFacilityCode { get; set; }

        public WoundChartWoundModel()
        {
            AcquiredAtFacility = string.Empty;
        }
    }

   
    public class MultiWoundChartNotesDocumentModel : BaseDocumentModel
    {
        public List<WoundChartWoundAssessmentsModel> WoundChartInfo { get; set; }
        public WoundChartVitalSignsModel WoundVitalSigns { get; set; }
        public List<WoundTreatmentNotesDocumentModel> TreatmentNotes { get; set; }
        public int? MultiWoundChartNotesID { get; set; }
        public bool? UseCentimeters { get; set; }

        public MultiWoundChartNotesDocumentModel()
        {
            WoundChartInfo = new List<WoundChartWoundAssessmentsModel>();
            WoundVitalSigns = new WoundChartVitalSignsModel();
            TreatmentNotes = new List<WoundTreatmentNotesDocumentModel>();
        }
    }
}
