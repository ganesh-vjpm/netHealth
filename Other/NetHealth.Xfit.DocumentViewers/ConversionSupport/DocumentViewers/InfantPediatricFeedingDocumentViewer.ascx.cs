using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.Standards.CDAR2.ClinicalDocument.Models;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_InfantPediatricFeedingDocumentViewer : DocumentViewer<InfantPediatricFeedingDocument>
{
    #region Overrides

    public override void RenderViewer()
    {
        BindLabels();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }
    }

    #endregion

    #region Private Methods

    private string convertBoolToYesNo(bool? value)
    {
        if (value.HasValue)
        {
            if (value.Value)
            {
                return "Yes";
            }
            else
            {
                return "";
            }
        }
        else
        {
            return "";
        }
    }

    private void BindLabels()
    {

        #region Enteral Nutrition

        lblTpnStartDate.Text = Document.TpnStartDate.HasValue ? Document.TpnStartDate.ToShortDateString() : "";
        lblTpnEndDate.Text = Document.TpnEndDate.HasValue ? Document.TpnEndDate.ToShortDateString() : "";
        lblBolusFeeding.Text = this.convertBoolToYesNo(Document.BolusFeeding);
        lblContinuousDripFeeding.Text = this.convertBoolToYesNo(Document.ContinuousDripFeeding);
        lblRate.Text = Document.Rate;
        lblSchedule.Text = Document.Schedule;
        lblNightTime.Text =this.convertBoolToYesNo( Document.NightTime);

        rptEnteralNutrition.DataSource = Document.EnteralFeedingEnteralNutrition;
        rptEnteralNutrition.DataBind();

        rptPositionDuringFeedingEnteral.DataSource = Document.EnteralFeedingPositionDuringFeeding;
        rptPositionDuringFeedingEnteral.DataBind();

        rptAssociatedBehaviorsEnteral.DataSource = Document.EnteralFeedingAssociatedBehaviors;
        rptAssociatedBehaviorsEnteral.DataBind();

        lblEnteralFeedingComments.Text = Document.EnteralFeedingComments;

        #endregion

        #region Breast Feeding

        lblDidNotBreastfeed.Text = this.convertBoolToYesNo(Document.DidNotBreastfeed);
        lblMinutesPerBreastRight.Text = Document.MinutesSpentRight.HasValue ? Document.MinutesSpentRight.Value.ToString() : "";
        lblMinutesPerBreastLeft.Text = Document.MinutesSpentLeft.HasValue ? Document.MinutesSpentLeft.Value.ToString() : "";

        lblNippleShieldRight.Text = this.convertBoolToYesNo(Document.NippleShieldRight);
        lblNippleShieldLeft.Text = this.convertBoolToYesNo(Document.NippleShieldLeft);

        rptPositionDuringFeedingBreast.DataSource = Document.BreastFeedingPositionDuringFeeding;
        rptPositionDuringFeedingBreast.DataBind();

        lblPresentation.Text = Document.PresentationBreast;
        lblPerceptionOfMilkProduction.Text = Document.PerceptionOfProductionBreast;
        lblPerceivedChallenges.Text = Document.PerceivedChallenges;

        rptInfantResponseBreast.DataSource = Document.BreastFeedingInfantResponseDuringFeeding;
        rptInfantResponseBreast.DataBind();

        rptAssociatedBehaviorsBreast.DataSource = Document.BreastFeedingAssociatedBehaviors;
        rptAssociatedBehaviorsBreast.DataBind();

        lblBreastFeedingComments.Text = Document.BreastFeedingComments;

        #endregion

        #region Bottle

        lblIntakePerFeedingOzBottle.Text = Document.IntakePerFeedingOzBottle.HasValue ? Document.IntakePerFeedingOzBottle.Value.ToString() : "";
        lblIntakePerFeedingCcBottle.Text = Document.IntakePerFeedingCcBottle.HasValue ? Document.IntakePerFeedingCcBottle.Value.ToString() : "";
        lblDurationOfFeedingBottle.Text = Document.DurationOfFeeding.HasValue ? Document.DurationOfFeeding.Value.ToString() : "";
        lblFeedingsPerDayBottle.Text = Document.FeedingsPerDay.HasValue ? Document.FeedingsPerDay.Value.ToString() : "";

        rptNipple.DataSource = Document.BottleFeedingNipple;
        rptNipple.DataBind();

        lblFeederMom.Text = this.convertBoolToYesNo(Document.FeederMom);
        lblFeederDad.Text = this.convertBoolToYesNo(Document.FeederDad);
        lblFeederSibling.Text = this.convertBoolToYesNo(Document.FeederSibling);
        lblFeederOther.Text = this.convertBoolToYesNo(Document.FeederOther);
        lblFeederOtherName.Text = Document.FeederOtherName;

        rptPositionForFeedingBottle.DataSource = Document.BottleFeedingPositionDuringfeeding;
        rptPositionForFeedingBottle.DataBind();
        
        rptInfantResponseBottle.DataSource = Document.BottleFeedingInfantResponseDuringFeeding;
        rptInfantResponseBottle.DataBind();

        rptAssociatedBehaviorsBottle.DataSource = Document.BottleFeedingAssociatedBehaviors;
        rptAssociatedBehaviorsBottle.DataBind();

        lblBottleFeedingComments.Text = Document.BottleFeedingComments;

        #endregion

        #region Cup Straw Drinking

        lblAmountOfIntakeOz.Text = Document.IntakePerFeedingOzCupStraw.HasValue ? Document.IntakePerFeedingOzCupStraw.Value.ToString() : "";
        lblAmountOfIntakeCc.Text = Document.IntakePerFeedingCcCupStraw.HasValue ? Document.IntakePerFeedingCcCupStraw.Value.ToString() : "";

        rptPresentationCupStraw.DataSource = Document.CupStrawDrinkingPresentation;
        rptPresentationCupStraw.DataBind();

        rptContentsCupStraw.DataSource = Document.CupStrawDrinkingContents;
        rptContentsCupStraw.DataBind();

        rptPositionDuringFeedingCupStraw.DataSource = Document.CupStrawDrinkingPositionDuringFeeding;
        rptPositionDuringFeedingCupStraw.DataBind();

        rptAssociatedBehaviorsCupStraw.DataSource = Document.CupStrawDrinkingAssociatedbehaviors;
        rptAssociatedBehaviorsCupStraw.DataBind();

        lblCupStrawDinkingComments.Text = Document.CupStrawComments;

        #endregion

        #region Solid Food Intake

        lblBabyFoodsStage123.Text = Document.ServingsPerDayBabyFoods.HasValue ? Document.ServingsPerDayBabyFoods.Value.ToString() : "";
        lblPureedTableFoods.Text = Document.ServingsPerDayPureedTable.HasValue ? Document.ServingsPerDayPureedTable.Value.ToString() : "";
        lblMashedTableFoods.Text = Document.ServingsPerDayMashedTable.HasValue ? Document.ServingsPerDayMashedTable.Value.ToString() : "";

        lblEasilyDissolvable.Text = Document.ServingsPerDayEasyDissolve.HasValue ? Document.ServingsPerDayEasyDissolve.Value.ToString() : "";
        lblSoftSolidMechanicalSoft.Text = Document.ServingsPerDaySoftSolids.HasValue ? Document.ServingsPerDaySoftSolids.Value.ToString() : "";
        lblHardFirmSolids.Text = Document.ServingsPerDayHardSolids.HasValue ? Document.ServingsPerDayHardSolids.Value.ToString() : "";

        lblToughSolids.Text = Document.ServingsPerDayToughSolids.HasValue ? Document.ServingsPerDayToughSolids.Value.ToString() : "";
        lblOtherServings.Text = Document.ServingsPerDayOther.HasValue ? Document.ServingsPerDayOther.Value.ToString() : "";

        lblFoodRepFruits.Text = Document.FoodRepertoireFruits;
        lblFoodRepVeg.Text = Document.FoodRepertoireVeg;
        lblFoodRepDairy.Text = Document.FoodRepertoireDairy;
        lblFoodRepGrains.Text = Document.FoodRepertoireGrains;
        lblFoodRepMeats.Text = Document.FoodRepertoireMeats;

        lblLengthOfAverageMealTime.Text = Document.LengthOfAvgMeal;

        rptFeedingMethods.DataSource = Document.SolidFoodIntakeFeedingMethods;
        rptFeedingMethods.DataBind();

        rptAdaptiveEquipment.DataSource = Document.SolidFoodIntakeAdaptiveEquipment;
        rptAdaptiveEquipment.DataBind();

        rptPositionDuringFeedingSolidFood.DataSource = Document.SolidFoodIntakePositionDuringFeeding;
        rptPositionDuringFeedingSolidFood.DataBind();

        lblFoodFavoritesFruits.Text = Document.FoodFavoritesFruits;
        lblFoodFavoritesVeg.Text = Document.FoodFavoritesVeg;
        lblFoodFavoritesDairy.Text = Document.FoodFavoritesDairy;
        lblFoodFavoritesGrains.Text = Document.FoodFavoritesGrains;
        lblFoodFavoritesMeats.Text = Document.FoodFavoritesMeats;

        rptTemperaturePreferences.DataSource = Document.SolidFoodIntakeTemperaturePreference;
        rptTemperaturePreferences.DataBind();

        lblFoodTextureAversions.Text = Document.FoodTextureAversion;
        lblMealTimeBehaviorsSolidFood.Text = Document.MealTimeBehaviors;
        lblSolidFoodComments.Text = Document.SolidFoodComments;

        #endregion
    
    }

    private void HideAnswers()
    {

        #region Enteral Nutrition

        if (!Document.TpnStartDate.HasValue) { tdTpnStartDate.Visible = false; }
        if (!Document.TpnEndDate.HasValue) { tdTpnEndDate.Visible = false; }
        if (!Document.TpnStartDate.HasValue && !Document.TpnEndDate.HasValue) { trTpn.Visible = false; }

        if (string.IsNullOrEmpty(lblBolusFeeding.Text)) { tdBolusFeeding.Visible = false; }
        if (string.IsNullOrEmpty(lblContinuousDripFeeding.Text)) { tdContinuousDripFeeding.Visible = false; }
        if (string.IsNullOrEmpty(lblBolusFeeding.Text) && string.IsNullOrEmpty(lblContinuousDripFeeding.Text)) 
        { 
            trTypeOfFeeding.Visible = false; 
        }
        
        if (string.IsNullOrEmpty(Document.Rate)) { tdRate.Visible = false; }
        if (string.IsNullOrEmpty(Document.Schedule)) { tdSchedule.Visible = false; }
        
        if (string.IsNullOrEmpty(lblNightTime.Text)) { tdNightTime.Visible = false; }
        
        if (Document.EnteralFeedingEnteralNutrition.Count == 0) { tdEnteralNutrition.Visible = false; }
        if (Document.EnteralFeedingPositionDuringFeeding.Count == 0) { tdPositionDuringFeedingEnteral.Visible = false; }
        if (Document.EnteralFeedingAssociatedBehaviors.Count == 0) { tdAssociatedBehaviorsEnteral.Visible = false; }
        if (string.IsNullOrEmpty(Document.EnteralFeedingComments)) { tdEnteralFeedingComments.Visible = false; }

        if (!Document.TpnStartDate.HasValue && !Document.TpnEndDate.HasValue && 
            !Document.BolusFeeding.HasValue && !Document.ContinuousDripFeeding.HasValue &&
            string.IsNullOrEmpty(Document.Rate) && string.IsNullOrEmpty(Document.Schedule) &&
            !Document.NightTime.HasValue && Document.EnteralFeedingEnteralNutrition.Count == 0 &&
            Document.EnteralFeedingPositionDuringFeeding.Count == 0 && Document.EnteralFeedingAssociatedBehaviors.Count == 0 &&
            string.IsNullOrEmpty(Document.EnteralFeedingComments))
        {
            divEnteralFeeding.Visible = false;
        }

        #endregion

        #region Breast Feeding

        if (string.IsNullOrEmpty(lblDidNotBreastfeed.Text)) { tdDidNotBreastFeed.Visible = false; }
        
        if (!Document.MinutesSpentRight.HasValue) { tdMinutesPerBreastRight.Visible = false; }
        if (!Document.MinutesSpentLeft.HasValue) { tdMinutesPerBreastLeft.Visible = false; }
        
        if (string.IsNullOrEmpty(lblNippleShieldRight.Text)) { tdNippleShieldRight.Visible = false; }
        if (string.IsNullOrEmpty(lblNippleShieldLeft.Text)) { tdNippleShieldLeft.Visible = false; }
        if (!Document.MinutesSpentRight.HasValue && !Document.MinutesSpentLeft.HasValue &&
            string.IsNullOrEmpty(lblNippleShieldRight.Text) && string.IsNullOrEmpty(lblNippleShieldLeft.Text)) 
        {
            tblMinutesPerBreast.Visible = false; 
        }

        if (Document.BreastFeedingPositionDuringFeeding.Count == 0) { rptPositionDuringFeedingBreast.Visible = false; }
        if (string.IsNullOrEmpty(Document.PresentationBreast)) { tdPresentation.Visible = false; }
        if (string.IsNullOrEmpty(Document.PerceptionOfProductionBreast)) { tdPerceptionOfMilkProduction.Visible = false; }
        if (string.IsNullOrEmpty(Document.PerceivedChallenges)) { tdPerceivedChallenges.Visible = false; }
        if (Document.BreastFeedingInfantResponseDuringFeeding.Count == 0) { rptInfantResponseBreast.Visible = false; }
        if (Document.BreastFeedingAssociatedBehaviors.Count == 0) { rptAssociatedBehaviorsBreast.Visible = false; }
        if (string.IsNullOrEmpty(Document.BreastFeedingComments)) { tdBreastFeedingComments.Visible = false; }

        if (string.IsNullOrEmpty(lblDidNotBreastfeed.Text) && !Document.MinutesSpentRight.HasValue && !Document.MinutesSpentLeft.HasValue &&
            string.IsNullOrEmpty(lblNippleShieldRight.Text) && string.IsNullOrEmpty(lblNippleShieldLeft.Text) && 
            string.IsNullOrEmpty(Document.PresentationBreast) && string.IsNullOrEmpty(Document.PerceptionOfProductionBreast) && 
            string.IsNullOrEmpty(Document.PerceivedChallenges) && Document.BreastFeedingInfantResponseDuringFeeding.Count == 0 && 
            Document.BreastFeedingAssociatedBehaviors.Count == 0 && string.IsNullOrEmpty(Document.BreastFeedingComments)) 
        { 
            divBreastFeeding.Visible = false; 
        }

        #endregion

        #region Bottle

        if (!Document.IntakePerFeedingOzBottle.HasValue) { tdIntakePerFeedingOzBottle.Visible = false; }
        if (!Document.IntakePerFeedingCcBottle.HasValue) { tdIntakePerFeedingCcBottle.Visible = false; }
        if (!Document.IntakePerFeedingOzBottle.HasValue && !Document.IntakePerFeedingCcBottle.HasValue) { tblIntakePerFeedingBottle.Visible = false; }
        if (!Document.DurationOfFeeding.HasValue) { tdDurationOfFeedingBottle.Visible = false; }
        if (!Document.FeedingsPerDay.HasValue) { tdFeedingsPerDayBottle.Visible = false; }
        if (Document.BottleFeedingNipple.Count == 0) { rptNipple.Visible = false; }

        if (string.IsNullOrEmpty(lblFeederMom.Text)) { tdFeederMom.Visible = false; }
        if (string.IsNullOrEmpty(lblFeederDad.Text)) { tdFeederDad.Visible = false; }
        if (string.IsNullOrEmpty(lblFeederSibling.Text)) { tdFeederSibling.Visible = false; }
        if (string.IsNullOrEmpty(lblFeederOther.Text)) { tdFeederOther.Visible = false; }
        if (string.IsNullOrEmpty(Document.FeederOtherName)) { lblFeederOtherName.Visible = false; }

        if (
                string.IsNullOrEmpty(lblFeederMom.Text) &&
                string.IsNullOrEmpty(lblFeederDad.Text) &&
                string.IsNullOrEmpty(lblFeederSibling.Text) &&
                string.IsNullOrEmpty(lblFeederOther.Text)
            )
        {
            tblFeeders.Visible = false;
        }

        if (Document.BottleFeedingPositionDuringfeeding.Count == 0) { rptPositionForFeedingBottle.Visible = false; }
        if (Document.BottleFeedingInfantResponseDuringFeeding.Count == 0) { rptInfantResponseBottle.Visible = false; }
        if (Document.BottleFeedingAssociatedBehaviors.Count == 0) { rptAssociatedBehaviorsBottle.Visible = false; }
        if (string.IsNullOrEmpty(Document.BottleFeedingComments)) { tdBottleFeedingComments.Visible = false; }

        if (!Document.IntakePerFeedingOzBottle.HasValue && !Document.IntakePerFeedingCcBottle.HasValue && 
            !Document.DurationOfFeeding.HasValue && !Document.FeedingsPerDay.HasValue && 
            Document.BottleFeedingNipple.Count == 0 && 
            string.IsNullOrEmpty(lblFeederMom.Text) &&
            string.IsNullOrEmpty(lblFeederDad.Text) &&
            string.IsNullOrEmpty(lblFeederSibling.Text) &&
            string.IsNullOrEmpty(lblFeederOther.Text) &&
            Document.BottleFeedingPositionDuringfeeding.Count == 0 && 
            Document.BottleFeedingInfantResponseDuringFeeding.Count == 0 && 
            Document.BottleFeedingAssociatedBehaviors.Count == 0 && string.IsNullOrEmpty(Document.BottleFeedingComments)) 
        { 
            divBottleFeeding.Visible = false; 
        }

        #endregion

        #region Cup Straw Drinking

        if (!Document.IntakePerFeedingOzCupStraw.HasValue) { tdAmountOfIntakeOz.Visible = false; }
        if (!Document.IntakePerFeedingCcCupStraw.HasValue) { tdAmountOfIntakeCc.Visible = false; }
        if (!Document.IntakePerFeedingOzCupStraw.HasValue && !Document.IntakePerFeedingCcCupStraw.HasValue) { tblAmountOfIntakeCupStraw.Visible = false; }
        if (Document.CupStrawDrinkingPresentation.Count == 0) { rptPresentationCupStraw.Visible = false; }
        if (Document.CupStrawDrinkingContents.Count == 0) { rptContentsCupStraw.Visible = false; }
        if (Document.CupStrawDrinkingPositionDuringFeeding.Count == 0) { rptPositionDuringFeedingCupStraw.Visible = false; }
        if (Document.CupStrawDrinkingAssociatedbehaviors.Count == 0) { rptAssociatedBehaviorsCupStraw.Visible = false; }
        if (string.IsNullOrEmpty(Document.CupStrawComments)) { tdCupStrawDrinkingComments.Visible = false; }

        if (!Document.IntakePerFeedingOzCupStraw.HasValue && !Document.IntakePerFeedingCcCupStraw.HasValue &&
            Document.CupStrawDrinkingPresentation.Count == 0 && Document.CupStrawDrinkingContents.Count == 0 && 
            Document.CupStrawDrinkingPositionDuringFeeding.Count == 0 && Document.CupStrawDrinkingAssociatedbehaviors.Count == 0 && 
            string.IsNullOrEmpty(Document.CupStrawComments)) 
        { 
            divCupStrawDrinking.Visible = false; 
        }
  
        #endregion

        #region Solid Food Intake

        if (!Document.ServingsPerDayBabyFoods.HasValue) { tdBabyFoodsStage123.Visible = false; }
        if (!Document.ServingsPerDayPureedTable.HasValue) { tdPureedTableFoods.Visible = false; }
        if (!Document.ServingsPerDayMashedTable.HasValue) { tdMashedTableFoods.Visible = false; }
        if (!Document.ServingsPerDayBabyFoods.HasValue &&
            !Document.ServingsPerDayPureedTable.HasValue &&
            !Document.ServingsPerDayMashedTable.HasValue)
        {
            { trServingsPerDayRow1.Visible = false; }
        }

        if (!Document.ServingsPerDayEasyDissolve.HasValue) { tdEasilyDissolvable.Visible = false; }
        if (!Document.ServingsPerDaySoftSolids.HasValue) { tdSoftSolidMechanicalSoft.Visible = false; }
        if (!Document.ServingsPerDayHardSolids.HasValue) { tdHardFirmSolids.Visible = false; }
        if (!Document.ServingsPerDayEasyDissolve.HasValue &&
                  !Document.ServingsPerDaySoftSolids.HasValue &&
                  !Document.ServingsPerDayHardSolids.HasValue)
        {
            { trServingsPerDayRow2.Visible = false; }
        }

        if (!Document.ServingsPerDayToughSolids.HasValue) { tdToughSolids.Visible = false; }
        if (!Document.ServingsPerDayOther.HasValue) { tdOtherServings.Visible = false; }
        if (!Document.ServingsPerDayToughSolids.HasValue &&
                        !Document.ServingsPerDayOther.HasValue )
        {
            { trServingsPerDayRow3.Visible = false; }
        }

        if (!Document.ServingsPerDayBabyFoods.HasValue &&
            !Document.ServingsPerDayPureedTable.HasValue &&
            !Document.ServingsPerDayMashedTable.HasValue &&
            !Document.ServingsPerDayEasyDissolve.HasValue &&
            !Document.ServingsPerDaySoftSolids.HasValue &&
            !Document.ServingsPerDayHardSolids.HasValue &&
            !Document.ServingsPerDayToughSolids.HasValue &&
            !Document.ServingsPerDayOther.HasValue)
        {
            { 
                divServingsPerDay.Visible = false;
                tblServingsPerDaySolidFood.Visible = false; 
            }
        }

        if (string.IsNullOrEmpty(Document.FoodRepertoireFruits)) { trFoodRepFruits.Visible = false; }
        if (string.IsNullOrEmpty(Document.FoodRepertoireVeg)) { trFoodRepVeg.Visible = false; }
        if (string.IsNullOrEmpty(Document.FoodRepertoireDairy)) { trFoodRepDairy.Visible = false; }
        if (string.IsNullOrEmpty(Document.FoodRepertoireGrains)) { trFoodRepGrains.Visible = false; }
        if (string.IsNullOrEmpty(Document.FoodRepertoireMeats)) { trFoodRepMeats.Visible = false; }

        if (string.IsNullOrEmpty(Document.FoodRepertoireFruits) && 
            string.IsNullOrEmpty(Document.FoodRepertoireVeg) && 
            string.IsNullOrEmpty(Document.FoodRepertoireDairy) &&
            string.IsNullOrEmpty(Document.FoodRepertoireGrains) &&
            string.IsNullOrEmpty(Document.FoodRepertoireMeats)) 
        {
            divFoodRep.Visible = false;
            tblFoodRep.Visible = false; 
        }

        if (string.IsNullOrEmpty(Document.LengthOfAvgMeal)) { tdLengthOfAverageMealTime.Visible = false; }

        if (Document.SolidFoodIntakeFeedingMethods.Count == 0) { rptFeedingMethods.Visible = false; }
        if (Document.SolidFoodIntakeAdaptiveEquipment.Count == 0) { rptAdaptiveEquipment.Visible = false; }
        if (Document.SolidFoodIntakePositionDuringFeeding.Count == 0) { rptPositionDuringFeedingSolidFood.Visible = false; }
        if (Document.SolidFoodIntakeTemperaturePreference.Count == 0) { rptTemperaturePreferences.Visible = false; }

        if (string.IsNullOrEmpty(Document.FoodFavoritesFruits)) { trFoodFavoritesFruits.Visible = false; }
        if (string.IsNullOrEmpty(Document.FoodFavoritesVeg)) { trFoodFavoritesVeg.Visible = false; }
        if (string.IsNullOrEmpty(Document.FoodFavoritesDairy)) { trFoodFavoritesDairy.Visible = false; }
        if (string.IsNullOrEmpty(Document.FoodFavoritesGrains)) { trFoodFavoritesGrains.Visible = false; }
        if (string.IsNullOrEmpty(Document.FoodFavoritesMeats)) { trFoodFavoritesMeats.Visible = false; }
        if (string.IsNullOrEmpty(Document.FoodFavoritesFruits) && string.IsNullOrEmpty(Document.FoodFavoritesVeg) && 
            string.IsNullOrEmpty(Document.FoodFavoritesDairy) && string.IsNullOrEmpty(Document.FoodFavoritesGrains) && 
            string.IsNullOrEmpty(Document.FoodFavoritesMeats)) 
        { 
            trFoodFavorites.Visible = false;
            trFoodFavoritesFruits.Visible = false;
            trFoodFavoritesVeg.Visible = false;
            trFoodFavoritesDairy.Visible = false;
            trFoodFavoritesGrains.Visible = false;
            trFoodFavoritesMeats.Visible = false;
        }

        if (string.IsNullOrEmpty(Document.FoodTextureAversion)) { tdFoodTextureAversions.Visible = false; }
        if (string.IsNullOrEmpty(Document.MealTimeBehaviors)) { tdMealTimeBehaviorsSolidFood.Visible = false; }
        if (string.IsNullOrEmpty(Document.SolidFoodComments)) { tdSolidFoodComments.Visible = false; }
 
        if (!Document.ServingsPerDayBabyFoods.HasValue &&
            !Document.ServingsPerDayPureedTable.HasValue &&
            !Document.ServingsPerDayMashedTable.HasValue &&
            !Document.ServingsPerDayEasyDissolve.HasValue &&
            !Document.ServingsPerDaySoftSolids.HasValue &&
            !Document.ServingsPerDayHardSolids.HasValue &&
            !Document.ServingsPerDayToughSolids.HasValue &&
            !Document.ServingsPerDayOther.HasValue &&
			string.IsNullOrEmpty(Document.FoodRepertoireFruits) && 
            string.IsNullOrEmpty(Document.FoodRepertoireVeg) && 
            string.IsNullOrEmpty(Document.FoodRepertoireDairy) &&
            string.IsNullOrEmpty(Document.FoodRepertoireGrains) &&
            string.IsNullOrEmpty(Document.FoodRepertoireMeats) &&
			string.IsNullOrEmpty(Document.LengthOfAvgMeal) && 
            Document.SolidFoodIntakeFeedingMethods.Count == 0 && 
            Document.SolidFoodIntakeAdaptiveEquipment.Count == 0 && 
            Document.SolidFoodIntakePositionDuringFeeding.Count == 0 && 
            string.IsNullOrEmpty(Document.FoodFavoritesFruits) &&
            string.IsNullOrEmpty(Document.FoodFavoritesVeg) &&
            string.IsNullOrEmpty(Document.FoodFavoritesDairy) &&
            string.IsNullOrEmpty(Document.FoodFavoritesGrains) &&
            string.IsNullOrEmpty(Document.FoodFavoritesMeats) &&
            Document.SolidFoodIntakeTemperaturePreference.Count == 0 && 
            string.IsNullOrEmpty(Document.FoodTextureAversion) && 
            string.IsNullOrEmpty(Document.MealTimeBehaviors) && 
            string.IsNullOrEmpty(Document.SolidFoodComments)) 
        { 
            divSolidFoodIntake.Visible = false; 
        }
   
        #endregion

    }

    #region On Item Data Bound

    protected void rptEnteralNutrition_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblEnteralNutrition");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptPositionDuringFeedingEnteral_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblPositionDuringFeedingEnteral");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptAssociatedBehaviorsBreast_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblAssociatedBehaviorsBreast");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptAssociatedBehaviorsEnteral_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblAssociatedBehaviorsEnteral");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptPositionDuringFeedingBreast_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblPositionDuringFeedingBreast");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptInfantResponseBreast_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblInfantResponseBreast");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptNipple_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblNipple");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptPositionForFeedingBottle_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblPositionForFeedingBottle");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptInfantResponseBottle_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblInfantsResponseBottle");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptAssociatedBehaviorsBottle_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblAssociatedBehaviorsBottle");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptPresentationCupStraw_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblPresentationCupStraw");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptContentsCupStraw_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblContentsCupStraw");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptPositionDuringFeedingCupStraw_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblPositionDuringFeedingCupStraw");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptAssociatedBehaviorsCupStraw_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblAssociatedBehaviorsCupStraw");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptFeedingMethods_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblFeedingMethods");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptAdaptiveEquipment_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblAdaptiveEquipment");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptPositionDuringFeedingSolidFood_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblPositionDuringFeedingSolidFood");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptTemperaturePreferences_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lbl = (Label)e.Item.FindControl("lblTemperaturePreferences");
            lbl.Text = item.OptionText.Sanitize();
        }
    }

    #endregion

    #endregion
}