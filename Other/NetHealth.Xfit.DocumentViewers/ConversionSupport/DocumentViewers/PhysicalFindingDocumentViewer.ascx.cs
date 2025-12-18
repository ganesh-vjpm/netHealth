using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;
using System.Web.UI.WebControls;

public partial class DocumentViewers_PhysicalFindingDocumentViewer : DocumentViewer<PhysicalFindingDocument>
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
        #region Physical Finding: Muscle Tension Evaluation

        rptMuscleTensionObserved.DataSource = Document.MuscleTensionObserveds;
        rptMuscleTensionObserved.DataBind();

        this.lblMTEComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.MTEMuscleTensionComments).Sanitize();
        if (Document.MTELaryngealCarriageAtRest == 1)
            this.lblMTELaryngealCarriageRest.Text = "Neutral";
        else if (Document.MTELaryngealCarriageAtRest == 2)
            this.lblMTELaryngealCarriageRest.Text = "High";
        else if (Document.MTELaryngealCarriageAtRest == 3)
            this.lblMTELaryngealCarriageRest.Text = "Low";

        this.lblMTELaryngealPalpationFindingsComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.MTELaryngealCarriageFindings).Sanitize();

        #endregion

        #region Physical Finding: Respiratory System

        if (Document.RSSufficientToSupportAudibleSpeech == 1)
            this.lblRSSufficienttoSupport.Text = "No";
        else if (Document.RSSufficientToSupportAudibleSpeech == 2)
            this.lblRSSufficienttoSupport.Text = "Yes";

        rptRSObservedbreathingpatterns.DataSource = Document.ObservedBreathingPatterns;
        rptRSObservedbreathingpatterns.DataBind();


        if (Document.RSSpeaksOnResidualAir == 1)
            this.lblRSSpeaksonResidualAir.Text = "No";
        else if (Document.RSSpeaksOnResidualAir == 2)
            this.lblRSSpeaksonResidualAir.Text = "Yes";

        if (Document.RSInspiratoryStridor == 1)
            this.lblRSInspiratoryStridor.Text = "No";
        else if (Document.RSInspiratoryStridor == 2)
            this.lblRSInspiratoryStridor.Text = "Yes";

        if (Document.RSExpiratoryStridor == 1)
            this.lblRSExpiratoryStridor.Text = "No";
        else if (Document.RSExpiratoryStridor == 2)
            this.lblRSExpiratoryStridor.Text = "Yes";

        if (Document.RSShortPhrasing == 1)
            this.lblRSShortPhrasing.Text = "No";
        else if (Document.RSShortPhrasing == 2)
            this.lblRSShortPhrasing.Text = "Yes";

        this.lblRSComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.RSRespiratorySystemComments).Sanitize();
        #endregion

        #region Physical Finding: Postural Alignment

        rptPosturalDeviations.DataSource = Document.PosturalDeviations;
        rptPosturalDeviations.DataBind();

        this.lblPAComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.PAPosturalAlignmentComments).Sanitize();
        #endregion
    }

    private void HideAnswers()
    {
        #region Physical Finding: Muscle Tension Evaluation
        if (Document.MTEMuscleTensionEvaluationIsUnremarkable == true)
        {
            divMTEUnremarkable.Visible = true;
            divMuscleTensionObserved.Visible = false;
            divMTEComments.Visible = false;
        }
        else
        {
            divMTEUnremarkable.Visible = false;
            divMuscleTensionObserved.Visible = (Document.MuscleTensionObserveds.Count > 0);
            divMTEComments.Visible = Document.MTEMuscleTensionComments.HasValue();
        }


        if (Document.MTELaryngealCarriageAtRest == 0 || Document.MTELaryngealCarriageAtRest == null)
            divMTELaryngealCarriageRest.Visible = false;
        else
            divMTELaryngealCarriageRest.Visible = true;
        divMTELaryngealPalpationFindingsComments.Visible = Document.MTELaryngealCarriageFindings.HasValue();

        if (divMTEUnremarkable.Visible == false && divMuscleTensionObserved.Visible == false && divMTEComments.Visible == false && divMTELaryngealCarriageRest.Visible == false && divMTELaryngealPalpationFindingsComments.Visible == false)
            divMTE.Visible = false;

        #endregion

        #region Physical Finding: Respiratory System

        if (Document.RSSufficientToSupportAudibleSpeech == 0)
            this.divRSSufficienttoSupport.Visible = false;
        else
            this.lblRSSufficienttoSupport.Visible = true;

        divRSObservedbreathingpatterns.Visible = (Document.ObservedBreathingPatterns.Count > 0);

        if (Document.RSSpeaksOnResidualAir == 0)
            this.divRSSpeaksonResidualAir.Visible = false;
        else
            this.divRSSpeaksonResidualAir.Visible = true;

        if (Document.RSInspiratoryStridor == 0)
            this.divRSInspiratoryStridor.Visible = false;
        else
            this.divRSInspiratoryStridor.Visible = true;

        if (Document.RSExpiratoryStridor == 0)
            this.divRSExpiratoryStridor.Visible = false;
        else
            this.divRSExpiratoryStridor.Visible = true;

        if (Document.RSShortPhrasing == 0)
            this.divRSShortPhrasing.Visible = false;
        else
            this.divRSShortPhrasing.Visible = true;

        divRSComments.Visible = Document.RSRespiratorySystemComments.HasValue();



        if (divRSSufficienttoSupport.Visible == false && divRSObservedbreathingpatterns.Visible == false && divRSSpeaksonResidualAir.Visible == false && divRSInspiratoryStridor.Visible == false && divRSExpiratoryStridor.Visible == false && divRSShortPhrasing.Visible == false && divRSComments.Visible == false)
            divRS.Visible = false;
        #endregion

        #region  Physical Finding: Postural Alignment

        if (Document.PosturalDeviations.Count > 0)
        {
            lblPANoPosturalDeviations.Visible = false;
            rptPosturalDeviations.Visible = true;
        }
        else
        {
            lblPANoPosturalDeviations.Visible = true;
            rptPosturalDeviations.Visible = false;
        }
        divPAComments.Visible = Document.PAPosturalAlignmentComments.HasValue();
        #endregion
    }


    protected void rptMuscleTensionObserved_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (MuscleTensionObservedDocument)e.Item.DataItem;
            var lblMuscleTensionObserved = (Label)e.Item.FindControl("lblMuscleTensionObserved");
            lblMuscleTensionObserved.Text = item.MuscleTensionObservedText.Sanitize();
        }
    }

    protected void rptRSObservedbreathingpatterns_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (ObservedBreathingPatternDocument)e.Item.DataItem;
            var lblRSOBPValue = (Label)e.Item.FindControl("lblRSOBPValue");
            lblRSOBPValue.Text = item.ObservedBreathingPatternText.Sanitize();

            var lblRSOBPAtRest = (Label)e.Item.FindControl("lblRSOBPAtRest");
            if (item.AtRest)
                lblRSOBPAtRest.Text = "Yes";
            else
                lblRSOBPAtRest.Text = "No";

            var lblRSOBPSustainedPhonation = (Label)e.Item.FindControl("lblRSOBPSustainedPhonation");
            if (item.SustainedPhonation)
                lblRSOBPSustainedPhonation.Text = "Yes";
            else
                lblRSOBPSustainedPhonation.Text = "No";

            var lblRSOBPConversation = (Label)e.Item.FindControl("lblRSOBPConversation");
            if (item.Conversation)
                lblRSOBPConversation.Text = "Yes";
            else
                lblRSOBPConversation.Text = "No";

            var lblRSOBPComments = (Label)e.Item.FindControl("lblRSOBPComments");
            lblRSOBPComments.Text = Formatting.ReplaceLineBreaksForHTML(item.Comments).Sanitize();

        }
    }


    protected void rptPosturalDeviations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (PosturalDeviationDocument)e.Item.DataItem;
            var lblPAPosturalDeviations = (Label)e.Item.FindControl("lblPAPosturalDeviations");
            lblPAPosturalDeviations.Text = item.PosturalDeviationText.Sanitize();

            var lblPAPosturalDeviationsComments = (Label)e.Item.FindControl("lblPAPosturalDeviationsComments");
            lblPAPosturalDeviationsComments.Text = Formatting.ReplaceLineBreaksForHTML(item.PosturalDeviationOptionComments).Sanitize();
        }
    }

    #endregion

}