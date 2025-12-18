using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class IncisionAndDrainageDocumentModel : ProcedureDocumentModel
    {
        public int? BleedingCode { get; set; }
        
        [Display(Name = "Bleeding")]
        public string Bleeding { get; set; }
        
        public int? CultureSentCode { get; set; }
        
        [Display(Name = "Culture Sent")]
        public string CultureSent { get; set; }
        
        [Display(Name = "Drainage Of")]
        public List<DrainageItemModel> DrainageItems { get; set; }
        
        public int? HemostasisAchievedCode { get; set; }
        
        [Display(Name = "Hemostasis Achieved")]
        public string HemostasisAchieved { get; set; }
        
        public int? IncisionAndDrainageProcedurePatientInstanceID { get; set; }
        
        public int? IncisionAndDrainageTypeCode { get; set; }
        
        [Display(Name = "Incision And Drainage Type")]
        public string IncisionAndDrainageType { get; set; }
        
        [Display(Name = "Instrument")]
        public List<ProcedureInstrumentModel> Instruments { get; set; }
        
        [Display(Name = "Location")]
        public string LocationText { get; set; }
        
        [Display(Name = "Comments")]
        public string NegativeTreatmentResponseReason { get; set; }
        
        public int? PainControlCode { get; set; }
        
        [Display(Name = "Pain Control")]
        public string PainControl { get; set; }
        
        public int? PostProceduralPainCode { get; set; }
        
        [Display(Name = "Post Procedural Pain")]
        public string PostProceduralPain { get; set; }
        
        public int? ProceduralPainCode { get; set; }
        
        [Display(Name = "Procedural Pain")]
        public string ProceduralPain { get; set; }
        
        public int? TimeOutTakenCode { get; set; }
        
        [Display(Name = "Time-Out Taken")]
        public string TimeOutTaken { get; set; }
        
        public int? TreatmentResponseCode { get; set; }
        
        [Display(Name = "Response to Treatment")]
        public string TreatmentResponse { get; set; }
        
        //NationalHealing properties
        [Display(Name = "Other Instrument")]
        public string InstrumentOther { get; set; }

        #region Computed Properties

        [Display(Name = "Incision And Drainage Performed for")]
        public string PerformedOnWound => EntityLocation;

        [Display(Name = "Performed By")]
        public string PerformedByFormatted
        {
            get
            {
                if (string.IsNullOrEmpty(PerformedByText) && PerformedBy == null)
                    return string.Empty;

                var parts = new List<string>();
                if (!string.IsNullOrEmpty(PerformedByText))
                    parts.Add(PerformedByText);
                
                if (PerformedBy != null)
                {
                    if (!string.IsNullOrEmpty(PerformedBy.FormalName))
                        parts.Add(PerformedBy.FormalName);
                    if (!string.IsNullOrEmpty(PerformedBy.Credentials))
                        parts.Add(PerformedBy.Credentials);
                }

                return string.Join(", ", parts);
            }
        }

        [Display(Name = "Drainage Of")]
        public string DrainageItemsFormatted
        {
            get
            {
                if (DrainageItems?.Count > 0)
                {
                    var items = DrainageItems.Where(item => !string.IsNullOrEmpty(item?.Drainage))
                                           .Select(item => item.Drainage);
                    return string.Join(", ", items);
                }
                return string.Empty;
            }
        }

        [Display(Name = "Instrument")]
        public string InstrumentsFormatted
        {
            get
            {
                if (Instruments?.Count > 0)
                {
                    var instruments = Instruments.Where(inst => !string.IsNullOrEmpty(inst?.Instrument))
                                               .Select(inst => inst.Instrument);
                    return string.Join(", ", instruments);
                }
                return string.Empty;
            }
        }

        #endregion

        #region Constructor

        public IncisionAndDrainageDocumentModel()
        {
            Bleeding = string.Empty;
            CultureSent = string.Empty;
            HemostasisAchieved = string.Empty;
            IncisionAndDrainageType = string.Empty;
            LocationText = string.Empty;
            NegativeTreatmentResponseReason = string.Empty;
            PainControl = string.Empty;
            PostProceduralPain = string.Empty;
            ProceduralPain = string.Empty;
            TimeOutTaken = string.Empty;
            TreatmentResponse = string.Empty;
            DrainageItems = new List<DrainageItemModel>();
            Instruments = new List<ProcedureInstrumentModel>();
            //National Healing property
            InstrumentOther = string.Empty;
        }


        #endregion
    }
}