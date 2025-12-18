<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="UserControls_InboxMessage" Codebehind="InboxMessages.ascx.cs" %>
<%@ Register Src="~/DocumentLibrary/ElectronicSignatureEditor.ascx" TagPrefix="WoundExpert" TagName="ElectronicSignatureEditor" %>
<%@ Register Src="../UserControls/Medications.ascx" TagName="Medications" TagPrefix="WoundExpert" %>

<style type="text/css">
    .hollow {
        border: 1px solid #1779ba !important;
        color: #1779ba !important;
        background-color: transparent;
    }

    .float-right {
        float: right !important;
    }

    .primary {
        background-color: #1779ba;
        color: #fefefe;
    }

    .button {
        display: inline-block;
        /*vertical-align: middle;*/
        margin: 0 0 1rem 0;
        font-family: inherit;
        /*padding: .85em 1em;*/
        -webkit-appearance: none;
        border: 1px solid transparent;
        border-radius: 0;
        -webkit-transition: background-color .25s ease-out,color .25s ease-out;
        /*transition: background-color .25s ease-out,color .25s ease-out;*/
        font-size: .9rem;
        /*line-height: 1;*/
        text-align: center;
        cursor: pointer;
        /*background-color: #1779ba;*/
        color: #fefefe;
    }

    #inboxMainTabs ul {
        margin: 0;
        padding: 0;
        list-style: none;
    }

    #inboxMainTabs li {
        float: left;
        background: url("../images/dashboardimages/l.gif") no-repeat left top;
        margin: 0;
        margin-left: 0px;
        padding: 0 0 0 9px;
    }

    #inboxMainTabs a {
        float: left;
        display: block;
        background: url("../images/dashboardimages/r.gif") no-repeat right top;
        padding: 5px 15px 4px 6px;
        text-decoration: none;
        font-weight: bold;
        color: #5F6D7E;
        line-height: normal;
    }

    #medicationRequestedTable {
        border: 1px solid black;
        border-collapse: collapse;
        width: 100%;
        table-layout: fixed;
    }

    #medicationRequestedTable > tr:not(:last-child) > td,
    #medicationRequestedTable > tbody > tr:not(:last-child) > td {
        border-bottom: solid 1px #999;
    }

    #medicationRequestedTable > tr:nth-child(even),
    #medicationRequestedTable > tbody > tr:nth-child(even) {
      background-color: #DDDDDD;
    }

    .fixed-table {
        width: 100%;
        table-layout: fixed;
        border-collapse: collapse;
    }

    .drug-use-table > tr:not(:last-child) > td,
    .drug-use-table > tbody > tr:not(:last-child) > td {
        border-bottom: solid 1px #999;
    }

    .button-container {
        margin: 10px 0;
        text-align: center;
    }

    .error-msg {
        display: none;
        margin: 5px 0;
        text-align: center;
        width: 100%;
    }

    .disp-label {
        display: block;
        margin-top: 5px;
        font-size: 0.8em;
        font-style: italic;
    }

    .TwoCells > table,
    #divRxRenewApprove table {
        width: 100%;
        line-height: 12px;
    }

    #divRxRenewApprove table tr > td:first-child {
        width: 180px;
    }

    /* Commented Backslash Hack
  hides rule from IE5-Mac \*/ #inboxMainTabs a {
        float: none;
    }
        /* End IE5-Mac hack */ #inboxMainTabs a:hover {
            color: #333;
            display: block;
            text-decoration: none;
            font-weight: bold;
            padding: 5px 15px 4px 6px;
            line-height: normal;
        }

    #inboxMainTabs #current {
        background-image: url("../images/dashboardimages/l_on.gif");
        border-width: 0;
    }

        #inboxMainTabs #current a {
            background-image: url("../images/dashboardimages/r_on.gif");
            color: #FFFFFF;
            line-height: normal;
        }

    .RefillValidation {
    }

        .RefillValidation ul {
            padding-left: 0;
        }

    .NoMargin input[type='checkbox'] {
        margin: 0;
    }

    .displayBlock {
        display: block !important;
    }

    .rxChangeApprove, .rXChangeDeny, .rxChangeApprovedWithChanges {
        margin: 0 10px 0 10px !important;
    }

    tr.InboxMedicationRow td {
        text-align: left;
    }
    ul.MedicationRequestedReadOnly{
        list-style: none;
        padding: 0px !important;
        margin: 0px !important;
    }
    .NotesPharmacy {
       overflow-y: auto;
       max-height: 300px;
    }
    .borderStyle {
        padding:10px;
        border:1px solid black;
        margin-bottom: 5px;
    }
    .paddingBottom {
    padding-bottom: 15px;
    }
    .marginText {
        margin-right: 10px;
    }
    @media only screen and  (max-device-width : 768px) {
        .editLinkSettingsIpad {
            width: 37%;
        }
    }

</style>

<asp:HiddenField ID="hdnShowDivDeniedNewRxToFollowPopUp" runat="server" Value="0" />
<asp:HiddenField ID="hdnCurrentTab" runat="server" Value="" />
<div class="minimizeDown inboxmailtabs" style="height: 16px;" id="inboxMainTabs">
    <ul id='ulInboxTabTypes'>
        <li tabtype="tabInboxActiveMessages" id="current"><a href="javascript:void(null);"
            onclick="PsuedoSwitchTabs('tabInboxActiveMessages', 'tabInbox');">
            <asp:Label ID="lblActive" Text="Active" runat="server" /></a></li>
        <li tabtype="tabInboxArchivedMessages"><a href="javascript:void(null);" onclick="PsuedoSwitchTabs('tabInboxArchivedMessages', 'tabInbox');">Archived</a></li>
        <li tabtype="tabInboxSentMessages" id="sent" runat="server"><a href="javascript:void(null);" onclick="PsuedoSwitchTabs('tabInboxSentMessages', 'tabInbox');">Sent</a></li>
        <li tabtype="tabInboxAssignedMessages" id="assigned" runat="server"><a href="javascript:void(null);" onclick="PsuedoSwitchTabs('tabInboxAssignedMessages', 'tabInbox');">
            <asp:Label ID="lblAssigned" runat="server" Text="Assigned" /></a></li>
    </ul>
    <span class="editLinkSettingsIpad" style="float:right;">
        <a id="lnkSettings" runat="server" href="../Inbox/UserSettings.aspx" style="background: none; color: #001779; font-weight: inherit; padding-right: 0;">
            <img class="vc" alt="+" src="../images/btn_add.gif">
            Edit User Inbox Settings
        </a>
    </span>
    <div id="divMedicationTypeTabsSpacer" class="cl minimize" style="border-top: 2px solid #3D5BB1; display: block;">
        &nbsp;
    </div>
</div>
<div class="centered Pager" style="padding-bottom: 20px; padding-top: 20px;">
    <table id="tblHeaderPager" runat="server" align="Center" width="600px">
        <tr>
            <td width="45%">
                <asp:LinkButton ID="lnkPreviousPageHeader" runat="server" OnClick="PrevPage_Click"
                    Text="&lt; Previous Page" Visible="False">
                </asp:LinkButton>&nbsp;
            </td>
            <td width="10%">&nbsp;
            </td>
            <td width="45%">
                <asp:LinkButton ID="lnkNextPageHeader" runat="server" OnClick="NextPage_Click" Text="Next Page &gt;"
                    Visible="False">
                </asp:LinkButton>&nbsp;
            </td>
        </tr>
    </table>
