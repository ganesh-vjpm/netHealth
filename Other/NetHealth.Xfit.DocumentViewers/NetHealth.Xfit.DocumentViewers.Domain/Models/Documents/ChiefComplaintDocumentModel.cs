using System;
using System.ComponentModel.DataAnnotations;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ChiefComplaintDocumentModel : BaseDocumentModel, IInformationObtained
    {
        #region Properties
        public int? ChiefComplaintPatientInstanceID { get; set; }
        public string InformationObtainedFrom { get; set; }
        public string ChiefComplaintNotes { get; set; }
        public string UnableToObtainDetail { get; set; }
        public bool InformationObtainedFromPatient { get; set; }
        public bool InformationObtainedFromCareGiver { get; set; }
        public bool InformationObtainedFromChart { get; set; }
        public bool UnableToObtainInformation { get; set; }
        [Display(Name = "Reason for Visit")]
        public string ReasonForVisit { get; set; }

        public ChiefComplaintDocumentModel()
        {
            InformationObtainedFrom = string.Empty;
            ChiefComplaintNotes = string.Empty;
            UnableToObtainDetail = string.Empty;
            InformationObtainedFromPatient = false;
            InformationObtainedFromCareGiver = false;
            InformationObtainedFromChart = false;
            UnableToObtainInformation = false;
            ReasonForVisit = string.Empty;
        }

        #endregion

    }
}
