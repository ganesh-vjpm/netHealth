<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_TabbedContainer" Codebehind="TabbedContainer.ascx.cs" %>
<script type="text/javascript" language="javascript">

    $(document).ready(function () {
        var mainTabDiv = $('#<%= tabs.ClientID %>').filter(":visible"); //visible necessary for secondary tabs where many might exist with same name

        $(mainTabDiv).consoleTabs('init', '<%= this.Mode %>',  <%= this.TabScrollStepSize%>, '<%=this.SelectedTab.ID %>');
        if(<%=NoTabSelected.ToString().ToLower() %>)
            $(mainTabDiv).consoleTabs('unSelectAllTabs');
    });
</script>
<div id="tabs" runat="server" style="height: 100%;overflow:hidden;">
  <table width="100%" cellpadding="0" cellspacing="0" style="border-collapse:collapse; border:0;" ID="tblSecondaryTabs">
      <tr>
          <td id="scroll-left" width="20px" style="display: none; cursor:pointer;">
              &lt;
          </td>
          <td id="scroll-main">
            <div id="divWrapperForIEOverflow" style="overflow:hidden;position:relative">
              <ul id="ulTabs" runat="server" style="padding-left: 2px; padding-right: 2px;">
                  <asp:PlaceHolder ID="plcTabs" runat="server"></asp:PlaceHolder>  
              </ul>
            </div>
          </td>
          <td id="scroll-right" width="20px" style="display: none;cursor:pointer;">
              &gt;
          </td>
          <td id="right-static-placeholder">
            <asp:PlaceHolder ID="plcRightContent" runat="server"></asp:PlaceHolder>
          </td>
      </tr>
  </table>

    <asp:PlaceHolder ID="plcContent" runat="server"></asp:PlaceHolder>
</div>