</div>
<div id="tabInboxActiveMessages" tabtype="tabInboxActiveMessages">
    <div id="divActiveNoResults" runat="server" class="centered" visible="False">
        <span>Your search did not return any results. Please try again.</span>
    </div>
    <div id="divCommandButtonRow" style="padding-bottom: 10px;" runat="server">
        <asp:HiddenField ID="hfSelectedRowList" runat="server" Value="" />
        <asp:ImageButton ID="btnMarkUnread" runat="server" ImageUrl="~/images/btn_MarkUnread.gif"
            Text="Mark Unread" OnClientClick="return SetSelectedRows();" OnClick="btnMarkUnread_Click" AlternateText="mark unread" />
        <asp:ImageButton ID="btnMarkRead" runat="server" ImageUrl="~/images/btn_MarkRead.gif"
            Text="Mark Read" OnClientClick="return SetSelectedRows();" OnClick="btnMarkRead_Click" AlternateText="mark read" />
        <asp:Button ID="btnArchive" runat="server" Text="Archive" Visible="false" OnClick="btnArchive_Click" />
        <asp:Label runat="server" ID="lblMoveMessage" AssociatedControlID="ddlMoveMessageTo" Text="Move message to:"></asp:Label>&nbsp;<WoundExpert:DropDownList ID="ddlMoveMessageTo" runat="server"
            onchange="ddlMoveMessageTo(); return  false;" Style="width: 250px;" />
    </div>
    <asp:DataList ID="dlSearchResults" runat="server" ExtractTemplateRows="true" DataKeyField="InboxMessageID"
        Width="100%" HorizontalAlign="center" CssClass="SearchResults" EditItemStyle-CssClass="SearchResultsEdit"
        OnItemDataBound="dlSearchResults_ItemDataBound" OnEditCommand="dlSearchResults_EditCommand"
        OnCancelCommand="dlSearchResults_CancelCommand" OnUpdateCommand="dlSearchResults_UpdateCommand">
        <HeaderStyle CssClass="CalendarHeader" />
        <ItemStyle CssClass="x" />
        <AlternatingItemStyle CssClass="x" />
        <FooterStyle CssClass="CalendarHeader" />
        <HeaderTemplate>
            <asp:Table ID="Table1" runat="server">
                <asp:TableRow ID="TableRow1" runat="server">
                    <asp:TableHeaderCell ID="TableHeaderCell0" runat="server"></asp:TableHeaderCell>
                    <asp:TableHeaderCell ID="TableHeaderCell1" runat="server" Width="160px">Date</asp:TableHeaderCell>
                    <asp:TableHeaderCell ID="TableHeaderCell2" runat="server" Width="120px">To</asp:TableHeaderCell>
                    <asp:TableHeaderCell ID="TableHeaderCell3" runat="server" Width="120px">From</asp:TableHeaderCell>
                    <asp:TableHeaderCell ID="TableHeaderCell4" runat="server">Subject</asp:TableHeaderCell>
                    <asp:TableHeaderCell ID="TableHeaderCell5" runat="server" Width="70px">Status</asp:TableHeaderCell>
                </asp:TableRow>
            </asp:Table>
        </HeaderTemplate>
        <ItemTemplate>
            <asp:Table ID="Table2" runat="server">
                <asp:TableRow ID="TableRow2" CssClass="hoverable alignC" runat="server">
                    <asp:TableCell ID="TableCell0" runat="server">
                        <asp:HiddenField runat="server" ID="hfInboxMessageID" />
                        <asp:HiddenField runat="server" ID="hfUnreassignable" Value="0" />
                        <asp:Label runat="server" ID="lblRowCheckBox" CssClass="NonVisible" AssociatedControlID="cbRowSelected" />
                        <WoundExpert:CheckBox ID="cbRowSelected" runat="server" Checked="false" />
                    </asp:TableCell>
                    <asp:TableCell ID="TableCell1" runat="server">
                        <asp:Label runat="server" ID="lblMessageDateReceived"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell ID="TableCell2" runat="server">
                        <asp:Label runat="server" ID="lblMessageToName"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell ID="TableCell3" runat="server">
                          <%#Eval("FromName")%>
                    </asp:TableCell>
                    <asp:TableCell ID="TableCell4" runat="server" HorizontalAlign="Left">
                        <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="false" CommandName="Edit"
                            Text=''></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell ID="TableCell5" runat="server">
                        <asp:Label runat="server" ID="lblMessageStatus"></asp:Label>
                    </asp:TableCell>
                   
                </asp:TableRow>
            </asp:Table>
        </ItemTemplate>
        <EditItemTemplate>
            <asp:Table ID="tblEditItem" runat="server">
                <asp:TableHeaderRow CssClass="CalendarHeader OpenEditRow" runat="server">
                    <asp:TableHeaderCell ID="TableHeaderCell0" runat="server">
                        <asp:HiddenField runat="server" ID="hfInboxMessageID" />
                        <asp:HiddenField runat="server" ID="hfDirectMessageID" Value="" />
                        <asp:HiddenField runat="server" ID="hfUnreassignable" Value="0" />
                        <asp:HiddenField runat="server" ID="hfDEASchedule" Value="0" />
                        <asp:HiddenField runat="server" ID="hfFromUserID" Value="" />
                        <asp:HiddenField runat="server" ID="hfPatientID" Value="" />
                        <asp:Label runat="server" ID="lblRowCheckBox" CssClass="NonVisible" AssociatedControlID="cbRowSelected" />
                        <WoundExpert:CheckBox ID="cbRowSelected" runat="server" Checked="true" CssClass="NoMargin" />
                    </asp:TableHeaderCell>
                    <asp:TableHeaderCell ID="TableHeaderCell1" runat="server">
                        <asp:Label runat="server" ID="lblMessageDateReceived"></asp:Label>
                    </asp:TableHeaderCell>
                    <asp:TableHeaderCell ID="TableHeaderCell2" runat="server">
                        <asp:Label runat="server" ID="lblMessageToName"></asp:Label>
                    </asp:TableHeaderCell>
                    <asp:TableHeaderCell ID="TableHeaderCell3" runat="server">
                        <asp:Label runat="server" ID="lblFromName"><%#Eval("FromName")%></asp:Label>
                    </asp:TableHeaderCell>
                    <asp:TableHeaderCell ID="TableHeaderCell4" runat="server" CssClass="alignL">
                        <asp:Label ID="lblSubject" runat="server" Text=''></asp:Label>
                    </asp:TableHeaderCell>
                    <asp:TableHeaderCell ID="TableHeaderCell5" runat="server">
                        <asp:Label runat="server" ID="lblMessageStatus"></asp:Label>
                    </asp:TableHeaderCell>
                    <%--<asp:TableHeaderCell ID="TableHeaderCell6" runat="server" Style="background-color: #D0D0D0;
            color: #000000">
            <asp:LinkButton runat="server" ID="lnkEditReassign" CausesValidation="false" Text="Reassign"
              OnClientClick="OpenReassignWindow(this); return false;" Style="color: #7F5340" />
          </asp:TableHeaderCell>--%>
                </asp:TableHeaderRow>
                <asp:TableRow ID="trCloseRow" runat="server">
                    <asp:TableCell ID="TableCell8" runat="server" ColumnSpan="3">
                        <em>
                            <asp:Label ID="lblCompletedDescription" runat="server"></asp:Label></em>
                    </asp:TableCell>
                    <asp:TableCell ID="TableCell0" runat="server" ColumnSpan="3">
                        <span style="float: right;">
                            <asp:HyperLink ID="lnkPrint" runat="server" NavigateUrl="javascript:void(null);" Visible="false">Print</asp:HyperLink>
                            &nbsp;
                            <asp:HyperLink ID="lnkReply" NavigateUrl="javascript:void(null);" runat="server"
                                onclick="lnkReply_Clicked(this);" Visible="false">Reply</asp:HyperLink>
                            &nbsp;
                             <asp:HyperLink ID="lnkForward" NavigateUrl="javascript:void(null);" runat="server"
                                 onclick="lnkReply_Clicked(this, true);" Visible="false">Forward</asp:HyperLink>
                            &nbsp;
                            <asp:LinkButton runat="server" ID="lnkCloseRow" CausesValidation="false" Text="Close"
                                CommandName="Cancel" />
                        </span>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trViewAttachment" runat="server">
                    <asp:TableCell ID="TableCell7" runat="server" Style="padding-top: 5px; padding-left: 5px;" ColumnSpan="6">
                        <asp:HyperLink runat="server" ID="lnkAttachment"><img src="../images/icn_print.gif" alt="View Attachment" id="imgViewAttachment" style="vertical-align:bottom;">View Attachment</asp:HyperLink>
                        <asp:Literal runat="server" ID="litDirectAttachments"></asp:Literal>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trPatientInformation" runat="server">
                    <asp:TableCell ID="tdPatientInformation" runat="server" Style="padding-top: 5px; padding-left: 5px;" ColumnSpan="6">
                        <asp:Literal runat="server" ID="litPatientInformation"></asp:Literal>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trAssociatedPatient" runat="server">
                    <asp:TableCell Style="padding-top: 5px; padding-left: 5px;" ColumnSpan="6">
                        <asp:Label ID="lblAssociatedPatient" runat="server" />
                        &nbsp;
                    <a href="javascript:void(null);" onclick="AssociatedPatientEditClick(this);">Edit
                    </a>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trAssociateWithPatient" runat="server">
                    <asp:TableCell Style="padding-top: 5px; padding-left: 5px;" ColumnSpan="6">
                        Send to Patient Communication Log:
                    <WoundExpert:DropDownList ID="ddlAssociateWithPatient" runat="server" />
                        <a href="javascript:void(null);" onclick="AssociatePatient(this);">
                            <img src="../images/btn_save.gif" alt="Save" style="vertical-align: bottom;" />
                        </a>
                        <label class="CallOut PatientCommMessage" style="display: none">
                            *<br />
                            Changing the patient association will remove any existing patient communication logged for this message.</label>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trAddToPatientCommunicationLog" runat="server">
                    <asp:TableCell ID="tdAddToPatientCommunicationLog" Style="padding-top: 5px; padding-left: 5px;" ColumnSpan="6">
                        <a id="lnkAddToPatientCommunicationLog" runat="server" href="javascript:void(null);" onclick="AddToPatientCommunicationLog(this);">Add to Patient Communication Log
                        </a>
                        <label id="lblPatCommLogStatus" runat="server" class="PatCommLogStatusLabel" style="font-style: italic" />
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trInboxEditStandard" runat="server">
                    <asp:TableCell ID="TableCell1" runat="server" ColumnSpan="6" Style="padding: 10px;">
                        <asp:Label ID="lblMessageText" runat="server"></asp:Label>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trInboxEditRefillPharmacistNote" runat="server" Visible="false">
                    <asp:TableCell ColumnSpan="6">
                        <asp:Label ID="lblPharmacistNote" runat="server" Style="font-style: italic" />
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trInboxEditReassignmentTrail" runat="server" Visible="false">
                    <asp:TableCell ColumnSpan="6">
                        <asp:Label ID="lblReassignmentNote" runat="server" Style="font-style: italic" />&nbsp;
                        <a id="lnkGetFullReassignmentTrail" runat="server" href="javascript:void(null);">(Show
                            All Reassignments)</a>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trInboxEditErrorInformation" runat="server" Visible="false">
                    <asp:TableCell ColumnSpan="6">
                        <span runat="server" id="spnPrescriptionLnkContainer" visible="false">Please call pharmacy
                            or use link below to print all unsent prescriptions.<br />
                            <asp:HyperLink runat="server" ID="lnkPrescriptionPage"><img src="../images/icn_print.gif" id="Img1" style="vertical-align:bottom;" alt="print">View Prescriptions</asp:HyperLink>
                        </span>
                        <table width="100%">
                            <tr>
                                <td class="TwoCells vt">
                                    <table>
                                        <tr>
                                            <td valign="top">Patient:
                                            </td>
                                            <td valign="top">
                                                <asp:HyperLink ID="lnkErrorPatientNameDetails" runat="Server" Style="text-decoration: underline; vertical-align: top; line-height: 12px;" />
                                                &nbsp; <a id="lnkErrorPatientPictureButton" runat="server" href="javascript:void(null);"
                                                    onclick="ShowCenteredDiv('divPatientPicture', true, 0, 0, true);" visible="False"
                                                    style="vertical-align: middle;">
                                                    <img src="../images/icn_info.gif" height="18" style="vertical-align: top; line-height: 12px;"
                                                        alt="View patient picture" />
                                                </a>
                                                <asp:Label ID="lblErrorPatientNameDetails" runat="server" Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Patient Number:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblErrorPatientNumber" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Patient Sex:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblErrorPatientGender" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Patient Date of Birth:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblErrorPatientDOB" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Visit/Refill Date:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblErrorVisitDate" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td class="vd">&nbsp;
                                </td>
                                <td class="TwoCells vt">
                                    <table>
                                        <tr id="trPrescriptionType" runat="server">
                                            <td>Prescription Type:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblErrorPrescriptionType" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Medication Prescribed:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblErrorMedicationPrescribed" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Number of Refills:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblErrorFills" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Number of Units:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblErrorUnits" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top">Pharmacy:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblErrorPharmacy" runat="server" /><br />
                                                <asp:Label ID="lblErrorPharmacyPhone" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trInboxEditRefillResponse" runat="server" Visible="false">
                    <asp:TableCell ColumnSpan="6">
                        <div id="divPatientNotFoundWarning" runat="server" visible="false" width="100%" style="background-color: #FFF5CF;">
                            <asp:Label ID="lblPatientNotFoundWarning" runat="server" CssClass="CallOut" Style="text-align: center; display: block;">Warning: This patient can not be found. <a id="lnkMatchPatient" href="javascript:void(null);" onclick="ShowCenteredDiv('divPatientMatch', true, 0, 0, true);">Match Patient</a></asp:Label>
                        </div>
                        <div id="divPatientManuallyMatchedWarning" runat="server" visible="false" width="100%"
                            style="background-color: #FFF5CF;">
                            <asp:Label ID="Label2" runat="server" CssClass="CallOut" Style="text-align: center; display: block;">This patient was manually matched. <a id="lnkMatchPatient2" href="javascript:void(null);" onclick="ShowCenteredDiv('divPatientMatch', true, 0, 0, true);">Edit Match Patient</a></asp:Label>
                        </div>
                        <br />
                        <table style="width: 100%;">
                            <tr>
                                <td class="TwoCells vt">
                                    <table>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Patient:
                                            </td>
                                            <td valign="top">
                                                <span runat="server" id="spnPatientLnkContainer">
                                                    <asp:HyperLink ID="lnkPatientNameDetails" runat="Server" Style="text-decoration: underline; vertical-align: top; line-height: 12px;" />
                                                    &nbsp; <a id="lnkPatientPictureButton" runat="server" href="javascript:void(null);"
                                                        onclick="ShowCenteredDiv('divPatientPicture', true, 0, 0, true);" visible="False"
                                                        style="vertical-align: middle;">
                                                        <img src="../images/icn_info.gif" height="18" style="vertical-align: top; line-height: 12px;"
                                                            alt="View patient picture" />
                                                    </a></span>
                                                <asp:Label ID="lblPatientName" runat="server" Visible="false" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Patient Number:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPatientNumber" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Patient Sex:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPatientGender" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Patient Date of Birth:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPatientDOB" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Medication Requested:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequested" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Date Prescribed:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedDatePrescribed" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Instructions:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedInstructions" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Note to Pharmacist:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedNotes" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Original Quantity:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedOriginalFillCount" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Last Fill Date:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedLastFilledDate" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Dispensings Requested:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedFillsRequested" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Allow Generic:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedGeneric" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Medication Prescribed:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribed" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Date Prescribed:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedDatePrescribed" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Instructions:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedInstructions" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Note to Pharmacist:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedNotes" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Original Quantity:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedOriginalFillCount" runat="server" />
                                            </td>
                                        </tr>
                                        <tr runat="server" id="trMedicationPrescribedLastFilledDate">
                                            <td valign="top" style="white-space: nowrap">Last Fill Date:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedLastFilledDate" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Dispensings Requested:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedFillsRequested" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Allow Generic:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedGeneric" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                        <tr style="white-space: nowrap">
                                            <td valign="top">Pharmacy:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPharmacy" runat="server" /><br />
                                                <asp:Label ID="lblPharmacyAddress" runat="server" /><br />
                                                <asp:Label ID="lblPharmacyPhone" runat="server" />
                                            </td>
                                        </tr>
                                        <tr style="white-space: nowrap">
                                            <td valign="top">Prescriber:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPrescriber" runat="server" /><br />
                                                <asp:Label ID="lblPrescriberAddress" runat="server" /><br />
                                                <asp:Label ID="lblPrescriberPhone" runat="server" />
                                            </td>
                                        </tr>                                       
                                        <tr id="trEprescribeStatus" style="display: none" runat="server">
                                            <td valign="top" style="white-space: nowrap">E-Prescribe Status:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblEPrescribeStatus" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td class="vd">&nbsp;
                                </td>
                                <td class="TwoCells vt">
                                    <table width="100%">
                                        <tr id="trResponse" runat="server">
                                            <td>
                                                <asp:Label ID="lblResponse" runat="server" Text="Response:" AssociatedControlID="ddlResponse" />
                                            </td>
                                            <td>
                                                <WoundExpert:DropDownList ID="ddlResponse" runat="server" onchange="ddlResponseChanged();" />
                                            </td>
                                        </tr>
                                        <tr id="trResponseFillsRow" runat="server">
                                            <td>
                                                <asp:Label ID="lblFills" runat="server" Text="Total Dispensings:" AssociatedControlID="txtFills" />
                                            </td>
                                            <td>
                                                <WoundExpert:TextBox ID="txtFills" runat="server" Width="25px" />
                                                <asp:RegularExpressionValidator ID="valFills" runat="server" Display="dynamic" ControlToValidate="txtFills"
                                                    CssClass="CallOut" EnableClientScript="true" ValidationExpression="^([1-9])(\d){0,1}$"
                                                    Text="*<br />Total Dispensings must be a number between 1 and 99" ErrorMessage="Total Dispensings must be a number between 1 and 99."
                                                    ValidationGroup="RefillResponseValidation" />
                                                <asp:RequiredFieldValidator ID="valReqFills" runat="server" Text="* Total Dispensings is required"
                                                    ErrorMessage="Total Dispensings is required." ControlToValidate="txtFills" CssClass="CallOut"
                                                    ValidationGroup="RefillResponseValidation" />
                                            </td>
                                        </tr>
                                        <tr id="trResponseDenialReasonRow" runat="server">
                                            <td>
                                                <asp:Label ID="lblDenialReason" runat="server" Text="Denial Reason:" AssociatedControlID="ddlDenialReason" />
                                            </td>
                                            <td>
                                                <WoundExpert:DropDownList ID="ddlDenialReason" runat="server" Style="width: 180px;" />
                                            </td>
                                        </tr>
                                        <tr id="trResponseEmptyRow">
                                            <td>&nbsp;
                                            </td>
                                        </tr>
                                        <tr id="trLblNoteToPharmacy" runat="server">
                                            <td>
                                                <asp:Label ID="lblNoteToPharmacy" runat="server" Text="Note To Pharmacy:" AssociatedControlID="txtNoteToPharmacy" />
                                            </td>
                                        </tr>
                                        <tr id="trTxtNoteToPharmacy" runat="server">
                                            <td colspan="2">
                                                <WoundExpert:TextBox ID="txtNoteToPharmacy" runat="server" TextMode="MultiLine" Rows="3"
                                                    Columns="30"/>
                                                <WoundExpert:LengthValidator ID="valNoteToPharmacy" runat="server" Display="dynamic"
                                                    ControlToValidate="txtNoteToPharmacy" CssClass="CallOut" EnableClientScript="true"
                                                    MaximumLength="70" Text="*<br />Note To Pharmacy cannot exceed 70 characters"
                                                    ErrorMessage="Note To Pharmacy cannot exceed 70 characters." ValidationGroup="RefillResponseMaxCharacterValidation" />
                                                <asp:RequiredFieldValidator ID="valNoteToPharmacyDeniedReasonRequired" runat="server" Text="*<br />Note To Pharmacy is required"
                                                    ErrorMessage="Note To Pharmacy is required." ControlToValidate="txtNoteToPharmacy" CssClass="CallOut"
                                                    ValidationGroup="RefillResponseDeniedReasonValidation" Display="Dynamic"/>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trInboxEditRenewalResponse_V61" runat="server" Visible="false">
                    <asp:TableCell ColumnSpan="6">
                        <div id="divPatientNotFoundWarning_New" runat="server" visible="false" width="100%" style="background-color: #FFF5CF;">
                            <asp:Label ID="lblPatientNotFoundWarning_New" runat="server" CssClass="CallOut" Style="text-align: center; display: block;">
                                Warning: This patient can not be found.
                                <a id="lnkMatchPatient3" href="javascript:void(null);" onclick="ShowCenteredDiv('divPatientMatch', true, 0, 0, true);">Match Patient</a></asp:Label>
                        </div>
                        <div id="divPatientManuallyMatchedWarning_New" runat="server" visible="false" width="100%"
                            style="background-color: #FFF5CF;">
                            <asp:Label ID="Label2_New" runat="server" CssClass="CallOut" Style="text-align: center; display: block;">
                                This patient was manually matched.
                                <a id="lnkMatchPatient4" href="javascript:void(null);" onclick="ShowCenteredDiv('divPatientMatch', true, 0, 0, true);">Edit Match Patient</a></asp:Label>
                        </div>
                        <br />
                        <table style="width: 100%;">
                            <tr>
                                <td class="TwoCells vt">
                                    <table class="fixed-table">
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Patient:
                                            </td>
                                            <td valign="top">
                                                <span id="spnPatientLnkContainer_New" runat="server">
                                                    <asp:HyperLink ID="lnkPatientNameDetails_New" runat="server" Style="text-decoration: underline; vertical-align: top; line-height: 12px;" />
                                                    &nbsp; <a id="lnkPatientPictureButton_New" runat="server" href="javascript:void(null);"
                                                        onclick="ShowCenteredDiv('divPatientPicture', true, 0, 0, true);" visible="False"
                                                        style="vertical-align: middle;">
                                                        <img src="../images/icn_info.gif" height="18" style="vertical-align: top; line-height: 12px;"
                                                            alt="View patient picture" />
                                                    </a></span>
                                                <asp:Label ID="lblPatientName_New" runat="server" Visible="false" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Patient Number:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPatientNumber_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Patient Sex:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPatientGender_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Patient Date of Birth:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPatientDOB_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                        <tr style="white-space: nowrap">
                                            <td valign="top">Pharmacy:
                                            </td>
                                            <td style="line-height: 24px;">
                                                <asp:Label ID="lblPharmacy_New" runat="server" /><br />
                                                <asp:Label ID="lblPharmacyAddress_New" runat="server" /><br />
                                                <asp:Label ID="lblPharmacyPhone_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr style="white-space: nowrap">
                                            <td valign="top">Prescriber:
                                            </td>
                                            <td style="line-height: 24px;">
                                                <asp:Label ID="lblPrescriber_New" runat="server" /><br />
                                                <asp:Label ID="lblPrescriberAddress_New" runat="server" /><br />
                                                <asp:Label ID="lblPrescriberPhone_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="trSupervisor" runat="server" visible="false" style="white-space: nowrap">
                                            <td valign="top">Supervising Prescriber:
                                            </td>
                                            <td style="line-height: 24px;">
                                                <asp:Label ID="lblSupervisor" runat="server" /><br />
                                                <asp:Label ID="lblSupervisorAddress" runat="server" /><br />
                                                <asp:Label ID="lblSupervisorPhone" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="trEprescribeStatus_New" runat="server" Visible="false">
                                            <td valign="top" style="white-space: nowrap">E-Prescribe Status:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblEPrescribeStatus_New" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td class="vd">&nbsp;
                                </td>
                                <td class="TwoCells vt">
                                    <table class="fixed-table">
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Medication Prescribed:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribed_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Date Prescribed:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedDatePrescribed_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Instructions:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedInstructions_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Note to Pharmacist:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedNotes_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Original Quantity:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedOriginalFillCount_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="trMedicationPrescribedLastFilledDate_New" runat="server">
                                            <td valign="top" style="white-space: nowrap">Last Fill Date:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedLastFilledDate_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Refills Requested:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedFillsRequested_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="white-space: nowrap">Allow Generic:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationPrescribedGeneric_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                              <td colspan="2">&nbsp;</td>
                                        </tr>
                                    </table>
                                    <table class="tblRxRenewCopy fixed-table">
                                        <tr id="trRenewMedsRequested" runat="server">
                                            <td valign="top" style="white-space: nowrap;">Medication Requested:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequested_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="trRenewMedsRequested_DatePrescribed" runat="server">
                                            <td valign="top" style="white-space: nowrap">Date Prescribed:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedDatePrescribed_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="trRenewMedsRequested_Instructions" runat="server">
                                            <td valign="top" style="white-space: nowrap">Instructions:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedInstructions_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="trRenewMedsRequested_Note" runat="server">
                                            <td valign="top" style="white-space: nowrap">Note to Pharmacist:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedNotes_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="trRenewMedsRequested_Quantity" runat="server">
                                            <td valign="top" style="white-space: nowrap">Original Quantity:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedOriginalFillCount_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="trRenewMedsRequested_LastFill" runat="server">
                                            <td valign="top" style="white-space: nowrap">Last Fill Date:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedLastFilledDate_New" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="trRenewMedsRequested_Refills" runat="server">
                                            <td valign="top" style="white-space: nowrap">Refills Requested:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedFillsRequested_New" runat="server" />
                                                <span class="disp-label">This indicates the total number of dispensing</span>
                                            </td>
                                        </tr>
                                        <tr id="trRenewMedsRequested_Generic" runat="server">
                                            <td valign="top" style="white-space: nowrap">Allow Generic:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMedicationRequestedGeneric_New" runat="server" />
                                            </td>
                                         </tr>
                                        <tr id="trRenewalResponseType" runat="server" visible="false">
                                            <td>Response Type:</td>
                                            <td><asp:Label ID="lblrenewResponseType" runat="server" Text="" Visible="false" /></td>
                                        </tr>
                                        <tr id="trRenewalResponseDenialReason" runat="server" visible="false">
                                            <td>Denial Reason:</td>
                                            <td> <asp:Label ID="lblRenewResponseDenialReason" runat="server" Text="" Visible="false" /></td>
                                        </tr>
                                        <tr id="trRenewalResponseNote" runat="server" visible="false" >
                                            <td>Note:</td>
                                            <td> <asp:Label ID="lblRenewResponseNote" runat="server" Text="" Visible="false" /></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" class="alignC">
                                      <asp:Label ID="lblRenewalNonEprescibeWarning" runat="server" Text="The selected physician/clinician is not authorized to electronically prescribe controlled substances.
        If you wish to prescribe this medication, please deny the change request and notify the pharmacy that you will send a new prescription via phone or fax." Visible="false" />
                                </td>
                            </tr>
                        </table>

                        <div class="button-container">
                            <input type="hidden" runat="server" id="hdnRenewUserCanEpcs" />
                            <input type="hidden" runat="server" id="hdnRenewRelatesToMessageId" />
                            <input type="hidden" runat="server" id="hdnRenewRxChangeData" />
                            <input type="hidden" runat="server" id="hdnRenewPharmacy" />
                            <input type="hidden" runat="server" id="hdnRenewPharmacyId" />
                            <input type="hidden" runat="server" id="hdnRenewPharmacyHasEpcs" />
                            <input type="hidden" runat="server" id="hdnRenewPatientId" />
                            <input type="hidden" runat="server" id="hdnRenewMessageId" />
                            <input type="hidden" runat="server" id="hdnRenewShowPatientNotFoundWarning" />
                           <asp:Button ID="btnRxRenewApprove" runat="server" Text="Approve" CssClass="rxRenewApprove" />
                            <asp:Button ID="btnRxRenewApproveWithChanges" runat="server" Text="Approve with Changes" CssClass="rxRenewApproveWithChanges secondary-button" />
                            <asp:Button ID="btnRxRenewDeny" runat="server" Text="Deny" CssClass="rxRenewDeny" />
                        </div>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trInboxErrorResponseRow" runat="server" Style="display: none; margin-top: 20px;">
                    <asp:TableCell ID="TableCell6" runat="server" ColumnSpan="6" HorizontalAlign="center"
                        Style="padding-top: 20px;">
                        <asp:Label runat="server" ID="lblErrorResponseLabel">What action would you like to take:</asp:Label>&nbsp;
                        <WoundExpert:DropDownList ID="ddlErrorResponse" runat="server" onchange="ddlErrorResponseChanged();">
                        </WoundExpert:DropDownList>
                        <br />
                        <div runat="server" id="divErrorResponseSignature" style="display: none;">
                            <table id="Table3" runat="server" align="center">
                                <tr>
                                    <td colspan="2">
                                        <h2 class="fakeContentGroupTitle alignL">Sign Form</h2>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Username:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtErrorResponseUserName" runat="server" CssClass="SigEntry" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Password:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtErrorResponsePassword" runat="server" TextMode="Password" CssClass="SigEntry" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:CustomValidator ID="cvErrorResponseESigUserValidator" runat="server" ClientValidationFunction="eSigCheckValidUser"
                                            EnableClientScript="true" ValidationGroup="ErrorResponseValidation" Display="None"
                                            ErrorMessage="The username or password used to sign the form is incorrect." />
                                        <%--  <asp:CustomValidator ID="cvErrorResponseESigRequiredValidator" runat="server" ClientValidationFunction="eSigRequiredCheck"
                      EnableClientScript="true" ValidationGroup="RefillResponseValidation" Display="None"
                      ErrorMessage="Signing the form is required." />--%>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <asp:ValidationSummary ID="valSummaryErrorResponse" CssClass="CallOut" ValidationGroup="ErrorResponseValidation"
                            runat="server" DisplayMode="BulletList" />
                        <asp:ImageButton ID="btnErrorResponseSubmit" runat="server" ImageUrl="../Images/btn_submit.gif"
                            OnClientClick="return ValidateErrorResponse();" OnClick="btnErrorResponseSubmit_Click"
                            ValidationGroup="ErrorResponseValidation" />
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trInboxAmendmentMessageResponseRow" runat="server" Style="display: none;">
                    <asp:TableCell ID="TableCell9" runat="server" ColumnSpan="6" HorizontalAlign="center">
                        <WoundExpert:RadioButtonList ID="rblAmendmentApprove" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Approve" Value="1" Selected="true"></asp:ListItem>
                            <asp:ListItem Text="Deny" Value="0"></asp:ListItem>
                        </WoundExpert:RadioButtonList>
                        <div id="divCompletionInformation" runat="server" style="font-style: italic"></div>
                        <span id="spnAmendmentDenialReason">
                            <span id="lblAmendmentReason">Approve Action:</span>&nbsp;<asp:TextBox ID="txtAmendmentDenialReason" runat="server" MaxLength="200" Style="width: 300px"></asp:TextBox>
                        </span>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trInboxAmendmentMessageErrorRow" runat="server" Style="display: none;">
                    <asp:TableCell runat="server" ColumnSpan="6" HorizontalAlign="Left">
                        <span class="CallOut">This Amendment Request cannot be approved/denied because the patient is not associated with the facility you are logged into. Please switch to
                            <asp:Label ID="lblPatientFacility" runat="server"></asp:Label>
                            to approve or deny the Amendment Request.</span>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trInboxEditCancelRxResponseRow" runat="server" Visible="false">
                    <asp:TableCell ColumnSpan="6">
                        <table style="width: 100%;">
                            <tr>
                                <td class="TwoCells vt">
                                    <table>
                                        <tr>
                                            <td style="white-space: nowrap">Patient:
                                            </td>
                                            <td>
                                                <span runat="server" id="spnRxResponsePatientDetails">
                                                    <asp:HyperLink ID="lnkRxResponsePatientDetails" runat="Server" Style="text-decoration: underline; vertical-align: top; line-height: 12px;" />
                                                    <a id="lnkRxResponsePatientPictureButton" runat="server" href="javascript:void(null);"
                                                        onclick="ShowCenteredDiv('divPatientPicture', true, 0, 0, true);" visible="False"
                                                        style="vertical-align: middle;">
                                                        <img src="../images/icn_info.gif" height="18" style="vertical-align: top; line-height: 12px;"
                                                            alt="View patient picture" />
                                                    </a></span>
                                                <asp:Label ID="lblRxResponsePatientName" runat="server" Visible="false" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="white-space: nowrap">Patient Number:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblRxResponsePatientNumber" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="white-space: nowrap">Patient Gender:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblRxResponsePatientGender" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="white-space: nowrap">Patient Date of Birth:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblRxResponsePatientDOB" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="trChangeType" runat="server">
                                            <td style="white-space: nowrap">Change Type:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblRxResponseChangeType" runat="server" />
                                                <input type="hidden" id="hdnRxResponseMessageRequestCode" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="trReasonForChange" runat="server">
                                            <td style="white-space: nowrap">Reason for Change:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblRxResponseReasonForChange" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                    </table>
                                </td>
                                <td class="vd">&nbsp;
                                </td>
                                <td class="TwoCells vt">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td style="white-space: nowrap;">Medication Prescribed:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblRxResponseMedicationPrescribed" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="white-space: nowrap">Date Prescribed:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblRxResponseDatePrescribed" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="white-space: nowrap">Original Quantity:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblRxResponseOriginalQuantity" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                        </tr>
                                        <tr>
                                            <td style="white-space: nowrap">Refills Requested:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblRxResponseRefillsRequested" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="tr2" runat="server">
                                            <td style="white-space: nowrap">Pharmacy:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblRxResponsePharmacy" runat="server" />
                                                <input type="hidden" id="hdnSelectedRxResponsePharmacy" runat="server" />
                                                <input type="hidden" id="hdnSelectedRxResponsePharmacyId" runat="server" />
                                                <input type="hidden" id="hdnSelectedRxResponsePharmacyHasEpcs" runat="server" />
                                                <input type="hidden" id="hdnRxResponsePatientId" runat="server" />
                                                <input type="hidden" id="hdnRxResponseMessageId" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="tr1" runat="server">
                                            <td style="white-space: nowrap">Diagnosis:
                                            </td>
                                            <td>
                                                <asp:Label ID="lblRxResponseDiagnosis" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="trMedicationRequested" runat="server">
                                            <td>Medication Requested:
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlRxChangeMedicationRequested" runat="server">
                                                </asp:DropDownList>
                                                <asp:BulletedList ID="blRxChangeMedicationRequested" runat="server" CssClass="MedicationRequestedReadOnly">
                                                </asp:BulletedList>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr id="trMedicationRequestedTable" runat="server" visible="false">
                                <td id="tdMedicationRequested" runat="server" colspan="4" >
                                    <table id="medicationRequestedTable">
                                        <thead>
                                            <tr>
                                                <th>Medication Name</th>
                                                <th>Notes</th>
                                                <th id="thDrugUseEvaluation" runat="server" visible="false">Drug Use Evaluation</th>
                                            </tr>
                                        </thead>
                                        <asp:Repeater runat="server" ID="rptMedicationRequested" OnItemDataBound="rptMedicationRequested_OnItemDataBound">
                                            <ItemTemplate>
                                                <tr>
                                                    <td>
                                                        <asp:Label runat="server" ID="lblMedicationRequestedName" />
                                                    </td>
                                                    <td>
                                                        <asp:Label runat="server" ID="lblMedicationRequestedNote" />
                                                    </td>
                                                    <td id="tdDrugUseEvaluation" runat="server" visible="false">
                                                        <table class="fixed-table drug-use-table">
                                                            <asp:Repeater runat="server" ID="rptDrugUseEvaluation" OnItemDataBound="rptDrugUseEvaluation_OnItemDataBound">
                                                                <ItemTemplate>
                                                                    <tr>
                                                                        <td>
                                                                            Service Reason Code:
                                                                        </td>
                                                                        <td>
                                                                           <asp:Label runat="server" ID="lblServiceReasonCode" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            Professional Service Code:
                                                                        </td>
                                                                        <td>
                                                                           <asp:Label runat="server" ID="lblProfessionalServiceCode" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            Co Agent Description:
                                                                        </td>
                                                                        <td>
                                                                           <asp:Label runat="server" ID="lblCoAgentCodeDescription" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            Clinical Significance Code:
                                                                        </td>
                                                                        <td>
                                                                           <asp:Label runat="server" ID="lblClinicalSignificanceCode" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            Acknowledgement Reason:
                                                                        </td>
                                                                        <td>
                                                                           <asp:Label runat="server" ID="lblAcknowledgementReason" />
                                                                        </td>
                                                                    </tr>
                                                                </ItemTemplate>
                                                            </asp:Repeater>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </table>
                                </td>
                            </tr>
                        </table>

                        <input id="hdnUserCanEpcs" type="hidden" runat="server" />
                        <input id="hdnRelatesToMessageId" type="hidden" runat="server" />
                        <input id="hdnRxChangeData" type="hidden" runat="server" />
                        <input id="hdnShowPatientMatchWarning" type="hidden" runat="server" />
                        <div id="divRxChangeActionButtons" runat="server" class="button-container" visible="false">
                            <asp:Button ID="btnRxChangeValidated" runat="server" Text="Validated" CssClass="rXChangeValidated" Visible="false" />
                            <asp:Button ID="btnRxChangeApprove" runat="server" Text="Approve" CssClass="rxChangeApprove" Visible="false" />
                            <asp:Button ID="btnRxChangeApproveWithChanges" runat="server" Text="Approve with Changes" CssClass="rxChangeApprovedWithChanges secondary-button" Visible="false" />
                            <asp:Button ID="btnRxChangeDeny" runat="server" Text="Deny" CssClass="rXChangeDeny" Visible="false" />
                        </div>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="trInboxEditButtonRow" runat="server">
                    <asp:TableCell ID="TableCell2" runat="server" ColumnSpan="6" HorizontalAlign="center">
                        <table width="100%" class="centered">
                            <tr runat="server" id="trElectronicSignatures" visible="false" class="InboxElectronicSignature">
                                <td>
                                    <WoundExpert:ElectronicSignatureEditor ID="signatureEditor" runat="server" Title="Sign Form(s)" UserNamePasswordRequired="true" ValidationGroup="Signatures" />
                                    <asp:Label ID="lblRxCancelAckWarning" runat="server" Visible="false" class="CallOut" Style="margin: 0 0 4px 0 !important">
                                        By selecting the Submit button, you are acknowledging and accepting the cancellation message.
                                    </asp:Label><br />
                                    <asp:ImageButton ID="btnCancelSignatureSubmit" runat="server" ImageUrl="../Images/btn_submit.gif" OnClick="RxCancelSubmit_Click" Visible="false" />
                                    <br /><label id="lblRxCancelUserValidation" class="CallOut InvalidUserWarning" style="display: none; margin: 5px 0 0 0 !important;">Invalid username or password</label>
                                </td>
                            </tr>
                            <tr>
                                <td class="centered">
                                    <asp:ImageButton ID="btnSave" runat="server" ImageUrl="../Images/btn_send.gif" CommandName="Update"/>
                                </td>
                            </tr>
                            <tr id="trRefillResponseValidation" runat="server">
                                <td class="centered">
                                    <asp:ValidationSummary ID="valSummaryRefillResponse" CssClass="CallOut RefillValidation"
                                        ValidationGroup="RefillResponseValidation" runat="server" DisplayMode="BulletList" />
                                    <asp:ValidationSummary ID="valSummaryRefillResponseDeniedReason" CssClass="CallOut RefillValidation"
                                        ValidationGroup="RefillResponseDeniedReasonValidation" runat="server" DisplayMode="BulletList" />
                                    <asp:ValidationSummary ID="valSummaryRefillResponseMaxCharacter" CssClass="CallOut RefillValidation"
                                        ValidationGroup="RefillResponseMaxCharacterValidation" runat="server" DisplayMode="BulletList" />
                                </td>
                            </tr>
                        </table>
                        <br />
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </EditItemTemplate>
    </asp:DataList>
    <div style="width: 100%; text-align: center; padding-top: 10px;">
        <asp:Label ID="lblPageCount" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="centered Pager">
        <table id="tblFooterPager" runat="server" style="width: 600px; text-align: center; margin: 10px auto;">
            <tr>
                <td width="45%">
                    <asp:LinkButton ID="lnkPreviousPageFooter" runat="server" OnClick="PrevPage_Click"
                        Text="&lt; Previous Page" Visible="False">
                    </asp:LinkButton>&nbsp;
                </td>
                <td width="10%">&nbsp;
                </td>
                <td width="45%">
                    <asp:LinkButton ID="lnkNextPageFooter" runat="server" OnClick="NextPage_Click" Text="Next Page &gt;"
                        Visible="False">
                    </asp:LinkButton>&nbsp;
                </td>
            </tr>
            <tr>
                <td>&nbsp;
                </td>
            </tr>
            <tr>
                <td class="alignC" colspan="3">
                    <asp:Label ID="Label1" runat="server" Visible="False"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
