<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WoundExpertLogin" Codebehind="WoundExpertLogin.ascx.cs" %>
<!--Begin Login UserControl-->
<script language="javascript" type="text/javascript" >
    document.onkeypress = function(e) {
        var capsWarning = document.getElementById('spnCapsLockWarning');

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
<div class="loginForm">
    <table width="100%">
        <tr id="trBetaTitle"  runat="server" style="text-align: center;" visible="false">
            <td colspan="2">
                <b>WoundExpert Beta Site</b>
                <br /><br /><br />
            </td>
        </tr>
        <tr>
            <td style="white-space: nowrap;">
                User Name:
            </td>
            <td>    
                <asp:TextBox ID="txtUserName" runat="server" Width="143px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>
                Password:
            </td>
            <td>
                <asp:TextBox ID="txtPassword" runat="server" Width="143px" TextMode="Password"></asp:TextBox>
            </td>
        </tr>
        <tr id="trWoundExpertLoginFacilities">
            <td>
                <span id="ddlFacilitiesLabel" style="display:none;">Facility:</span>&nbsp;
            </td>
            <td>
                <asp:DropDownList ID="ddlFacilities" runat="server" style="display:none;" />&nbsp;
            </td>
        </tr>        
        <tr>
            <td colspan="2" align="center" style="padding:10px;">
                <asp:Button ID="btnFakeLogin" runat="server" Text="Login" Visible="False" OnClick="btnFakeLogin_Click" />
                <input type="image" id="btnLoginStart" src="../Images/btn_login.gif" />
                <a href="#" onclick="CompleteLogin();" id="btnLoginComplete" style="display:none;">
                    <img src="../Images/btn_Select_Facility.gif" alt="Select Facility" />
                </a>
            </td>
        </tr>
        <tr>
            <td id="tdForgotPassword" colspan="2" align="center">
                <asp:LinkButton ID="lnkForgotPassword" runat="server" 
                    onclick="lnkForgotPassword_Click1">Reset User Login</asp:LinkButton>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                <span id="spnCapsLockWarning" class="CallOut" style="display:none;">The Caps Lock Feature is currently engaged.  <br /><br />Passwords are case sensitive and this may cause it to be rejected.</span>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                <span id="spnLoginError" class="CallOut" style="display:none;">The username or password was incorrect.</span>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                <span id="spnUserLockedOut" class="CallOut" style="display:none;"><span runat="server" id="spnUserLockedOutMessage">The specified user has been locked out of the system. <br /><br /> Please contact your system administrator.<br /><br /></span></span> 
            </td>
        </tr>
        <tr>
            <td colspan="4" align="center">
                <span id="spnAttemptResultsInLockOut" class="CallOut" style="display:none;"><span runat="server" id="spnAttemptResultsInLockOutMessage"><b>User Locked Out</b><br />You have exceeded the number of failed login attempts allowed.<br /><br />Use the Forgot Password? link below to reset your account. This method requires that your account configuration includes a valid email address and a response to the Identity Verification Question.<br /><br />If you cannot gain access please contact your administrator to reset your account.</span></span>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                <span id="spnInvalidURL" class="CallOut" runat='server' style="display:none;"><b>No available facilities.</b><br /><br />No facilities are available for this username on this website. <br /><br /> Please contact your system administrator.<br /><br /></span>
            </td>
        </tr>
        <tr>
            <td id="tdUserNameRequired" colspan="2" align="center">
                <asp:Label id="lblUserNameRequired" runat="server" class="CallOut" Visible="false"><br />User Name is required for password recovery.</asp:Label>
            </td>
        </tr>
        <tr>
            <td id="tdUserAccountDeleted" colspan="2" align="center">
                <asp:Label id="lblUserAccountDeleted" runat="server" class="CallOut" Visible="false"><br />Your account is no longer active. Please contact your facility administrator to regain access.</asp:Label>
            </td>
        </tr>
        <tr id="trBetaMessage" runat="server" style="text-align: center;" visible="false">
            <td colspan="2">
                <br />
                If you have been redirected here after logging in, please re-enter your username and password.
                <br /><br />
                You have been redirected to the beta site because your facility has opted into a
                beta program for a new or updated feature of the system.
                <br /><br />
                Any feedback on the beta features is strongly encouraged. Thank you for your input.
            </td>
        </tr>
    </table>
</div>
<!--End Login UserControl -->