using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class ApligrafDocumentModel : ProcedureDocumentModel
    {
        public int? ApligrafProcedurePatientInstanceID { get; set; }
        
        public int? TimeOutTakenCode { get; set; }
        
        [Display(Name = "Time-Out Taken")]
        public string TimeOutTaken { get; set; }
        
        public int? SitePrepProvidedCode { get; set; }
        
        [Display(Name = "Site Prep Provided")]
        public string SitePrepProvided { get; set; }
        
        public int? SitePrepLocationCode { get; set; }
        
        [Display(Name = "Location")]
        public string SitePrepLocation { get; set; }
        
        [Display(Name = "Size (sq cm)")]
        public float? Size { get; set; }
        
        [Display(Name = "Waste Product (sq cm)")]
        public float? WasteProduct { get; set; }
        
        [Display(Name = "Waste Reason")]
        public string WasteReason { get; set; }
        
        [Display(Name = "Lot #")]
        public string LotNum { get; set; }
        
        [Display(Name = "Order #")]
        public string OrderNum { get; set; }
        
        [Display(Name = "Expiration Date")]
        public DateTime? ExpirationDate { get; set; }
        
        public int? FenestratedCode { get; set; }
        
        [Display(Name = "Fenestrated")]
        public string Fenestrated { get; set; }
        
        public List<ProcedureInstrumentModel> FenestratedInstruments { get; set; }
        
        public int? SecuredCode { get; set; }
        
        [Display(Name = "Secured")]
        public string Secured { get; set; }
        
        public List<DressingAdhesiveModel> SecuredWith { get; set; }
        
        [Display(Name = "Secured With Other")]
        public string SecuredWithOther { get; set; }
        
        public int? DressingAppliedCode { get; set; }
        
        [Display(Name = "Dressing Applied to Apligraf")]
        public string DressingApplied { get; set; }
        
        [Display(Name = "Dressing Applied")]
        public string DressingAppliedComments { get; set; }
        
        public int? ProceduralPainCode { get; set; }
        
        [Display(Name = "Procedural Pain")]
        public string ProceduralPain { get; set; }
        
        public int? PostProceduralPainCode { get; set; }
        
        [Display(Name = "Post Procedural Pain")]
        public string PostProceduralPain { get; set; }
        
        public int? TreatmentResponseCode { get; set; }
        
        [Display(Name = "Response to Treatment")]
        public string TreatmentResponse { get; set; }
        
        [Display(Name = "Comments")]
        public string NegativeTreatmentResponseReason { get; set; }
        
        [Display(Name = "Application #")]
        public string ApplicationNumber { get; set; }
        
        [Display(Name = "Product Applied (sq cm)")]
        public float? ProductApplied { get; set; }

        // Computed properties for complex logic
        [Display(Name = "Apligraf Application for Assessment")]
        public string PerformedOnWound => EntityLocation;

        [Display(Name = "Performed By")]
        public string PerformedByFormatted => !string.IsNullOrEmpty(PerformedByText) && PerformedBy != null 
            ? $"{PerformedByText} {PerformedBy.FormalName}, {PerformedBy.Credentials}" 
            : string.Empty;

        [Display(Name = "Instrument")]
        public string FenestratedInstrumentsFormatted => 
            FenestratedInstruments?.Any() == true 
                ? string.Join(", ", FenestratedInstruments.Select(i => i.Instrument)) 
                : string.Empty;

        [Display(Name = "Secured With")]
        public string SecuredWithFormatted => 
            SecuredWith?.Any() == true 
                ? string.Join(", ", SecuredWith.Select(s => s.Adhesive)) 
                : string.Empty;

        [Display(Name = "Expiration Date")]
        public string ExpirationDateFormatted =>
            ExpirationDate.HasValue
                ? ExpirationDate.Value.ToShortDateString()
                : string.Empty;

        #region Constructor

        public ApligrafDocumentModel() : base()
        {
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

            FenestratedInstruments = new List<ProcedureInstrumentModel>();
            SecuredWith = new List<DressingAdhesiveModel>();

        }

        #endregion

    }
}