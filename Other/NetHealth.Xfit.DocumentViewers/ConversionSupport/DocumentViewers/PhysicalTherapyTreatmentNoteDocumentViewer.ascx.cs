using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_PhysicalTherapyTreatmentNoteDocumentViewer : DocumentViewer<PhysicalTherapyTreatmentNoteDocument>
{
  #region Overrides

  public override void RenderViewer()
  {
    cgItems.Title = this.DocumentFacilityOptions.DocumentName + " Items";

    PhysicalTherapyTreatmentNoteDocument ptTreatmentNote = Document;

    lblTreatmentModality.Text = ptTreatmentNote.TreatmentModalityName;
    if (ptTreatmentNote.StartTime.HasValue)
      lblStartTime.Text = ((DateTime)ptTreatmentNote.StartTime).ToShortTimeString();
    if (ptTreatmentNote.StopTime.HasValue)
      lblStopTime.Text = ((DateTime)ptTreatmentNote.StopTime).ToShortTimeString();
    lblExercise.Text = ptTreatmentNote.Exercise;
    lblLocation.Text = ptTreatmentNote.Location;
    lblSet.Text = ptTreatmentNote.Set;
    lblReps.Text = ptTreatmentNote.Reps;
    lblWeight.Text = ptTreatmentNote.Weight;

    if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
      HideAnswers();
    else
    {
      if (!(bool)ptTreatmentNote.ShowExerciseDetails)
      {
        trExercise.Visible = false;
        trLocation.Visible = false;
        trSet.Visible = false;
        trReps.Visible = false;
        trWeight.Visible = false;
      }
    }
  }

  #endregion

  #region Methods

  protected void HideAnswers()
  {
    this.tblMain.Visible = !Methods.ControlIsEmpty(tblMain);
    if (tblMain.Visible)
    {
      trTreatmentModality.Visible = Methods.DisplayAnswer(lblTreatmentModality.Text);
      trStartTime.Visible = Methods.DisplayAnswer(lblStartTime.Text);
      trStopTime.Visible = Methods.DisplayAnswer(lblStopTime.Text);
      if ((bool)Document.ShowExerciseDetails)
      {
        trExercise.Visible = Methods.DisplayAnswer(lblExercise.Text);
        trLocation.Visible = Methods.DisplayAnswer(lblLocation.Text);
        trSet.Visible = Methods.DisplayAnswer(lblSet.Text);
        trReps.Visible = Methods.DisplayAnswer(lblReps.Text);
        trWeight.Visible = Methods.DisplayAnswer(lblWeight.Text);
      }
      else
      {
        trExercise.Visible = false;
        trLocation.Visible = false;
        trSet.Visible = false;
        trReps.Visible = false;
        trWeight.Visible = false;
      }
    }
    else
      this.cgItems.Visible = false;
  }

  #endregion

}
