using NetHealth.EHR.Domain.Contracts;
using NetHealth.EHR.Services;
using NetHealth.Messaging;
using NetHealth.EHR.Domain;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Business.Interfaces;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Legacy.ExtensionMethods;
using NetHealth.WoundExpert.Legacy.ExtensionMethods.JSON;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Security.Admin;
using NetHealth.WoundExpert.SureScriptsMessaging;
using NetHealth.WoundExpert.SureScriptsMessaging.Business;
using NetHealth.WoundExpert.SureScriptsMessaging.Messages;
using NetHealth.WoundExpert.SureScriptsMessaging.TO;
using NetHealth.WoundExpert.TransferObjects;
using StructureMap.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DEAClassification = NetHealth.WoundExpert.Documents.DEAClassification;
using Formatting = NetHealth.WoundExpert.Common.Formatting;
using NetHealth.EHR.Domain.Models.Eprescription;
using NetHealth.Services.EPrescriptionMessages.Enums;
using NetHealth.EHR.Domain.Models;

public partial class UserControls_InboxMessage : NetHealthUserControl
{
    private int rowsPerPage = 25;
    [SetterProperty]
    public IAdvancedInsurance _advancedInsurance { get; set; }
    [SetterProperty]
    public IVisit _visit { get; set; }
    [SetterProperty]
    public IFacilityService _facilityService { get; set; }
    [SetterProperty]
    public ICodeTableService _codeTableService { get; set; }
    [SetterProperty]
    public IInboxMessagingService _inboxMessagingService { get; set; }
    public enum InboxErrorResponseType
    {
        [Description("Call Pharmacy")]
        CallPharmacy = 0,
        [Description("Print Prescription")]
        PrintPrescription = 1
    }

    #region Properties

    public int? MessageTypeFilter
    {
        get { return (int?)ViewState["MessageTypeFilter"]; }
        set { ViewState["MessageTypeFilter"] = value; }
    }

    public bool? CompletedFilter
    {
        get { return (bool?)ViewState["CompletedFilter"]; }
        set { ViewState["CompletedFilter"] = value; }
    }

    public bool? ReadFilter
    {
        get { return (bool?)ViewState["ReadFilter"]; }
        set { ViewState["ReadFilter"] = value; }
    }

    public int? UserIDFilter
    {
        get { return (int?)ViewState["UserIDFilter"]; }
        set { ViewState["UserIDFilter"] = value; }
    }

    public int? PatientIDFilter
    {
        get { return (int?)ViewState["PatientIDFilter"]; }
        set { ViewState["PatientIDFilter"] = value; }
    }

    public DateTime? StartDateFilter
    {
        get { return (DateTime?)ViewState["StartDateFilter"]; }
        set { ViewState["StartDateFilter"] = value; }
    }

    public DateTime? EndDateFilter
    {
        get { return (DateTime?)ViewState["EndDateFilter"]; }
        set { ViewState["EndDateFilter"] = value; }
    }

    public int? FacilityID
    {
        get { return (int?)ViewState["FacilityID"]; }
        set { ViewState["FacilityID"] = value; }
    }

    public int UserID
    {
        get { return (int)ViewState["UserID"]; }
        set { ViewState["UserID"] = value; }
    }


    public string UserDirectEmail
    {
        get { return (string)ViewState["UserDirectEmail"]; }
        set { ViewState["UserDirectEmail"] = value; }
    }

    public bool IsAdminView
    {
        get { return (bool)(ViewState["IsAdminView"] ?? false); }
        set { ViewState["IsAdminView"] = value; }
    }

    public bool Archived
    {
        get { return (bool)(ViewState["Archived"] ?? false); }
        set { ViewState["Archived"] = value; }
    }

    public int PageIndex
    {
        get { return (int)(ViewState["PageIndex"] ?? 0); }
        set { ViewState["PageIndex"] = value; }
    }

    public bool SentView
    {
        get { return (bool)(ViewState["SentView"] ?? false); }
        set { ViewState["SentView"] = value; }
    }

    public bool Assigned
    {
        get { return (bool)(ViewState["Assigned"] ?? false); }
        set { ViewState["Assigned"] = value; }
    }

    public int? RecipientIDFilter
    {
        get { return (int?)(ViewState["RecipientIDFilter"]); }
        set { ViewState["RecipientIDFilter"] = value; }
    }

    public IInboxMessageMedicationService InboxMessageMedicationService { get; set; }

    public bool PatientPortal = false;

    [SetterProperty]
    public IePrescriptionService _ePrescriptionService { get; set; }

    [SetterProperty]
    public IFileService FileService { get; set; }
    [SetterProperty]
    public ISureScriptsLegacyConversion _sureScriptsLegacyConversion { get; set; }

    [SetterProperty]
    public IPhysicianService _physicianService { get; set; }
    [SetterProperty]
    public IPharmacyService _pharmacyService { get; set; }

    [SetterProperty]
    public IMedicationService MedicationService { get; set; }
    [SetterProperty]
    public IImageUrlService _ImageUrlService { get; set; }
    [SetterProperty]
    public ISignatureService _signatureService { get; set; }
    [SetterProperty]
    public IDocumentLibraryService _documentLibraryService { get; set; }
    [SetterProperty]
    public IEpcsService _epcsService { get; set; }
    [SetterProperty]
    public ILoggingService _loggingService { get; set; }

    [SetterProperty]
    public IMedicationUIService MedicationUIService { get; set; }
    #endregion Properties

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            var eprescribeUsers = GetEPrescribeUsers().Where(physician => physician.PhysicianUserID.HasValue);
            //bind list of physicians for reassign box
            ddlReassignTo.DataSource = eprescribeUsers;
            ddlReassignTo.DataValueField = "PhysicianUserID";
            ddlReassignTo.DataTextField = "FormalName";
            ddlReassignTo.DataBind();

            ddlMoveMessageTo.DataSource = eprescribeUsers;
            ddlMoveMessageTo.DataValueField = "PhysicianUserID";
            ddlMoveMessageTo.DataTextField = "FormalName";
            ddlMoveMessageTo.DataBind();

            ddlMoveMessageTo.Items.Insert(0, new ListItem());
            ddlMoveMessageTo.Items.Insert(1, new ListItem { Text = (Archived) ? "Active" : "Archive", Value = "-1" });

            lnkSettings.Visible = !PatientPortal;

            if (IsAdminView)
            {
                sent.Visible = false;
                assigned.Visible = false;
            }

            if (PatientPortal)
            {
                assigned.Visible = false;
            }

