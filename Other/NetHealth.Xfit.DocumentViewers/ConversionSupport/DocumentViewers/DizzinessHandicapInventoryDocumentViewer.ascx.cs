using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_DizzinessHandicapInventoryDocumentViewer : DocumentViewer<DizzinessHandicapInventoryDocument>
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
        lblDizzinessHandicapInventoryManualScore.Text = Formatting.NullableIntToString(Document.DizzinessHandicapInventoryManualScore);
        
        lblDizzinessHandicapInventoryQuestion1.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion1);
        lblDizzinessHandicapInventoryQuestion2.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion2);
        lblDizzinessHandicapInventoryQuestion3.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion3);
        lblDizzinessHandicapInventoryQuestion4.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion4);
        lblDizzinessHandicapInventoryQuestion5.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion5);
        lblDizzinessHandicapInventoryQuestion6.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion6);
        lblDizzinessHandicapInventoryQuestion7.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion7);
        lblDizzinessHandicapInventoryQuestion8.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion8);
        lblDizzinessHandicapInventoryQuestion9.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion9);
        lblDizzinessHandicapInventoryQuestion10.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion10);
        lblDizzinessHandicapInventoryQuestion11.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion11);
        lblDizzinessHandicapInventoryQuestion12.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion12);
        lblDizzinessHandicapInventoryQuestion13.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion13);
        lblDizzinessHandicapInventoryQuestion14.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion14);
        lblDizzinessHandicapInventoryQuestion15.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion15);
        lblDizzinessHandicapInventoryQuestion16.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion16);
        lblDizzinessHandicapInventoryQuestion17.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion17);
        lblDizzinessHandicapInventoryQuestion18.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion18);
        lblDizzinessHandicapInventoryQuestion19.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion19);
        lblDizzinessHandicapInventoryQuestion20.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion20);
        lblDizzinessHandicapInventoryQuestion21.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion21);
        lblDizzinessHandicapInventoryQuestion22.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion22);
        lblDizzinessHandicapInventoryQuestion23.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion23);
        lblDizzinessHandicapInventoryQuestion24.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion24);
        lblDizzinessHandicapInventoryQuestion25.Text = FormatAnswer(Document.DizzinessHandicapInventoryQuestion25);
        
        lblDizzinessHandicapInventoryTotalScore.Text = Formatting.NullableIntToString(Document.DizzinessHandicapInventoryTotalScore);
        lblDizzinessHandicapInventoryComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.DizzinessHandicapInventoryComments).Sanitize();
    }

    private void HideAnswers()
    {
        divWorksheet.Visible = Document.DizzinessHandicapInventoryTotalScore.HasValue;
        tblComments.Visible = Document.DizzinessHandicapInventoryComments.HasValue();
    }


    private string FormatAnswer(int? value)
    {

        switch (value)
        {
            case 4:
                return "(4) Yes";
            case 2:
                return "(2) Sometimes";
            case 0:
                return "(0) No";

        }
        return "";
    }

    #endregion
}