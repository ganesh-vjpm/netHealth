<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PhysicalExamDocumentViewer" Codebehind="PhysicalExamDocumentViewer.ascx.cs" %>
<br />
<div id="divNotEligibleForLENeurologicalExam" runat="server">
  <asp:Image ID="imgNotEligibleForLENeurologicalExam" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
  <asp:Label ID="lblNotEligibleForLENeurologicalExamText" runat="server" Text="Patient not eligible for Lower Extremity Neurological Exam" />
</div>
<asp:Repeater ID="rptPhysicalExamGroups" runat="server">
  <ItemTemplate>
    <WoundExpert:ContentGroup ID="cgSystem" runat="server" Title='<%# Eval("GroupName") %>'>
      <asp:Label ID="lblAnswerNarrative" runat="server" Text='<%# BuildAnswerNarrative(Eval("Answers")) %>' />
      <br />
      <asp:Label ID="lblSystemNotes" runat="server" Text='<%# BuildGroupNotes(Eval("Notes")) %>' />
    </WoundExpert:ContentGroup>
  </ItemTemplate>
</asp:Repeater>