</div>
<asp:Button ID="btnChangeTab" runat="server" Visible="false" OnClick="btnChangeTab_Click" />

<div id="divPatientPicture" class="PopUp" style="position: absolute; width: 350px; display: none;">
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="ClosePatientWindow();">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2>Patient Picture
    </h2>
    <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
        <asp:Image ID="imgPatientPicture" runat="server" Visible="false" alt="patient picture" />
    </div>
</div>
<div id="divReassignMessageWindow" class="PopUp" style="position: absolute; width: 500px; display: none;">
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="CloseCenteredDiv('divReassignMessageWindow');">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2 style="margin-bottom: 15px;">Reassign Message
    </h2>
    <div style="padding-bottom: 10px;">
        <asp:HiddenField ID="hfReassignTargetMessageID" runat="server" Value="" />
        Reassign message:&nbsp;<em><span id="spanReassignMessageSubject"></span></em>
        <table width="100%" style="padding-top: 15px;">
            <tr>
                <td>
                    <asp:Label runat="server" ID="lblReassignTo" AssociatedControlID="ddlReassignTo" Text="To:" />
                </td>
                <td>
                    <WoundExpert:DropDownList ID="ddlReassignTo" runat="server" />
                </td>
            </tr>
            <tr valign="top">
                <td>
                    <asp:Label runat="server" ID="Label3" AssociatedControlID="txtReassignNote" Text="Note:" />
                </td>
                <td>
                    <WoundExpert:TextBox ID="txtReassignNote" runat="server" TextMode="MultiLine" Width="85%" />
                    <WoundExpert:LengthValidator ID="valReassignmentNote" runat="server" ControlToValidate="txtReassignNote"
                        MaximumLength="4000" CssClass="CallOut" Display="Dynamic" Text="<br />* Note cannot exceed 4000 characters"
                        ErrorMessage="Note cannot exceed 4000 characters" ValidationGroup="ReassignmentErrors" />
                </td>
            </tr>
        </table>
    </div>
    <div class="centered" style="padding-top: 10px;">
        <asp:ImageButton ID="btnReassignMessage" ImageUrl="../images/btn_submit.gif" runat='server'
            OnClick="btnReassignMessage_Click" CausesValidation="true" ValidationGroup="ReassignmentErrors" AlternateText="submit reassign message" />
        <asp:ImageButton ID="btnReassignClose" ImageUrl="../images/btn_close_large.gif" runat='server'
            OnClientClick="CloseCenteredDiv('divReassignMessageWindow'); return false;" AlternateText="close reassign message" />
    </div>
