using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PainAssessmentDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Patient Pain Assessment Instance ID")]
        public int? PatientPainAssessmentInstanceID { get; set; }
        
        [Display(Name = "Have Pain Code")]
        public int? HavePainCode { get; set; }
        
        [Display(Name = "Have Pain")]
        public string HavePain { get; set; }
        
        [Display(Name = "Current Pain Level Code")]
        public int? CurrentPainLevelCode { get; set; }
        
        [Display(Name = "Current Pain Level")]
        public string CurrentPainLevel { get; set; }

        [Display(Name = "Current Pain Level")]
        public string CurrentPainLevelText { get { return !string.IsNullOrEmpty(CurrentPainLevel) ? CurrentPainLevel + "/10" : string.Empty; } }

        [Display(Name = "Worst Pain Level Code")]
        public int? WorstPainLevelCode { get; set; }

        [Display(Name = "Worst Pain Level")]
        public string WorstPainLevelText { get { return !string.IsNullOrEmpty(WorstPainLevel) ? WorstPainLevel + "/10" : string.Empty; } }

        [Display(Name = "Worst Pain Level")]
        public string WorstPainLevel { get; set; }
        
        [Display(Name = "Least Pain Level Code")]
        public int? LeastPainLevelCode { get; set; }

        [Display(Name = "Least Pain Level")]
        public string LeastPainLevelText { get { return !string.IsNullOrEmpty(LeastPainLevel) ? LeastPainLevel + "/10" : string.Empty; } }

        [Display(Name = "Least Pain Level")]
        public string LeastPainLevel { get; set; }
        
        [Display(Name = "Tolerable Pain Level Code")]
        public int? TolerablePainLevelCode { get; set; }

        [Display(Name = "Tolerable Pain Level")]
        public string TolerablePainLevelText { get { return !string.IsNullOrEmpty(TolerablePainLevel) ?  TolerablePainLevel + "/10" : string.Empty; } }

        [Display(Name = "Tolerable Pain Level")]
        public string TolerablePainLevel { get; set; }
        
        [Display(Name = "Location")]
        public string Location { get; set; }
        
        [Display(Name = "Sharp")]
        public bool Sharp { get; set; }
        
        [Display(Name = "Stabbing")]
        public bool Stabbing { get; set; }
        
        [Display(Name = "Burning")]
        public bool Burning { get; set; }
        
        [Display(Name = "Shooting")]
        public bool Shooting { get; set; }
        
        [Display(Name = "Cramping")]
        public bool Cramping { get; set; }
        
        [Display(Name = "Dull")]
        public bool Dull { get; set; }
        
        [Display(Name = "Heavy")]
        public bool Heavy { get; set; }
        
        [Display(Name = "Aching")]
        public bool Aching { get; set; }
        
        [Display(Name = "Tender")]
        public bool Tender { get; set; }
        
        [Display(Name = "Splitting")]
        public bool Splitting { get; set; }
        
        [Display(Name = "Tiring")]
        public bool Tiring { get; set; }
        
        [Display(Name = "Exhausting")]
        public bool Exhausting { get; set; }
        
        [Display(Name = "Throbbing")]
        public bool Throbbing { get; set; }
        
        [Display(Name = "Difficult to Localize")]
        public bool DifficulttoLocalize { get; set; }
        
        [Display(Name = "Easily Localized")]
        public bool EasilyLocalized { get; set; }
        
        [Display(Name = "Claudication Code")]
        public int? ClaudicationCode { get; set; }
        
        [Display(Name = "Pain in the legs after walking a short time (claudication)")]
        public string Claudication { get; set; }
        
        [Display(Name = "Dependant Pain Code")]
        public int? DependantPainCode { get; set; }
        
        [Display(Name = "Pain when legs are hanging down (dependant pain)")]
        public string DependantPain { get; set; }
        
        [Display(Name = "Elevated Code")]
        public int? ElevatedCode { get; set; }
        
        [Display(Name = "Pain when legs are elevated")]
        public string Elevated { get; set; }
        
        [Display(Name = "Pain During Sleep Code")]
        public int? PainDuringSleepCode { get; set; }
        
        [Display(Name = "Pain during the night when you are in bed sleeping")]
        public string PainDuringSleep { get; set; }
        
        [Display(Name = "Wakeup Pain Code")]
        public int? WakeupPainCode { get; set; }
        
        [Display(Name = "Does the pain wake you up at night")]
        public string WakeupPain { get; set; }
        
        [Display(Name = "Dressing Change Code")]
        public int? DressingChangeCode { get; set; }
        
        [Display(Name = "Dressing Change")]
        public string DressingChange { get; set; }
        
        [Display(Name = "Movement Pain Code")]
        public int? MovementPainCode { get; set; }
        
        [Display(Name = "Pain with movement")]
        public string MovementPain { get; set; }
        
        [Display(Name = "Constant Pain Code")]
        public int? ConstantPainCode { get; set; }
        
        [Display(Name = "Constant Pain")]
        public string ConstantPain { get; set; }
        
        [Display(Name = "Intermittent Pain")]
        public int? IntermittentPain { get; set; }
        
        [Display(Name = "Minutes")]
        public string Minutes { get; set; }
        
        [Display(Name = "Hours")]
        public string Hours { get; set; }
        
        [Display(Name = "Constant")]
        public bool Constant { get; set; }
        
        [Display(Name = "Medication Code")]
        public int? MedicationCode { get; set; }
        
        [Display(Name = "Medication")]
        public string Medication { get; set; }
        
        [Display(Name = "Rest Code")]
        public int? RestCode { get; set; }
        
        [Display(Name = "Rest")]
        public string Rest { get; set; }
        
        [Display(Name = "Activity Code")]
        public int? ActivityCode { get; set; }
        
        [Display(Name = "Activity")]
        public string Activity { get; set; }
        
        [Display(Name = "Heat Application Code")]
        public int? HeatApplicationCode { get; set; }
        
        [Display(Name = "Heat Application")]
        public string HeatApplication { get; set; }
        
        [Display(Name = "Cold Application Code")]
        public int? ColdApplicationCode { get; set; }
        
        [Display(Name = "Cold Application")]
        public string ColdApplication { get; set; }
        
        [Display(Name = "Massage Code")]
        public int? MassageCode { get; set; }
        
        [Display(Name = "Massage")]
        public string Massage { get; set; }

        /// <summary>
        ///  Gets or Sets T.E.N.S.
        /// </summary>
        [Display(Name = "T.E.N.S. Code")]
        public int? TENSCode { get; set; }
        
        [Display(Name = "T.E.N.S.")]
        public string TENS { get; set; }
        
        [Display(Name = "Other")]
        public string Other { get; set; }
        
        [Display(Name = "Current Pain Management Code")]
        public int? CurrentPainManagementCode { get; set; }
        
        [Display(Name = "Is the Current Pain Management Adequate")]
        public string CurrentPainManagement { get; set; }
        
        [Display(Name = "Sleep Capacity Code")]
        public int? SleepCapacityCode { get; set; }
        
        [Display(Name = "Sleep Capacity")]
        public string SleepCapacity { get; set; }
        
        [Display(Name = "Appetite Capacity Code")]
        public int? AppetiteCapacityCode { get; set; }
        
        [Display(Name = "Appetite Capacity")]
        public string AppetiteCapacity { get; set; }
        
        [Display(Name = "Bladder Continence Code")]
        public int? BladderContinenceCode { get; set; }
        
        [Display(Name = "Bladder Continence")]
        public string BladderContinence { get; set; }
        
        [Display(Name = "Bowel Continence Code")]
        public int? BowelContinenceCode { get; set; }
        
        [Display(Name = "Bowel Continence")]
        public string BowelContinence { get; set; }
        
        [Display(Name = "Toileting Code")]
        public int? ToiletingCode { get; set; }
        
        [Display(Name = "Toileting")]
        public string Toileting { get; set; }
        
        [Display(Name = "Dressing Code")]
        public int? DressingCode { get; set; }
        
        [Display(Name = "Dressing")]
        public string Dressing { get; set; }
        
        [Display(Name = "Bathing Code")]
        public int? BathingCode { get; set; }
        
        [Display(Name = "Bathing")]
        public string Bathing { get; set; }
        
        [Display(Name = "Relationships Code")]
        public int? RelationshipsCode { get; set; }
        
        [Display(Name = "Relationships")]
        public string Relationships { get; set; }
        
        [Display(Name = "Emotions Code")]
        public int? EmotionsCode { get; set; }
        
        [Display(Name = "Emotions")]
        public string Emotions { get; set; }
        
        [Display(Name = "Work Capacity Code")]
        public int? WorkCapacityCode { get; set; }
        
        [Display(Name = "Work Capacity")]
        public string WorkCapacity { get; set; }
        
        [Display(Name = "Drive Capacity Code")]
        public int? DriveCapacityCode { get; set; }
        
        [Display(Name = "Drive Capacity")]
        public string DriveCapacity { get; set; }
        
        [Display(Name = "Hobbies Capacity Code")]
        public int? HobbiesCapacityCode { get; set; }
        
        [Display(Name = "Hobbies Capacity")]
        public string HobbiesCapacity { get; set; }
        
        [Display(Name = "Current Pain Medication")]
        public string CurrentPainMedication { get; set; }
        
        [Display(Name = "Goals for Pain Management")]
        public string GoalsForPainManagement { get; set; }
        
        [Display(Name = "Comments")]
        public string Comments { get; set; }
        
        [Display(Name = "No Pain Selected")]
        public bool NoPainSelected { get; set; }
        
        [Display(Name = "Modify Pain Management")]
        public string ModifyPainManagement { get; set; }
        
        public string SiteLocationFreeTextField { get; set; }
        
        [Display(Name = "Character of Pain Other")]
        public string CharacterOfPainOther { get; set; }
        
        public List<MedicationModel> Medications { get; set; }
        
        [Display(Name = "Not Eligible for PA")]
        public string NotEligibleForPA { get; set; }
        
        [Display(Name = "Not Eligible for PA Text")]
        public string NotEligibleForPAText { get; set; }
        private int? _version { get; set; }
        public int? Version
        {
            get { return _version ?? 1; }
            set { _version = value; }
        }

        /// <summary>
        /// Bool that lets you know if you should show old medications on data entry page.
        /// </summary>
        public bool HasOldMedications
        {
            get
            {
                return (!string.IsNullOrEmpty(CurrentPainMedication));
            }
        }

        // For National Healing Client:
        public bool PainLocationGeneralized { get; set; }
        public bool PainLocationInUlcers { get; set; }

        #region Enhanced Pain Assessment Fields

        public List<PainLocationModel> PainLocations { get; set; }

        #endregion

        public PainAssessmentDocumentModel()
        {
            HavePain = string.Empty;
            CurrentPainLevel = string.Empty;
            WorstPainLevel = string.Empty;
            LeastPainLevel = string.Empty;
            TolerablePainLevel = string.Empty;
            Location = string.Empty;
            Sharp = false;
            Stabbing = false;
            Burning = false;
            Shooting = false;
            Cramping = false;
            Dull = false;
            Heavy = false;
            Aching = false;
            Tender = false;
            Splitting = false;
            Tiring = false;
            Exhausting = false;
            Throbbing = false;
            DifficulttoLocalize = false;
            EasilyLocalized = false;
            Claudication = string.Empty;
            DependantPain = string.Empty;
            Elevated = string.Empty;
            PainDuringSleep = string.Empty;
            WakeupPain = string.Empty;
            DressingChange = string.Empty;
            MovementPain = string.Empty;
            ConstantPain = string.Empty;
            Minutes = string.Empty;
            Hours = string.Empty;
            Constant = false;
            Medication = string.Empty;
            Rest = string.Empty;
            Activity = string.Empty;
            ColdApplication = string.Empty;
            HeatApplication = string.Empty;
            Massage = string.Empty;
            TENS = string.Empty;
            Other = string.Empty;
            CurrentPainManagement = string.Empty;
            SleepCapacity = string.Empty;
            AppetiteCapacity = string.Empty;
            BladderContinence = string.Empty;
            BowelContinence = string.Empty;
            Toileting = string.Empty;
            Dressing = string.Empty;
            Bathing = string.Empty;
            Relationships = string.Empty;
            Emotions = string.Empty;
            WorkCapacity = string.Empty;
            DriveCapacity = string.Empty;
            HobbiesCapacity = string.Empty;
            CurrentPainMedication = string.Empty;
            GoalsForPainManagement = string.Empty;
            Comments = string.Empty;
            NoPainSelected = false;
            ModifyPainManagement = string.Empty;
            CharacterOfPainOther = string.Empty;
            // For National Healing Client:
            PainLocationGeneralized = false;
            PainLocationInUlcers = false;
            Medications = new List<MedicationModel>();
            //PQRS Measure 131
            NotEligibleForPA = string.Empty;
            NotEligibleForPAText = string.Empty;
            //Enhanced Pain Assessment
            PainLocations = new List<PainLocationModel>();
        }

        /// <summary>
        /// Gets the combined time text for hours and minutes
        /// </summary>
        public string GetCombinedTimeText()
        {
            var timeComponents = new List<string>();
            
            if (!string.IsNullOrWhiteSpace(Hours))
            {
                timeComponents.Add($"Hours: {Hours}");
            }
            
            if (!string.IsNullOrWhiteSpace(Minutes))
            {
                timeComponents.Add($"Minutes: {Minutes}");
            }
            
            return string.Join(", ", timeComponents);
        }

        /// <summary>
        /// Gets the character of pain text from all the pain character fields
        /// </summary>
        public string GetCharacterOfPainText()
        {
            var painCharacters = new List<string>();

            if (Sharp) painCharacters.Add("Sharp");
            if (Stabbing) painCharacters.Add("Stabbing");
            if (Burning) painCharacters.Add("Burning");
            if (Shooting) painCharacters.Add("Shooting");
            if (Cramping) painCharacters.Add("Cramping");
            if (Dull) painCharacters.Add("Dull");
            if (Heavy) painCharacters.Add("Heavy");
            if (Aching) painCharacters.Add("Aching");
            if (Tender) painCharacters.Add("Tender");
            if (Splitting) painCharacters.Add("Splitting");
            if (Tiring) painCharacters.Add("Tiring");
            if (Exhausting) painCharacters.Add("Exhausting");
            if (Throbbing) painCharacters.Add("Throbbing");
            if (DifficulttoLocalize) painCharacters.Add("Difficult to Localize");
            if (EasilyLocalized) painCharacters.Add("Easily Localized");
            
            if (!string.IsNullOrWhiteSpace(CharacterOfPainOther))
            {
                painCharacters.Add($"Other: {CharacterOfPainOther}");
            }

            return string.Join(", ", painCharacters);
        }
    }

    public class PainLocationModel
    {
        public int? LocationId { get; set; }
        public int? PatientPainAssessmentId { get; set; }
        public int? Location { get; set; }
        public string LocationText { get; set; }
        public int? PainMeasuredMethod { get; set; }
        [Display(Name = "Pain Measured Method")]
        public string PainMeasuredText { get; set; }
        public int? DurationOfPain { get; set; }
        [Display(Name = "Duration Of Pain")]
        public string DurationOfPainText { get; set; }
        public int? PainLevelAtRest { get; set; }
        [Display(Name = "Pain Level At Rest")]
        public string PainLevelatRestText { get; set; }
        public int? PainLevelWithActivity { get; set; }
        [Display(Name = "Pain Level With Activity")]
        public string PainLevelWithActivityText { get; set; }
        public int? WorstPainLevel { get; set; }
        [Display(Name = "Worst Pain Level")]
        public string WorstPainLevelText { get; set; }
        public int? LeastPainLevel { get; set; }
        [Display(Name = "Least Pain Level")]
        public string LeastPainLevelText { get; set; }
        public bool Aching { get; set; }
        public bool Burning { get; set; }
        public bool Cramping { get; set; }
        public bool Dull { get; set; }
        public bool Electrical { get; set; }
        public bool Heavy { get; set; }
        public bool Localized { get; set; }
        public bool Radiating { get; set; }
        public bool Sharp { get; set; }
        public bool Shooting { get; set; }
        public bool Stabbing { get; set; }
        public bool Tender { get; set; }
        public bool Throbbing { get; set; }
        public bool Tiring { get; set; }
        public bool Other { get; set; }
        public string OtherText { get; set; }

        public List<FactorModel> ExacerbatingFactors { get; set; }
        public string ExacerbatingFactorComments { get; set; }
        public List<FactorModel> RelievingFactors { get; set; }
        public string RelievingFactorComments { get; set; }
        public int? PainManagementAdequate { get; set; }

        public PainLocationModel()
        {
            LocationText = string.Empty;
            PainMeasuredText = string.Empty;
            DurationOfPainText = string.Empty;
            PainLevelatRestText = string.Empty;
            PainLevelWithActivityText = string.Empty;
            WorstPainLevelText = string.Empty;
            LeastPainLevelText = string.Empty;
            ExacerbatingFactors = new List<FactorModel>();
            ExacerbatingFactorComments = string.Empty;
            RelievingFactors = new List<FactorModel>();
            RelievingFactorComments = string.Empty;
            OtherText = string.Empty;
        }

        /// <summary>
        /// Gets the character of pain text for this location
        /// </summary>
        public string GetCharacterOfPainText()
        {
            var painCharacters = new List<string>();

            if (Aching) painCharacters.Add("Aching");
            if (Burning) painCharacters.Add("Burning");
            if (Cramping) painCharacters.Add("Cramping");
            if (Dull) painCharacters.Add("Dull");
            if (Electrical) painCharacters.Add("Electrical");
            if (Heavy) painCharacters.Add("Heavy");
            if (Localized) painCharacters.Add("Localized");
            if (Radiating) painCharacters.Add("Radiating");
            if (Sharp) painCharacters.Add("Sharp");
            if (Shooting) painCharacters.Add("Shooting");
            if (Stabbing) painCharacters.Add("Stabbing");
            if (Tender) painCharacters.Add("Tender");
            if (Throbbing) painCharacters.Add("Throbbing");
            if (Tiring) painCharacters.Add("Tiring");
            
            if (Other && !string.IsNullOrWhiteSpace(OtherText))
            {
                painCharacters.Add($"Other: {OtherText}");
            }

            return string.Join(", ", painCharacters);
        }
    }

    public class FactorModel
    {
        public int? FactorId { get; set; }
        public int? LocationId { get; set; }
        public int? FactorCode { get; set; }
        public string FactorText { get; set; }
        [Display(Name = "Other Factors")]
        public string FactorOtherText { get; set; }
        public int? FactorYesNo { get; set; }
        public string Comments { get; set; }
        [Display(Name = "Additional Value")]
        public string FactorAdditionalValue { get; set; }
        public bool AllowAdditionalValue { get; set; }

        public FactorModel()
        {
            FactorText = string.Empty;
            FactorOtherText = string.Empty;
            Comments = string.Empty;
            FactorAdditionalValue = string.Empty;
        }
    }
}
