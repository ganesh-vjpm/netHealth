using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_QuickDashOutcomeMeasureDocumentViewer : DocumentViewer<QuickDashOutcomeMeasureDocument>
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
        lblManualQuickDashScore.Text = Formatting.NullableFloatToString(Document.ManualQuickDASHScore);
        lblQuickDashScore.Text = Formatting.NullableFloatToString(Document.QuickDASHScore);
        lblManualWorkModuleScore.Text = Formatting.NullableFloatToString(Document.ManualWorkModuleScore);
        lblWorkModuleScore.Text = Formatting.NullableFloatToString(Document.WorkModuleScore);
        lblManualSportArtModuleScore.Text = Formatting.NullableFloatToString(Document.ManualSportArtModuleScore);
        lblSportArtModuleScore.Text = Formatting.NullableFloatToString(Document.SportArtModuleScore);
        lblWorkActivity.Text = Document.WorkActivity.Sanitize();
        lblSportInstrumentPerformed.Text = Document.SportInstrumentPerformed.Sanitize();
        lblComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.Comments).Sanitize();

        if (Document.OpenJar.HasValue)
        {
            lblOpenJar1.Text = FormatAnswer(Document.OpenJar.Value);
        }
        if (Document.HeavyHouseholdChores.HasValue)
        {
            lblHeavyHouseholdChores1.Text = FormatAnswer(Document.HeavyHouseholdChores.Value);
        }
        if (Document.CarryBagBriefcase.HasValue)
        {
            lblCarryBagBriefcase1.Text = FormatAnswer(Document.CarryBagBriefcase.Value);
        }
        if (Document.WashBack.HasValue)
        {
            lblWashBack1.Text = FormatAnswer(Document.WashBack.Value);
        }
        if (Document.UseKnife.HasValue)
        {
            lblUseKnife1.Text = FormatAnswer(Document.UseKnife.Value);
        }
        if (Document.RecreationalActivities.HasValue)
        {
            lblRecreationalActivities1.Text = FormatAnswer(Document.RecreationalActivities.Value);
        }
        if (Document.SocialActivities.HasValue)
        {
            if (Document.SocialActivities == 1)
                lblSocialActivities1.Text = "(1) Not At All";
            else if (Document.SocialActivities == 2)
                lblSocialActivities1.Text = "(2) Slightly";
            else if (Document.SocialActivities == 3)
                lblSocialActivities1.Text = "(3) Moderately";
            else if (Document.SocialActivities == 4)
                lblSocialActivities1.Text = "(4) Quite a Bit";
            else if (Document.SocialActivities == 5)
                lblSocialActivities1.Text = "(5) Extremely";
        }
        if (Document.RegularDailyActivities.HasValue)
        {
            if (Document.RegularDailyActivities == 1)
                lblRegularDailyActivities1.Text = "(1) Not Limited At All";
            else if (Document.RegularDailyActivities == 2)
                lblRegularDailyActivities1.Text = "(2) Slightly Limited";
            else if (Document.RegularDailyActivities == 3)
                lblRegularDailyActivities1.Text = "(3) Moderately Limited";
            else if (Document.RegularDailyActivities == 4)
                lblRegularDailyActivities1.Text = "(4) Very Limited";
            else if (Document.RegularDailyActivities == 5)
                lblRegularDailyActivities1.Text = "(5) Unable";
        }
        if (Document.ArmShoulderHandPain.HasValue)
        {
            if (Document.ArmShoulderHandPain == 1)
                lblArmShoulderHandPain1.Text = "(1) None";
            else if (Document.ArmShoulderHandPain == 2)
                lblArmShoulderHandPain1.Text = "(2) Mild";
            else if (Document.ArmShoulderHandPain == 3)
                lblArmShoulderHandPain1.Text = "(3) Moderate";
            else if (Document.ArmShoulderHandPain == 4)
                lblArmShoulderHandPain1.Text = "(4) Severe";
            else if (Document.ArmShoulderHandPain == 5)
                lblArmShoulderHandPain1.Text = "(5) Extreme";
        }
        if (Document.Tingling.HasValue)
        {
            if (Document.Tingling == 1)
                lblTingling1.Text = "(1) None";
            else if (Document.Tingling == 2)
                lblTingling1.Text = "(2) Mild";
            else if (Document.Tingling == 3)
                lblTingling1.Text = "(3) Moderate";
            else if (Document.Tingling == 4)
                lblTingling1.Text = "(4) Severe";
            else if (Document.Tingling == 5)
                lblTingling1.Text = "(5) Extreme";
        }
        if (Document.DifficultySleeping.HasValue)
        {
            lblDifficultySleeping1.Text = FormatAnswer(Document.DifficultySleeping.Value);
        }
        if (Document.WorkModuleUsualTechnique.HasValue)
        {
            lblWorkModuleUsualTechnique1.Text = FormatAnswer(Document.WorkModuleUsualTechnique.Value);
        }
        if (Document.WorkModuleArmShoulderHandPain.HasValue)
        {
            lblWorkModuleArmShoulderHandPain1.Text = FormatAnswer(Document.WorkModuleArmShoulderHandPain.Value);
        }
        if (Document.WorkModuleWorkWell.HasValue)
        {
            lblWorkModuleWorkWell1.Text = FormatAnswer(Document.WorkModuleWorkWell.Value);
        }
        if (Document.WorkModuleUsualTimeDoingWork.HasValue)
        {
            lblWorkModuleUsualTimeDoingWork1.Text = FormatAnswer(Document.WorkModuleUsualTimeDoingWork.Value);
        }
        if (Document.SportArtUsualTechnique.HasValue)
        {
            lblSportArtUsualTechnique1.Text = FormatAnswer(Document.SportArtUsualTechnique.Value);
        }
        if (Document.SportArtArmShoulderHandPain.HasValue)
        {
            lblSportArtArmShoulderHandPain1.Text = FormatAnswer(Document.SportArtArmShoulderHandPain.Value);
        }
        if (Document.SportArtPlayingWell.HasValue)
        {
            lblSportArtPlayingWell1.Text = FormatAnswer(Document.SportArtPlayingWell.Value);
        }
        if (Document.SportArtUsualTimePracticing.HasValue)
        {
            lblSportArtUsualTimePracticing1.Text = FormatAnswer(Document.SportArtUsualTimePracticing.Value);
        }
        
    }

    private void HideAnswers()
    {
        divQuickDashWorksheet.Visible = Document.QuickDASHScore.HasValue;
        divWorkModuleWorksheet.Visible = Document.WorkModuleScore.HasValue;
        divSportsWorksheet.Visible = Document.SportArtModuleScore.HasValue;
        tblComments.Visible = Document.Comments.HasValue();
        tdNoWorkActivity.Visible = Document.WorkModuleSkipped;
        tdSportInstrumentNotPerformed.Visible = Document.SportArtModuleSkipped;
    }

    private string FormatAnswer(int value)
    {
        if (value == 1)
            return "(1) No Difficulty";
        if (value == 2)
            return "(2) Mild Difficulty";
        if (value == 3)
            return "(3) Moderate Difficulty";
        if (value == 4)
            return "(4) Severe Difficulty";
        if (value == 5)
            return "(5) Unable";

        return string.Empty;
    }
    
    #endregion
}