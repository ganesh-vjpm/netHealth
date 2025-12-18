<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WoundExpertLoginStatus" Codebehind="WoundExpertLoginStatus.ascx.cs" %>
  <script language="javascript" type="text/javascript">
    var AJAXurl;

    function ProcessBlockedMessages() {
      var blockedMessages = "";
      $('.sysMessage').each(function () {
        if ($(this).find('input').attr('checked'))
          blockedMessages += $(this).attr('messageID') + ",";
      });

      var url = AJAXurl + "?IDs=" + encodeURIComponent(blockedMessages);
      $.ajax({
        url: url,
        success: function (data) { }
      });
      CloseCenteredDiv('messageWindow');
    }

    function ProcessRequiredSignaturesMessage() {
      if ($('#chkRequiredSignaturesBlockMessage').attr('checked')) {
        $.ajax({
          type: "POST",
          url: "../Login/BlockRequiredSignaturesMessage"
        });
      }
      CloseCenteredDiv('requiredSignaturesWindow');
    }

    function ShowCapsLockWarningSwitchUser(e) {
      var capsWarning = document.getElementById('spnCapsLockWarningSwitchUser');

      e = e ? e : typeof event != 'undefined' ? event : null;

      // FireFox uses event.which, IE uses event.keyCode
      var Key = e.keyCode ? e.keyCode : e.which ? e.which : e.charCode;

      if ((Key >= 65 && Key <= 90) || (Key >= 97 && Key <= 122)) {
        if (((Key >= 65 && Key <= 90) && !e.shiftKey) || ((Key >= 97 && Key <= 122) && e.shiftKey)) {
          // make warning visible
          capsWarning.style.display = '';
        }
        else {
          // hide warning
          capsWarning.style.display = 'none';
        }
      }
    } 
  </script>
    <div id="logoutWindow" class="standardWindow" style="position:absolute;width:300px;display:none;">
        <table cellspacing="0">
            <tr id="trLogoutConfirm" style="display:none;">
                <td>
                    <table cellspacing="0">
                        <tr>
                            <th colspan="2" align="center">
                                <span style="float: right; margin-right: 3px;">
                                    <a href="javascript:void(null);" onclick="CloseCenteredDiv('logoutWindow');">
                                        <img src="../images/btn_close.gif" />
                                    </a>
                                </span>
                                <div style="margin-left: 18px;">
                                    Logout Confirm
                                </div>
                            </th>            
                        </tr>
                        <tr>
                            <td colspan="2">&nbsp;</td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                Are you sure you want to logout? 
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
                                <a href="#" onclick="Logout();"><img src='<%=ResolveUrl("~/Images/btn_yes.gif")%>' /></a>
                                &nbsp;
                                <a href="javascript:void(null);" onclick="CancelLogout();"><img src='<%=ResolveUrl("~/Images/btn_no.gif")%>' /></a>
                                &nbsp;
                                <a href="javascript:void(null);" onclick="StartSwitchUser();"><img src='<%=ResolveUrl("~/Images/btn_switch_user.gif")%>' /></a>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">&nbsp;</td>
                        </tr>        
                    </table>
                </td>
            </tr>
            <tr id="trSwitchUser" style="display:none;">
                <td>
                    <table cellspacing="0">
                        <tr>
                            <th colspan="2" align="center">
                                <span style="float: right; margin-right: 3px;">
                                    <a href="javascript:void(null);" onclick="CloseCenteredDiv('logoutWindow');">
                                        <img src="../images/btn_close.gif" />
                                    </a>
                                </span>
                                <div style="margin-left: 18px;">
                                    Switch User
                                </div>                                
                            </th>            
                        </tr>
                        <tr>
                            <td colspan="2">&nbsp;</td>
                        </tr>
                        <tr>
                            <td>
                                Username:
                            </td>
                            <td>
                                <input type="text" id="txtUserName" name="txtUserName" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Password:
                            </td>
                            <td>
                                <input type="password" id="txtPassword" name="txtPassword" onkeypress="ShowCapsLockWarningSwitchUser(event)" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <span id="spnLoginErrorMsg" style="color:Red;display:none;">The username or password was incorrect.</span>
                                <span id="spnLoginLockedOutMsg" style="color:Red;display:none;">The user is locked out.</span>
                                <span id="spnCapsLockWarningSwitchUser" style="color:Red;display:none;">The Caps Lock Feature is currently engaged.  <br /><br />Passwords are case sensitive and this may cause it to be rejected.</span>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <a href="#" onclick="CheckUser();"><img src='<%=ResolveUrl("~/Images/btn_Login.gif")%>' /></a>
                                &nbsp;
                                <%-- <a href="javascript:void(null);" onclick="CancelLogout();"><img src='<%=ResolveUrl("~/Images/cancel.gif")%>' /></a>--%>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">&nbsp;</td>
                        </tr>        
                    </table>
                </td>
            </tr>            
        </table>
    </div>
    <div id="messageWindow" class="standardWindow" style="font-size:11px;height:auto;width:620px;display:none;z-index:101;">
        <table cellspacing="0" cellpadding="0">
            <tr id="trDisplayMessage" style="display:none;">
                <td>
                    <table cellspacing="0" cellpadding="0">
                        <tr>
                            <th colspan="2" align="center">
                                <span style="float: right; margin-right: 3px;">
                                    <a href="javascript:void(null);" onclick="CloseCenteredDiv('messageWindow');">
                                        <img runat="server" id="btnCloseImage" />
                                    </a>
                                </span>
                                <div style="margin-left: 18px;">
                                    Active System Messages
                                </div>                                
                            </th>            
                        </tr>
                        <tr align="center">
                            <td colspan="2" style="font-size:11px;">
                                <asp:Label ID="lblMessageCount" runat="server"></asp:Label><br />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="font-size:11px;">
                                <asp:DataList ID="listMessages" runat="server" ExtractTemplateRows="true" DataKeyField="Idnumber"
                                    HorizontalAlign="center" CssClass="noBorders cen" ShowFooter="false" ShowHeader="false" 
                                    OnItemDataBound="listMessages_ItemDataBound">
                                    <ItemTemplate>
                                        <asp:Table ID="tblItemDetails" runat="server" CssClass="cen">
                                            <asp:TableRow >
                                                <asp:TableCell Width="35px"></asp:TableCell>
                                                <asp:TableCell>
                                                    <div class="cg ThreeCells">
                                                        <h2>
                                                            <%# Eval("Subject") %>
                                                        </h2>
                                                        <div style="font-size:11px; border-bottom: none; padding-bottom: 10px;" class="cgBody ThreeCells bb" id="divMessage" runat="server" />
                                                        <div style="font-size:11px; border-top: none; padding-top: 0px; text-align: center;" class="cgBody ThreeCells bb">
                                                          <WoundExpert:CheckBox ID="chkBlockMessage" runat="server" Text="Do not show me this message again." />
                                                        </div>
                                                    </div>
                                                </asp:TableCell>
                                            </asp:TableRow>
                                        </asp:Table>
                                    </ItemTemplate>
                                </asp:DataList>
                            </td>
                        </tr>
                        <tr style="border-bottom-width:0px">
                            <td colspan="2" align="center">
                                <a href="javascript:void(null);" onclick="ProcessBlockedMessages();">
                                    <img runat="server" id="btnCloseLargeImage"/>
                                </a>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
    <div id="requiredSignaturesWindow" class="standardWindow" style="font-size:11px;height:auto;width:620px;display:none;">
        <table cellspacing="0" cellpadding="0">
            <tr>
                <td>
                    <table cellspacing="0" cellpadding="0">
                        <tr>
                            <th colspan="2" align="center">
                                <span style="float: right; margin-right: 3px;">
                                    <a href="javascript:void(null);" onclick="CloseCenteredDiv('requiredSignaturesWindow');">
                                        <img runat="server" id="btnRequiredSignaturesCloseImage" />
                                    </a>
                                </span>
                                <div style="margin-left: 18px;">
                                    Required Signatures
                                </div>                                
                            </th>            
                        </tr>
                        <tr>
                            <td colspan="2" style="font-size:11px;">
                                <asp:Table ID="tblItemDetails" runat="server" CssClass="cen">
                                    <asp:TableRow >
                                        <asp:TableCell Width="35px"></asp:TableCell>
                                        <asp:TableCell>
                                            <div class="cg ThreeCells">
                                                <h2>
                                                    <%# Eval("Subject") %>
                                                </h2>
                                                <div style="font-size:11px; border-bottom: none; padding-bottom: 10px;" class="cgBody ThreeCells bb" id="divMessage">
                                                    Notice - You currently have unsigned documents awaiting your signature.  Please click the link below to sign your documents.<br />
                                                    <div style="text-align: center;"><a runat="server" id="aFormsToBeSigned">Documents to be signed</a></div>
                                                </div>
                                                <div style="font-size:11px; border-top: none; padding-top: 0px; text-align: center;" class="cgBody ThreeCells bb">
                                                    <WoundExpert:CheckBox ID="chkRequiredSignaturesBlockMessage" runat="server" Text="Do not show me this message again today." CssClass="requiredSignatureMessage" ClientIDMode="Static" />
                                                </div>
                                            </div>
                                        </asp:TableCell>
                                    </asp:TableRow>
                                </asp:Table>
                            </td>
                        </tr>
                        <tr style="border-bottom-width:0px">
                            <td colspan="2" align="center">
                                <a href="javascript:void(null);" onclick="ProcessRequiredSignaturesMessage();">
                                    <img runat="server" id="btnRequiredSignaturesCloseLargeImage"/>
                                </a>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