</div>

<div id="divCannotReassignMessageWindow" class="PopUp" style="position: absolute; width: 500px; display: none;">
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="CloseCenteredDiv('divCannotReassignMessageWindow');">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2 style="margin-bottom: 15px;">Cannot Reassign Message
    </h2>
    <div style="padding: 10px;">
        The following message(s) can not be reassigned:
        <div id="spnUnReassignableMessages" style="padding-left: 10px; padding-top: 10px;">
        </div>
    </div>
    <div class="centered" style="padding-top: 10px;">
        <asp:ImageButton ID="ImageButton3" ImageUrl="../images/btn_close_large.gif" runat='server'
            OnClientClick="CloseCenteredDiv('divCannotReassignMessageWindow'); return false;" AlternateText="close cannont reassign message" />
    </div>
</div>

<div id="divReassignmentTrailWindow" class="PopUp" style="position: absolute; width: 500px; display: none;">
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="CloseCenteredDiv('divReassignmentTrailWindow');">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2 style="margin-bottom: 2px;">Reassignment History
    </h2>
    <div id="divInboxMessageReassignmentTrailNoTrail" style="display: none; width: 100%; text-align: center">
        No Reassignments Found
    </div>
    <div style="padding-bottom: 10px;">
        <table id="tblInboxMessageReassignmentTrail" width="100%" cellspacing="0" border="0"
            class="SearchResults">
            <thead>
                <tr class="CalendarHeader">
                    <th>Date
                    </th>
                    <th>Reassigned From
                    </th>
                    <th>Reassigned To
                    </th>
                    <th>Note
                    </th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div class="centered" style="padding-top: 10px;">
        <asp:ImageButton ID="ImageButton2" ImageUrl="../images/btn_close_large.gif" runat='server'
            OnClientClick="CloseCenteredDiv('divReassignmentTrailWindow'); return false;" AlternateText="close no reassignments" />
    </div>
