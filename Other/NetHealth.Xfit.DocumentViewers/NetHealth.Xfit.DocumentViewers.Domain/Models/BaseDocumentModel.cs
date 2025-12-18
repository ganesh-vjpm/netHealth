
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class BaseDocumentModel
    {
        [Display(Name = "Document Type")]
        [UIHint("LabelString")]
        public string DocumentType { get; set; }
        public string DocumentName { get; set; }
        public bool HideDetailsLabel { get; set; }
        public bool UseSignatures { get; set; }
        public bool ShowHeaderFooter { get; set; }
        public bool ShowPriorVersions { get; set; }
        public bool ShowAddendums { get; set; }
        public string ExternalUrl { get; set; }
        public bool IsPdf { get; set; }
        #region visit properties
        public bool IsInitialVisit { get; set; }
        public string Discipline { get; set; }

        #endregion
        public virtual bool ShowLicenseNumber { get; set; }
        public bool PartialLayout { get; set; }
        public string BaseImageUrl { get; set; }
        public string Notes { get; set; }
        public string EnteredBy { get; set; }
        public bool ShowSignatureHeader { get; set; }
        public bool Is24HourTime { get; set; }
        public HeaderModel HeaderModel { get; set; }

       public HeaderFooterModel FooterLayout { get; set; }
        public DocumentPropertiesModel Properties { get; set; }
        
    
        public List<CustomQuestionModel> CustomQuestions { get; set; }
        public DocumentAuthorshipDataModel AuthorshipData { get; set; }
        public List<ElectronicSignatureModel> Signatures { get; set; }
        public List<DocumentTrailWithSignaturesModel> DocumentTrailWithSignatures { get; set; }

        public Dictionary<string, string> CurrentFacilitySettings { get; set; }
        public List<AddendumModel> Addendums { get; set; }

        /// <summary>
        /// Check if a setting is enabled
        /// </summary>
        /// <param name="setting"></param>
        /// <returns></returns>
        public bool HasCurrentFacilitySetting(string setting)
        {
            return CurrentFacilitySettings.ContainsKey(setting);
        }

		public bool ShouldShowField(object fieldValue)
		{
			return (CurrentFacilitySettings != null && CurrentFacilitySettings.ContainsKey("PrintAllQuestions"))
				|| (fieldValue != null && !string.IsNullOrWhiteSpace(fieldValue.ToString()));
		}

		public BaseDocumentModel()
        {
            HeaderModel = new HeaderModel();
            CustomQuestions = new List<CustomQuestionModel>();
            Properties = new DocumentPropertiesModel();
            FooterLayout = new HeaderFooterModel();
            ShowHeaderFooter = true;
            DocumentTrailWithSignatures = new List<DocumentTrailWithSignaturesModel>();
            Addendums = new List<AddendumModel>();
            Signatures = new List<ElectronicSignatureModel>();
            AuthorshipData = new DocumentAuthorshipDataModel();
        }
    }
}
