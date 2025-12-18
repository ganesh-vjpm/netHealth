using System;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class TopicalGrowthFactorDocumentModel : ProcedureDocumentModel
    {
        public int? TopicalGrowthFactorProcedurePatientInstanceID { get; set; }
        public DateTime? ApplicationEndDate { get; set; }
        public int? ApplicationNumber { get; set; }
        public DateTime? ApplicationStartDate { get; set; }
        public int? BleedingCode { get; set; }
        public string Bleeding { get; set; }
        public bool? FirstForWound { get; set; }
        public int? HemostasisAchievedCode { get; set; }
        public string HemostasisAchieved { get; set; }
        public string NegativeTreatmentResponseReason { get; set; }
        public int? PostProceduralPainCode { get; set; }
        public string PostProceduralPain { get; set; }
        public int? ProceduralPainCode { get; set; }
        public string ProceduralPain { get; set; }
        public int? TimeOutTakenCode { get; set; }
        public string TimeOutTaken { get; set; }
        public int? TopicalGrowthFactorTypeCode { get; set; }
        public string TopicalGrowthFactorType { get; set; }
        public int? TotalVolumeApplied { get; set; }
        public int? TreatmentResponseCode { get; set; }
        public string TreatmentResponse { get; set; }

        #region Constructor

        public TopicalGrowthFactorDocumentModel()
        {
            Bleeding = string.Empty;
            HemostasisAchieved = string.Empty;
            NegativeTreatmentResponseReason = string.Empty;
            PostProceduralPain = string.Empty;
            ProceduralPain = string.Empty;
            TimeOutTaken = string.Empty;
            TopicalGrowthFactorType = string.Empty;
            TreatmentResponse = string.Empty;
        }

        #endregion
    }
}