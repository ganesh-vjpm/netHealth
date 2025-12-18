<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_SubjectiveDocumentViewer" Codebehind="SubjectiveDocumentViewer.ascx.cs" %>
<style type="text/css">
    .viewerSubjective {
        padding: 5px !important;
        font-size: 1em !important;
    }

    .viewerSubjective .contentDiv {
        padding-bottom: 10px !important;
    }

    .viewerSubjective .headerDiv {
        padding-bottom: 1px !important;
        font-weight: bold !important;
    }

    .viewerSubjective .sectionTitle {
        padding-bottom: 5px !important;
        font-weight: bold !important;
        font-size: 1.1em !important;
    }

    .viewerSubjective .subTitle {
        padding-bottom: 1px !important;
        font-weight: bold !important;
        font-size: 1.1em !important;
    }
</style>
<div id="divSubjective" class="viewerSubjective" runat="server">
    <div id="divNatureOfComplaint" runat="server" class="contentDiv">
        <div id="divNatureOfComplaintHdr" class="subTitle">Nature of Complaint/Subjective Report</div>
        <asp:Label ID="lblNatureOfComplaint" runat="server"></asp:Label>
    </div>
    <div id="divObservations" runat="server" class="contentDiv">
        <div id="divObservationsHdr" class="subTitle">Observations</div>
        <asp:Label ID="lblObservations" runat="server"></asp:Label>
    </div>
    <div id="divBehavior" runat="server" class="contentDiv">
        <div id="divBehaviorHdr" class="subTitle" runat="server">Behavior</div>
        <div id="divMoodAffect" runat="server">
            <span id="spnMoodAffectHdr" class="headerDiv">Mood/Affect: </span>
            <asp:Label ID="lblMoodAffect" runat="server"></asp:Label>
        </div>
        <div id="divReceptiveness" runat="server">
            <span id="spnReceptivenessHdr" class="headerDiv">Receptiveness to Treatment: </span>
            <asp:Label ID="lblReceptiveness" runat="server"></asp:Label>
        </div>
        <div id="divActivityLevel" runat="server">
            <span id="spnActivityLevelHdr" class="headerDiv">Activity Level: </span>
            <asp:Label ID="lblActivityLevel" runat="server"></asp:Label>
        </div>
        <div id="divBehaviorComments" runat="server">
            <div id="divBehaviorCommentsHdr" class="headerDiv">Behavior Comments</div>
            <asp:Label ID="lblBehaviorComments" runat="server"></asp:Label>
        </div>
    </div>
    <div id="divPainLevel" runat="server" class="contentDiv">
        <span id="spnActivityLevelHdr" class="subTitle">Pain level at beginning of visit: </span>
        <asp:Label ID="lblPainLevel" runat="server"></asp:Label>
    </div>
</div>