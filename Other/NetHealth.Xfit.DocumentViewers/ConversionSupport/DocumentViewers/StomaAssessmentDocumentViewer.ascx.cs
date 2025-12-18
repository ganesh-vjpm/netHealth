using System.Collections.Generic;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Text;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;

public partial class DocumentViewers_StomaAssessmentDocumentViewer : DocumentViewer<StomaAssessmentDocument>, IPhotoViewer, INotesViewer, ICustomQuestionsViewer
{
  #region Overrides

  /// <summary>
  /// Always use photos on Stomas
  /// </summary>
  public override bool UsePhotos
  {
    get { return true; }
  }

  public override void RenderViewer()
  {
    SetupDetailsView();
  }

  #endregion

  /// <summary>
  /// Map the labels on the viewer to the fields loaded with the document.
  /// </summary>
  private void SetupDetailsView()
  {
    divDisplayStomaDetails.Visible = CurrentFacility.Settings.HasSetting("OstomyDetailsNotesInAssessment");

        if (Document.DocumentID.HasValue)
    {
      StomaAssessmentDocument stomaAssessmentDoc = this.Document;

      //StomaDocument stomaData = DocumentLibrary.Load<StomaDocument>((DocumentID)stomaAssessmentDoc.Properties.ParentDocumentID);

      // Stoma Status Data
      lblStomaNumber.Text = stomaAssessmentDoc.StomaNumber;
      lblStomaLocation.Text = stomaAssessmentDoc.StomaLocationDescription;
      lblStomaType.Text = stomaAssessmentDoc.StomaType;
      lblStomaConstruction.Text = stomaAssessmentDoc.StomaConstruction;
      lblSurgeryDate.Text = stomaAssessmentDoc.StomaSurgeryDate == null ? string.Empty : stomaAssessmentDoc.StomaSurgeryDate.Value.ToShortDateString();
      lblStomaStatus.Text = stomaAssessmentDoc.StomaStatus;

      if (stomaAssessmentDoc.StomaNotes.HasValue())
        lblStomaDetails.Text = stomaAssessmentDoc.StomaNotes;
      else
        divDisplayStomaDetails.Visible = false;

      // Stoma Assessment Details
      lblStomaShape.Text = stomaAssessmentDoc.Shape;
      if (stomaAssessmentDoc.Size.HasValue)
      {
        lblStomaSize.Text = string.Format("{0} {1}",
          Formatting.NullableFloatToString(stomaAssessmentDoc.Size), Document.UseCentimetersForStomas ? "cm" : "mm");
      }

      StringBuilder sb = new StringBuilder();

      // Appearance
      if (stomaAssessmentDoc.AppearanceItems.Count > 0)
      {
        sb.Append("<br><b>Stoma Appearance:</b> ");
        foreach (StomaAssessmentAppearanceItem appearance in stomaAssessmentDoc.AppearanceItems)
        {
          if (appearance.Value.HasValue())
          {
            sb.Append(appearance.Value);
            if (appearance.Height.HasValue)
            {
              sb.AppendFormat(" ({0} {1})", Formatting.NullableFloatToString(appearance.Height), Document.UseCentimetersForStomas ? "cm" : "mm");
            }
            sb.Append(",");
          }
        }
        sb.Remove(sb.Length - 1, 1);
        sb.Append("<br>");
        if (stomaAssessmentDoc.AppearanceNotes.HasValue())
          sb.AppendFormat("<b>Notes:</b> {0}<br>", stomaAssessmentDoc.AppearanceNotes);
      }
      else
        if (stomaAssessmentDoc.AppearanceNotes.HasValue())
          sb.AppendFormat("<br><b>Stoma Apperance Notes:</b> {0}<br>", stomaAssessmentDoc.AppearanceNotes);

      // Peristomal Skin Condition
      if (stomaAssessmentDoc.PeristomalSkinConditionItems.Count > 0)
      {
        sb.Append("<br><b>Peristomal Skin Condition:</b>");
        foreach (StomaListItem condition in stomaAssessmentDoc.PeristomalSkinConditionItems)
          sb.AppendFormat(" {0},", condition.Description);
        sb.Remove(sb.Length - 1, 1);
        sb.Append("<br>");
        if (stomaAssessmentDoc.PeristomalSkinConditionNotes.HasValue())
          sb.AppendFormat("<b>Notes:</b> {0}<br>", stomaAssessmentDoc.PeristomalSkinConditionNotes);
      }
      else if (stomaAssessmentDoc.PeristomalSkinConditionNotes.HasValue())
        sb.AppendFormat("<br><b>Peristomal Skin Condition Notes:</b> {0}<br>", stomaAssessmentDoc.PeristomalSkinConditionNotes);

      // Abdominal Contours
      if (stomaAssessmentDoc.AbdominalContours.HasValue())
      {
        sb.AppendFormat("<br><b>Abdominal Countours:</b> {0}<br>", stomaAssessmentDoc.AbdominalContours);
        if (stomaAssessmentDoc.AbdominalContoursNotes.HasValue())
          sb.AppendFormat("<b>Notes:</b> {0}<br>", stomaAssessmentDoc.AbdominalContoursNotes);
      }
      else if (stomaAssessmentDoc.PeristomalSkinConditionNotes.HasValue())
        sb.AppendFormat("<br><b>Abdominal Contours Notes:</b> {0}<br>", stomaAssessmentDoc.AbdominalContoursNotes);

      // Stoma Functioning
      if (stomaAssessmentDoc.StomaFunctioning.HasValue)
      {
        sb.AppendFormat("<br><b>Stoma Functioning:</b> {0}<br>", Formatting.ReturnYesNoValue(stomaAssessmentDoc.StomaFunctioning));
        if (stomaAssessmentDoc.StomaFunctioningNotes.HasValue())
          sb.AppendFormat("<b>Notes:</b> {0}<br>", stomaAssessmentDoc.StomaFunctioningNotes);
      }
      else if (stomaAssessmentDoc.StomaFunctioningNotes.HasValue())
        sb.AppendFormat("<br><b>Stoma Functioning Notes:</b> {0}<br>", stomaAssessmentDoc.StomaFunctioningNotes);

      // Flatus Presence
      if (stomaAssessmentDoc.FlatusPresent.HasValue)
      {
        sb.AppendFormat("<br><b>Flatus Present:</b> {0}<br>", Formatting.ReturnYesNoValue(stomaAssessmentDoc.FlatusPresent));
        if (stomaAssessmentDoc.FlatusPresentNotes.HasValue())
          sb.AppendFormat("<b>Notes:</b> {0}<br>", stomaAssessmentDoc.FlatusPresentNotes);
      }
      else if (stomaAssessmentDoc.FlatusPresentNotes.HasValue())
        sb.AppendFormat("<br><b>Flatus Presence Notes:</b> {0}<br>", stomaAssessmentDoc.FlatusPresentNotes);

      // Stool Presence
      if (stomaAssessmentDoc.StoolPresent.HasValue)
      {
        sb.AppendFormat("<br><b>Stool Present:</b> {0}<br>", Formatting.ReturnYesNoValue(stomaAssessmentDoc.StoolPresent));
        if (stomaAssessmentDoc.StoolPresentItems.Count > 0)
        {
          foreach (StomaListItem stoolPresentItem in stomaAssessmentDoc.StoolPresentItems)
            sb.AppendFormat(" {0},", stoolPresentItem.Description);
          sb.Remove(sb.Length - 1, 1);
          sb.Append("<br>");
        }
        if (stomaAssessmentDoc.StoolPresentNotes.HasValue())
          sb.AppendFormat("<b>Notes:</b> {0}<br>", stomaAssessmentDoc.StoolPresentNotes);
      }
      else if (stomaAssessmentDoc.StoolPresentItems.Count > 0)
      {
        sb.Append("<br><b>Stool Presence Description:</b>");
        foreach (StomaListItem stoolPresentItem in stomaAssessmentDoc.StoolPresentItems)
          sb.AppendFormat(" {0},", stoolPresentItem.Description);
        sb.Remove(sb.Length - 1, 1);
        sb.Append("<br>");
        if (stomaAssessmentDoc.StoolPresentNotes.HasValue())
          sb.AppendFormat("<b>Notes:</b> {0}<br>", stomaAssessmentDoc.StoolPresentNotes);
      }
      else if (stomaAssessmentDoc.StoolPresentNotes.HasValue())
        sb.AppendFormat("<br><b>Stool Presence Notes:</b> {0}<br>", stomaAssessmentDoc.StoolPresentNotes);

      // Urine Presence
      if (stomaAssessmentDoc.UrinePresent.HasValue)
      {
        sb.AppendFormat("<br><b>Urine Present:</b> {0}<br>", Formatting.ReturnYesNoValue(stomaAssessmentDoc.UrinePresent));
        if (stomaAssessmentDoc.UrinePresentItems.Count > 0)
        {
          foreach (StomaListItem urinePresentItem in stomaAssessmentDoc.UrinePresentItems)
            sb.AppendFormat(" {0},", urinePresentItem.Description);
          sb.Remove(sb.Length - 1, 1);
          sb.Append("<br>");
        }
        if (stomaAssessmentDoc.UrinePresentNotes.HasValue())
          sb.AppendFormat("<b>Notes:</b> {0}<br>", stomaAssessmentDoc.UrinePresentNotes);
      }
      else if (stomaAssessmentDoc.UrinePresentItems.Count > 0)
      {
        sb.Append("<br><b>Urine Presence Description:</b>");
        foreach (StomaListItem urinePresentItem in stomaAssessmentDoc.UrinePresentItems)
          sb.AppendFormat(" {0},", urinePresentItem.Description);
        sb.Remove(sb.Length - 1, 1);
        sb.Append("<br>");
        if (stomaAssessmentDoc.UrinePresentNotes.HasValue())
          sb.AppendFormat("<b>Notes:</b> {0}<br>", stomaAssessmentDoc.UrinePresentNotes);
      }
      else if (stomaAssessmentDoc.UrinePresentNotes.HasValue())
        sb.AppendFormat("<br><b>Urine Presence Notes:</b> {0}<br>", stomaAssessmentDoc.UrinePresentNotes);

      lblAssessmentDetails.Text = sb.ToString();

      if (Document.Properties.ParentDocumentID.HasValue)
      {
        var treatmentNotesDocument = DocumentLibrary.Find<StomaTreatmentNotesDocument>(Document.PatientID.Value, Document.VisitID.Value, Document.Properties.ParentDocumentID.Value);
        if (treatmentNotesDocument != null)
          ucTreatmentNotes.TreatmentNoteDocumentInstance = treatmentNotesDocument;
        else
        {
          ucTreatmentNotes.Visible = false;
          divTreatmentNotes.Visible = false;
        }
      }
    }

  }

    #region IPhotoViewer Members

    public void RenderPhotos(IPhotoDocument document)
    {
        StomaAssessmentPhotoViewer.RenderPhotos(document);
    }

  #endregion


  #region INotesViewer Members

  public void SetNotes(string notes)
  {
      cgNotes.Visible = Methods.DisplayAnswer(notes);
      lblAssessmentNotes.Text = Formatting.ReplaceLineBreaksForHTML(notes);
  }

  #endregion

  #region ICustomQuestionsViewer Members

  public void Render(List<NetHealth.WoundExpert.DocumentUtilities.CustomQuestions.CustomQuestion> documentCustomQuestions)
  {
      customQuestionsViewer.Render(documentCustomQuestions);
  }

  #endregion
}
