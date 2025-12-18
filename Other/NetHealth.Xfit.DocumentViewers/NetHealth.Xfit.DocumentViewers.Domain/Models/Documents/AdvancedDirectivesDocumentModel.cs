using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class AdvancedDirectivesDocumentModel : BaseDocumentModel
    {
        #region Properties
        public int? AdvancedDirectivesPatientInstanceID { get; set; }

        //NationalHealing properties
        // PFSH
        public List<FamilySocialHistoryDirectiveItemModel> AdvancedDirectiveItems { get; set; }

        //PQRS Measure 47 Data Points
        [Display(Name = "Unable to Discuss Advanced Care Plan")]
        public bool PQRSMeasure47UnableToDiscussPlan { get; set; }
        
        [Display(Name = "Advanced Care Plan Discussed")]
        public bool? PQRSMeasure47PlanDiscussed { get; set; }

        [Display(Name = "Unable to Discuss Plan Answer")]
        public string PQRSMeasure47UnableToDiscussPlanAnswer { get; set; }
        
        [Display(Name = "Advanced Care Plan Discussed With")]
        public string PQRSMeasure47PlanDiscussedAnswer { get; set; }
        
        [Display(Name = "Surrogate Decision Maker")]
        public string SurrogateName { get; set; }
        
        [Display(Name = "Advanced Care Plan Declined")]
        public string AdvancedCarePlanDeclined { get; set; }

        // Computed property for Advanced Directive Items display
        [Display(Name = "Advanced Directives and Instructions")]
        public string AdvancedDirectiveItemsDisplay
        {
            get
            {
                if (AdvancedDirectiveItems?.Count > 0)
                {
                    var items = new List<string>();
                    foreach (var item in AdvancedDirectiveItems)
                    {
                        var display = item.ItemTypeName;
                        if (!string.IsNullOrEmpty(item.Answer))
                        {
                            display += " - " + item.Answer;
                        }
                        items.Add(display);
                    }
                    return string.Join(", ", items);
                }
                return null;
            }
        }

        #endregion

        #region Constructor
        public AdvancedDirectivesDocumentModel()
        {
            AdvancedDirectiveItems = new List<FamilySocialHistoryDirectiveItemModel>();
            PQRSMeasure47UnableToDiscussPlanAnswer = string.Empty;
            PQRSMeasure47PlanDiscussedAnswer = string.Empty;
            SurrogateName = string.Empty;
            AdvancedCarePlanDeclined = string.Empty;

            //NationalHealing property
        }
        #endregion

    }
}
