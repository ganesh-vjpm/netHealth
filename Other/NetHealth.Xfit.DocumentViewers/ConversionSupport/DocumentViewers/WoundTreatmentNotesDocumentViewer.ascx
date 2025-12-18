<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_WoundTreatmentNotesDocumentViewer" Codebehind="WoundTreatmentNotesDocumentViewer.ascx.cs" %>
<%@ Register Src="../UserControls/TreatmentNotes.ascx" TagName="TreatmentNotes" TagPrefix="WoundExpert" %>
<div>
  <h2>
    Treatment Notes</h2>
  <div>
    <WoundExpert:TreatmentNotes ID="ucTreatmentNotes" runat="server">
    </WoundExpert:TreatmentNotes>
  </div>
</div>
