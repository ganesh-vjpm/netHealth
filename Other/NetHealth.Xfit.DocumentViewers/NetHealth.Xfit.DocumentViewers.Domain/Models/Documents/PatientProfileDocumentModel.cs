using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{

	public class PatientProfileDocumentModel : BaseDocumentModel
	{
		[Display(Name = "Patient Profile ID")]
		public int? PatientProfileId { get; set; }

		[Display(Name = "Hand Dominance")]
		public int? HandDominance { get; set; }

		[Display(Name = "Hand Dominance")]
		public string HandDominanceText { get; set; }

		[Display(Name = "Primary Language")]
		public string PrimaryLanguage { get; set; }

		[Display(Name = "Primary Language")]
		public string PrimaryLanguageText { get; set; }

		[Display(Name = "Other Primary Language")]
		public string PrimaryLanguageOther { get; set; }

		[Display(Name = "Other Languages Spoken")]
		public string OtherLanguages { get; set; }

		[Display(Name = "Other Languages Spoken")]
		public string OtherLanguagesText { get; set; }

		[Display(Name = "Other Languages Spoken in the Home")]
		public string OtherLanguagesSpokenInTheHome { get; set; }

		[Display(Name = "Other Languages Spoken in the Home")]
		public string OtherLanguagesSpokenInTheHomeText { get; set; }

		[Display(Name = "Interpreter Required")]
		public int? InterpreterNeeded { get; set; }

		[Display(Name = "Interpreter ID")]
		public string InterpreterId { get; set; }

		[Display(Name = "Preferred Spoken Language")]
		public string PreferredSpokenLanguage { get; set; }

		[Display(Name = "Preferred Written Language")]
		public string PreferredWrittenLanguage { get; set; }

		[Display(Name = "Preferred Health Care Language")]
		public string PreferredHealthCareLanguage { get; set; }

		[Display(Name = "Preferred Spoken Language")]
		public string PreferredSpokenLanguageText { get; set; }

		[Display(Name = "Preferred Written Language")]
		public string PreferredWrittenLanguageText { get; set; }

		[Display(Name = "Preferred Health Care Language")]
		public string PreferredHealthCareLanguageText { get; set; }

		[Display(Name = "Other Spoken Language")]
		public string PreferredSpokenLanguageOther { get; set; }

		[Display(Name = "Other Written Language")]
		public string PreferredWrittenLanguageOther { get; set; }

		[Display(Name = "Other Health Care Language")]
		public string PreferredHealthCareLanguageOther { get; set; }

		[Display(Name = "Barriers to Learning")]
		public string BarriersToLearning { get; set; }

		[Display(Name = "Lifestyle and Context")]
		public string LifestyleContext { get; set; }

		[Display(Name = "Lives With")]
		public int? LivesWith { get; set; }

		[Display(Name = "Lives With")]
		public string LivesWithText { get; set; }

		[Display(Name = "Home Level")]
		public int? HomeLevel { get; set; }

		[Display(Name = "Home Level")]
		public string HomeLevelText { get; set; }

		[Display(Name = "Entrance to Home")]
		public int? EntrancetoHome { get; set; }

		[Display(Name = "Entrance to Home")]
		public string EntrancetoHomeText { get; set; }

		[Display(Name = "Handrails at Entrance")]
		public int? HandrailsAtEntrance { get; set; }

		[Display(Name = "Handrails at Entrance")]
		public string HandrailsAtEntranceText { get; set; }

		[Display(Name = "Inside Home")]
		public int? InsideHome { get; set; }

		[Display(Name = "Inside Home")]
		public string InsideHomeText { get; set; }

		[Display(Name = "Handrails Inside Home")]
		public int? HandrailsInsideHome { get; set; }

		[Display(Name = "Handrails Inside Home")]
		public string HandrailsInsideHomeText { get; set; }

		[Display(Name = "Bedroom Accessibility")]
		public int? BedroomAccessibility { get; set; }

		[Display(Name = "Bedroom Accessibility")]
		public string BedroomAccessibilityText { get; set; }

		[Display(Name = "Bathroom Accessibility")]
		public int? BathroomAccessibility { get; set; }

		[Display(Name = "Bathroom Accessibility")]
		public string BathroomAccessibilityText { get; set; }

		[Display(Name = "Kitchen Accessibility")]
		public int? KitchenAccessibility { get; set; }

		[Display(Name = "Kitchen Accessibility")]
		public string KitchenAccessibilityText { get; set; }

		[Display(Name = "Bath Safety")]
		public int? BathSafety { get; set; }

		[Display(Name = "Bath Safety")]
		public string BathSafetyText { get; set; }

		[Display(Name = "Bath Safety")]
		public string BathSafetyMultipleText { get; set; }

		[Display(Name = "Other Bath Safety")]
		public string BathSafetyOther { get; set; }

		[Display(Name = "Self Care")]
		public int? SelfCare { get; set; }

		[Display(Name = "Self Care")]
		public string SelfCareText { get; set; }

		[Display(Name = "Functional Mobility")]
		public int? FunctionalMobility { get; set; }

		[Display(Name = "Functional Mobility")]
		public string FunctionalMobilityText { get; set; }

		[Display(Name = "Highest Level of Education")]
		public string HighestLevelOfEducation { get; set; }

		[Display(Name = "Highest Level of Education")]
		public string HighestLevelOfEducationText { get; set; }

		[Display(Name = "Other Education")]
		public string HighestLevelOfEducationOther { get; set; }

		[Display(Name = "Current School Setting")]
		public string CurrentSchoolSetting { get; set; }

		[Display(Name = "Current School Setting")]
		public string CurrentSchoolSettingText { get; set; }

		[Display(Name = "Other School Setting")]
		public string CurrentSchoolSettingOther { get; set; }

		[Display(Name = "Home Environment Comments")]
		public string HomeEnvironmentComments { get; set; }

		[Display(Name = "No Risk Factors Reported")]
		public bool? RiskNoneReported { get; set; }

		[Display(Name = "Alcohol Use")]
		public bool? AlcoholUse { get; set; }

		[Display(Name = "Alcohol Use Comments")]
		public string AlcoholUseComments { get; set; }

		[Display(Name = "Marijuana Use")]
		public bool? MarijuanaUse { get; set; }

		[Display(Name = "Marijuana Use Comments")]
		public string MarijuanaUseComments { get; set; }

		[Display(Name = "Educational Limitation")]
		public bool? EducationalLimitation { get; set; }

		[Display(Name = "Educational Limitation Comments")]
		public string EducationalLimitationComments { get; set; }

		[Display(Name = "Nutrition Issue")]
		public bool? NutritionIssue { get; set; }

		[Display(Name = "Nutrition Issue Comments")]
		public string NutritionIssueComments { get; set; }

		[Display(Name = "High Risk Athletic")]
		public bool? HighRiskAthletic { get; set; }

		[Display(Name = "High Risk Athletic Comments")]
		public string HighRiskAthleticComments { get; set; }

		[Display(Name = "Psychological Challenge")]
		public bool? PsychologicalChallenge { get; set; }

		[Display(Name = "Psychological Challenge Comments")]
		public string PsychologicalChallengeComments { get; set; }

		[Display(Name = "Home Environment Risk")]
		public bool? HomeEnvironment { get; set; }

		[Display(Name = "Home Environment Risk Comments")]
		public string HomeEnvironmentFactorComments { get; set; }

		[Display(Name = "Sedentary Job")]
		public bool? SedentaryJob { get; set; }

		[Display(Name = "Sedentary Job Comments")]
		public string SedentaryJobComments { get; set; }

		[Display(Name = "Illicit Drug Use")]
		public bool? IllicitDrugUse { get; set; }

		[Display(Name = "Illicit Drug Comments")]
		public string IllicitDrugComments { get; set; }

		[Display(Name = "Tobacco Use")]
		public bool? TobaccoUse { get; set; }

		[Display(Name = "Tobacco Comments")]
		public string TobaccoComments { get; set; }

		[Display(Name = "Other Risk Factor")]
		public bool? OtherRiskFactor { get; set; }

		[Display(Name = "Other Risk Factor Comments")]
		public string OtherRiskFactorComments { get; set; }

		[Display(Name = "Advanced Directives")]
		public bool? AdvancedDirectives { get; set; }

		[Display(Name = "Advanced Directives Comments")]
		public string AdvancedDirectivesComments { get; set; }

		[Display(Name = "Reason for Referral")]
		public List<MultiSelectOptionModel> ReasonForReferral { get; set; }

		[Display(Name = "Identified Learning Disabilities")]
		public List<MultiSelectOptionModel> IdentifiedLearningDisabilities { get; set; }

		[Display(Name = "Tutoring Services")]
		public List<MultiSelectOptionModel> TutoringServices { get; set; }

		[Display(Name = "Current Vocational Setting")]
		public List<MultiSelectOptionModel> CurrentVocationalSetting { get; set; }

		[Display(Name = "Cultural Considerations")]
		public List<MultiSelectOptionModel> CulturalConsideration { get; set; }

		[Display(Name = "Concomitant Factor")]
		public List<MultiSelectOptionModel> ConcomitantFactor { get; set; }

		[Display(Name = "Precautions")]
		public string Precautions { get; set; }

		// Computed Properties for Clean View Logic
		public bool HasReasonForReferral => ReasonForReferral?.Any() == true;
		public bool HasIdentifiedLearningDisabilities => IdentifiedLearningDisabilities?.Any() == true;
		public bool HasTutoringServices => TutoringServices?.Any() == true;
		public bool HasCurrentVocationalSetting => CurrentVocationalSetting?.Any() == true;
		public bool HasCulturalConsideration => CulturalConsideration?.Any() == true;
		public bool HasConcomitantFactor => ConcomitantFactor?.Any() == true;

		public bool HasPrimaryLanguageInfo => !string.IsNullOrEmpty(PrimaryLanguageText);

		public bool HasOtherLanguagesInfo => !string.IsNullOrEmpty(OtherLanguagesText);

		public bool HasOtherLanguagesSpokenInHomeInfo => !string.IsNullOrEmpty(OtherLanguagesSpokenInTheHomeText);

		public bool HasInterpreterNeededInfo => InterpreterNeeded.HasValue;
		public bool HasInterpreterIdInfo => !string.IsNullOrEmpty(InterpreterId);

		public bool HasPreferredLanguageInfo => !string.IsNullOrEmpty(PreferredSpokenLanguageText) ||
			!string.IsNullOrEmpty(PreferredWrittenLanguageText) ||
			!string.IsNullOrEmpty(PreferredHealthCareLanguageText);

		public bool HasLanguageStatusInfo => HasPreferredLanguageInfo || HasPrimaryLanguageInfo || HasOtherLanguagesInfo || 
			HasOtherLanguagesSpokenInHomeInfo || HasInterpreterNeededInfo || HasInterpreterIdInfo;

		public bool HasPriorFunctionalStatus => !string.IsNullOrEmpty(SelfCareText) || !string.IsNullOrEmpty(FunctionalMobilityText);

		public bool HasEducationInfo => !string.IsNullOrEmpty(HighestLevelOfEducationText) || !string.IsNullOrEmpty(CurrentSchoolSettingText);

		public bool HasHomeEnvironmentData => !string.IsNullOrEmpty(LivesWithText) ||
			!string.IsNullOrEmpty(HomeLevelText) ||
			!string.IsNullOrEmpty(EntrancetoHomeText) ||
			!string.IsNullOrEmpty(HandrailsAtEntranceText) ||
			!string.IsNullOrEmpty(InsideHomeText) ||
			!string.IsNullOrEmpty(HandrailsInsideHomeText) ||
			!string.IsNullOrEmpty(BedroomAccessibilityText) ||
			!string.IsNullOrEmpty(BathroomAccessibilityText) ||
			!string.IsNullOrEmpty(KitchenAccessibilityText) ||
			!string.IsNullOrEmpty(BathSafetyText) ||
			!string.IsNullOrEmpty(BathSafetyOther);

		public bool HasRiskFactors => RiskNoneReported == true ||
			AlcoholUse == true || MarijuanaUse == true ||
			EducationalLimitation == true || NutritionIssue == true ||
			HighRiskAthletic == true || PsychologicalChallenge == true ||
			HomeEnvironment == true || SedentaryJob == true ||
			IllicitDrugUse == true || TobaccoUse == true ||
			OtherRiskFactor == true;

		public bool ShowBathSafetyTextSection =>
			!string.IsNullOrEmpty(BathSafetyText) && string.IsNullOrEmpty(BathSafetyMultipleText);

		public bool ShowBathSafetyMultipleTextSection =>
			!string.IsNullOrEmpty(BathSafetyMultipleText) && string.IsNullOrEmpty(BathSafetyText);

		public bool HasBathSafetyOther =>
			!string.IsNullOrEmpty(BathSafetyOther);

		// Helper methods for MultiSelectOptionModel display
		public string GetReasonForReferralText() => GetMultiSelectText(ReasonForReferral);
		public string GetIdentifiedLearningDisabilitiesText() => GetMultiSelectText(IdentifiedLearningDisabilities);
		public string GetTutoringServicesText() => GetMultiSelectText(TutoringServices);
		public string GetCurrentVocationalSettingText() => GetMultiSelectText(CurrentVocationalSetting);
		public string GetCulturalConsiderationText() => GetMultiSelectText(CulturalConsideration);
		public string GetConcomitantFactorText() => GetMultiSelectText(ConcomitantFactor);

		private string GetMultiSelectText(List<MultiSelectOptionModel> optionList)
		{
			if (optionList == null || !optionList.Any())
				return string.Empty;

			var validOptions = optionList
				.Where(option => option != null && !string.IsNullOrEmpty(option.Text))
				.Select(option => option.Text)
				.ToList();

			return validOptions.Any() ? string.Join(", ", validOptions) : string.Empty;
		}

		public string GetRiskFactorText(string factorName, string comments = null)
		{
			if (string.IsNullOrEmpty(comments))
				return factorName;
			return $"{factorName} - {comments}";
		}

		public bool HasConcomitantFactorLeftRightValues => ConcomitantFactor?.Any(f => f.Text.ToLower().Trim() == "hemiplegia/hemiparesis") == true;
		public bool HasConcomitantFactorComments => ConcomitantFactor?.Any(f => !string.IsNullOrEmpty(f.Comments)) == true;

		// Helper methods to get left/right display text based on factor type
		public string GetLeftDisplayText(MultiSelectOptionModel factor)
		{
			if (factor.Text?.ToLower().Trim() == "hemiplegia/hemiparesis")
			{
				return factor.IsLeft ? "Yes" : "No";
			}
			return factor.IsLeft ? "Yes" : "";
		}

		public string GetRightDisplayText(MultiSelectOptionModel factor)
		{
			if (factor.Text?.ToLower().Trim() == "hemiplegia/hemiparesis")
			{
				return factor.IsRight ? "Yes" : "No";
			}
			return factor.IsRight ? "Yes" : "";
		}

		public PatientProfileDocumentModel()
		{
			PreferredSpokenLanguage = string.Empty;
			PreferredWrittenLanguage = string.Empty;
			PreferredHealthCareLanguage = string.Empty;
			PreferredSpokenLanguageText = string.Empty;
			PreferredWrittenLanguageText = string.Empty;
			PreferredHealthCareLanguageText = string.Empty;
			PreferredSpokenLanguageOther = string.Empty;
			PreferredWrittenLanguageOther = string.Empty;
			PreferredHealthCareLanguageOther = string.Empty;
			HandDominanceText = string.Empty;
			BarriersToLearning = string.Empty;
			LifestyleContext = string.Empty;
			LivesWithText = string.Empty;
			HomeLevelText = string.Empty;
			EntrancetoHomeText = string.Empty;
			HandrailsAtEntranceText = string.Empty;
			InsideHomeText = string.Empty;
			HandrailsInsideHomeText = string.Empty;
			BedroomAccessibilityText = string.Empty;
			BathroomAccessibilityText = string.Empty;
			KitchenAccessibilityText = string.Empty;

			BathSafetyText = string.Empty;
			BathSafetyOther = string.Empty;
			SelfCareText = string.Empty;
			FunctionalMobilityText = string.Empty;

			HomeEnvironmentComments = string.Empty;
			AlcoholUseComments = string.Empty;
			MarijuanaUseComments = string.Empty;
			EducationalLimitationComments = string.Empty;
			NutritionIssueComments = string.Empty;
			HighRiskAthleticComments = string.Empty;
			PsychologicalChallengeComments = string.Empty;
			HomeEnvironmentFactorComments = string.Empty;
			SedentaryJobComments = string.Empty;
			IllicitDrugComments = string.Empty;
			TobaccoComments = string.Empty;
			OtherRiskFactorComments = string.Empty;
			AdvancedDirectivesComments = string.Empty;

			HighestLevelOfEducation = string.Empty;
			HighestLevelOfEducationText = string.Empty;
			HighestLevelOfEducationOther = string.Empty;

			CurrentSchoolSetting = string.Empty;
			CurrentSchoolSettingText = string.Empty;
			CurrentSchoolSettingOther = string.Empty;

			ReasonForReferral = new List<MultiSelectOptionModel>();
			IdentifiedLearningDisabilities = new List<MultiSelectOptionModel>();
			TutoringServices = new List<MultiSelectOptionModel>();
			CurrentVocationalSetting = new List<MultiSelectOptionModel>();
			CulturalConsideration = new List<MultiSelectOptionModel>();
			ConcomitantFactor = new List<MultiSelectOptionModel>();
			Precautions = string.Empty;
		}
	}

	public class MultiSelectOptionModel
	{
		public int? Code { get; set; }
		public string Text { get; set; }
		public bool IsLeft { get; set; }
		public bool IsRight { get; set; }
		public string Comments { get; set; }
	}
}
