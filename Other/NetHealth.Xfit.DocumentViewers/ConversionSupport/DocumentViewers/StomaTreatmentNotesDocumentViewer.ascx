<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_StomaTreatmentNotesDocumentViewer" Codebehind="StomaTreatmentNotesDocumentViewer.ascx.cs" %>
<%@ Register Src="../UserControls/StomaTreatmentNotes.ascx" TagName="StomaTreatmentNotes" TagPrefix="WoundExpert" %>
<div>
  <h2>
    Treatment Notes</h2>
  <div>
    <WoundExpert:StomaTreatmentNotes ID="ucStomaTreatmentNotes" runat="server">
    </WoundExpert:StomaTreatmentNotes>
  </div>
</div>