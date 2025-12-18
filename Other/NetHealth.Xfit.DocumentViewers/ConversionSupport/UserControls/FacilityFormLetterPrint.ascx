<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_FacilityFormLetterPrint" Codebehind="FacilityFormLetterPrint.ascx.cs" %>
<%@ Register TagPrefix="cc"
    Namespace="Winthusiasm.HtmlEditor"
    Assembly="Winthusiasm.HtmlEditor" %>
<div style="width: 660px; padding-bottom: 5px;">  
     <asp:PlaceHolder ID="plcScriptManager" runat="server"></asp:PlaceHolder>
    <cc:HtmlEditor ID="txtLetterText" runat="server" Width="700px" />
    <asp:Label ID="lblLetterText" runat="server" Visible="False" />
</div>
