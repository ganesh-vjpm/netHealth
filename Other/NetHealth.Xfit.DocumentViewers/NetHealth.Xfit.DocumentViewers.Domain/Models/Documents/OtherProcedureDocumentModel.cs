using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class OtherProcedureDocumentModel : ProcedureDocumentModel
    {
        public int? OtherProcedureInstanceID { get; set; }
        public int? FacilityProcedureID { get; set; }
        public string FacilityProcedureName { get; set; }
        public int? TimeOutTaken { get; set; }
        public string TimeOutTakenText { get; set; }
        public int? PainControl { get; set; }
        public string PainControlText { get; set; }
        public int? ProceduralPain { get; set; }
        public string ProceduralPainText { get; set; }
        public int? PostProceduralPain { get; set; }
        public string PostProceduralPainText { get; set; }
        public int? ResponseToTreatment { get; set; }
        public string ResponseToTreatmentText { get; set; }
        public string ResponseToTreatmentComments { get; set; }
        public int? BandageType { get; set; }
        public string BandageTypeText { get; set; }
        public int? Bleeding { get; set; }
        public string BleedingText { get; set; }
        public int? CompressionLayers { get; set; }
        public string CompressionLayersText { get; set; }
        public int? CompressionProductType { get; set; }
        public string CompressionProductTypeText { get; set; }
        public int? DressingApplied { get; set; }
        public string DressingAppliedText { get; set; }
        public string DressingAppliedTextField { get; set; }
        public int? ExtremityLocation { get; set; }
        public string ExtremityLocationText { get; set; }
        public int? HemostasisAchieved { get; set; }
        public string HemostasisAchievedText { get; set; }
        public List<ProcedureInstrumentModel> Instruments { get; set; }
        public int? WrapCompression { get; set; }
        public string WrapCompressionText { get; set; }

        #region Constructor

        public OtherProcedureDocumentModel()
        {
            FacilityProcedureName = string.Empty;
            Instruments = new List<ProcedureInstrumentModel>();
        }

        #endregion
       
    }
}