</div>

<div id="divDEAScheuldedDrugWarning" class="PopUp" style="position: absolute; width: 500px; display: none;">
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="CancelDEAScheduledDrugWarning();">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2 style="margin-bottom: 15px;">Controlled Substance
    </h2>
    <div class="centered" style="padding: 10px; padding-bottom: 2px;">
        This medication is DEA Schedule <span id="spnScheduleNumber"></span>and cannot be
        sent electronically. To complete the approval of this refill request, you must print
        and sign the Prescription form and fax it to the pharmacy.<br />
        <div style="padding-top: 5px; font-weight: bold">
            Would you like to continue approving this medication?
        </div>
        <div style="padding-top: 10px; font-style: italic;">
            <asp:CheckBox runat="server" ID="chkDEAScheduledDrugOpenPrescriptions" Checked="true" />
            <asp:Label runat="server" ID="lblDEAScheduledDrugOpenPrescriptions" AssociatedControlID="chkDEAScheduledDrugOpenPrescriptions">Open Prescription Details (Opens in a new window)</asp:Label>
        </div>
    </div>
    <div class="centered">
        <asp:ImageButton ID="ImageButton4" ImageUrl="../images/btn_yes.gif" runat='server'
            OnClientClick="YesDEAScheduledDrugWarning(); return false;" AlternateText="yes approve medication" />
        <asp:ImageButton ID="ImageButton1" ImageUrl="../images/btn_no.gif" runat='server'
            OnClientClick="CancelDEAScheduledDrugWarning(); return false;" AlternateText="no do not approve medication" />
    </div>
</div>

