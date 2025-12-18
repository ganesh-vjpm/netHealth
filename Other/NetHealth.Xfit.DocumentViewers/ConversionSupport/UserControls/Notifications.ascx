<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_Notifications" Codebehind="Notifications.ascx.cs" %>


<div id="divNotifications" runat="server" class="NotificationsMainContent">    
    <div id="divNotificationsOuterDiv" class="NotificationsOuterDiv">
        <div id="divNotificationsBody" class="NotificationsBody">    
            <asp:Repeater ID="rptNotifications" runat="server" OnItemDataBound="rptNotifications_ItemBound">
                <HeaderTemplate>
                    <table id="tblNotifications" width="100%">                            
                        <tr>
                            <td style="width: 5%">
                                <b>No.</b>
                            </td>
                            <td style="width: 80%">
                                <b>Message</b>
                            </td>
                            <td style="width: 10%">
                                <b>Complete</b>
                            </td>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                        <tr id="trNotificationRow" runat="server">
                            <td valign="top">
                                <asp:Label ID="lblNotificationCount" runat="server"></asp:Label>
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            </td>
                            <td valign="top" align="center">
                                <asp:CheckBox ID="chkComplete" runat="server" />        
                                <asp:Label ID="lblNotificationCompleted" Text="Completed" runat="server"></asp:Label>  
                                <asp:HiddenField ID="hdnNotificationID" runat="server" />         
                                <asp:HiddenField ID="hdnTaskID" runat="server" />    
                                <asp:HiddenField ID="hdnCheckboxChecked" runat="server" />     
                            </td>
                        </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div id="divNotificationsTab" class="NotificationsTab">
        <img id="drawerClose" alt="close" src="../images/DrawerClose.gif"/>
        <img id="drawerOpen" alt="open" style="display: none;" src="../images/DrawerOpen.gif"/>
        &nbsp;
        Notifications               
    </div>
</div>