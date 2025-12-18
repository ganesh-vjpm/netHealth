using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SplintEvaluationDocumentModel : BaseDocumentModel
    {
        public int? SplintEvaluationInstanceId { get; set; }
        
        [Display(Name = "One time Splint Evaluation")]
        public bool? IsOneTimeVisit { get; set; }
        
        [Display(Name = "Existing or Prior Splint Comments")]
        [UIHint("Multiline")]
        public string Comments { get; set; }
        
        public List<SplintModel> Splints { get; set; }

        public SplintEvaluationDocumentModel()
        {
            Splints = new List<SplintModel>();
        }
    }


    public class SplintModel
    {
        public int? SplintId { get; set; }
        public string SplintGuid { get; set; }
        public int? SplintEvaluationInstanceId { get; set; }
        
        [Display(Name = "Splint Name")]
        public string Name { get; set; }
        
        [Display(Name = "Right")]
        public bool? Right { get; set; }
        
        [Display(Name = "Left")]
        public bool? Left { get; set; }
        
        [Display(Name = "Dynamic/Static")]
        public int? DynamicStatic { get; set; }
        
        [Display(Name = "Prefabricated/Custom")]
        public int? PrefabricatedCustom { get; set; }
        
        [Display(Name = "Patient's adherence to wear schedule")]
        public int? CompliantNonCompliant { get; set; }
        
        [Display(Name = "Modifications")]
        [UIHint("Multiline")]
        public string Modifications { get; set; }
        
        [Display(Name = "Discontinue")]
        public bool? Discontinue { get; set; }
        
        [Display(Name = "Comments")]
        [UIHint("Multiline")]
        public string Comments { get; set; }
        
        [Display(Name = "Materials used")]
        public List<SplintEvaluationOptionModel> Materials { get; set; }
        
        [Display(Name = "Reason for splint")]
        public List<SplintEvaluationOptionModel> Reasons { get; set; }
        
        [Display(Name = "Wear schedule")]
        public List<SplintEvaluationOptionModel> WearSchedule { get; set; }
        
        public bool? HasPreviousSplint { get; set; }

        // Computed properties to match WebForms logic
        [Display(Name = "Location")]
        public string LocationDisplay
        {
            get
            {
                var locations = new List<string>();
                if (Right == true) locations.Add("Right");
                if (Left == true) locations.Add("Left");
                return locations.Any() ? string.Join(", ", locations) : "";
            }
        }

        [Display(Name = "Type")]
        public string DynamicStaticDisplay
        {
            get
            {
                return DynamicStatic.HasValue ? (DynamicStatic.Value == 1 ? "Dynamic" : "Static") : "";
            }
        }

        [Display(Name = "Construction")]
        public string PrefabricatedCustomDisplay
        {
            get
            {
                return PrefabricatedCustom.HasValue ? (PrefabricatedCustom.Value == 1 ? "Prefabricated" : "Custom") : "";
            }
        }

        [Display(Name = "Compliance")]
        public string CompliantNonCompliantDisplay
        {
            get
            {
                return CompliantNonCompliant.HasValue ? (CompliantNonCompliant.Value == 1 ? "Compliant" : "Non-Compliant") : "";
            }
        }

        [Display(Name = "Materials Used")]
        public string MaterialsDisplay
        {
            get
            {
                return Materials?.Any() == true ? 
                    string.Join(", ", Materials.Select(m => m.Text)) : "";
            }
        }

        [Display(Name = "Reasons")]
        public string ReasonsDisplay
        {
            get
            {
                return Reasons?.Any() == true ? 
                    string.Join(", ", Reasons.Select(r => r.Text)) : "";
            }
        }

        [Display(Name = "Wear Schedule")]
        public string WearScheduleDisplay
        {
            get
            {
                return WearSchedule?.Any() == true ? 
                    string.Join(", ", WearSchedule.Select(w => w.Text)) : "";
            }
        }

        [Display(Name = "Discontinue Notice")]
        public string DiscontinueDisplay
        {
            get
            {
                return Discontinue == true ? $"Discontinue use of {Name}" : "";
            }
        }

        [Display(Name = "Comments Label")]
        public string CommentsLabelDisplay
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Comments)) return "";
                
                var label = $"{Name} Comments (Precautions, Special instructions";
                if (HasPreviousSplint == true)
                {
                    label += ", Skin Conditions";
                }
                label += ")";
                return label;
            }
        }

        [Display(Name = "Splint Details")]
        public string SplintHeaderDisplay
        {
            get
            {
                var details = new List<string>();
                if (!string.IsNullOrWhiteSpace(LocationDisplay)) details.Add(LocationDisplay);
                if (!string.IsNullOrWhiteSpace(DynamicStaticDisplay)) details.Add(DynamicStaticDisplay);
                if (!string.IsNullOrWhiteSpace(PrefabricatedCustomDisplay)) details.Add(PrefabricatedCustomDisplay);
                
                if (details.Any())
                {
                    return string.Join(", ", details);
                }
                else
                {
                    return "";
                }
            }
        }

        public SplintModel()
        {
            Materials = new List<SplintEvaluationOptionModel>();
            Reasons = new List<SplintEvaluationOptionModel>();
            WearSchedule = new List<SplintEvaluationOptionModel>();
        }

    }

    public class SplintEvaluationOptionModel
    {
        public int? OptionId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? Code { get; set; }
        public string Text { get; set; }
    }
}