using System;
using System.Collections.Generic;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SkinSubstituteProcedureDocumentModel : ProcedureDocumentModel
    {
        public int? FacilityID { get; set; }
        public int? SkinSubstituteProcedurePatientInstanceID { get; set; }
        public string Product { get; set; }
        public int? TimeOutTakenCode { get; set; }
        public string TimeOutTaken { get; set; }
        public int? SitePrepProvidedCode { get; set; }
        public string SitePrepProvided { get; set; }
        public int? SitePrepLocationCode { get; set; }
        public string SitePrepLocation { get; set; }
        public float? Size { get; set; }
        public string SizeLabel { get; set; }
        public float? WasteProduct { get; set; }
        public string WasteReason { get; set; }
        public string LotNum { get; set; }
        public string OrderNum { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? FenestratedCode { get; set; }
        public string Fenestrated { get; set; }
        public List<ProcedureInstrumentModel> FenestratedInstruments { get; set; }
        public int? SecuredCode { get; set; }
        public string Secured { get; set; }
        public List<DressingAdhesiveModel> SecuredWith { get; set; }
        public string SecuredWithOther { get; set; }
        public int? DressingAppliedCode { get; set; }
        public string DressingApplied { get; set; }
        public string DressingAppliedComments { get; set; }
        public int? ProceduralPainCode { get; set; }
        public string ProceduralPain { get; set; }
        public int? PostProceduralPainCode { get; set; }
        public string PostProceduralPain { get; set; }
        public int? TreatmentResponseCode { get; set; }
        public string TreatmentResponse { get; set; }
        public string NegativeTreatmentResponseReason { get; set; }
        public string ApplicationNumber { get; set; }
        public float? ProductApplied { get; set; }
        public bool FollowedDirectionsForUse { get; set; }
        public int? SkinSubstituteProcedureID { get; set; }
        public int? FacilitySkinSubstituteProcedureID { get; set; }
        public float? ApplicationArea { get; set; }

        #region Constructor

        public SkinSubstituteProcedureDocumentModel() : base()
        {
            Product = string.Empty;
            DressingApplied = string.Empty;
            DressingAppliedComments = string.Empty;
            Fenestrated = string.Empty;
            LotNum = string.Empty;
            NegativeTreatmentResponseReason = string.Empty;
            OrderNum = string.Empty;
            PostProceduralPain = string.Empty;
            ProceduralPain = string.Empty;
            Secured = string.Empty;
            SecuredWithOther = string.Empty;
            SitePrepProvided = string.Empty;
            SitePrepLocation = string.Empty;
            TimeOutTaken = string.Empty;
            TreatmentResponse = string.Empty;
            WasteReason = string.Empty;
            SizeLabel = string.Empty;

            FenestratedInstruments = new List<ProcedureInstrumentModel>();
            SecuredWith = new List<DressingAdhesiveModel>();

        }

        #endregion

    }
}