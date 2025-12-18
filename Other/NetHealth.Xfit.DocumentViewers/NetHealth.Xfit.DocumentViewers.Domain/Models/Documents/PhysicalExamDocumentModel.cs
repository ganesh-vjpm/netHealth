using NetHealth.WoundExpert.ExtensionMethods;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PhysicalExamDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Physical Exam Instance ID")]
        public int? PhysicalExamInstanceID { get; set; }
        
        public List<PhysicalExamGroupModel> Groups { get; set; }
        
        [Display(Name = "Patient not eligible for Lower Extremity Neurological Exam")]
        public bool? NotEligibleForLENeurologicalExam { get; set; }

        public PhysicalExamDocumentModel()
        {
            Groups = new List<PhysicalExamGroupModel>();
        }
    }

    public class PhysicalExamGroupModel
    {
        [Display(Name = "Group ID")]
        public int? GroupID { get; set; }
        
        [Display(Name = "Group Name")]
        public string GroupName { get; set; }
        
        [Display(Name = "Notes")]
        public string Notes { get; set; }

        public string NotesDisplay => Formatting.ReplaceLineBreaksForHTML(Notes.Trim().Sanitize());

        public List<PhysicalExamItemModel> Answers { get; set; }

        public string AnswerDisplay
        {
            get
            {
                if (Answers != null)
                {
                    var sanitizedAnswers = Answers
                        .Where(answer => !string.IsNullOrEmpty(answer.Answer))
                        .Select(answer =>
                        {
                            string currentAnswer = answer.Answer.Trim().Sanitize();
                            return currentAnswer.EndsWith('.') ? currentAnswer + " " : currentAnswer + ". ";
                        });

                    return string.Join(string.Empty, sanitizedAnswers);
                }
                else
                {
                    return string.Empty;
                }
            }
        }
        
        [Display(Name = "No Complaints or Symptoms")]
        public bool NoComplaintsOrSymptoms { get; set; }


        public PhysicalExamGroupModel()
        {
            GroupName = string.Empty;
            Notes = string.Empty;
            Answers = new List<PhysicalExamItemModel>();
        }
    }

    public class PhysicalExamItemModel
    {
        [Display(Name = "Physical Exam Item ID")]
        public int? PhysicalExamItemID { get; set; }
        
        [Display(Name = "Normal")]
        public int? Normal { get; set; }
        
        [Display(Name = "Question")]
        public string Question { get; set; }
        
        [Display(Name = "Answer")]
        public string Answer { get; set; }
        
        [Display(Name = "Is Common Assessment Item")]
        public bool IsCommonAssessmentItem { get; set; }
        
        [Display(Name = "Common Assessment Item Sort Order")]
        public int? CommonAssessmentItemSortOrder { get; set; }
        
        [Display(Name = "Common Assessment Item Group Name")]
        public string CommonAssessmentItemGroupName { get; set; }
        
        [Display(Name = "Common Assessment Item Show Grouped")]
        public bool CommonAssessmentItemShowGrouped { get; set; }
        
        [Display(Name = "Master Physical Exam Item ID")]
        public int? MasterPhysicalExamItemID { get; set; }
        
        [Display(Name = "Code")]
        public string Code { get; set; }

        public PhysicalExamItemModel()
        {
            Question = string.Empty;
            Answer = string.Empty;
            Code = string.Empty;
        }
    }

    public class PhysicalExamGroupDisplayModel
    {
        [Display(Name = "Group ID")]
        public int? GroupID { get; set; }
        
        [Display(Name = "Group Name")]
        public string GroupName { get; set; }
        
        [Display(Name = "Notes")]
        public string Notes { get; set; }
        
        public List<PhysicalExamItemDisplayModel> Answers { get; set; }
        
        [Display(Name = "No Complaints or Symptoms")]
        public bool NoComplaintsOrSymptoms { get; set; }
        public PhysicalExamGroupDisplayModel()
        {
            GroupName = string.Empty;
            Notes = string.Empty;
            Answers = new List<PhysicalExamItemDisplayModel>();
        }
    }

    public class PhysicalExamItemDisplayModel
    {
        [Display(Name = "Physical Exam Item ID")]
        public int? PhysicalExamItemID { get; set; }
        
        [Display(Name = "Normal")]
        public int? Normal { get; set; }
        
        [Display(Name = "Question")]
        public string Question { get; set; }
        
        [Display(Name = "Answer")]
        public string Answer { get; set; }
        
        [Display(Name = "Answer Template")]
        public string AnswerTemplate { get; set; }
        
        [Display(Name = "Is Common Assessment Item")]
        public bool IsCommonAssessmentItem { get; set; }
        
        [Display(Name = "Common Assessment Item Show Grouped")]
        public bool CommonAssessmentItemShowGrouped { get; set; }
        
        [Display(Name = "Common Assessment Item Sort Order")]
        public int CommonAssessmentItemSortOrder { get; set; }
        
        [Display(Name = "Group ID")]
        public int? GroupID { get; set; }
        
        [Display(Name = "Master Physical Exam Item ID")]
        public int? MasterPhysicalExamItemID { get; set; }
        
        [Display(Name = "Code")]
        public string Code { get; set; }

        public PhysicalExamItemDisplayModel()
        {
            Question = string.Empty;
            Answer = string.Empty;
            AnswerTemplate = string.Empty;
            Code = string.Empty;
        }
    }
}