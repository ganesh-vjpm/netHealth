<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_HPIDocumentViewer" Codebehind="HPIDocumentViewer.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgInfoObtained" runat="server" Title="Information Obtained From">
      <asp:Label ID="lblInformationObtained" runat="server" /><asp:Label ID="lblUnableToObtainDetail" runat="server"></asp:Label>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgHistoryOfPresentIllness" runat="server" Title="History of Present Illness" BodyCSSClass="cgBodyNoBGNoPad">
  <asp:Repeater runat="server" ID="rptHPIElements">
    <ItemTemplate>
      <b>
        <%# Eval("Label") %></b>:
      <%# Eval("Element")%>
      <br />
    </ItemTemplate>
  </asp:Repeater>
  <br />
  <asp:Repeater runat="server" ID="rptHPIConditions" Visible="false">
    <HeaderTemplate>
      <strong>Chronic/Inactive Conditions:</strong><br />
    </HeaderTemplate>
    <ItemTemplate>
      <b>Condition
        <%# Eval("SortOrder") %></b>:
      <%# Eval("Condition")%>
      <br />
    </ItemTemplate>
  </asp:Repeater>
  <br />
  <strong>Description:</strong><br />
  <span style="white-space: pre-wrap"><asp:Label ID="lblHistoryOfPresentIllness" runat="server" /></span>
</WoundExpert:ContentGroup>
