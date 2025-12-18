using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PatientCareGiverEducationDocumentModel : BaseDocumentModel
    {
        #region Constructor

        public PatientCareGiverEducationDocumentModel()
        {
            TeachingProvidedTo = string.Empty;
            Items = new List<PatientCareGiverItemModel>();
        }

        #endregion

        #region Properties

        [Display(Name = "Patient CareGiver Education Instance ID")]
        public int? PatientCareGiverEducationInstanceID { get; set; }

        [Display(Name = "Teaching Provided To: ")]
        public string TeachingProvidedTo { get; set; }

        [Display(Name = "Education Items")]
        public List<PatientCareGiverItemModel> Items { get; set; }

        #endregion

    }

    public class PatientCareGiverItemModel
    {
        #region Constructor

        public PatientCareGiverItemModel()
        {
            ItemName = string.Empty;
            Methods = new List<PatientCareGiverAnswerModel>();
            Responses = new List<PatientCareGiverAnswerModel>();
        }

        #endregion

        #region Properties

        [Display(Name = "Patient Education Patient CareGiver Answer ID")]
        public int? PatientEducationPatientCareGiverAnswerID { get; set; }
        
        [Display(Name = "Education Patient CareGiver Item ID")]
        public int? EducationPatientCareGiverItemID { get; set; }
        
        [Display(Name = "Facility Education Patient CareGiver Item ID")]
        public int? FacilityEducationPatientCareGiverItemID { get; set; }
        
        [Display(Name = "Answer")]
        public int? Answer { get; set; }
        
        [Display(Name = "Item Name")]
        public string ItemName { get; set; }
        
        [Display(Name = "Recommended")]
        public bool? Recommended { get; set; }
        
        [Display(Name = "Methods")]
        public List<PatientCareGiverAnswerModel> Methods { get; set; }
        
        [Display(Name = "Responses")]
        public List<PatientCareGiverAnswerModel> Responses { get; set; }

        #endregion

        #region Computed Properties

        [Display(Name = "")]
        public string FormattedAnswer
        {
            get
            {
                if (Answer == -1) return "Yes";
                if (Answer == 0) return "No";
                return string.Empty;
            }
        }

        [Display(Name = "Methods")]
        public string FormattedMethods
        {
            get
            {
                if (Answer != -1 || Methods?.Count == 0) return string.Empty;

                var formattedMethods = new List<string>();
                foreach (var method in Methods)
                {
                    if (method.CodeValue?.ToLower().Contains("written") == true)
                    {
                        var resources = new List<string>();
                        foreach (var resource in method.ProvidedResources ?? new List<PatientEducationPatientCareGiverAnswerDetailsResourceModel>())
                        {
                            if (!string.IsNullOrWhiteSpace(resource.OtherText))
                            {
                                resources.Add(resource.OtherText);
                            }
                            else if (resource.FacilityEducationPatientCareGiverItemResourceID.HasValue)
                            {
                                if (resource.IsFromCode)
                                {
                                    resources.Add($"{resource.DocumentTitle}: {resource.DocumentURL}");
                                }
                                else
                                {
                                    // Note: In the original, this would fetch from database
                                    // For now, we'll use available properties
                                    if (!string.IsNullOrWhiteSpace(resource.DocumentURL))
                                        resources.Add($"Information From: {resource.DocumentURL}");
                                    else if (!string.IsNullOrWhiteSpace(resource.DocumentTitle))
                                        resources.Add(resource.DocumentTitle);
                                }
                            }
                        }
                        formattedMethods.Add($"{method.CodeValue}({string.Join(", ", resources)})");
                    }
                    else
                    {
                        formattedMethods.Add(method.CodeValue);
                    }
                }
                return string.Join(", ", formattedMethods);
            }
        }

        [Display(Name = "Responses")]
        public string FormattedResponses
        {
            get
            {
                if (Answer != -1 || Responses?.Count == 0) return string.Empty;
                
                var responseValues = Responses.Select(r => r.CodeValue?.Trim()).Where(r => !string.IsNullOrWhiteSpace(r));
                return string.Join(", ", responseValues);
            }
        }

        public bool ShouldDisplay
        {
            get
            {
                return Answer == -1; // Only show items with Yes answer (-1)
            }
        }

        #endregion
    }

    public class PatientCareGiverAnswerModel
    {
        #region Constructor

        public PatientCareGiverAnswerModel()
        {
            CodeValue = string.Empty;
            ProvidedResources = new List<PatientEducationPatientCareGiverAnswerDetailsResourceModel>();
        }

        #endregion

        #region Properties

        [Display(Name = "Patient Education Patient CareGiver Answer Details ID")]
        public int? PatientEducationPatientCareGiverAnswerDetailsID { get; set; }
        
        [Display(Name = "Patient Education Patient CareGiver Answer ID")]
        public int? PatientEducationPatientCareGiverAnswerID { get; set; }
        
        [Display(Name = "Education Patient CareGiver Item ID")]
        public int? EducationPatientCareGiverItemID { get; set; }
        
        /// <summary>
        /// 0 if Method, 1 is Response
        /// </summary>
        [Display(Name = "Method or Response")]
        public int? MethodOrResponse { get; set; }
        
        [Display(Name = "Code")]
        public int? Code { get; set; }
        
        [Display(Name = "Code Value")]
        public string CodeValue { get; set; }
        
        [Display(Name = "Provided Resources")]
        public List<PatientEducationPatientCareGiverAnswerDetailsResourceModel> ProvidedResources { get; set; }

        #endregion
    }

    public class PatientEducationPatientCareGiverAnswerDetailsResourceModel
    {
        [Display(Name = "Patient Education Patient CareGiver Answer Details ID")]
        public int? PatientEducationPatientCareGiverAnswerDetailsID { get; set; }
        
        [Display(Name = "Facility Education Patient CareGiver Item Resource ID")]
        public int? FacilityEducationPatientCareGiverItemResourceID { get; set; }
        
        [Display(Name = "Other Text")]
        public string OtherText { get; set; }
        
        [Display(Name = "Is From Code")]
        public bool IsFromCode { get; set; }
        
        [Display(Name = "Document Title")]
        public string DocumentTitle { get; set; }
        
        [Display(Name = "Document URL")]
        public string DocumentURL { get; set; }
    }
}