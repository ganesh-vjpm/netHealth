<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_AllergyListDocumentViewer" Codebehind="AllergyListDocumentViewer.ascx.cs" %>
<%@ Register Src="../UserControls/Allergies.ascx" TagName="Allergies"  TagPrefix="WoundExpert" %>

<table id="tblAllergyChanges" runat="server" width="50%">
        <tr id="trNoChanges" runat="server" visible="false"><td>No changes to Allergies</td></tr>
        <tr id="trReportedAllergy" runat="server" visible="false"><td>No reported Allergies</td></tr>
</table>
<WoundExpert:Allergies ID="ucAllergies" runat="server" Mode="Details" />
<div id="divNotes" runat="server" class="cg" visible="false">
  <h2>Notes</h2>
  <div class="cgBodyNoBG">
    <asp:Label ID="lblAllergyNotes" runat="server"></asp:Label>
  </div>
</div>