<div id="divDeniedNewRxToFollowPopUp" class="PopUp" style="position: absolute; width: 450px; display: none;">
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="CancelDeniedNewRxToFollowPopUp();">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2 style="margin-bottom: 15px;">Denied, New Rx to Follow
    </h2>
    <div class="centered" style="padding: 10px; padding-bottom: 2px;">
        This action requires you to send a new prescription through the Physician Orders form.<br />
        <div style="padding-top: 5px; font-weight: bold">
            Would you like to continue?
        </div>
        <div style="padding-top: 10px; font-style: italic;">
            <asp:CheckBox runat="server" ID="chkDeniedNewToFollowOpenPhysicianOrders" Checked="true" />
            <asp:Label runat="server" ID="lblDeniedNewToFollowOpenPhysicianOrders" AssociatedControlID="chkDeniedNewToFollowOpenPhysicianOrders">Open Physician Orders</asp:Label>
        </div>
    </div>
    <div class="centered">
        <asp:ImageButton ID="ImageButton7" ImageUrl="../images/btn_yes.gif" runat='server'
            OnClientClick="YesDeniedNewRxToFollowPopUp(); return false;" AlternateText="yes continue new RX" />
        <asp:ImageButton ID="ImageButton8" ImageUrl="../images/btn_no.gif" runat='server'
            OnClientClick="CancelDeniedNewRxToFollowPopUp(); return false;" AlternateText="no do not continue new RX" />
    </div>
</div>

<div id="divPatientMatch" class="PopUp" style="position: absolute; width: 600px; display: none;">
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="CloseCenteredDiv('divPatientMatch');">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2 style="margin-bottom: 15px;">Patient Match
    </h2>
    <div class="CallOut" id="notMatchedWarning" style="display: none; text-align: center;">
        Patient must be matched before responding
    </div>
    <div class="centered" style="padding: 10px;">
        <table style="width: 100%;">
            <tr>
                <td>
                    <strong>Pharmacy Information</strong>
                </td>
                <td></td>
                <td>
                    <strong>WoundExpert Information</strong>
                </td>
            </tr>
            <tr>
                <td class="TwoCells vt">
                    <table>
                        <tr style="line-height: 20px;">
                            <td class="alignL">Name:
                            </td>
                            <td class="alignR">
                                <asp:Label ID="lblSSPatientName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="alignL">Sex:
                            </td>
                            <td class="alignR">
                                <asp:Label ID="lblSSPatientGender" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="alignL">DOB:
                            </td>
                            <td class="alignR">
                                <asp:Label ID="lblSSPatientDOB" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" class="alignL">Address:
                            </td>
                            <td class="alignR">
                                <asp:Label ID="lblSSPatientAddress" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="alignL">Phone:
                            </td>
                            <td class="alignR">
                                <asp:Label ID="lblSSPatientPhone" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
                <td class="vd">&nbsp;
                </td>
                <td class="TwoCells vt">
                    <table>
                        <tr>
                            <td class="alignL">
                                <asp:Label runat="server" ID="Label4" AssociatedControlID="ddlPatientMatchList" Text="Name:" />
                            </td>
                            <td class="alignR">
                                <WoundExpert:DropDownList ID="ddlPatientMatchList" runat="server" Style="width: 180px"
                                    onchange="PatientMatchListChange();">
                                </WoundExpert:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="alignL">Sex:
                            </td>
                            <td class="alignR">
                                <asp:Label ID="lblPatientGender" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="alignL">DOB:
                            </td>
                            <td class="alignR">
                                <asp:Label ID="lblPatientDOB" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" class="alignL">Address:
                            </td>
                            <td class="alignR">
                                <asp:Label ID="lblPatientAddress" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="alignL">Phone:
                            </td>
                            <td class="alignR">
                                <asp:Label ID="lblPatientPhone" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
    <div class="centered" style="padding-top: 10px;">
        <asp:ImageButton ID="ImageButton5" ImageUrl="../images/btn_select.gif" runat='server'
            OnClick="SelectMatchedPatient_Click" AlternateText="select matched patient" />
        <asp:ImageButton ID="ImageButton6" ImageUrl="~/images/cancel.gif" runat='server'
            OnClientClick="CloseCenteredDiv('divPatientMatch');return false;" AlternateText="close matched patient" />
    </div>
</div>

