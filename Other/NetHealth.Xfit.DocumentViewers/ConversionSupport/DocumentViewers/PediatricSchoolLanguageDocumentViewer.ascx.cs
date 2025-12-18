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


public partial class DocumentViewers_PediatricSchoolLanguageDocumentViewer : DocumentViewer<PediatricSchoolLanguageDocument>
{

    #region overrides

    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        if (Document.PreSchool || Document.SchoolAge)
        {
            lblReporter.Text = Formatting.ReplaceLineBreaksForHTML(Document.Reporter).Sanitize();
            Document.PrimaryMeansOfCommunication = Document.PrimaryMeansOfCommunicationNone ? GetNoneOptionList() : Document.PrimaryMeansOfCommunication;
            rptPrimaryMeansOfCommunication.DataSource = Document.PrimaryMeansOfCommunication;
            rptPrimaryMeansOfCommunication.DataBind();
            lblPrimaryMeansOfCommunicationComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.PrimaryMeansOfCommunicationComment).Sanitize();

            Document.AugmentativeCommunication = Document.AugmentativeCommunicationNone ? GetNoneOptionList() : Document.AugmentativeCommunication;
            rptAugmentativeCommunication.DataSource = Document.PrimaryMeansOfCommunicationNone ? GetNoneOptionList() : Document.AugmentativeCommunication;
            rptAugmentativeCommunication.DataBind();
            lblAugmentativeCommunicationComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.AugmentativeCommunicationComment).Sanitize();

            Document.PlayStageObservedReported = Document.PlayStageObservedReportedNone ? GetNoneOptionList() : Document.PlayStageObservedReported;
            rptPlayStageObservedReported.DataSource = Document.PlayStageObservedReported;
            rptPlayStageObservedReported.DataBind();
            lblPlayStageObservedReportedComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.PlayStageObservedReportedComment).Sanitize();

            Document.EarlySoundMeetsDevelopmentalExpectations = Document.EarlySoundObservedMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.EarlySoundMeetsDevelopmentalExpectations;
            rptEarlySoundMeetsDevelopmentalExpectations.DataSource = Document.EarlySoundMeetsDevelopmentalExpectations;
            rptEarlySoundMeetsDevelopmentalExpectations.DataBind();

            Document.EarlySoundDoesNotMeetDevelopmentalExpectations = Document.EarlySoundObservedDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.EarlySoundDoesNotMeetDevelopmentalExpectations;
            rptEarlySoundDoesNotMeetDevelopmentalExpectations.DataSource = Document.EarlySoundDoesNotMeetDevelopmentalExpectations;
            rptEarlySoundDoesNotMeetDevelopmentalExpectations.DataBind();

            lblEarlySoundObservedComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.EarlySoundObservedComment).Sanitize();

            Document.VocabularyMeetsDevelopmentalExpectations = Document.VocabularyObservedMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.VocabularyMeetsDevelopmentalExpectations;
            rptVocabularyMeetsDevelopmentalExpectations.DataSource = Document.VocabularyMeetsDevelopmentalExpectations;
            rptVocabularyMeetsDevelopmentalExpectations.DataBind();

            Document.VocabularyDoesNotMeetDevelopmentalExpectations = Document.VocabularyObservedDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.VocabularyDoesNotMeetDevelopmentalExpectations;
            rptVocabularyDoesNotMeetDevelopmentalExpectations.DataSource = Document.VocabularyDoesNotMeetDevelopmentalExpectations;
            rptVocabularyDoesNotMeetDevelopmentalExpectations.DataBind();

            lblVocabularyObservedComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.VocabularyObservedComment).Sanitize();

            Document.EarlyGrammarMeetsDevelopmentalExpectations = Document.EarlyGrammarObservedMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.EarlyGrammarMeetsDevelopmentalExpectations;
            rptEarlyGrammarMeetsDevelopmentalExpectations.DataSource = Document.EarlyGrammarMeetsDevelopmentalExpectations;
            rptEarlyGrammarMeetsDevelopmentalExpectations.DataBind();

            Document.EarlyGrammarDoesNotMeetDevelopmentalExpectations = Document.EarlyGrammarObservedDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.EarlyGrammarDoesNotMeetDevelopmentalExpectations;
            rptEarlyGrammarDoesNotMeetDevelopmentalExpectations.DataSource = Document.EarlyGrammarDoesNotMeetDevelopmentalExpectations;
            rptEarlyGrammarDoesNotMeetDevelopmentalExpectations.DataBind();

            if (Document.Mlu.HasValue)
            {
                LabelMLU.Text = Document.Mlu.ToString();
            }
            if (Document.MeetsDevelopmentalExpectations != null)
            {
                lblMeetsDevelopmentalExpectations.Text = Formatting.NullableBoolToYesNo(Document.MeetsDevelopmentalExpectations);
            }

            lblEarlyGrammarObservedComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.EarlyGrammarObservedComment).Sanitize();

            Document.GrammarSyntaxMeetsDevelopmentalExpectations = Document.GrammarSyntaxMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.GrammarSyntaxMeetsDevelopmentalExpectations;
            rptGrammarSyntaxMeetsDevelopmentalExpectations.DataSource = Document.GrammarSyntaxMeetsDevelopmentalExpectations;
            rptGrammarSyntaxMeetsDevelopmentalExpectations.DataBind();

            Document.GrammarSyntaxDoesNotMeetDevelopmentalExpectations = Document.GrammarSyntaxDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.GrammarSyntaxDoesNotMeetDevelopmentalExpectations;
            rptGrammarSyntaxDoesNotMeetDevelopmentalExpectations.DataSource = Document.GrammarSyntaxDoesNotMeetDevelopmentalExpectations;
            rptGrammarSyntaxDoesNotMeetDevelopmentalExpectations.DataBind();

            lblGrammarSyntaxObservedComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.GrammarSyntaxComment).Sanitize();

            Document.PragmaticsProductionMeetsDevelopmentalExpectations = Document.PragmaticsProductionObservedMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.PragmaticsProductionMeetsDevelopmentalExpectations;
            rptPragmaticsProductionMeetsDevelopmentalExpectations.DataSource = Document.PragmaticsProductionMeetsDevelopmentalExpectations;
            rptPragmaticsProductionMeetsDevelopmentalExpectations.DataBind();

            Document.PragmaticsProductionDoesNotMeetDevelopmentalExpectations = Document.PragmaticsProductionObservedDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.PragmaticsProductionDoesNotMeetDevelopmentalExpectations;
            rptPragmaticsProductionDoesNotMeetDevelopmentalExpectations.DataSource = Document.PragmaticsProductionDoesNotMeetDevelopmentalExpectations;
            rptPragmaticsProductionDoesNotMeetDevelopmentalExpectations.DataBind();

            lblPragmaticsProductionObservedComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.PragmaticsProductionObservedComment).Sanitize();

            lblSubjectiveReporter.Text = Formatting.ReplaceLineBreaksForHTML(Document.SubjectiveReporter).Sanitize();

            Document.ReceptiveVocabularyMeetsDevelopmentalExpectations = Document.ReceptiveVocabularyMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.ReceptiveVocabularyMeetsDevelopmentalExpectations;
            rptReceptiveVocabularyMeetsDevelopmentalExpectations.DataSource = Document.ReceptiveVocabularyMeetsDevelopmentalExpectations;
            rptReceptiveVocabularyMeetsDevelopmentalExpectations.DataBind();

            Document.ReceptiveVocabularyDoesNotMeetDevelopmentalExpectations = Document.ReceptiveVocabularyDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.ReceptiveVocabularyDoesNotMeetDevelopmentalExpectations;
            rptReceptiveVocabularyDoesNotMeetDevelopmentalExpectations.DataSource = Document.ReceptiveVocabularyDoesNotMeetDevelopmentalExpectations;
            rptReceptiveVocabularyDoesNotMeetDevelopmentalExpectations.DataBind();

            lblReceptiveVocabularyComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.ReceptiveVocabularyComment).Sanitize();

            Document.AuditoryComprehensionMeetsDevelopmentalExpectations = Document.AuditoryComprehensionMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.AuditoryComprehensionMeetsDevelopmentalExpectations;
            rptAuditoryComprehensionMeetsDevelopmentalExpectations.DataSource = Document.AuditoryComprehensionMeetsDevelopmentalExpectations;
            rptAuditoryComprehensionMeetsDevelopmentalExpectations.DataBind();

            Document.AuditoryComprehensionDoesNotMeetDevelopmentalExpectations = Document.AuditoryComprehensionDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.AuditoryComprehensionDoesNotMeetDevelopmentalExpectations;
            rptAuditoryComprehensionDoesNotMeetDevelopmentalExpectations.DataSource = Document.AuditoryComprehensionDoesNotMeetDevelopmentalExpectations;
            rptAuditoryComprehensionDoesNotMeetDevelopmentalExpectations.DataBind();

            lblAuditoryComprehensionComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.AuditoryComprehensionComment).Sanitize();

            Document.PragmaticsComprehensionMeetsDevelopmentalExpectations = Document.PragmaticsComprehensionMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.PragmaticsComprehensionMeetsDevelopmentalExpectations;
            rptPragmaticsComprehensionMeetsDevelopmentalExpectations.DataSource = Document.PragmaticsComprehensionMeetsDevelopmentalExpectations;
            rptPragmaticsComprehensionMeetsDevelopmentalExpectations.DataBind();

            Document.PragmaticsComprehensionDoesNotMeetDevelopmentalExpectations = Document.PragmaticsComprehensionDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.PragmaticsComprehensionDoesNotMeetDevelopmentalExpectations;
            rptPragmaticsComprehensionDoesNotMeetDevelopmentalExpectations.DataSource = Document.PragmaticsComprehensionDoesNotMeetDevelopmentalExpectations;
            rptPragmaticsComprehensionDoesNotMeetDevelopmentalExpectations.DataBind();

            lblPragmaticsComprehensionComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.PragmaticsComprehensionComment).Sanitize();

            Document.PhonologicalAwarenessMeetsDevelopmentalExpectations = Document.PhonologicalAwarenessMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.PhonologicalAwarenessMeetsDevelopmentalExpectations;
            rptPhonologicalAwarenessMeetsDevelopmentalExpectations.DataSource = Document.PhonologicalAwarenessMeetsDevelopmentalExpectations;
            rptPhonologicalAwarenessMeetsDevelopmentalExpectations.DataBind();

            Document.PhonologicalAwarenessDoesNotMeetDevelopmentalExpectations = Document.PhonologicalAwarenessDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.PhonologicalAwarenessDoesNotMeetDevelopmentalExpectations;
            rptPhonologicalAwarenessDoesNotMeetDevelopmentalExpectations.DataSource = Document.PhonologicalAwarenessDoesNotMeetDevelopmentalExpectations;
            rptPhonologicalAwarenessDoesNotMeetDevelopmentalExpectations.DataBind();

            lblPhonologicalAwarenessComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.PhonologicalAwarenessComment).Sanitize();

            Document.PreLiteracySkillsMeetsDevelopmentalExpectations = Document.PreLiteracySkillsMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.PreLiteracySkillsMeetsDevelopmentalExpectations;
            rptPreLiteracySkillsMeetsDevelopmentalExpectations.DataSource = Document.PreLiteracySkillsMeetsDevelopmentalExpectations;
            rptPreLiteracySkillsMeetsDevelopmentalExpectations.DataBind();

            Document.PreLiteracySkillsDoesNotMeetDevelopmentalExpectations = Document.PreLiteracySkillsDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.PreLiteracySkillsDoesNotMeetDevelopmentalExpectations;
            rptPreLiteracySkillsDoesNotMeetDevelopmentalExpectations.DataSource = Document.PreLiteracySkillsDoesNotMeetDevelopmentalExpectations;
            rptPreLiteracySkillsDoesNotMeetDevelopmentalExpectations.DataBind();

            lblPreLiteracySkillsComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.PreLiteracySkillsComment).Sanitize();


            Document.VerbalExpressionObservedMeetsDevelopmentalExpectations = Document.VerbalExpressionObservedMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.VerbalExpressionObservedMeetsDevelopmentalExpectations;
            rptVerbalExpressionObservedMeetsDevelopmentalExpectations.DataSource = Document.VerbalExpressionObservedMeetsDevelopmentalExpectations;
            rptVerbalExpressionObservedMeetsDevelopmentalExpectations.DataBind();

            Document.VerbalExpressionObservedDoesNotMeetDevelopmentalExpectations = Document.VerbalExpressionObservedDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.VerbalExpressionObservedDoesNotMeetDevelopmentalExpectations;
            rptVerbalExpressionObservedDoesNotMeetDevelopmentalExpectations.DataSource = Document.VerbalExpressionObservedDoesNotMeetDevelopmentalExpectations;
            rptVerbalExpressionObservedDoesNotMeetDevelopmentalExpectations.DataBind();

            lblVerbalExpressionObservedComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.VerbalExpressionObservedComment).Sanitize();


            #region School Age

            Document.WrittenMechanicsMeetsDevelopmentalExpectations = Document.WrittenMechanicsMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.WrittenMechanicsMeetsDevelopmentalExpectations;
            rptWrittenMechanicsMeetsDevelopmentalExpectations.DataSource = Document.WrittenMechanicsMeetsDevelopmentalExpectations;
            rptWrittenMechanicsMeetsDevelopmentalExpectations.DataBind();

            Document.WrittenMechanicsDoesNotMeetDevelopmentalExpectations = Document.WrittenMechanicsDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.WrittenMechanicsDoesNotMeetDevelopmentalExpectations;
            rptWrittenMechanicsDoesNotMeetDevelopmentalExpectations.DataSource = Document.WrittenMechanicsDoesNotMeetDevelopmentalExpectations;
            rptWrittenMechanicsDoesNotMeetDevelopmentalExpectations.DataBind();

            lblWrittenMechanicsComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.WrittenMechanicsComment).Sanitize();

            Document.WrittenExpressionMeetsDevelopmentalExpectations = Document.WrittenExpressionMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.WrittenExpressionMeetsDevelopmentalExpectations;
            rptWrittenExpressionMeetsDevelopmentalExpectations.DataSource = Document.WrittenExpressionMeetsDevelopmentalExpectations;
            rptWrittenExpressionMeetsDevelopmentalExpectations.DataBind();

            Document.WrittenExpressionDoesNotMeetDevelopmentalExpectations = Document.WrittenExpressionDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.WrittenExpressionDoesNotMeetDevelopmentalExpectations;
            rptWrittenExpressionDoesNotMeetDevelopmentalExpectations.DataSource = Document.WrittenExpressionDoesNotMeetDevelopmentalExpectations;
            rptWrittenExpressionDoesNotMeetDevelopmentalExpectations.DataBind();

            lblWrittenExpressionComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.WrittenExpressionComment).Sanitize();

            Document.ReadingComprehensionMeetsDevelopmentalExpectations = Document.ReadingComprehensionMeetsDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.ReadingComprehensionMeetsDevelopmentalExpectations;
            rptReadingComprehensionMeetsDevelopmentalExpectations.DataSource = Document.ReadingComprehensionMeetsDevelopmentalExpectations;
            rptReadingComprehensionMeetsDevelopmentalExpectations.DataBind();

            Document.ReadingComprehensionDoesNotMeetDevelopmentalExpectations = Document.ReadingComprehensionDoesNotMeetDevelopmentalExpectationsNone ? GetNoneOptionList() : Document.ReadingComprehensionDoesNotMeetDevelopmentalExpectations;
            rptReadingComprehensionDoesNotMeetDevelopmentalExpectations.DataSource = Document.ReadingComprehensionDoesNotMeetDevelopmentalExpectations;
            rptReadingComprehensionDoesNotMeetDevelopmentalExpectations.DataBind();

            lblReadingComprehensionComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.ReadingComprehensionComment).Sanitize();

            #endregion

            standardizedTestsViewer.BindLabels(Document.ExpressiveTests);

            receptiveStandardizedTestsViewer.BindLabels(Document.ReceptiveTests);
        }        
    }

    protected void rptPrimaryMeansOfCommunication_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblPrimaryMeansOfCommunicationText")).Text = item.OptionText;
        }
    }

    protected void rptAugmentativeCommunication_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblAugmentativeCommunicationText")).Text = item.OptionText;
        }
    }

    protected void rptPlayStageObservedReported_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblPlayStageObservedReportedText")).Text = item.OptionText;
        }
    }


    protected void rptEarlySoundMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblEarlySoundMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptEarlySoundDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblEarlySoundDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }


    #region School Age
    protected void rptWrittenMechanicsMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblWrittenMechanicsMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptWrittenMechanicsDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblWrittenMechanicsDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptWrittenExpressionMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblWrittenExpressionMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptWrittenExpressionDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblWrittenExpressionDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }


    protected void rptVerbalExpressionMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblVerbalExpressionMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptVerbalExpressionDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblVerbalExpressionDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptReadingComprehensionMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblReadingComprehensionMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptReadingComprehensionDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblReadingComprehensionDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }
    #endregion

    protected void rptVocabularyMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblVocabularyMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptVocabularyDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblVocabularyDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptEarlyGrammarMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblEarlyGrammarMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptEarlyGrammarDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblEarlyGrammarDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptGrammarSyntaxMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblGrammarSyntaxMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptGrammarSyntaxDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblGrammarSyntaxDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }


    protected void rptPragmaticsProductionMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblPragmaticsProductionMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptPragmaticsProductionDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblPragmaticsProductionDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptReceptiveVocabularyMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblReceptiveVocabularyMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptReceptiveVocabularyDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblReceptiveVocabularyDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptAuditoryComprehensionMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblAuditoryComprehensionMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptAuditoryComprehensionDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblAuditoryComprehensionDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptPragmaticsComprehensionMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblPragmaticsComprehensionMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptPragmaticsComprehensionDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblPragmaticsComprehensionDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptPhonologicalAwarenessMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblPhonologicalAwarenessMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptPhonologicalAwarenessDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblPhonologicalAwarenessDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptPreLiteracySkillsMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblPreLiteracySkillsMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptPreLiteracySkillsDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblPreLiteracySkillsDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptVerbalExpressionObservedMeetsDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblVerbalExpressionObservedMeetsDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    protected void rptVerbalExpressionObservedDoesNotMeetDevelopmentalExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (OptionListBase)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblVerbalExpressionObservedDoesNotMeetDevelopmentalExpectationsText")).Text = item.OptionText;
        }
    }

    private void HideAnswers()
    {
        divPediatricSchoolLanguage.Visible = (Document.PreSchool || Document.SchoolAge);

        divReporter.Visible = lblReporter.Text.HasValue();

        divPrimaryMeansOfCommunication.Visible = Document.PrimaryMeansOfCommunication.Count > 0;

        divPrimaryMeansOfCommunicationComment.Visible = lblPrimaryMeansOfCommunicationComment.Text.HasValue();

        divAugmentativeCommunication.Visible = Document.AugmentativeCommunication.Count > 0;

        divAugmentativeCommunicationComment.Visible = lblAugmentativeCommunicationComment.Text.HasValue();

        divPlayStageObservedReported.Visible = Document.PlayStageObservedReported.Count > 0;

        divPlayStageObservedReportedComment.Visible = lblPlayStageObservedReportedComment.Text.HasValue();

        divExpressiveReportObservations.Visible = divReporter.Visible
                                               || divPrimaryMeansOfCommunication.Visible                                                
                                               || divPrimaryMeansOfCommunicationComment.Visible
                                               || divAugmentativeCommunication.Visible
                                               || divAugmentativeCommunicationComment.Visible
                                               || divPlayStageObservedReported.Visible
                                               || divPlayStageObservedReportedComment.Visible;


        divEarlySoundMeetAndNotMeet.Visible = (Document.EarlySoundMeetsDevelopmentalExpectations.Count > 0 || Document.EarlySoundDoesNotMeetDevelopmentalExpectations.Count > 0);

        divEarlySoundObservedComment.Visible = lblEarlySoundObservedComment.Text.HasValue();

        divVocabularyDevelopmentalExpectationsMeetAndNotMeet.Visible = (Document.VocabularyMeetsDevelopmentalExpectations.Count > 0 || Document.VocabularyDoesNotMeetDevelopmentalExpectations.Count > 0);

        divVocabularyObservedComment.Visible = lblVocabularyObservedComment.Text.HasValue();

        divEarlyGrammarDevelopmentalExpectationsMeetAndNotMeet.Visible = (Document.EarlyGrammarMeetsDevelopmentalExpectations.Count > 0 || Document.EarlyGrammarDoesNotMeetDevelopmentalExpectations.Count > 0);

        divMLU.Visible = LabelMLU.Text.HasValue();

        divMeetsDevelopmentalExpectations.Visible = lblMeetsDevelopmentalExpectations.Text.HasValue();

        divEarlyGrammarObservedComment.Visible = lblEarlyGrammarObservedComment.Text.HasValue();


        divGrammarSyntaxDevelopmentalExpectationsMeetAndNotMeet.Visible = (Document.GrammarSyntaxMeetsDevelopmentalExpectations.Count > 0 || Document.GrammarSyntaxDoesNotMeetDevelopmentalExpectations.Count > 0);

        divGrammarSyntaxObservedComment.Visible = lblGrammarSyntaxObservedComment.Text.HasValue();

        divPragmaticsProductionDevelopmentalExpectationsMeetAndNotMeet.Visible = (Document.PragmaticsProductionMeetsDevelopmentalExpectations.Count > 0 || Document.PragmaticsProductionDoesNotMeetDevelopmentalExpectations.Count > 0);

        divPragmaticsProductionObservedComment.Visible = lblPragmaticsProductionObservedComment.Text.HasValue();

        divWrittenExpressionComment.Visible = lblWrittenExpressionComment.Text.HasValue();
        divWrittenExpressionDevelopmentalExpectationsMeetAndNotMeet.Visible = rptWrittenExpressionMeetsDevelopmentalExpectations.Items.Count > 0 || rptWrittenExpressionDoesNotMeetDevelopmentalExpectations.Items.Count > 0;

        divWrittenMechanicsDevelopmentalExpectationsMeetAndNotMeet.Visible = rptWrittenMechanicsMeetsDevelopmentalExpectations.Items.Count > 0 || rptWrittenMechanicsDoesNotMeetDevelopmentalExpectations.Items.Count > 0;
        divWrittenMechanicsComment.Visible = lblWrittenMechanicsComment.Text.HasValue();

        divExpressiveObjective.Visible = divEarlySoundMeetAndNotMeet.Visible
                                       || divEarlySoundObservedComment.Visible
                                       || divVocabularyDevelopmentalExpectationsMeetAndNotMeet.Visible
                                       || divVocabularyObservedComment.Visible
                                       || divEarlyGrammarDevelopmentalExpectationsMeetAndNotMeet.Visible
                                       || divMLU.Visible
                                       || divMeetsDevelopmentalExpectations.Visible
                                       || divEarlyGrammarObservedComment.Visible
                                       || divGrammarSyntaxDevelopmentalExpectationsMeetAndNotMeet.Visible
                                       || divGrammarSyntaxObservedComment.Visible
                                       || divPragmaticsProductionDevelopmentalExpectationsMeetAndNotMeet.Visible
                                       || divPragmaticsProductionObservedComment.Visible
                                       || divWrittenExpressionDevelopmentalExpectationsMeetAndNotMeet.Visible
                                       || divWrittenExpressionComment.Visible
                                       || divWrittenMechanicsDevelopmentalExpectationsMeetAndNotMeet.Visible
                                       || divWrittenMechanicsComment.Visible
                                       || divVerbalExpressionObservedDevelopmentalExpectationsMeetAndNotMeet.Visible
                                       || divVerbalExpressionObservedComment.Visible;

        divSubjectiveReporter.Visible = lblSubjectiveReporter.Text.HasValue();

        divReceptiveVocabularyDevelopmentalExpectationsMeetAndNotMeet.Visible = (Document.ReceptiveVocabularyMeetsDevelopmentalExpectations.Count > 0 || Document.ReceptiveVocabularyDoesNotMeetDevelopmentalExpectations.Count > 0);

        divReceptiveVocabularyComment.Visible = lblReceptiveVocabularyComment.Text.HasValue();

        divAuditoryComprehensionDevelopmentalExpectationsMeetAndNotMeet.Visible = (Document.AuditoryComprehensionMeetsDevelopmentalExpectations.Count > 0 || Document.AuditoryComprehensionDoesNotMeetDevelopmentalExpectations.Count > 0);

        divAuditoryComprehensionComment.Visible = lblAuditoryComprehensionComment.Text.HasValue();

        divPragmaticsComprehensionDevelopmentalExpectationsMeetAndNotMeet.Visible = (Document.PragmaticsComprehensionMeetsDevelopmentalExpectations.Count > 0 || Document.PragmaticsComprehensionDoesNotMeetDevelopmentalExpectations.Count > 0);

        divPragmaticsComprehensionComment.Visible = lblPragmaticsComprehensionComment.Text.HasValue();

        divPhonologicalAwarenessDevelopmentalExpectationsMeetAndNotMeet.Visible = (Document.PhonologicalAwarenessMeetsDevelopmentalExpectations.Count > 0 || Document.PhonologicalAwarenessDoesNotMeetDevelopmentalExpectations.Count > 0);

        divPhonologicalAwarenessComment.Visible = lblPhonologicalAwarenessComment.Text.HasValue();

        divPreLiteracySkillsDevelopmentalExpectationsMeetAndNotMeet.Visible = (Document.PreLiteracySkillsMeetsDevelopmentalExpectations.Count > 0 || Document.PreLiteracySkillsDoesNotMeetDevelopmentalExpectations.Count > 0);

        divPreLiteracySkillsComment.Visible = lblPreLiteracySkillsComment.Text.HasValue();

        divReadingComprehensionMeetAndNotMeet.Visible = rptReadingComprehensionDoesNotMeetDevelopmentalExpectations.Items.Count > 0 || rptReadingComprehensionMeetsDevelopmentalExpectations.Items.Count > 0;

        divReadingComprehensionComment.Visible = lblReadingComprehensionComment.Text.HasValue();

        divReceptiveReportObservations.Visible = divSubjectiveReporter.Visible
                               || divReceptiveVocabularyDevelopmentalExpectationsMeetAndNotMeet.Visible
                               || divReceptiveVocabularyComment.Visible
                               || divAuditoryComprehensionDevelopmentalExpectationsMeetAndNotMeet.Visible
                               || divAuditoryComprehensionComment.Visible
                               || divPragmaticsComprehensionDevelopmentalExpectationsMeetAndNotMeet.Visible
                               || divPragmaticsComprehensionComment.Visible
                               || divPhonologicalAwarenessDevelopmentalExpectationsMeetAndNotMeet.Visible
                               || divPhonologicalAwarenessComment.Visible
                               || divPreLiteracySkillsDevelopmentalExpectationsMeetAndNotMeet.Visible
                               || divPreLiteracySkillsComment.Visible
                               || divReadingComprehensionMeetAndNotMeet.Visible
                               || divReadingComprehensionComment.Visible
                               || divSchoolLanguageVocabularyObjective.Visible;

        divVerbalExpressionObservedDevelopmentalExpectationsMeetAndNotMeet.Visible = (Document.VerbalExpressionObservedMeetsDevelopmentalExpectations.Count > 0 || Document.VerbalExpressionObservedDoesNotMeetDevelopmentalExpectations.Count > 0);

        divVerbalExpressionObservedComment.Visible = lblVerbalExpressionObservedComment.Text.HasValue();

    }



    private List<OptionListBase> GetNoneOptionList()
    {
        var optionList = new List<OptionListBase>();

        optionList.Add(new OptionListBase { OptionText = "None" });

        return optionList;
    }
    #endregion
}