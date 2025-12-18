using NetHealth.DocumentEntities;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class BiopsyDocumentModel : ProcedureDocumentModel
    {
        public int? BiopsyProcedurePatientInstanceID { get; set; }
        public int? BleedingCode { get; set; }
        [Display(Name = "Bleeding")]
        public string Bleeding { get; set; }
        public int? HemostasisAchievedCode { get; set; }
        [Display(Name = "Hemostasis Achieved")]
        public string HemostasisAchieved { get; set; }
        public string ProcedureType { get; set; }
        public int? PainControlCode { get; set; }
        [Display(Name = "Pain Control")]
        public string PainControl { get; set; }
        public int? PostProceduralPainCode { get; set; }
        [Display(Name = "Post Procedural Pain")]
        public string PostProceduralPain { get; set; }
        public int? ProceduralPainCode { get; set; }
        [Display(Name = "Procedural Pain")]
        public string ProceduralPain { get; set; }
        public int? SentToPathologyCode { get; set; }
        [Display(Name = "Specimen Sent To Pathology")]
        public string SentToPathology { get; set; }
        public int? TimeOutTakenCode { get; set; }
        [Display(Name = "Time-Out Taken")]
        public string TimeOutTaken { get; set; }
        public int? TissuePunchSizeCode { get; set; }
        [Display(Name = "Size (mm)")]
        public string TissuePunchSize { get; set; }
        public int? TissuePunchUsedCode { get; set; }
        [Display(Name = "Tissue Punch")]
        public string TissuePunchUsed { get; set; }
        public int? TreatmentResponseCode { get; set; }
        [Display(Name = "Response to Treatment")]
        public string TreatmentResponse { get; set; }
        [Display(Name = "Comments")]
        public string NegativeTreatmentResponseReason { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool LocationWoundBed { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool LocationWoundMargin { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool LocationPeriUlcerTissue { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool LocationOther { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string LocationOtherDescription { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string NonWoundLocationDescription { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public int? NumberOfSpecimensTaken { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public decimal? LidocaineInjectablePercent { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string PainControlOtherDesc { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string InstrumentOtherDesc { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string HemostasisAchievedOtherDesc { get; set; }
        [Display(Name = "Instrument")]
        public List<ProcedureInstrumentModel> Instruments { get; set; }
        public DocumentVersion? Version { get; set; }

        #region Constructor

        public BiopsyDocumentModel()
        {
            Bleeding = string.Empty;
            HemostasisAchieved = string.Empty;
            NegativeTreatmentResponseReason = string.Empty;
            ProcedureType = string.Empty;
            PainControl = string.Empty;
            PostProceduralPain = string.Empty;
            ProceduralPain = string.Empty;
            SentToPathology = string.Empty;
            TimeOutTaken = string.Empty;
            TissuePunchSize = string.Empty;
            TissuePunchUsed = string.Empty;
            TreatmentResponse = string.Empty;
            LocationOtherDescription = string.Empty;
            NonWoundLocationDescription = string.Empty;
            PainControlOtherDesc = string.Empty;
            InstrumentOtherDesc = string.Empty;
            HemostasisAchievedOtherDesc = string.Empty;
            Instruments = new List<ProcedureInstrumentModel>();
        }

        #endregion

       
    }
}