<div id="divRxChangeActionModal" class="PopUp" style="position: absolute; width: 800px; display: none;">
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="CloseCenteredDiv('divRxChangeActionModal');">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2 style="margin-bottom: 15px;">
        <span class="spnModalHeader">Rx Change PopUp</span>
    </h2>
    <div id="divRxChangeApprove" style="display: none;">
        <div id="divRxChangeNoPatientWarning" style="display: none;" class="Callout">
            This request is for a patient that cannot be electronically identified 
            within this application. Approving will send a response to the pharmacy; 
            however, no patient record will be updated.
        </div>
        <div>You have chosen to approve the pharmacy's change request. In order to complete this approval, please choose one of the following alternative medications provided by the pharmacy.</div>
        <table>
            <tr>
                <td>Medication Requested</td>
                <td>
                    <select id="ddlMedicationRequested"></select>
                    <input type="hidden" id="hdnSelectedRxChangeIndex" runat="server" />
                </td>
            </tr>
            <tr>
                <td>Note</td>
                <td colspan="3">
                    <label id="lblNote" />
                </td>
            </tr>
            <tr>
                <td>National Drug Code</td>
                <td>
                    <label id="lblNationalDrugCode" />
                </td>
            </tr>
            <tr>
                <td>Quantity/Unit</td>
                <td>
                    <label id="lblPotencyCode" />
                </td>
            </tr>
            <tr>
                <td>Substitutions</td>
                <td>
                    <label id="lblSubstitutions" />
                </td>
                <td>Refill Quantity</td>
                <td>
                    <label id="lblRefillQuantity" />
                </td>
            </tr>
            <tr>
                <td>Directions</td>
                <td>
                    <label id="lblDirections" />
                </td>
            </tr>
            <tr>
                <td>Diagnosis</td>
                <td>
                    <label id="lblDiagnosis" />
                </td>
            </tr>
        </table>
        <div id="divUpdateExistingPhysicianOrder">
            <label>
                <input runat="server" type="checkbox" id="chkUpdateExistingPhysicianOrder" name="chkUpdateExistingPhysicianOrder" checked="checked" /> Update existing medication for Physician Order.
            </label>
        </div>
    </div>
    <div id="divRxChangeApprovePriorAuthorization" style="display: none;">
        <div>
            You have chosen to approve the pharmacy's change request. In order to complete this approval, you will
            need to provide the prior authorization code provided to you by the patient's insurance company.
        </div>
        <table>
            <tr>
                <td>Prior Authorization Code</td>
                <td>
                    <input type="text" id="txtPriorAuthorizationCode" runat="server" maxlength = "35"/>
                </td>
            </tr>
        </table>
    </div>
    <div id="divRxChangeApproveWithChanges" style="display: none;">
        <div>You have chosen to approve the pharmacy's change request. In order to complete this approval,
            please choose one of the following alternative medications provided by the pharmacy and make
            any necessary changes to it, or select a new medication to prescribe to patient.
        </div>
        <table>
            <tr>
                <td>Medication Requested</td>
                <td colspan="3">
                    <select id="ddlMedicationRequestedApproveWithChange"></select>
                </td>
            </tr>
            <tr>
                <td>Note</td>
                <td colspan="3">
                    <label id="lblNoteApproveWithChange" />
                </td>
            </tr>
            <tr>
                <td>National Drug Code</td>
                <td>
                    <label id="lblNationalDrugCodeApproveWithChange" />
                </td>
            </tr>
            <tr>
                <td>Quantity/Unit</td>
                <td>
                    <label id="lblPotencyCodeApproveWithChange" />
                </td>
            </tr>
            <tr>
                <td>Substitutions</td>
                <td>
                    <label id="lblSubstitutionsApproveWithChange" />
                </td>
                <td>Refill Quantity</td>
                <td>
                    <label id="lblRefillQuantityApproveWithChange" />
                </td>
            </tr>
            <tr>
                <td>Directions</td>
                <td>
                    <label id="lblDirectionsApproveWithChange" />
                </td>
            </tr>
        </table>
    </div>
    <div id="divRxChangeApproveWithChangesNoMeds" style="display: none;">
        <div>You have chosen to approve the pharmacy's change request. In order to complete this approval, select a new medication to prescribe to the patient.
        </div>
    </div>

    <div id="divRxChangeDeny" style="display: none;">
        <table>
            <tr>
                <td colspan="5">You have chosen to deny the pharmacy's change request. Are you sure you would like to continue?
                </td>
            </tr>
            <tr>
                <td>
                    <label>Denial Reason</label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlDenialReasonCode" runat="server" CssClass="DenialReason" Width="455"></asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>
                    <label style="vertical-align: top !important;">Note to Pharmacy</label>
                </td>
                <td>
                    <WoundExpert:TextBox ID="txtRxChangePharmacyNote" runat="server" TextMode="MultiLine" Width="450" Rows="5"
                                                    Columns="50" CssClass="PharmacyNote"/>
                    <WoundExpert:LengthValidator ID="valNoteToPharmacy" runat="server" Display="dynamic"
                        ControlToValidate="txtRxChangePharmacyNote" CssClass="CallOut" EnableClientScript="true"
                        MaximumLength="70" Text="*Note To Pharmacy cannot exceed 70 characters"
                        ErrorMessage="Note To Pharmacy cannot exceed 70 characters." ValidationGroup="RefillResponseMaxCharacterValidation" />
                     <asp:RegularExpressionValidator ID="regValtxtRxChangePharmacyNote" runat="server"
                        ControlToValidate="txtRxChangePharmacyNote"
                        CssClass="CallOut"
                        ValidationExpression="([!-~]|[ ])*[!-~]([!-~]|[ ])*" Display="Dynamic"
                        Text="* Note should not contain restricted characters"
                        ErrorMessage="Note should not contain restricted characters"
                        ValidationGroup="RefillResponseMaxCharacterValidation" />
                </td>

            </tr>
        </table>
    </div>
     <div id="divRxChangeValidated">
        <div>The pharmacy has requested the following validation(s). In order to complete the approval, please complete the below fields.</div>
         <div class="NotesPharmacy">
            <h3>Notes for the Pharamcist</h3>
                <div ID="requestCodeDivA" runat ="server" class="borderStyle" Visible="false">
                    <div class="paddingBottom"> Presciber must confirm their state license status:</div>
                    <div class="paddingBottom">
                        <asp:Label ID="lblLicenseNumber" runat="server" AssociatedControlID="licenseRequestCodeA" Text="State License Number" CssClass="marginText"></asp:Label>
                        <WoundExpert:TextBox ID="licenseRequestCodeA"  runat="server"></WoundExpert:TextBox>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="requiredLicenseCodeA" runat="server" ControlToValidate="licenseRequestCodeA" Display="Dynamic" ErrorMessage="State License Number is required" Text="* State License Number is required" />

                    </div>
                    <div class="paddingBottom">
                        <WoundExpert:RadioButtonList ID="resgistrationStatus" runat="server" RepeatDirection="vertical">
                                    <asp:ListItem Text="Active Registration Status" Value="GM" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="In-Active License w/prescriptive authority based on state/federal regulations" Value="GN"></asp:ListItem>
                        </WoundExpert:RadioButtonList>
                    </div>
                </div>
                <div ID="requestCodeDivB" runat ="server"  class="borderStyle" Visible="false">
                <div class="paddingBottom"> Presciber must confirm their DEA license status in prescribing state:</div>
                    <div>
                        <asp:Label ID="lblDeaNumber" runat="server" AssociatedControlID="deaRequestCodeB" Text="DEA Number" CssClass="marginText"></asp:Label>
                        <WoundExpert:TextBox ID="deaRequestCodeB"  runat="server"></WoundExpert:TextBox>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="requiredFieldValidatorB" runat="server" ControlToValidate="deaRequestCodeB" Display="Dynamic" ErrorMessage="DEA Number is required" Text="* DEA Number is required" />
                    </div>
                </div>
                <div ID="requestCodeDivC" runat ="server" class="borderStyle" Visible="false">
                    <div class="paddingBottom"> Presciber must confirm their DEA registration by DEA class:</div>
                    <div>
                        <asp:Label ID="lblDea" runat="server" AssociatedControlID="deaRequestCodeC" Text="DEA Number" CssClass="marginText"></asp:Label>
                        <WoundExpert:TextBox ID="deaRequestCodeC"  runat="server"></WoundExpert:TextBox>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="requiredFieldValidatorC" runat="server" ControlToValidate="deaRequestCodeC" Display="Dynamic" ErrorMessage="DEA Number is required" Text="* DEA Number is required" />
                    </div>
                </div>
                <div ID="requestCodeDivD" runat ="server"  class="borderStyle" Visible="false">
                    <div class="paddingBottom"> Presciber must confirm their State Controlled Substance Registration license status:</div>
                    <div>
                        <asp:Label ID="lblStateControlSubstanceNumber" runat="server" AssociatedControlID="stateControlSubstanceRequestCodeD" Text="State Controlled Substance Number" CssClass="marginText"></asp:Label>
                        <WoundExpert:TextBox ID="stateControlSubstanceRequestCodeD"  runat="server"></WoundExpert:TextBox>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="requiredFieldValidatorD" runat="server" ControlToValidate="stateControlSubstanceRequestCodeD" Display="Dynamic" ErrorMessage="State Controlled Substance Number" Text="* State Controlled Substance Number is required" />
                    </div>
                </div>
                <div ID="requestCodeDivE" runat ="server" class="borderStyle" Visible="false">
                    <div class="paddingBottom"> Presciber must confirm their registration by State Controlled Substance Registration class:</div>
                    <div>
                        <asp:Label ID="lblStateControlSubstance" runat="server" AssociatedControlID="stateControlSubstanceRequestCodeE" Text="State Controlled Substance Number" CssClass="marginText"></asp:Label>
                        <WoundExpert:TextBox ID="stateControlSubstanceRequestCodeE"  runat="server"></WoundExpert:TextBox>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="requiredFieldValidatorE" runat="server" ControlToValidate="stateControlSubstanceRequestCodeE" Display="Dynamic" ErrorMessage="State Controlled Substance Number" Text="* State Controlled Substance Number is required" />
                    </div>
                </div>
                <div class="borderStyle" ID="requestCodeDivF" runat ="server" Visible="false">
                    <div class="paddingBottom"> Presciber must confirm their NADEAN license status:</div>
                    <div>
                        <asp:Label ID="lblDataWaiver" runat="server" AssociatedControlID="dataWaiverRequestCodeF" Text="Data2000WaiverID" CssClass="marginText"></asp:Label>
                        <WoundExpert:TextBox ID="dataWaiverRequestCodeF"  runat="server"></WoundExpert:TextBox>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="requiredFieldValidatorF" runat="server" ControlToValidate="dataWaiverRequestCodeF" Display="Dynamic" ErrorMessage="Data2000WaiverID" Text="* Data2000WaiverID is required" />
                    </div>
                </div>
                <div class="borderStyle" ID="requestCodeDivG" runat ="server" Visible="false">
                    <div class="paddingBottom"> Presciber must obtain/validate Type1:</div>
                    <div>
                        <asp:Label ID="lblNpi" runat="server" AssociatedControlID="npiRequestCodeG" Text="NPI" CssClass="marginText"></asp:Label>
                        <WoundExpert:TextBox ID="npiRequestCodeG"  runat="server"></WoundExpert:TextBox>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="requiredFieldValidatorG" runat="server" ControlToValidate="npiRequestCodeG" Display="Dynamic" ErrorMessage="NPI" Text="* NPI is required" />
                    </div>
                </div>
                <div class="borderStyle" ID="requestCodeDivH" runat ="server" Visible="false">
                    <div class="paddingBottom"> Presciber must enroll/re-enroll with presscription benifit plan:</div>
                    <div>
                        <asp:Label ID="lblEnrollEffectiveDate" runat="server" AssociatedControlID="enrollDateRequestCodeH" Text="Enrolled/Re-enrolled Effective Date" CssClass="marginText"></asp:Label>
                        <WoundExpert:DateControl ID="enrollDateRequestCodeH" runat="server"></WoundExpert:DateControl>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="requiredFieldValidatorH" runat="server" ControlToValidate="enrollDateRequestCodeH" Display="Dynamic" ErrorMessage="Enrolled/Re-enrolled Effective Date" Text="* Enrolled/Re-enrolled Effective Date is required" />
                    </div>
                </div>
                <div class="borderStyle" ID="requestCodeDivI" runat ="server" Visible="false">
                    <div class="paddingBottom"> Presciber must confirm prescriptive authority criteria for prescribed medication is met:</div>
                    <div>
                        <asp:Label ID="lblTaxonomy" runat="server" AssociatedControlID="taxonomyRequestCodeI" Text="Taxonomy Code" CssClass="marginText"></asp:Label>
                        <WoundExpert:TextBox ID="taxonomyRequestCodeI"  runat="server"></WoundExpert:TextBox>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="requiredFieldValidatorI" runat="server" ControlToValidate="taxonomyRequestCodeI" Display="Dynamic" ErrorMessage="Taxonomy Code" Text="* Taxonomy Code is required" />
                    </div>
                </div>
                <div class="borderStyle" ID="requestCodeDivJ" runat ="server" Visible="false">
                    <div class="paddingBottom"> Presciber must enroll/re-enroll in REMS:</div>
                    <div>
                        <asp:Label ID="lblEnrollDate" runat="server" AssociatedControlID="enrollDateRequestCodeJ" Text="Enrolled/Re-enrolled Effective Date" CssClass="marginText"></asp:Label>
                        <WoundExpert:DateControl ID="enrollDateRequestCodeJ" runat="server"></WoundExpert:DateControl>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="requiredFieldValidatorJ" runat="server" ControlToValidate="enrollDateRequestCodeJ" Display="Dynamic" ErrorMessage="Enrolled/Re-enrolled Effective Date" Text="* Enrolled/Re-enrolled Effective Date is required" />
                    </div>
                </div>
                <div class="borderStyle" ID="requestCodeDivL" runat ="server" Visible="false">
                    <div class="paddingBottom"> Presciber must obtain/validate their supervisor prescriber:</div>
                    <div>
                        <asp:Label ID="lblSupervisor" runat="server" AssociatedControlID="supervisorRequestCodeL" Text="Supervisor" CssClass="marginText"></asp:Label>
                        <WoundExpert:DropDownList ID="supervisorRequestCodeL"  runat="server" Width="180px"></WoundExpert:DropDownList>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="requiredFieldValidatorL" runat="server" ControlToValidate="supervisorRequestCodeL" Display="Dynamic" ErrorMessage="Supervisor" Text="* Supervisor is required" />
                    </div>
                </div>
                <div class="borderStyle" ID="requestCodeDivM" runat ="server" Visible="false">
                    <div class="paddingBottom"> Presciber must confirm their Certificate to Prescibe Number Status:</div>
                    <div>
                        <asp:Label ID="lblCertificateToPrescribe" runat="server" AssociatedControlID="certificateRequestCodeM" Text="Certificate To Prescribe" CssClass="marginText"></asp:Label>
                        <WoundExpert:TextBox ID="certificateRequestCodeM"  runat="server"></WoundExpert:TextBox>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="requiredFieldValidatorM" runat="server" ControlToValidate="certificateRequestCodeM" Display="Dynamic" ErrorMessage="Certificate To Prescribe" Text="* Certificate To Prescribe is required" />
                    </div>
                </div>
        </div>
        <%--<div id="divUpdateExistingPhysicianOrderChangeValidated">
            <label>
                <input runat="server" type="checkbox" id="Checkbox1" name="chkUpdateExistingPhysicianOrder" checked="checked" /> Update existing medication for Physician Order.
            </label>
        </div>--%>
    </div>
    <div id="divDuplicateEpcsWarning" class="CallOut" style="display:none;">
        The patient is currently prescribed this medication; duplicate controlled substances cannot be prescribed simultaneously.
        Approval will be disabled until the active medication has been discontinued.
    </div>
    <div id="divUserCanEpcsWarning" class="CallOut" style="display:none;">
        The selected physician/clinician is not authorized to electronically prescribe controlled substances.
        If you wish to prescribe this medication, please deny the change request and notify the pharmacy that you will send a new prescription via phone or fax.
    </div>
    <div id="divElectronicSignature" class="InboxElectronicSignature">
        <WoundExpert:ElectronicSignatureEditor ID="ChangeSignatureEditor" runat="server" Title="Sign Form(s)" UserNamePasswordRequired="true" ValidationGroup="Signatures" />
    </div>
    <div id="divRxChangeRequiredFieldWarning">
        <table style="width: 100%;">
            <tr>
                <td colspan="5">
                    <label class="lblRequiredFieldWarning CallOut error-msg">
                        In order to submit a denial request, fill out the Denial Reason or Note to Pharmacy.
                    </label>
                </td>
            </tr>
            <tr>
                <td colspan="5">
                    <label class="lblUserValidation CallOut InvalidUserWarning error-msg">Invalid username or password</label>
                </td>
            </tr>
            <tr>
                <td colspan="5">
                    <label class="lblPriorAuthorziationValidation CallOut error-msg">You must enter a prior authorziation code</label>
                </td>
            </tr>
        </table>
    </div>
    <div id="divRxChangeSubmitButtons" style="margin: 5px 0 5px 0 !important;">
        <span class="float-right">
            <button id="btnRxChangeModalCancel" class="button hollow" onclick="CloseCenteredDiv('divRxChangeActionModal'); return false;">Cancel</button>
            <button id="btnRxChangeModalOk" class="button primary">Submit</button>
            <button id="btnRxChangeModalUpdate" class="button primary" onclick="openMedicationModal(true); return false;" >Update</button>
            <button id="btnRxChangeModalNew" class="button primary" onclick="openMedicationModal(false); return false;">New</button>
            <asp:Button ID="btnRxChangeModalSubmit" Style="display: none" runat="server" OnClick="RxChangeModalOk_Click" />
            <input type="hidden" id="hdnChangeResponseType" class="hdnChangeResponseType" runat="server" />
            <input type="hidden" id="hdnSelectedPharmacyId" runat="server" />
            <input type="hidden" id="hdnSelectedPharmacy" runat="server" />
            <input type="hidden" id="hdnSelectedPharmacyHasEpcs" runat="server" />
            <input type="hidden" id="hdnSelectedRxChangeMedIndex" runat="server" />
            <input type="hidden" id="hdnPatientId" runat="server" />
            <input type="hidden" id="hdnPotencyCode" runat="server" />
            <input type="hidden" id="hdnMessageId" runat="server" />
            <input type="hidden" id="hdnNumberOfUnits" runat="server" />
            <input type="hidden" id="hdnIsControlled" runat="server" />
        </span>
    </div>
