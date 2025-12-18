using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class HPIDocumentModel : BaseDocumentModel
    {

        #region Constructors

        public HPIDocumentModel()
        {
            HPIElements = new List<HPIElementModel>();
            HPIConditions = new List<HPIConditionModel>();
            HistoryOfPresentIllness = string.Empty;
            InformationObtainedFrom = string.Empty;
            UnableToObtainDetail = string.Empty;
            InformationObtainedFromPatient = false;
            InformationObtainedFromCareGiver = false;
            InformationObtainedFromChart = false;
            UnableToObtainInformation = false;
        }

        #endregion

        #region Properties

        public int? HPIPatientInstanceID { get; set; }
        
        [Display(Name = "Information Obtained From")]
        public string InformationObtainedFrom { get; set; }
        
        [Display(Name = "HPI Elements")]
        public List<HPIElementModel> HPIElements { get; set; }
        
        [Display(Name = "Chronic/Inactive Conditions")]
        public List<HPIConditionModel> HPIConditions { get; set; }
        
        [Display(Name = "Description")]
        public string HistoryOfPresentIllness { get; set; }
        
        public string UnableToObtainDetail { get; set; }
        public bool InformationObtainedFromPatient { get; set; }
        public bool InformationObtainedFromCareGiver { get; set; }
        public bool InformationObtainedFromChart { get; set; }
        public bool UnableToObtainInformation { get; set; }

        /// <summary>
        /// Computed property that combines the complex "Information Obtained From" logic from WebForms
        /// </summary>
        [Display(Name = "Information Obtained From")]
        public string InformationObtainedFromDisplay
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(InformationObtainedFrom))
                {
                    var result = InformationObtainedFrom;
                    if (!string.IsNullOrWhiteSpace(UnableToObtainDetail))
                        result += " - " + UnableToObtainDetail;
                    return result;
                }
                else if (InformationObtainedFromPatient || InformationObtainedFromCareGiver || InformationObtainedFromChart || UnableToObtainInformation)
                {
                    if (UnableToObtainInformation)
                    {
                        var result = "Unable To Obtain";
                        if (!string.IsNullOrWhiteSpace(UnableToObtainDetail))
                            result += " - " + UnableToObtainDetail;
                        return result;
                    }
                    else
                    {
                        if (InformationObtainedFromPatient && InformationObtainedFromCareGiver && InformationObtainedFromChart)
                            return "Patient, caregiver and chart";
                        else
                        {
                            var parts = new List<string>();
                            if (InformationObtainedFromPatient)
                                parts.Add("Patient");
                            if (InformationObtainedFromCareGiver)
                                parts.Add("caregiver");
                            if (InformationObtainedFromChart)
                                parts.Add("chart");
                            return string.Join(", ", parts);
                        }
                    }
                }
                return null;
            }
        }

        #endregion

    }
}
