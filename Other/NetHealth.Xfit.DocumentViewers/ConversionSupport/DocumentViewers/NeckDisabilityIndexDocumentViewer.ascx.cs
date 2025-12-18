using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_NeckDisabilityIndexViewer : DocumentViewer<NeckDisabilityIndexDocument>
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
        lblOverallScore.Text = Document.NeckDisabilityIndexManualScore.ToString();
        lblTotalScore.Text = Document.NeckDisabilityIndexScore.ToString();
        lblPossibleScore.Text = Document.NeckDisabilityIndexPossibleScore.ToString();
        lblPossibleScore1.Text = Document.NeckDisabilityIndexPossibleScore.ToString();

        if (Document.PainIntensity == 0) lblPainIntensity.Text = FormatAnswer(Document.PainIntensity, "There is no pain at the moment");
        else if (Document.PainIntensity == 1) lblPainIntensity.Text = FormatAnswer(Document.PainIntensity, "The pain is very mild at the moment");
        else if (Document.PainIntensity == 2) lblPainIntensity.Text = FormatAnswer(Document.PainIntensity, "The pain is moderate at the moment");
        else if (Document.PainIntensity == 3) lblPainIntensity.Text = FormatAnswer(Document.PainIntensity, "The pain is fairly severe at the moment");
        else if (Document.PainIntensity == 4) lblPainIntensity.Text = FormatAnswer(Document.PainIntensity, "The pain is very severe at the moment");
        else if (Document.PainIntensity == 5) lblPainIntensity.Text = FormatAnswer(Document.PainIntensity, "The pain is the worst imaginable at the moment");

        if (Document.PersonalCare == 0) lblPersonalCare.Text = FormatAnswer(Document.PersonalCare, "I can look after myself normally without causing extra pain");
        else if (Document.PersonalCare == 1) lblPersonalCare.Text = FormatAnswer(Document.PersonalCare, "I can look after myself normally but it is very painful");
        else if (Document.PersonalCare == 2) lblPersonalCare.Text = FormatAnswer(Document.PersonalCare, "It is painful to look after myself and I am slow and careful");
        else if (Document.PersonalCare == 3) lblPersonalCare.Text = FormatAnswer(Document.PersonalCare, "I need some help but manage most of my personal care");
        else if (Document.PersonalCare == 4) lblPersonalCare.Text = FormatAnswer(Document.PersonalCare, "I need help every day in most aspects of self-care");
        else if (Document.PersonalCare == 5) lblPersonalCare.Text = FormatAnswer(Document.PersonalCare, "I do not get dressed, wash with difficulty and stay in bed");

        if (Document.Lifting == 0) lblLifting.Text = FormatAnswer(Document.Lifting, "I can lift heavy weights without extra pain");
        else if (Document.Lifting == 1) lblLifting.Text = FormatAnswer(Document.Lifting, "I can lift heavy weights but it gives extra pain");
        else if (Document.Lifting == 2) lblLifting.Text = FormatAnswer(Document.Lifting, "Pain prevents me from lifting heavy weights off the floor but I can manage if they are conveniently positioned. e.g. on a table");
        else if (Document.Lifting == 3) lblLifting.Text = FormatAnswer(Document.Lifting, "Pain prevents me from lifting heavy weights but I can manage light to medium weights if they are conveniently positioned");
        else if (Document.Lifting == 4) lblLifting.Text = FormatAnswer(Document.Lifting, "I can lift only very light weights");
        else if (Document.Lifting == 5) lblLifting.Text = FormatAnswer(Document.Lifting, "I cannot lift or carry anything at all");

        if (Document.Reading == 0) lblReading.Text = FormatAnswer(Document.Reading, "I can read as much as I want with no pain in my neck");
        else if (Document.Reading == 1) lblReading.Text = FormatAnswer(Document.Reading, "I can read as much as I want with slight pain in my neck");
        else if (Document.Reading == 2) lblReading.Text = FormatAnswer(Document.Reading, "I can read as much as I want with moderate pain in my neck");
        else if (Document.Reading == 3) lblReading.Text = FormatAnswer(Document.Reading, "I cannot read as much as I want because of moderate pain in my neck");
        else if (Document.Reading == 4) lblReading.Text = FormatAnswer(Document.Reading, "I can hardly read at all because of severe pain in my neck");
        else if (Document.Reading == 5) lblReading.Text = FormatAnswer(Document.Reading, "I cannot read at all");

        if (Document.Headaches == 0) lblHeadaches.Text = FormatAnswer(Document.Headaches, "I have no headaches at all");
        else if (Document.Headaches == 1) lblHeadaches.Text = FormatAnswer(Document.Headaches, "I have slight headaches that come infrequently");
        else if (Document.Headaches == 2) lblHeadaches.Text = FormatAnswer(Document.Headaches, "I have moderate headaches that come infrequently");
        else if (Document.Headaches == 3) lblHeadaches.Text = FormatAnswer(Document.Headaches, "I have moderate headaches which come frequently");
        else if (Document.Headaches == 4) lblHeadaches.Text = FormatAnswer(Document.Headaches, "I have severe headaches that come frequently");
        else if (Document.Headaches == 5) lblHeadaches.Text = FormatAnswer(Document.Headaches, "I have headaches all the time");

        if (Document.Concentration == 0) lblConcentration.Text = FormatAnswer(Document.Concentration, "I can concentrate when I want to with no difficulty");
        else if (Document.Concentration == 1) lblConcentration.Text = FormatAnswer(Document.Concentration, "I can concentrate when I want to with slight difficulty");
        else if (Document.Concentration == 2) lblConcentration.Text = FormatAnswer(Document.Concentration, "I have a fair degree of difficulty in concentrating when I want to");
        else if (Document.Concentration == 3) lblConcentration.Text = FormatAnswer(Document.Concentration, "I have a lot of difficulty in concentrating when I want to");
        else if (Document.Concentration == 4) lblConcentration.Text = FormatAnswer(Document.Concentration, "I have a great deal of difficulty in concentrating when I want to");
        else if (Document.Concentration == 5) lblConcentration.Text = FormatAnswer(Document.Concentration, "I cannot concentrate at all");

        if (Document.Work == 0) lblWork.Text = FormatAnswer(Document.Work, "I can do as much work as I want to");
        else if (Document.Work == 1) lblWork.Text = FormatAnswer(Document.Work, " I can do my usual work, but no more");
        else if (Document.Work == 2) lblWork.Text = FormatAnswer(Document.Work, " I can do most of my usual work, but no more");
        else if (Document.Work == 3) lblWork.Text = FormatAnswer(Document.Work, "I cannot do my usual work");
        else if (Document.Work == 4) lblWork.Text = FormatAnswer(Document.Work, "I can hardly do any work at all");
        else if (Document.Work == 5) lblWork.Text = FormatAnswer(Document.Work, "I cannot do any work at all");

        if (Document.Driving == 0) lblDriving.Text = FormatAnswer(Document.Driving, "I can drive my car without any neck pain");
        else if (Document.Driving == 1) lblDriving.Text = FormatAnswer(Document.Driving, "I can drive my car as long as I want with slight pain in my neck");
        else if (Document.Driving == 2) lblDriving.Text = FormatAnswer(Document.Driving, "I can drive my car as long as I want with moderate pain in my neck");
        else if (Document.Driving == 3) lblDriving.Text = FormatAnswer(Document.Driving, "I cannot drive my car as long as I want because of moderate pain in my neck");
        else if (Document.Driving == 4) lblDriving.Text = FormatAnswer(Document.Driving, "I can hardly drive at all because of severe pain in my neck");
        else if (Document.Driving == 5) lblDriving.Text = FormatAnswer(Document.Driving, "I cannot drive my car at all");

        if (Document.Sleeping == 0) lblSleeping.Text = FormatAnswer(Document.Sleeping, "I have no trouble sleeping");
        else if (Document.Sleeping == 1) lblSleeping.Text = FormatAnswer(Document.Sleeping, "My sleep is slightly disturbed (less than 1 hour sleepless)");
        else if (Document.Sleeping == 2) lblSleeping.Text = FormatAnswer(Document.Sleeping, "My sleep is mildly disturbed (1-2 hours sleepless)");
        else if (Document.Sleeping == 3) lblSleeping.Text = FormatAnswer(Document.Sleeping, "My sleep is moderately disturbed (2-3 hours sleepless)");
        else if (Document.Sleeping == 4) lblSleeping.Text = FormatAnswer(Document.Sleeping, "My sleep is greatly disturbed (3-5 hours sleepless)");
        else if (Document.Sleeping == 5) lblSleeping.Text = FormatAnswer(Document.Sleeping, "My sleep is completely disturbed (5-7 hours sleepless)");

        if (Document.Recreation == 0) lblRecreation.Text = FormatAnswer(Document.Recreation, "I am able to engage in all my recreation activities with no neck pain");
        else if (Document.Recreation == 1) lblRecreation.Text = FormatAnswer(Document.Recreation, "I am able to engage in all my recreation activities, with some pain in my neck");
        else if (Document.Recreation == 2) lblRecreation.Text = FormatAnswer(Document.Recreation, "I am able to engage in most, but not all, of my usual recreation activities because of pain in my neck");
        else if (Document.Recreation == 3) lblRecreation.Text = FormatAnswer(Document.Recreation, "I am able to engage in a few of my usual recreation activities because of pain in my neck");
        else if (Document.Recreation == 4) lblRecreation.Text = FormatAnswer(Document.Recreation, "I can hardly do any recreation activities because of pain in my neck");
        else if (Document.Recreation == 5) lblRecreation.Text = FormatAnswer(Document.Recreation, "I cannot do any recreation activities at all");
        
        lblNeckDisabilityIndexComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.NeckDisabilityIndexComments).Sanitize();
    }

    private void HideAnswers()
    {
        divWorksheet.Visible = Document.NeckDisabilityIndexScore.HasValue;
        tblComments.Visible = Document.NeckDisabilityIndexComments.HasValue();
    }

    private string FormatAnswer(int? value, string text)
    {
        return string.Format("({0}) {1}", value, text);
    }

    #endregion
}