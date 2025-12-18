
using System;
using System.Collections.Generic;


using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ROSDocumentModel : BaseDocumentModel
    {
        public int? ROSPatientInstanceID { get; set; }
        public bool UnableToProvide { get; set; }
        public string InformationObtainedFrom { get; set; }
        public string UnableToObtainDetail { get; set; }
        public bool InformationObtainedFromPatient { get; set; }
        public bool InformationObtainedFromCareGiver { get; set; }
        public bool InformationObtainedFromChart { get; set; }
        public bool UnableToObtainInformation { get; set; }

        public List<ROSSystemModel> Systems { get; set; }

        public ROSDocumentModel()
        {
            UnableToProvide = false;
            InformationObtainedFrom = string.Empty;
            UnableToObtainDetail = string.Empty;
            Systems = new List<ROSSystemModel>();
            InformationObtainedFromPatient = false;
            InformationObtainedFromCareGiver = false;
            InformationObtainedFromChart = false;
            UnableToObtainInformation = false;
        }
    }

    public class ROSSystemModel
    {

        public int? PatientSystemID { get; set; }
        public int? FacilitySystemID { get; set; }
        public int? MasterSystemID { get; set; }

        public string Notes { get; set; }

        public bool NoComplaintsOrSymptoms { get; set; }
        public List<ROSItemModel> Items;

        public int? SortOrder { get; set; }
        public bool ShowMaleAssessmentItems { get; set; }
        public bool ShowFemaleAssessmentItems { get; set; }
       
        public string Name { get; set; }

        public ROSSystemModel()
        {
            NoComplaintsOrSymptoms = false;
            Items = new List<ROSItemModel>();
            Notes = string.Empty;
        }

    }

    public class ROSItemModel
    {
        public int? PatientItemID { get; set; }
        public int? ROSPatientInstanceID { get; set; }
        public int? PatientSystemID { get; set; }
        public bool? Answer { get; set; } // value of the enum from the control
        public string AnswerFreeText { get; set; } //Free text value from control

        //From the Master Complaint and Symptom TO that the Patient Complaint and Symptom TO inherited from
        public int? MasterComplaintAndSymptomItemID { get; set; }
        public string ComplaintAndSymptomItemName { get; set; }
        public bool Male { get; set; }
        public bool Female { get; set; }
        public bool Both { get; set; }
        public int? FacilityComplaintAndSymptomItemID { get; set; }
        public int? FacilitySystemID { get; set; }

        //Used for sorting the elements for display
        public int? ItemSortOrder { get; set; }

        //Additional properties for common assessment items on quick view.
        public bool IsCommonAssessmentItem { get; set; }
        public int? CommonAssessmentItemSortOrder { get; set; }
        public string CommonAssessmentItemGroupName { get; set; }
        public bool CommonAssessmentItemShowGrouped { get; set; }


        public ROSItemModel()
        {
            Answer = null;
            AnswerFreeText = string.Empty;
            ComplaintAndSymptomItemName = string.Empty;
            CommonAssessmentItemGroupName = string.Empty;
            IsCommonAssessmentItem = false;
        }
    }

}
