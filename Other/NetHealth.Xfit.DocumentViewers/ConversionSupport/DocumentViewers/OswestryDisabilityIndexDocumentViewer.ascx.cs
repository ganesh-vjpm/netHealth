using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_OswestryDisabilityIndexViewer : DocumentViewer<OswestryDisabilityIndexDocument>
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
        lblOverallScore.Text = Document.OswestryDisabilityIndexManualScore.ToString();
        lblOverallIndex.Text = Document.OswestryDisabilityIndexManual.ToString();
        lblPossibleScore.Text = Document.OswestryDisabilityIndexPossibleScore.ToString();
        lblPossibleScore1.Text = Document.OswestryDisabilityIndexPossibleScore.ToString();
        lblTotalScore.Text = Document.OswestryDisabilityIndexScore.ToString();
        lblTotalIndex.Text = Document.OswestryDisabilityIndex.ToString();

        if (Document.PainIntensity == 0) lblPainIntensity.Text = FormatAnswer(Document.PainIntensity, "I have no pain at the moment");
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

        if (Document.Walking == 0) lblWalking.Text = FormatAnswer(Document.Walking, "Pain does not prevent me from walking any distance");
        else if (Document.Walking == 1) lblWalking.Text = FormatAnswer(Document.Walking, "Pain prevents me from walking more than 1 mile");
        else if (Document.Walking == 2) lblWalking.Text = FormatAnswer(Document.Walking, "Pain prevents me from walking more than a quarter of a mile");
        else if (Document.Walking == 3) lblWalking.Text = FormatAnswer(Document.Walking, "Pain prevents me from walking more than 100 yards");
        else if (Document.Walking == 4) lblWalking.Text = FormatAnswer(Document.Walking, "I can only walk using a stick or crutches");
        else if (Document.Walking == 5) lblWalking.Text = FormatAnswer(Document.Walking, "I am in bed most of the time and have to crawl to the toilet");

        if (Document.Sitting == 0) lblSitting.Text = FormatAnswer(Document.Sitting, "I can sit in any chair as long as I like");
        else if (Document.Sitting == 1) lblSitting.Text = FormatAnswer(Document.Sitting, "I can sit in my favorite chair as long as I like");
        else if (Document.Sitting == 2) lblSitting.Text = FormatAnswer(Document.Sitting, "Pain prevents me from sitting more than 1 hour");
        else if (Document.Sitting == 3) lblSitting.Text = FormatAnswer(Document.Sitting, "Pain prevents me from sitting more than a half hour");
        else if (Document.Sitting == 4) lblSitting.Text = FormatAnswer(Document.Sitting, "Pain prevents me from sitting more than 10 minutes");
        else if (Document.Sitting == 5) lblSitting.Text = FormatAnswer(Document.Sitting, "Pain prevents me from sitting at all");

        if (Document.Standing == 0) lblStanding.Text = FormatAnswer(Document.Standing, "I can stand as long as I want without extra pain");
        else if (Document.Standing == 1) lblStanding.Text = FormatAnswer(Document.Standing, "I can stand as long as I want but it gives me pain");
        else if (Document.Standing == 2) lblStanding.Text = FormatAnswer(Document.Standing, "Pain prevents me from standing more than 1 hour");
        else if (Document.Standing == 3) lblStanding.Text = FormatAnswer(Document.Standing, "Pain prevents me from standing more than half an hour");
        else if (Document.Standing == 4) lblStanding.Text = FormatAnswer(Document.Standing, "Pain prevents me from standing more than 10 minutes");
        else if (Document.Standing == 5) lblStanding.Text = FormatAnswer(Document.Standing, "Pain prevents me from standing at all");

        if (Document.Sleeping == 0) lblSleeping.Text = FormatAnswer(Document.Sleeping, "My sleep is never disturbed by pain");
        else if (Document.Sleeping == 1) lblSleeping.Text = FormatAnswer(Document.Sleeping, "My sleep is occasionally disturbed by pain");
        else if (Document.Sleeping == 2) lblSleeping.Text = FormatAnswer(Document.Sleeping, "Because of pain I have less than 6 hours of sleep");
        else if (Document.Sleeping == 3) lblSleeping.Text = FormatAnswer(Document.Sleeping, "Because of pain I have less than 4 hours of sleep");
        else if (Document.Sleeping == 4) lblSleeping.Text = FormatAnswer(Document.Sleeping, "Because of pain I have less than 2 hours of sleep");
        else if (Document.Sleeping == 5) lblSleeping.Text = FormatAnswer(Document.Sleeping, "Pain prevents me from sleeping at all");

        if (Document.SexLife == 0) lblSexLife.Text = FormatAnswer(Document.SexLife, "My sex life is normal and causes no extra pain");
        else if (Document.SexLife == 1) lblSexLife.Text = FormatAnswer(Document.SexLife, "My sex life is normal but causes some extra pain");
        else if (Document.SexLife == 2) lblSexLife.Text = FormatAnswer(Document.SexLife, "My sex life is nearly normal but is very painful");
        else if (Document.SexLife == 3) lblSexLife.Text = FormatAnswer(Document.SexLife, "My sex life is severely restricted by pain");
        else if (Document.SexLife == 4) lblSexLife.Text = FormatAnswer(Document.SexLife, "My sex life is nearly absent because of pain");
        else if (Document.SexLife == 5) lblSexLife.Text = FormatAnswer(Document.SexLife, "Pain prevents any sex life at all");

        if (Document.SocialLife == 0) lblSocialLife.Text = FormatAnswer(Document.SocialLife, "My social life is normal and causes me no extra pain");
        else if (Document.SocialLife == 1) lblSocialLife.Text = FormatAnswer(Document.SocialLife, "My social life is normal but increases the degree of pain");
        else if (Document.SocialLife == 2) lblSocialLife.Text = FormatAnswer(Document.SocialLife, "Pain has no significant effect of my social life apart from my more energetic interests, e.g. sports, etc.");
        else if (Document.SocialLife == 3) lblSocialLife.Text = FormatAnswer(Document.SocialLife, "Pain has restricted my social life and I do not go out as often");
        else if (Document.SocialLife == 4) lblSocialLife.Text = FormatAnswer(Document.SocialLife, "Pain has restricted social life to my home");
        else if (Document.SocialLife == 5) lblSocialLife.Text = FormatAnswer(Document.SocialLife, "I have no social life because of pain");

        if (Document.Traveling == 0) lblTraveling.Text = FormatAnswer(Document.Traveling, "I can travel anywhere without pain");
        else if (Document.Traveling == 1) lblTraveling.Text = FormatAnswer(Document.Traveling, "I can travel anywhere but it gives extra pain");
        else if (Document.Traveling == 2) lblTraveling.Text = FormatAnswer(Document.Traveling, "Pain is bad but I can manage journeys over two hours");
        else if (Document.Traveling == 3) lblTraveling.Text = FormatAnswer(Document.Traveling, "Pain restricts me to journeys of less than 1 hour");
        else if (Document.Traveling == 4) lblTraveling.Text = FormatAnswer(Document.Traveling, "Pain restricts me to short necessary journeys under 30 minutes");
        else if (Document.Traveling == 5) lblTraveling.Text = FormatAnswer(Document.Traveling, "Pain prevents me from traveling except to receive treatment");
        
        lblOswestryDisabilityIndexComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.OswestryDisabilityIndexComments).Sanitize();
    }

    private void HideAnswers()
    {
        divWorksheet.Visible = Document.OswestryDisabilityIndexScore.HasValue;
        tblComments.Visible = Document.OswestryDisabilityIndexComments.HasValue();
    }

    private string FormatAnswer(int? value, string text)
    {
        return string.Format("({0}) {1}", value, text);
    }
    #endregion
}