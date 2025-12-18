<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_Password" Codebehind="Password.ascx.cs" %>
<table width="50%">
    <tr runat="server" id="trOldPassword">
        <td>Old Password:</td>
        <td>
            <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password"></asp:TextBox>
            <asp:RequiredFieldValidator CssClass="CallOut" ID="rqdTxtOldPassword" runat="server" ControlToValidate="txtOldPassword" Display="Dynamic" EnableClientScript="false" Text="<br />Old Password must be filled out." />
        </td>
    </tr>
    <tr>
        <td>Password:</td>
        <td>
            <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password"></asp:TextBox>
            <asp:RequiredFieldValidator CssClass="CallOut" ID="rqdTxtNewPassword" runat="server" ControlToValidate="txtNewPassword" Display="Dynamic" EnableClientScript="false" Text="<br />New Password must be filled out." />
        </td>
    </tr>
    <tr>
        <td>Confirm Password:</td>
        <td>
            <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password"></asp:TextBox>
            <asp:RequiredFieldValidator CssClass="CallOut" ID="rqdTxtConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword" Display="Dynamic" EnableClientScript="false" Text="<br />Confirm Password must be filled out." />
        </td>
    </tr>
    <tr>
        <td colspan="2" align="center">
            <asp:Label CssClass="CallOut" ID="lblOldPasswordBad" runat="server" Visible="false" Text="<br />Old Password is not valid." ForeColor="red"/>            
            <asp:CompareValidator CssClass="CallOut"  ID="cmpOldNew" runat="server" ControlToValidate="txtNewPassword" ControlToCompare="txtOldPassword" Display="Dynamic" EnableClientScript="false" Operator="NotEqual" Text="<br />The New Password must be different from the Old Password." />            

            <asp:CompareValidator CssClass="CallOut"  ID="cmpPasswordConfirm" runat="server" ControlToValidate="txtNewPassword" ControlToCompare="txtConfirmPassword" Display="Dynamic" EnableClientScript="false" Operator="Equal" Text="<br />The New Password and Confirm Password don't match." />

            <asp:Label CssClass="CallOut" ID="lblPasswordReuse" runat="server" Visible="false" Text="<br />The New Password is the duplicate of a prior password, and cannot be reused yet."/>    
            <asp:RegularExpressionValidator ID="regexStrongPassword" runat="server" Display="Dynamic" ErrorMessage="RegularExpressionValidator" ControlToValidate="txtNewPassword" CssClass="CallOut" EnableClientScript="false" />
            <asp:Label CssClass="CallOut" ID="lblNameInPassword" runat="server" Visible="false" Text="<br />The New Password cannot contain the user's last name or user name." />
        </td>
    </tr>
</table>