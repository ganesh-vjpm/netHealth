using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_LysholmKneeScoreDocumentViewer : DocumentViewer<LysholmKneeScoreDocument>
{
    string radio_checked = "~/images/radio_checked.gif";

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
        lblOverallScore.Text = Document.ManualScore.ToString();
        lblTotalScore.Text = Document.Score.ToString();

        
        if (Document.Limp == 5 ) lblLimp.Text = FormatAnswer(Document.Limp, "None");
        else if (Document.Limp == 3 ) lblLimp.Text = FormatAnswer(Document.Limp,"Slight or periodic");
        else if (Document.Limp == 0) lblLimp.Text = FormatAnswer(Document.Limp, "Severe and constant");

        if (Document.Support == 5) lblSupport.Text = FormatAnswer(Document.Support, "None");
        else if (Document.Support == 2) lblSupport.Text = FormatAnswer(Document.Support, "Cane or crutch needed");
        else if (Document.Support == 0) lblSupport.Text = FormatAnswer(Document.Support, "Weight bearing impossible");

        if (Document.Locking == 15) lblLocking.Text = FormatAnswer(Document.Locking, "None");
        else if (Document.Locking == 10) lblLocking.Text = FormatAnswer(Document.Locking, "Catching sensation, but no locking");
        else if (Document.Locking == 6) lblLocking.Text = FormatAnswer(Document.Locking, "Locking occasionally");
        else if (Document.Locking == 2) lblLocking.Text = FormatAnswer(Document.Locking, "Locking frequently");
        else if (Document.Locking == 0) lblLocking.Text = FormatAnswer(Document.Locking, "Locked joint at examination");

        if (Document.Instability == 25) lblInstability.Text = FormatAnswer(Document.Instability, "Never gives way");
        else if (Document.Instability == 20) lblInstability.Text = FormatAnswer(Document.Instability, "Rarely during athletic activity/physical exertion");
        else if (Document.Instability == 15) lblInstability.Text = FormatAnswer(Document.Instability, "Frequently during athletic activities/physical exertion");
        else if (Document.Instability == 10) lblInstability.Text = FormatAnswer(Document.Instability, "Occasionally during daily activities");
        else if (Document.Instability == 5) lblInstability.Text = FormatAnswer(Document.Instability, "Often during daily activities");
        else if (Document.Instability == 0) lblInstability.Text = FormatAnswer(Document.Instability, "Every step");

        if (Document.Pain == 25) lblPain.Text = FormatAnswer(Document.Pain, "None");
        else if (Document.Pain == 20) lblPain.Text = FormatAnswer(Document.Pain, "Intermittent and light during strenuous activity");
        else if (Document.Pain == 15) lblPain.Text = FormatAnswer(Document.Pain, "Marked during strenuous activity");
        else if (Document.Pain == 10) lblPain.Text = FormatAnswer(Document.Pain, "Marked during or after walking more than 2 km (1.2 miles)");
        else if (Document.Pain == 5) lblPain.Text = FormatAnswer(Document.Pain, "Marked during or after walking less than 2 km (1.2 miles)");
        else if (Document.Pain == 0) lblPain.Text = FormatAnswer(Document.Pain, "Constant");

        if (Document.Swelling == 10) lblSwelling.Text = FormatAnswer(Document.Swelling, "None");
        else if (Document.Swelling == 6) lblSwelling.Text = FormatAnswer(Document.Swelling, "After strenuous activity");
        else if (Document.Swelling == 2) lblSwelling.Text = FormatAnswer(Document.Swelling, "After ordinary activity");
        else if (Document.Swelling == 0) lblSwelling.Text = FormatAnswer(Document.Swelling, "Constant");

        if (Document.Stairs == 10) lblStairs.Text = FormatAnswer(Document.Stairs, "No problem");
        else if (Document.Stairs == 6) lblStairs.Text = FormatAnswer(Document.Stairs, "Slight problem");
        else if (Document.Stairs == 2) lblStairs.Text = FormatAnswer(Document.Stairs, "One step at a time");
        else if (Document.Stairs == 0) lblStairs.Text = FormatAnswer(Document.Stairs, "Impossible");

        if (Document.Squatting == 5) lblSquatting.Text = FormatAnswer(Document.Squatting, "No problem");
        else if (Document.Squatting == 4) lblSquatting.Text = FormatAnswer(Document.Squatting, "Slight problem");
        else if (Document.Squatting == 2) lblSquatting.Text = FormatAnswer(Document.Squatting, "Not beyond 90 degrees of flexion of the knee (halfway)");
        else if (Document.Squatting == 0) lblSquatting.Text = FormatAnswer(Document.Squatting, "Impossible");
        

        lblComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.Comments).Sanitize();
    }

    private void HideAnswers()
    {
        divWorksheet.Visible = Document.Score.HasValue;
        tblComments.Visible = Document.Comments.HasValue();
    }

    private string FormatAnswer(int? value, string text)
    {
        return string.Format("({0}) {1}", value, text);
    }

    #endregion
}