using System.Linq;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_IntelligibilityRatingsDocumentViewer : DocumentViewer<IntelligibilityRatingsDocument>
{
    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    private void BindLabels()
    {
        lblSingleWordsRating.Text = Document.SingleWordRatingOther.HasValue? Document.SingleWordRatingOther.ToString() : Document.SingleWordRating;
        lblPhrasesRating.Text = Document.PhrasesRatingOther.HasValue ? Document.PhrasesRatingOther.ToString() : Document.PhrasesRating;
        lblStructuredConversationRating.Text = Document.StructuredConversationsRatingOther.HasValue ? Document.StructuredConversationsRatingOther.ToString() : Document.StructuredConversationsRating;
        lblFamiliarListenersRating.Text = Document.FamiliarListenersRatingOther.HasValue ? Document.FamiliarListenersRatingOther.ToString() : Document.FamiliarListenersRating;
        lblUnfamiliarListenersRating.Text = Document.UnfamiliarListenersRatingOther.HasValue ? Document.UnfamiliarListenersRatingOther.ToString() : Document.UnfamiliarListenersRating;
        lblOtherRating.Text = Document.OtherRatingOther.HasValue ? Document.OtherRatingOther.ToString() : Document.OtherRating;
        lblOtherDescription.Text = Document.OtherRatingDescription.HasValue() ? Document.OtherRatingDescription.Sanitize() : "Other";

        lblFormalMeasuresComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.FormalMeasuresComments).Sanitize();

        if (Document.ArticulatoryCharacteristics.Any())
        {
            lblArticulatoryCharacteristics.Text =
                Document.ArticulatoryCharacteristics.Aggregate("", (current, item) => current + item.Text + ", ")
                    .Trim()
                    .TrimEnd(',');
        }

        if (Document.StrategiesNoted.Any())
        {
            lblStrategiesNoted.Text =
                Document.StrategiesNoted.Aggregate("", (current, item) => current + item.Text + ", ")
                    .Trim()
                    .TrimEnd(',');
        }

        lblIntelligibilityRatingsComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.IntelligibilityRatingsComments).Sanitize();
    }

    private void HideAnswers()
    {
        trSingleWords.Visible = lblSingleWordsRating.Text.HasValue();
        trPhrases.Visible = lblPhrasesRating.Text.HasValue();
        trStructuredConversation.Visible = lblStructuredConversationRating.Text.HasValue();
        trFamiliarListeners.Visible = lblFamiliarListenersRating.Text.HasValue();
        trUnfamiliarListeners.Visible = lblUnfamiliarListenersRating.Text.HasValue();
        trUnstructuredConversation.Visible = trFamiliarListeners.Visible || trUnfamiliarListeners.Visible;
        trOther.Visible = lblOtherRating.Text.HasValue();
        divRatings.Visible = trSingleWords.Visible ||
                             trPhrases.Visible ||
                             trStructuredConversation.Visible ||
                             trUnstructuredConversation.Visible ||
                             trOther.Visible;

        divFormalMeasuresComments.Visible = lblFormalMeasuresComments.Text.HasValue();
        divArticulatoryCharacteristics.Visible = lblArticulatoryCharacteristics.Text.HasValue();
        divStrategiesNoted.Visible = lblStrategiesNoted.Text.HasValue();
        divIntelligibilityRatingsComments.Visible = lblIntelligibilityRatingsComments.Text.HasValue();
    }
}