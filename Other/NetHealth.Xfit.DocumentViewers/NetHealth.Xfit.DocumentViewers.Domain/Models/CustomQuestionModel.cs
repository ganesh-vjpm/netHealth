using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class CustomQuestionModel
    {
        public string GroupName { get; set; }
        public string Question { get; set; }
        public int? QuestionID { get; set; }
        public string Answer { get; set; }

        public CustomQuestionModel()
        {
            Question = GroupName = Answer = string.Empty;
        }
    }
}
