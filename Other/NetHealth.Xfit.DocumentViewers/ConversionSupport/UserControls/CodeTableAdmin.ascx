<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CodeTableAdmin" Codebehind="CodeTableAdmin.ascx.cs" %>

<script language="javascript">

    var btnSubmitDefaultListID;

    function defaultListChangeCancel()
    {
        CloseCenteredDiv('confirmDefaultListAdd');
    }
    
    function ChangeDefaultList()
    {
        var frm;
        frm = SetEventTarget(btnSubmitDefaultListID);
        frm.submit();
    }
    
    function ConfirmDefaultListChange()
    {
        ShowCenteredDiv('confirmDefaultListAdd', true, 0, 100, true);
    }

</script>

<table width="100%">    
    <tr>
        <td colspan="2" align="center">
            <asp:LinkButton ID="lnkResetItems" runat="server" Text="Reset List to Default" OnClick="lnkResetItems_Click" />
            &nbsp;
        </td>
    </tr>
    <tr>
        <td align="center">
            <asp:Label ID="lblItems" runat="server" />
            <br />
            <asp:ListBox ID="lboItems" runat="server" Rows="15" Width="200px" />
        </td>
        <td align="left">
            <asp:Button ID="btnRemoveItem" runat="server" OnClick="btnRemoveItem_Click" />
        </td>        
    </tr>
    <tr><td colspan="2">&nbsp;</td></tr>
    <tr>
        <td align="center">
            <asp:Label ID="lblNewItem" runat="server" />
            <asp:TextBox ID="txtNewItem" runat="server" />
            &nbsp;
            <asp:Button ID="btnAddItem" runat="server" OnClick="btnAddItem_Click" />
        </td>
    </tr>
    <tr><td colspan="2">&nbsp;</td></tr>
    <tr><td colspan="2">&nbsp;</td></tr>
    <tr>
        <td colspan="2" align="center" width="100%">
            <table width="100%">
                <tr>
                    <td align="center" width="50%">
                        <asp:Label ID="lblExcludedItems" runat="server" Visible="False" />
                    </td>
                    <td align="left" width="50%">
                        <asp:ListBox ID="lboExcludedItems" runat="server" Rows="5" Width="200px" Visible="False" />            
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr><td colspan="2">&nbsp;</td></tr>
    <tr runat="server" id="trSubmitButtons">
        <td colspan="2" align="center">
            <asp:ImageButton ID="btnSave" CssClass="codeTableAdminSaveBtn" runat="server" ImageUrl="../images/btn_submit.gif" OnClick="btnSave_Click" />
            <a id="btnSaveClient" runat="server" href="javascript:void(null);" onclick="ConfirmDefaultListChange();" Visible="false">
                <img src="../images/btn_submit.gif" />
            </a>
            &nbsp;
            <asp:ImageButton ID="btnCancel" runat="server" ImageUrl="../images/cancel.gif" OnClick="btnCancel_Click" />
        </td>        
    </tr>
</table>
<div id="confirmDefaultListAdd" class="standardWindow" style="position:absolute;width:300px;display:none;">        
    <table cellspacing="0">
        <tr>
            <th colspan="3" align="center">                    
                <span style="float: right; margin-right: 3px;">
                    <a href="javascript:void(null);" onclick="defaultListChangeCancel();">
                        <img src="../images/btn_close.gif" />
                    </a>
                </span>
                <div style="margin-left: 18px;">                            
                    Default List Changed
                </div>                    
            </th>            
        </tr>
        <tr>
            <td colspan="2">&nbsp;</td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                Are you sure you want to change the default list for this Codetable?
            </td>
        </tr>
        <tr>
            <td colspan="2">&nbsp;</td>
        </tr>
        <tr>
            <td colspan="2">&nbsp;</td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                <a href="#" onclick="ChangeDefaultList();"><img src="../images/btn_yes.gif" /></a>                    
                &nbsp;
                <a href="javascript:void(null);" onclick="defaultListChangeCancel();"><img src="../images/btn_no.gif" /></a>                    
            </td>
        </tr>
        <tr>
            <td colspan="2">&nbsp;</td>
        </tr>        
    </table>
</div>
