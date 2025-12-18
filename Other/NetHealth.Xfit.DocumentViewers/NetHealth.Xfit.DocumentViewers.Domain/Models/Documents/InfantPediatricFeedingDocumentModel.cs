
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class InfantPediatricFeedingDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Infant Pediatric Feeding Document ID")]
        public int InfantPediatricFeedingDocumentId { get; set; }
        
        #region Enteral Feeding
        
        [Display(Name = "TPN Start Date")]
        public DateTime? TpnStartDate { get; set; }
        
        [Display(Name = "TPN End Date")]
        public DateTime? TpnEndDate { get; set; }

        [Display(Name = "Bolus Feeding")]
        public bool? BolusFeeding { get; set; }
        
        [Display(Name = "Continuous Drip Feeding")]
        public bool? ContinuousDripFeeding { get; set; }
        
        [Display(Name = "Rate")]
        public string Rate { get; set; }
        
        [Display(Name = "Schedule")]
        public string Schedule { get; set; }
        
        [Display(Name = "Night Time")]
        public bool? NightTime { get; set; }
        
        [Display(Name = "Enteral Feeding Comments/Observations")]
        public string EnteralFeedingComments { get; set; }
        
        #endregion
        
        #region Breast Feeding
        
        [Display(Name = "Did Not Breastfeed")]
        public bool? DidNotBreastfeed { get; set; }
        
        [Display(Name = "Minutes Per Breast Right")]
        public decimal? MinutesSpentRight { get; set; }
        
        [Display(Name = "Minutes Per Breast Left")]
        public decimal? MinutesSpentLeft { get; set; }
        
        [Display(Name = "Nipple Shield Left")]
        public bool? NippleShieldLeft { get; set; }
        
        [Display(Name = "Nipple Shield Right")]
        public bool? NippleShieldRight { get; set; }

        [Display(Name = "Presentation")]
        public string PresentationBreast { get; set; }
        
        [Display(Name = "Perception of Milk Production")]
        public string PerceptionOfProductionBreast { get; set; }
        
        [Display(Name = "Mother's Perceived Challenges of Breastfeeding")]
        public string PerceivedChallenges { get; set; }

        [Display(Name = "Breast Feeding Comments/Observations")]
        public string BreastFeedingComments { get; set; }
        
        #endregion
        
        #region Bottle Feeding
        
        [Display(Name = "Intake per Feeding (oz)")]
        public decimal? IntakePerFeedingOzBottle { get; set; }
        
        [Display(Name = "Intake per Feeding (cc)")]
        public decimal? IntakePerFeedingCcBottle { get; set; }
        
        [Display(Name = "Duration of Feeding")]
        public decimal? DurationOfFeeding { get; set; }
        
        [Display(Name = "Feedings per Day")]
        public int? FeedingsPerDay { get; set; }

        [Display(Name = "Feeder: Mom")]
        public bool? FeederMom { get; set; }
        
        [Display(Name = "Feeder: Dad")]
        public bool? FeederDad { get; set; }
        
        [Display(Name = "Feeder: Sibling")]
        public bool? FeederSibling { get; set; }
        
        [Display(Name = "Feeder: Other")]
        public bool? FeederOther { get; set; }
        
        [Display(Name = "Feeder Other Name")]
        public string FeederOtherName { get; set; }

        [Display(Name = "Bottle Feeding Comments/Observations")]
        public string BottleFeedingComments { get; set; }
        
        #endregion
        
        #region Cup/Straw Drinking

        [Display(Name = "Amount of Intake (oz)")]
        public decimal? IntakePerFeedingOzCupStraw { get; set; }
        
        [Display(Name = "Amount of Intake (cc)")]
        public decimal? IntakePerFeedingCcCupStraw { get; set; }
        
        [Display(Name = "Cup/Straw Drinking Comments/Observations")]
        public string CupStrawComments { get; set; }
        
        #endregion
        
        #region Solid Food Intake - Servings Per Day

        [Display(Name = "Baby Foods (Stage 1, 2, 3)")]
        public decimal? ServingsPerDayBabyFoods { get; set; }
        
        [Display(Name = "Pureed Table Foods")]
        public decimal? ServingsPerDayPureedTable { get; set; }
        
        [Display(Name = "Mashed Table Foods")]
        public decimal? ServingsPerDayMashedTable { get; set; }
        
        [Display(Name = "Easily Dissolvable")]
        public decimal? ServingsPerDayEasyDissolve { get; set; }
        
        [Display(Name = "Soft Solid (Mechanical Soft)")]
        public decimal? ServingsPerDaySoftSolids { get; set; }
        
        [Display(Name = "Hard/Firm Solids")]
        public decimal? ServingsPerDayHardSolids { get; set; }
        
        [Display(Name = "Tough Solids")]
        public decimal? ServingsPerDayToughSolids { get; set; }
        
        [Display(Name = "Other")]
        public decimal? ServingsPerDayOther { get; set; }
        
        #endregion
        
        #region Food Repertoire

        [Display(Name = "Food Repertoire: Fruits")]
        public string FoodRepertoireFruits { get; set; }

        [Display(Name = "Food Repertoire: Vegetables")]
        public string FoodRepertoireVeg { get; set; }
        
        [Display(Name = "Food Repertoire: Dairy")]
        public string FoodRepertoireDairy { get; set; }
        
        [Display(Name = "Food Repertoire: Grains")]
        public string FoodRepertoireGrains { get; set; }
        
        [Display(Name = "Food Repertoire: Meats")]
        public string FoodRepertoireMeats { get; set; }
        
        [Display(Name = "Length of Average Meal Time")]
        public string LengthOfAvgMeal { get; set; }
        
        #endregion
        
        #region Food Favorites

        [Display(Name = "Food Favorites: Fruits")]
        public string FoodFavoritesFruits { get; set; }
        
        [Display(Name = "Food Favorites: Vegetables")]
        public string FoodFavoritesVeg { get; set; }
        
        [Display(Name = "Food Favorites: Dairy")]
        public string FoodFavoritesDairy { get; set; }
        
        [Display(Name = "Food Favorites: Grains")]
        public string FoodFavoritesGrains { get; set; }
        
        [Display(Name = "Food Favorites: Meats")]
        public string FoodFavoritesMeats { get; set; }

        [Display(Name = "Food/Texture Aversions")]
        public string FoodTextureAversion { get; set; }
        
        [Display(Name = "Meal Time Behaviors")]
        public string MealTimeBehaviors { get; set; }
        
        [Display(Name = "Solid Food Comments/Observations")]
        public string SolidFoodComments { get; set; }
        
        #endregion

        #region Multi-Select Lists
        
        [Display(Name = "Enteral Nutrition")]
        public List<OptionListBaseModel> EnteralFeedingEnteralNutrition { get; set; }
        
        [Display(Name = "Position During Feeding")]
        public List<OptionListBaseModel> EnteralFeedingPositionDuringFeeding { get; set; }
        
        [Display(Name = "Associated Behaviors")]
        public List<OptionListBaseModel> EnteralFeedingAssociatedBehaviors { get; set; }
        
        [Display(Name = "Position During Feeding")]
        public List<OptionListBaseModel> BreastFeedingPositionDuringFeeding { get; set; }
        
        [Display(Name = "Infant Response During Feeding")]
        public List<OptionListBaseModel> BreastFeedingInfantResponseDuringFeeding { get; set; }
        
        [Display(Name = "Associated Behaviors")]
        public List<OptionListBaseModel> BreastFeedingAssociatedBehaviors { get; set; }
        
        [Display(Name = "Nipple")]
        public List<OptionListBaseModel> BottleFeedingNipple { get; set; }
        
        [Display(Name = "Position For Feedings")]
        public List<OptionListBaseModel> BottleFeedingPositionDuringfeeding { get; set; }
        
        [Display(Name = "Infant Response During Bottle Feeding")]
        public List<OptionListBaseModel> BottleFeedingInfantResponseDuringFeeding { get; set; }
        
        [Display(Name = "Associated Behaviors")]
        public List<OptionListBaseModel> BottleFeedingAssociatedBehaviors { get; set; }
        
        [Display(Name = "Presentation")]
        public List<OptionListBaseModel> CupStrawDrinkingPresentation { get; set; }
        
        [Display(Name = "Contents")]
        public List<OptionListBaseModel> CupStrawDrinkingContents { get; set; }
        
        [Display(Name = "Position During Feeding")]
        public List<OptionListBaseModel> CupStrawDrinkingPositionDuringFeeding { get; set; }
        
        [Display(Name = "Associated Behaviors")]
        public List<OptionListBaseModel> CupStrawDrinkingAssociatedbehaviors { get; set; }
        
        [Display(Name = "Feeding Methods")]
        public List<OptionListBaseModel> SolidFoodIntakeFeedingMethods { get; set; }
        
        [Display(Name = "Adaptive Equipment")]
        public List<OptionListBaseModel> SolidFoodIntakeAdaptiveEquipment { get; set; }
        
        [Display(Name = "Position During Feeding")]
        public List<OptionListBaseModel> SolidFoodIntakePositionDuringFeeding { get; set; }
        
        [Display(Name = "Temperature Preference")]
        public List<OptionListBaseModel> SolidFoodIntakeTemperaturePreference { get; set; }
        
        #endregion
        
        #region Visibility Properties
        
        // Section visibility based on WebForms HideAnswers logic
        public bool ShowEnteralFeedingSection => TpnStartDate.HasValue || TpnEndDate.HasValue || 
            BolusFeeding.HasValue || ContinuousDripFeeding.HasValue || 
            !string.IsNullOrEmpty(Rate) || !string.IsNullOrEmpty(Schedule) || 
            NightTime.HasValue || EnteralFeedingEnteralNutrition?.Count > 0 || 
            EnteralFeedingPositionDuringFeeding?.Count > 0 || EnteralFeedingAssociatedBehaviors?.Count > 0 || 
            !string.IsNullOrEmpty(EnteralFeedingComments);

        public bool ShowBreastFeedingSection => DidNotBreastfeed.HasValue || MinutesSpentRight.HasValue || 
            MinutesSpentLeft.HasValue || NippleShieldRight.HasValue || NippleShieldLeft.HasValue || 
            !string.IsNullOrEmpty(PresentationBreast) || !string.IsNullOrEmpty(PerceptionOfProductionBreast) || 
            !string.IsNullOrEmpty(PerceivedChallenges) || BreastFeedingInfantResponseDuringFeeding?.Count > 0 || 
            BreastFeedingAssociatedBehaviors?.Count > 0 || !string.IsNullOrEmpty(BreastFeedingComments);

        public bool ShowBottleFeedingSection => IntakePerFeedingOzBottle.HasValue || IntakePerFeedingCcBottle.HasValue || 
            DurationOfFeeding.HasValue || FeedingsPerDay.HasValue || BottleFeedingNipple?.Count > 0 || 
            FeederMom.HasValue || FeederDad.HasValue || FeederSibling.HasValue || FeederOther.HasValue || 
            BottleFeedingPositionDuringfeeding?.Count > 0 || BottleFeedingInfantResponseDuringFeeding?.Count > 0 || 
            BottleFeedingAssociatedBehaviors?.Count > 0 || !string.IsNullOrEmpty(BottleFeedingComments);

        public bool ShowCupStrawDrinkingSection => IntakePerFeedingOzCupStraw.HasValue || IntakePerFeedingCcCupStraw.HasValue || 
            CupStrawDrinkingPresentation?.Count > 0 || CupStrawDrinkingContents?.Count > 0 || 
            CupStrawDrinkingPositionDuringFeeding?.Count > 0 || CupStrawDrinkingAssociatedbehaviors?.Count > 0 || 
            !string.IsNullOrEmpty(CupStrawComments);

        public bool ShowSolidFoodIntakeSection => ServingsPerDayBabyFoods.HasValue || ServingsPerDayPureedTable.HasValue || 
            ServingsPerDayMashedTable.HasValue || ServingsPerDayEasyDissolve.HasValue || ServingsPerDaySoftSolids.HasValue || 
            ServingsPerDayHardSolids.HasValue || ServingsPerDayToughSolids.HasValue || ServingsPerDayOther.HasValue || 
            !string.IsNullOrEmpty(FoodRepertoireFruits) || !string.IsNullOrEmpty(FoodRepertoireVeg) || 
            !string.IsNullOrEmpty(FoodRepertoireDairy) || !string.IsNullOrEmpty(FoodRepertoireGrains) || 
            !string.IsNullOrEmpty(FoodRepertoireMeats) || !string.IsNullOrEmpty(LengthOfAvgMeal) || 
            SolidFoodIntakeFeedingMethods?.Count > 0 || SolidFoodIntakeAdaptiveEquipment?.Count > 0 || 
            SolidFoodIntakePositionDuringFeeding?.Count > 0 || !string.IsNullOrEmpty(FoodFavoritesFruits) || 
            !string.IsNullOrEmpty(FoodFavoritesVeg) || !string.IsNullOrEmpty(FoodFavoritesDairy) || 
            !string.IsNullOrEmpty(FoodFavoritesGrains) || !string.IsNullOrEmpty(FoodFavoritesMeats) || 
            SolidFoodIntakeTemperaturePreference?.Count > 0 || !string.IsNullOrEmpty(FoodTextureAversion) || 
            !string.IsNullOrEmpty(MealTimeBehaviors) || !string.IsNullOrEmpty(SolidFoodComments);
        
        #endregion

        #region Computed Properties for Conditional Display

        // TPN Section
        public bool HasTpnStartDate => TpnStartDate.HasValue;
        public bool HasTpnEndDate => TpnEndDate.HasValue;
        public bool HasTpnDates => HasTpnStartDate || HasTpnEndDate;

        // Type of Feeding
        public bool HasBolus => BolusFeeding == true;
        public bool HasContinuous => ContinuousDripFeeding == true;
        public bool HasTypeOfFeeding => HasBolus || HasContinuous;

        // Rate and Schedule
        public bool HasRate => !string.IsNullOrWhiteSpace(Rate);
        public bool HasSchedule => !string.IsNullOrWhiteSpace(Schedule);
        public bool HasNightTime => NightTime == true;
        public bool HasRateOrScheduleOrNightTime => HasRate || HasSchedule || HasNightTime;

        // Breast Feeding Minutes and Nipple Shields
        public bool HasMinutesRight => MinutesSpentRight.HasValue;
        public bool HasMinutesLeft => MinutesSpentLeft.HasValue;
        public bool HasNippleShieldRight => NippleShieldRight == true;
        public bool HasNippleShieldLeft => NippleShieldLeft == true;
        public bool HasBreastFeedingMinutesOrShields => HasMinutesRight || HasMinutesLeft || HasNippleShieldRight || HasNippleShieldLeft;

        // Bottle Feeding Intake
        public bool HasIntakeOz => IntakePerFeedingOzBottle.HasValue;
        public bool HasIntakeCc => IntakePerFeedingCcBottle.HasValue;
        public bool HasBottleIntake => HasIntakeOz || HasIntakeCc;

        // Cup/Straw Drinking Intake
        public bool HasIntakeOzCup => IntakePerFeedingOzCupStraw.HasValue;
        public bool HasIntakeCcCup => IntakePerFeedingCcCupStraw.HasValue;
        public bool HasCupIntake => HasIntakeOzCup || HasIntakeCcCup;

        // Feeders
        public bool HasFeederMom => FeederMom == true;
        public bool HasFeederDad => FeederDad == true;
        public bool HasFeederSibling => FeederSibling == true;
        public bool HasFeederOther => FeederOther == true;
        public bool HasFeederOtherName => !string.IsNullOrWhiteSpace(FeederOtherName);
        public bool HasFeeders => HasFeederMom || HasFeederDad || HasFeederSibling || HasFeederOther || HasFeederOtherName;

        // Servings Per Day
        public bool HasBabyFoods => ServingsPerDayBabyFoods.HasValue;
        public bool HasPureedTable => ServingsPerDayPureedTable.HasValue;
        public bool HasMashedTable => ServingsPerDayMashedTable.HasValue;
        public bool HasEasyDissolve => ServingsPerDayEasyDissolve.HasValue;
        public bool HasSoftSolids => ServingsPerDaySoftSolids.HasValue;
        public bool HasHardSolids => ServingsPerDayHardSolids.HasValue;
        public bool HasToughSolids => ServingsPerDayToughSolids.HasValue;
        public bool HasOtherSolids => ServingsPerDayOther.HasValue;
        public bool HasAnyServings => HasBabyFoods || HasPureedTable || HasMashedTable || HasEasyDissolve || HasSoftSolids || HasHardSolids || HasToughSolids || HasOtherSolids;

        // Food Repertoire
        public bool HasFruits => !string.IsNullOrWhiteSpace(FoodRepertoireFruits);
        public bool HasVeg => !string.IsNullOrWhiteSpace(FoodRepertoireVeg);
        public bool HasDairy => !string.IsNullOrWhiteSpace(FoodRepertoireDairy);
        public bool HasGrains => !string.IsNullOrWhiteSpace(FoodRepertoireGrains);
        public bool HasMeats => !string.IsNullOrWhiteSpace(FoodRepertoireMeats);
        public bool HasAnyRepertoire => HasFruits || HasVeg || HasDairy || HasGrains || HasMeats;

        // Food Favorites
        public bool HasFavFruits => !string.IsNullOrWhiteSpace(FoodFavoritesFruits);
        public bool HasFavVeg => !string.IsNullOrWhiteSpace(FoodFavoritesVeg);
        public bool HasFavDairy => !string.IsNullOrWhiteSpace(FoodFavoritesDairy);
        public bool HasFavGrains => !string.IsNullOrWhiteSpace(FoodFavoritesGrains);
        public bool HasFavMeats => !string.IsNullOrWhiteSpace(FoodFavoritesMeats);
        public bool HasAnyFavorites => HasFavFruits || HasFavVeg || HasFavDairy || HasFavGrains || HasFavMeats;

        // Multi-select Lists
        public bool HasFeedingMethods => SolidFoodIntakeFeedingMethods?.Any() == true;
        public bool HasAdaptiveEquipment => SolidFoodIntakeAdaptiveEquipment?.Any() == true;
        public bool HasFeedingMethodsOrEquipment => HasFeedingMethods || HasAdaptiveEquipment;

        #endregion

        public InfantPediatricFeedingDocumentModel()
        {
            EnteralFeedingEnteralNutrition = new List<OptionListBaseModel>();
            EnteralFeedingPositionDuringFeeding = new List<OptionListBaseModel>();
            EnteralFeedingAssociatedBehaviors = new List<OptionListBaseModel>();
            BreastFeedingPositionDuringFeeding = new List<OptionListBaseModel>();
            BreastFeedingInfantResponseDuringFeeding = new List<OptionListBaseModel>();
            BreastFeedingAssociatedBehaviors = new List<OptionListBaseModel>();
            BottleFeedingNipple = new List<OptionListBaseModel>();
            BottleFeedingPositionDuringfeeding = new List<OptionListBaseModel>();
            BottleFeedingInfantResponseDuringFeeding = new List<OptionListBaseModel>();
            BottleFeedingAssociatedBehaviors = new List<OptionListBaseModel>();
            CupStrawDrinkingPresentation = new List<OptionListBaseModel>();
            CupStrawDrinkingContents = new List<OptionListBaseModel>();
            CupStrawDrinkingPositionDuringFeeding = new List<OptionListBaseModel>();
            CupStrawDrinkingAssociatedbehaviors = new List<OptionListBaseModel>();
            SolidFoodIntakeFeedingMethods = new List<OptionListBaseModel>();
            SolidFoodIntakeAdaptiveEquipment = new List<OptionListBaseModel>();
            SolidFoodIntakePositionDuringFeeding = new List<OptionListBaseModel>();
            SolidFoodIntakeTemperaturePreference = new List<OptionListBaseModel>();
        }
    }
}
