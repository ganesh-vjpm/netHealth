<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ROSDocumentViewer" Codebehind="ROSDocumentViewer.ascx.cs" %>

<WoundExpert:ContentGroup ID="cgInfoObtained" runat="server" Title="Information Obtained From" BodyCSSClass="cgBodyNoBGNoPad">
    <asp:Label ID="lblInformationObtained" runat="server" /><asp:Label ID="lblUnableToObtainDetail" runat="server"></asp:Label>
</WoundExpert:ContentGroup>
<asp:Label ID="lblUnableToProvideHistory" runat="server" Text="<br />Patient / Caregiver unable to provide history." />
<div id="cgROS" runat="server" />