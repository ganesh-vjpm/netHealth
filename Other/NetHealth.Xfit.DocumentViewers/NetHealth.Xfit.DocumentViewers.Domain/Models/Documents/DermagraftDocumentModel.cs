using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class DermagraftDocumentModel : ProcedureDocumentModel
    {
        [Display(Name = "Dermagraft Procedure Patient Instance ID")]
        public int? DermagraftProcedurePatientInstanceID { get; set; }
        
        public int? DressingAppliedCode { get; set; }
        
        [Display(Name = "Dressing Applied to Dermagraft")]
        public string DressingApplied { get; set; }
        
        [Display(Name = "Dressing Applied")]
        public string DressingAppliedComments { get; set; }
        
        public int? PostProceduralPainCode { get; set; }
        
        [Display(Name = "Post Procedural Pain")]
        public string PostProceduralPain { get; set; }
        
        public int? ProceduralPainCode { get; set; }
        
        [Display(Name = "Procedural Pain")]
        public string ProceduralPain { get; set; }
        
        public int? SecuredCode { get; set; }
        
        [Display(Name = "Secured")]
        public string Secured { get; set; }
        
        public List<DressingAdhesiveModel> SecuredWith { get; set; }
        
        public int? SitePrepLocationCode { get; set; }
        
        [Display(Name = "Location")]
        public string SitePrepLocation { get; set; }
        
        public int? SitePrepProvidedCode { get; set; }
        
        public string SitePrepProvided { get; set; }
        
        public float? Size { get; set; }
        
        public int? TimeOutTakenCode { get; set; }
        
        [Display(Name = "Time-Out Taken")]
        public string TimeOutTaken { get; set; }
        
        public int? TreatmentResponseCode { get; set; }
        
        [Display(Name = "Response to Treatment")]
        public string TreatmentResponse { get; set; }
        
        [Display(Name = "Comments")]
        public string NegativeTreatmentResponseReason { get; set; }
        
        public float? WasteProduct { get; set; }
        
        [Display(Name = "Waste Reason")]
        public string WasteReason { get; set; }
        
        //National Healing properties
        [Display(Name = "Lot Number")]
        public string LotNumber { get; set; }
        
        [Display(Name = "Expiration Date")]
        public DateTime? ExpirationDate { get; set; }
        
        [Display(Name = "Secured With Other")]
        public string SecuredWithOther { get; set; }
        
        public bool? FollowedDirectionsForUse { get; set; }
        
        [Display(Name = "Application #")]
        public string ApplicationNumber { get; set; }
        
        [Display(Name = "Product Applied (sq cm)")]
        public float? ProductApplied { get; set; }

        // Computed properties for complex display logic
        [Display(Name = "Secured With")]
        public string SecuredWithDisplay 
        { 
            get 
            {
                if (SecuredWith?.Count > 0)
                {
                    var items = new List<string>();
                    foreach (var item in SecuredWith)
                    {
                        if (!string.IsNullOrWhiteSpace(item.Adhesive))
                            items.Add(item.Adhesive);
                    }
                    return string.Join(", ", items);
                }
                return string.Empty;
            }
        }

        [Display(Name = "Performed By")]
        public string PerformedByDisplay
        {
            get
            {
                if (PerformedBy != null && !string.IsNullOrWhiteSpace(PerformedBy.FormalName))
                {
                    return $"{PerformedByText} {PerformedBy.FormalName}, {PerformedBy.Credentials}".Trim();
                }
                return string.Empty;
            }
        }

        // Facility-specific label properties
        public string SitePrepProvidedLabel
        {
            get
            {
                return HasCurrentFacilitySetting("AccelecareClient") 
                    ? "Wound Debrided:" 
                    : "Site Prep Provided:";
            }
        }

        public string SizeLabel
        {
            get
            {
                return HasCurrentFacilitySetting("AccelecareClient") 
                    ? "Application Area (sq cm):" 
                    : "Size (sq cm):";
            }
        }

        public string WasteLabel
        {
            get
            {
                return HasCurrentFacilitySetting("AccelecareClient") 
                    ? "Product Wasted (sq cm):" 
                    : "Waste Product (sq cm):";
            }
        }

        public string FollowedDirectionsDisplay
        {
            get
            {
                return (FollowedDirectionsForUse ?? false)
                        ? "The 24 steps outlined in \"Directions for Use\" have been followed."
                        : "The 24 steps outlined in \"Directions for Use\" may not have been followed.";
            }
        }

        #region Constructor

        public DermagraftDocumentModel()
        {
            DressingApplied = string.Empty;
            DressingAppliedComments = string.Empty;
            NegativeTreatmentResponseReason = string.Empty;
            PostProceduralPain = string.Empty;
            ProceduralPain = string.Empty;
            Secured = string.Empty;
            SitePrepLocation = string.Empty;
            SitePrepProvided = string.Empty;
            TimeOutTaken = string.Empty;
            SecuredWith = new List<DressingAdhesiveModel>();
            FollowedDirectionsForUse = false;
        }

        #endregion

    }
}