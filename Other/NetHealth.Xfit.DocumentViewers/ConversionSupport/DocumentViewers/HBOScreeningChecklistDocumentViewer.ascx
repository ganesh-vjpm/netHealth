<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_HBOScreeningChecklistDocumentViewer" Codebehind="HBOScreeningChecklistDocumentViewer.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgHBOScreening" runat="server" CssClass="cg" Title="HBO Screening Checklist">
    <div class="line-height">
        <asp:Image runat="server" ID="imgHBOConsult" ImageUrl="~/images/checkbox1_checked.gif" />&nbsp;HBO Consult
    </div>
    <div class="line-height">
        <asp:Image runat="server" ID="imgScreenedForHBO" ImageUrl="~/images/checkbox1_checked.gif" />&nbsp;Screened for HBO
    </div>
    <div class="indent">
        <div class="line-height" id="ruledOutArea" runat="server">
            <asp:Image runat="server" ID="imgRuledOut" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Ruled Out
        </div>
        <div class="indent" id="ruledOutSubItemArea" runat="server">
            <div class="line-height"><asp:Image runat="server" ID="imgContraindictionIdentified" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Contraindiction Identified</div>
            <div class="line-height"><asp:Image runat="server" ID="imgNoAppropriateIndication" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;No Appropriate Indication</div>
            <div class="line-height"><asp:Image runat="server" ID="imgMedicallyUnstable" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Medically Unstable</div>
            <div class="line-height"><asp:Image runat="server" ID="imgWoundImproving" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Wound Improving</div>
            <div class="line-height"><asp:Image runat="server" ID="imgPatientRefused" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Patient Refused</div>
            <div class="indent" id="patientRefusedArea" runat="server">
                <div class="line-height"><asp:Image runat="server" ID="imgFinancial" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Financial</div>
                <div class="line-height"><asp:Image runat="server" ID="imgConfinementAnxiety" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Confinement Anxiety</div>
                <div class="line-height"><asp:Image runat="server" ID="imgTransportation" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Transportation</div>
                <div class="line-height"><asp:Image runat="server" ID="imgWorkSchedule" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Work Schedule</div>
            </div>
        </div>
        <div class="line-height" id="pendingDecisionArea" runat="server">
            <asp:Image runat="server" ID="imgPendingDecision" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Pending Decision
        </div>
        <div class="indent" id="pendingDecisionSubItemArea" runat="server">
            <div class="line-height"><asp:Image runat="server" ID="imgFurtherTesting" ImageUrl="~/images/checkbox_unchecked.gif" />&nbsp;Further Diagnostic Testing</div>
            <div class="line-height"><asp:Image runat="server" ID="imgInsuranceApproval" ImageUrl="~/images/checkbox_unchecked.gif" />&nbsp;Insurance Approval</div>
        </div>
        <div class="line-height" id="waitListArea" runat="server">
            <asp:Image runat="server" ID="imgWaitList" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Wait List
        </div>
        <div class="indent" id="waitListSubItemArea" runat="server">
            <div class="line-height"><asp:Image runat="server" ID="imgPendingChamberAvailability" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Pending Chamber Availability</div>
            <div class="line-height floatleft"><asp:Image runat="server" ID="imgOther" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Other</div><div class="line-height floatleft" style="width:590px;" runat="server" id="otherTextArea">:&nbsp;&nbsp;<asp:Literal runat="server" ID="lblOtherText"></asp:Literal></div>
            <div class="clear">
                <div class="clear line-height">
                    Estimated Start Date:&nbsp;
                    <asp:Literal ID="lblStartingDate" runat="server"></asp:Literal>
                </div>
                <div class="clear line-height">
                    Estimated End Date:&nbsp;
                    <asp:Literal ID="lblEndingDate" runat="server"></asp:Literal>
                    
                </div>
                <div class="clear line-height">
                    Estimated No. of Treatments:&nbsp;
                    <asp:Literal runat="server" ID="lblNumberOfTreatments"></asp:Literal>
                    
                </div>
                <div class="line-height">
                    <span style="vertical-align:top;">Notes:&nbsp;</span>
                    <span style="vertical-align:top;"><asp:Literal runat="server" ID="lblNotes"></asp:Literal></span>
                </div>
            </div>
        </div>
        <div class="clear line-height" id="initiatedArea" runat="server">
            <asp:Image runat="server" ID="imgInitiated" ImageUrl="~/images/radio_unchecked.gif" />&nbsp;Initiated
        </div>
    </div>
</WoundExpert:ContentGroup>