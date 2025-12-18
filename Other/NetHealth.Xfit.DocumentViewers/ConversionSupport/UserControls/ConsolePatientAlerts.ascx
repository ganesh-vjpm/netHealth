<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_ConsolePatientAlerts" Codebehind="ConsolePatientAlerts.ascx.cs" %>
<%--<asp:Table ID="tblAlerts" runat="server" width="100%">--%>
<div id="divAllergies" runat="server" style="width:160px; float:left; text-align:center; height:60px; background-color: #D5E6E9; font-size:x-small; line-height:11px;">
    <b><u>Allergies</u></b><br />
    <asp:Literal ID="litAllergies" runat="server"></asp:Literal>
</div>
<div id="divIsolation" runat="server" style="width:160px; float:left; text-align:center;height:60px; background-color: #D5E6E9; font-size:x-small; line-height:11px;">
    <b><u>Isolation</u></b><br />
    <asp:Literal ID="litIsolation" runat="server"></asp:Literal>
</div>
<div id="divFallAssessment" runat="server" style="width:160px; float:left; text-align:center;height:60px; background-color: #D5E6E9; font-size:x-small; line-height:11px;">
    <b><u>Fall Assessment</u></b><br />
    <asp:Literal ID="litFallAssessment" runat="server"></asp:Literal>
</div>
<div id="divNutrition" runat="server" style="width:160px; float:left; text-align:center;height:60px; background-color: #D5E6E9; font-size:x-small; line-height:11px;">
    <b><u>Nutrition</u></b><br />
    <asp:Literal ID="litNutrition" runat="server"></asp:Literal>
</div>
<div id="divPressureUlcer" runat="server" style="width:160px; float:left; text-align:center;height:60px; background-color: #D5E6E9; font-size:x-small; line-height:11px;">
    <b><u>Pressure Ulcer</u></b><br />
    <asp:Literal ID="litPressureUlcer" runat="server"></asp:Literal>
</div>
<div id="divNoAlerts" runat="server" style="width:150px;float:left;text-align:center;height:60px; background-color: #D5E6E9;" visible="false">
    <b>No patient alerts</b>
</div>
