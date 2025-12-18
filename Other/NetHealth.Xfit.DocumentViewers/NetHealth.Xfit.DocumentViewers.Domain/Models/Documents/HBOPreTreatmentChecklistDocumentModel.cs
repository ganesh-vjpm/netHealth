using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;



public class PreTreatmentChecklistItemModel
{
    /// <summary>
    /// Gets or Sets the PreTreatmentChecklistID
    /// </summary>
    public int? PreTreatmentChecklistID { get; set; }
    
    /// <summary>
    /// Gets or Sets whether this checklist question has been answered
    /// </summary>
    [Display(Name = "Answered")]
    public bool Answered { get; set; }
    
    /// <summary>
    /// Gets or Sets the notes associated with this questions answer
    /// </summary>
    [Display(Name = "Notes")]
    public string Notes { get; set; }
    
    /// <summary>
    /// Gets or Sets the Group name this item will appear in
    /// </summary>
    [Display(Name = "Group")]
    public string GroupName { get; set; }
    
    /// <summary>
    /// Gets or Sets the Question Text for this checklist item
    /// </summary>
    [Display(Name = "Question")]
    public string Question { get; set; }

    public PreTreatmentChecklistItemModel()
    {
        Answered = false;
        Notes = string.Empty;
        GroupName = string.Empty;
        Question = string.Empty;
    }
}


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class HBOPreTreatmentChecklistDocumentModel : BaseDocumentModel
    {
        #region Properties

        /// <summary>
        /// Get or Set PatientHBOPreTreatmentAssessmentInstanceID
        /// </summary>
        [Display(Name = "Patient HBO Pretreatment Assessment Instance ID")]
        public int? PatientHBOPreTreatmentAssessmentInstanceID { get; set; }
        
        /// <summary>
        /// List of <see cref="PreTreatmentChecklistItemModel"/>'s
        /// </summary>
        [Display(Name = "Checklist Items")]
        public List<PreTreatmentChecklistItemModel> ChecklistItems { get; set; }

        #endregion

        #region Constructor

        public HBOPreTreatmentChecklistDocumentModel()
        {
            ChecklistItems = new List<PreTreatmentChecklistItemModel>();
        }

        #endregion

      
    }
}