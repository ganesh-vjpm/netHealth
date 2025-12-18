using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NH_PatientCaregiverEducationDocumentModel : BaseDocumentModel
    {
        public int? PatientCareGiverEducationInstanceID { get; set; }
        public bool EducationProvidedToPatient { get; set; }
        public bool EducationProvidedToCaregiver { get; set; }
        public string EducationProvidedToDescription { get; set; }
        public List<NH_PatientCaregiverEducationTopicModel> EducationTopics { get; set; }

        public NH_PatientCaregiverEducationDocumentModel()
        {
            EducationProvidedToPatient = false;
            EducationProvidedToCaregiver = false;
            EducationProvidedToDescription = string.Empty;
            EducationTopics = new List<NH_PatientCaregiverEducationTopicModel>();
        }
    }

    public class NH_PatientCaregiverEducationTopicModel
    {
        public int? EducationTopicID { get; set; }
        public string TopicName { get; set; }
        public string OtherHandoutProvidedName { get; set; }
        public List<NH_EducationHandoutModel> HandoutsProvided { get; set; }
        public List<NH_EducationMethodModel> MethodsUsed { get; set; }
        public List<NH_EducationResponseModel> ResponsesReceived { get; set; }

        public NH_PatientCaregiverEducationTopicModel()
        {
            TopicName = string.Empty;
            OtherHandoutProvidedName = string.Empty;
            HandoutsProvided = new List<NH_EducationHandoutModel>();
            MethodsUsed = new List<NH_EducationMethodModel>();
            ResponsesReceived = new List<NH_EducationResponseModel>();
        }
    }

    public class NH_EducationHandoutModel
    {
        public int? EducationHandoutID { get; set; }
        public string HandoutName { get; set; }

        public NH_EducationHandoutModel()
        {
            HandoutName = string.Empty;
        }
    }

    public class NH_EducationMethodModel
    {
        public int? Code { get; set; }
        public string Method { get; set; }

        public NH_EducationMethodModel()
        {
            Method = string.Empty;
        }
    }

    public class NH_EducationResponseModel
    {
        public int? Code { get; set; }
        public string Response { get; set; }

        public NH_EducationResponseModel()
        {
            Response = string.Empty;
        }
    }
}
