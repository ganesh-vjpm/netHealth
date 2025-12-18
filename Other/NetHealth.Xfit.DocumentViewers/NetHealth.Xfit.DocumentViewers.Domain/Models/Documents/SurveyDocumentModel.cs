
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    /// <summary>
    /// Class used for survay answers (tbl_PatientSurveyAnswer)
    /// </summary>
    public class PatientSurveyAnswerModel
    {
        //public int? PatientSurveyAnswerID { get; set; }
        public int? SurveyID { get; set; }
        public int? SurveyGroupID { get; set; }
        public string GroupName { get; set; }
        public int? SurveyQuestionID { get; set; }
        public string Question { get; set; }
        public string Response { get; set; }
        public string ResponseText { get; set; }
        public int? AnswerType { get; set; }
        //public DateTime? DateAdded { get; set; }

        public PatientSurveyAnswerModel()
        {
            GroupName = string.Empty;
            Question = string.Empty;
            Response = string.Empty;
            ResponseText = string.Empty;
        }
    }

   
    public class SurveyDocumentModel : BaseDocumentModel
    {

        #region Properties

        public int? PatientSurveyID { get; set; }
        public int? SurveyID { get; set; }
        public DateTime? PatientSurveyDate { get; set; }

        public List<PatientSurveyAnswerModel> PatientSurveyAnswers { get; set; }

        #endregion

        #region Constructors

        public SurveyDocumentModel()
        {
            PatientSurveyAnswers = new List<PatientSurveyAnswerModel>();
        }

        #endregion
    }

}
