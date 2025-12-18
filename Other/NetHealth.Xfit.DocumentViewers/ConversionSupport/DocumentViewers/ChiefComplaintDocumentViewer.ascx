<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ChiefComplaintDocumentViewer" Codebehind="ChiefComplaintDocumentViewer.ascx.cs" %>


<WoundExpert:ContentGroup ID="cgInfoObtained" runat="server" Title="Information Obtained From" BodyCSSClass="cgBodyNoBGNoPad">
    <asp:Label ID="lblInformationObtained" runat="server" /><asp:Label ID="lblUnableToObtainDetail" runat="server"></asp:Label>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgNotes" runat="server" Title="Chief Complaint Description" BodyCSSClass="cgBodyNoBGNoPad">
    <asp:Label ID="lblChiefComplaintNotes" runat="server" />
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgviewer" runat="server" Title="Chief Complaint" BodyCSSClass="cgBodyNoBGNoPad" Visible="false">
    <table>
        <tr>
        <td style="font-weight:bold;">Reason for Visit</td></tr>
        <tr><td style="padding-left:20px;"><asp:Label ID="lblReasonforVisit" runat="server" /></td></tr>
    </table>
</WoundExpert:ContentGroup>