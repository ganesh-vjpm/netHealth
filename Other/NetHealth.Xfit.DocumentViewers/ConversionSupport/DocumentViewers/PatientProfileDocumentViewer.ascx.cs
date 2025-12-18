using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_PatientProfileDocumentViewer : DocumentViewer<PatientProfileDocument>
{
    #region overrides

    public override void RenderViewer()
    {
        BindLabels();
        HideLabels();
    }
    #endregion

    #region Private Methods

    private void BindLabels()
    {
        rptRfR.DataSource = Document.ReasonForReferral;
        rptRfR.DataBind();

        rptILD.DataSource = Document.IdentifiedLearningDisabilities;
        rptILD.DataBind();

        rptTS.DataSource = Document.TutoringServices;
        rptTS.DataBind();

        rptCVS.DataSource = Document.CurrentVocationalSetting;
        rptCVS.DataBind();

        rptCC.DataSource = Document.CulturalConsideration;
        rptCC.DataBind();

        rptCF.DataSource = Document.ConcomitantFactor;
        rptCF.DataBind();

        lblPrefSpokenLang.Text = Document.PreferredSpokenLanguageText.Sanitize();
        lblPrefWrittenLang.Text = Document.PreferredWrittenLanguageText.Sanitize();
        lblPrefHealthCareLang.Text = Document.PreferredHealthCareLanguageText.Sanitize();

        if (Document.PreferredSpokenLanguageOther.Sanitize().HasValue() && lblPrefSpokenLang.Text.Equals("Other"))
        {
            lblSpokenLanguageOther.Text = Document.PreferredSpokenLanguageOther.Sanitize();
            tdPrefSpokenLang.Visible = false;
        }
        else
        {
            tdSpokenLanguageOther.Visible = false;
        }
        if (Document.PreferredWrittenLanguageOther.Sanitize().HasValue() && lblPrefWrittenLang.Text.Equals("Other"))
        {
            lblWrittenLanguageOther.Text = Document.PreferredWrittenLanguageOther.Sanitize();
            tdPrefWrittenLang.Visible = false;
        }
        else
        {
            tdWrittenLanguageOther.Visible = false;
        }
        if (Document.PreferredHealthCareLanguageOther.Sanitize().HasValue() && lblPrefHealthCareLang.Text.Equals("Other"))
        {
            lblHealthCareLanguageOther.Text = Document.PreferredHealthCareLanguageOther.Sanitize();
            tdPrefHealthCareLang.Visible = false;
        }
        else
        {
            tdHealthCareLanguageOther.Visible = false;
        }

        lblHLOE.Text = Document.HighestLevelOfEducationText.Sanitize();
        if (Document.HighestLevelOfEducationOther.Sanitize().HasValue() && lblHLOE.Text.Equals("Other"))
        {
            lblHLOEOther.Text = Document.HighestLevelOfEducationOther.Sanitize();
            tdHLOE.Visible = false;
        }
        else
        {
            tdHLOEOther.Visible = false;
        }

        lblCSS.Text = Document.CurrentSchoolSettingText.Sanitize();
        if (Document.CurrentSchoolSettingOther.Sanitize().HasValue() && lblCSS.Text.Equals("Other"))
        {
            lblCSSOther.Text = Document.CurrentSchoolSettingOther.Sanitize();
            tdCSS.Visible = false;
        }
        else
        {
            tdCSSOther.Visible = false;
        }


        lblSelfCare.Text = Document.SelfCareText.Sanitize();
        lblFunctionalMobility.Text = Document.FunctionalMobilityText.Sanitize();

        lblHandDominance.Text = Document.HandDominanceText.Sanitize();
        lblBarriersComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.BarriersToLearning).Sanitize();
        lblLifeStyleComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.LifestyleContext).Sanitize();
        lblHELives.Text = Document.LivesWithText.ToLower();
        lblHEHomeis.Text = Document.HomeLevelText.ToLower();
        lblHEEntrance.Text = Document.EntrancetoHomeText;
        lblHEHandrailEntrance.Text = Document.HandrailsAtEntranceText;
        lblInsideHome.Text = Document.InsideHomeText;
        lblHandRailsInsideHome.Text = Document.HandrailsInsideHomeText;
        lblBedroom.Text = Document.BedroomAccessibilityText;
        lblBathroom.Text = Document.BathroomAccessibilityText;
        lblKitchen.Text = Document.KitchenAccessibilityText;
        lblBathSafety.Text = GetBathSafetyText();
        lblHEComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.HomeEnvironmentComments).Sanitize();
        lblPrecautions.Text = Formatting.ReplaceLineBreaksForHTML(Document.Precautions).Sanitize();
        if(Document.AlcoholUseComments.HasValue())
            lblAlcoholuse.Text = " - " + Document.AlcoholUseComments.Sanitize();
        if(Document.MarijuanaUseComments.HasValue())
            lblMarijuanaUse.Text = " - " + Document.MarijuanaUseComments.Sanitize();
        if(Document.EducationalLimitationComments.HasValue())
            lblEducationalLimit.Text = " - " + Document.EducationalLimitationComments.Sanitize();
        if(Document.NutritionIssueComments.HasValue())
            lblNutrition.Text = " - " + Document.NutritionIssueComments.Sanitize();
        if(Document.HighRiskAthleticComments.HasValue())
            lblAthletic.Text = " - " + Document.HighRiskAthleticComments.Sanitize();
        if(Document.PsychologicalChallengeComments.HasValue())
            lblPsychoChallenge.Text = " - " + Document.PsychologicalChallengeComments.Sanitize();
        if(Document.HomeEnvironmentFactorComments.HasValue())
            lblHEFactorComments.Text = " - " + Document.HomeEnvironmentFactorComments.Sanitize();
        if(Document.SedentaryJobComments.HasValue())
            lblSitsMostofDaycomments.Text = " - " + Document.SedentaryJobComments.Sanitize();
        if(Document.IllicitDrugComments.HasValue())
            lblDrugUsecomments.Text = " - " + Document.IllicitDrugComments.Sanitize();
        if(Document.TobaccoComments.HasValue())
            lblTobaccoComments.Text = " - " + Document.TobaccoComments.Sanitize();
        lblOtherComments.Text = Document.OtherRiskFactorComments.Sanitize();
        if(Document.AdvancedDirectives.HasValue)
        {
            lblAdvancedDirectives.Text = Document.AdvancedDirectives.Value ? "Yes" : "No";
        }
        lblAdvancedDirectivesComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.AdvancedDirectivesComments).Sanitize();
    }

    private void HideLabels()
    {
        divRfR.Visible = (Document.ReasonForReferral.Count > 0);
        divILD.Visible = (Document.IdentifiedLearningDisabilities.Count > 0);
        divTS.Visible = (Document.TutoringServices.Count > 0);
        divCVS.Visible = (Document.CurrentVocationalSetting.Count > 0);
        divCC.Visible = (Document.CulturalConsideration.Count > 0);
        divCF.Visible = (Document.ConcomitantFactor.Count > 0);

        trPrefSpokenLang.Visible = Document.PreferredSpokenLanguageText.HasValue();
        trPrefWrittenLang.Visible = Document.PreferredWrittenLanguageText.HasValue();
        trPrefHealthCareLang.Visible = Document.PreferredHealthCareLanguageText.HasValue();
        if (!trPrefSpokenLang.Visible && !trPrefWrittenLang.Visible && !trPrefHealthCareLang.Visible)
            trPreferredLanguageHeader.Visible = false;


        trHLOE.Visible = Document.HighestLevelOfEducationText.HasValue();
        trCSS.Visible = Document.CurrentSchoolSettingText.HasValue();

        trSelfCare.Visible = Document.SelfCareText.HasValue();
        trFunctionalMobility.Visible = Document.FunctionalMobilityText.HasValue();
        if (!trSelfCare.Visible && !trFunctionalMobility.Visible)
            trPriorFunctionalStatus.Visible = false;

        trHandDominance.Visible = Document.HandDominance.HasValue;
        trBarriers.Visible = Document.BarriersToLearning.HasValue();
        trBarriersText.Visible = Document.BarriersToLearning.HasValue();
        trLifeStyle.Visible = Document.LifestyleContext.HasValue();
        trLifestyleText.Visible = Document.LifestyleContext.HasValue();
        trLives.Visible = Document.LivesWith.HasValue;
        trHEHomeis.Visible = Document.HomeLevel.HasValue;
        trHEEntrance.Visible = Document.EntrancetoHome.HasValue;
        trHEHandrailEntrance.Visible = Document.HandrailsAtEntrance.HasValue;
        trInsideHome.Visible = Document.InsideHome.HasValue;
        trHandRailsInsideHome.Visible = Document.HandrailsInsideHome.HasValue;
        trBedroom.Visible = Document.BedroomAccessibility.HasValue;
        trBathroom.Visible = Document.BathroomAccessibility.HasValue;
        trKitchen.Visible = Document.KitchenAccessibility.HasValue;
        trBathSafety.Visible = Document.BathSafety.HasValue || Document.BathSafetyMultiple.HasValue();
        trHEComments.Visible = Document.HomeEnvironmentComments.HasValue();
        trHECommentshdr.Visible = trHEComments.Visible;
        
        tblHE.Visible = trLives.Visible || trHEHomeis.Visible || trHEEntrance.Visible || trHEHandrailEntrance.Visible || trInsideHome.Visible || trHandRailsInsideHome.Visible || trBedroom.Visible
            || trBathroom.Visible || trKitchen.Visible || trBathSafety.Visible || trHECommentshdr.Visible;

        trPrecautions.Visible = Document.Precautions.HasValue();
        tblPrecautions.Visible = trPrecautions.Visible;

        trNoneReported.Visible = Document.RiskNoneReported.HasValue && Document.RiskNoneReported.Value;
        tdAlcohol.Visible = Document.AlcoholUse.HasValue && Document.AlcoholUse.Value;
        tdMarijuana.Visible = Document.MarijuanaUse.HasValue && Document.MarijuanaUse.Value;
        tdEduLimit.Visible = Document.EducationalLimitation.HasValue && Document.EducationalLimitation.Value;
        tdNutrition.Visible = Document.NutritionIssue.HasValue && Document.NutritionIssue.Value;
        tdHighRisk.Visible = Document.HighRiskAthletic.HasValue && Document.HighRiskAthletic.Value;
        tdPsycho.Visible = Document.PsychologicalChallenge.HasValue && Document.PsychologicalChallenge.Value;
        tdHEFactor.Visible = Document.HomeEnvironment.HasValue && Document.HomeEnvironment.Value;
        tdsedentary.Visible = Document.SedentaryJob.HasValue && Document.SedentaryJob.Value;
        tdIllicitDrug.Visible = Document.IllicitDrugUse.HasValue && Document.IllicitDrugUse.Value;
        tdTobacco.Visible = Document.TobaccoUse.HasValue && Document.TobaccoUse.Value;
        tdOther.Visible = Document.OtherRiskFactor.HasValue && Document.OtherRiskFactor.Value;
        trAdvancedD.Visible = Document.AdvancedDirectives.HasValue;
        trAdvancedDComments.Visible = Document.AdvancedDirectivesComments.HasValue();
        tblRiskFactos.Visible = trNoneReported.Visible || tdAlcohol.Visible || tdMarijuana.Visible || tdEduLimit.Visible || tdNutrition.Visible || tdHighRisk.Visible || tdPsycho.Visible || tdHEFactor.Visible
            || tdsedentary.Visible || tdIllicitDrug.Visible || tdTobacco.Visible || tdOther.Visible;
    }

    protected void rptRfR_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (MultiSelectOption)e.Item.DataItem;
            var lblRfR = (Label)e.Item.FindControl("lblRfR");
            lblRfR.Text = item.Text.Sanitize();
        }
    }

    protected void rptILD_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (MultiSelectOption)e.Item.DataItem;
            var lblILD = (Label)e.Item.FindControl("lblILD");
            lblILD.Text = item.Text.Sanitize();
        }
    }

    protected void rptTS_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (MultiSelectOption)e.Item.DataItem;
            var lblTS = (Label)e.Item.FindControl("lblTS");
            lblTS.Text = item.Text.Sanitize();
        }
    }

    protected void rptCVS_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (MultiSelectOption)e.Item.DataItem;
            var lblCVS = (Label)e.Item.FindControl("lblCVS");
            lblCVS.Text = item.Text.Sanitize();
        }
    }

    protected void rptCC_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (MultiSelectOption)e.Item.DataItem;
            var lblCC = (Label)e.Item.FindControl("lblCC");
            lblCC.Text = item.Text.Sanitize();
        }
    }

    protected void rptCF_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (MultiSelectOption)e.Item.DataItem;
            var lblCF = (Label)e.Item.FindControl("lblCF");
            lblCF.Text = item.Text.Sanitize();
                        
            if (item.Text == "Hemiplegia/Hemiparesis")
            {
                var lblLeft = (Label)e.Item.FindControl("lblLeft");
                lblLeft.Text = item.IsLeft ? "Yes" : "No";
                var lblRight = (Label)e.Item.FindControl("lblRight");
                lblRight.Text = item.IsRight ? "Yes" : "No";


                var lblHdrLeft = (Label)rptCF.Controls[0].Controls[0].FindControl("lblHdrLeft");
                lblHdrLeft.Text = "Left";

                var lblHdrright = (Label)rptCF.Controls[0].Controls[0].FindControl("lblHdrright");
                lblHdrright.Text = "Right";

            }
            
            if (item.Text == "Other Cognitive Impairment")
            {
                var lblComments = (Label)e.Item.FindControl("lblComments");
                lblComments.Text = item.Comments.Sanitize();

                var lblHdrComments = (Label)rptCF.Controls[0].Controls[0].FindControl("lblHdrComments");
                lblHdrComments.Text = "Comments";
                                
            }

            
            
        }
    }

    protected string GetBathSafetyText()
    {
        if (Document.Version >= DocumentVersion.Two)
        {
            return Document.BathSafetyMultipleText;
        }
        else
        {
            return Document.BathSafetyText == "Other" ?
                Document.BathSafetyOther : Document.BathSafetyText;
        }
    }

    #endregion
}