using NetHealth.DocumentEntities;
using System;

namespace NetHealth.Xfit.DocumentViewers.Domain.Entities
{
    public class FacilityEducationAssessmentBarriersToLearningSettings : FacilitySpecificTO
    {
            public int? FacilityEducationAssessmentBarriersToLearningSettingsID { get; set; }
            public int? UserID { get; set; }
            public DateTime? DateAdded { get; set; }
            public bool LearnsBest { get; set; }
            public bool SensoryImpaired { get; set; }
            public bool PhysicalDisability { get; set; }
            public bool UnableToLearn { get; set; }
            public bool UnwillingToLearn { get; set; }
            public bool LanguageImpaired { get; set; }
            public bool EmotionalDisability { get; set; }
            public bool CulturalPractices { get; set; }
            public bool LifestyleChanges { get; set; }
            public bool Immunization { get; set; }
            public bool DiseasePrevention { get; set; }
            public bool ScreeningTests { get; set; }
            public bool PatientRightsAndResponsibilities { get; set; }
            public bool SupportSystemInvolvement { get; set; }
            public bool HearingImpairment { get; set; }
            public bool VisionImpairment { get; set; }
            public bool CommunicationNeeds { get; set; }
            public bool CompletedLevelOfEducation { get; set; }
            public bool LevelOfConsciousness { get; set; }
            public bool WillingnessAndReadinessToLearn { get; set; }
            public byte? recActive { get; set;}
    }
}

