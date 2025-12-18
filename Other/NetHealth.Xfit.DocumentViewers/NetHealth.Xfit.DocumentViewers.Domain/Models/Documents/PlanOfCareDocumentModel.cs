using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class PlanOfCareDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Plan of Care Instance ID")]
        public int? PlanOfCareInstanceID { get; set; }

        [Display(Name = "Protocols")]
        public List<ProtocolModel> Protocols { get; set; }

        public PlanOfCareDocumentModel()
        {
            Protocols = new List<ProtocolModel>();
        }
    }

    public class ProtocolModel
    {
        [Display(Name = "Protocol ID")]
        public int? ProtocolID { get; set; }
        
        [Display(Name = "Protocol")]
        public string ProtocolDescription { get; set; }
        
        [Display(Name = "Health Concern")]
        public bool? HealthConcern { get; set; }
        
        [Display(Name = "Goal")]
        public bool Goal { get; set; }
        
        [Display(Name = "Steps")]
        public List<StepModel> Steps { get; set; }
        
        [Display(Name = "SNOMED Code")]
        public string SNOMEDCode { get; set; }
        
        [Display(Name = "SNOMED ID")]
        public string SNOMEDId { get; set; }
        
        [Display(Name = "SNOMED Description")]
        public string SNOMEDDescription { get; set; }

        public ProtocolModel()
        {
            ProtocolDescription = string.Empty;
            HealthConcern = null;
            Steps = new List<StepModel>();
            SNOMEDCode = string.Empty;
            SNOMEDId = string.Empty;
            SNOMEDDescription = string.Empty;
        }
    }

    public class StepModel
    {
        [Display(Name = "Step ID")]
        public int? StepID { get; set; }
        
        [Display(Name = "Step")]
        public string StepDescription { get; set; }
        
        [Display(Name = "Sort Order")]
        public int? SortOrder { get; set; }
        
        [Display(Name = "Products")]
        public List<ProductModel> Products { get; set; }
        
        [Display(Name = "Status")]
        public string PlanOfCareStatusID { get; set; }
        
        [Display(Name = "Status Date")]
        public DateTime? PlanOfCareStatusDate { get; set; }

        [Display(Name = "Date")]
        public string FormattedPlanOfCareStatusDate => PlanOfCareStatusDate?.ToString("MM/dd/yyyy");

        [Display(Name = "Notes")]
        public string PlanOfCareNotes { get; set; }

        public StepModel()
        {
            StepDescription = string.Empty;
            Products = new List<ProductModel>();
            PlanOfCareNotes = string.Empty;
            PlanOfCareStatusID = string.Empty;
        }
    }

    public class ProductModel
    {
        [Display(Name = "Product ID")]
        public int? ProductID { get; set; }
        
        [Display(Name = "Product")]
        public string ProductName { get; set; }

        public ProductModel()
        {
            ProductName = string.Empty;
        }
    }
}
