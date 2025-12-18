using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class EducationGoalsDocumentModel : BaseDocumentModel
    {
        #region Properties

        /// <summary>
        /// Get or Set PatientHBOPreTreatmentAssessmentInstanceID
        /// </summary>
        [Display(Name = "Education Goals Assessment Instance ID")]
        public int? EducationGoalsAssessmentInstanceID { get; set; }
        /// <summary>
        /// List of <see cref="PreTreatmentChecklistItem"/>'s
        /// </summary>
        [Display(Name = "Education Goals Checklist Items")]
        public List<EducationGoalsChecklistItemModel> ChecklistItems { get; set; }

        #endregion

        #region Constructor

        public EducationGoalsDocumentModel()
        {
            ChecklistItems = new List<EducationGoalsChecklistItemModel>();
        }

        #endregion

    }

    public class EducationGoalsChecklistItemModel
    {
        /// <summary>
        /// Gets or Sets the EducationGoalsChecklistID
        /// </summary>
        [Display(Name = "Checklist ID")]
        public int? EducationGoalsChecklistID { get; set; }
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

        public EducationGoalsChecklistItemModel()
        {
            Answered = false;
            Notes = string.Empty;
            GroupName = string.Empty;
            Question = string.Empty;
        }
    }
}