<div id="statusstrip">    
    <div class="statusWrap">
    <span id="StatusBar">
        <asp:Label ID="lblEditingCriticalFields" runat="server" Text="Editing Critical Fields &nbsp;" CssClass="CallOut" Visible="False" />
        <asp:Label ID="WelcomeMessage" runat="server" Text=""></asp:Label><asp:Label ID="lblBar" runat="server" Text=" |"></asp:Label>      	
        <asp:Label ID="lblFacilityName" runat="server" CssClass="FacilityTitle" />
        <a id="lnkFacilityname" runat="server" href="javascript:void(null);" class="FacilityTitle" />
        <br />
        <span id="spnInboxWrap" style="position:relative;" visible="true" runat="server">
                <a id="lnkUserInbox" runat="server">Inbox</a> |
        </span>
        <a href='<%=ResolveUrl("~/Misc/Help.aspx")%>' target="_blank">Help</a> | 
        <a href="javascript:void(null);" onclick="CreateFullScreenModal('<%=ResolveUrl("~/Misc/feedback.aspx")%>');">Feedback</a> |
        <asp:Literal ID="litSwitchFacility" runat="server" Visible="false">
            <span id="spnSelectFacilityLink" style="position:relative">
                <a href="javascript:void(null);" onclick="StartSwitchFacilities();">Switch Facility</a> |
            </span>
        </asp:Literal>
        <asp:HyperLink ID="lnkLogInOut" runat="server" />
    </span>
    <img id="imgWELogo" runat="Server" src="../images/WoundExpertMastHeadLogo.gif" class="facilityImage" />
    <asp:Button ID="btnFakeSwitchFacility" runat="server" Visible="false" OnClick="btnFakeSwitchFacility_Click" />
    <asp:Button ID="btnFakeLogout" runat="server" Visible="false" OnClick="btnFakeLogout_Click" />
    </div>
</div>

