using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.EHR.Domain.Contracts;

public partial class DocumentViewers_PatientCommunicationDocumentViewer : DocumentViewer<PatientCommunicationDocument>, IElectronicSignatureViewer, IDocumentPropertiesViewer, INotesViewer
{
    #region IElectronicSignatureViewer Members

    public List<ElectronicSignature> Signatures
    {
        get { return new List<ElectronicSignature>(); }
        set { }
    }
    public bool ShowLicenseNumber { get; set; }
    public string ElectronicSignatureViewerHeader { get; set; }

    #endregion

    #region IDocumentPropertiesViewer Members

    public DocumentProperties DocumentProperties { get; set; }
    public IDateTimeService DateTimeService { get; set; }

    public void HideProperties()
    {
        tblDocProperties.Visible = false;
    }

    #endregion

    #region Overrides

    public override void RenderViewer()
    {
        if (!IsPostBack)
        {
            lblPatientName.Text = Document.Properties.Patient.FormalName;
            lblPatientNumber.Text = Document.Properties.Patient.PatientNumber;
            lblPatientDOB.Text = Document.Properties.Patient.PatientDOB;

            if (CurrentFacility.Settings.HasSetting("AccountNumber"))
            {
                if (CurrentFacility.Settings.HasSetting("AutoUpdateAccountNumber"))
                {
                    string acctNumber = Visit.GetVisit(Visit.GetLastMadeVisitID(this.Document.Properties.Patient.ID.Value)).AccountNumber;
                    if (acctNumber.HasValue())
                        lblAccountNumber.Text = acctNumber;
                }
                else
                {
                    if (Document.Properties.AccountNumber.HasValue())
                        lblAccountNumber.Text = Document.Properties.AccountNumber;
                }
            }
            lblDateDesc.Text = "Date:";
            lblDate.Text = Document.Properties.DocumentDate;
            Document.Properties.Title = DocumentFacilityOptions.DocumentName;

            var documents = new List<PatientCommunicationDocument>();
            documents.Add(Document);

            if (CurrentFacility.Settings.HasSetting("PDFResultsInterface") && ViewRenderMode == ViewRenderMode.DocumentationView)
                headerFromDashboardWarning.Visible = !Document.Properties.VisitID.HasValue;

            rptLog.DataSource = documents;
            rptLog.DataBind();
        }
    }

    #endregion

    #region Event Handlers

    protected override void OnLoad(EventArgs e)
    {
        headerDocumentName.InnerText = Document.Properties.Title + " Details";
        base.OnLoad(e);
    }


    protected void rptLog_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            PatientCommunicationDocument document = e.Item.DataItem as PatientCommunicationDocument;

            ContentGroup cgLog = (ContentGroup)e.Item.FindControl("cgLog");
            if (document.Date.HasValue)
            {
                if (document.Time.HasValue)
                    cgLog.Title = document.Date.Value.ToLongDateString() + " " + document.Time.Value.ToString(SessionManager.TimeDisplayFormat);
                else
                    cgLog.Title = document.Date.Value.ToShortDateString();
            }

            var div = cgLog.FindControl("divAssociatedIncident");
            if (CurrentFacility.Settings.HasSetting("Agility"))
            {
                // lblAssociatedIncident
                Label lblAssociatedIncident = (Label)cgLog.FindControl("lblAssociatedIncident");
                lblAssociatedIncident.Text = document.AssociatedIncidentTitle;

                div.Visible = true;
            }
            else
            {
                div.Visible = false;
            }

            Label lblCallType = (Label)cgLog.FindControl("lblCallType");
            lblCallType.Text = document.CallType;

            Label lblContactMadeBy = (Label)cgLog.FindControl("lblContactMadeBy");
            lblContactMadeBy.Text = document.ContactMadeBy != null ? document.ContactMadeBy.FormalName : String.Empty;

            Label lblReadBack = (Label)cgLog.FindControl("lblReadBack");
            lblReadBack.Text = document.ReadBack ? "Yes" : "No";

            if (document.ReminderProvided.HasValue)
            {
                Label lblReminderProvided = (Label)cgLog.FindControl("lblReminderProvided");
                HtmlTableRow trReminderProvided = (HtmlTableRow)cgLog.FindControl("trReminderProvided");
                lblReminderProvided.Text = document.ReminderProvided.Value ? "Yes" : "No";
                trReminderProvided.Visible = true;
            }

            Label lblAmendmentRequest = (Label)cgLog.FindControl("lblAmendmentRequest");
            lblAmendmentRequest.Text = document.AmendmentRequest ? "Yes" : "No";

            if (document.AmendmentRequest)
            {
                HtmlTableRow trAmendmentRequest1 = (HtmlTableRow)cgLog.FindControl("trAmendmentRequest1");
                HtmlTableRow trAmendmentRequest2 = (HtmlTableRow)cgLog.FindControl("trAmendmentRequest2");
                trAmendmentRequest1.Visible = trAmendmentRequest2.Visible = true;
                ((Label)cgLog.FindControl("lblRequestDate")).Text = document.AmendmentRequestDateTime.ToShortDateString();
                ((Label)cgLog.FindControl("lblRequestTime")).Text =
                    document.AmendmentRequestDateTime.HasValue ? document.AmendmentRequestDateTime.Value.ToString(SessionManager.TimeDisplayFormat) : string.Empty;
                ((Label)cgLog.FindControl("lblRequestSubmittedBy")).Text = document.AmendmentRequestSubmittedBy;

                string requestResponse = string.Empty;
                if (document.AmendmentRequestResponse.HasValue)
                    requestResponse = document.AmendmentRequestResponse.Value == 1 ? "Approved" : "Denied";
                ((Label)cgLog.FindControl("lblResponseToRequest")).Text = requestResponse;

            }

            Label lblLabel = (Label)cgLog.FindControl("lblLabel");
            lblLabel.Text = document.Label.Sanitize();


            var whitelist = new NSoup.Safety.Whitelist().AddTags("b"
            , "blockquote", "br", "em", "i", "li", "ol", "p"
            , "pre", "q", "small", "strike", "strong", "sub", "sup", "u", "ul"
            , "hr", "h1", "h2", "h3", "h4", "h5", "h6", "span", "div", "img")
            .AddAttributes(":all", "style")
            .AddAttributes("img", "align", "alt", "height", "src", "title", "width")
            .AddProtocols("img", "src", "http", "https");

            document.Log = document.Log.Sanitize(whitelist);

            Label lblLog = (Label)cgLog.FindControl("lblLog");
            lblLog.Text = Formatting.ReplaceLineBreaksForHTML(document.Log);

            Repeater rptESigs = (Repeater)cgLog.FindControl("rptESigs");
            if (document.GetSignatures().Count > 0)
            {
                rptESigs.DataSource = document.GetSignatures();
                rptESigs.DataBind();
            }
            else
            {
                rptESigs.Visible = false;
            }
        }
    }

    protected void rptESigs_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            ElectronicSignature document = e.Item.DataItem as ElectronicSignature;

            Literal ltlSignedBy = (Literal)e.Item.FindControl("ltlSignedBy");
            ltlSignedBy.Text = document.Signee.FormalName;

            Literal ltlDateSigned = (Literal)e.Item.FindControl("ltlDateSigned");
            ltlDateSigned.Text = DateTimeService.GetFormattedDateString(document.SignatureDateLocal, SessionManager.TwentyFourHourTime, document.TimeZoneId);
        }
    }

    #endregion

    #region INotesViewer Members

    public void SetNotes(string notes)
    {
        //No notes on this document
    }

    #endregion
}
