using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class MedicalHistoryDocumentModel : BaseDocumentModel, IInformationObtained
    {
        #region Constructor
        [Display(Name = "Version")]
        public int? Version { get; set; }

        // Computed string property for Version
        [Display(Name = "Version")]
        public string VersionDisplay => Version?.ToString();

        public MedicalHistoryDocumentModel()
        {
            MedicalHistoryLines = new List<MedicalHistoryLine>();
            PerNegHistoryLines = new List<PerNegHistoryLine>();
            UnableToObtainDetail = string.Empty;
            InformationObtainedFrom = string.Empty;
            InformationObtainedFromPatient = false;
            InformationObtainedFromCareGiver = false;
            InformationObtainedFromChart = false;
            UnableToObtainInformation = false;
            MedicalSurgeriesText = string.Empty;
            OrthopedicSurgeriesText = string.Empty;
            OtherConditionsText = string.Empty;
            PastMedicalHistoryDetails = string.Empty;
            PresentMedicalHistoryDetails = string.Empty;
            PerinatalComplications = new List<OptionListBaseModel>();
            AdjunctAlternativeTherapies = new List<OptionListBaseModel>();
            ParentalConcerns = new List<OptionListBaseModel>();
            OthersLivingInHome = new List<PersonModel>();
            MembersRestrictedFromContactWithChild = new List<PersonModel>();
        }
        #endregion

        #region Properties
        [Display(Name = "Medical Patient Instance ID")]
        public int? MedicalPatientInstanceID { get; set; }

        // Computed string property for Medical Patient Instance ID
        [Display(Name = "Medical Patient Instance ID")]
        public string MedicalPatientInstanceIDDisplay => MedicalPatientInstanceID?.ToString();

        public List<MedicalHistoryLine> MedicalHistoryLines { get; set; }
        public List<PerNegHistoryLine> PerNegHistoryLines { get; set; }

        [Display(Name = "Pertinent Negatives Patient Instance ID")]
        public int? PertinentNegativesPatientInstanceID { get; set; }

        // Computed string property for Pertinent Negatives Patient Instance ID
        [Display(Name = "Pertinent Negatives Patient Instance ID")]
        public string PertinentNegativesPatientInstanceIDDisplay => PertinentNegativesPatientInstanceID?.ToString();

        [Display(Name = "Information Obtained From")]
        public string InformationObtainedFrom { get; set; }

        [Display(Name = "Unable to Obtain Detail")]
        public string UnableToObtainDetail { get; set; }

        [Display(Name = "Information Obtained From Patient")]
        public bool InformationObtainedFromPatient { get; set; }

        [Display(Name = "Information Obtained From Care Giver")]
        public bool InformationObtainedFromCareGiver { get; set; }

        [Display(Name = "Information Obtained From Chart")]
        public bool InformationObtainedFromChart { get; set; }

        [Display(Name = "Unable to Obtain Information")]
        public bool UnableToObtainInformation { get; set; }

        [Display(Name = "Present Medical History Details")]
        public string PresentMedicalHistoryDetails { get; set; }
		[Display(Name = "Details of Present Illness")]
        public string PresentIllnessDetails => Formatting.ReplaceLineBreaksForHTML(PresentMedicalHistoryDetails).Sanitize();
		[Display(Name = "Previous Therapeutic Interventions")]
		public string PreviousTherapeuticInterventions => Formatting.ReplaceLineBreaksForHTML(PreviousTherapeuticInterventions).Sanitize();

		[Display(Name = "No Changes to Medical History")]
        public bool? NoChangesToMedicalHistory { get; set; }

        [Display(Name = "Medical History None Reported")]
        public bool? MedicalHistoryNoneReported { get; set; }

        [Display(Name = "Conditions Impact Treatment")]
        public bool? ConditionsImpactTreatment { get; set; }

        [Display(Name = "Medical Surgeries")]
        public bool? MedicalSurgeries { get; set; }

        [Display(Name = "Medical Surgeries Text")]
        public string MedicalSurgeriesText { get; set; }

        [Display(Name = "Medical Surgeries")]
        public string MedicalSurgeriesDisplay => MedicalSurgeries.HasValue && MedicalSurgeries.Value ? MedicalSurgeriesText.Sanitize() : string.Empty;

        [Display(Name = "Orthopedic Surgeries")]
        public bool? OrthopedicSurgeries { get; set; }

        [Display(Name = "Orthopedic Surgeries Text")]
        public string OrthopedicSurgeriesText { get; set; }

        [Display(Name = "Orthopedic Surgeries")]
        public string OrthopedicSurgeriesDisplay => OrthopedicSurgeries.HasValue && OrthopedicSurgeries.Value ? OrthopedicSurgeriesText.Sanitize() : string.Empty;

        [Display(Name = "Other Conditions")]
        public bool? OtherConditions { get; set; }

        [Display(Name = "Other Conditions Text")]
        public string OtherConditionsText { get; set; }



        [Display(Name = "Past Medical History Details")]
        public string PastMedicalHistoryDetails { get; set; }

        [Display(Name = "Has Change Tests")]
        public bool? HasChangeTests { get; set; }

        [Display(Name = "Has Change Falls")]
        public bool? HasChangeFalls { get; set; }

        [Display(Name = "Has Change Pain")]
        public bool? HasChangePain { get; set; }

        [Display(Name = "Change Comments")]
        public string ChangeComments { get; set; }

        public List<MedicalHistoryLine> ICD9CodeLines => [.. MedicalHistoryLines.Where(mh => mh.ICD9Code != null)];
        public List<MedicalHistoryLine> ICD10CodeLines => [.. MedicalHistoryLines.Where(mh => mh.ICD10Code != null)];
        public List<MedicalHistoryLine> CustomCodeLines => [.. MedicalHistoryLines.Where(mh => mh.ICD9Code == null && mh.ICD10Code == null)];
        public List<PerNegHistoryLine> PerNegIcd9Lines => [.. PerNegHistoryLines.Where(mh => mh.ICD9Code != null)];
        public List<PerNegHistoryLine> PerNegIcd10Lines => [.. PerNegHistoryLines.Where(mh => mh.ICD10Code != null)];
        public List<PerNegHistoryLine> PerNegCustomCodeLines => [.. PerNegHistoryLines.Where(mh => mh.ICD9Code == null && mh.ICD10Code == null)];
        public List<MedicalHistoryLine> CustomConditions
        {
            get
            {
                if (OtherConditions.HasValue && OtherConditions.Value)
                {
                    MedicalHistoryLine other = new MedicalHistoryLine();
                    other.Name = "Other - " + OtherConditionsText;
                    CustomCodeLines.Add(other);
                    
                    var mentalHealthConcernItem = CustomCodeLines.FirstOrDefault(item => item.Name == "Mental Health Concerns");

                    if (mentalHealthConcernItem != null)
                    {
                        CustomCodeLines.Remove(mentalHealthConcernItem);
                    }
                }

                return CustomCodeLines;
            }
        }


        public string VisitLabel => Properties.HasSetting("UseEncounter") ? "encounter" : "visit";
        
        [Display(Name = "Changes to the following:")]
        public string Changes {
            get
            {
                var changes = new List<string>();
                if (HasChangeTests == true)
                    changes.Add("Tests/Procedures");
                if (HasChangeFalls == true)
                    changes.Add("Falls");
                if (HasChangePain == true)
                    changes.Add("Pain since last " + VisitLabel);
                return string.Join(", ", changes);
            }
        }
        #endregion

        #region Pediatrics Pre/Peri/Post Natal History

        [Display(Name = "Complications during pregnancy")]
        public string PrenatalComplicationsDuringPregnancy { get; set; }

        [Display(Name = "Restrictions during pregnancy")]
        public string PrenatalRestrictionsDuringPregnancy { get; set; }

        [Display(Name = "Birth Weight Pounds")]
        public int? PerinatalBirthWeightPound { get; set; }

        [Display(Name = "Birth Weight Ounces")]
        public decimal? PerinatalBirthWeightOunce { get; set; }

        [Display(Name = "Birth Weight")]
        public decimal? PerinatalBirthWeightKilogram { get; set; }

        [Display(Name = "Length")]
        public decimal? PerinatalLengthInch { get; set; }

        // Computed string property for Length Inches
        [Display(Name = "Length")]
        public string PerinatalLengthInchDisplay => PerinatalLengthInch.HasValue ? $"{PerinatalLengthInch.Value}in" : string.Empty;

        [Display(Name = "Length")]
        public decimal? PerinatalLengthCentimeter { get; set; }

        // Computed string property for Length Centimeters
        [Display(Name = "Length")]
        public string PerinatalLengthCentimeterDisplay => PerinatalLengthCentimeter.HasValue ? $"{PerinatalLengthCentimeter.Value}cm" : string.Empty;
        
        [Display(Name = "Term Type Value")]
        public int? PerinatalTermTypeValue { get; set; }
        
        // Computed string property for Term Type Value
        [Display(Name = "Term Type Value")]
        public string PerinatalTermTypeValueDisplay => PerinatalTermTypeValue?.ToString();
        
        [Display(Name = "Term Type")]
        public string PerinatalTermTypeText { get; set; }
        
        [Display(Name = "Gestation Weeks")]
        public int? PerinatalGestationWeeks { get; set; }
        
        // Computed string property for Gestation Weeks
        [Display(Name = "Gestation Weeks")]
        public string PerinatalGestationWeeksDisplay => PerinatalGestationWeeks?.ToString();
        
        [Display(Name = "Hospital Duration")]
        public int? PerinatalHospitalDuration { get; set; }
        
        // Computed string property for Hospital Duration
        [Display(Name = "Hospital Duration")]
        public string PerinatalHospitalDurationDisplay
        {
            get
            {
                return PerinatalHospitalDuration.HasValue
                    ? PerinatalHospitalDuration.Value + " " +
                      (PerinatalHospitalDuration.Value == 1
                          ? PerinatalHospitalDurationUnitsText.Remove(PerinatalHospitalDurationUnitsText.Length - 1)
                          : PerinatalHospitalDurationUnitsText)
                    : string.Empty;
            }
        }
        
        [Display(Name = "Hospital Duration Units Value")]
        public int? PerinatalHospitalDurationUnitsValue { get; set; }
        
        [Display(Name = "Hospital Duration Units")]
        public string PerinatalHospitalDurationUnitsText { get; set; }
        
        [Display(Name = "Multiples Value")]
        public int? PerinatalMultiplesValue { get; set; }
        
        // Computed string property for Multiples Value
        [Display(Name = "Multiples Value")]
        public string PerinatalMultiplesValueDisplay => PerinatalMultiplesValue?.ToString();
        
        [Display(Name = "Multiples")]
        public string PerinatalMultiplesText { get; set; }
        
        [Display(Name = "Multiples")]
        public string PerinatalMultiplesOther { get; set; }
        
        [Display(Name = "Delivery Method Value")]
        public int? PerinatalDeliveryMethodValue { get; set; }
        
        [Display(Name = "Method of Delivery")]
        public string PerinatalDeliveryMethodText { get; set; }
        
        [Display(Name = "Forceps")]
        public bool? PerinatalForcepsValue { get; set; }
        
        [Display(Name = "Forceps Text")]
        public string PerinatalForcepsText { get; set; }
        
        [Display(Name = "Vacuum Delivery")]
        public bool? PerinatalVacuumDeliveryValue { get; set; }
        
        [Display(Name = "Vacuum Delivery Text")]
        public string PerinatalVacuumDeliveryText { get; set; }
        
        [Display(Name = "Caesarean Type Value")]
        public int? PerinatalCaesareanTypeValue { get; set; }
        
        [Display(Name = "Caesarean Type")]
        public string PerinatalCaesareanTypeText { get; set; }

        [Display(Name = "Method of Delivery")]
        public string PerinatalDeliveryMethodDisplay
        {
            get
            {
                return Formatting.CheckboxAnswers(
                    PerinatalDeliveryMethodValue.HasValue,
                    PerinatalDeliveryMethodText,
                    PerinatalForcepsValue,
                    PerinatalForcepsText,
                    PerinatalVacuumDeliveryValue,
                    PerinatalVacuumDeliveryText,
                    PerinatalCaesareanTypeValue.HasValue,
                    PerinatalCaesareanTypeText
                    );
            }
        }

        [Display(Name = "Apgar Score One Minute")]
        public int? PerinatalApgarScoreOneMinute { get; set; }
        
        [Display(Name = "Apgar Score Five Minutes")]
        public int? PerinatalApgarScoreFiveMinute { get; set; }
        
        // Computed string property for Apgar Score
        [Display(Name = "Apgar Scores")]
        public string PerinatalApgarScoreDisplay
        {
            get
            {
                var apgarScore = string.Empty;

                if (PerinatalApgarScoreOneMinute.HasValue || PerinatalApgarScoreFiveMinute.HasValue)
                {
                    apgarScore = "1 min - " + PerinatalApgarScoreOneMinute;
                    apgarScore += (apgarScore.HasValue() ? " / " : string.Empty) + "5 min - " +
                                  PerinatalApgarScoreFiveMinute;
                }

                return apgarScore;
            }
        }
        
        [Display(Name = "Delivery Location Value")]
        public int? PerinatalDeliveryLocationValue { get; set; }
        
        // Computed string property for Delivery Location Value
        [Display(Name = "Delivery Location Value")]
        public string PerinatalDeliveryLocationValueDisplay => PerinatalDeliveryLocationValue?.ToString();
        
        [Display(Name = "Location of Delivery")]
        public string PerinatalDeliveryLocationText { get; set; }
        
        [Display(Name = "Location of Delivery Other")]
        public string PerinatalDeliveryLocationOther { get; set; }
        
        public List<OptionListBaseModel> PerinatalComplications { get; set; }
        [Display(Name = "Complications")]
        public string PerinatalComplicationsDisplay => string.Join(", ", PerinatalComplications.Select(f => f.OptionText.Sanitize()).ToList());

        // Computed properties for formatted display
        [Display(Name = "Birth Weight")]
        public string BirthWeightDisplay
        {
            get
            {
                if (PerinatalBirthWeightPound.HasValue || PerinatalBirthWeightOunce.HasValue)
                {
                    var result = string.Empty;
                    if (PerinatalBirthWeightPound.HasValue)
                        result = PerinatalBirthWeightPound.Value + "lbs";
                    if (PerinatalBirthWeightOunce.HasValue)
                        result += (!string.IsNullOrWhiteSpace(result) ? " " : string.Empty) + PerinatalBirthWeightOunce.Value + "oz";
                    return result;
                }
                else if (PerinatalBirthWeightKilogram.HasValue)
                {
                    return PerinatalBirthWeightKilogram.Value + "kg";
                }
                return null;
            }
        }

        [Display(Name = "Length")]
        public string LengthDisplay
        {
            get
            {
                if (PerinatalLengthInch.HasValue)
                    return PerinatalLengthInch.Value + "in";
                else if (PerinatalLengthCentimeter.HasValue)
                    return PerinatalLengthCentimeter.Value + "cm";
                return null;
            }
        }

        [Display(Name = "Term")]
        public string TermDisplay
        {
            get
            {
                var result = PerinatalTermTypeText;
                if (PerinatalGestationWeeks.HasValue && !string.IsNullOrWhiteSpace(result))
                    result += ", " + PerinatalGestationWeeks.Value + " weeks";
                return result;
            }
        }

        [Display(Name = "Hospital Duration")]
        public string HospitalDurationDisplay
        {
            get
            {
                if (PerinatalHospitalDuration.HasValue && !string.IsNullOrWhiteSpace(PerinatalHospitalDurationUnitsText))
                {
                    var units = PerinatalHospitalDuration.Value == 1
                        ? PerinatalHospitalDurationUnitsText.TrimEnd('s')
                        : PerinatalHospitalDurationUnitsText;
                    return PerinatalHospitalDuration.Value + " " + units;
                }
                return null;
            }
        }

        [Display(Name = "Multiples")]
        public string MultiplesDisplay => !string.IsNullOrWhiteSpace(PerinatalMultiplesOther) ? PerinatalMultiplesOther : PerinatalMultiplesText;

        [Display(Name = "Apgar Scores")]
        public string ApgarScoreDisplay
        {
            get
            {
                if (PerinatalApgarScoreOneMinute.HasValue || PerinatalApgarScoreFiveMinute.HasValue)
                {
                    return $"1 min - {PerinatalApgarScoreOneMinute} / 5 min - {PerinatalApgarScoreFiveMinute}";
                }
                return null;
            }
        }

        [Display(Name = "Location of Delivery")]
        public string DeliveryLocationDisplay => !string.IsNullOrWhiteSpace(PerinatalDeliveryLocationOther) ? PerinatalDeliveryLocationOther : PerinatalDeliveryLocationText;

        [Display(Name = "Gross Motor Value")]
        public int? PostnatalGrossMotorValue { get; set; }
        
        [Display(Name = "Gross Motor")]
        public string PostnatalGrossMotorText { get; set; }
        
        [Display(Name = "Gross Motor Comments")]
        public string PostnatalGrossMotorComments { get; set; }
        [Display(Name = "Gross Motor")]
        public string PostnatalGrossMotorDisplay => (PostnatalGrossMotorText + ", " + PostnatalGrossMotorComments.Sanitize()).Trim(',', ' ');

        [Display(Name = "Fine Motor Value")]
        public int? PostnatalFineMotorValue { get; set; }
        
        [Display(Name = "Fine Motor")]
        public string PostnatalFineMotorText { get; set; }
        
        [Display(Name = "Fine Motor Comments")]
        public string PostnatalFineMotorComments { get; set; }

        // Computed string property for Fine Motor Value
        [Display(Name = "Fine Motor")]
        public string PostnatalFineMotorDisplay => (PostnatalFineMotorText + ", " + PostnatalFineMotorComments.Sanitize()).Trim(',', ' ');

        [Display(Name = "Cognitive Value")]
        public int? PostnatalCognitiveValue { get; set; }
        
        [Display(Name = "Cognitive")]
        public string PostnatalCognitiveText { get; set; }
        
        [Display(Name = "Cognitive Comments")]
        public string PostnatalCognitiveComments { get; set; }

        // Computed string property for Cognitive
        [Display(Name = "Cognitive")]
        public string PostnatalCognitiveDisplay => (PostnatalCognitiveText + ", " + PostnatalCognitiveComments.Sanitize()).Trim(',', ' ');

        [Display(Name = "Social-Emotional Value")]
        public int? PostnatalSocialEmotionalValue { get; set; }
        
        [Display(Name = "Social-Emotional")]
        public string PostnatalSocialEmotionalText { get; set; }
        
        [Display(Name = "Social-Emotional Comments")]
        public string PostnatalSocialEmotionalComments { get; set; }

        // Computed string property for Social-Emotional Value
        [Display(Name = "Social-Emotional")]
        public string PostnatalSocialEmotionalDisplay => (PostnatalSocialEmotionalText + ", " + PostnatalSocialEmotionalComments.Sanitize()).Trim(',', ' ');

        [Display(Name = "Play Value")]
        public int? PostnatalPlayValue { get; set; }
        
        [Display(Name = "Play")]
        public string PostnatalPlayText { get; set; }
        
        [Display(Name = "Play Comments")]
        public string PostnatalPlayComments { get; set; }

        // Computed string property for Play Value
        [Display(Name = "Play")]
        public string PostnatalPlayDisplay => (PostnatalPlayText + ", " + PostnatalPlayComments.Sanitize()).Trim(',', ' ');

        [Display(Name = "Speech Value")]
        public int? PostnatalSpeechValue { get; set; }
        
        [Display(Name = "Speech")]
        public string PostnatalSpeechText { get; set; }
        
        [Display(Name = "Speech Comments")]
        public string PostnatalSpeechComments { get; set; }

        // Computed string property for Speech Value
        [Display(Name = "Speech")]
        public string PostnatalSpeechDisplay => (PostnatalSpeechText + ", " + PostnatalSpeechComments.Sanitize()).Trim(',', ' ');

        [Display(Name = "Language Value")]
        public int? PostnatalLanguageValue { get; set; }
        
        [Display(Name = "Language")]
        public string PostnatalLanguageText { get; set; }
        
        [Display(Name = "Language Comments")]
        public string PostnatalLanguageComments { get; set; }

        // Computed string property for Language Value
        [Display(Name = "Language")]
        public string PostnatalLanguageDisplay => (PostnatalLanguageText + ", " + PostnatalLanguageComments.Sanitize()).Trim(',', ' ');

        [Display(Name = "Feeding Value")]
        public int? PostnatalFeedingValue { get; set; }

        [Display(Name = "Feeding")]
        public string PostnatalFeedingText { get; set; }
        
        [Display(Name = "Feeding Comments")]
        public string PostnatalFeedingComments { get; set; }

        // Computed string property for Feeding Value
        [Display(Name = "Feeding")]
        public string PostnatalFeedingDisplay => (PostnatalFeedingText + ", " + PostnatalFeedingComments.Sanitize()).Trim(',', ' ');

        [Display(Name = "Self-Help Value")]
        public int? PostnatalSelfHelpValue { get; set; }
        
        [Display(Name = "Self-Help")]
        public string PostnatalSelfHelpText { get; set; }
        
        [Display(Name = "Self-help Comments")]
        public string PostnatalSelfHelpComments { get; set; }

        // Computed string property for Self-Help Value
        [Display(Name = "Self-Help")]
        public string PostnatalSelfHelpDisplay => (PostnatalSelfHelpText + ", " + PostnatalSelfHelpComments.Sanitize()).Trim(',', ' ');

        [Display(Name = "Developmental History Comments")]
        public string PostnatalDevelopmentalHistoryComments { get; set; }

        [Display(Name = "Developmental History Comments")]
        public string PostnatalDevelopmentalHistoryCommentsDisplay => Formatting.ReplaceLineBreaksForHTML(PostnatalDevelopmentalHistoryComments).Sanitize();

        #endregion

        #region Expanded Past Medical History

        [Display(Name = "Environmental Exposure")]
        public bool? EnvironmentalExposureValue { get; set; }
        
        [Display(Name = "Environmental Exposure Text")]
        public string EnvironmentalExposureText { get; set; }

        public string EnvironmentalExposure => Formatting.CheckboxAnswers(
                    EnvironmentalExposureValue.HasValue,
                    EnvironmentalExposureText,
                    LeadValue.HasValue,
                    LeadText,
                    SmokingValue.HasValue,
                    SmokingText,
                    IllegalDrugsValue.HasValue,
                    IllegalDrugsText,
                    EnvironmentalExposureOtherValue.HasValue,
                    EnvironmentalExposureOtherText.Sanitize() ?? "Other"
                    );

        [Display(Name = "Lead")]
        public bool? LeadValue { get; set; }
        
        [Display(Name = "Lead Text")]
        public string LeadText { get; set; }
        
        [Display(Name = "Smoking")]
        public bool? SmokingValue { get; set; }
        
        [Display(Name = "Smoking Text")]
        public string SmokingText { get; set; }
        
        [Display(Name = "Illegal Drugs")]
        public bool? IllegalDrugsValue { get; set; }
        
        [Display(Name = "Illegal Drugs Text")]
        public string IllegalDrugsText { get; set; }
        
        [Display(Name = "Environmental Exposure Other")]
        public bool? EnvironmentalExposureOtherValue { get; set; }
        
        [Display(Name = "Environmental Exposure Other Text")]
        public string EnvironmentalExposureOtherText { get; set; }
        
        [Display(Name = "Mental Health Concerns")]
        public bool? MentalHealthConcernsValue { get; set; }
        
        [Display(Name = "Mental Health Concerns Text")]
        public string MentalHealthConcernsText { get; set; }

        public bool LegacyMentalHealthValue => CustomCodeLines.FirstOrDefault(item => item.Name == "Mental Health Concerns") != null;

        public string MentalHealthConcerns => Formatting.CheckboxAnswers(
                    MentalHealthConcernsValue.HasValue || LegacyMentalHealthValue,
                    MentalHealthConcernsText ?? (LegacyMentalHealthValue ? "Mental Health Concerns" : null),
                    DepressionValue.HasValue,
                    DepressionText,
                    AnxietyValue.HasValue,
                    AnxietyText,
                    PanicDisorderValue.HasValue,
                    PanticDisorderText,
                    BipolarDisorderValue.HasValue,
                    BipolarDisorderText,
                    OppositionalDefiantDisorderValue.HasValue,
                    OppositionalDefiantDisorderText,
                    EatingDisorderValue.HasValue,
                    EatingDisorderText,
                    MentalHealthConcernsOtherValue.HasValue,
                    MentalHealthConcernsOtherText.Sanitize() ?? "Other"
                    );

        [Display(Name = "Depression")]
        public bool? DepressionValue { get; set; }
        
        [Display(Name = "Depression Text")]
        public string DepressionText { get; set; }
        
        [Display(Name = "Anxiety")]
        public bool? AnxietyValue { get; set; }
        
        [Display(Name = "Anxiety Text")]
        public string AnxietyText { get; set; }
        
        [Display(Name = "Panic Disorder")]
        public bool? PanicDisorderValue { get; set; }
        
        [Display(Name = "Panic Disorder Text")]
        public string PanticDisorderText { get; set; }
        
        [Display(Name = "Bipolar Disorder")]
        public bool? BipolarDisorderValue { get; set; }
        
        [Display(Name = "Bipolar Disorder Text")]
        public string BipolarDisorderText { get; set; }
        
        [Display(Name = "Oppositional Defiant Disorder")]
        public bool? OppositionalDefiantDisorderValue { get; set; }
        
        [Display(Name = "Oppositional Defiant Disorder Text")]
        public string OppositionalDefiantDisorderText { get; set; }
        
        [Display(Name = "Eating Disorder")]
        public bool? EatingDisorderValue { get; set; }
        
        [Display(Name = "Eating Disorder Text")]
        public string EatingDisorderText { get; set; }
        
        [Display(Name = "Mental Health Concerns Other")]
        public bool? MentalHealthConcernsOtherValue { get; set; }
        
        [Display(Name = "Mental Health Concerns Other Text")]
        public string MentalHealthConcernsOtherText { get; set; }
        
        [Display(Name = "Immunization Status")]
        public bool? ImmunizationStatusValue { get; set; }
        
        [Display(Name = "Immunization Status Text")]
        public string ImmunizationStatusText { get; set; }

        public string ImmunizationStatus => Formatting.CheckboxAnswers(
                    ImmunizationStatusValue.HasValue,
                    ImmunizationStatusText,
                    UpToDateValue.HasValue,
                    UpToDateText,
                    NeedsUpdatingValue.HasValue,
                    NeedsUpdatingText,
                    ParentOpposesValue.HasValue,
                    ParentOpposesText,
                    ImmunizationStatusOtherValue.HasValue,
                    ImmunizationStatusOtherText.Sanitize() ?? "Other"
                    );

        [Display(Name = "Up To Date")]
        public bool? UpToDateValue { get; set; }
        
        [Display(Name = "Up To Date Text")]
        public string UpToDateText { get; set; }
        
        [Display(Name = "Needs Updating")]
        public bool? NeedsUpdatingValue { get; set; }
        
        [Display(Name = "Needs Updating Text")]
        public string NeedsUpdatingText { get; set; }
        
        [Display(Name = "Parent Opposes")]
        public bool? ParentOpposesValue { get; set; }
        
        [Display(Name = "Parent Opposes Text")]
        public string ParentOpposesText { get; set; }
        
        [Display(Name = "Immunization Status Other")]
        public bool? ImmunizationStatusOtherValue { get; set; }
        
        [Display(Name = "Immunization Status Other Text")]
        public string ImmunizationStatusOtherText { get; set; }

        #endregion

        #region Expanded Pediatrics History

        public string SensoryHistoryHearingText { get; set; }
        public int? SensoryHistoryHearingValue { get; set; }
		public DateTime? SensoryHistoryHearingPreviouslyPassedScreenDate { get; set; }

		// Computed string property for Sensory History Hearing Value
		[Display(Name = "Hearing")]
        public string SensoryHistoryHearingDisplay => Formatting.CheckboxAnswers(
                    SensoryHistoryHearingValue.HasValue,
                    SensoryHistoryHearingText,
					SensoryHistoryHearingPreviouslyPassedScreenDate.HasValue,
					SensoryHistoryHearingPreviouslyPassedScreenDate.HasValue ? SensoryHistoryHearingPreviouslyPassedScreenDate.Value.ToString("MM/yyyy") : string.Empty,
					SensoryHistoryHearingFailedText.HasValue(),
                    SensoryHistoryHearingFailedText.Sanitize(),
                    SensoryHistoryHearingLossText.HasValue(),
                    SensoryHistoryHearingLossText.Sanitize(),
                    SensoryHistoryHearingEarInfectionFrequencyText.HasValue(),
                    SensoryHistoryHearingEarInfectionFrequencyText.Sanitize(),
                    SensoryHistoryHearingEarInfectionAntibioticsValue.HasValue,
                    SensoryHistoryHearingEarInfectionAntibioticsText,
                    SensoryHistoryHearingEarInfectionPeTubesValue.HasValue,
                    SensoryHistoryHearingEarInfectionPeTubesText
                    );
        public string SensoryHistoryHearingFailedText { get; set; }
        public string SensoryHistoryHearingLossText { get; set; }
        public string SensoryHistoryHearingEarInfectionFrequencyText { get; set; }
        public bool? SensoryHistoryHearingEarInfectionAntibioticsValue { get; set; }
        public string SensoryHistoryHearingEarInfectionAntibioticsText { get; set; }
        public bool? SensoryHistoryHearingEarInfectionPeTubesValue { get; set; }
        public string SensoryHistoryHearingEarInfectionPeTubesText { get; set; }
        public int? SensoryHistoryVisualValue { get; set; }
        
        // Computed string property for Sensory History Visual Value
        [Display(Name = "Visual")]
        public string SensoryHistoryVisualDisplay => Formatting.CheckboxAnswers(
                    SensoryHistoryVisualValue.HasValue,
                    SensoryHistoryVisualText,
                    SensoryHistoryVisualVisionExamDate.HasValue,
                    SensoryHistoryVisualVisionExamDate.HasValue ? SensoryHistoryVisualVisionExamDate.Value.ToString("MM/yyyy") : string.Empty,
                    SensoryHistoryVisualWearsGlassesText.HasValue(),
                    SensoryHistoryVisualWearsGlassesText.Sanitize(),
                    SensoryHistoryVisualVisionLossText.HasValue(),
                    SensoryHistoryVisualVisionLossText.Sanitize()
                    );

        public string SensoryHistoryVisualText { get; set; }
        public DateTime? SensoryHistoryVisualVisionExamDate { get; set; }
        public string SensoryHistoryVisualWearsGlassesText { get; set; }
        public string SensoryHistoryVisualVisionLossText { get; set; }
        public bool? SensoryIntegrationNoConcernsValue { get; set; }
        public string SensoryIntegrationNoConcernsText { get; set; }
        public int? SensoryIntegrationTactileValue { get; set; }
        
        // Computed string property for Sensory Integration Tactile Value
        [Display(Name = "Tactile")]
        public string SensoryIntegrationTactileDisplay => (SensoryIntegrationTactileText + ", " + SensoryIntegrationTactileComments.Sanitize()).Trim(',', ' ');

        public string SensoryIntegrationTactileText { get; set; }
        public string SensoryIntegrationTactileComments { get; set; }
        public int? SensoryIntegrationVestibularValue { get; set; }
        
        // Computed string property for Sensory Integration Vestibular Value
        [Display(Name = "Vestibular")]
        public string SensoryIntegrationVestibularDisplay => (SensoryIntegrationVestibularText + ", " + SensoryIntegrationVestibularComments.Sanitize()).Trim(',', ' ');

        public string SensoryIntegrationVestibularText { get; set; }
        public string SensoryIntegrationVestibularComments { get; set; }
        public int? SensoryIntegrationProprioceptiveValue { get; set; }
        
        // Computed string property for Sensory Integration Proprioceptive Value
        [Display(Name = "Proprioceptive")]
        public string SensoryIntegrationProprioceptiveDisplay => (SensoryIntegrationProprioceptiveText + ", " + SensoryIntegrationProprioceptiveComments.Sanitize()).Trim(',', ' ');

        public string SensoryIntegrationProprioceptiveText { get; set; }
        public string SensoryIntegrationProprioceptiveComments { get; set; }
        public int? SensoryIntegrationAuditoryValue { get; set; }
        
        // Computed string property for Sensory Integration Auditory Value
        [Display(Name = "Auditory")]
        public string SensoryIntegrationAuditoryDisplay => (SensoryIntegrationAuditoryText + ", " + SensoryIntegrationAuditoryComments.Sanitize()).Trim(',', ' ');

        public string SensoryIntegrationAuditoryText { get; set; }
        public string SensoryIntegrationAuditoryComments { get; set; }
        public int? SensoryIntegrationVisualValue { get; set; }
        
        // Computed string property for Sensory Integration Visual Value
        [Display(Name = "Visual")]
        public string SensoryIntegrationVisualDisplay => (SensoryIntegrationVisualText + ", " + SensoryIntegrationVisualComments.Sanitize()).Trim(',', ' ');

        public string SensoryIntegrationVisualText { get; set; }
        public string SensoryIntegrationVisualComments { get; set; }
        public int? SensoryIntegrationOralValue { get; set; }
        
        // Computed string property for Sensory Integration Oral Value
        [Display(Name = "Oral")]
        public string SensoryIntegrationOralDisplay => (SensoryIntegrationOralText + ", " + SensoryIntegrationOralComments.Sanitize()).Trim(',', ' ');

        public string SensoryIntegrationOralText { get; set; }
        public string SensoryIntegrationOralComments { get; set; }
        public int? SensoryIntegrationOlfactoryValue { get; set; }
        
        // Computed string property for Sensory Integration Olfactory Value
        [Display(Name = "Olfactory")]
        public string SensoryIntegrationOlfactoryDisplay => (SensoryIntegrationOlfactoryText + ", " + SensoryIntegrationOlfactoryComments.Sanitize()).Trim(',', ' ');

        public string SensoryIntegrationOlfactoryText { get; set; }
        public string SensoryIntegrationOlfactoryComments { get; set; }
        public int? SensoryIntegrationGustatoryValue { get; set; }
        public string SensoryIntegrationGustatoryText { get; set; }
        public string SensoryIntegrationGustatoryComments { get; set; }
        // Computed string property for Sensory Integration Gustatory Value
        [Display(Name = "Gustatory")]
        public string SensoryIntegrationGustatoryDisplay => (SensoryIntegrationGustatoryText + ", " + SensoryIntegrationGustatoryComments.Sanitize()).Trim(',', ' ');
        public string SensoryHistoryComments { get; set; }

        //ADJUNCT AND ALTERNATIVE THERAPIES/TREATMENTS        
        public List<OptionListBaseModel> AdjunctAlternativeTherapies { get; set; }
        public bool? AdjunctAlternativeTherapyDietaryRestrictionGlutenValue { get; set; }
        public string AdjunctAlternativeTherapyDietaryRestrictionGlutenText { get; set; }
        public bool? AdjunctAlternativeTherapyDietaryRestrictionCaseinValue { get; set; }
        public string AdjunctAlternativeTherapyDietaryRestrictionCaseinText { get; set; }
        public bool? AdjunctAlternativeTherapyDietaryRestrictionDairyValue { get; set; }
        public string AdjunctAlternativeTherapyDietaryRestrictionDairyText { get; set; }
        public bool? AdjunctAlternativeTherapyDietaryRestrictionOtherValue { get; set; }
        public string AdjunctAlternativeTherapyDietaryRestrictionOtherText { get; set; }
        [Display(Name = "Adjunct and Alternative Therapies/Treatments Comments")]
        public string AdjunctAlternativeTherapyComments { get; set; }

        // Computed string property for Adjunct Alternative Therapy
        [Display(Name = "Adjunct and Alternative Therapies or Treatments:")]
        public string AdjunctAlternativeTherapiesDisplay
        {
            get
            {
                return string.Join(", ",
                    AdjunctAlternativeTherapies.Select(option => 
                        option.OptionText == "Dietary Restrictions" 
                        ? Formatting.CheckboxAnswers(true, option.OptionText.Sanitize(),
                            AdjunctAlternativeTherapyDietaryRestrictionGlutenValue.HasValue,
                            AdjunctAlternativeTherapyDietaryRestrictionGlutenText.Sanitize(),
                            AdjunctAlternativeTherapyDietaryRestrictionCaseinValue.HasValue,
                            AdjunctAlternativeTherapyDietaryRestrictionCaseinText.Sanitize(),
                            AdjunctAlternativeTherapyDietaryRestrictionDairyValue.HasValue,
                            AdjunctAlternativeTherapyDietaryRestrictionDairyText.Sanitize(),
                            AdjunctAlternativeTherapyDietaryRestrictionOtherValue.HasValue,
                            AdjunctAlternativeTherapyDietaryRestrictionOtherText.Sanitize() ?? "Other")
                        : option.OptionText.Sanitize()).ToList());
            }
        }

        //SOCIAL HISTORY        
        [Display(Name = "Guardian 1 First Name")]
        public string SocialHistoryGuardian1FirstName { get; set; }
        
        [Display(Name = "Guardian 1 Last Name")]
        public string SocialHistoryGuardian1LastName { get; set; }
        
        [Display(Name = "Guardian 1 Relation")]
        public string SocialHistoryGuardian1RelationText { get; set; }
        
        [Display(Name = "Guardian 1 Relation Value")]
        public int? SocialHistoryGuardian1RelationValue { get; set; }

        [Display(Name = "Guardian 1")]
        public string SocialHistoryGuardian1Display => Formatting.CheckboxAnswers(
                    SocialHistoryGuardian1FirstName.HasValue() ||
                    SocialHistoryGuardian1LastName.HasValue(),
                    (SocialHistoryGuardian1FirstName.Sanitize() + " " +
                     SocialHistoryGuardian1LastName.Sanitize()).Trim(),
                    SocialHistoryGuardian1RelationText.HasValue(),
                    SocialHistoryGuardian1RelationText
                    ).Trim(',', ' ');

        [Display(Name = "Guardian 2 First Name")]
        public string SocialHistoryGuardian2FirstName { get; set; }
        
        [Display(Name = "Guardian 2 Last Name")]
        public string SocialHistoryGuardian2LastName { get; set; }
        
        [Display(Name = "Guardian 2 Relation")]
        public string SocialHistoryGuardian2RelationText { get; set; }
        
        [Display(Name = "Guardian 2 Relation Value")]
        public int? SocialHistoryGuardian2RelationValue { get; set; }

        [Display(Name = "Guardian 2")]
        public string SocialHistoryGuardian2Display => Formatting.CheckboxAnswers(
                    SocialHistoryGuardian2FirstName.HasValue() ||
                    SocialHistoryGuardian2LastName.HasValue(),
                    (SocialHistoryGuardian2FirstName.Sanitize() + " " +
                     SocialHistoryGuardian2LastName.Sanitize()).Trim(),
                    SocialHistoryGuardian2RelationText.HasValue(),
                    SocialHistoryGuardian2RelationText
                    ).Trim(',', ' ');

        public List<PersonModel> OthersLivingInHome { get; set; }

        [Display(Name = "Others living in the home")]
        public string OthersLivingInHomeDisplay => string.Join("<br />",
            OthersLivingInHome.Select(p => Formatting.CheckboxAnswers(
                p.FirstName.HasValue() || p.LastName.HasValue(),
                (p.FirstName.Sanitize() + " " +
                 p.LastName.Sanitize()).Trim(),
                p.RelationText.HasValue(),
                p.RelationText,
                p.Age.HasValue,
                p.Age.ToString(),
                p.RelationComments.HasValue(),
                p.RelationComments.Sanitize()
                ).Trim(',', ' ')).ToList());
        public List<PersonModel> MembersRestrictedFromContactWithChild { get; set; }

        [Display(Name = "Family members/others restricted from contact with the child")]
        public string MembersRestrictedFromContactWithChildDisplay => string.Join("<br />",
            MembersRestrictedFromContactWithChild.Select(p => Formatting.CheckboxAnswers(
                p.FirstName.HasValue() || p.LastName.HasValue(),
                (p.FirstName.Sanitize() + " " +
                 p.LastName.Sanitize()).Trim(),
                p.RelationText.HasValue(),
                p.RelationText,
                p.Age.HasValue,
                p.Age.ToString(),
                p.RelationComments.HasValue(),
                p.RelationComments.Sanitize()
                ).Trim(',', ' ')).ToList());

        [Display(Name = "Family issues and concerns relevant to treatment")]
        public string SocialHistoryFamilyIssuesComments { get; set; }
        
        [Display(Name = "Activities and interests")]
        public string SocialHistoryActivitiesInterestsComments { get; set; }

        //PARENTAL CONCERNS AND DIAGNOSTIC QUESTIONS        
        public List<OptionListBaseModel> ParentalConcerns { get; set; }

        [Display(Name = "Patient/caregiver expressed concerns about development in the following areas")]
        public string ParentalConcernsDisplay => string.Join(", ", ParentalConcerns.Select(f => f.OptionText.Sanitize()).ToList());

        [Display(Name = "Parental Concerns and Diagnostic Questions Comments")]
        public string ParentalConcernsComments { get; set; }

        #endregion

        public class MedicalHistoryLine
        {
            public int? PatientSystemID { get; set; }
            public int? PatientMedicalHistoryItemID { get; set; }
            public int? FacilityMedicalHistoryItemID { get; set; }
            public int? MasterMedicalHistoryItemID { get; set; }
            public int? FacilitySystemID { get; set; }
            public DateTime? HistoryDate { get; set; }
            public string Name { get; set; }
            public string Comment { get; set; }

            //Used for sorting the elements for display
            public int? ItemSortOrder { get; set; }
            public bool? AddToProblemList { get; set; }

            public ICD9Model ICD9Code { get; set; }
            public ICD10Model ICD10Code { get; set; }

            public string ICD9Description { get; set; }
            public string ICD9Modifier { get; set; }

            public string ICD10Description { get; set; }
            public string ICD10Modifier { get; set; }

            public ICD9Model RelatedICD9 { get; set; }
            public ICD10Model RelatedICD10 { get; set; }

            public MedicalHistoryLine()
            {
                Name = string.Empty;
                Comment = string.Empty;
                ICD9Code = null;
                ICD9Description = string.Empty;
                ICD9Modifier = string.Empty;
                RelatedICD10 = new ICD10Model();

                ICD10Code = null;
                ICD10Description = string.Empty;
                ICD10Modifier = string.Empty;
                RelatedICD9 = new ICD9Model();


            }
        }

        public class PerNegHistoryLine
        {
            public int? PertinentNegativesPatientItemID { get; set; }
            public string DiagnosisName { get; set; }
            public string PerNegComment { get; set; }

            public ICD9Model ICD9Code { get; set; }
            public ICD10Model ICD10Code { get; set; }

            public string ICD9Description { get; set; }
            public string ICD9Modifier { get; set; }

            public string ICD10Description { get; set; }
            public string ICD10Modifier { get; set; }

            public ICD9Model RelatedICD9 { get; set; }
            public ICD10Model RelatedICD10 { get; set; }

            public PerNegHistoryLine()
            {
                DiagnosisName = string.Empty;
                PerNegComment = string.Empty;
                ICD9Code = null;
                ICD9Description = string.Empty;
                ICD9Modifier = string.Empty;
                RelatedICD10 = new ICD10Model();

                ICD10Code = null;
                ICD10Description = string.Empty;
                ICD10Modifier = string.Empty;
                RelatedICD9 = new ICD9Model();
            }
        }

     
    }
}
