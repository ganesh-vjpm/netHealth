using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    #region Helper Types

    /// <summary>
    /// Base type to use that basically represents a code table value.
    /// </summary>
    public class BarriersToLearningBaseItemModel
    {
        public int? Code { get; set; }
        public string Value { get; set; }

        public BarriersToLearningBaseItemModel()
        {
            Value = string.Empty;
        }
    }

    public class CommunicationNeedModel : BarriersToLearningBaseItemModel
    { }

    public class HearingImpairmentModel : BarriersToLearningBaseItemModel
    { }

    public class VisionImpairmentModel : BarriersToLearningBaseItemModel
    { }

    /// <summary>
    /// Use BaseItem, but add on a Notes field
    /// </summary>
    public class BarriersToLearningItemModel : BarriersToLearningBaseItemModel
    {
        [Display(Name = "Notes")]
        public string Notes { get; set; }

        public BarriersToLearningItemModel()
          : base()
        {
            Notes = string.Empty;
        }
    }

    #endregion

   
    public class EducationBarriersToLearningDocumentModel : BaseDocumentModel
    {
        #region Properties

        public int? EducationAssessmentBarriersToLearningInstanceID { get; set; }

        public int? LearnsBestCode { get; set; }
        [Display(Name = "How do you learn best")]
        public string LearnsBest { get; set; }
        public int? SensoryImpairedCode { get; set; }
        [Display(Name = "Sensory Impaired")]
        public string SensoryImpaired { get; set; }
        public int? UnableToLearnCode { get; set; }
        [Display(Name = "Unable to Learn")]
        public string UnableToLearn { get; set; }
        public int? UnwillingToLearnCode { get; set; }
        [Display(Name = "Unwilling to Learn")]
        public string UnwillingToLearn { get; set; }
        public int? LanguageImpairedCode { get; set; }
        [Display(Name = "Language Impaired")]
        public string LanguageImpaired { get; set; }
        public int? HearingImpairmentCode { get; set; }
        [Display(Name = "Hearing Impairment")]
        public string HearingImpairment { get; set; }
        public int? VisionImpairmentCode { get; set; }
        [Display(Name = "Vision Impairment")]
        public string VisionImpairment { get; set; }
        public int? LevelOfConsciousnessCode { get; set; }
        [Display(Name = "Level of Consciousness")]
        public string LevelOfConsciousness { get; set; }
        public int? CompletedLevelOfEducationCode { get; set; }
        [Display(Name = "Completed Level of Education")]
        public string CompletedLevelOfEducation { get; set; }
        public int? WillingnessAndReadinessToLearnCode { get; set; }
        [Display(Name = "Willingness and Readiness to Learn")]
        public string WillingnessAndReadinessToLearn { get; set; }
        [Display(Name = "Preferred Language")]
        public string PreferredLanguage { get; set; }

        [Display(Name = "Physical Disability")]
        public BarriersToLearningItemModel PhysicalDisability { get; set; }
        [Display(Name = "Emotional Disability")]
        public BarriersToLearningItemModel EmotionalDisability { get; set; }
        [Display(Name = "Cultural / Religious Practices")]
        public BarriersToLearningItemModel CulturalPractices { get; set; }
        [Display(Name = "Lifestyle Changes Needed")]
        public BarriersToLearningItemModel LifeStyleChanges { get; set; }
        [Display(Name = "Immunization")]
        public BarriersToLearningItemModel Immunization { get; set; }
        [Display(Name = "Disease Prevention")]
        public BarriersToLearningItemModel DiseasePrevention { get; set; }
        [Display(Name = "Screening Tests Recommended")]
        public BarriersToLearningItemModel ScreeningTests { get; set; }
        [Display(Name = "Patient Rights and Responsibilities")]
        public BarriersToLearningItemModel PatientRightsAndResponsibilities { get; set; }
        [Display(Name = "Support System Involvement")]
        public BarriersToLearningItemModel SupportSystemInvolvement { get; set; }

        [Display(Name = "Communication Needs")]
        public List<CommunicationNeedModel> CommunicationNeeds { get; set; }
        [Display(Name = "Hearing Impairment Details")]
        public List<HearingImpairmentModel> HearingImpairments { get; set; }
        [Display(Name = "Vision Impairment Details")]
        public List<VisionImpairmentModel> VisionImpairments { get; set; }

        #endregion



        #region Constructors

        public EducationBarriersToLearningDocumentModel()
        {
            LearnsBest = string.Empty;
            SensoryImpaired = string.Empty;
            UnableToLearn = string.Empty;
            UnwillingToLearn = string.Empty;
            LanguageImpaired = string.Empty;
            HearingImpairment = string.Empty;
            VisionImpairment = string.Empty;
            LevelOfConsciousness = string.Empty;
            CompletedLevelOfEducation = string.Empty;
            WillingnessAndReadinessToLearn = string.Empty;
            PreferredLanguage = string.Empty;

            PhysicalDisability = new BarriersToLearningItemModel();
            EmotionalDisability = new BarriersToLearningItemModel();
            CulturalPractices = new BarriersToLearningItemModel();
            LifeStyleChanges = new BarriersToLearningItemModel();
            Immunization = new BarriersToLearningItemModel();
            DiseasePrevention = new BarriersToLearningItemModel();
            ScreeningTests = new BarriersToLearningItemModel();
            PatientRightsAndResponsibilities = new BarriersToLearningItemModel();
            SupportSystemInvolvement = new BarriersToLearningItemModel();

            CommunicationNeeds = new List<CommunicationNeedModel>();
            HearingImpairments = new List<HearingImpairmentModel>();
            VisionImpairments = new List<VisionImpairmentModel>();
        }

        #endregion
    }
}