            if (CurrentFacility.Settings.IsRedoc)
            {
                assigned.Visible = false;
            }
        }

        GenerateClientScript();
    }

    private void GenerateClientScript()
    {
        Page.ClientScript.RegisterClientScriptInclude("Inbox", this.ResolveUrl("~/include/Inbox.js"));

        StringBuilder sbSetVars = new StringBuilder();
        sbSetVars.AppendLine("AJAXGetReassignmentTrailURL = '" + ResolveUrl("~/Inbox/AJAXReassignmentTrailGet.aspx") + "';");
        sbSetVars.AppendLine("SECURITY_FOLDER_URL = '" + ResolveUrl("~/Security") + "';\n");//give right URL later
        sbSetVars.AppendLine("BTNCHANGETAB = '" + btnChangeTab.UniqueID + "';");
        sbSetVars.AppendLine("BTNARCHIVE = '" + btnArchive.UniqueID + "';");
        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setJavascriptVars", sbSetVars.ToString(), true);
    }

    protected void btnChangeTab_Click(object sender, EventArgs e)
    {
        Archived = hdnCurrentTab.Value.Equals("tabInboxArchivedMessages") ? true : false;
        SentView = hdnCurrentTab.Value.Equals("tabInboxSentMessages") ? true : false;
        Assigned = hdnCurrentTab.Value.Equals("tabInboxAssignedMessages") ? true : false;
        //update the drop down for moving messages
        ddlMoveMessageTo.Items.RemoveAt(1);
        ddlMoveMessageTo.Items.Insert(1, new ListItem { Text = (Archived) ? "Active" : "Archive", Value = "-1" });

        //set visibility of archived command button
        //btnArchive.Visible = !Archived;
        Search();
    }

    protected void NextPage_Click(object sender, EventArgs e)
    {
        PageIndex++;
        BindSearchResults(true);
    }

    protected void PrevPage_Click(object sender, EventArgs e)
    {
        PageIndex--;
        BindSearchResults(true);
    }

    public void Search()
    {
        PageIndex = 0;
        BindSearchResults(true);
    }

    private void BindSearchResults(bool ClearEdit)
    {
        //bool archivedMessages = (hdnCurrentTab.Value.Equals("tabInboxArchivedMessages")) ? true : false;
        InboxMessageGeneral searchCriteria = new InboxMessageGeneral
        {
            MessageType = (InboxMessageType?)MessageTypeFilter,
            Completed = CompletedFilter,
            Read = ReadFilter,
            UserID = UserIDFilter,
            PatientID = PatientIDFilter,
            FacilityID = (this.IsAdminView) ? FacilityID : null,
            Archived = Archived,
            Assigned = Assigned,
            RecipientID = RecipientIDFilter
        };
        SearchResults<IInboxMessage> messages = new SearchResults<IInboxMessage>(rowsPerPage, PageIndex);

        UserDirectEmail = CurrentUser.DirectEmailAddress;

        if (SentView)
            messages = Inbox.InboxSentMessagesSearch(searchCriteria, UserID, StartDateFilter, EndDateFilter, PageIndex, rowsPerPage);
        else
            messages = Inbox.InboxMessageSearch(searchCriteria, UserID, StartDateFilter, EndDateFilter, PageIndex, rowsPerPage);

        if (ClearEdit)
            dlSearchResults.EditItemIndex = -1;


        //Active and assigned unread message count
        int activeCount = Inbox.GetUserUnreadActiveMessageCount(this.CurrentUser.UserID.Value, this.CurrentFacility.FacilityID);
        int assignedCount = Inbox.GetUserUnreadAssignedMessageCount(this.CurrentUser.UserID.Value, this.CurrentFacility.FacilityID);
        if (activeCount > 0)
        {
            lblActive.Text = "Active(" + activeCount.ToString() + ")";
        }
        else
        {
            lblActive.Text = "Active";
        }

        if (assignedCount > 0)
        {
            lblAssigned.Text = "Assigned(" + assignedCount.ToString() + ")";
        }
        else
        {
            lblAssigned.Text = "Assigned";
        }


        if (messages.Items.Count == 0)
        {
            divActiveNoResults.Visible = true;
            divCommandButtonRow.Visible = false;
            dlSearchResults.Visible = false;
            lblPageCount.Visible = false;
            tblHeaderPager.Visible = false;
            tblFooterPager.Visible = false;

            //if you dont databind here even though there are no items it really screws up the view state in certain situations
            dlSearchResults.DataBind();
        }
        else
        {
            divActiveNoResults.Visible = false;
            dlSearchResults.Visible = true;
            tblHeaderPager.Visible = true;
            tblFooterPager.Visible = true;
            // Show command buttons when messages exist but we are not in Sent view
            divCommandButtonRow.Visible = !SentView;

            dlSearchResults.DataSource = messages.Items;
            dlSearchResults.DataBind();
            lblPageCount.Visible = true;
            lblPageCount.Text = "Page " + messages.CurrentPage + " of " + messages.TotalPages;

            lnkPreviousPageHeader.Visible = !messages.FirstPage;
            lnkPreviousPageFooter.Visible = !messages.FirstPage;
            lnkNextPageHeader.Visible = !messages.LastPage;
            lnkNextPageFooter.Visible = !messages.LastPage;

        }

    }

    protected void rptMedicationRequested_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        var item = (MedicationSegment)e.Item.DataItem;

        ((Label)e.Item.FindControl("lblMedicationRequestedName")).Text = item.DrugDescription;
        ((Label)e.Item.FindControl("lblMedicationRequestedNote")).Text = item.Note;

        DisplayDrugUseEvaluation(e, item.DrugUseEvaluations);
    }

    protected void rptDrugUseEvaluation_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        var item = (DrugUseEvaluationSegment)e.Item.DataItem;

        ((Label)e.Item.FindControl("lblServiceReasonCode")).Text = item.ServiceReasonCode.HasValue ? item.ServiceReasonCode.Value.ToString() : string.Empty;
        ((Label)e.Item.FindControl("lblProfessionalServiceCode")).Text = item.ProfessionalServiceCode;
        ((Label)e.Item.FindControl("lblCoAgentCodeDescription")).Text = item.CoAgentCode.Description;
        ((Label)e.Item.FindControl("lblClinicalSignificanceCode")).Text = item.ClinicalSignificanceCode;
        ((Label)e.Item.FindControl("lblAcknowledgementReason")).Text = item.AcknowledgementReason;
    }

    protected async void dlSearchResults_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            //if we are in a non-facility administrators inbox (i.e. a physicians inbox) then hide the "to" filter
            if (!IsAdminView)
            {
                e.Item.Controls[1].Controls[0].FindControl("TableHeaderCell2").Visible = false;
                if (SentView)
                    ((TableHeaderCell)e.Item.Controls[1].Controls[0].FindControl("TableHeaderCell3")).Text = "To";
                else
                    ((TableHeaderCell)e.Item.Controls[1].Controls[0].FindControl("TableHeaderCell3")).Text = "From";
            }
        }
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            IInboxMessage data = (IInboxMessage)e.Item.DataItem;
            TableRow activeRow = (TableRow)e.Item.Controls[1].Controls[0];

            Label _lblDateReceived = (Label)activeRow.FindControl("lblMessageDateReceived");
            TableCell _tcToCell = (TableCell)activeRow.FindControl("TableCell2");
            Label _lblToName = (Label)activeRow.FindControl("lblMessageToName");
            Label _lblStatus = (Label)activeRow.FindControl("lblMessageStatus");
            LinkButton _lnkEdit = (LinkButton)activeRow.FindControl("lnkEdit");
            HiddenField _hfInboxMessageID = (HiddenField)activeRow.FindControl("hfInboxMessageID");
            CheckBox _cbRowSelected = (CheckBox)activeRow.FindControl("cbRowSelected");
            Label _lblRowCheckBox = (Label)activeRow.FindControl("lblRowCheckBox");

            //Handle Blank subject
            if (!data.MessageSubject.HasValue())
            {
                _lnkEdit.Text = "(No Subject)";
                _lnkEdit.Style["font-style"] = "italic";
            }
            else
                _lnkEdit.Text = data.MessageSubject;

            _lblRowCheckBox.Text = data.MessageSubject;  //WAVE accessibility

            if (SentView)
                _cbRowSelected.Checked = _cbRowSelected.Enabled = false;

            _hfInboxMessageID.Value = data.InboxMessageID.Value.EncryptForQueryString();

            _lblDateReceived.Text = data.DateReceived.Value.ToString("MM/dd/yyyy " + SessionManager.TimeDisplayFormat);
            if (!IsAdminView)
                _tcToCell.Visible = false;
            else if (data.UserID.HasValue)
                _lblToName.Text = Users.GetUser(data.UserID.Value).FormalName;

            if (!data.Completed.HasValue)
                _lblStatus.Text = "";

            if (SentView)
            {
                ((CheckBox)activeRow.FindControl("cbRowSelected")).Visible = false;
                if (data.DirectMessageID.HasValue())
                {
                    var values = new List<string> { "pending", "sent", "confirmed", "accepted" };
                    if (!data.SESMessageStatus.HasValue() || values.Contains(data.SESMessageStatus, StringComparer.OrdinalIgnoreCase))
                    {
                        _lblStatus.Text = data.SESMessageStatus;
                    }
                    else
                    {
                        _lblStatus.Text = "Error";
                    }
                }
                else
                {
                    _lblStatus.Text = !data.Read.Value ? "Unread" : "Read";
                }
            }
            else
            {
                if (!data.Read.Value) _lnkEdit.Attributes["Style"] = _lnkEdit.Attributes["Style"] + "font-weight: bold;";
            }


            //figure out unreassignable
            if (data.MessageType.HasValue && data.MessageType.Value == InboxMessageType.SureScriptsRefillRequest)
            {
                //Always completed or pending for refill requests
                if (data.Completed == true)
                    _lblStatus.Text = "Completed";
                else
                    _lblStatus.Text = "Pending";

                //if this is a refill, and there is no patient ID, then you cant reassign the message.
                if (!data.PatientID.HasValue)
                {
                    ((HiddenField)activeRow.FindControl("hfUnreassignable")).Value = "1";
                }
            }
            else if (data.MessageType.HasValue && data.MessageType.Value == InboxMessageType.SureScriptsError)
            {
            }
            else if (data.MessageType.HasValue && data.MessageType.Value == InboxMessageType.AmendmentMessage)
            {
                if (data.Completed == true)
                    _lblStatus.Text = "Completed";
                else
                    _lblStatus.Text = "Pending";
            }
            else
            {
                if (data.Completed == true)
                    _lblStatus.Text = "Replied";
            }
        }
        if (e.Item.ItemType == ListItemType.EditItem)
        {
            IInboxMessage data = (IInboxMessage)e.Item.DataItem;
            TableRow activeRow = (TableRow)e.Item.Controls[1].Controls[0];

            Label _lblDateReceived = (Label)activeRow.FindControl("lblMessageDateReceived");
            TableCell _tcToCell = (TableCell)activeRow.FindControl("TableHeaderCell2");
            Label _lblToName = (Label)activeRow.FindControl("lblMessageToName");
            Label _lblStatus = (Label)activeRow.FindControl("lblMessageStatus");
            TableRow _trViewAttachment = (TableRow)activeRow.FindControl("trViewAttachment");
            HyperLink _lnkAttachment = (HyperLink)activeRow.FindControl("lnkAttachment");
            HyperLink _lnkReply = (HyperLink)activeRow.FindControl("lnkReply");
            HyperLink _lnkForward = (HyperLink)activeRow.FindControl("lnkForward");
            HyperLink _lnkPrint = (HyperLink)activeRow.FindControl("lnkPrint");
            HiddenField _hfFromUserID = (HiddenField)activeRow.FindControl("hfFromUserID");
            Label _lblCompletedDescription = (Label)activeRow.FindControl("lblCompletedDescription");
            HiddenField _hfInboxMessageID = (HiddenField)activeRow.FindControl("hfInboxMessageID");
            HiddenField _hfDirectMessageID = (HiddenField)activeRow.FindControl("hfDirectMessageID");
            Label _lblMessageText = (Label)activeRow.FindControl("lblMessageText");
            CheckBox _cbRowSelected = (CheckBox)activeRow.FindControl("cbRowSelected");
            Literal _litDirectAttachments = (Literal)activeRow.FindControl("litDirectAttachments");
            Literal _litPatientInfo = (Literal)activeRow.FindControl("litPatientInformation");
            TableRow _trPatientInformation = (TableRow)activeRow.FindControl("trPatientInformation");
            Label _lblRowCheckBox = (Label)activeRow.FindControl("lblRowCheckBox");
            Label _lblSubject = (Label)activeRow.FindControl("lblSubject");
            Label _lblPatientFacility = (Label)activeRow.FindControl("lblPatientFacility");

            if (SentView)
            {
                //Hiding move to archive checkbox, associate with patient/edit link, and add to patient log for sent view (CR4289)
                ((CheckBox)activeRow.FindControl("cbRowSelected")).Visible = false;
                ((TableRow)activeRow.FindControl("trAssociateWithPatient")).Visible = false;
                ((TableRow)activeRow.FindControl("trAssociatedPatient")).Visible = false;
                ((TableRow)activeRow.FindControl("trAddToPatientCommunicationLog")).Visible = false;
            }
            else
            {
                ApplyAssociatedPatient(data, activeRow);
            }

            if (IsAdminView)
            {
                ((TableRow)activeRow.FindControl("trAddToPatientCommunicationLog")).Visible = false;
            }

            //Hiding associate with patient option for system messages
            if (data.FromUserID == -10)
            {
                ((TableRow)activeRow.FindControl("trAssociateWithPatient")).Visible = false;
                ((TableRow)activeRow.FindControl("trAssociatedPatient")).Visible = false;
            }


            _lblRowCheckBox.Text = data.MessageSubject;  //WAVE accessibility

            //Handle Blank subject
            if (!data.MessageSubject.HasValue())
            {
                _lblSubject.Text = "(No Subject)";
                _lblSubject.Style["font-style"] = "italic";
            }
            else
                _lblSubject.Text = data.MessageSubject;

            if (data.InboxMessageID == -1)
                _cbRowSelected.Checked = _cbRowSelected.Enabled = false;

            _hfInboxMessageID.Value = data.InboxMessageID.Value.EncryptForQueryString();


            if (data.AttachmentFileName.HasValue())
            {
                _trViewAttachment.Visible = true;
                _lnkAttachment.Attributes["onclick"] = $"openAttachment('{data.AttachmentFileName}', '{data.FromFacilityID.Value.EncryptForQueryString()}')";
                _lnkAttachment.NavigateUrl = "javascript:void(null);";
            }
            else
                _trViewAttachment.Visible = false;

            // Handle Direct message attachments
            if (data.DirectMessageID.HasValue())
            {
                var attachments = Inbox.GetDirectAttachmentInfo(data.InboxMessageID);
                if (attachments.Count > 0)
                {
                    _trViewAttachment.Visible = true;
                    _lnkAttachment.Visible = false;
                    StringBuilder attachmentContent = new StringBuilder();

                    string attachmentDirectEmail;
                    if (string.IsNullOrWhiteSpace(data.ToDirectEmail) && !string.IsNullOrWhiteSpace(CurrentUser.DirectEmailAddress))
                    {
                        attachmentDirectEmail = CurrentUser.DirectEmailAddress.EncryptForQueryString();
                    }
                    else
                    {
                        attachmentDirectEmail = data.ToDirectEmail.EncryptForQueryString();
                    }

                    foreach (var attachment in attachments)
                    {
                        if (attachment.IsCDACCR)
                        {
                            attachmentContent.AppendFormat("<a href='javascript:void(null);' onclick=\"CreateFullScreenModal('{0}', 'wndAttachment');return false;\"><img alt='View Attachmant' src='{1}' style='vertical-align:bottom;'/>{2}</a>{3}"
                              , ResolveUrl(string.Format("~/ReferralSummary/ViewSummaryFromAttachment?encDirectMessageID={0}&index={1}&format={2}&toDirectEmail={3}", attachment.SESMessageUID.EncryptForQueryString(), attachment.AttachmentIndex, attachment.Format, attachmentDirectEmail))
                              , ResolveUrl("~/images/icn_print.gif")
                              , attachment.Filename ?? "View Attachment"
                              , attachment.AttachmentIndex != attachments.Count - 1 ? "<br/>" : string.Empty);
                        }
                        else
                        {
                            attachmentContent.AppendFormat("<a href='javascript:void(null);' onclick=\"CreateFullScreenModal('{0}', 'wndAttachment');return false;\"><img alt='View Attachmant' src='{1}' style='vertical-align:bottom;'/>{2}</a>{3}"
                                , ResolveUrl(string.Format("~/Inbox/ViewAttachment?encID={0}&index={1}&addr={2}", attachment.SESMessageUID.EncryptForQueryString(), attachment.AttachmentIndex, attachmentDirectEmail))
                                , ResolveUrl("~/images/icn_print.gif")
                                , attachment.Filename ?? "View Attachment"
                                , attachment.AttachmentIndex != attachments.Count - 1 ? "<br/>" : string.Empty);
                        }
                    }
                    _litDirectAttachments.Text = attachmentContent.ToString();
                }
            }
            else if (data is InboxAmbulatorySummaryMessage)
            {
                var inboxMessageAmbulatorySummaryAttachments = new InboxMessageAmbulatorySummaryAttachments();
                var attachments = await inboxMessageAmbulatorySummaryAttachments.GetAttachments(data.InboxMessageID.Value);

                if (attachments.Count > 0)
                {
                    _trViewAttachment.Visible = true;
                    _lnkAttachment.Visible = false;
                    StringBuilder attachmentContent = new StringBuilder();
                    foreach (var attachment in attachments)
                    {
                        if (attachment.IsCDACCR)
                        {
                            attachmentContent.AppendFormat("<a href='javascript:void(null);' onclick=\"CreateFullScreenModal('{0}', 'wndAttachment');return false;\"><img alt='View Attachmant' src='{1}' style='vertical-align:bottom;'/>{2}</a>{3}"
                              , ResolveUrl(string.Format("~/AmbulatorySummaryAttachment/ViewAttachment?facilityOverride={0}&encPatientId={1}&file={2}", data.FromFacilityID.Value.EncryptForQueryString(), data.PatientID.EncryptForQueryString(), attachment.FileName))
                              , ResolveUrl("~/images/icn_print.gif")
                              , attachment.DisplayFileName ?? "cda.xml"
                              , attachment.AttachmentIndex != attachments.Count - 1 ? "<br/>" : string.Empty);
                        }
                        else
                        {
                            attachmentContent.Append($"<a href='javascript:void(null);' onclick=\"openAttachment('{attachment.FileName}', '{data.FromFacilityID.Value.EncryptForQueryString()}');return false;\"><img alt='View Attachment' src='" +
                                $"{ResolveUrl("~/images/icn_print.gif")}' style='vertical-align:bottom;'/>{(attachment.DisplayFileName ?? "cda.html")}</a>{(attachment.AttachmentIndex != attachments.Count - 1 ? "<br/>" : string.Empty)}");
                        }
                    }
                    _litDirectAttachments.Text = attachmentContent.ToString();
                }
            }

            //populate the message body
            _lblMessageText.Text = Regex.Replace(data.MessageText, "&lt;[a-zA-Z0-9/]+&gt;", "");

            _lblDateReceived.Text = data.DateReceived.Value.ToString("MM/dd/yyyy " + SessionManager.TimeDisplayFormat);
            if (!IsAdminView)
                _tcToCell.Visible = false;
            else if (data.UserID.HasValue)
                _lblToName.Text = Users.GetUser(data.UserID.Value).FormalName;

            if (!data.Completed.HasValue)
                _lblStatus.Text = "";

            //build reassignment note
            if (data.LastReassignedByUserID.HasValue)
            {
                activeRow.FindControl("trInboxEditReassignmentTrail").Visible = true;
                StringBuilder sb = new StringBuilder("Note from ");
                sb.Append(data.LastReassignedFromName);
                if (data.LastReassignedDate.HasValue) sb.AppendFormat("({0})", data.LastReassignedDate.Value.ToShortDateString());
                sb.Append(": ");
                sb.Append(data.LastReassignmentNote);
                ((Label)activeRow.FindControl("lblReassignmentNote")).Text = sb.ToString();
                ((HtmlAnchor)activeRow.FindControl("lnkGetFullReassignmentTrail")).Attributes["onclick"] = "getFullReassignmentTrail(" + data.InboxMessageID + "); return false;";
            }

            //'E-Prescribe error message message type
            if (data.MessageType.HasValue && data.MessageType.Value == InboxMessageType.SureScriptsError)
            {
                //CR4100 Error message updates
                if (IsAdminView)
                {
                    ((TableRow)activeRow.FindControl("trAssociateWithPatient")).Visible = false;
                    ((TableRow)activeRow.FindControl("trAssociatedPatient")).Visible = false;
                    ((TableRow)activeRow.FindControl("trAddToPatientCommunicationLog")).Visible = false;
                    ((Label)activeRow.FindControl("lblErrorResponseLabel")).Visible = false;
                    ((DropDownList)activeRow.FindControl("ddlErrorResponse")).Visible = false;
                    activeRow.FindControl("btnErrorResponseSubmit").Visible = false;
                }

                ((TableRow)activeRow.FindControl("trInboxErrorResponseRow")).Attributes.CssStyle["display"] = "";
                activeRow.FindControl("btnSave").Visible = false;
                buildErrorForm(activeRow, data);
            }
            //E-Prescribe refill request message type
            else if (data.MessageType.HasValue && data.MessageType.Value == InboxMessageType.SureScriptsRefillRequest ||
                data.MessageType.HasValue && data.MessageType.Value == InboxMessageType.RxRenewalRequest)
            {
                //CR4100 Pending Rill Request updates
                if (IsAdminView)
                {
                    ((HtmlTableRow)activeRow.FindControl("trResponse")).Visible = false;
                    ((HtmlTableRow)activeRow.FindControl("trResponseDenialReasonRow")).Visible = false;
                    ((HtmlTableRow)activeRow.FindControl("trResponseFillsRow")).Visible = false;
                    ((HtmlTableRow)activeRow.FindControl("trLblNoteToPharmacy")).Visible = false;
                    ((HtmlTableRow)activeRow.FindControl("trTxtNoteToPharmacy")).Visible = false;
                    ((ImageButton)activeRow.FindControl("btnSave")).Visible = false;
                    ((ImageButton)activeRow.FindControl("btnSave")).Enabled = false;
                }

                //Always completed or pending for refill requests
                if (data.Completed == true)
                {
                    _lblStatus.Text = "Completed";
                    if (data.DateCompleted.HasValue)
                    {
                        string timeFormatString = SessionManager.TwentyFourHourTime ? "HH:mm:ss" : "h:mm:ss tt";
                        _lblCompletedDescription.Text = string.Format("Request was completed on {0} at {1}"
                            , data.DateCompleted.ToShortDateString(), data.DateCompleted.Value.ToString(timeFormatString));
                    }
                }
                else
                    _lblStatus.Text = "Pending";

                //if this is a refill, and there is no patient ID, then you cant reassign the message.
                if (!data.PatientID.HasValue)
                {
                    ((HiddenField)activeRow.FindControl("hfUnreassignable")).Value = "1";
                }

                
                buildRenewalResponseForm_V61(activeRow, data);
               
            }
            else if (data.MessageType.HasValue && data.MessageType.Value == InboxMessageType.AmendmentMessage)
            {
                InboxAmendmentMessage message = (InboxAmendmentMessage)data;
                //Load the amendment message details
                _inboxMessagingService.LoadAmmendmentMessage(message);
                ((TableRow)activeRow.FindControl("trInboxAmendmentMessageResponseRow")).Attributes.CssStyle["display"] = "";
                //build the amendment response piece
                if (message.Completed == true)
                {
                    _lblStatus.Text = "Completed";
                    ((HtmlGenericControl)activeRow.FindControl("divCompletionInformation")).InnerText = string.Format("Request {0} by {1} on {2}. {3}: {4}"
                        , (message.Status == AmendmentMessageStatus.Approved) ? "approved" : "denied"
                        , Users.GetUser(message.CompletedByID.Value).FormalName
                        , message.DateCompleted.Value.ToString("MM/dd/yyyy " + SessionManager.TimeDisplayFormat)
                        , (message.Status == AmendmentMessageStatus.Approved) ? "Approval Action" : "Denial Reason"
                        , message.Reason);

                    ((RadioButtonList)activeRow.FindControl("rblAmendmentApprove")).Visible = false;
                    ((TextBox)activeRow.FindControl("txtAmendmentDenialReason")).Visible = false;
                    activeRow.FindControl("btnSave").Visible = false;
                }
                else
                {
                    _lblStatus.Text = "Pending";
                }

                _lnkPrint.Visible = true;
                _lnkPrint.Attributes["onclick"] = String.Format("CreateFakeFullScreenModal('{0}{1}', 'PrintMessage');"
                    , ResolveUrl("~/Inbox/Print?id=" + data.InboxMessageID.EncryptForQueryString())
                    , (data.InboxMessageID == -1 && data.DirectMessageID.HasValue()) ? "&uid=" + data.DirectMessageID.EncryptForQueryString() : string.Empty);

                if (data.FromUserID.HasValue)
                {
                    _lnkReply.Visible = true;
                    _lnkForward.Visible = true;
                    _hfFromUserID.Value = determineTrueFromUserID(data.FromUserID.Value, data.PatientID).EncryptForQueryString();
                }

                if (data.PatientID.HasValue)
                {
                    var patDoc = NetHealth.WoundExpert.Business.Patient.GetPatientDetails(data.PatientID.Value);
                    string patInfo = "<strong>Patient:</strong> " + patDoc.LastName + ", " + patDoc.FirstName + " " + patDoc.MiddleName;

                    if (patDoc.DOB.HasValue)
                        patInfo += " - " + patDoc.DOB.Value.ToShortDateString();

                    _litPatientInfo.Text = patInfo;

                    if (patDoc.FacilityID.Value != CurrentFacility.FacilityID)
                    {
                        ((TableRow)activeRow.FindControl("trInboxAmendmentMessageResponseRow")).Attributes.CssStyle["display"] = "none";
                        ((TableRow)activeRow.FindControl("trInboxEditButtonRow")).Attributes.CssStyle["display"] = "none";
                        ((TableRow)activeRow.FindControl("trInboxAmendmentMessageErrorRow")).Attributes.CssStyle["display"] = "";
                        var otherfacInfo = _facilityService.GetFacility(patDoc.FacilityID.Value);
                        _lblPatientFacility.Text = otherfacInfo.FacilityAlias;
                    }
                }
                else
                {
                    _trPatientInformation.Visible = false;
                }
            }
            else if (data.MessageType.HasValue && data.MessageType == InboxMessageType.PatientPortalUpdate)
            {
                StringBuilder attachmentContent = new StringBuilder();
                _lnkReply.Visible = false;
                _lnkForward.Visible = false;
                _lnkPrint.Visible = false;
                ((TableRow)activeRow.FindControl("trInboxErrorResponseRow")).Attributes.CssStyle["display"] = "none";
                activeRow.FindControl("btnSave").Visible = false;

                var patDoc = NetHealth.WoundExpert.Business.Patient.GetPatientDetails(data.PatientID.Value);
                string patInfo = "<strong>Patient:</strong> " + patDoc.LastName + ", " + patDoc.FirstName + " " + patDoc.MiddleName;

                if (patDoc.DOB.HasValue)
                    patInfo += " - " + patDoc.DOB.Value.ToShortDateString();

                _litPatientInfo.Text = patInfo;

                _trViewAttachment.Visible = true;
                _lnkAttachment.Visible = false;

                if (data.Completed.Value)
                {
                    _litDirectAttachments.Text = "Updates have been processed";
                }
                else
                {
                    attachmentContent.AppendFormat("<a href='javascript:void(null);' onclick=\"CreateFullScreenModal('{0}', 'wndAttachment');return false;\"><img alt='View Updates' src='{1}' style='vertical-align:bottom;'/>{2}</a>"
                     , ResolveUrl(string.Format("~/PatientPortal/GetPatientPortalCDA?encPatientID={0}&encMessageID={1}", data.PatientID.EncryptForQueryString(), data.InboxMessageID.EncryptForQueryString()))
                     , ResolveUrl("~/images/icn_print.gif")
                     , "View Updates");

                    _litDirectAttachments.Text = attachmentContent.ToString();

                }
            }
            else if (data.MessageType.HasValue && data.MessageType.Value == InboxMessageType.CancelledRx)
            {
                var signatureEditor = (IElectronicSignatureEditor)activeRow.FindControl("signatureEditor");
                var lblRxCancelAckWarning = activeRow.FindControl("lblRxCancelAckWarning");

                if (!IsAdminView)
                {
                    ((HtmlTableRow)activeRow.FindControl("trElectronicSignatures")).Visible = true;
                    activeRow.FindControl("btnCancelSignatureSubmit").Visible = true;
                    if (lblRxCancelAckWarning != null)
                    {
                        lblRxCancelAckWarning.Visible = true;
                    }
                }

                ((TableRow)activeRow.FindControl("trInboxEditCancelRxResponseRow")).Visible = true;
                activeRow.FindControl("btnSave").Visible = false;
                activeRow.FindControl("trRefillResponseValidation").Visible = false;
                ((TableRow)activeRow.FindControl("trAssociateWithPatient")).Visible = false;
                ((TableRow)activeRow.FindControl("trPatientInformation")).Visible = false;
                ((TableRow)activeRow.FindControl("trAssociatedPatient")).Visible = false;
                ((TableRow)activeRow.FindControl("trAddToPatientCommunicationLog")).Visible = false;
                activeRow.FindControl("trMedicationRequested").Visible = false;


                BuildCancelAcknowledgeForm(activeRow, data);
            }
            else if (data.MessageType.HasValue && data.MessageType.Value == InboxMessageType.ChangeRx)
            {
                ((TableRow)activeRow.FindControl("trInboxEditCancelRxResponseRow")).Visible = true;
                activeRow.FindControl("btnSave").Visible = false;
                activeRow.FindControl("trRefillResponseValidation").Visible = false;
                ((TableRow)activeRow.FindControl("trAssociateWithPatient")).Visible = false;
                ((TableRow)activeRow.FindControl("trPatientInformation")).Visible = false;
                ((TableRow)activeRow.FindControl("trAssociatedPatient")).Visible = false;
                ((TableRow)activeRow.FindControl("trAddToPatientCommunicationLog")).Visible = false;
                activeRow.FindControl("trInboxEditButtonRow").Visible = false;


                BuildChangeRxForm(activeRow, data);
            }
            else if (data.MessageType.HasValue && data.MessageType.Value == InboxMessageType.RxFillRequest)
            {
                activeRow.FindControl("btnSave").Visible = false;
                activeRow.FindControl("trRefillResponseValidation").Visible = false;
                ((TableRow)activeRow.FindControl("trAssociateWithPatient")).Visible = false;
                ((TableRow)activeRow.FindControl("trPatientInformation")).Visible = false;
                ((TableRow)activeRow.FindControl("trAssociatedPatient")).Visible = false;
                ((TableRow)activeRow.FindControl("trAddToPatientCommunicationLog")).Visible = false;
                activeRow.FindControl("trInboxEditButtonRow").Visible = false;

                BuildRxFillMessage(activeRow, data);
            }
            else //other message types
            {
                _lnkPrint.Visible = true;
                _lnkPrint.Attributes["onclick"] = String.Format("CreateFakeFullScreenModal('{0}{1}', 'PrintMessage');"
                    , ResolveUrl("~/Inbox/Print?id=" + data.InboxMessageID.EncryptForQueryString())
                    , (data.InboxMessageID == -1 && data.DirectMessageID.HasValue()) ? "&uid=" + data.DirectMessageID.EncryptForQueryString() : string.Empty);

                if (data.FromUserID.HasValue)
                {
                    if (data.FromUserID == -10) // Client Services user for system email
                    {
                        _lnkReply.Visible = false;
                        _lnkForward.Visible = false;
                    }
                    else
                    {
                        _lnkReply.Visible = true;
                        _lnkForward.Visible = true;
                    }
                    _hfFromUserID.Value = determineTrueFromUserID(data.FromUserID.Value, data.PatientID).EncryptForQueryString();
                }
                ((TableRow)activeRow.FindControl("trInboxErrorResponseRow")).Attributes.CssStyle["display"] = "none";
                activeRow.FindControl("btnSave").Visible = false;
                if (data.Completed == true)
                {
                    _lblStatus.Text = "Replied";
                    if (data.DateCompleted.HasValue)
                    {
                        string timeFormatString = SessionManager.TwentyFourHourTime ? "HH:mm:ss" : "h:mm:ss tt";
                        _lblCompletedDescription.Text = string.Format("Message was replied to on {0} at {1}"
                            , data.DateCompleted.ToShortDateString(), data.DateCompleted.Value.ToString(timeFormatString));
                    }
                }

                if (data.PatientID.HasValue)
                {
                    var patDoc = NetHealth.WoundExpert.Business.Patient.GetPatientDetails(data.PatientID.Value);

                    string patInfo = "<strong>Patient:</strong> " + patDoc.LastName + ", " + patDoc.FirstName + " " + patDoc.MiddleName;

                    if (patDoc.DOB.HasValue)
                        patInfo += " - " + patDoc.DOB.Value.ToShortDateString();

                    _litPatientInfo.Text = patInfo;
                }
                else
                {
                    _trPatientInformation.Visible = false;
                }
            }
        }
    }

    /// <summary>
    /// For dlSearchResults edit row - Either allow the user to apply a patient to the message, or display the associated patient.
    /// </summary>
    /// <param name="data"></param>
    /// <param name="activeRow"></param>
    private void ApplyAssociatedPatient(IInboxMessage data, TableRow activeRow)
    {
        TableRow _trAssociateWithPatient = (TableRow)activeRow.FindControl("trAssociateWithPatient");
        TableRow _trAssociatedPatient = (TableRow)activeRow.FindControl("trAssociatedPatient");
        TableRow _trAddToPatientCommunicationLog = (TableRow)activeRow.FindControl("trAddToPatientCommunicationLog");
        HiddenField hfPatientID = (HiddenField)activeRow.FindControl("hfPatientID");

        if (this.PatientPortal || data.FromName == "System")
        {
            _trAssociateWithPatient.Visible = false;
            _trAssociatedPatient.Visible = false;
            _trAddToPatientCommunicationLog.Visible = false;
            return;
        }

        DropDownList _ddlAllPatients = (DropDownList)activeRow.FindControl("ddlAssociateWithPatient");
        if (_ddlAllPatients.Items.Count == 0)
        {
            List<PatientTO> patients = new List<PatientTO>();
            string filteredAccessUserType = new WoundExpertUser(CurrentUser.UserID.Value).FilteredAccessUserType();
            if (filteredAccessUserType.HasValue())
                patients = Facility.GetFilteredPatientAccess(CurrentFacility.FacilityID, CurrentUser.UserID.Value, filteredAccessUserType);
            else
                patients = Facility.GetAllPatients(CurrentFacility.FacilityID);

            _ddlAllPatients.DataSource = from patient in patients orderby patient.FormalName select new OptionTO { Value = patient.PatientID.EncryptForQueryString(), Description = patient.FormalName };
            _ddlAllPatients.DataValueField = "Value";
            _ddlAllPatients.DataTextField = "Description";
            _ddlAllPatients.DataBind();

            _ddlAllPatients.Items.Insert(0, new ListItem("", "-1"));
            _ddlAllPatients.SelectedValue = "-1";
        }

        if (data.PatientID.HasValue)
        {
            _trAssociateWithPatient.Visible = false;
            _trAssociatedPatient.Visible = false;
            hfPatientID.Value = data.PatientID.EncryptForQueryString();
            _ddlAllPatients.SelectedValue = hfPatientID.Value;
        }
        else if (data.AssociatedPatientID.HasValue)
        {
            _trAssociateWithPatient.Style["display"] = "none";

            Label _lblAssociatedPatient = (Label)activeRow.FindControl("lblAssociatedPatient");
            PatientTO patient = Facility.GetPatient(data.AssociatedPatientID);
            _lblAssociatedPatient.Text = "<strong>Associated Patient:</strong> " + patient.FormalName;
            if (patient.DOB.HasValue)
                _lblAssociatedPatient.Text += " - " + patient.DOB.ToShortDateString();
            hfPatientID.Value = data.AssociatedPatientID.EncryptForQueryString();
            _ddlAllPatients.SelectedValue = hfPatientID.Value;
        }
        else
        {
            _trAssociatedPatient.Style["display"] = "none";
            _trAddToPatientCommunicationLog.Style["display"] = "none";
        }

        if (data.PatientCommunicationLogged.HasValue)
        {
            ((HtmlControl)activeRow.FindControl("lnkAddToPatientCommunicationLog")).Style["display"] = "none";
            var lblPatCommLogStatus = (System.Web.UI.HtmlControls.HtmlGenericControl)activeRow.FindControl("lblPatCommLogStatus");
            lblPatCommLogStatus.InnerText = "Patient Communication Logged on " + data.PatientCommunicationLogged.Value.ToShortDateString();
        }
        else
        {
            if (CurrentUser.InboxAlwaysLogPatComm)
            {
                activeRow.FindControl("lnkAddToPatientCommunicationLog").Visible = false;

                // Log Patient Communication automatically, but do it once the page loads.
                if (!string.IsNullOrWhiteSpace(hfPatientID.Value))
                {

                    string clientLogPatientCommunication = "$( document ).ready(function() { " +
                                                           "jQuery.ajax({ url: '../Inbox/LogMessageToPatientCommunicationLog', " +
                                                           "data: { encPatientID: '" + hfPatientID.Value + "', encInboxMessageID: '" + data.InboxMessageID.EncryptForQueryString() + "', Incoming: true }," +
                                                           "type: 'POST', async: false, dataType: 'json' }) " +
                                                           ".done(function (data){$('#" + _trAddToPatientCommunicationLog.ClientID + "').find('label.PatCommLogStatusLabel').html(data.message);});" +
                                                           "});";
                    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "LogPatientCommunication", clientLogPatientCommunication, true);

                }
            }
        }

        if (data.InboxMessageID == -1)
        {
            _trAssociateWithPatient.Visible = false;
            _trAddToPatientCommunicationLog.Visible = false;
        }
    }

    private string getPatientPhotoURL(string patientId, string extension, int facilityId)
    {
        var fileName = $"{patientId}.{extension}";
        var url = _ImageUrlService.GetImageHandlerUrl(fileName, WoundExpertFileType.Patient, facilityId, true);
      
        if (url == null)
        {
            url = this.ResolveUrl("~/images/avatar-empty.png");
        }

        return url;
    }

    /// <summary>
    /// Determines the true from user unique identifier.
    /// </summary>
    /// <param name="userID">The user unique identifier.</param>
    /// <param name="patientID">The patient unique identifier.</param>
    /// <returns></returns>
    private int? determineTrueFromUserID(int userID, int? patientID)
    {
        //if this isnt a patient (or auth rep) sending the message...use the userID
        if (!patientID.HasValue)
            return userID;

        return Inbox.GetUserIDForReplyMessage(patientID.Value);
    }

    private void buildErrorForm(TableRow activeRow, IInboxMessage data)
    {
        if (!data.RelatedItemID.HasValue)
            return;

        ((TableRow)activeRow.FindControl("trInboxEditErrorInformation")).Visible = true;
        SureScriptsMessage msg = null;
        SureScriptsMessageTO origMessage = null;
      
          origMessage = _ePrescriptionService.GetMessageErrorMetadata(data.RelatedItemID.Value, CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;
      
        if(origMessage== null)
         {
            var errorMessage = SureScripts.GetErrorMessage(data.RelatedItemID.Value);
            origMessage = new SureScriptsMessageTO();
            if (errorMessage.MessageID.HasValue)
                origMessage = SureScripts.GetMessage(errorMessage.MessageID.Value);
        }

        if (origMessage!= null && origMessage.PatientID.HasValue && (origMessage.VisitID.HasValue || origMessage.DateReceived.HasValue))
        {
            DropDownList ddlErrorResponse = (DropDownList)activeRow.FindControl("ddlErrorResponse");

            PrescriptionDocument prescriptionDocument = null;
            if (origMessage.VisitID.HasValue)
                prescriptionDocument = _documentLibraryService.Find<PrescriptionDocument>(origMessage.PatientID.Value, origMessage.VisitID.Value);

            //if the prescription document exists and the message compelted flag is null, this means this was a real-time error (hide error reponse row, show link to prescription document).
            if (prescriptionDocument != null && (!data.Completed.HasValue))
            {
                ((TableRow)activeRow.FindControl("trInboxErrorResponseRow")).Attributes.CssStyle["display"] = "none";
                activeRow.FindControl("spnPrescriptionLnkContainer").Visible = true;
                ((HyperLink)activeRow.FindControl("lnkPrescriptionPage")).NavigateUrl = "javascript:void(null);";
                ((HyperLink)activeRow.FindControl("lnkPrescriptionPage")).Attributes["onclick"] = "CreateFullScreenModal('" + BuildPrescriptionViewerLink(prescriptionDocument.DocumentID.Value) + "');return false;";
                ((HtmlContainerControl)activeRow.FindControl("divErrorResponseSignature")).Attributes.CssStyle["display"] = "none";
            }
            else
            {
                activeRow.FindControl("spnPrescriptionLnkContainer").Visible = false;
            }

            //if this is a non-realtime esrror, bind response dropdown
            if (data.Completed.HasValue)
            {
                ddlErrorResponse.DataSource = (new InboxErrorResponseType()).ToBindableList();
                ddlErrorResponse.DataTextField = "Text";
                ddlErrorResponse.DataValueField = "Value";
                ddlErrorResponse.DataBind();

                if (data.Completed.Value == true)
                {
                    ddlErrorResponse.Enabled = false;
                    if (data.ResponseItemID.HasValue)
                    {
                        //if compelted via prescription document, show link to it
                        if (data.ResponseItemID == (int)InboxErrorResponseType.PrintPrescription)
                        {
                            if (prescriptionDocument == null)
                                prescriptionDocument = _documentLibraryService.Find<PrescriptionDocument>(origMessage.PatientID.Value, data.DateCompleted.Value.Date, data.DateCompleted.Value.Date.AddDays(1));
                            if (prescriptionDocument != null)
                            {
                                activeRow.FindControl("spnPrescriptionLnkContainer").Visible = true;
                                ((HyperLink)activeRow.FindControl("lnkPrescriptionPage")).NavigateUrl = "javascript:void(null);";
                                ((HyperLink)activeRow.FindControl("lnkPrescriptionPage")).Attributes["onclick"] = "CreateFullScreenModal('" + BuildPrescriptionViewerLink(prescriptionDocument.DocumentID.Value) + "');return false;";
                            }
                        }

                        InboxErrorResponseType response = (InboxErrorResponseType)data.ResponseItemID.Value;
                        ddlErrorResponse.Items.FindByValue(response.ToString()).Selected = true;
                        activeRow.FindControl("btnErrorResponseSubmit").Visible = false;
                    }
                }
                else
                {
                    //Setup eSign
                    ((HtmlContainerControl)activeRow.FindControl("divErrorResponseSignature")).Attributes.CssStyle["display"] = String.Empty;
                    TextBox _txtUserName = (TextBox)activeRow.FindControl("txtErrorResponseUserName");
                    TextBox _txtPassword = (TextBox)activeRow.FindControl("txtErrorResponsePassword");
                    StringBuilder eSignScript = new StringBuilder();

                    eSignScript.AppendLine("eSigUserNameTxtBoxID = '" + _txtUserName.ClientID + "';");
                    eSignScript.AppendLine("eSigPasswordTxtBoxID = '" + _txtPassword.ClientID + "';");

                    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "eSignScript", eSignScript.ToString(), true);
                }
            }
        }
        else
        {
            ((HyperLink)activeRow.FindControl("lnkPrescriptionPage")).Visible = false;
            ((TableRow)activeRow.FindControl("trInboxErrorResponseRow")).Attributes.CssStyle["display"] = "none";
        }

        //Add reference information about patient/medication that the error is reffering to
        //get patient picture info
        if (origMessage != null && origMessage.PatientID.HasValue)
        {
            var patient = NetHealth.WoundExpert.Business.Patient.GetPatientDetails(origMessage.PatientID.Value);

            if (patient.FacilityID == CurrentFacility.FacilityID)
            {
                HyperLink _lnkPatientNameDetails = (HyperLink)activeRow.FindControl("lnkErrorPatientNameDetails");
                _lnkPatientNameDetails.Text = patient.LastName + ", " + patient.FirstName + " " + patient.MiddleName;
                _lnkPatientNameDetails.NavigateUrl = "../Patient/Patient.aspx?ID=" + Encryption.EncryptForQueryString(patient.PatientID.ToString());
            }
            else
            {
                Label _lblPatientName = (Label)activeRow.FindControl("lblErrorPatientNameDetails");
                _lblPatientName.Text = patient.LastName + ", " + patient.FirstName + " " + patient.MiddleName;
                _lblPatientName.Visible = true;
            }

            if (!string.IsNullOrWhiteSpace(patient.PhotoFileExtension))
            {

                imgPatientPicture.ImageUrl = getPatientPhotoURL(patient.PatientID.ToString(), patient.PhotoFileExtension, CurrentFacility.FacilityID);
                imgPatientPicture.Visible = true;
                activeRow.FindControl("lnkErrorPatientPictureButton").Visible = true;
            }

            //add other patient demo data
            if (patient.DOB.HasValue) ((Label)activeRow.FindControl("lblErrorPatientDOB")).Text = patient.DOB.Value.ToShortDateString();
            ((Label)activeRow.FindControl("lblErrorPatientGender")).Text = patient.PatientGender;
            if (patient.PatientNumber.HasValue()) ((Label)activeRow.FindControl("lblErrorPatientNumber")).Text = patient.PatientNumber;
        }

        if (origMessage != null && origMessage.DateReceived.HasValue) ((Label)activeRow.FindControl("lblErrorVisitDate")).Text = origMessage.DateReceived.Value.ToShortDateString();
        try
        {
          
                msg = _sureScriptsLegacyConversion.GetMessageForInbox(origMessage.MessageID.Value,CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessage;
            if (msg == null)
                msg = (SureScriptsMessage)(new MessageProxy()).DigestMessage(origMessage.Message);

            //if orig message was a New RX, cast appropriatly
            if (msg!= null && msg.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsMessageType.NEWRX)
            {
                NewRxMessage newRx = (NewRxMessage)msg;

                ((Label)activeRow.FindControl("lblErrorPrescriptionType")).Text = "New Prescription";
                ((Label)activeRow.FindControl("lblErrorMedicationPrescribed")).Text = newRx.Medication.DrugDescription;
                ((Label)activeRow.FindControl("lblErrorFills")).Text = newRx.Medication.Refills.Quantity;

                //setup quantity and label
                var UOMDescription = Methods.GetAsyncResult(() => MedicationUIService.GetUnitOfMeasureDescription(newRx.Medication.Quantity.UnitOfMeasure,CurrentUser, CurrentFacility, true, true));
                ((Label)activeRow.FindControl("lblErrorUnits")).Text = newRx.Medication.Quantity.Value;
                ((Label)activeRow.FindControl("lblErrorUnits")).Text += UOMDescription;

                //Pharmacy
                ((Label)activeRow.FindControl("lblErrorPharmacy")).Text = newRx.Pharmacy.StoreName;
                ((Label)activeRow.FindControl("lblErrorPharmacyPhone")).Text = "Tel:" + Formatting.ToPhoneNumber(newRx.Pharmacy.PhoneNumbers.Where(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.TE).First().Number);
            }
            else if (msg != null && msg.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsMessageType.REFRES)
            {
                RefillResponseMessage refResMsg = (RefillResponseMessage)msg;

                ((Label)activeRow.FindControl("lblErrorPrescriptionType")).Text = "Refill Prescription";
                ((Label)activeRow.FindControl("lblErrorMedicationPrescribed")).Text = refResMsg.MedicationDispensed.DrugDescription;
                ((Label)activeRow.FindControl("lblErrorFills")).Text = refResMsg.MedicationDispensed.Refills.Quantity;

                //setup quantity and label
                var UOMDescription = Methods.GetAsyncResult(() => MedicationUIService.GetUnitOfMeasureDescription(refResMsg.MedicationDispensed.Quantity.UnitOfMeasure,CurrentUser, CurrentFacility, true, true));
                ((Label)activeRow.FindControl("lblErrorUnits")).Text = refResMsg.MedicationDispensed.Quantity.Value;
                ((Label)activeRow.FindControl("lblErrorUnits")).Text += UOMDescription;

                //Pharmacy
                ((Label)activeRow.FindControl("lblErrorPharmacy")).Text = refResMsg.Pharmacy.StoreName;
                ((Label)activeRow.FindControl("lblErrorPharmacyPhone")).Text = "Tel:" + Formatting.ToPhoneNumber(refResMsg.Pharmacy.PhoneNumbers.Where(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.TE).First().Number);
            }
            else
            {
                ((HtmlTableRow)activeRow.FindControl("trPrescriptionType")).Visible = false;
            }
        }
        catch (Exception)
        {
            ((HtmlTableRow)activeRow.FindControl("trPrescriptionType")).Visible = false;
        }
    }

    private void BuildCancelAcknowledgeForm(TableRow activeRow, IInboxMessage data)
    {
        if (!data.RelatedItemID.HasValue)
            return;
        
        var msgFromDB = _ePrescriptionService.GetMessageMetadataForInbox(data.RelatedItemID.Value,CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;
        var response = _sureScriptsLegacyConversion.GetMessageForInbox(data.RelatedItemID.Value,CurrentUser.UserID, CurrentFacility.FacilityID) as RxCancelResponseMessage;
        var requestMessage = _ePrescriptionService.GetMessageMetadataForInbox(Convert.ToInt32(response.RelatesToMessageId),CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;
        var request = _sureScriptsLegacyConversion.GetMessageForInbox(requestMessage.MessageID.Value,CurrentUser.UserID, CurrentFacility.FacilityID) as RxCancelRequestMessage;
      

        if (msgFromDB == null || (msgFromDB != null && msgFromDB.MessageID == null))
        {
            msgFromDB = SureScripts.GetMessage(data.RelatedItemID.Value);
            response = (RxCancelResponseMessage)new MessageProxy().DigestMessage(msgFromDB?.Message);
            var oldrequestMessage = SureScripts.GetMessage(Convert.ToInt32(response.RelatesToMessageId));
            request = (RxCancelRequestMessage)new MessageProxy().DigestMessage(oldrequestMessage?.Message);
        }
        if (msgFromDB == null) return;

        if (msgFromDB.PatientID.HasValue)
        {
            if (msgFromDB.PatientManuallyMatched.HasValue && msgFromDB.PatientManuallyMatched == true)
            {
                activeRow.FindControl("divPatientManuallyMatchedWarning").Visible = true;
                setupPatientMatchDialog(request);
            }

            var patient = NetHealth.WoundExpert.Business.Patient.GetPatientDetails(msgFromDB.PatientID.Value);

            if (patient.FacilityID != CurrentFacility.FacilityID)
            {
                Label _lblPatientName = (Label)activeRow.FindControl("lblRxResponsePatientName");
                _lblPatientName.Text = request?.Patient.Name.FormatNameLastFirst();
                _lblPatientName.Visible = true;
            }
            else
            {
                HyperLink _lnkPatientNameDetails = (HyperLink)activeRow.FindControl("lnkRxResponsePatientDetails");
                _lnkPatientNameDetails.Text = patient.LastName + ", " + patient.FirstName + " " + patient.MiddleName;
                _lnkPatientNameDetails.NavigateUrl = "../Patient/Patient.aspx?ID=" + Encryption.EncryptForQueryString(patient.PatientID.ToString());
            }

            if (!string.IsNullOrWhiteSpace(patient.PhotoFileExtension))
            {
                imgPatientPicture.ImageUrl = getPatientPhotoURL(patient.PatientID.ToString(), patient.PhotoFileExtension, CurrentFacility.FacilityID);
                imgPatientPicture.Visible = true;
                activeRow.FindControl("lnkRxResponsePatientPictureButton").Visible = true;
            }

            if (patient.DOB.HasValue) ((Label)activeRow.FindControl("lblRxResponsePatientDOB")).Text = patient.DOB.Value.ToShortDateString();
            ((Label)activeRow.FindControl("lblRxResponsePatientGender")).Text = patient.PatientGender;
            if (patient.PatientNumber.HasValue()) ((Label)activeRow.FindControl("lblRxResponsePatientNumber")).Text = patient.PatientNumber;
        }
        else //We can't find the patient...
        {
            activeRow.FindControl("divPatientNotFoundWarning").Visible = true;
            activeRow.FindControl("spnPatientLnkContainer").Visible = false;

            //setup Patient Match Dialog
            setupPatientMatchDialog(request);

            Label _lblPatientName = (Label)activeRow.FindControl("lblRxResponsePatientName");
            _lblPatientName.Text = request.Patient.Name.FormatNameLastFirst();
            _lblPatientName.Visible = true;

            ((Label)activeRow.FindControl("lblRxResponsePatientDOB")).Text = request?.Patient.DateOfBirth.ToShortDateString();
            ((Label)activeRow.FindControl("lblRxResponsePatientGender")).Text = request?.Patient.Gender;
        }

        if (msgFromDB.AcknowledgedBy.HasValue || (IsAdminView || (data.Completed.HasValue && data.Completed.Value)))
        {
            activeRow.FindControl("trInboxEditButtonRow").Visible = false;
        }

        ((Label)activeRow.FindControl("lblRxResponseMedicationPrescribed")).Text = request?.MedicationPrescribed.DrugDescription;
        ((Label)activeRow.FindControl("lblRxResponseDatePrescribed")).Text = request?.MedicationPrescribed.WrittenDate.ToShortDateString();
        ((Label)activeRow.FindControl("lblRxResponseOriginalQuantity")).Text = request?.MedicationPrescribed.Quantity.Value;
        ((Label)activeRow.FindControl("lblRxResponseRefillsRequested")).Text = request?.MedicationPrescribed.Refills.Quantity;
        activeRow.FindControl("trReasonForChange").Visible = false;
        activeRow.FindControl("trChangeType").Visible = false;
        var pharmacy = new StringBuilder();
        pharmacy.Append(request?.Pharmacy.StoreName + "<br>");
        pharmacy.AppendLine("Tel: " + request?.Pharmacy.PhoneNumbers.First().Number);
        ((Label)activeRow.FindControl("lblRxResponsePharmacy")).Text = pharmacy.ToString();
        ((Label)activeRow.FindControl("lblRxResponseDiagnosis")).Text = GetFormattedDiagnosisText(request?.MedicationPrescribed.Diagnosis);
    }

    private void BuildRxFillMessage(TableRow activeRow, IInboxMessage data)
    {
        if (!data.RelatedItemID.HasValue)
            return;

        var lblMessageText = (Label)activeRow.FindControl("lblMessageText");
        
        var fill = _sureScriptsLegacyConversion.GetMessageForInbox(data.RelatedItemID.Value,CurrentUser.UserID, CurrentFacility.FacilityID) as RxFillMessage;
      
        if (fill == null || (fill != null && fill.Medication == null))
        {
            var msgFromDB = SureScripts.GetMessage(data.RelatedItemID.Value);
            fill = (RxFillMessage)new MessageProxy().DigestMessage(msgFromDB.Message);
        }

        var sb = new StringBuilder(GetFormattedDiagnosisText(fill.Medication.Diagnosis));

        if (fill?.Pharmacy.Address != null)
        {
            sb.AppendLine("<br><b>Pharmacy Information</b>: ");
            sb.AppendLine("<br>" + fill.Pharmacy.StoreName);
            sb.AppendLine("<br>" + fill.Pharmacy.Address.FormattedAddress());
            foreach (var phone in fill.Pharmacy.PhoneNumbers)
                sb.AppendLine("<br>" + Formatting.ToPhoneNumber(phone.Number));
        }

        lblMessageText.Text += sb.ToString();
    }



    private void BuildChangeRxForm(TableRow activeRow, IInboxMessage data)
    {
        if (!data.RelatedItemID.HasValue)
            return;

        //Build Denial Reason Code Dropdown
        var DenialReasonListItems = new List<ListItem>();
        DenialReasonListItems.Add(new ListItem { Text = "", Value = "" });
        DenialReasonListItems.AddRange(SureScripts.SureScriptsDenialReasonCode2.ToBindableList().OrderBy(reason => reason.Text));
      
        ddlDenialReasonCode.DataSource = DenialReasonListItems;
        ddlDenialReasonCode.DataTextField = "Text";
        ddlDenialReasonCode.DataValueField = "Value";
        ddlDenialReasonCode.DataBind();
            
        var request = _sureScriptsLegacyConversion.GetMessageForInbox(data.RelatedItemID.Value,CurrentUser.UserID, CurrentFacility.FacilityID) as RxChangeRequestMessage;
        var msgFromDB = _ePrescriptionService.GetMessageMetadataForInbox(data.RelatedItemID.Value,CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;
        

        if (msgFromDB == null || (msgFromDB != null && msgFromDB.MessageID == null))
        {
            msgFromDB = SureScripts.GetMessage(data.RelatedItemID.Value);
            request = (RxChangeRequestMessage)new MessageProxy().DigestMessage(msgFromDB.Message);
        }
        if (msgFromDB == null || request == null) return;

        if (msgFromDB.PatientID.HasValue && msgFromDB.PatientID > 0)
        {

            var patient = NetHealth.WoundExpert.Business.Patient.GetPatientDetails(msgFromDB.PatientID.Value);

            if (patient.FacilityID != CurrentFacility.FacilityID)
            {
                Label _lblPatientName = (Label)activeRow.FindControl("lblRxResponsePatientName");
                _lblPatientName.Text = request.Patient.Name.FormatNameLastFirst();
                _lblPatientName.Visible = true;
            }
            else
            {
                HyperLink _lnkPatientNameDetails = (HyperLink)activeRow.FindControl("lnkRxResponsePatientDetails");
                _lnkPatientNameDetails.Text = patient.LastName + ", " + patient.FirstName + " " + patient.MiddleName;
                _lnkPatientNameDetails.NavigateUrl = "../Patient/Patient.aspx?ID=" + Encryption.EncryptForQueryString(patient.PatientID.ToString());

            }

            if (!string.IsNullOrWhiteSpace(patient.PhotoFileExtension))
            {
                imgPatientPicture.ImageUrl = getPatientPhotoURL(patient.PatientID.ToString(), patient.PhotoFileExtension, CurrentFacility.FacilityID);
                imgPatientPicture.Visible = true;
                activeRow.FindControl("lnkRxResponsePatientPictureButton").Visible = true;
            }

            if (patient.DOB.HasValue) ((Label)activeRow.FindControl("lblRxResponsePatientDOB")).Text = patient.DOB.Value.ToShortDateString();
            ((Label)activeRow.FindControl("lblRxResponsePatientGender")).Text = patient.PatientGender;
            if (patient.PatientNumber.HasValue()) ((Label)activeRow.FindControl("lblRxResponsePatientNumber")).Text = patient.PatientNumber;
        }
        else //We can't find the patient...
        {
            activeRow.FindControl("divPatientNotFoundWarning").Visible = true;
            activeRow.FindControl("spnPatientLnkContainer").Visible = false;

            ((HtmlInputHidden)activeRow.FindControl("hdnShowPatientMatchWarning")).Value = true.ToString();

            //setup Patient Match Dialog
            setupPatientMatchDialog(request);

            Label _lblPatientName = (Label)activeRow.FindControl("lblRxResponsePatientName");
            _lblPatientName.Text = request?.Patient.Name.FormatNameLastFirst();
            _lblPatientName.Visible = true;

            ((Label)activeRow.FindControl("lblRxResponsePatientDOB")).Text = request?.Patient.DateOfBirth.ToShortDateString();
            ((Label)activeRow.FindControl("lblRxResponsePatientGender")).Text = request?.Patient.Gender;
        }

        if (msgFromDB.AcknowledgedBy.HasValue)
        {
            activeRow.FindControl("trInboxEditButtonRow").Visible = false;
        }

        Enum.TryParse(request.ChangeRequestType, out RxChangeCodeType changeType);
        ((HtmlInputHidden)activeRow.FindControl("hdnRxResponseMessageRequestCode")).Value = request.ChangeRequestType;

        if (!IsAdminView && (data.Completed.HasValue && !data.Completed.Value) || !data.Completed.HasValue)
        {
            ToggleControl(activeRow, "divRxChangeActionButtons", true);

            if (request.ChangeRequestType.HasValue())
            {
                ToggleControl(activeRow, "btnRxChangeApprove", true);
                ToggleControl(activeRow, "btnRxChangeDeny", true);

                if(changeType == RxChangeCodeType.G || changeType == RxChangeCodeType.T || changeType == RxChangeCodeType.S || changeType == RxChangeCodeType.D || (changeType == RxChangeCodeType.OS && request.MedicationRequested.Any()))
                {
                    ToggleControl(activeRow, "btnRxChangeApproveWithChanges", true);
                }
                
                else if (changeType == RxChangeCodeType.U)
                {
                    ToggleControl(activeRow, "btnRxChangeApprove", false);
                    ToggleControl(activeRow, "btnRxChangeValidated", true);

                    ShowSubRequestCodes(request.MessageSubCodes);

                }
                else if(changeType == RxChangeCodeType.OS && !request.MedicationRequested.Any())
                {
                    ToggleControl(activeRow, "btnRxChangeApprove", false);
                    ToggleControl(activeRow, "btnRxChangeApproveWithChanges", true);
                }

                if(!msgFromDB.PatientID.HasValue || msgFromDB.PatientID <= 0)
                {
                    ToggleControl(activeRow, "btnRxChangeApproveWithChanges", false);
                }
            }
        }

        ((Label)activeRow.FindControl("lblRxResponseChangeType")).Text = changeType.GetDescription();

        if (!string.IsNullOrWhiteSpace(request.ChangeReasonText))
        {
            ((Label)activeRow.FindControl("lblRxResponseReasonForChange")).Text = request.ChangeReasonText;
        }

        DisplayMedicationsRequested(activeRow, request.ChangeRequestType, request.MedicationRequested, data.Completed);


        var medData = new List<object>();
        bool listContainsEPCS = false;
        bool userCanEpcs = false;
        bool duplicateControlledSubstance = false;

        foreach (var medReq in request.MedicationRequested)
        {
            StringBuilder sb = new StringBuilder(GetFormattedDiagnosisText(medReq.Diagnosis));

            var controlledSubstance = medReq.DrugCoded.DEASchedule.HasValue();
            if (controlledSubstance)
            {
                listContainsEPCS = true;
                if (msgFromDB.PatientID.HasValue)
                {
                    var medList = MedicationService.SearchByNDC(medReq.DrugCoded.ProductCode, msgFromDB.PatientID);
                    int admissionId = Admission.GetCurrentAdmissionIDForPatient(msgFromDB.PatientID.Value);
                }
            }

            var obj = new
            {
                description = medReq.DrugDescription,
                nationalDrugCode = medReq.DrugCoded.ProductCode,
                productCodeQualifier = medReq.DrugCoded.ProductCodeQualifier,
                potencyCode = medReq.Quantity.PotencyUnitCode.EncryptForQueryString(),
                numberOfUnits = medReq.Quantity.Value,
                potencyCodeString = medReq.Quantity.Value + Methods.GetAsyncResult(() => MedicationUIService.GetUnitOfMeasureDescription(medReq.Quantity.PotencyUnitCode, CurrentUser, CurrentFacility,true, false)),
                substitutions = medReq.Substitutions.Value.GetDescription(),
                strength = medReq.DrugCoded.Strength,
                strengthUOM = medReq.DrugCoded.StrengthUnits,
                strengthString = string.Format("{0} {1}", medReq.DrugCoded.Strength, medReq.DrugCoded.StrengthUnits),
                refillQuantity = medReq.Refills.Quantity,
                directions = medReq.Directions,
                note = medReq.Note,
                diagnosis = sb.ToString(),
                isControlled = controlledSubstance,
                isDuplicateEpcs = duplicateControlledSubstance
            };

            medData.Add(obj);
        }

        ((HtmlInputHidden)activeRow.FindControl("hdnRxChangeData")).Value = medData.ToJSON();

        if (listContainsEPCS)
        {
            var physicianId = WoundExpertUser.GetAssociatedPhysicianID(CurrentUser.UserID.Value, CurrentFacility.FacilityID);
            if (physicianId.HasValue)
            {
                var phys = Physician.GetPhysician(physicianId.Value);

                if (phys != null)
                {
                    var canEpcs = Methods.GetAsyncResult(()=> _epcsService.UserCanEpcs(phys.NPI, CurrentFacility.FacilityID, CurrentUser.UserID.Value));
                    userCanEpcs = canEpcs.EnrolledandActive;
                }
            }

            if(!msgFromDB.PatientID.HasValue || msgFromDB.PatientID <= 0)
            {
                ToggleControl(activeRow, "btnRxChangeApprove", false);
                ToggleControl(activeRow, "btnRxChangeApproveWithChanges", false);
                ToggleControl(activeRow, "btnRxChangeValidated", false);
                ToggleControl(activeRow, "btnRxChangeDeny", true);
            }
        }

        ((HtmlInputHidden)activeRow.FindControl("hdnUserCanEpcs")).Value = userCanEpcs.ToString().ToLower();
        ((HtmlInputHidden)activeRow.FindControl("hdnRelatesToMessageId")).Value = data.RelatedItemID.ToString();
        ((Label)activeRow.FindControl("lblRxResponseMedicationPrescribed")).Text = request.MedicationPrescribed.DrugDescription;
        ((Label)activeRow.FindControl("lblRxResponseDatePrescribed")).Text = request.MedicationPrescribed.WrittenDate.ToShortDateString();
        ((Label)activeRow.FindControl("lblRxResponseOriginalQuantity")).Text = request.MedicationPrescribed.Quantity.Value;
        ((Label)activeRow.FindControl("lblRxResponseRefillsRequested")).Text = request.MedicationPrescribed.Refills.Quantity;

        var pharmacy = new StringBuilder();
        pharmacy.Append(request.Pharmacy.StoreName + "<br>");
        if (request.Pharmacy.PhoneNumbers.Exists(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.TE))
            pharmacy.AppendLine("Tel: " + Formatting.ToPhoneNumber(request.Pharmacy.PhoneNumbers.FirstOrDefault(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.TE).Number));
        ((Label)activeRow.FindControl("lblRxResponsePharmacy")).Text = pharmacy.ToString();

        ((HtmlInputHidden)activeRow.FindControl("hdnSelectedRxResponsePharmacy")).Value = BuildPharmacyString(request.Pharmacy);

        var pharmacyID = request.Pharmacy.PharmacyID.Where(id => id.NCPDPID.HasValue()).Select(id => id.NCPDPID).FirstOrDefault();
        ((HtmlInputHidden)activeRow.FindControl("hdnSelectedRxResponsePharmacyId")).Value = pharmacyID;
      
        var pharmacyModel = Methods.GetAsyncResult(() => _pharmacyService.GetPharmacy(pharmacyID, CurrentFacility.FacilityID));
        ((HtmlInputHidden)activeRow.FindControl("hdnSelectedRxResponsePharmacyHasEpcs")).Value = pharmacyModel?.HasEpcs.ToString().ToLower();
      
        ((HtmlInputHidden)activeRow.FindControl("hdnRxResponsePatientId")).Value = data.PatientID.EncryptForQueryString();
        ((HtmlInputHidden)activeRow.FindControl("hdnRxResponseMessageId")).Value = data.InboxMessageID.EncryptForQueryString();

        ((Label)activeRow.FindControl("lblRxResponseDiagnosis")).Text = GetFormattedDiagnosisText(request.MedicationPrescribed.Diagnosis);
    }


    private string GetFormattedDiagnosisText(List<ClinicalInformationSegment> diagnosisCodes)
    {
        StringBuilder sbDiagnosis = new StringBuilder();

        if (diagnosisCodes != null && diagnosisCodes.Any())
        {
             foreach (var dx in diagnosisCodes)
             {
                 if (dx.Primary != null && dx.Primary.Qualifier == "ABF")
                 {
                    var icd10 = NetHealth.WoundExpert.Business.ICD10.Get(FormatICD10Code(dx.Primary.Value));
                    sbDiagnosis.AppendLine("Primary: " + icd10.ICD10Code + " - " + icd10.Description);
                 }
                 if (dx.Secondary != null && dx.Secondary.Qualifier == "ABF")
                 {
                    var icd10 = NetHealth.WoundExpert.Business.ICD10.Get(FormatICD10Code(dx.Secondary.Value));
                    sbDiagnosis.AppendLine("<br>Secondary: " + icd10.ICD10Code + " - " + icd10.Description);
                 }
             }
             sbDiagnosis.AppendLine("<br>");
        }

        return sbDiagnosis.ToString();
    }

    private string BuildPharmacyString(PharmacySegment p)
    {
        if (p == null) return string.Empty;
        var medicationPharmacy = new StringBuilder();
        medicationPharmacy.AppendLine(p.StoreName);

        if (!string.IsNullOrWhiteSpace(p.Address.AddressLine1))
            medicationPharmacy.AppendLine(p.Address.AddressLine1);
        if (!string.IsNullOrWhiteSpace(p.Address.AddressLine2))
            medicationPharmacy.AppendLine(p.Address.AddressLine2);

        var appendNewLine = false;
        if (!string.IsNullOrWhiteSpace(p.Address.City))
        {
            appendNewLine = true;
            medicationPharmacy.Append(p.Address.City);
        }
        if (!string.IsNullOrWhiteSpace(p.Address.State))
        {
            appendNewLine = true;
            medicationPharmacy.Append(", " + p.Address.State);
        }
        if (!string.IsNullOrWhiteSpace(p.Address.Zip))
        {
            appendNewLine = true;
            medicationPharmacy.Append(" " + p.Address.Zip);
        }
        if (appendNewLine)
            medicationPharmacy.AppendLine();

        if (p.PhoneNumbers.Exists(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.TE))
            medicationPharmacy.AppendLine("Tel: " + Formatting.ToPhoneNumber(p.PhoneNumbers.FirstOrDefault(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.TE).Number));
        if (p.PhoneNumbers.Exists(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.FX))
            medicationPharmacy.AppendLine("Fax: " + Formatting.ToPhoneNumber(p.PhoneNumbers.FirstOrDefault(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.FX).Number));

        return medicationPharmacy.ToString();
    }

    private void ShowSubRequestCodes(List<string> subCodes)
    {
        //first hide all subcodes in the modal and wipe the values
        //this modal is seperate from the "active" row so we need to reset the visibility on every request
        requestCodeDivA.Visible = false;
        requestCodeDivB.Visible = false;
        requestCodeDivC.Visible = false;
        requestCodeDivD.Visible = false;
        requestCodeDivE.Visible = false;
        requestCodeDivF.Visible = false;
        requestCodeDivG.Visible = false;
        requestCodeDivH.Visible = false;
        requestCodeDivI.Visible = false;
        requestCodeDivJ.Visible = false;
        requestCodeDivL.Visible = false;
        requestCodeDivM.Visible = false;
        ClearChangeValidationData();
        //show specific ones
        foreach (var code in subCodes)
        {
            switch (code)
            {
                case "A":
                    requestCodeDivA.Visible = true;
                    break;
                case "B":
                    requestCodeDivB.Visible = true;
                    break;
                case "C":
                    requestCodeDivC.Visible = true;
                    break;
                case "D":
                    requestCodeDivD.Visible = true;
                    break;
                case "E":
                    requestCodeDivE.Visible = true;
                    break;
                case "F":
                    requestCodeDivF.Visible = true;
                    break;
                case "G":
                    requestCodeDivG.Visible = true;
                    break;
                case "H":
                    requestCodeDivH.Visible = true;
                    break;
                case "I":
                    requestCodeDivI.Visible = true;
                    break;
                case "J":
                    requestCodeDivJ.Visible = true;
                    break;
                case "L":
                    requestCodeDivL.Visible = true;
                    LoadSupervisorDDLForChangeRX();
                    break;
                case "M":
                    requestCodeDivM.Visible = true;
                    break;
            }
        }
    }

    private void LoadSupervisorDDLForChangeRX()
    {

        var prescribers = _physicianService.GetEprescribingPhysicians(CurrentFacility.FacilityID);
        if (prescribers.Any())
        {
            var items = prescribers.Select(p => new ListItem(p.FormalName, p.PhysicianID.EncryptForQueryString())).ToArray();
            supervisorRequestCodeL.Items.AddRange(items);
        }

    }

    private bool AllowGenerics(MedicationSegment meds)
    {
        if (!meds.Substitutions.HasValue) return false;
        {
            if (meds.Substitutions.Value == NetHealth.WoundExpert.SureScriptsMessaging.MedicationSubstitutionCode.SNA ||
                 meds.Substitutions == NetHealth.WoundExpert.SureScriptsMessaging.MedicationSubstitutionCode.SNA7)
                return false;
            else
                return true;
        }
    }

    private string GetRefillText(MedicationSegment meds)
    {
        if (meds.Refills.Qualifier.Equals("PRN"))
           return "PRN";
        else if (meds.PharmacyRequestedRefills.HasValue)
            return meds.PharmacyRequestedRefills.Value.ToString();
        else if (meds.Refills.Quantity.Equals(string.Empty) || meds.Refills.Quantity.Equals("0"))
            return "None specified";
        else
            return meds.Refills.Quantity;
    }

    private void buildRenewalResponseForm_V61(TableRow activeRow, IInboxMessage data)
    {
        if (!data.RelatedItemID.HasValue)
            return;

        SureScriptsMessageTO msgFromDB = _ePrescriptionService.GetMessageMetadataForInbox(data.RelatedItemID.Value, CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;
        RefillRequestMessage request = _sureScriptsLegacyConversion.GetMessageForInbox(data.RelatedItemID.Value, CurrentUser.UserID, CurrentFacility.FacilityID) as RefillRequestMessage;

        activeRow.FindControl("trInboxEditRenewalResponse_V61").Visible = true;
        activeRow.FindControl("trInboxEditButtonRow").Visible = false;

        if (request.MedicationDispensed.Note.HasValue())
        {
            activeRow.FindControl("trInboxEditRefillPharmacistNote").Visible = true;
            ((Label)activeRow.FindControl("lblPharmacistNote")).Text = "Note from pharmacist: " + request.MedicationDispensed.Note;
        }

        if (msgFromDB.PatientID.HasValue && msgFromDB.PatientID > 0)
        {
            if (msgFromDB.PatientManuallyMatched.HasValue && msgFromDB.PatientManuallyMatched == true)
            {
                activeRow.FindControl("divPatientManuallyMatchedWarning_New").Visible = true;
                setupPatientMatchDialog(request);
            }

            var patient = NetHealth.WoundExpert.Business.Patient.GetPatientDetails(msgFromDB.PatientID.Value);

            if (patient.FacilityID == CurrentFacility.FacilityID)
            {
                HyperLink _lnkPatientNameDetails = (HyperLink)activeRow.FindControl("lnkPatientNameDetails_New");
                _lnkPatientNameDetails.Text = patient.LastName + ", " + patient.FirstName + " " + patient.MiddleName;
                _lnkPatientNameDetails.NavigateUrl = "../Patient/Patient.aspx?ID=" + Encryption.EncryptForQueryString(patient.PatientID.ToString());
            }
            else
            {
                Label _lblPatientName = (Label)activeRow.FindControl("lblPatientName_New");
                _lblPatientName.Text = request.Patient.Name.FormatNameLastFirst();
                _lblPatientName.Visible = true;
            }

            if (!string.IsNullOrWhiteSpace(patient.PhotoFileExtension))
            {
                imgPatientPicture.ImageUrl = getPatientPhotoURL(patient.PatientID.ToString(), patient.PhotoFileExtension, CurrentFacility.FacilityID);
                imgPatientPicture.Visible = true;
                activeRow.FindControl("lnkPatientPictureButton_New").Visible = true;
            }

            if (patient.DOB.HasValue) ((Label)activeRow.FindControl("lblPatientDOB_New")).Text = patient.DOB.Value.ToShortDateString();
            ((Label)activeRow.FindControl("lblPatientGender_New")).Text = patient.PatientGender;
            if (patient.PatientNumber.HasValue()) ((Label)activeRow.FindControl("lblPatientNumber_New")).Text = patient.PatientNumber;
        }
        else //We can't find the patient...
        {
            activeRow.FindControl("divPatientNotFoundWarning_New").Visible = false;
            activeRow.FindControl("spnPatientLnkContainer_New").Visible = false;
                       
            ((HtmlInputHidden)activeRow.FindControl("hdnRenewShowPatientNotFoundWarning")).Value = true.ToString();
            //setup Patient Match Dialog
            setupPatientMatchDialog(request);

            Label _lblPatientName = (Label)activeRow.FindControl("lblPatientName_New");
            _lblPatientName.Text = request.Patient.Name.FormatNameLastFirst();
            _lblPatientName.Visible = true;

            ((Label)activeRow.FindControl("lblPatientDOB_New")).Text = request.Patient.DateOfBirth.ToShortDateString();
            ((Label)activeRow.FindControl("lblPatientGender_New")).Text = request.Patient.Gender;
            activeRow.FindControl("trAssociateWithPatient").Visible = false;
        }

        //Meds Prescribed
        ((Label)activeRow.FindControl("lblMedicationPrescribed_New")).Text = request.MedicationPrescribed?.DrugDescription;
        ((Label)activeRow.FindControl("lblMedicationPrescribedDatePrescribed_New")).Text = request.MedicationPrescribed?.WrittenDate?.ToShortDateString();
        ((Label)activeRow.FindControl("lblMedicationPrescribedInstructions_New")).Text = request.MedicationPrescribed?.Directions;
        ((Label)activeRow.FindControl("lblMedicationPrescribedNotes_New")).Text = request.MedicationPrescribed?.Note;

        var UOMDescriptionPrescribed = Methods.GetAsyncResult(() => MedicationUIService.GetUnitOfMeasureDescription(request.MedicationPrescribed?.Quantity?.UnitOfMeasure,CurrentUser, CurrentFacility, true, true));
        ((Label)activeRow.FindControl("lblMedicationPrescribedOriginalFillCount_New")).Text = request.MedicationPrescribed?.Quantity?.Value + UOMDescriptionPrescribed;
        ((Label)activeRow.FindControl("lblMedicationPrescribedGeneric_New")).Text = AllowGenerics(request.MedicationPrescribed) ? "Yes" : "No";

        // Refills Prescribed
        var lblMedicationPrescribedFillsRequested_New = activeRow.FindControl("lblMedicationPrescribedFillsRequested_New") as Label;
        if (lblMedicationPrescribedFillsRequested_New != null)
        {
            lblMedicationPrescribedFillsRequested_New.Text = GetRefillText(request.MedicationPrescribed);
        }

        // Prescribed medication last fill date - optional field for prescribed
        var lblMedicationPrescribedLastFilledDate_New = activeRow.FindControl("lblMedicationPrescribedLastFilledDate_New") as Label;
        if (lblMedicationPrescribedLastFilledDate_New != null)
        {
            if (request.MedicationPrescribed.LastFillDate.HasValue)
                lblMedicationPrescribedLastFilledDate_New.Text = request.MedicationPrescribed.LastFillDate.Value.ToShortDateString();
            else
                lblMedicationPrescribedLastFilledDate_New.Visible = false;
        }

        //Meds Dispensed

        ((Label)activeRow.FindControl("lblMedicationRequested_New")).Text = request.MedicationDispensed.DrugDescription;
        ((Label)activeRow.FindControl("lblMedicationRequestedDatePrescribed_New")).Text = request.MedicationDispensed.WrittenDate.ToShortDateString();
        ((Label)activeRow.FindControl("lblMedicationRequestedInstructions_New")).Text = request.MedicationDispensed.Directions;
        ((Label)activeRow.FindControl("lblMedicationRequestedNotes_New")).Text = request.MedicationDispensed.Note;

        var UOMDescriptionDispensed = Methods.GetAsyncResult(() => MedicationUIService.GetUnitOfMeasureDescription(request.MedicationDispensed.Quantity.UnitOfMeasure,CurrentUser, CurrentFacility, true, true));
        ((Label)activeRow.FindControl("lblMedicationRequestedOriginalFillCount_New")).Text = request.MedicationDispensed.Quantity.Value + UOMDescriptionDispensed;
        ((Label)activeRow.FindControl("lblMedicationRequestedGeneric_New")).Text = AllowGenerics(request.MedicationDispensed) ? "Yes" : "No";

        // Refills Requested
        var lblMedicationRequestedFillsRequested_New = activeRow.FindControl("lblMedicationRequestedFillsRequested_New") as Label;
        if (lblMedicationRequestedFillsRequested_New != null)
        {
            lblMedicationRequestedFillsRequested_New.Text = GetRefillText(request.MedicationDispensed);
        }

        // Requested medication last fill date
        if (request.MedicationDispensed.LastFillDate.HasValue)
            ((Label)activeRow.FindControl("lblMedicationRequestedLastFilledDate_New")).Text = request.MedicationDispensed.LastFillDate.Value.ToShortDateString();

        //get original prescription if possible
        bool medMatchesOriginal = false;
        try
        {
            if (request.PrescriberOrderNumber.HasValue())
            {
                string msgID = request.PrescriberOrderNumber.Split('|')[1];
                if (msgID.HasValue())
                {
                    int origMsgID = Convert.ToInt32(msgID);
                    NewRxMessage original = _sureScriptsLegacyConversion.GetMessageForInbox(origMsgID, CurrentUser.UserID, CurrentFacility.FacilityID) as NewRxMessage;
                    medMatchesOriginal = (request.MedicationDispensed.DrugDescription.ToLower().Trim() == original.Medication.DrugDescription.ToLower().Trim());
                    ////get unit of measure...
                }
            }
        }
        catch (Exception)
        {
            //((Label)activeRow.FindControl("lblMedicationPrescribed")).Text = "(Unavailable)";
        }

        //Pharmacy
        ((Label)activeRow.FindControl("lblPharmacy_New")).Text = request.Pharmacy.StoreName;
        ((Label)activeRow.FindControl("lblPharmacyAddress_New")).Text = request.Pharmacy.Address.FormattedAddress();
        if (request.Pharmacy.PhoneNumbers.Exists(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.TE))
            ((Label)activeRow.FindControl("lblPharmacyPhone_New")).Text = "Tel:" + Formatting.ToPhoneNumber(request.Pharmacy.PhoneNumbers.FirstOrDefault(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.TE).Number);

        //Prescriber
        ((Label)activeRow.FindControl("lblPrescriber_New")).Text = request.Prescriber.Name.FormatNameLastFirst();
        ((Label)activeRow.FindControl("lblPrescriberAddress_New")).Text = request.Prescriber.Address.FormattedAddress();
        if (request.Prescriber.PhoneNumbers.Exists(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.TE))
            ((Label)activeRow.FindControl("lblPrescriberPhone_New")).Text = "Tel:" + Formatting.ToPhoneNumber(request.Prescriber.PhoneNumbers.FirstOrDefault(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.TE).Number);

        //Supervisor
        if (!string.IsNullOrEmpty(request.Supervisor?.Name?.FirstName))
        {
            ((HtmlTableRow)activeRow.FindControl("trSupervisor")).Visible = true;
            ((Label)activeRow.FindControl("lblSupervisor")).Text = request.Supervisor.Name.FormatNameLastFirst();
            ((Label)activeRow.FindControl("lblSupervisorAddress")).Text = request.Supervisor.Address.FormattedAddress();
            if (request.Supervisor.PhoneNumbers.Exists(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.TE))
                ((Label)activeRow.FindControl("lblSupervisorPhone")).Text = "Tel:" + Formatting.ToPhoneNumber(request.Supervisor.PhoneNumbers.FirstOrDefault(item => item.Type == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsPhoneNumberType.TE).Number);
        }

        //Build response form
        //Check for NDC on request, and if it ties to a single med in our system. if so, allow approvals
        bool hasNDC = false;
        int? MedIDOfMatched = null;
        if (request.MedicationDispensed.DrugCoded.ProductCodeQualifier == "ND" && request.MedicationDispensed.DrugCoded.ProductCode.HasValue())
        {
            var medList = MedicationService.SearchByNDC(request.MedicationDispensed.DrugCoded.ProductCode, msgFromDB.PatientID);
            hasNDC = (medList.Count() == 1);
            if (hasNDC) MedIDOfMatched = medList.First().MedicationID;
        }

        //Get DEA Schedule, throw it in a hidden field
        var deaSchedule = DEAClassification.NotScheduled;
        if (hasNDC || medMatchesOriginal)
        {
            if (!MedIDOfMatched.HasValue)
            {
                var origMedList = MedicationService.SearchByNDC(request.MedicationDispensed.DrugCoded.ProductCode, msgFromDB.PatientID);
                if (origMedList.Count() == 1) MedIDOfMatched = origMedList.First().MedicationID;
            }
            if (MedIDOfMatched.HasValue)
            {
               
                deaSchedule = MedicationService.GetDEAClassification(MedIDOfMatched.Value).DEASchedule ?? DEAClassification.NotScheduled;
                ((HtmlInputHidden)FindControl("hdnRenewDEASchedule")).Value = ((int)(deaSchedule)).ToString();
            }
        }

        var medData = new List<object>();
        var medReq = request.MedicationDispensed;


        int dea;
        bool requestIsValid = true;
        var pharmacyId = request.Pharmacy.PharmacyID.Where(id => id.NCPDPID.HasValue()).Select(id => id.NCPDPID).FirstOrDefault();
        var medName = request.MedicationDispensed.DrugDescription;
            
        var physicianID = WoundExpertUser.GetAssociatedPhysicianID(CurrentUser.UserID.Value, CurrentFacility.FacilityID);
        PhysicianTO physician = null;
        EpcsMedication epcsMedication = null;
        if (physicianID.HasValue)
        {
            physician = Physician.GetPhysician(physicianID.Value);
           
            var ndc = request.MedicationDispensed.DrugCoded.ProductCode;
            epcsMedication = Methods.GetAsyncResult(() => _epcsService.EpcsDrugCheckByNdc(medName, pharmacyId, ndc, physician.Address.State, CurrentFacility.FacilityID));
            if (epcsMedication != null && epcsMedication.PharmacyIsValid.HasValue)
            {
                if (int.TryParse(epcsMedication.DEASchedule, out dea))
                {
                    deaSchedule = (DEAClassification)dea;

                    if (deaSchedule >= DEAClassification.ScheduleI && deaSchedule <= DEAClassification.ScheduleV)
                    {
                        requestIsValid = epcsMedication.PharmacyIsValid.Value;
                        ((HtmlInputHidden)FindControl("hdnRenewDEASchedule")).Value = epcsMedication.DEASchedule;

                        //If EPCS med, they also need to include patient address and medication DEA Schedule
                        if (requestIsValid && (!request.Patient.Address.AddressLine1.HasValue() || !request.Patient.Address.City.HasValue() || !request.Patient.Address.State.HasValue() || !request.Patient.Address.Zip.HasValue()))
                        {
                            requestIsValid = false;
                        }
                    }
                }
            }
        }

        var isEpcs = InboxMessageMedicationService.IsEpcs(request.MedicationDispensed) ||
            deaSchedule == DEAClassification.ScheduleI || deaSchedule == DEAClassification.ScheduleII
           || deaSchedule == DEAClassification.ScheduleIIII || deaSchedule == DEAClassification.ScheduleIV
           || deaSchedule == DEAClassification.ScheduleV || deaSchedule == DEAClassification.MultipleValues;
        
        bool listContainsEPCS = false;
        bool duplicateControlledSubstance = false;

        if (isEpcs)
        {
            listContainsEPCS = true;
            var medList = MedicationService.SearchByNDC(medReq.DrugCoded.ProductCode, msgFromDB.PatientID);
            var med = medList.FirstOrDefault();
            if (med != null)
            {
                var admissionId = Admission.GetCurrentAdmissionIDForPatient(msgFromDB.PatientID.Value);
                duplicateControlledSubstance = PatientDocument.GetPatientMedications(admissionId).Any(x => x.Active && x.BaseMedicationName == med.BaseMedicationName);
            }
        }

        bool userCanEpcs = false;
        if (listContainsEPCS && physician != null)
        {
            var canEpcs = Methods.GetAsyncResult(() => _epcsService.UserCanEpcs(physician.NPI, CurrentFacility.FacilityID, CurrentUser.UserID.Value));
            userCanEpcs = canEpcs.EnrolledandActive;
        }

        //*****************Setting approval fields***************************/
        txtMedicationRequestedNotes_Renew_approve.Text = medReq.Note;
        txtRxRenewApproveNote.Text = string.Empty;
        if (isEpcs && string.IsNullOrWhiteSpace(medReq.Note) &&  !string.IsNullOrWhiteSpace(epcsMedication?.PharmacyNotePrefix) &&  epcsMedication.PharmacyNotePrefix.Equals("GHB:"))
        {
            lblMedicationRequestedNotes_Renew_approve.Visible = false;
            txtMedicationRequestedNotes_Renew_approve.Visible = true;
            regValMedicationNotes_renew_approve.Enabled = true;
            rfValMedicationNotes_renew_approve.Enabled = true;
            txtMedicationRequestedNotes_Renew_approve.Text = "GHB:";
        }
        else
        {
            lblMedicationRequestedNotes_Renew_approve.Visible = true;
            txtMedicationRequestedNotes_Renew_approve.Visible = false;
            regValMedicationNotes_renew_approve.Enabled = false;
            rfValMedicationNotes_renew_approve.Enabled = false;
        }

        lblMedicationRequested_Renew_approve.Text = ((Label)activeRow.FindControl("lblMedicationRequested_New")).Text;
        lblMedicationRequestedDatePrescribed_Renew_approve.Text = ((Label)activeRow.FindControl("lblMedicationRequestedDatePrescribed_New")).Text;
        lblMedicationRequestedInstructions_Renew_approve.Text = ((Label)activeRow.FindControl("lblMedicationRequestedInstructions_New")).Text;
        lblMedicationRequestedNotes_Renew_approve.Text = medReq.Note;
 
        lblMedicationRequestedOriginalFillCount_Renew_approve.Text = ((Label)activeRow.FindControl("lblMedicationRequestedOriginalFillCount_New")).Text;
        lblMedicationRequestedLastFilledDate_Renew_approve.Text = ((Label)activeRow.FindControl("lblMedicationRequestedLastFilledDate_New")).Text;
        lblMedicationRequestedFillsRequested_Renew_approve.Text = ((Label)activeRow.FindControl("lblMedicationRequestedFillsRequested_New")).Text;
        lblMedicationRequestedGeneric_Renew_approve.Text = ((Label)activeRow.FindControl("lblMedicationRequestedGeneric_New")).Text;

        txtRxRenewApproveRefills.Text = medReq.PharmacyRequestedRefills.HasValue ? medReq.PharmacyRequestedRefills.Value.ToString():"1";
        txtRxRenewApproveRefills.ReadOnly = false;

        //*****************Setting approval fields***************************//
        bool onlyFiveRefills = false;
        if (int.TryParse(((HtmlInputHidden)FindControl("hdnRenewDEASchedule")).Value, out dea))
        {
            if (dea == 2)
            {
                txtRxRenewApproveRefills.Text = "1";
                txtRxRenewApproveRefills.ReadOnly = true;
            }
            else if (3 <= dea && dea <= 5)
            {
                onlyFiveRefills = true;
            }
        }

        var validator = (RegularExpressionValidator)FindControl("valRegRxRenewApproveRefills");
        if (onlyFiveRefills)
        {
            validator.Text = "<br />* Number of Refills must be a number between 1 and 5";
            validator.ErrorMessage = "Number of Refills must be a number between 1 and 5.";
            validator.ValidationExpression = "^[1-5]$";
        }
        else
        {
            validator.Text = "<br />* Number of Refills must be a number between 1 and 99";
            validator.ErrorMessage = "Number of Refills must be a number between 1 and 99.";
            validator.ValidationExpression = "^(\\d){0,2}$";
        }
        

        //if we have an NDC or if the medication name matches the orig prescription exactly, and the pharmacy is valid, then we can approve refills.
        bool canApprove = requestIsValid && (hasNDC || medMatchesOriginal);

        if (!canApprove)
        {
            ToggleControl(activeRow, "btnRxRenewApprove", false);

        }

        if (!msgFromDB.PatientID.HasValue || msgFromDB.PatientID <= 0)
        {
            ToggleControl(activeRow, "btnRxRenewApproveWithChanges", false);

            if(isEpcs)
            {
               ToggleControl(activeRow, "btnRxRenewApprove", false);
            }
        }

         if (isEpcs && (physician== null || ((SureScriptsServiceLevel)physician.EPrescribeServiceLevel) < SureScriptsServiceLevel.EPCS) && !userCanEpcs)
        {
            //hide approve and approvewith changes buttons
            ToggleControl(activeRow, "btnRxRenewApprove", false);
            ToggleControl(activeRow, "btnRxRenewApproveWithChanges", false);
            //show error message to user
            ToggleControl(activeRow, "lblRenewalNonEprescibeWarning", true);

        } 

        StringBuilder sb = new StringBuilder();
        if (medReq.Diagnosis != null && medReq.Diagnosis.Count > 0)
        {
            foreach (var dx in medReq.Diagnosis)
            {
                if (dx.Primary != null && dx.Primary.Qualifier == "ABF")
                {
                    var icd10 = NetHealth.WoundExpert.Business.ICD10.Get(FormatICD10Code(dx.Primary.Value));
                    sb.AppendLine("Primary: " + icd10.ICD10Code + " - " + icd10.Description);
                }
                if (dx.Secondary != null && dx.Secondary.Qualifier == "ABF")
                {
                    var icd10 = NetHealth.WoundExpert.Business.ICD10.Get(FormatICD10Code(dx.Secondary.Value));
                    sb.AppendLine("<br>Secondary: " + icd10.ICD10Code + " - " + icd10.Description);
                }
            }
            sb.AppendLine("<br>");
        }

        var obj = new
        {
            description = medReq.DrugDescription,
            nationalDrugCode = medReq.DrugCoded.ProductCode,
            productCodeQualifier = medReq.DrugCoded.ProductCodeQualifier,
            potencyCode = medReq.Quantity.PotencyUnitCode.EncryptForQueryString(),
            numberOfUnits = medReq.Quantity.Value,
            potencyCodeString = medReq.Quantity.Value + Methods.GetAsyncResult(() => MedicationUIService.GetUnitOfMeasureDescription(medReq.Quantity.PotencyUnitCode,CurrentUser, CurrentFacility, true, false)),
            substitutions = medReq.Substitutions.Value.GetDescription(),
            strength = medReq.DrugCoded.Strength,
            strengthUOM = medReq.DrugCoded.StrengthUnits,
            strengthString = string.Format("{0} {1}", medReq.DrugCoded.Strength, medReq.DrugCoded.StrengthUnits),
            refillQuantity = medReq.PharmacyRequestedRefills?.ToString(),
            directions = medReq.Directions,
            note = medReq.Note,
            diagnosis = sb.ToString(),
            isControlled = isEpcs,
            isDuplicateEpcs = duplicateControlledSubstance
        };

        medData.Add(obj);

        ((HtmlInputHidden)activeRow.FindControl("hdnRenewUserCanEpcs")).Value = userCanEpcs.ToString().ToLower();
        ((HtmlInputHidden)activeRow.FindControl("hdnRenewRelatesToMessageId")).Value = data.RelatedItemID.ToString();
        ((HtmlInputHidden)activeRow.FindControl("hdnRenewRxChangeData")).Value = medData.ToJSON();

        ((HtmlInputHidden)activeRow.FindControl("hdnRenewPharmacy")).Value = BuildPharmacyString(request.Pharmacy);


        ((HtmlInputHidden)activeRow.FindControl("hdnRenewPharmacyId")).Value = pharmacyId;

        var pharmacyModel = Methods.GetAsyncResult(() => _pharmacyService.GetPharmacy(pharmacyId, CurrentFacility.FacilityID));
        ((HtmlInputHidden)activeRow.FindControl("hdnRenewPharmacyHasEpcs")).Value = pharmacyModel?.HasEpcs.ToString().ToLower();

        ((HtmlInputHidden)activeRow.FindControl("hdnRenewPatientId")).Value = data.PatientID.EncryptForQueryString();
        ((HtmlInputHidden)activeRow.FindControl("hdnRenewMessageId")).Value = data.InboxMessageID.EncryptForQueryString();


       ((HtmlContainerControl)activeRow.FindControl("trElectronicSignatures")).Visible = false;


        //Build Denial Reason Code Dropdown
        var DenialReasonListItems = new List<ListItem>();
        DenialReasonListItems.Add(new ListItem { Text = "", Value = "" });
        DenialReasonListItems.AddRange(SureScripts.SureScriptsDenialReasonCodeRenew.ToBindableList().OrderBy(reason => reason.Text));


        var ddlDenialReasonCode = (DropDownList)FindControl("ddlRenewDenialReasonCode");
        ddlDenialReasonCode.DataSource = DenialReasonListItems;
        ddlDenialReasonCode.DataTextField = "Text";
        ddlDenialReasonCode.DataValueField = "Value";
        ddlDenialReasonCode.DataBind();

        //if item is completed...load competed values and disable stuff
        if (IsAdminView || data.Completed.HasValue && data.Completed.Value)
        {

            //hide buttons
            ToggleControl(activeRow, "btnRxRenewApprove", false);
            ToggleControl(activeRow, "btnRxRenewApproveWithChanges", false);
            ToggleControl(activeRow, "btnRxRenewDeny", false);

            //hide requested meds
            ToggleControl(activeRow, "trRenewMedsRequested", false);
            ToggleControl(activeRow, "trRenewMedsRequested_DatePrescribed", false);
            ToggleControl(activeRow, "trRenewMedsRequested_Instructions", false);
            ToggleControl(activeRow, "trRenewMedsRequested_Note", false);
            ToggleControl(activeRow, "trRenewMedsRequested_Quantity", false);
            ToggleControl(activeRow, "trRenewMedsRequested_LastFill", false);

            ToggleControl(activeRow, "trRenewMedsRequested_Refills", false);

            ToggleControl(activeRow, "trRenewMedsRequested_Generic", false);

            //get response msg and load response
            if (data.ResponseItemID.HasValue)
            {
                var responseMessage = _ePrescriptionService.GetMessageMetadataForInbox(data.ResponseItemID.Value, CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;
                var msg = _sureScriptsLegacyConversion.GetMessageForInbox(responseMessage.MessageID.Value, CurrentUser.UserID, CurrentFacility.FacilityID) as RefillResponseMessage;
                var trRenewalResponseType = activeRow.FindControl("trRenewalResponseType");
                var lblrenewResponseType = activeRow.FindControl("lblrenewResponseType") as Label;
                if (trRenewalResponseType != null && lblrenewResponseType != null)
                {
                    trRenewalResponseType.Visible = true;
                    lblrenewResponseType.Text = msg.Response.ResponseType.GetDescription();
                    lblrenewResponseType.Visible = true;

                }

                if (msg.Response.ResponseType == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsResponseType.Denied)
                {
                    var trRenewalResponseDenialReason = activeRow.FindControl("trRenewalResponseDenialReason");
                    var lblRenewResponseDenialReason = activeRow.FindControl("lblRenewResponseDenialReason") as Label;
                    if (trRenewalResponseDenialReason != null && lblRenewResponseDenialReason != null)
                    {
                        lblRenewResponseDenialReason.Visible = true;
                        lblRenewResponseDenialReason.Text = msg.Response.DenialReason.GetDescription();
                        trRenewalResponseDenialReason.Visible = true;
                    }
                }
                if (!string.IsNullOrWhiteSpace(msg.Response.Note))
                {
                    var trRenewalResponseNote = activeRow.FindControl("trRenewalResponseNote");
                    var lblRenewResponseNote = activeRow.FindControl("lblRenewResponseNote") as Label;
                    if (lblRenewResponseNote != null)
                    {
                        lblRenewResponseNote.Visible = true;
                        lblRenewResponseNote.Text = msg.Response.Note;
                        trRenewalResponseNote.Visible = true;
                    }
                }

                //set fields from response

                ((Label)activeRow.FindControl("lblMedicationPrescribed_New")).Text = msg.MedicationDispensed.DrugDescription;
                ((Label)activeRow.FindControl("lblMedicationPrescribedDatePrescribed_New")).Text = msg.MedicationDispensed.WrittenDate.ToShortDateString();
                ((Label)activeRow.FindControl("lblMedicationPrescribedInstructions_New")).Text = msg.MedicationDispensed.Directions;
                ((Label)activeRow.FindControl("lblMedicationPrescribedNotes_New")).Text = msg.MedicationDispensed.Note;
                var UOMDescriptionResponse = Methods.GetAsyncResult(() => MedicationUIService.GetUnitOfMeasureDescription(msg.MedicationDispensed.Quantity.UnitOfMeasure,CurrentUser,CurrentFacility, true, true));
                ((Label)activeRow.FindControl("lblMedicationPrescribedOriginalFillCount_New")).Text = msg.MedicationDispensed.Quantity.Value + UOMDescriptionResponse;

                ((Label)activeRow.FindControl("lblMedicationPrescribedGeneric_New")).Text = AllowGenerics(msg.MedicationDispensed) ? "Yes" : "No";
                // Refills Prescribed
                lblMedicationPrescribedFillsRequested_New.Text = GetRefillText(msg.MedicationDispensed);

                // Prescribed medication last fill date - optional field for prescribed
                if (lblMedicationPrescribedLastFilledDate_New != null)
                {
                    if (msg.MedicationDispensed.LastFillDate.HasValue)
                        lblMedicationPrescribedLastFilledDate_New.Text = msg.MedicationDispensed.LastFillDate.Value.ToShortDateString();
                    else
                    {//hide last fill date
                        lblMedicationPrescribedLastFilledDate_New.Visible = false;
                        ToggleControl(activeRow, "trMedicationPrescribedLastFilledDate_New", false);
                    }
                }


                //get the tracking status
                ((HtmlTableRow)activeRow.FindControl("trEprescribeStatus_New")).Visible = true;
                int timeDifference = SessionManager.HourDifferenceBetweenPittsburgh;

                if (responseMessage.Status.HasValue)
                {
                    ((Label)activeRow.FindControl("lblEPrescribeStatus_New")).Text = responseMessage.Status.ToString() + " " + ((responseMessage.StatusDate.HasValue) ? responseMessage.StatusDate.Value.AddHours(timeDifference).ToString("M/dd/yyyy " + SessionManager.TimeDisplayFormat) : "");
                }
                else
                {
                    ((Label)activeRow.FindControl("lblEPrescribeStatus_New")).Text = "Sent " + ((responseMessage.DateReceived.HasValue) ? responseMessage.DateReceived.Value.AddHours(timeDifference).ToString("M/dd/yyyy " + SessionManager.TimeDisplayFormat) : "");
                }
            }
        }

       
    }

    

    private void setupPatientMatchDialog(IPatientSureScriptsMessage request)
    {
        if (request == null) return;

        ddlPatientMatchList.Items.Clear();
        lblSSPatientName.Text = request.Patient.Name.FormatNameLastFirst();
        lblSSPatientGender.Text = request.Patient.Gender;
        lblSSPatientDOB.Text = request.Patient.DateOfBirth.ToShortDateString();
        lblSSPatientAddress.Text = request.Patient.Address.FormattedAddress();
        if (request.Patient.PhoneNumbers.Count >= 1)
        {
            var number = request.Patient.PhoneNumbers[0].Number;
            if(!string.IsNullOrEmpty(number))
                lblSSPatientPhone.Text = number.Substring(0, 3) + "-" + number.Substring(3, 3) + "-" + number.Substring(6, 4);
        }


        var patients = Facility.GetAllPatients(FacilityID.Value);

        foreach (PatientTO patient in patients)
        {
            var patientDetails = _documentLibraryService.Find<PatientDocument>(patient.PatientID.Value);
            if (patientDetails == null)
                continue;
            ListItem patientOption = new ListItem();
            patientOption.Value = patientDetails.PatientID.ToString();
            patientOption.Text = patientDetails.LastName + ", " + patientDetails.FirstName + " " + patientDetails.MiddleName;
            patientOption.Attributes["sex"] = patientDetails.Gender;
            if (patientDetails.DateOfBirth.HasValue)
                patientOption.Attributes["dob"] = patientDetails.DateOfBirth.Value.ToShortDateString();
            patientOption.Attributes["title"] = patientDetails.LastName + ", " + patientDetails.FirstName + " " + patientDetails.MiddleName;
            patientOption.Attributes["address"] = FormatAddress(patientDetails.Address);
            patientOption.Attributes["phone"] = patientDetails.PhoneNumber.FormattedNumber;
            ddlPatientMatchList.Items.Add(patientOption);
        }

        lblPatientGender.Text = ddlPatientMatchList.Items[0].Attributes["sex"];
        lblPatientDOB.Text = ddlPatientMatchList.Items[0].Attributes["dob"];
        lblPatientAddress.Text = ddlPatientMatchList.Items[0].Attributes["address"];
        lblPatientPhone.Text = ddlPatientMatchList.Items[0].Attributes["phone"];
    }

    protected void dlSearchResults_EditCommand(object sender, DataListCommandEventArgs e)
    {
        int messageID = (int)dlSearchResults.DataKeys[e.Item.ItemIndex];
        //mark this message as read for this user in the database
        Inbox.MarkMessageRead(messageID, this.UserID);

        dlSearchResults.EditItemIndex = e.Item.ItemIndex;
        BindSearchResults(false);
    }

    protected void dlSearchResults_CancelCommand(object sender, DataListCommandEventArgs e)
    {
        BindSearchResults(true);
    }

    private void DisplayMedicationsRequested(TableRow activeRow, string changeRequestType, List<MedicationSegment> medicationsRequested, bool? isCompleted)
    {
        if (changeRequestType.HasValue() && changeRequestType != "P" && medicationsRequested.Any())
        {
            activeRow.FindControl("trMedicationRequestedTable").Visible = true;

            if (!IsAdminView && (isCompleted.HasValue && !isCompleted.Value) || !isCompleted.HasValue)
            {
                var ddlRxChangeMedicationRequested = (DropDownList)activeRow.FindControl("ddlRxChangeMedicationRequested");
                ddlRxChangeMedicationRequested.DataSource = medicationsRequested;
                ddlRxChangeMedicationRequested.DataTextField = "DrugDescription";
                ddlRxChangeMedicationRequested.DataValueField = "DrugDescription";
                ddlRxChangeMedicationRequested.DataBind();
            }
            else
            {
                ToggleControl(activeRow, "ddlRxChangeMedicationRequested", false);
                var blRxChangeMedicationRequested = (BulletedList)activeRow.FindControl("blRxChangeMedicationRequested");
                blRxChangeMedicationRequested.DataSource = medicationsRequested;
                blRxChangeMedicationRequested.DataTextField = "DrugDescription";
                blRxChangeMedicationRequested.DataValueField = "DrugDescription";
                blRxChangeMedicationRequested.DataBind();
            }

            var rptMedicationRequested = (Repeater)activeRow.FindControl("rptMedicationRequested");
            rptMedicationRequested.DataSource = medicationsRequested;
            rptMedicationRequested.DataBind();
        }
        else
        {
            activeRow.FindControl("trMedicationRequestedTable").Visible = false;
        }
    }

    private void DisplayDrugUseEvaluation(RepeaterItemEventArgs e, List<DrugUseEvaluationSegment> drugUseEvaluations)
    {
        var rptDrugUseEvaluations = (Repeater)e.Item.FindControl("rptDrugUseEvaluation");
        if (drugUseEvaluations.Any())
        {
            e.Item.Parent.Parent.FindControl("thDrugUseEvaluation").Visible = true;
            e.Item.FindControl("tdDrugUseEvaluation").Visible = true;
            rptDrugUseEvaluations.DataSource = drugUseEvaluations;
            rptDrugUseEvaluations.DataBind();
        }
    }

    protected void RxCancelSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            int messageID = (int)dlSearchResults.DataKeys[dlSearchResults.EditItemIndex];
            IInboxMessage data = Inbox.GetInboxMessage(messageID, UserID);


            if (!data.RelatedItemID.HasValue)
            {
                BindSearchResults(true);
                return;
            }
                   
            var msgFromDB = _ePrescriptionService.GetMessageMetadataForInbox(data.RelatedItemID.Value,CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;
            var response = _sureScriptsLegacyConversion.GetMessageForInbox(msgFromDB.MessageID.Value,CurrentUser.UserID, CurrentFacility.FacilityID) as RxCancelResponseMessage;
            var requestMessage = _ePrescriptionService.GetMessageMetadataForInbox(Convert.ToInt32(response.RelatesToMessageId),CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;
            var patientMedicationId = requestMessage.PatientMedicationId;

           
            if (msgFromDB == null || (msgFromDB != null && msgFromDB.MessageID == null))
            {
                msgFromDB = SureScripts.GetMessage(data.RelatedItemID.Value);
                response = (RxCancelResponseMessage)new MessageProxy().DigestMessage(msgFromDB.Message);
                requestMessage = SureScripts.GetMessage(Convert.ToInt32(response.RelatesToMessageId));
                patientMedicationId = requestMessage.PatientMedicationId;
            }

            if (response== null || !patientMedicationId.HasValue)
            {
                BindSearchResults(true);
                return;
            }

            var med = Medications.GetPatientMedication(patientMedicationId.Value);

            if (response.Response.ResponseType == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsResponseType.Approved)
            {
                med.CancelledStatus = MedicationCancelStatus.Cancelled;
                med.CancelledDate = DateTime.Now.AddHours(CurrentFacility.HourDifferenceBetweenPittsburgh);
                med.LastUpdated = med.CancelledDate;
                med.LastUpdatedBy = CurrentUser.UserID;
                Medications.UpdateCancelMedicationStatus(med);
                SureScripts.AcknowledgeCancelledMessage(data.RelatedItemID.Value, UserID);
                Inbox.MarkMessageComplete(data.InboxMessageID.Value, UserID, messageID);
                BindSearchResults(true);
            }
            else if (response.Response.ResponseType == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsResponseType.Denied)
            {
                med.CancelledStatus = MedicationCancelStatus.Denied;
                med.CancelMedicationDenialRaeson = response.Response.Note.HasValue() ? response.Response.Note : String.Empty;
                Medications.UpdateCancelMedicationStatus(med);
                SureScripts.AcknowledgeCancelledMessage(data.RelatedItemID.Value, UserID);
                Inbox.MarkMessageComplete(data.InboxMessageID.Value, UserID, messageID);
                BindSearchResults(true);
            }
        }
        catch (Exception ex)
        {
            _loggingService.LogWoundExpertException(new ExceptionTO
            {
                UserID = CurrentUser.UserID.Value,
                FacilityID = CurrentFacility.FacilityID,
                Time = DateTime.Now,
            }, ex, "Inbox: Failed while acknowledging cancel rx message");
            throw;
        }
    }

    protected void RxChangeModalOk_Click(object sender, EventArgs e)
    {
        HtmlInputHidden hdnChangeResponseType = (HtmlInputHidden)FindControl("hdnChangeResponseType");
        int messageId = (int)dlSearchResults.DataKeys[dlSearchResults.EditItemIndex];
        try
        {
            if (hdnChangeResponseType.Value == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsResponseType.Approved.ToString())
            {
                HtmlInputHidden hdnSelectedRxChangeIndex = (HtmlInputHidden)FindControl("hdnSelectedRxChangeIndex");
                int selectedMedicationIndex = 0;
                if (int.TryParse(hdnSelectedRxChangeIndex.Value, out selectedMedicationIndex))
                {
                    var result = InboxMessageMedicationService.SendApproveResponse(messageId, selectedMedicationIndex, CurrentUser.UserID.Value, CurrentFacility, SyncUserID, chkUpdateExistingPhysicianOrder.Checked);

                    // only if EPCS
                    if (result != null && result.IsEpcs)
                    {
                        var jsonObj = new { MessageType = "OpenEpcsWindow", patientId = result.PatientId, messageId = messageId, selectedIndex = selectedMedicationIndex, priorAuthorization = "" };
                        var jsonString = jsonObj.ToJSON();
                        Page.ClientScript.RegisterStartupScript(GetType(), "launchEpcsWindow", "$(function() { window.top.postMessage('" + jsonString + "', '*')});", true);
                    }
                }
                else
                {
                    HtmlInputText txtPriorAuthorizationCode = (HtmlInputText)FindControl("txtPriorAuthorizationCode");

                    var result = InboxMessageMedicationService.SendApproveResponse(messageId, -1, CurrentUser.UserID.Value, CurrentFacility, SyncUserID, false, false, txtPriorAuthorizationCode.Value);

                    // only if EPCS
                    if (result != null && result.IsEpcs)
                    {
                        var jsonObj = new { MessageType = "OpenEpcsWindow", patientId = result.PatientId, messageId = messageId, selectedIndex = selectedMedicationIndex, priorAuthorization = txtPriorAuthorizationCode.Value };
                        var jsonString = jsonObj.ToJSON();
                        Page.ClientScript.RegisterStartupScript(GetType(), "launchEpcsWindow", "$(function() { window.top.postMessage('" + jsonString + "', '*')});", true);
                    }
                }

            }
            else if (hdnChangeResponseType.Value == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsResponseType.Denied.ToString())
            {
                NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsDenialReasonCode? denialReason = null;
                String noteToPharmacy = String.Empty;

                TextBox txtRxChangePharmacyNote = (TextBox)FindControl("txtRxChangePharmacyNote");
                if (txtRxChangePharmacyNote != null)
                {
                    noteToPharmacy = txtRxChangePharmacyNote.Text.Sanitize();
                }

                DropDownList ddlDenialReasonCode = (DropDownList)FindControl("ddlDenialReasonCode");
                if (ddlDenialReasonCode != null && ddlDenialReasonCode.SelectedValue.HasValue())
                {
                    denialReason = (NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsDenialReasonCode)Enum.Parse(typeof(NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsDenialReasonCode), (ddlDenialReasonCode).SelectedValue);
                }

                InboxMessageMedicationService.SendDenyResponse(messageId, CurrentUser.UserID.Value, CurrentFacility, SyncUserID, noteToPharmacy, denialReason);
            }
            else if (hdnChangeResponseType.Value == NetHealth.WoundExpert.SureScriptsMessaging.SureScriptsResponseType.Validated.ToString())
            {
                var hdnSelectedRxChangeIndex = (HtmlInputHidden)FindControl("hdnSelectedRxChangeIndex");
                var validationdata = GetChangeValidatIonDate();

                InboxMessageMedicationService.SendValidatedChangeResponse(messageId, CurrentUser.UserID.Value, CurrentFacility, SyncUserID, validationdata);
            }

            BindSearchResults(true);
        }
        catch (Exception ex)
        {
            _loggingService.LogWoundExpertException(new ExceptionTO
            {
                UserID = CurrentUser.UserID.Value,
                FacilityID = CurrentFacility.FacilityID,
                Time = DateTime.Now,
            }, ex, $"Inbox: Failed while sending change response message for messageId:{messageId}");
            throw;
        }
    }

    #region Change Rx Helper Functions
    private List<ChangeResponseValidationData> GetChangeValidatIonDate()
    {
        var validationdata = new List<ChangeResponseValidationData>();

        if (requestCodeDivA.Visible)
        {
            var code = Enum.TryParse<ChangeValidationReasonCode>(resgistrationStatus.SelectedValue, out var reasonCode);
            validationdata.Add(new ChangeResponseValidationData() { MessageRequestSubCode = MessageRequestSubCode.A, ReasonCode = reasonCode, ValidationValue = licenseRequestCodeA.Text });
        }
        if (requestCodeDivB.Visible)
            validationdata.Add(new ChangeResponseValidationData() { MessageRequestSubCode = MessageRequestSubCode.B, ReasonCode = ChangeValidationReasonCode.GM, ValidationValue = deaRequestCodeB.Text });

        if (requestCodeDivC.Visible)
            validationdata.Add(new ChangeResponseValidationData() { MessageRequestSubCode = MessageRequestSubCode.C, ReasonCode = ChangeValidationReasonCode.GP, ValidationValue = deaRequestCodeC.Text });

        if (requestCodeDivD.Visible)
            validationdata.Add(new ChangeResponseValidationData() { MessageRequestSubCode = MessageRequestSubCode.D, ReasonCode = ChangeValidationReasonCode.GM, ValidationValue = stateControlSubstanceRequestCodeD.Text });

        if (requestCodeDivE.Visible)
            validationdata.Add(new ChangeResponseValidationData() { MessageRequestSubCode = MessageRequestSubCode.E, ReasonCode = ChangeValidationReasonCode.GP, ValidationValue = stateControlSubstanceRequestCodeE.Text });

        if (requestCodeDivF.Visible)
            validationdata.Add(new ChangeResponseValidationData() { MessageRequestSubCode = MessageRequestSubCode.F, ReasonCode = ChangeValidationReasonCode.GM, ValidationValue = dataWaiverRequestCodeF.Text });

        if (requestCodeDivG.Visible)
            validationdata.Add(new ChangeResponseValidationData() { MessageRequestSubCode = MessageRequestSubCode.G, ReasonCode = ChangeValidationReasonCode.GM, ValidationValue = npiRequestCodeG.Text });

        if (requestCodeDivH.Visible)
            validationdata.Add(new ChangeResponseValidationData() { MessageRequestSubCode = MessageRequestSubCode.H, ReasonCode = ChangeValidationReasonCode.GT, ValidationValue = enrollDateRequestCodeH.Text });

        if (requestCodeDivI.Visible)
            validationdata.Add(new ChangeResponseValidationData() { MessageRequestSubCode = MessageRequestSubCode.I, ReasonCode = ChangeValidationReasonCode.GQ, ValidationValue = taxonomyRequestCodeI.Text });

        if (requestCodeDivJ.Visible)
            validationdata.Add(new ChangeResponseValidationData() { MessageRequestSubCode = MessageRequestSubCode.J, ReasonCode = ChangeValidationReasonCode.GT, ValidationValue = enrollDateRequestCodeJ.Text });
        if (requestCodeDivL.Visible)
            validationdata.Add(new ChangeResponseValidationData() { MessageRequestSubCode = MessageRequestSubCode.L, ReasonCode = ChangeValidationReasonCode.GR, ValidationValue = supervisorRequestCodeL.SelectedValue });
        if (requestCodeDivM.Visible)
            validationdata.Add(new ChangeResponseValidationData() { MessageRequestSubCode = MessageRequestSubCode.M, ReasonCode = ChangeValidationReasonCode.GM, ValidationValue = certificateRequestCodeM.Text });

        return validationdata;
    }
    private void ClearChangeValidationData()
    {
        requiredLicenseCodeA.Text = string.Empty;
        resgistrationStatus.SelectedIndex = 0;
        deaRequestCodeB.Text = string.Empty;
        deaRequestCodeC.Text = string.Empty;
        stateControlSubstanceRequestCodeD.Text = string.Empty;
        stateControlSubstanceRequestCodeE.Text = string.Empty;
        dataWaiverRequestCodeF.Text = string.Empty;
        npiRequestCodeG.Text = string.Empty;
        enrollDateRequestCodeH.Text = string.Empty;
        taxonomyRequestCodeI.Text = string.Empty;
        enrollDateRequestCodeJ.Text = string.Empty;
        supervisorRequestCodeL.SelectedIndex =-1;
        certificateRequestCodeM.Text = string.Empty;

    }


      #endregion



    #region RenewalResponse V61

    protected void RxRenewModalOk_Click(object sender, EventArgs e)
    {
        int inboxMessageId = (int)dlSearchResults.DataKeys[dlSearchResults.EditItemIndex];
        try
        {
            int? numRefills = null;
            var messageId = InboxMessageMedicationService.GetMessageIdFromInbox(inboxMessageId, CurrentUser.UserID.Value);
            if (messageId == null)
                return;
            var responseType = Enum.TryParse<NetHealth.Services.EPrescriptionMessages.Enums.SureScriptsResponseType>(hdnRenewResponseType.Value, out var type) ? type : (NetHealth.Services.EPrescriptionMessages.Enums.SureScriptsResponseType?)null;
            if (!responseType.HasValue) return;

            var noteToPharmacy = string.Empty;
            var denialReason = string.Empty;
            var deaSchedule = hdnRenewDEASchedule.Value;

            if (responseType == NetHealth.Services.EPrescriptionMessages.Enums.SureScriptsResponseType.Denied)
            {
                noteToPharmacy = txtRxRenewPharmacyNote.Text.Sanitize();            
                denialReason = ddlRenewDenialReasonCode.SelectedValue;
            }
            else
            { 
                if (int.TryParse(txtRxRenewApproveRefills.Text, out var refills))
                {
                    numRefills = refills;
                }
                
                noteToPharmacy = txtRxRenewApproveNote.Text.Sanitize();
            }

            var result = InboxMessageMedicationService.SendRxRenewalApproveDenyResponse(CurrentFacility, messageId.Value, CurrentUser.UserID.Value, SyncUserID, responseType.Value,
                denialReason, noteToPharmacy, deaSchedule, numRefills);

            if (result != null && result.Success && result.IsEpcs && responseType != NetHealth.Services.EPrescriptionMessages.Enums.SureScriptsResponseType.Denied)
            {  
                var medNote = txtMedicationRequestedNotes_Renew_approve.Text.Sanitize();
                var jsonObj = new { MessageType = "OpenEpcsWindowRenew", patientId = result.PatientId, messageId = inboxMessageId, numrefills = result.NumRefills, medicationNote=medNote, approvalNote=noteToPharmacy };
                var jsonString = jsonObj.ToJSON();
                Page.ClientScript.RegisterStartupScript(GetType(), "launchEpcsWindow", "$(function() { window.top.postMessage('" + jsonString + "', '*')});", true);
            }

            BindSearchResults(true);
        }
        catch (Exception ex)
        {
            _loggingService.LogWoundExpertException(new ExceptionTO
            {
                UserID = CurrentUser.UserID.Value,
                FacilityID = CurrentFacility.FacilityID,
                Time = DateTime.Now,
            }, ex, $"Inbox: Failed while sending Renewal response message for InboxMessageId {inboxMessageId} ");
            throw;
        }
    }



    #endregion

    protected void dlSearchResults_UpdateCommand(object sender, DataListCommandEventArgs e)
    {
        TableRow activeRow = (TableRow)e.Item.Controls[1].Controls[0];
        int messageID = (int)dlSearchResults.DataKeys[e.Item.ItemIndex];

        IInboxMessage data = Inbox.GetInboxMessage(messageID, UserID);


        if (data.MessageType == InboxMessageType.AmendmentMessage)
        {
            InboxAmendmentMessage amendmentMessage = (InboxAmendmentMessage)data;
            submitAmendmentRequest(activeRow, amendmentMessage);
        }

        BindSearchResults(true);
    }
    /// <summary>
    /// Submits the amendment request.
    /// </summary>
    /// <param name="activeRow">The active row.</param>
    /// <param name="amendmentMessage">The amendment message.</param>
    private void submitAmendmentRequest(TableRow activeRow, InboxAmendmentMessage amendmentMessage)
    {
        try
        {
            amendmentMessage.InboxAmendmentMessageID = amendmentMessage.RelatedItemID;
            amendmentMessage.Status = (AmendmentMessageStatus)Convert.ToInt32(((RadioButtonList)activeRow.FindControl("rblAmendmentApprove")).SelectedValue);
            amendmentMessage.Reason = ((TextBox)activeRow.FindControl("txtAmendmentDenialReason")).Text;
            amendmentMessage.RequestDate = amendmentMessage.DateReceived;

            Inbox.MarkMessageComplete(amendmentMessage.InboxMessageID.Value, CurrentUser.UserID.Value, null);

            PatientCommunicationDocument document = new PatientCommunicationDocument();
            var documentFacilityOptions = DocumentFacilityOptionsFactory.CreateFor(document, CurrentFacility.FacilityID, CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.Multiple_Signatures));
            var patientDoc = _documentLibraryService.Find<PatientDocument>(amendmentMessage.PatientID.Value);
            document.Properties.Patient = new NetHealth.WoundExpert.DocumentUtilities.Patient(patientDoc.PatientID, patientDoc.FirstName, patientDoc.LastName);
            document.Properties.Patient.PatientNumber = patientDoc.PatientNumber;

            document.Properties.DocumentDate = DateTime.Now.ToShortDateString();
            document.Properties.FacilityID = CurrentFacility.FacilityID;
            document.Properties.FacilitySettingsInstanceID = CurrentFacility.Settings.SettingsInstanceID.Value;
            document.Properties.SyncUserID = SessionManager.SyncUserID;
            document.Properties.DateAdded = DateTime.Now;
            document.Properties.DateAddedUtc = document.Properties.DateAdded.ToUniversalTime();
            document.Properties.HoursFromPittsburgh = CurrentFacility.HourDifferenceBetweenPittsburgh;
            document.Properties.TimeZoneId = CurrentFacility.TimeZone?.Id;
            document.Properties.LastUpdated = document.Properties.DateAdded;
            document.Properties.User = new Person(CurrentUser.UserID, CurrentUser.FirstName, CurrentUser.LastName);
            document.Properties.Title = documentFacilityOptions.DocumentName;

            if (patientDoc.DateOfBirth.HasValue)
                document.Properties.Patient.PatientDOB = patientDoc.DateOfBirth.Value.ToShortDateString();


            document.ContactMadeBy = new Person(CurrentUser.UserID, CurrentUser.FirstName, CurrentUser.LastName);
            document.Date = DateTime.Today;
            document.Time = Convert.ToDateTime("1/1/1900 " + DateTime.Now.ToShortTimeString());
            var callType = _codeTableService.GetCodeTable("CallType", this.CurrentFacility.FacilityList, CodeTableSortBy.Code, false, this.CurrentFacility.FacilityID).FirstOrDefault(t => t.Description.Equals("Incoming Message"));
            if (callType != null)
            {
                document.CallTypeCode = Formatting.ToNullableInt(callType.Value);
                document.CallType = callType.Description;
            }

            //Replace linebreaks with newlines, remove extraneous closing tags, removes all other html markup
            var matchPattern = "&lt;[a-zA-Z0-9/]+&gt;";
            var body = Regex.Replace(amendmentMessage.MessageText, matchPattern, "")
                .Replace("\n", string.Empty)
                .Replace("<br />", "\n")
                .Replace("&nbsp;", " ")
                .Split(new char[] { '\n' }, StringSplitOptions.None);

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < body.Count(); i++)
            {
                var clean = body[i].Sanitize(new NSoup.Safety.Whitelist());
                if (i == body.Count() - 1)
                    sb.Append(clean);
                else
                    sb.AppendLine(clean);
            }

            var fromUser = Users.GetUser(amendmentMessage.FromUserID.Value).FormalName;
            document.Log = string.Format("Submitted By: {0} on behalf of {1}\nContent of Request:{2}\n{3}: {4}"
               , fromUser
               , document.Properties.Patient.FormalName
               , sb.ToString()
               , (amendmentMessage.Status == AmendmentMessageStatus.Approved) ? "Approval Action" : "Denial Reason"
               , amendmentMessage.Reason);

            document.ReadBack = false;
            document.ReminderProvided = false;
            document.AmendmentRequestID = amendmentMessage.InboxAmendmentMessageID;
            document.AmendmentRequest = true;
            document.AmendmentRequestDateTime = amendmentMessage.RequestDate;
            document.AmendmentRequestResponse = (int?)amendmentMessage.Status;
            document.AmendmentRequestSubmittedBy = fromUser; //patient or authorized rep
            document.AmendmentRequestReason = amendmentMessage.Reason;

            _documentLibraryService.Save(document);
        }
        catch (Exception e)
        {
            throw new Exception("Error Creating PatientCommunicationDocument: ", e);
        }
    }


    protected void btnReassignMessage_Click(object sender, EventArgs e)
    {
        string targetUserID = ddlReassignTo.SelectedValue;

        //If any rows are selected then reassign them
        if (hfSelectedRowList.Value.HasValue())
        {
            var selectedIDs = hfSelectedRowList.Value.Split(',');
            foreach (string inboxMessageID in selectedIDs)
            {
                Inbox.ReassignMessage(inboxMessageID.DecryptFromQueryStringAsInt32(), Convert.ToInt32(targetUserID), UserID, txtReassignNote.Text);
            }
        }

        BindSearchResults(true);
    }

    protected void btnErrorResponseSubmit_Click(object sender, EventArgs e)
    {
        //button(sender)->cell->activeRow
        TableRow activeRow = (TableRow)((WebControl)sender).Parent.Parent;
        DropDownList ddlErrorResponse = (DropDownList)activeRow.FindControl("ddlErrorResponse");
        HiddenField hfInboxMessageID = (HiddenField)activeRow.FindControl("hfInboxMessageID");

        InboxErrorResponseType responseType = (InboxErrorResponseType)Enum.Parse(typeof(InboxErrorResponseType), ddlErrorResponse.SelectedValue);
        int inboxMessageID = hfInboxMessageID.Value.DecryptFromQueryStringAsInt32();

        IInboxMessage message = Inbox.GetInboxMessage(inboxMessageID, UserID);

        var origMessage = _ePrescriptionService.GetMessageErrorMetadata(message.RelatedItemID.Value, CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;
        
        Document completedDoc = null;

        if (responseType == InboxErrorResponseType.CallPharmacy)
        {
            int? patientID = (origMessage.PatientID.HasValue) ? origMessage.PatientID.Value : message.PatientID.Value;

            if (!patientID.HasValue || !origMessage.MessageID.HasValue)
            {
                BindSearchResults(true);
                return;
            }

            var url = this.ResolveUrl("~/DocumentLibrary/AddDocument.aspx");
            url += "?DocumentType=PatientCommunicationDocument&MessageID=" + origMessage.MessageID.Value.EncryptForQueryString() + "&PatientID=" + patientID.Value.EncryptForQueryString();
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "openPatientCommunicationDocument", "CreateFullScreenModal('" + url + "');", true);
        }
        if (responseType == InboxErrorResponseType.PrintPrescription)
        {
            PhysicianOrdersDocument physOrdersDoc = null;
            PrescriptionDocument prescriptionDoc = null;

            Medication med = new Medication();
            if (origMessage.MessageID.HasValue)
                med = Medications.GetPatientMedicationBySureScriptsMessageID(origMessage.MessageID.Value);

            if (origMessage.PatientID.HasValue && origMessage.VisitID.HasValue) //new rx orig message
            {
                physOrdersDoc = _documentLibraryService.Find<PhysicianOrdersDocument>(origMessage.PatientID.Value, origMessage.VisitID.Value);
                prescriptionDoc = _documentLibraryService.Find<PrescriptionDocument>(origMessage.PatientID.Value, origMessage.VisitID.Value);
            }
            else if (origMessage.PatientID.HasValue && origMessage.DateReceived.HasValue) //refill orig message
            {
                DateTime dateFilter = origMessage.DateReceived.Value.Date;
                physOrdersDoc = _documentLibraryService.Find<PhysicianOrdersDocument>(origMessage.PatientID.Value, dateFilter, dateFilter.AddDays(1));
                prescriptionDoc = _documentLibraryService.Find<PrescriptionDocument>(origMessage.PatientID.Value, dateFilter, dateFilter.AddDays(1));
            }

            if (physOrdersDoc == null)
            {
                BindSearchResults(true);
                return;
            }

            if (prescriptionDoc == null)
            {
                prescriptionDoc = new PrescriptionDocument();
                prescriptionDoc.Medications = new List<Medication> { med };

                prescriptionDoc.Properties = CloneDocumentPropertiesForChildren(physOrdersDoc.Properties);
                prescriptionDoc.Properties.ParentDocumentID = physOrdersDoc.DocumentID;

                //Get the document name for the title
                DocumentFacilityOptions docFacilityOptions = DocumentFacilityOptionsFactory.CreateFor(typeof(PrescriptionDocument), CurrentFacility.FacilityID, CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.Multiple_Signatures));
                prescriptionDoc.Properties.Title = docFacilityOptions.DocumentName;
            }
            else
            {
                prescriptionDoc.Medications.Add(med);
            }

            var docID = _documentLibraryService.Save(prescriptionDoc);
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "openPrescriptionDetails", "CreateFullScreenModal('" + BuildPrescriptionViewerLink(docID) + "');", true);
            completedDoc = prescriptionDoc;
        }

        //sign document if appropriate
        int? userID = null;
        userID = Authentication.GetUserID(((TextBox)activeRow.FindControl("txtErrorResponseUserName")).Text, ((TextBox)activeRow.FindControl("txtErrorResponsePassword")).Text);

        if (CurrentFacility.Settings.HasSetting("ESignature") && userID.HasValue && completedDoc != null)
        {
            var result = _signatureService.GetPhysicianOrclinicianLicenseNumber(UserID, CurrentFacility.FacilityID);
            ICustomSignatureAction customSignatureDocument = completedDoc as ICustomSignatureAction;

            var signature = new ElectronicSignature()
            {
                DocumentID = completedDoc.DocumentID.Value,
                SignatureDateUtc = DateTime.UtcNow,
                Signee = new Person(userID, string.Empty, string.Empty)
            };

            completedDoc.AddSignature(signature);

            if (customSignatureDocument != null)
                customSignatureDocument.Sign(userID.Value, CurrentFacility, result.LicenseNumber, result.NPI);
            else
                _documentLibraryService.Sign(completedDoc.DocumentID.Value, userID.Value, CurrentFacility.TimeZone.Id, CurrentFacility.HourDifferenceBetweenPittsburgh, result.LicenseNumber, result.NPI);

            if (CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.ADVANCED_INSURANCE))
            {
                var hasAutoAuthDeduct = CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.AUTOMATIC_AUTHORIZATION_DEDUCTION);
                var hasRcm = CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.RCM);

                var visit = _visit.GetVisit(completedDoc.VisitID.Value);
                _advancedInsurance.SetAuthorizationPendingStatus(visit, InsuranceAuthorizationOccurrenceTypes.SignatureReqsMet, CurrentFacility.FacilityID, hasRcm,hasAutoAuthDeduct);
            }
        }

        //add once you figure all this stuff out
        Inbox.MarkMessageComplete(inboxMessageID, UserID, (int)responseType);

        BindSearchResults(true);
    }

    private string BuildPrescriptionViewerLink(DocumentID documentID)
    {
        var url = this.ResolveUrl("~/DocumentLibrary/ViewDocument.aspx");
        url += "?DocumentID=" + documentID.EncryptForQueryString();
        return url;
    }

    #region COMMAND BUTTON ROW HANDLERS

    //TODO: DO WE NEED ALL THESE SINCE REFORMAT?

    protected void btnMarkUnread_Click(object sender, EventArgs e)
    {
        //If any rows are selected mark them unread
        if (hfSelectedRowList.Value.HasValue())
        {
            var selectedIDs = hfSelectedRowList.Value.Split(',');
            foreach (string inboxMessageID in selectedIDs)
            {
                Inbox.MarkMessageUnRead(inboxMessageID.DecryptFromQueryStringAsInt32(), UserID);
            }
        }
        BindSearchResults(true);
    }

    protected void btnMarkRead_Click(object sender, EventArgs e)
    {
        //If any rows are selected mark them Read
        if (hfSelectedRowList.Value.HasValue())
        {
            var selectedIDs = hfSelectedRowList.Value.Split(',');
            foreach (string inboxMessageID in selectedIDs)
            {
                Inbox.MarkMessageRead(inboxMessageID.DecryptFromQueryStringAsInt32(), UserID);
            }
        }
        BindSearchResults(true);
    }

    protected void btnArchive_Click(object sender, EventArgs e)
    {
        //If any rows are selected mark them archived
        if (hfSelectedRowList.Value.HasValue())
        {
            var selectedIDs = hfSelectedRowList.Value.Split(',');
            foreach (string inboxMessageID in selectedIDs)
            {
                if (Archived)
                    Inbox.MarkMessageActive(inboxMessageID.DecryptFromQueryStringAsInt32());
                else
                    Inbox.MarkMessageArchived(inboxMessageID.DecryptFromQueryStringAsInt32());
            }
        }
        BindSearchResults(true);
    }

    #endregion COMMAND BUTTON ROW HANDLERS

    protected void SelectMatchedPatient_Click(object sender, EventArgs e)
    {
        int messageID = (int)dlSearchResults.DataKeys[dlSearchResults.EditItemIndex];
        var inboxMessage = Inbox.GetInboxMessage(messageID, UserID);
        SureScripts.ManuallyMatchPatient(inboxMessage.RelatedItemID.Value, Convert.ToInt32(ddlPatientMatchList.SelectedValue));
        BindSearchResults(false);
        if (hdnShowDivDeniedNewRxToFollowPopUp.Value == "1")
            Page.ClientScript.RegisterStartupScript(this.GetType(), "showFollowPopUp", "ShowCenteredDiv('divDeniedNewRxToFollowPopUp', true, 0, 0, true);", true);
    }

    private List<PhysicianTO> GetEPrescribeUsers()
    {
        List<PhysicianTO> eprescribePhysicians = new List<PhysicianTO>();
        if (FacilityID.HasValue)
        {
            var physicians = Facility.GetAllPhysicians(FacilityID.Value);
            foreach (var physician in physicians)
            {
                PhysicianTO fullPhysician = Physician.GetPhysician(physician.PhysicianID.Value);
                if (fullPhysician.SPI.HasValue())
                    eprescribePhysicians.Add(fullPhysician);
            }
        }
        return eprescribePhysicians;
    }

    private string FormatAddress(Address address)
    {
        System.Text.StringBuilder sbFormattedAddress = new System.Text.StringBuilder("");

        if (!string.IsNullOrEmpty(address.AddressLine1))
            sbFormattedAddress.Append(address.AddressLine1 + "<br />");

        if (!string.IsNullOrEmpty(address.AddressLine2))
            sbFormattedAddress.Append(address.AddressLine2 + "<br />");

        if (!string.IsNullOrEmpty(address.City))
            sbFormattedAddress.Append(address.City);
        if (!string.IsNullOrEmpty(address.State))
            sbFormattedAddress.Append(", " + address.State);
        if (!string.IsNullOrEmpty(address.ZipCode))
            sbFormattedAddress.Append(" " + address.ZipCode);
        if (!string.IsNullOrEmpty(address.ZipCode4))
            sbFormattedAddress.Append("-" + address.ZipCode4);

        return sbFormattedAddress.ToString();
    }

    private DocumentProperties CloneDocumentPropertiesForChildren(DocumentProperties originalProperties)
    {
        DocumentProperties clonedProperties = new DocumentProperties();

        clonedProperties.AccountNumber = originalProperties.AccountNumber;
        clonedProperties.Clinician = originalProperties.Clinician;
        clonedProperties.DateAdded = DateTime.Now;
        clonedProperties.DateAddedUtc = clonedProperties.DateAdded.ToUniversalTime();
        clonedProperties.HoursFromPittsburgh = originalProperties.HoursFromPittsburgh;
        clonedProperties.TimeZoneId = originalProperties.TimeZoneId;
        clonedProperties.DocumentApplicationProperties = originalProperties.DocumentApplicationProperties;
        clonedProperties.DocumentDate = originalProperties.DocumentDate;
        clonedProperties.FacilityID = originalProperties.FacilityID;
        clonedProperties.FacilitySettingsInstanceID = originalProperties.FacilitySettingsInstanceID;
        clonedProperties.LastUpdated = originalProperties.LastUpdated;
        clonedProperties.LastUpdatedBy = originalProperties.LastUpdatedBy;
        //clonedProperties.ParentDocumentID = originalProperties.DocumentID;   //The parent document ID of the child should be the original document ID
        clonedProperties.Patient = originalProperties.Patient;
        clonedProperties.PhysicalTherapist = originalProperties.PhysicalTherapist;
        clonedProperties.Physician = originalProperties.Physician;
        clonedProperties.SecondClinician = originalProperties.SecondClinician;
        //clonedProperties.Status = originalProperties.Status;  //Don't need to set the status
        clonedProperties.SyncUserID = originalProperties.SyncUserID;

        clonedProperties.User = originalProperties.User;
        clonedProperties.VisitID = originalProperties.VisitID;

        return clonedProperties;
    }


    private void ToggleControl(TableRow activeRow, string childControlId, bool show)
    {
            var childControl = activeRow?.FindControl(childControlId);
            if (childControl != null)
            {
                childControl.Visible = show;
            }
    }

    private string FormatICD10Code(string icd10Code)
    {
        if (icd10Code.Length > 3 && !icd10Code.Contains("."))
        {
            return icd10Code.Substring(0, 3) + "." + icd10Code.Substring(3);
        }
        else
        {
            return icd10Code;
        }
    }
}
