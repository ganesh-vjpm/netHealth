
<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PhysicianDictationDocumentViewer" Codebehind="ProgressNoteDictationDocumentViewer.ascx.cs" %>

<style type="text/css">
#auditTrail
{
  visibility: hidden;
}
#signatureLines
{
  visibility: hidden;
}
</style>
<div class="FullPage">
      <WoundExpert:ContentGroup ID="cgDictation" runat="server">
        <br />
        <WoundExpert:ContentGroup ID="cgSubjective" runat="server" Title="Subjective">
            <asp:Label ID="lblSubjective" runat="server" />
         </WoundExpert:ContentGroup>
         
         <WoundExpert:ContentGroup ID="cgObjective" runat="server" Title="Objective">
            <asp:Label ID="lblObjective" runat="server" />
         </WoundExpert:ContentGroup>
         
         <WoundExpert:ContentGroup ID="cgAssessment" runat="server" Title="Assessment">
            <asp:Label ID="lblAssessment" runat="server" />
         </WoundExpert:ContentGroup>
         
         <WoundExpert:ContentGroup ID="cgPlan" runat="server" Title="Plan">
            <asp:Label ID="lblPlan" runat="server" />
         </WoundExpert:ContentGroup>
         
         <WoundExpert:ContentGroup ID="cgProcedures" runat="server" Title="Procedures">
            <asp:Label ID="lblProcedures" runat="server" />
         </WoundExpert:ContentGroup>
      </WoundExpert:ContentGroup>
  </div>