<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ReDocLegacyClinicalDocumentViewer" Codebehind="ReDocLegacyClinicalDocumentViewer.ascx.cs" %>

<link href="../Styles/ReDocLegacyClinicalXml.css" runat="server" rel="stylesheet" type="text/css" />

<div class="ReDocLegacyClinicalXml">
    <asp:Xml TransformSource="../Styles/xml/ReDocLegacyClinicalXml.xsl" runat="server" ID="xmlServerControl"></asp:Xml>
</div>

<script type="text/javascript" src="../include/ReDocLegacyClinicalXml.js"></script>   
