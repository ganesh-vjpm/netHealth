using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class DermalMatrixSubstituteDocumentModel : ProcedureDocumentModel
    {
        public int? DermalMatrixSubstituteProcedurePatientInstanceID { get; set; }
        public int? DermalMatrixSubstituteTypeCode { get; set; }
        public string DermalMatrixSubstituteType { get; set; }
        public int? DressingAppliedCode { get; set; }
        public string DressingApplied { get; set; }
        public string DressingAppliedComments { get; set; }
        public string NegativeTreatmentResponseReason { get; set; }
        public int? PostProceduralPainCode { get; set; }
        public string PostProceduralPain { get; set; }
        public int? ProceduralPainCode { get; set; }
        public string ProceduralPain { get; set; }
        public int? SecuredCode { get; set; }
        public string Secured { get; set; }
        public List<DressingAdhesiveModel> SecuredWith { get; set; }
        public int? SitePrepLocationCode { get; set; }
        public string SitePrepLocation { get; set; }
        public int? SitePrepProvidedCode { get; set; }
        public string SitePrepProvided { get; set; }
        public float? Size { get; set; }
        public int? TimeOutTakenCode { get; set; }
        public string TimeOutTaken { get; set; }
        public int? TreatmentResponseCode { get; set; }
        public string TreatmentResponse { get; set; }
        public float? WasteProduct { get; set; }

        #region Constructor

        public DermalMatrixSubstituteDocumentModel()
        {
            DermalMatrixSubstituteType = string.Empty;
            DressingApplied = string.Empty;
            DressingAppliedComments = string.Empty;
            NegativeTreatmentResponseReason = string.Empty;
            PostProceduralPain = string.Empty;
            ProceduralPain = string.Empty;
            Secured = string.Empty;
            SitePrepLocation = string.Empty;
            SitePrepProvided = string.Empty;
            TimeOutTaken = string.Empty;
            TreatmentResponse = string.Empty;
            SecuredWith = new List<DressingAdhesiveModel>();
        }

        #endregion
    }
}