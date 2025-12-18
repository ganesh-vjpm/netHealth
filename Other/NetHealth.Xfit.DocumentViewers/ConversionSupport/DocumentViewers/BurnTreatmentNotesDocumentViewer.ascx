<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_BurnTreatmentNotesDocumentViewer" Codebehind="BurnTreatmentNotesDocumentViewer.ascx.cs" %>
<%@ Register Src="../UserControls/BurnTreatmentNotes.ascx" TagName="BurnTreatmentNotes" TagPrefix="WoundExpert" %>
<div>
  <h2>
    Treatment Notes</h2>
  <div>
    <WoundExpert:BurnTreatmentNotes ID="ucBurnTreatmentNotes" runat="server">
    </WoundExpert:BurnTreatmentNotes>
  </div>
</div>