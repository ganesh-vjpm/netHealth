<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_TaskList" Codebehind="TaskList.ascx.cs" %>
<div id="divTasks" runat="server" />
<div id="divCompleteButton" runat="server" class="centered" style="padding-bottom:10px;">    
    <asp:ImageButton ID="btnCompleteTasks" runat="server" ImageUrl="../images/btn_submit.gif" OnClick="btnCompleteTasks_Click" />
</div>
<div id="divNoTasks" runat="server" style="padding-bottom:10px;" />




