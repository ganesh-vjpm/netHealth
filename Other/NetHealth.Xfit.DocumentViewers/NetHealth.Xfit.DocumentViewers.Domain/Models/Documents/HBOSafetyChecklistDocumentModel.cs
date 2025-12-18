using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class SafetyChecklistItemModel
{
    /// <summary>
    /// Gets or Sets the SafetyChecklistID
    /// </summary>
    [Display(Name = "Safety Checklist ID")]
    public int? SafetyChecklistID { get; set; }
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
    [Display(Name = "Group Name")]
    public string GroupName { get; set; }
    /// <summary>
    /// Gets or Sets the Question Text for this checklist item
    /// </summary>
    [Display(Name = "Question")]
    public string Question { get; set; }

    public SafetyChecklistItemModel()
    {
        Answered = false;
        Notes = string.Empty;
        GroupName = string.Empty;
        Question = string.Empty;
    }
}

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class HBOSafetyChecklistDocumentModel : BaseDocumentModel
    {
        #region 

        /// <summary>
        /// Gets or Sets the PatientHBOSafetyAssessmentInstanceID
        /// </summary>
        [Display(Name = "Patient HBO Safety Assessment Instance ID")]
        public int? PatientHBOSafetyAssessmentInstanceID { get; set; }
        /// <summary>
        /// List of <see cref="SafetyChecklistItemModel"/>'s
        /// </summary>
        [Display(Name = "Checklist Items")]
        public List<SafetyChecklistItemModel> ChecklistItems { get; set; }

        #endregion

        #region Constructor

        public HBOSafetyChecklistDocumentModel()
        {
            ChecklistItems = new List<SafetyChecklistItemModel>();
        }

        #endregion
    }
}
