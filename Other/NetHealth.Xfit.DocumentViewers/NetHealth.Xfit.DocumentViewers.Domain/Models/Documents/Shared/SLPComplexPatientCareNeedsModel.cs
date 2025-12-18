using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared
{
    public class SLPComplexPatientCareNeedsModel : ComplexPatientCareNeedsModel
    {
        #region Trach Status
        [Display(Name = "Date of Original Trach Placement")]
        public DateTime? DateofOriginalTrachPlacement { get; set; }
        
        [Display(Name = "Date of Most Recent Trach Change")]
        public DateTime? DateofMostRecentTrachChange { get; set; }
        
        [Display(Name = "Trach Tube Type")]
        public List<OptionListBaseModel> TrachTubeType { get; set; }
        
        [Display(Name = "Size")]
        public string Size { get; set; }
        
        [Display(Name = "Size")]
        public string SizeOther { get; set; }
        
        [Display(Name = "Cuff Details")]
        public List<OptionListBaseModel> CuffDetails { get; set; }
        
        [Display(Name = "Trach Collar")]
        public bool? TrachCollar { get; set; }
        
        [Display(Name = "Trach Comments")]
        public string TrachComments { get; set; }
        #endregion

        #region Mechanical Ventilation
        [Display(Name = "Need for Mechanical Ventilation")]
        public List<OptionListBaseModel> NeedforMechanicalVentilation { get; set; }
        
        [Display(Name = "HME")]
        public bool? Hme { get; set; }
        
        [Display(Name = "HME Comments")]
        public string HmeComments { get; set; }
        
        [Display(Name = "Vent Comments")]
        public string VentComments { get; set; }
        
        [Display(Name = "Tidal Volume")]
        public new int? TidalVolume { get; set; }
        #endregion

        #region Suctioning
        [Display(Name = "Suctioning Performed")]
        public List<OptionListBaseModel> SuctioningPerformed { get; set; }
        
        [Display(Name = "Suctioning Performed By")]
        public List<OptionListBaseModel> SuctioningPerformedBy { get; set; }
        
        [Display(Name = "Secretions Description")]
        public string SecretionsDescription { get; set; }
        #endregion

        // Computed properties for section visibility
        public bool TrachStatusSectionExists => 
            DateofOriginalTrachPlacement.HasValue ||
            DateofMostRecentTrachChange.HasValue ||
            TrachTubeType?.Count > 0 ||
            !string.IsNullOrWhiteSpace(Size) ||
            !string.IsNullOrWhiteSpace(SizeOther) ||
            CuffDetails?.Count > 0 ||
            TrachCollar.HasValue ||
            !string.IsNullOrWhiteSpace(TrachComments);

        public bool MechanicalVentilationSectionExists =>
            NeedforMechanicalVentilation?.Count > 0 ||
            Hme.HasValue ||
            !string.IsNullOrWhiteSpace(HmeComments) ||
            !string.IsNullOrWhiteSpace(VentComments);

        public bool VentilationSettingsExists =>
            TidalVolume.HasValue ||
            FiO2.HasValue ||
            Peep.HasValue ||
            Rr.HasValue;

        public bool SuctioningSectionExists =>
            SuctioningPerformed?.Count > 0 ||
            SuctioningPerformedBy?.Count > 0 ||
            !string.IsNullOrWhiteSpace(SecretionsDescription);

        public bool OtherCriticalCareSectionExists =>
            !string.IsNullOrWhiteSpace(VapothermSettings) ||
            NumberOfChestTubes.HasValue ||
            !string.IsNullOrWhiteSpace(DrainsLocation) ||
            !string.IsNullOrWhiteSpace(WoundVacLocation) ||
            !string.IsNullOrWhiteSpace(Nutrition) ||
            !string.IsNullOrWhiteSpace(NutritionOther);

        public SLPComplexPatientCareNeedsModel()
        {
            TrachTubeType = new List<OptionListBaseModel>();
            CuffDetails = new List<OptionListBaseModel>();
            NeedforMechanicalVentilation = new List<OptionListBaseModel>();
            SuctioningPerformed = new List<OptionListBaseModel>();
            SuctioningPerformedBy = new List<OptionListBaseModel>();
        }
    }
}
