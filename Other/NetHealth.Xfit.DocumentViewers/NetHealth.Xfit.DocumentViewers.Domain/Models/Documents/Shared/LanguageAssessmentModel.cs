using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared
{
    /// <summary>
    /// Shared model for Language Assessment used in Speech-Language documents
    /// </summary>
    public class LanguageAssessmentModel
    {
        #region Expressive Language
        [Display(Name = "Verbal Expression is WFL")]
        public bool? IsVerbalExpressionWfl { get; set; }

        [Display(Name = "Verbal Expression Comments")]
        [UIHint("Multiline")]
        public string IsVerbalExpressionWflComments { get; set; }

        [Display(Name = "Impairment Rating")]
        public string ExpressiveLanguageImpairmentRating { get; set; }

        [Display(Name = "Verbal Expression Strengths")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> VerbalExpressionStrengths { get; set; }

        [Display(Name = "Verbal Expression Weaknesses")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> VerbalExpressionWeaknesses { get; set; }

        [Display(Name = "Expressive Language Point of Breakdown")]
        public string ExpressiveLanguagePointOfBreakdown { get; set; }

        [Display(Name = "Paraphasic Errors")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> ParaphasicErrors { get; set; }

        [Display(Name = "Responsive to Cues")]
        public bool? ExpressiveLanguageResponsiveToCues { get; set; }

        [Display(Name = "Expressive Language Responsive to Cues Comments")]
        [UIHint("Multiline")]
        public string ExpressiveLanguageResponsiveToCuesComments { get; set; }

        [Display(Name = "Communicative Effectiveness")]
        public string CommunicativeEffectiveness { get; set; }

        [Display(Name = "Primary Means of Expressive Communication")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> PrimaryMeansExpressiveCommunication { get; set; }

        [Display(Name = "Expressive Language Comments")]
        [UIHint("Multiline")]
        public string ExpressiveLanguageComments { get; set; }
        #endregion

        #region Written Expression
        [Display(Name = "Written Expression is WFL")]
        public string WrittenExpression { get; set; }

        [Display(Name = "Written Expression Comments")]
        [UIHint("Multiline")]
        public string WrittenExpressionComments { get; set; }

        [Display(Name = "Impairment Rating")]
        public string WrittenExpressiveLanguageImpairmentRating { get; set; }

        [Display(Name = "Written Expression Strengths")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> WrittenExpressionStrengths { get; set; }

        [Display(Name = "Written Expression Weaknesses")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> WrittenExpressionWeaknesses { get; set; }

        [Display(Name = "Paraphasic Errors")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> WrittenParaphasicErrors { get; set; }

        [Display(Name = "Responsive to Cues")]
        public bool? WrittenResponsiveToCues { get; set; }

        [Display(Name = "Written Responsive to Cues Comments")]
        [UIHint("Multiline")]
        public string WrittenResponsiveToCuesComments { get; set; }

        [Display(Name = "Communicative Effectiveness")]
        public string WrittenCommunicativeEffectiveness { get; set; }
        #endregion

        #region Receptive Language
        [Display(Name = "Auditory Comprehension is WFL")]
        public bool? IsAuditoryComprehensionWfl { get; set; }

        [Display(Name = "Impairment Rating")]
        public string ReceptiveLanguageImpairmentRating { get; set; }

        [Display(Name = "Auditory Comprehension Strengths")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> AuditoryComprehensionStrengths { get; set; }

        [Display(Name = "Auditory Comprehension Weaknesses")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> AuditoryComprehensionWeaknesses { get; set; }

        [Display(Name = "Receptive Language Point of Breakdown")]
        public string ReceptiveLanguagePointOfBreakdown { get; set; }

        [Display(Name = "Responsive to Cues")]
        public bool? ReceptiveLanguageResponsiveToCues { get; set; }

        [Display(Name = "Receptive Language Responsive to Cues Comments")]
        [UIHint("Multiline")]
        public string ReceptiveLanguageResponsiveToCuesComments { get; set; }

        [Display(Name = "Reading Comprehension is WFL")]
        public string ReadingComprehensionWfl { get; set; }

        [Display(Name = "Reading Comprehension WFL Comments")]
        public string ReadingComprehensionWflComments { get; set; }

        [Display(Name = "Impairment Rating")]
        public string ReadingReceptiveLanguageImpairmentRating { get; set; }

        [Display(Name = "Reading Comprehension Strengths")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> ReadingComprehensionStrengths { get; set; }

        [Display(Name = "Reading Comprehension Weaknesses")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> ReadingComprehensionWeaknesses { get; set; }

        [Display(Name = "Responsive to Cues")]
        public bool? ReadingReceptiveLanguageResponsiveToCues { get; set; }

        [Display(Name = "Reading Receptive Language Responsive to Cues Comments")]
        [UIHint("Multiline")]
        public string ReadingReceptiveLanguageResponsiveToCuesComments { get; set; }

        [Display(Name = "Receptive Language Comments")]
        [UIHint("Multiline")]
        public string ReceptiveLanguageComments { get; set; }
        #endregion

        public LanguageAssessmentModel()
        {
            VerbalExpressionStrengths = new List<OptionListBaseModel>();
            VerbalExpressionWeaknesses = new List<OptionListBaseModel>();
            ParaphasicErrors = new List<OptionListBaseModel>();
            PrimaryMeansExpressiveCommunication = new List<OptionListBaseModel>();
            WrittenExpressionStrengths = new List<OptionListBaseModel>();
            WrittenExpressionWeaknesses = new List<OptionListBaseModel>();
            WrittenParaphasicErrors = new List<OptionListBaseModel>();
            AuditoryComprehensionStrengths = new List<OptionListBaseModel>();
            AuditoryComprehensionWeaknesses = new List<OptionListBaseModel>();
            ReadingComprehensionStrengths = new List<OptionListBaseModel>();
            ReadingComprehensionWeaknesses = new List<OptionListBaseModel>();
        }

        /// <summary>
        /// Determines if the Expressive Language section should be displayed
        /// </summary>
        public bool HasExpressiveLanguageData =>
            IsVerbalExpressionWfl.HasValue ||
            !string.IsNullOrWhiteSpace(IsVerbalExpressionWflComments) ||
            !string.IsNullOrWhiteSpace(ExpressiveLanguageImpairmentRating) ||
            VerbalExpressionStrengths?.Any() == true ||
            VerbalExpressionWeaknesses?.Any() == true ||
            !string.IsNullOrWhiteSpace(ExpressiveLanguagePointOfBreakdown) ||
            ParaphasicErrors?.Any() == true ||
            ExpressiveLanguageResponsiveToCues.HasValue ||
            !string.IsNullOrWhiteSpace(ExpressiveLanguageResponsiveToCuesComments) ||
            !string.IsNullOrWhiteSpace(CommunicativeEffectiveness) ||
            PrimaryMeansExpressiveCommunication?.Any() == true ||
            !string.IsNullOrWhiteSpace(ExpressiveLanguageComments) ||
            HasWrittenExpressionData;

        /// <summary>
        /// Determines if the Written Expression section should be displayed
        /// </summary>
        public bool HasWrittenExpressionData =>
            !string.IsNullOrWhiteSpace(WrittenExpression) ||
            !string.IsNullOrWhiteSpace(WrittenExpressionComments) ||
            !string.IsNullOrWhiteSpace(WrittenExpressiveLanguageImpairmentRating) ||
            WrittenExpressionStrengths?.Any() == true ||
            WrittenExpressionWeaknesses?.Any() == true ||
            WrittenParaphasicErrors?.Any() == true ||
            WrittenResponsiveToCues.HasValue ||
            !string.IsNullOrWhiteSpace(WrittenResponsiveToCuesComments) ||
            !string.IsNullOrWhiteSpace(WrittenCommunicativeEffectiveness);

        /// <summary>
        /// Determines if the Receptive Language section should be displayed
        /// </summary>
        public bool HasReceptiveLanguageData =>
            IsAuditoryComprehensionWfl.HasValue ||
            !string.IsNullOrWhiteSpace(ReceptiveLanguageImpairmentRating) ||
            AuditoryComprehensionStrengths?.Any() == true ||
            AuditoryComprehensionWeaknesses?.Any() == true ||
            !string.IsNullOrWhiteSpace(ReceptiveLanguagePointOfBreakdown) ||
            ReceptiveLanguageResponsiveToCues.HasValue ||
            !string.IsNullOrWhiteSpace(ReceptiveLanguageResponsiveToCuesComments) ||
            !string.IsNullOrWhiteSpace(ReadingComprehensionWfl) ||
            !string.IsNullOrWhiteSpace(ReadingComprehensionWflComments) ||
            !string.IsNullOrWhiteSpace(ReadingReceptiveLanguageImpairmentRating) ||
            ReadingComprehensionStrengths?.Any() == true ||
            ReadingComprehensionWeaknesses?.Any() == true ||
            ReadingReceptiveLanguageResponsiveToCues.HasValue ||
            !string.IsNullOrWhiteSpace(ReadingReceptiveLanguageResponsiveToCuesComments) ||
            !string.IsNullOrWhiteSpace(ReceptiveLanguageComments);
    }
}
