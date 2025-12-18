<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_StomaTreatmentNotes" Codebehind="StomaTreatmentNotes.ascx.cs" %>
<style>
.cgTreatmentNoteUC
{
	border-top: 1px solid black;
}
</style>
<WoundExpert:ContentGroup ID="cgStoma" CssClass="cgBodyNoBGTreatmentNotes" BodyCSSClass="scgBodyNoBGTreatmentNotes" runat="server" Collapsible="false" CollapsedState="Expanded">
  <asp:Repeater ID="rptTreatments" runat="server" OnItemDataBound="rptTreatments_ItemDataBound">
    <ItemTemplate>
      <WoundExpert:ContentGroup ID="cgTreatments" runat="server" BodyCSSClass="scgBodyNoBGTreatmentNotes" CssClass="scgTreatmentNotes NoMargin" Title='<%# Eval("FacilityTreatmentDescription")%>' Collapsible="false" CollapsedState="expanded">
        <asp:Repeater ID="rptSteps" runat="server" OnItemDataBound="rptSteps_ItemDataBound">
          <HeaderTemplate>
            <ul class="ShowBullet" style="margin-top: 0; margin-bottom: 1px;">
          </HeaderTemplate>
          <ItemTemplate>
            <li>
              <%# Eval("StepDescription") %>
              <asp:Literal ID="lblProducts" runat="server" />
            </li>
          </ItemTemplate>
          <FooterTemplate>
            </ul></FooterTemplate>
        </asp:Repeater>
      </WoundExpert:ContentGroup>
    </ItemTemplate>
  </asp:Repeater>
</WoundExpert:ContentGroup>
<asp:Repeater ID="rptCustomQuestions" runat="server" OnItemDataBound="rptCustomQuestions_ItemDataBound">
        <ItemTemplate>
            <asp:Label ID="lblLineBreak" runat="server" Text="<br />"></asp:Label>
            <table id="tblCustomQuestionsHeader" runat="server" width="100%" cellspacing="0" >
                <tr>
                    <td colspan="2" width="50%" style="font-size: 12px; text-align: left">
                        <h2 ID="lblGroupName" runat="server" style="border-bottom:1px solid #000;" />
                    </td>
                </tr>
            </table>
            <table id="tblCustomQuestions" runat="server" width="100%">
                <tr>
                    <td align="left" style="width: 50%">
                        <asp:Label ID="lblQuestion" runat="server" />
                    </td>
                    <td align="left" style="width: 50%">
                        <asp:Label ID="lblAnswer" runat="server" />
                    </td>
                </tr>
            </table>
        </ItemTemplate>
    </asp:Repeater>
  <WoundExpert:ContentGroup ID="cgNotes" runat="server" BodyCSSClass="cgTreatmentNoteUC" Title="Notes" style="margin-left:0 !important;">
    <asp:Label ID="lblNotes" runat="server"></asp:Label>
  </WoundExpert:ContentGroup>

