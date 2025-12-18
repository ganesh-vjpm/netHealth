<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PostureDocumentViewer" Codebehind="PostureDocumentViewer.ascx.cs" %>
<span id="spnGeneral" runat="server"><b>General Postural Assessment</b></span>
<table id="tblGeneral" runat="server" style="width: 35%;">
    <tr id="trSitting" runat="server">
        <td>Sitting Posture</td>
        <td>
            <asp:Label runat="server" ID="lblSittingPosture"></asp:Label></td>
    </tr>
    <tr id="trStanding" runat="server">
        <td>Standing Posture</td>
        <td>
            <asp:Label runat="server" ID="lblStandingPosture"></asp:Label></td>
    </tr>
    <tr id="trLordosis" runat="server">
        <td>Lordosis</td>
        <td>
            <asp:Label runat="server" ID="lblLordosis"></asp:Label></td>
    </tr>
    <tr id="trLateral" runat="server">
        <td>Lateral Shift</td>
        <td>
            <asp:Label runat="server" ID="lblLateralShift"></asp:Label></td>
    </tr>
    <tr id="trSymptom" runat="server">
        <td>Symptoms with Correction</td>
        <td>
            <asp:Label runat="server" ID="lblSymptoms"></asp:Label></td>
    </tr>
</table>
<div id="divSitting" runat="server">
    <span><b>Postural Observations in Sitting</b></span><br />
    <asp:Label runat="server" ID="lblChkSitting"></asp:Label>
    <asp:Label runat="server" ID="lblSittingComments"></asp:Label>
</div>
<div id="divStanding" runat="server">
    <span><b>Postural Observations in Standing</b></span><br />
    <asp:Label runat="server" ID="lblChkStanding"></asp:Label>
    <asp:Label runat="server" ID="lblStandingComments"></asp:Label>
</div>
<div id="divPosturecomments" runat="server">
    <span><b>Posture Comments</b></span><br />
    <asp:Label runat="server" ID="lblPostureComments"></asp:Label>
</div>
<div id="divErgonomic" runat="server">
    <span><b>Ergonomic Assessment</b></span><br />
    <asp:Label runat="server" ID="lblErgonomicComments"></asp:Label>
</div>

