using System;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    
    public class HBOTreatmentCourseDocumentModel : BaseDocumentModel
    {
        public int? TreatmentCourseID { get; set; }
        public string TreatmentCourseNumber { get; set; }
        public string TreatmentCourseName { get; set; }
        public int? TotalTreatmentsOrdered { get; set; }
        public int? OrderingPhysicianCode { get; set; }
        public string OrderingPhysician { get; set; }
        public DateTime? TreatmentStartDate { get; set; }
        public DateTime? TreatmentEndDate { get; set; }
        public int? DischargeOutcomeCode { get; set; }
        public string DischargeOutcome { get; set; }
        public int? TreatmentDiagnosisCode { get; set; }
        public string TreatmentDiagnosis { get; set; }
        public string TreatmentCourseCode { get; set; }

        public bool ActiveTreatmentCourse
        {
            get
            {
                return !DischargeOutcomeCode.HasValue;
            }
        }

        public override bool Equals(object obj)
        {
            var other = obj as HBOTreatmentCourseDocumentModel;
            if (other != null)
            {
                return (TreatmentCourseNumber.Equals(other.TreatmentCourseNumber)
                        && TreatmentCourseName.Equals(other.TreatmentCourseName)
                        && TotalTreatmentsOrdered.Equals(other.TotalTreatmentsOrdered)
                        && OrderingPhysicianCode.Equals(other.OrderingPhysicianCode)
                        && TreatmentStartDate.Equals(other.TreatmentStartDate)
                        && TreatmentEndDate.Equals(other.TreatmentEndDate)
                        && DischargeOutcomeCode.Equals(other.DischargeOutcomeCode)
                        && TreatmentDiagnosisCode.Equals(other.TreatmentDiagnosisCode)
                        && TreatmentCourseCode.Equals(other.TreatmentCourseCode)
                        );
            }
            else
            {
                return false;
            }
        }

        public HBOTreatmentCourseDocumentModel()
        {
            TreatmentCourseNumber = string.Empty;
            TreatmentCourseName = string.Empty;
            OrderingPhysician = string.Empty;
            DischargeOutcome = string.Empty;
            TreatmentDiagnosis = string.Empty;
            TreatmentCourseCode = string.Empty;
        }

    }
}
