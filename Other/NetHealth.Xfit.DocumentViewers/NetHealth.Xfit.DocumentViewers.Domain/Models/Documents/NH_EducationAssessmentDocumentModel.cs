

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NH_EducationAssessmentDocumentModel : BaseDocumentModel
    {
        public int? EducationAssessmentInstanceID { get; set; }
        public int? PrimaryLearnerAssessedCode { get; set; }
        public string PrimaryLearnerAssessed { get; set; }
        public string Caregiver { get; set; }
        public string ReasonNotPrimaryLearner { get; set; }
        public bool ExternalFacility { get; set; }
        public string ExternalFacilityName { get; set; }

        // Learning Preferences/Education Level/Primary Language
        public bool Explanation { get; set; }
        public bool Demonstration { get; set; }
        public bool Video { get; set; }
        public bool CommunicationBoard { get; set; }
        public bool PrintedMaterial { get; set; }
        public int? HighestEducationLevelCode { get; set; }
        public string HighestEducationLevel { get; set; }
        public int? PreferredLanguageCode { get; set; }
        public string PreferredLanguage { get; set; }
        public string OtherLanguage { get; set; }

        // Cognitive Barrier Assessment/Beliefs
        public int? LanguageBarrierCode { get; set; }
        public string LanguageBarrier { get; set; }
        public string LanguageBarrierDescription { get; set; }
        public int? TranslatorNeededCode { get; set; }
        public string TranslatorNeeded { get; set; }
        public bool HospitalEmployedLanguageInterpreter { get; set; }
        public bool ContractInterpretingService { get; set; }
        public bool TrainedBiLingualStaff { get; set; }
        public int? MemoryDeficitCode { get; set; }
        public string MemoryDeficit { get; set; }
        public string MemoryDeficitDescription { get; set; }
        public int? EmotionalBarrierCode { get; set; }
        public string EmotionalBarrier { get; set; }
        public string EmotionalBarrierDescription { get; set; }
        public int? BeliefsAffectingCareCode { get; set; }
        public string BeliefsAffectingCare { get; set; }
        public string BeliefsAffectingCareDescription { get; set; }

        // Physical Barrier Assessment
        public int? ImpairedVisionCode { get; set; }
        public string ImpairedVision { get; set; }
        public bool Glasses { get; set; }
        public bool Contacts { get; set; }
        public bool LegallyBlind { get; set; }
        public string OtherImpairedVision { get; set; }
        public int? ImpairedHearingCode { get; set; }
        public string ImpairedHearing { get; set; }
        public bool CompleteLoss { get; set; }
        public bool HearingAid { get; set; }
        public string OtherImpairedHearing { get; set; }
        public int? DecreasedHandDexterityCode { get; set; }
        public string DecreasedHandDexterity { get; set; }
        public string Limitations { get; set; }

        // Knowledge/Comprehension Assessment
        public int? KnowledgeLevelCode { get; set; }
        public string KnowledgeLevel { get; set; }
        public int? ComprehensionLevelCode { get; set; }
        public string ComprehensionLevel { get; set; }

        // Motivation Assessment
        public int? AnxietyLevelCode { get; set; }
        public string AnxietyLevel { get; set; }
        public int? CooperationCode { get; set; }
        public string Cooperation { get; set; }
        public int? EducationImportanceCode { get; set; }
        public string EducationImportance { get; set; }
        public int? InterestInHealthCode { get; set; }
        public string InterestInHealth { get; set; }
        public int? PerceptionCode { get; set; }
        public string Perception { get; set; }


        public NH_EducationAssessmentDocumentModel()
        {
            PrimaryLearnerAssessed = string.Empty;
            Caregiver = string.Empty;
            ReasonNotPrimaryLearner = string.Empty;
            ExternalFacility = false;
            ExternalFacilityName = string.Empty;
            Explanation = false;
            Demonstration = false;
            Video = false;
            CommunicationBoard = false;
            PrintedMaterial = false;
            HighestEducationLevel = string.Empty;
            PreferredLanguage = string.Empty;
            OtherLanguage = string.Empty;
            LanguageBarrier = string.Empty;
            LanguageBarrierDescription = string.Empty;
            TranslatorNeeded = string.Empty;
            HospitalEmployedLanguageInterpreter = false;
            ContractInterpretingService = false;
            TrainedBiLingualStaff = false;
            MemoryDeficit = string.Empty;
            MemoryDeficitDescription = string.Empty;
            EmotionalBarrier = string.Empty;
            EmotionalBarrierDescription = string.Empty;
            BeliefsAffectingCare = string.Empty;
            BeliefsAffectingCareDescription = string.Empty;
            ImpairedVision = string.Empty;
            Glasses = false;
            Contacts = false;
            LegallyBlind = false;
            OtherImpairedVision = string.Empty;
            ImpairedHearing = string.Empty;
            CompleteLoss = false;
            HearingAid = false;
            OtherImpairedHearing = string.Empty;
            DecreasedHandDexterity = string.Empty;
            Limitations = string.Empty;
            KnowledgeLevel = string.Empty;
            ComprehensionLevel = string.Empty;
            AnxietyLevel = string.Empty;
            Cooperation = string.Empty;
            EducationImportance = string.Empty;
            InterestInHealth = string.Empty;
            Perception = string.Empty;
        }
    }
}
