using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class CustomFormItemModel
    {
        [Display(Name = "Item ID")]
        public int? ItemID { get; set; }
        
        [Display(Name = "Group ID")]
        public int? GroupID { get; set; }
        
        [Display(Name = "Group Name")]
        public string GroupName { get; set; }
        
        [Display(Name = "Question")]
        public string Question { get; set; }
        
        [Display(Name = "Comment")]
        public string Comment { get; set; }
        
        [Display(Name = "Answer")]
        public string Answer { get; set; }
        
        [Display(Name = "Answer Code")]
        public int? AnswerCode { get; set; }
        
        [Display(Name = "Layout Type")]
        public int LayoutType { get; set; }
        
        [Display(Name = "Show In Progress Note")]
        public bool? ShowInProgressNote { get; set; }
        
        [Display(Name = "Fill In The Blank 1")]
        public string FillInTheBlank1 { get; set; }
        
        [Display(Name = "Fill In The Blank 2")]
        public string FillInTheBlank2 { get; set; }
        
        [Display(Name = "Fill In The Blank Answer")]
        public string FillInTheBlankAnswer { get; set; }
        
        [Display(Name = "Include Group Name In Progress Note")]
        public bool? IncludeGroupNameInProgressNote { get; set; }

        /// <summary>
        /// Computed property for displaying fill-in-the-blank format
        /// </summary>
        [Display(Name = "Fill In The Blank")]
        public string FillInTheBlankDisplay
        {
            get
            {
                if (LayoutType == 2 && (!string.IsNullOrWhiteSpace(FillInTheBlank1) || 
                    !string.IsNullOrWhiteSpace(FillInTheBlankAnswer) || 
                    !string.IsNullOrWhiteSpace(FillInTheBlank2)))
                {
                    return $"{FillInTheBlank1} {FillInTheBlankAnswer} {FillInTheBlank2}".Trim();
                }
                return string.Empty;
            }
        }

        public CustomFormItemModel()
        {
            GroupName = string.Empty;
            Question = string.Empty;
            Comment = string.Empty;
            Answer = string.Empty;
            LayoutType = 0;
            FillInTheBlank1 = string.Empty;
            FillInTheBlank2 = string.Empty;
            FillInTheBlankAnswer = string.Empty;
            IncludeGroupNameInProgressNote = null;

        }
    }
}
