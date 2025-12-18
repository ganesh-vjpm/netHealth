using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Collections.Generic;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_MentalStatusDocumentViewer : DocumentViewer<MentalStatusDocument>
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
        lblLevelofConsciousness.Text = Document.LevelOfConsciousnessText;
        lblAttention.Text = Document.AttentionText;

        var orientations = new List<string>();
        if (Document.OrientationPerson)
            orientations.Add("Person");
        if (Document.OrientationPlace)
            orientations.Add("Place");
        if (Document.OrientationTimeDate)
            orientations.Add("Time/Date");
        if (Document.OrientationSituation)
            orientations.Add("Situation");
        if (Document.OrientationUnableToAssess)
            orientations.Add("Unable to assess");
        if (Document.OrientationDisoriented)
            orientations.Add("Disoriented");
        lblOrientation.Text = string.Join(", ", orientations);

        var communications = new List<string>();
        if (Document.CommunicationNoApparentDeficits)
            communications.Add("No apparent deficits");
        if (Document.CommunicationExpressiveDifficulty)
            communications.Add("Expressive difficulty");
        if (Document.CommunicationComprehensionDeficit)
            communications.Add("Comprehension deficit");
        if (Document.CommunicationSevereDeficits)
            communications.Add("Severe deficits");
        lblCommunication.Text = string.Join(", ", communications);

        var moodAndAffects = new List<string>();
        if (Document.MoodAndAffectAppropriate)
            moodAndAffects.Add("Appropriate to situation");
        if (Document.MoodAndAffectAnxious)
            moodAndAffects.Add("Anxious");
        if (Document.MoodAndAffectFearful)
            moodAndAffects.Add("Fearful");
        if (Document.MoodAndAffectDepressed)
            moodAndAffects.Add("Appears depressed");
        if (Document.MoodAndAffectFlat)
            moodAndAffects.Add("Flat affect");
        if (Document.MoodAndAffectLabile)
            moodAndAffects.Add("Labile");
        lblMoodandAffect.Text = string.Join(", ", moodAndAffects);

        lblMentalStatusComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.MentalStatusComments).Sanitize();
    }

    private void HideAnswers()
    {
        trLevelOfConsciousness.Visible = Document.LevelOfConsciousnessCode.HasValue;
        trAttention.Visible = Document.AttentionCode.HasValue;

        trOrientation.Visible = Document.OrientationDisoriented || Document.OrientationPerson ||
                                Document.OrientationPlace
                                || Document.OrientationSituation || Document.OrientationTimeDate ||
                                Document.OrientationUnableToAssess;
        
        trCommunication.Visible = Document.CommunicationComprehensionDeficit ||
                                  Document.CommunicationExpressiveDifficulty ||
                                  Document.CommunicationNoApparentDeficits || Document.CommunicationSevereDeficits;

        trMoodAndAffect.Visible = Document.MoodAndAffectAnxious || Document.MoodAndAffectAppropriate ||
                                  Document.MoodAndAffectDepressed || Document.MoodAndAffectFearful
                                  || Document.MoodAndAffectFlat || Document.MoodAndAffectLabile;

        trcomments.Visible = Document.MentalStatusComments.HasValue();
    }

    #endregion
}