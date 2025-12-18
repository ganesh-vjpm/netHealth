<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_AdminCustomForms" Codebehind="AdminCustomForms.ascx.cs" %>
<%@ Register Src="~/UserControls/AdminCustomFormsAdd.ascx" TagPrefix="WoundExpert" TagName="AdminCustomFormsAdd" %>
  <script language="javascript" type="text/javascript">

      function ConfirmDeleteItem(id, itemID) {
          $('#hidDeleteItemID').val(itemID);
          deleteButtonID = id;
          ShowCenteredDiv('confirmDeleteItemWindow', false, 0, 100, true, true);
      }

      function ConfirmDeleteGroup(id) {
          deleteButtonID = id;
          ShowCenteredDiv('confirmDeleteGroupWindow', false, 0, 100, true, true);
      }

      function DeleteItem() {
          var frm = SetEventTarget(deleteButtonID);
          frm.submit();
      }

      function HideTitleTable(expanding, target) {

          tbl = document.getElementById('<% Response.Write(tblTitleChange.ClientID); %>');
          tr1 = document.getElementById('<% Response.Write(trSubmitTitle.ClientID); %>');
          tr3 = document.getElementById('<% Response.Write(trTitleChange.ClientID); %>');
          tr4 = document.getElementById('<% Response.Write(trSubmitTitle.ClientID); %>');
          if (tr3) {  // may have textbox or label depending on codebehind.
              tds = tr3.getElementsByTagName('td');
              spn = tr3.getElementsByTagName('span');
              a_Tag = tr3.getElementsByTagName('a');
              inp = tr3.getElementsByTagName('input')[1];
          }

          if (expanding) {
              if (spn.length > 0) {
                  spn[0].style.display = 'none';
                  if (a_Tag) { a_Tag[0].style.display = 'none'; }
              }
              else {
                  inp.style.display = 'none';
              }
              if (tr3) { tr3.style.display = 'none'; }
              if (tbl) { tbl.style.display = 'none'; }
          }
          else {
              if (spn.length > 0) {
                  spn[0].style.display = '';
                  if (a_Tag) { a_Tag[0].style.display = ''; }
              }
              else {
                  inp.style.display = '';
                  tr4.style.display = '';
              }


              if (tr3) { tr3.style.display = ''; }
              if (tbl) { tbl.style.display = ''; }
          }
      }

          function ToggleProgressNoteSectionDisplay(radioBtn)
          {
            if ($(radioBtn).hasClass("includeProgressNote") && $(radioBtn).is(':checked'))
                $(radioBtn).parent().children('div[id*="divProgressNoteSection"]').show();
            else
                $(radioBtn).parent().children('div[id*="divProgressNoteSection"]').hide();
          }

  </script>
  <asp:Table ID="tblTitleChange" Width="100%" runat="server" Visible="true" Style="padding-bottom: 0px; padding-top: 5px;">
    <asp:TableRow ID="trTitleChange" runat="server" Width="100%">
      <asp:TableCell ID="tcTitle" runat="server" HorizontalAlign="Left" Width="55%" VerticalAlign="Top">
        <asp:HiddenField ID="hdnTitleID" runat="server" Value="" />
        <asp:HiddenField ID="hdnIncludeInProgressNote" runat="server" Value="" />
        <asp:HiddenField ID="hdnProgressNoteSection" runat="server" Value ="" />
        <asp:Label Text="" Width="100%" ID="lblTitle" runat="server" Font-Bold="true" Font-Size="Larger" />
        <WoundExpert:TextBox Text="" Visible="false" Width="95%" ID="txtTitle" runat="server" />
      </asp:TableCell>
      <asp:TableCell ID="tcProgressNote" runat="server" Visible ="false">
        <asp:Label Text="" ID="lblIncludeInProgressNote" runat="server" Font-Italic="true"></asp:Label>
        <input id="rbNotIncludedProgressNote" type="radio" visible="false" value ="0" runat="server" onclick="ToggleProgressNoteSectionDisplay(this);"/><asp:Label ID="lblrbNotIncludedProgressNote" Text="Do not include form in Progress Note" runat="server" Visible="false" /><br/>
        <input id="rbIncludedProgressNote" type="radio" visible="false" value ="1" runat ="server"  onclick="ToggleProgressNoteSectionDisplay(this);" class="includeProgressNote"/><asp:Label ID="lblrbIncludedProgressNote" Text="Include form in Progress Note" runat="server" Visible="false" />
        <div runat="server" id="divProgressNoteSection" visible="false">
          <asp:Label ID="lblProgressNoteSection" runat="server" Text="Section: " style="padding-left:20px;"></asp:Label>
          <asp:DropDownList ID="ddlProgressNoteSection" runat="server" />
        </div><br />
        <input id="rbConfigureProgressNoteByGroup" type="radio" visible="false" value ="2" runat ="server" onclick="ToggleProgressNoteSectionDisplay(this);"/><asp:Label ID="lblrbConfigureProgressNoteByGroup" Text="Configure Progress Note by group" runat="server" Visible="false"/>
      </asp:TableCell>
      <asp:TableCell ID="tcEditTitleLink" runat="server" HorizontalAlign="Right">
        <asp:LinkButton ID="lnkBtnEditTitle" runat="server" OnClick="btnEditTitle_Click" Text="Edit" CausesValidation="false" />
      </asp:TableCell>
    </asp:TableRow>
    <asp:TableRow ID="trTitleValidator" runat="server">
        <asp:TableCell ID="tcTitleValidator" runat="server" HorizontalAlign="Center" ColumnSpan="3">
            <asp:Label CssClass="CallOut" ID="lblTitleWarning" runat="server" Visible="false" Text="* Title cannot have more than 100 characters."></asp:Label>
            <asp:Label CssClass="CallOut" ID="lblTitleRequired" runat="server" Visible="false" Text="* Title cannot be blank."></asp:Label>
        </asp:TableCell>
    </asp:TableRow>
    <asp:TableRow ID="trSubmitTitle" runat="server" Visible="false">
      <asp:TableCell HorizontalAlign="Center" ColumnSpan="3">
        <br />
        <asp:ImageButton CausesValidation="false" ID="ImageButton1" runat="server" ImageUrl="~/images/btn_submit.gif" OnClick="btnSubmitNewTitle_Click" />
        &nbsp;&nbsp
        <asp:ImageButton CausesValidation="false" ID="ImageButton2" runat="server" ImageUrl="~/images/Cancel.gif" OnClick="btnCancelNewTitle_Click" />
      </asp:TableCell></asp:TableRow>
  </asp:Table>
  <asp:DataList ID="dlItems" runat="server" ExtractTemplateRows="True" DataKeyField="FacilityID" Width="100%" HorizontalAlign="center" OnItemDataBound="DataListBinding" OnEditCommand="dlItem_EditCommand" OnCancelCommand="dlItem_CancelCommand" OnUpdateCommand="dlItem_UpdateCommand" OnDeleteCommand="dlItem_DeleteCommand" EditItemStyle-CssClass="SearchResultsEdit" CssClass="SearchResults">
    <ItemStyle CssClass="x" />
    <AlternatingItemStyle CssClass="z" />
    <HeaderStyle CssClass="CalendarHeaderAlignLeft" />
    <HeaderTemplate>
      <asp:Table ID="tblHeader" runat="server">
        <asp:TableRow ID="trHeader" runat="server">
          <asp:TableCell ID="TableCellH1" runat="server" Width="6%" HorizontalAlign="Center">Sort</asp:TableCell>
          <asp:TableCell ID="TableCellH2" runat="server">Description</asp:TableCell>
          <%--</asp:TableCell><asp:TableCell ID="TableCellH5" runat="server" Width="5%" ColumnSpan="1" HorizontalAlign="Center">Score</asp:TableCell>--%>
          <asp:TableCell ID="TableCellH6" runat="server" ColumnSpan="3"></asp:TableCell>
        </asp:TableRow>
      </asp:Table>
    </HeaderTemplate>
    <ItemTemplate>
      <asp:Table ID="tblCustomItems" runat="server" Width="100%">
        <%-- GROUP ROW --%>
        <asp:TableRow ID="trItemGroup" runat="server">
          <asp:TableCell ID="TableCellG1" runat="server" Width="6%" HorizontalAlign="Center">
            <asp:ImageButton CausesValidation="false" ID="btnMoveGroupU" runat="server" ImageUrl="~/images/btn_up_large.gif" CommandArgument='<%# Eval("GroupID") %>' CommandName="Up" OnClick="btnMoveGroup_Click" />&nbsp;
            <asp:ImageButton CausesValidation="false" ID="btnMoveGroupD" runat="server" ImageUrl="~/images/btn_down_large.gif" CommandArgument='<%# Eval("GroupID") %>' CommandName="Down" OnClick="btnMoveGroup_Click" />
          </asp:TableCell>
          <asp:TableCell ID="TableCellG2" runat="server" ColumnSpan="1" Width="47%" HorizontalAlign="Left" Wrap="true" style="text-align: left;">
            <asp:Label ID="lblGroupName" runat="server" Font-Bold="true" Text='<%# Eval("GroupName") %>' />
            <asp:Label ID="lblGroupID" runat="server" Text='<%# Eval("GroupID") %>' Visible="false" />
          </asp:TableCell>
          <%--<asp:TableCell ID="TableCell2" runat="server" ColumnSpan="1"></asp:TableCell>--%>
          <asp:TableCell ID="TableCellG3" runat="server" Width="8%" HorizontalAlign="Center" VerticalAlign="Middle">
            <asp:LinkButton ID="lnkBtnAddItem" runat="server" CommandArgument='<%# Eval("GroupID") %>' CommandName='<%# Eval("GroupName") %>' CausesValidation="false" OnClick="btnAddItem_Click" ToolTip="Add an item to this group." Text="<img src='../images/btn_add.gif' style='vertical-align: middle'/> Item" />
          </asp:TableCell>
          <asp:TableCell ID="TableCellG4" runat="server" Width="5%">
            <a href="javascript:void(null);" runat="server" id="lnkEditGroup">Edit</a>
            <%--<asp:LinkButton ID="lnkEditGroup" runat="server" CommandArgument="Group" CausesValidation="false" CommandName="Edit" Text="Edit"></asp:LinkButton>--%>
          </asp:TableCell>
          <asp:TableCell ID="TableCellG5" runat="server" Width="7%">
            <%--<asp:LinkButton ID="lnkBtnDeleteGroup" runat="server" CommandArgument="Group" CausesValidation="false" CommandName="Delete" Text="Delete" Visible="False"></asp:LinkButton>
            <a href="javascript:void(null);" id="lnkDeleteGroup" runat="server">Delete</a>--%>
            <a href="javascript:void(null);" onclick="DeleteGroup(<%# Eval("GroupID") %>);">Delete</a>
          </asp:TableCell>
        </asp:TableRow>
        <%-- ITEM ROW --%>
        <asp:TableRow ID="trItem" runat="server">
          <asp:TableCell ID="TableHeaderCellI2" runat="server" Width="6%" HorizontalAlign="Center">
            <asp:ImageButton CausesValidation="false" ID="btnMoveItemUp" runat="server" ImageUrl="~/images/btn_up_small.gif" CommandArgument='<%# Eval("ItemID") %>' CommandName="Up" OnClick="btnMoveItem_Click" />&nbsp;
            <asp:ImageButton CausesValidation="false" ID="btnMoveItemDown" runat="server" ImageUrl="~/images/btn_down_small.gif" CommandArgument='<%# Eval("ItemID") %>' CommandName="Down" OnClick="btnMoveItem_Click" />
          </asp:TableCell>
          <asp:TableCell ID="TableCell3" runat="server" ColumnSpan="1" HorizontalAlign="left" Style="padding-left: 10px; text-align: left;" Wrap="true">
            <asp:Label ID="lblItemID" runat="server" Text='<%# Eval("ItemID") %>' Visible="false" />
            <asp:Label ID="lblItemGroupID" runat="server" Text='<%# Eval("GroupID") %>' Visible="false" />
            <asp:Label ID="lblText" runat="server" Text='<%# Eval("ItemText") %>' />
          </asp:TableCell>
          <%--<asp:TableCell ID="TableCellI4" runat="server" Width="5%">
            <asp:Label ID="lblAssessmentItemScore" runat="server" Enabled="false" Text='<%# Eval("AssessmentScore")%>' />
          </asp:TableCell>--%>
          <asp:TableCell ID="TableCell5" runat="server" Width="8%">
          </asp:TableCell>
          <asp:TableCell ID="TableCellI6" runat="server" Width="5%">
            <asp:LinkButton ID="lnkEditItem" CausesValidation="false" runat="server" CommandArgument='<%# Eval("ItemID") %>' CommandName='<%# Eval("GroupID") %>' OnClick="btnEditItem_Click" Text="Edit" />
          </asp:TableCell>
          <asp:TableCell ID="TableCellI7" runat="server" Width="7%">
            <asp:LinkButton ID="lnkBtnDeleteItem" runat="server" CommandArgument="Item" CommandName="Delete" Text="Delete" Visible="False"></asp:LinkButton>
            <a href="javascript:void(null);" id="lnkDeleteItem" runat="server">Delete</a>
          </asp:TableCell>
        </asp:TableRow>
      </asp:Table>
    </ItemTemplate>
    <EditItemTemplate>
      <asp:Table ID="tblEditMain" runat="server" Width="100%">
        <asp:TableRow ID="trEditHeader" CssClass="CalendarHeader">
          <asp:TableCell ID="TableCell1" ColumnSpan="5" runat="server">
            <asp:Label ID="lblEditHeader" runat="server" Text='<%# Eval("GroupName") %>'></asp:Label>
          </asp:TableCell></asp:TableRow>
        <asp:TableRow ID="trEditGroup" runat="server" Height="35px" CssClass="SearchResultsEdit">
          <asp:TableCell ID="TableCellE2" runat="server" ColumnSpan="5" Width="85%" HorizontalAlign="left">
            Group Name:
            <WoundExpert:TextBox ID="txtGroupNameToEdit" runat="server" Text='<%# Eval("GroupName") %>' Width="78%" />
            <asp:HiddenField ID="hdnEditGroupID" runat="server" Value='<%# Eval("GroupID") %>' />
            <asp:HiddenField ID="hdnGroupSortOrder" runat="server" Value='<%# Eval("GroupSortOrder") %>' />
          </asp:TableCell></asp:TableRow>
        <asp:TableRow ID="trSubmitEditGroup" runat="server" Height="35px" VerticalAlign="Bottom" CssClass="SearchResultsEdit">
          <asp:TableCell HorizontalAlign="Center" ColumnSpan="5">
            <asp:ImageButton ID="btnSubmitEditGroup" runat="server" ImageUrl="~/images/btn_submit.gif" CommandName="Update" CommandArgument="Group" />
            &nbsp;&nbsp
            <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl="~/images/Cancel.gif" CommandName="Cancel" CausesValidation="false" />
          </asp:TableCell></asp:TableRow>
        <asp:TableFooterRow ID="tblEditFooter" CssClass="EditItemFooter">
          <asp:TableCell ID="TableCell3" ColumnSpan="5" CssClass="CalendarHeader" runat="server">
          </asp:TableCell></asp:TableFooterRow>
      </asp:Table>
    </EditItemTemplate>
  </asp:DataList>


 
  