using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_FearAvoidanceDocumentViewer : DocumentViewer<FearAvoidanceDocument>
{
    string checkbox_checked = "~/images/checkbox_checked.gif";
    string checkbox_unchecked = "~/images/checkbox_unchecked.gif";

    string radio_checked = "~/images/radio_checked.gif";
    string radio_unchecked = "~/images/radio_unchecked.gif";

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
        if (Document.PhysicalActivityManualScore.HasValue)
            lblPAManualScore.Text = Document.PhysicalActivityManualScore.ToString();
        if (Document.WorkManualScore.HasValue)
            lblWorkManualScore.Text = Document.WorkManualScore.ToString();

        lblScore1.Text = FormatAnswer(Document.PhysicalActivityQuestion1);
        lblScore2.Text = FormatAnswer(Document.PhysicalActivityQuestion2);
        lblScore3.Text = FormatAnswer(Document.PhysicalActivityQuestion3);
        lblScore4.Text = FormatAnswer(Document.PhysicalActivityQuestion4);
        lblScore5.Text = FormatAnswer(Document.PhysicalActivityQuestion5);

        lblScore6.Text = FormatAnswer(Document.WorkFearQuestion6);
        lblScore7.Text = FormatAnswer(Document.WorkFearQuestion7);
        lblScore8.Text = FormatAnswer(Document.WorkFearQuestion8);
        lblScore9.Text = FormatAnswer(Document.WorkFearQuestion9);
        lblScore10.Text = FormatAnswer(Document.WorkFearQuestion10);
        lblScore11.Text = FormatAnswer(Document.WorkFearQuestion11);
        lblScore12.Text = FormatAnswer(Document.WorkFearQuestion12);
        lblScore13.Text = FormatAnswer(Document.WorkFearQuestion13);
        lblScore14.Text = FormatAnswer(Document.WorkFearQuestion14);
        lblScore15.Text = FormatAnswer(Document.WorkFearQuestion15);
        lblScore16.Text = FormatAnswer(Document.WorkFearQuestion16);
 
        if (Document.PhysicalActivityTotalScore.HasValue)
            lblPATotalScore.Text = Document.PhysicalActivityTotalScore.ToString();

        if (Document.WorkTotalScore.HasValue)
            lblWorkTotal.Text = Document.WorkTotalScore.ToString();
        
        lblComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.FearAvoidanceComments).Sanitize();
    }

    private void HideAnswers()
    {
        divPhysicalActivityWorksheet.Visible = Document.PhysicalActivityTotalScore.HasValue;
        divWorkWorksheet.Visible = Document.WorkTotalScore.HasValue;
        tblComments.Visible = Document.FearAvoidanceComments.HasValue();
    }

    private string FormatAnswer(int? value)
    {
        switch (value)
        {
            case 0: return "(0) Completely Disagree";
            case 1: return "(1) Strongly Disagree";
            case 2: return "(2) Mildly Disagree";
            case 3: return "(3) Unsure";
            case 4: return "(4) Mildly Agree";
            case 5: return "(5) Strongly Agree";
            case 6: return "(6) Completely Agree";
        }
        return "";

    }

    #endregion
}