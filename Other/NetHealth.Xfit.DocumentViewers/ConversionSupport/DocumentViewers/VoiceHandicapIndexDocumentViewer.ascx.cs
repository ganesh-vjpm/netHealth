using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_VoiceHandicapIndexDocumentViewer : DocumentViewer<VoiceHandicapIndexDocument>
{
    #region overrides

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
        #region Voice Handicap Index

        lblManualFunctional.Text = Formatting.NullableIntToString(Document.ManualFunctionalScore);
        lblManualPhysical.Text = Formatting.NullableIntToString(Document.ManualPhysicalScore);
        lblManualEmotional.Text = Formatting.NullableIntToString(Document.ManualEmotionalScore);
        lblManualTotal.Text = Formatting.NullableIntToString(Document.ManualTotalScore);

        lblManualFunctionalRating.Text = FormatRating(Document.FunctionalScoreRating);
        lblManualPhysicalRating.Text = FormatRating(Document.PhysicalScoreRating);
        lblManualEmotionalRating.Text = FormatRating(Document.EmotionalScoreRating);
        lblManualTotalRating.Text = FormatRating(Document.TotalScoreRating);

        if (Document.DocumentVersion.HasValue)
        {
            if (Document.DocumentVersion.Value >= 2)
            {
                tdQuestionF11.InnerText = "I speak with friends, neighbors, or relatives less often because of my voice.";
                tdQuestionP20.InnerText = "I use a great deal of effort to speak.";
                tdQuestionE9.InnerText = "People seem irritated with my voice.";
            }
        }

        lbl1.Text = FormatAnswer(Document.F1);
        lbl2.Text = FormatAnswer(Document.P2);
        lbl3.Text = FormatAnswer(Document.F3);
        lbl4.Text = FormatAnswer(Document.P4);
        lbl5.Text = FormatAnswer(Document.F5);
        lbl6.Text = FormatAnswer(Document.F6);
        lbl7.Text = FormatAnswer(Document.E7);
        lbl8.Text = FormatAnswer(Document.F8);
        lbl9.Text = FormatAnswer(Document.E9);
        lbl10.Text = FormatAnswer(Document.P10);
        lbl11.Text = FormatAnswer(Document.F11);
        lbl12.Text = FormatAnswer(Document.F12);
        lbl13.Text = FormatAnswer(Document.P13);
        lbl14.Text = FormatAnswer(Document.P14);
        lbl15.Text = FormatAnswer(Document.E15);
        lbl16.Text = FormatAnswer(Document.F16);
        lbl17.Text = FormatAnswer(Document.P17);
        lbl18.Text = FormatAnswer(Document.P18);
        lbl19.Text = FormatAnswer(Document.F19);
        lbl20.Text = FormatAnswer(Document.P20);
        lbl21.Text = FormatAnswer(Document.P21);
        lbl22.Text = FormatAnswer(Document.F22);
        lbl23.Text = FormatAnswer(Document.E23);
        lbl24.Text = FormatAnswer(Document.E24);
        lbl25.Text = FormatAnswer(Document.E25);
        lbl26.Text = FormatAnswer(Document.P26);
        lbl27.Text = FormatAnswer(Document.E27);
        lbl28.Text = FormatAnswer(Document.E28);
        lbl29.Text = FormatAnswer(Document.E29);
        lbl30.Text = FormatAnswer(Document.E30);

        lblFunctinoalScore.Text = Formatting.NullableIntToString(Document.FunctionalScore);
        lblPhysicalScore.Text = Formatting.NullableIntToString(Document.PhysicalScore);
        lblEmotionalScore.Text = Formatting.NullableIntToString(Document.EmotionalScore);
        lblTotalScore.Text = Formatting.NullableIntToString(Document.TotalScore);

        lblVoiceHandicapIndexComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.VoiceHandicapIndexComments).Sanitize();

        #endregion
    }

    private void HideAnswers()
    {
        #region Voice Handicap Index
        tblScore.Visible            = Document.ManualTotalScore.HasValue;
        divWorksheet.Visible        = Document.TotalScore.HasValue;
        tblEvaluatedScrore.Visible  = Document.TotalScore.HasValue;
        tblComments.Visible         = Document.VoiceHandicapIndexComments.HasValue();
        #endregion

    }

    private string FormatAnswer(int? value)
    {
        switch (value)
        {
            case 0:
                return "(0) Never";
            case 1:
                return "(1) Almost Never";
            case 2:
                return "(2) Sometimes";
            case 3:
                return "(3) Almost Always";
            case 4:
                return "(4) Always";
        }
        return "";
    }

    private string FormatRating(string value)
    {
        switch (value)
        {

            case "0":
                return "Unimpaired";
            case "1":
                return "Mild";
            case "2":
                return "Mild-Moderate";
            case "3":
                return "Moderate";
            case "4":
                return "Moderate-Severe";
            case "5":
                return "Severe";
        }
        return "";
    }
    
    #endregion
}