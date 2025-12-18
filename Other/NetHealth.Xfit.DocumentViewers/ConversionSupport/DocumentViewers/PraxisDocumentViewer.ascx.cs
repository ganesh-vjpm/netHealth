using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;
using System.Web.UI.WebControls;


public partial class DocumentViewers_PraxisDocumentViewer : DocumentViewer<PraxisDocument>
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
        #region Speech 

        rptSpeechPF.DataSource = Document.SpeechPositiveFindings;
        rptSpeechPF.DataBind();


        rptSpeechNF.DataSource = Document.SpeechNegativeFindings;
        rptSpeechNF.DataBind();

        this.lblSpeechComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SpeechComments).Sanitize();
        
        #endregion

        #region Ideational

        rptIdeationalPF.DataSource = Document.IdeationalPositiveFindings;
        rptIdeationalPF.DataBind();


        rptIdeationalNF.DataSource = Document.IdeationalNegativeFindings;
        rptIdeationalNF.DataBind();

        this.lblIdeationalComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.IdeationalComments).Sanitize();

        #endregion

        #region IdeomotorLimb

        rptIdeomotorLimbPF.DataSource = Document.IdeomotorLimbPositiveFindings;
        rptIdeomotorLimbPF.DataBind();


        rptIdeomotorLimbNF.DataSource = Document.IdeomotorLimbNegativeFindings;
        rptIdeomotorLimbNF.DataBind();

        this.lblIdeomotorLimbComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.IdeomotorLimbComments).Sanitize();

        #endregion

        this.lblPraxisComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.PraxisComments).Sanitize();
        
    }

    private void HideAnswers()
    {        
        if (Document.NormalPraxisAcrossDomain == true)
        {
            divNPADomain.Visible = true;
            divSpeech.Visible = false;
            divIdeational.Visible = false;
            divIdeomotorLimb.Visible = false;
            divPraxisComments.Visible = false;
        }
        else
        {
            divNPADomain.Visible = false;
            divSpeech.Visible = true;
            divIdeational.Visible = true;
            divIdeomotorLimb.Visible = true;
            divPraxisComments.Visible = true;

            divSpeechPF.Visible = (Document.SpeechPositiveFindings.Count > 0);
            divSpeechNF.Visible = (Document.SpeechNegativeFindings.Count > 0);
            divSpeechComments.Visible = Document.SpeechComments.HasValue();
            if (divSpeechPF.Visible == false && divSpeechNF.Visible == false && divSpeechComments.Visible == false)
                divSpeech.Visible = false;

            divIdeationalPF.Visible = (Document.IdeationalPositiveFindings.Count > 0);
            divIdeationalNF.Visible = (Document.IdeationalNegativeFindings.Count > 0);
            divIdeationalComments.Visible = Document.IdeationalComments.HasValue();
            if (divIdeationalPF.Visible == false && divIdeationalNF.Visible == false && divIdeationalComments.Visible == false)
                divIdeational.Visible = false;

            divIdeomotorLimbPF.Visible = (Document.IdeomotorLimbPositiveFindings.Count > 0);
            divIdeomotorLimbNF.Visible = (Document.IdeomotorLimbNegativeFindings.Count > 0);
            divIdeomotorLimbComments.Visible = Document.IdeomotorLimbComments.HasValue();
            if (divIdeomotorLimbPF.Visible == false && divIdeomotorLimbNF.Visible == false && divIdeomotorLimbComments.Visible == false)
                divIdeomotorLimb.Visible = false;

            divPraxisComments.Visible = Document.PraxisComments.HasValue();
        }
    }


    protected void rptSpeechPF_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Findings)e.Item.DataItem;
            var lblFindings = (Label)e.Item.FindControl("lblSpeechPF");
            lblFindings.Text = item.FindingText.Sanitize();
        }
    }

    protected void rptSpeechNF_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Findings)e.Item.DataItem;
            var lblFindings = (Label)e.Item.FindControl("lblSpeechNF");
            lblFindings.Text = item.FindingText.Sanitize();
        }
    }

    protected void rptIdeationalPF_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Findings)e.Item.DataItem;
            var lblFindings = (Label)e.Item.FindControl("lblIdeationalPF");
            lblFindings.Text = item.FindingText.Sanitize();
        }
    }

    protected void rptIdeationalNF_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Findings)e.Item.DataItem;
            var lblFindings = (Label)e.Item.FindControl("lblIdeationalNF");
            lblFindings.Text = item.FindingText.Sanitize();
        }
    }


    protected void rptIdeomotorLimbPF_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Findings)e.Item.DataItem;
            var lblFindings = (Label)e.Item.FindControl("lblIdeomotorLimbPF");
            lblFindings.Text = item.FindingText.Sanitize();
        }
    }

    protected void rptIdeomotorLimbNF_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Findings)e.Item.DataItem;
            var lblFindings = (Label)e.Item.FindControl("lblIdeomotorLimbNF");
            lblFindings.Text = item.FindingText.Sanitize();
        }
    }

    #endregion

}