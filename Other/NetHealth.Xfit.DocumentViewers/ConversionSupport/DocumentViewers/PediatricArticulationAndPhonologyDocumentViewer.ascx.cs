using System;
using System.Linq;
using System.Text;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using System.Web.UI.HtmlControls;
using NetHealth.EHR.Domain.Models.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using System.Collections.Generic;
using System.Linq.Expressions;

public partial class DocumentViewers_PediatricArticulationAndPhonologyDocumentViewer : DocumentViewer<PediatricArticulationAndPhonologyDocument>
{
    #region overrides

    private Dictionary<string, bool> developmentallyAppropriatePatternsKeys = new Dictionary<string, bool> 
    {
        {"Initial", false},
        {"Medial", false},
        {"Final", false},
        {"Consonant Cluster", false}
    };

    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }


    #endregion

    #region Private Methods

    private void BindLabels()
    {
        #region Articulation Formal Assessment

        lblFormalAssessmentText.Text = Document.formalAssessmentOther.HasValue() ? Document.formalAssessmentOther : Document.formalAssessmentText;

        lblRawScore.Text = Document.rawScore.Sanitize();
        lblStandardScore.Text = Document.standardScore.Sanitize();
        lblSSConfidenceLevel.Text = Document.ssConfidenceLevel.Sanitize();
        lblPercentile.Text = Document.Percentile.Sanitize();

        #endregion

        #region Error Analysis

        rptDevelopmentallyAppropriateErrorPatterns.DataSource = Document.DevelopmentallyAppropriatePatterns;
        rptDevelopmentallyAppropriateErrorPatterns.DataBind();

        lblDevelopmentallyAppropriateComments.Text = Document.DevelopmentallyAppropriateComments.Sanitize();

        SetDictionaryToDefaults();

        rptDialecticallyAppropriatePatterns.DataSource = Document.DialecticallyAppropriatePatterns;
        rptDialecticallyAppropriatePatterns.DataBind();

        lblDialecticallyAppropriateComments.Text = Document.DialecticallyAppropriateComments.Sanitize();

        SetDictionaryToDefaults();

        rptDevelopmentallyInappropriatePatterns.DataSource = Document.DevelopmentallyInappropriatePatterns;
        rptDevelopmentallyInappropriatePatterns.DataBind();

        lblDevelopmentallyInappropriateComments.Text = Document.DevelopmentallyInappropriateComments.Sanitize();
        SetDictionaryToDefaults();

        lblPhoneticInventoryInitial.Text = Document.PhoneticInventoryInitialPhoneme.Sanitize();
        lblPhoneticInventoryMedial.Text = Document.PhoneticInventoryMedialPhoneme.Sanitize();
        lblPhoneticInventoryFinal.Text = Document.PhoneticInventoryFinalPhoneme.Sanitize();
        lblPhoneticInventoryComments.Text = Document.PhoneticInventoryComments.Sanitize();

        rptPhonologicalProcessesPresent.DataSource = Document.PhonologicalProcessesPresent;
        rptPhonologicalProcessesPresent.DataBind();

        lblDeletionOfInitialConsonants.Text = Formatting.NullableBoolToYesNo(Document.DeletionOfInitialConsonants);
        lblGlottalReplacement.Text = Formatting.NullableBoolToYesNo(Document.GlottalReplacement);
        lblBackingToVelars.Text = Formatting.NullableBoolToYesNo(Document.BackingToVelars);
        lblPhonologicalProcessesComments.Text = Document.PhonologicalProcessesComments.Sanitize();

        #endregion

        rptImpactCompensationsReducedSpeechIntelligibility.DataSource = Document.ImpactCompensationsReducedSpeechIntelligibility;
        rptImpactCompensationsReducedSpeechIntelligibility.DataBind();        

        lblImpactCompensationsReducedSpeechIntelligibilityComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.ImpactCompensationsReducedSpeechIntelligibilityComments).Sanitize();
    }

    protected void rptImpactCompensationsReducedSpeechIntelligibility_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblImpactCompensationsReducedSpeechIntelligibilityText")).Text = item.OptionText;
        }
    }

    protected void rptDevelopmentallyAppropriateErrorPatterns_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (DevelopmentallyAppropriateErrorPattern)e.Item.DataItem;
            if (checkForFirstRowInGroup(item.WordPosition.Sanitize()))
            {
                ((Label)e.Item.FindControl("lblWordPosition")).Text = item.WordPosition.Sanitize();
            }            
            ((Label)e.Item.FindControl("lblProductionError")).Text = item.ProductionError.Sanitize();
            ((Label)e.Item.FindControl("lblTargetWord")).Text = item.TargetWord.Sanitize();
            ((Label)e.Item.FindControl("lblExpectedAgeOfAcquisition")).Text = FormatYearsAndMonths(item.ExpectedAgeYears, item.ExpectedAgeMonths);
        }
    }


    protected void rptDialecticallyAppropriatePatterns_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (DialecticallyAppropriateArticulationPattern)e.Item.DataItem;
            if (checkForFirstRowInGroup(item.WordPosition.Sanitize()))
            {
                ((Label)e.Item.FindControl("lblWordPosition")).Text = item.WordPosition.Sanitize();
            }
            ((Label)e.Item.FindControl("lblProductionPattern")).Text = item.ProductionPattern.HasValue() ? (item.ProductionPattern == "Other" ? item.ProductionPatternOther : item.ProductionPattern) : "";
            ((Label)e.Item.FindControl("lblTargetWord")).Text = item.TargetWord;
        }
    }

    protected void rptDevelopmentallyInappropriatePatterns_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (DevelopmentallyInappropriateErrorPattern)e.Item.DataItem;
            if (checkForFirstRowInGroup(item.WordPosition.Sanitize()))
            {
                ((Label)e.Item.FindControl("lblWordPosition")).Text = item.WordPosition.Sanitize();
            }
            ((Label)e.Item.FindControl("lblProductionError")).Text = item.ProductionError;
            ((Label)e.Item.FindControl("lblTargetWord")).Text = item.TargetWord;
            ((Label)e.Item.FindControl("lblExpectedAgeOfAcquisition")).Text = FormatYearsAndMonths(item.ExpectedAgeYears, item.ExpectedAgeMonths);
            ((Label)e.Item.FindControl("lblStimulability")).Text = Formatting.NullableBoolToYesNo(item.Stimulability);
        }
    }

    protected void rptPhonologicalProcessesPresent_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (PhonologicalProcessesPresent)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblPhonologicalProcessesNormalSpeechDevelopment")).Text = item.TypicalPhonologiccalProcessesCharacteristic.Sanitize();
            ((Label)e.Item.FindControl("lblPhonologicalProcessesPersistsBeyondExpectedAge")).Text = Formatting.NullableBoolToYesNo(item.PhonologicalProcessPersists);
        }
    }

    private void HideAnswers()
    {
        #region Articulation Formal Assessment

        divArticulationFormalAssessment.Visible = lblFormalAssessmentText.Text.HasValue()
                                                  || lblRawScore.Text.HasValue()
                                                  || lblStandardScore.Text.HasValue()
                                                  || lblSSConfidenceLevel.Text.HasValue()
                                                  || lblPercentile.Text.HasValue();

        divFormalAssessment.Visible = lblFormalAssessmentText.Text.HasValue();

        divScoreSummary.Visible = lblRawScore.Text.HasValue()
                                  || lblStandardScore.Text.HasValue()
                                  || lblSSConfidenceLevel.Text.HasValue()
                                  || lblPercentile.Text.HasValue();


        trRawScore.Visible = lblRawScore.Text.HasValue();
        trStandardScore.Visible = lblStandardScore.Text.HasValue();
        trSSConfidenceLevel.Visible = lblSSConfidenceLevel.Text.HasValue();
        trPercentile.Visible = lblPercentile.Text.HasValue();

        #endregion

        #region Error Analysis

        divDevelopmentallyAppropriateErrorPatterns.Visible = Document.DevelopmentallyAppropriatePatterns.Count > 0;
        divDevelopmentallyAppropriateComments.Visible = lblDevelopmentallyAppropriateComments.Text.HasValue();

        divDialecticallyAppropriatePatterns.Visible = Document.DialecticallyAppropriatePatterns.Count > 0;
        divDialecticallyAppropriateComments.Visible = lblDialecticallyAppropriateComments.Text.HasValue();

        divDevelopmentallyInappropriatePatterns.Visible = Document.DevelopmentallyInappropriatePatterns.Count > 0;
        divDevelopmentallyInappropriateComments.Visible = lblDevelopmentallyInappropriateComments.Text.HasValue();


        divPhoneticInventory.Visible =  lblPhoneticInventoryInitial.Text.HasValue()
                                        || lblPhoneticInventoryMedial.Text.HasValue()
                                        || lblPhoneticInventoryFinal.Text.HasValue();
        divPhoneticInventoryComments.Visible = lblPhoneticInventoryComments.Text.HasValue();

        divPhonologicalProcesses.Visible = Document.PhonologicalProcessesPresent.Count > 0;

        divAtypicalPhonologicalProcesses.Visible = lblDeletionOfInitialConsonants.Text.HasValue()
                                        || lblGlottalReplacement.Text.HasValue()
                                        || lblBackingToVelars.Text.HasValue();

        divPhonologicalProcessesComments.Visible = lblPhonologicalProcessesComments.Text.HasValue();


        divErrorAnalysis.Visible = divDevelopmentallyAppropriateErrorPatterns.Visible
                                   || divDevelopmentallyAppropriateComments.Visible
                                   || divDialecticallyAppropriatePatterns.Visible
                                   || divDialecticallyAppropriateComments.Visible
                                   || divPhoneticInventory.Visible
                                   || divPhoneticInventoryComments.Visible
                                   || divPhonologicalProcesses.Visible
                                   || divAtypicalPhonologicalProcesses.Visible
                                   || divPhonologicalProcessesComments.Visible
                                   || divDevelopmentallyInappropriatePatterns.Visible
                                   || divDevelopmentallyInappropriateComments.Visible;

        #endregion

        divImpactCompensationsReducedSpeechIntelligibility.Visible = Document.ImpactCompensationsReducedSpeechIntelligibility.Count > 0;
        divImpactCompensationsReducedSpeechIntelligibilityComment.Visible = lblImpactCompensationsReducedSpeechIntelligibilityComment.Text.HasValue();

        divImpactCompensationsReducedSpeechIntelligibilityMain.Visible = divImpactCompensationsReducedSpeechIntelligibility.Visible
                                                                          || divImpactCompensationsReducedSpeechIntelligibilityComment.Visible;
    }


    private string FormatYearsAndMonths(int? years, int? months)
    {
        var formattedText = String.Empty;

        if (years.HasValue)
        {
            formattedText = years.ToString().Sanitize() + " Yrs";
        }
        if (months.HasValue)
        {
            if (formattedText.HasValue())
            {
                formattedText = formattedText + " " + months.ToString().Sanitize() + " Months";
            }
            else
            {
                formattedText = months.ToString().Sanitize() + " Months";
            }
        }

        return formattedText;
    }

    private bool checkForFirstRowInGroup(string wordPosition)
    {
        if (developmentallyAppropriatePatternsKeys.ContainsKey(wordPosition) && !developmentallyAppropriatePatternsKeys[wordPosition])        
        {
            developmentallyAppropriatePatternsKeys[wordPosition] = true;
            return true;
        }
        return false;
    }

    private void SetDictionaryToDefaults()
    {
        developmentallyAppropriatePatternsKeys = new Dictionary<string, bool> 
        {
            {"Initial", false},
            {"Medial", false},
            {"Final", false},
            {"Consonant Cluster", false}
        };
    }

    #endregion
}