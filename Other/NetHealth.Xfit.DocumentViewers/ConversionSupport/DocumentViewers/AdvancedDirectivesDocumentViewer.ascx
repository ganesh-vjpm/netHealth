<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_AdvancedDirectivesDocumentViewer" Codebehind="AdvancedDirectivesDocumentViewer.ascx.cs" %>



<div id="divUnableToDiscuss" runat="server" visible="false">
    <asp:Label ID="lblUnableToDiscussPlan" ClientIDMode="Static" runat="server" Text="Unable to discuss Advanced Care Plan:"/>
    <asp:Label ID="lblUnableToDiscussPlanAnswer" ClientIDMode="Static" runat="server"/>
    <br />
 </div>
<div id="divPlanDiscussedWith" runat="server" visible="false">
    <asp:Label ID="lblDiscussPlanWithText" runat="server" Text="Advanced Care Plan was discussed with the patient and/or surrogate decision maker:"/>
    <asp:Label ID="lblDiscussPlanWithAnswer" runat="server"/>
    <br />
</div>
<div id="divPlanDiscussed" runat="server" visible="false">
    <asp:Label ID="lblDiscussPlanText" runat="server" Text="Advanced Care Plan Discussed:"/>
    <asp:Label ID="lblDiscussPlanAnswer" runat="server"/>
    <br />
</div>
<div id="divSurrogateDecisionMaker"  runat="server" visible="false">
    <asp:Label ID="lblSurrogateDecisionMakerText" runat="server">Surrogate decision maker:</asp:Label>
    <asp:Label ID="lblSurrogateDecisionMaker" runat="server"></asp:Label>
</div>
<div id="divAdvancedCarePlanDeclined"  runat="server" visible="false">
    <asp:Label ID="lblAdvancedCarePlanDeclinedText" runat="server">Advanced Care Plan Declined:</asp:Label>
    <asp:Label ID="lblAdvancedCarePlanDeclined" runat="server"></asp:Label>
</div>
<WoundExpert:ContentGroup ID="cgPastFamilyHistory" runat="server" Title="Advanced Directives and Instructions: " BodyCSSClass="cgBodyNoBGNoPad">
  <table id="tblPastFamilyHistory" runat="server" width="100%">
    <tr>
      <td id="tdMainPastFamilyHistory" runat="server" />
    </tr>
  </table>
</WoundExpert:ContentGroup>
