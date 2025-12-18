using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class EpidermalAutograftProcedureDocumentModel : ProcedureDocumentModel
    {
        public int? ProductCode { get; set; }
        
        [Display(Name = "Autograft Product")]
        public string Product { get; set; }
        
        public int? TimeOutTakenCode { get; set; }
        
        [Display(Name = "Time-Out Taken")]
        public string TimeOutTaken { get; set; }

        [Display(Name = "Performed By")]
        public string PerformedByFormatted => !string.IsNullOrEmpty(PerformedByText) && PerformedBy != null
            ? $"{PerformedByText} {PerformedBy.FormalName}, {PerformedBy.Credentials}"
            : string.Empty;
        public int? DonorSitePrepCode { get; set; }
        
        [Display(Name = "Donor Site Preparation")]
        public string DonorSitePrep { get; set; }
        
        [Display(Name = "Donor Site Preparation Other")]
        public string DonorSitePrepOther { get; set; }
        
        [Display(Name = "Application Recipient Area Size (sq cm)")]
        public float? ApplicationArea { get; set; }
        
        public int? SitePrepLocationCode { get; set; }
        
        [Display(Name = "Location of Recipient Application")]
        public string SitePrepLocation { get; set; }
        
        public int? HarvesterPlacementCode { get; set; }
        
        [Display(Name = "Harvester Placement Location")]
        public string HarvesterPlacement { get; set; }
        
        [Display(Name = "Harvester Placement Other")]
        public string HarvesterPlacementOther { get; set; }
        
        [Display(Name = "Harvester Application Time (minutes)")]
        public int? HarvesterApplicationTimeInMinutes { get; set; }
        
        public int? MicrodomeVerificationCode { get; set; }
        
        [Display(Name = "Microdome Verification")]
        public string MicrodomeVerification { get; set; }
        
        [Display(Name = "What percentage of the microdomes are translucent/shiny/raised?")]
        public string MicrodomeVerificationDetails { get; set; }
        
        [Display(Name = "Microdome Assessment Fluid")]
        public bool MicrodomeAssessmentFluid { get; set; }
        
        [Display(Name = "Microdome Assessment Dry")]
        public bool MicrodomeAssessmentDry { get; set; }
        
        [Display(Name = "Microdome Assessment Circular")]
        public bool MicrodomeAssessmentCircular { get; set; }
        
        [Display(Name = "Microdome Assessment Flat")]
        public bool MicrodomeAssessmentFlat { get; set; }
        
        [Display(Name = "Microdome Assessment Folded")]
        public bool MicrodomeAssessmentFolded { get; set; }
        
        [Display(Name = "Microdome Assessment Rolled")]
        public bool MicrodomeAssessmentRolled { get; set; }
        
        public int? TransferDrapePerforatedCode { get; set; }
        
        [Display(Name = "Transfer Drape Material")]
        public string TransferDrapeMaterial { get; set; }
        
        [Display(Name = "Transfer Drape Material Other")]
        public string TransferDrapeMaterialOther { get; set; }
        
        [Display(Name = "Transfer Drape Perforated/Meshed")]
        public string TransferDrapePerforated { get; set; }
        
        public int? GraftSecuredCode { get; set; }
        
        [Display(Name = "Graft Secured")]
        public string GraftSecured { get; set; }
        
        [Display(Name = "Graft Secured With")]
        public List<string> GraftSecurityDevices { get; set; }
        
        [Display(Name = "Graft Security Device Other")]
        public string GraftSecurityDeviceOther { get; set; }
        
        [Display(Name = "Donor Site Assessment")]
        public string DonorSiteAssessment { get; set; }
        
        [Display(Name = "Bleeding (Donor Site)")]
        public string Bleeding { get; set; }
        
        [Display(Name = "Hemostasis Achieved")]
        public string HemostasisAcheivedWith { get; set; }
        
        public int? DonorSiteDressingCode { get; set; }
        
        [Display(Name = "Donor Site Dressing")]
        public string DonorSiteDressing { get; set; }
        
        [Display(Name = "Donor Site Dressing Other")]
        public string DonorSiteDressingOther { get; set; }
        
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
        
        [Display(Name = "Guidelines Followed")]
        public bool GuidelinesFollowed { get; set; }

        [Display(Name = "Microdome Assessment after Harvest (select majority)")]
        public string MicrodomeAssessmentText 
        { 
            get 
            {
                var assessments = new List<string>();
                if (MicrodomeAssessmentFluid) assessments.Add("Fluid");
                if (MicrodomeAssessmentDry) assessments.Add("Dry");
                if (MicrodomeAssessmentCircular) assessments.Add("Circular");
                if (MicrodomeAssessmentFlat) assessments.Add("Flat");
                if (MicrodomeAssessmentFolded) assessments.Add("Folded");
                if (MicrodomeAssessmentRolled) assessments.Add("Rolled");
                return string.Join(", ", assessments);
            }
        }
        public string GuidelinesFollowedText => GuidelinesFollowed
            ? "The manufacturer instructions and guidelines were followed throughout the procedure."
            : "The manufacturer instructions and guidelines may not have been followed.";

        #region Constructor

        public EpidermalAutograftProcedureDocumentModel() : base()
        {
            Product = string.Empty;
            TimeOutTaken = string.Empty;
            DonorSitePrep = string.Empty;
            DonorSitePrepOther = string.Empty;
            SitePrepLocation = string.Empty;
            HarvesterPlacement = string.Empty;
            HarvesterPlacementOther = string.Empty;
            MicrodomeVerification = string.Empty;
            MicrodomeVerificationDetails = string.Empty;
            GraftSecured = string.Empty;
            GraftSecurityDevices = new List<string>();
            GraftSecurityDeviceOther = string.Empty;
            TransferDrapePerforated = string.Empty;
            TransferDrapeMaterial = string.Empty;
            TransferDrapeMaterialOther = string.Empty;
            DonorSiteAssessment = string.Empty;
            Bleeding = string.Empty;
            HemostasisAcheivedWith = string.Empty;
            DonorSiteDressing = string.Empty;
            DonorSiteDressingOther = string.Empty;
            ProceduralPain = string.Empty;
            PostProceduralPain = string.Empty;
            NegativeTreatmentResponseReason = string.Empty;
        }
        #endregion
        public void OverrideHeaderTitle()
        {
            if (!string.IsNullOrWhiteSpace(Properties?.Title) && HeaderModel != null)
            {
                HeaderModel.Title = $"{Properties.Title} Details";
            }
        }
    }
}