</div>

<div id="divRxRenewActionModal" class="PopUp" style="position: absolute; width: 800px; display: none;">
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="CloseCenteredDiv('divRxRenewActionModal');">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2 class="margin-20-bottom">
        <span class="spnModalHeader">Rx Renew PopUp</span>
    </h2>
    <div id="divRxRenewApprove" style="display: none;">
         <div id="divRxRenewNoPatientWarning" style="display: none;" class="Callout">
            This request is for a patient that cannot be electronically identified within this application. 
             Approving will send a response to the pharmacy; 
             however, no patient record will be updated.
        </div>
        <p>You have chosen to approve the pharmacy's renewal request.</p>
        <table>
            <tr>
                <td valign="top" style="white-space: nowrap;">Medication Requested:
                </td>
                <td>
                    <asp:Label ID="lblMedicationRequested_Renew_approve" runat="server" />
                </td>
            </tr>
            <tr>
                <td valign="top" style="white-space: nowrap">Date Prescribed:
                </td>
                <td>
                    <asp:Label ID="lblMedicationRequestedDatePrescribed_Renew_approve" runat="server" />
                </td>
            </tr>
            <tr>
                <td valign="top" style="white-space: nowrap">Instructions:
                </td>
                <td>
                    <asp:Label ID="lblMedicationRequestedInstructions_Renew_approve" runat="server" />
                </td>
            </tr>
            <tr>
                <td valign="top" style="white-space: nowrap">Note to Pharmacist:
                </td>
                <td>
                    <asp:Label ID="lblMedicationRequestedNotes_Renew_approve" runat="server"  Visible="true"/>
                    <asp:TextBox  ID="txtMedicationRequestedNotes_Renew_approve" runat="server" Visible="false" Text="GHB:" TextMode="MultiLine" Width="450" Rows="5" Columns="50" CssClass="PharmacyNote" />

                    <WoundExpert:LengthValidator ID="lengthValMedicationNotes_renew_approve" runat="server"
                        CssClass="CallOut"
                        ControlToValidate="txtMedicationRequestedNotes_Renew_approve"
                        MaximumLength="210" Display="Dynamic"
                        Text="<br />* Note To Pharmacist cannot exceed 210 characters"
                        ErrorMessage="Note To Pharmacist cannot exceed 210 characters."
                        ValidationGroup="RxRenewalApproveValidation" />

                    <asp:RegularExpressionValidator ID="regValMedicationNotes_renew_approve" runat="server"
                        ControlToValidate="txtMedicationRequestedNotes_Renew_approve"
                        CssClass="CallOut"
                        ValidationExpression="^GHB:[\w\s.,?]+[\w.,?]+" Display="Dynamic"
                        Text="<br />* If you are prescribing a form of GHB as the medication you must include the medical need for the prescription."
                        ErrorMessage="If you are prescribing a form of GHB as the medication you must include the medical need for the prescription."
                        ValidationGroup="RxRenewalApproveValidation" Enabled="false" />
                    <asp:RequiredFieldValidator ID="rfValMedicationNotes_renew_approve" runat="server"
                        ControlToValidate="txtMedicationRequestedNotes_Renew_approve"
                        CssClass="CallOut" Display="Dynamic" 
                       Text="<br />* If you are prescribing a form of GHB as the medication you must include the medical need for the prescription."
                        ErrorMessage="If you are prescribing a form of GHB as the medication you must include the medical need for the prescription."
                        ValidationGroup="RxRenewalApproveValidation" Enabled="false" />

                </td>
            </tr>
            <tr>
                <td valign="top" style="white-space: nowrap">Original Quantity:
                </td>
                <td>
                    <asp:Label ID="lblMedicationRequestedOriginalFillCount_Renew_approve" runat="server" />
                </td>
            </tr>
            <tr >
                <td valign="top" style="white-space: nowrap">Last Fill Date:
                </td>
                <td>
                    <asp:Label ID="lblMedicationRequestedLastFilledDate_Renew_approve" runat="server" />
                </td>
            </tr>
            <tr>
                <td valign="top" style="white-space: nowrap">Refills Requested:
                </td>
                <td>
                    <asp:Label ID="lblMedicationRequestedFillsRequested_Renew_approve" runat="server" />
                    <span class="disp-label">This indicates the total number of dispensing</span>
                </td>
            </tr>
            <tr >
                <td valign="top" style="white-space: nowrap">Allow Generic:
                </td>
                <td>
                    <asp:Label ID="lblMedicationRequestedGeneric_Renew_approve" runat="server" />
                </td>
                </tr>


        </table>
        <table>
            <tr>
                <td>Number of Refills</td>
                <td>
                    <asp:TextBox runat="server" ID="txtRxRenewApproveRefills" MaxLength="2" CssClass="RenewRefills"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="valReqRxRenewApproveRefills" runat="server"
                        ControlToValidate="txtRxRenewApproveRefills"
                        CssClass="CallOut" Display="Dynamic"
                        Text="<br />* Number of Refills is required"
                        ErrorMessage="Number of Refills is required."
                        ValidationGroup="RxRenewalApproveValidation" />
                    <asp:RegularExpressionValidator ID="valRegRxRenewApproveRefills" runat="server"
                        CssClass="CallOut" Display="Dynamic"
                        ControlToValidate="txtRxRenewApproveRefills"
                        ValidationGroup="RxRenewalApproveValidation" />
                </td>
            </tr>
            <tr>
                <td>Notes</td>
                <td>
                    <WoundExpert:TextBox ID="txtRxRenewApproveNote" runat="server"
                        TextMode="MultiLine" Width="450" Rows="5"
                        Columns="50" CssClass="PharmacyNote" />
                    <WoundExpert:LengthValidator ID="valRxRenewApproveNote" runat="server"
                        CssClass="CallOut"
                        ControlToValidate="txtRxRenewApproveNote"
                        MaximumLength="70" Display="Dynamic"
                        Text="<br />* Note cannot exceed 70 characters"
                        ErrorMessage="Note cannot exceed 70 characters."
                        ValidationGroup="RxRenewalApproveValidation" />
                     <asp:RegularExpressionValidator ID="regValtxtRxRenewApproveNote" runat="server"
                        ControlToValidate="txtRxRenewApproveNote"
                        CssClass="CallOut"
                        ValidationExpression="([!-~]|[ ])*[!-~]([!-~]|[ ])*" Display="Dynamic"
                        Text="<br />* Note should not contain restricted characters"
                        ErrorMessage="Note should not contain restricted characters"
                        ValidationGroup="RxRenewalApproveValidation" />
                </td>
            </tr>
        </table>
         <input type="hidden" runat="server" id="hdnRenewDEASchedule" />
    </div>
    <div id="divRxRenewApproveWithChanges" style="display: none;">
        <p>You have chosen to approve the pharmacy's renewal request.</p>
        <table class="tblRxRenewPaste"></table>
    </div>
    <div id="divRxRenewDeny" style="display: none;">
        <table>
            <tr>
                <td colspan="5">You have chosen to deny the pharmacy's renewal request. Are you sure you would like to continue?
                </td>
            </tr>
            <tr>
                <td>
                    <label>Denial Reason</label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlRenewDenialReasonCode" runat="server" CssClass="DenialReason" Width="455"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="valRenewDenialReasonCode" runat="server"
                        CssClass="CallOut"
                        ControlToValidate="ddlRenewDenialReasonCode"
                        Text="<br />* Denial Reason is required"
                        ErrorMessage="Denial Reason is required."
                        ValidationGroup="RxRenewalDenyValidation" />
                </td>
            </tr>
            <tr>
                <td>
                    <label style="vertical-align: top !important;">Note to Pharmacy</label>
                </td>
                <td>
                    <WoundExpert:TextBox ID="txtRxRenewPharmacyNote" runat="server" CssClass="PharmacyNote"
                        TextMode="MultiLine" Width="450" Rows="5" Columns="50" />
                    <WoundExpert:LengthValidator ID="valRenewNoteToPharmacy" runat="server"
                        CssClass="CallOut"
                        MaximumLength="70"
                        ControlToValidate="txtRxRenewPharmacyNote"
                        Text="<br />* Note To Pharmacy cannot exceed 70 characters"
                        ErrorMessage="Note To Pharmacy cannot exceed 70 characters."
                        ValidationGroup="RxRenewalDenyValidation" />
                </td>
            </tr>
        </table>
    </div>
    <div id="divRenewDuplicateEpcsWarning" class="CallOut" style="display:none;">
        The patient is currently prescribed this medication; duplicate controlled substances cannot be prescribed simultaneously.
        Approval will be disabled until the active medication has been discontinued.
    </div>
    <div id="divRenewUserCanEpcsWarning" class="CallOut" style="display:none;">
        The selected physician/clinician is not authorized to electronically prescribe controlled substances.
        If you wish to prescribe this medication, please deny the change request and notify the pharmacy that you will send a new prescription via phone or fax.
    </div>
    <div id="divRenewElectronicSignature" class="InboxElectronicSignature">
        <WoundExpert:ElectronicSignatureEditor ID="RenewChangeSignatureEditor" runat="server" Title="Sign Form(s)" UserNamePasswordRequired="true" ValidationGroup="Signatures" />
    </div>
    <div id="divRxRenewRequiredFieldWarning">
        <label class="lblRequiredFieldWarning CallOut error-msg">
            In order to submit a denial request, fill out the Denial Reason or Note to Pharmacy.
        </label>
        <label class="lblUserValidation CallOut InvalidUserWarning error-msg">
            Invalid username or password
        </label>
        <label class="lblPriorAuthorziationValidation CallOut error-msg">
            You must enter a prior authorziation code
        </label>
    </div>
    <div id="divRxRenewSubmitButtons" style="margin: 5px 0 5px 0 !important;">
        <span class="float-right">
            <button id="btnRxRenewModalCancel" class="button hollow" onclick="CloseCenteredDiv('divRxRenewActionModal'); return false;">Cancel</button>
            <button id="btnRxRenewModalOk" class="button primary">Submit</button>
            <button id="btnRxRenewModalUpdate" class="button primary" onclick="openMedicationModalFromRenew(true); return false;" >Update</button>
            <!-- <button id="btnRxRenewModalNew" class="button primary" onclick="openMedicationModalFromRenew(false); return false;">New</button> -->
            <asp:Button ID="btnRxRenewModalSubmit" Style="display: none" runat="server" OnClick="RxRenewModalOk_Click" />
            <!-- TODO: need to adjust JavaScript to parse all of these values -->
            <input type="hidden" id="hdnRenewResponseType" class="hdnChangeResponseType" runat="server" />
            <input type="hidden" id="hdnRenewPotencyCode" runat="server" />
            <input type="hidden" id="hdnRenewNumberOfUnits" runat="server" />
            <input type="hidden" id="hdnRenewIsControlled" runat="server" />
        </span>
    </div>
</div>