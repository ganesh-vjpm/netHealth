<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ProgressNoteDocumentViewer" Codebehind="ProgressNoteDocumentViewer.ascx.cs" %>
<%@ Register Src="~/DocumentLibrary/DocumentPropertiesViewer.ascx" TagName="DocPropViewer" TagPrefix="WoundExpert" %>

<WoundExpert:DocPropViewer ID="ucDocPropViewer" runat="server" />
<style>
    h1,.cg h2 {
        font-size: 14px !important;
    }
    h1 {
       padding-top: 10px;
       border-bottom: solid 1px #d6d9da;
    }
    .cg h3,h4 {
        font-size: 12px !important;
        padding-top:5px;
    }
    h1, h2, h3, h4, h5, h6,
    p, ol, ul, li {
        margin: 5px 0;
    }
</style>
<div>
 <table style="padding-left:2px">
    <tr id="trPCP" runat="server"><td><b>Primary Care Physician:</b></td><td><asp:Label ID="lblPCP" runat="server" Text="Primary Care Physician:  "></asp:Label></td></tr>
    <tr id="trVisitType" runat="server"><td><b>Visit Type:</b></td><td><asp:Label ID="lblVisitType" runat="server"></asp:Label></td></tr>
 </table> 
</div>
<WoundExpert:ContentGroup ID="cgSubjective" runat="server" Title="Subjective">
    <div ID="lblSubjective" runat="server" />
    <div ID="lblSubjectiveContributor" runat="server" />
 </WoundExpert:ContentGroup>
 
 <WoundExpert:ContentGroup ID="cgObjective" runat="server" Title="Objective">
    <div ID="lblObjective" runat="server" />
    <div ID="lblObjectiveContributor" runat="server" />
 </WoundExpert:ContentGroup>
 
 <WoundExpert:ContentGroup ID="cgAssessment" runat="server" Title="Assessment">
    <div ID="lblAssessment" runat="server" />
    <div ID="lblAssessmentContributor" runat="server" />
 </WoundExpert:ContentGroup>
 
 <WoundExpert:ContentGroup ID="cgProcedures" runat="server" Title="Procedures">
    <div ID="lblProcedures" runat="server" />
    <div ID="lblProceduresContributor" runat="server" />
 </WoundExpert:ContentGroup>
 
 <WoundExpert:ContentGroup ID="cgPlan" runat="server" Title="Plan">
    <div ID="lblPlan" runat="server" />
    <div ID="lblPlanContributor" runat="server" />
 </WoundExpert:ContentGroup>

 <WoundExpert:ContentGroup ID="cgDiagnosis" runat="server" Title="Diagnosis" Visible="false">
    <div ID="lblDiagnosis" runat="server" />
 </WoundExpert:ContentGroup>

