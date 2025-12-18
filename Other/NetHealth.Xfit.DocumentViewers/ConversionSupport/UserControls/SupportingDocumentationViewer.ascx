<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_SupportingDocumentationViewer" Codebehind="SupportingDocumentationViewer.ascx.cs" %>

<div id="divSupportingDocumentationTable" class="PrintPage">
  <h2 class="SectionHeader">Supporting Documentation Sent</h2>
    <table>
        <asp:Repeater ID="rptSupportingDocumentation" runat="server">
    <HeaderTemplate>
      <table style="padding-left:10px;">
    </HeaderTemplate>
    <FooterTemplate>
      </table>
    </FooterTemplate>
    <ItemTemplate>
      <tr>
        <td>
          <%# DataBinder.Eval(Container.DataItem, "DocumentName") %>
        </td>
      </tr>
      <tr>
        <td style="padding-left:15px;">
          <%# DataBinder.Eval(Container.DataItem, "DocumentDates") %>
        </td>
      </tr>
    </ItemTemplate>
  </asp:Repeater>
    </table>  
</div>
