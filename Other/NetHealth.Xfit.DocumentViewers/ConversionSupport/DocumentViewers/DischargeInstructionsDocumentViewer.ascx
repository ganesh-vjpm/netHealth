<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_DischargeInstructionsDocumentViewer" Codebehind="DischargeInstructionsDocumentViewer.ascx.cs" %>

<%@ Register Src="~/DocumentLibrary/DocumentPropertiesViewer.ascx" TagName="DocPropViewer" TagPrefix="WoundExpert" %>
<WoundExpert:DocPropViewer ID="ucDocPropViewer" runat="server" />

<asp:Repeater ID="rptCategories" runat="server" OnItemDataBound="rptCategories_ItemDataBound">
  <ItemTemplate>
    <WoundExpert:ContentGroup ID="cgCategory" runat="server" Collapsible="false" CssClass="cg" BodyCSSClass="cgBodyNoBG">
     <asp:Repeater ID="rptProductItems" runat="server" OnItemDataBound="rptProductItems_ItemDataBound">
        <HeaderTemplate>
          <div style='margin-left: 10px;'>
          <asp:Label runat="server" ID="lblProducts" Text="Products" Style="margin-left: -10px; font-weight: bold;" /><br />
        </HeaderTemplate>
        <FooterTemplate>
          </div>
        </FooterTemplate>
        <ItemTemplate>
          <asp:Label runat="server" ID="lblWound" Visible="false" Style="font-weight: bold;" />
          <ul style="margin-bottom: 5px; padding: 0;">
            <li style="list-style-type: square;">
              <asp:Label ID="chkItem" runat="server" />             
              <asp:Label runat="server" ID="lblQuantityUsed" Visible = "false" Style="margin-left: 10px;"/>       
              <asp:Label runat="server" ID="lblDIAdditionalDetails" Visible = "false" Style="margin-left: 10px;"/>
              <asp:Label runat="server" ID="lblAllowSubstitute" Text="<br />May use substitute within the prescribed product category" Visible = "false" Style="margin-left: 10px;"/>
              <br />
              <asp:Label ID="txtItem" runat="server" />
            </li>
          </ul>
        </ItemTemplate>
      </asp:Repeater>

      <asp:Repeater ID="rptCategoryItems" runat="server" OnItemDataBound="rptCategoryItems_ItemDataBound">
        <HeaderTemplate>
          <div style='margin-left: 10px;'>
          <asp:Label runat="server" ID="lblOtherOrders" Text="Other Orders" Style="margin-left: -10px; font-weight: bold;"/><br />          
        </HeaderTemplate>
        <FooterTemplate>
          </div>
        </FooterTemplate>
        <ItemTemplate>
          <asp:Label runat="server" ID="lblWound" Style="font-weight: bold;" />
          <ul style="margin-bottom: 5px; padding: 0;">
            <li style="list-style-type: square;">
              <asp:Label ID="chkItem" runat="server" />
              <asp:Label ID="txtItem" runat="server" /><br />
              &nbsp;&nbsp;&nbsp;<asp:Label ID="lblLOINCLongName" runat="server" Text='LOINC Name:'></asp:Label>
              <asp:Label ID="lblLOINCLongNameText" runat="server" Text='<%# Eval("LOINCLongName") %>'></asp:Label>
              &nbsp;&nbsp;&nbsp;<asp:Label ID="lblLOINCCommonName" runat="server" Text='Common Name:'></asp:Label>
              <asp:Label ID="lblLOINCCommonNameText" runat="server" Text='<%# Eval("LOINCCommonName") %>'></asp:Label>              
            </li>
          </ul>
        </ItemTemplate>
      </asp:Repeater>
    </WoundExpert:ContentGroup>
  </ItemTemplate>
</asp:Repeater>
<div id="divPatientReceviedInstructions" runat="server">
  Patient Received Instructions:
  <asp:Label ID="lblPatientReceivedInstructions" runat="server" Text="No" />
</div>