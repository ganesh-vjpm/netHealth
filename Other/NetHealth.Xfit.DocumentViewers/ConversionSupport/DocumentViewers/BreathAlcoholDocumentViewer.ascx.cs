using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;

public partial class DocumentViewers_BreathAlcoholDocumentViewer : DocumentViewer<BreathAlcoholDocument>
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

    private void BindLabels()
    {
        string confirmText = "No";

        if (Document.IsConfirmationTest.HasValue)
        {
            if (Document.IsConfirmationTest.Value)
            {
                confirmText = "Yes";
            }
        }

        lblConfirmationTest.Text = confirmText;
        lblDotCategory.Text = Document.DotCategory;
        lblExaminer.Text = Document.Examiner;
        lblNextDue.Text = Document.NextDueDate.HasValue ? Document.NextDueDate.Value.ToShortDateString() : "";
        lblResults.Text =  Document.ResultDescription;
        lblTestDate.Text = Document.TestDate.HasValue ? Document.TestDate.Value.ToShortDateString() : "";
        lblTestReason.Text = Document.TestReason;
        lblTestResult.Text = Document.TestResult.HasValue ? Document.TestResult.Value.ToString() : "0.000";
        lblTestTime.Text = Document.TestDate.HasValue ? Document.TestDate.Value.ToString("hh:mm tt") : "";
    }

    private void HideAnswers(){
        //hide logic in here
    }

    #endregion
}