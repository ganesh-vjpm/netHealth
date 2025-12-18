
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SpeechLanguageEvaluationDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Speech Language Evaluation ID")]
        public int? SpeechLanguageEvaluationId { get; set; }

        // Section Models
        public OralMechanicalExamModel OralMechanicalExam { get; set; }
        public MotorSpeechExamModel MotorSpeechExam { get; set; }
        public LanguageAssessmentModel LanguageAssessment { get; set; }

        // Legacy properties for backward compatibility (kept for mapping)
        public bool? IsOralExamUnremarkable { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LabialRomStrengthCoordination { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LingualRomStrengthCoordination { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> VelarRomStrengthCoordination { get; set; }
        public string OralExamComments { get; set; }

        public bool? IsMotorSpeechExamInNormalLimits { get; set; }
        public bool? RespirationWfl { get; set; }
        public string RespirationWflComments { get; set; }
        public bool? PhonationWfl { get; set; }
        public string PhonationWflComments { get; set; }
        public bool? ResonanceWfl { get; set; }
        public string ResonanceWflComments { get; set; }
        public bool? ArticulationWfl { get; set; }
        public string ArticulationWflComments { get; set; }
        public bool? ProsodyWfl { get; set; }
        public string ProsodyWflComments { get; set; }
        public bool? SpeechIntelligibilityWfl { get; set; }
        public string SpeechIntelligibilityWflComments { get; set; }
        public List<OptionListBaseModel> DysarthriaType { get; set; }
        public string ApraxiaComments { get; set; }
        public bool? OralAgilityDiadochokineticRates { get; set; }
        public string OralAgilityComments { get; set; }
        public string MotorExamComments { get; set; }

        public bool? IsVerbalExpressionWfl { get; set; }
        public string IsVerbalExpressionWflComments { get; set; }
        public string ExpressiveLanguageImpairmentRating { get; set; }
        public List<OptionListBaseModel> VerbalExpressionStrengths { get; set; }
        public List<OptionListBaseModel> VerbalExpressionWeaknesses { get; set; }
        public string ExpressiveLanguagePointOfBreakdown { get; set; }
        public List<OptionListBaseModel> ParaphasicErrors { get; set; }
        public bool? ExpressiveLanguageResponsiveToCues { get; set; }
        public string ExpressiveLanguageResponsiveToCuesComments { get; set; }
        public string CommunicativeEffectiveness { get; set; }

        public string WrittenExpressiveLanguageImpairmentRating { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> WrittenExpressionStrengths { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> WrittenExpressionWeaknesses { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> WrittenParaphasicErrors { get; set; }
        public bool? WrittenResponsiveToCues { get; set; }
        public string WrittenResponsiveToCuesComments { get; set; }
        public string WrittenCommunicativeEffectiveness { get; set; }

        public string WrittenExpression { get; set; }
        public string WrittenExpressionComments { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> PrimaryMeansExpressiveCommunication { get; set; }
        public string ExpressiveLanguageComments { get; set; }

        public bool? IsAuditoryComprehensionWfl { get; set; }
        public string ReceptiveLanguageImpairmentRating { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> AuditoryComprehensionStrengths { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> AuditoryComprehensionWeaknesses { get; set; }
        public string ReceptiveLanguagePointOfBreakdown { get; set; }
        public bool? ReceptiveLanguageResponsiveToCues { get; set; }
        public string ReceptiveLanguageResponsiveToCuesComments { get; set; }
        public string ReadingComprehensionWfl { get; set; }
        public string ReadingComprehensionWflComments { get; set; }
        public string ReadingReceptiveLanguageImpairmentRating { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> ReadingComprehensionStrengths { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> ReadingComprehensionWeaknesses { get; set; }
        public bool? ReadingReceptiveLanguageResponsiveToCues { get; set; }
        public string ReadingReceptiveLanguageResponsiveToCuesComments { get; set; }
        public string ReceptiveLanguageComments { get; set; }

        #region Oral Mechanical Exam (Legacy - now use OralMechanicalExam property)
        public bool? OralExamUnRemarkable { get; set; }
        public List<OptionListBaseModel> FacialSymmetry { get; set; }
        public List<OptionListBaseModel> NaturalDentition { get; set; }
        public bool? NaturalDentitionIntact { get; set; }
        public bool? LabialIntact { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LabialRom { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LabialStrength { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LabialCoordination { get; set; }

        public bool? LingualIntact { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LingualRom { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LingualStrength { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LingualCoordination { get; set; }

        public bool? VelarIntact { get; set; }
        public List<OptionListBaseModel> VelarElevation { get; set; }

        public bool? VocalWFL { get; set; }
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> VocalQuality { get; set; }
        public string OralMechComments { get; set; }
        #endregion

        public SpeechLanguageEvaluationDocumentModel()
        {
            // Initialize section models
            OralMechanicalExam = new OralMechanicalExamModel();
            MotorSpeechExam = new MotorSpeechExamModel();
            LanguageAssessment = new LanguageAssessmentModel();

            // Legacy collections for backward compatibility
            LabialRomStrengthCoordination = new List<OptionListBaseModel>();
            LingualRomStrengthCoordination = new List<OptionListBaseModel>();
            VelarRomStrengthCoordination = new List<OptionListBaseModel>();
            DysarthriaType = new List<OptionListBaseModel>();
            ParaphasicErrors = new List<OptionListBaseModel>();
            AuditoryComprehensionStrengths = new List<OptionListBaseModel>();
            AuditoryComprehensionWeaknesses = new List<OptionListBaseModel>();
            FacialSymmetry = new List<OptionListBaseModel>();
            NaturalDentition = new List<OptionListBaseModel>();
            LabialRom = new List<OptionListBaseModel>();
            LabialStrength = new List<OptionListBaseModel>();
            LabialCoordination = new List<OptionListBaseModel>();
            LingualRom = new List<OptionListBaseModel>();
            LingualStrength = new List<OptionListBaseModel>();
            LingualCoordination = new List<OptionListBaseModel>();
            VelarElevation = new List<OptionListBaseModel>();
            VocalQuality = new List<OptionListBaseModel>();
            WrittenExpressionStrengths = new List<OptionListBaseModel>();
            WrittenExpressionWeaknesses = new List<OptionListBaseModel>();
            WrittenParaphasicErrors = new List<OptionListBaseModel>();
            PrimaryMeansExpressiveCommunication = new List<OptionListBaseModel>();
            ReadingComprehensionStrengths = new List<OptionListBaseModel>();
            ReadingComprehensionWeaknesses = new List<OptionListBaseModel>();
            VerbalExpressionStrengths = new List<OptionListBaseModel>();
            VerbalExpressionWeaknesses = new List<OptionListBaseModel>();
        }

        /// <summary>
        /// Determines if any of the major sections have data to display
        /// </summary>
        public bool HasSectionData => 
            OralMechanicalExam?.HasOralMechanicalExamData == true ||
            MotorSpeechExam?.HasMotorSpeechExamData == true ||
            LanguageAssessment?.HasExpressiveLanguageData == true ||
            LanguageAssessment?.HasWrittenExpressionData == true ||
            LanguageAssessment?.HasReceptiveLanguageData == true;
    }
}