<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ScarTreatmentNotesDocumentViewer" Codebehind="ScarTreatmentNotesDocumentViewer.ascx.cs" %>
<%@ Register Src="../UserControls/ScarTreatmentNotes.ascx" TagName="ScarTreatmentNotes" TagPrefix="WoundExpert" %>
<div>
  <h2>
    Treatment Notes</h2>
  <div>
    <WoundExpert:ScarTreatmentNotes ID="ucScarTreatmentNotes" runat="server">
    </WoundExpert:ScarTreatmentNotes>
  </div>
</div>