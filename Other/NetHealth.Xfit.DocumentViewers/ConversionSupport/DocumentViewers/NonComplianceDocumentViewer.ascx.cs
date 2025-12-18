using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;

public partial class DocumentViewers_NonComplianceDocumentViewer : DocumentViewer<NonComplianceDocument>
{
  public override void RenderViewer()
  {
    cgItems.Title = this.DocumentFacilityOptions.DocumentName + " Items";

    if (DocumentSettings.HasSetting("GeneralCompliance"))
      lblGeneralCompliance.Text = Formatting.ReturnYesNoValue(Document.GeneralCompliance);
    else
      trGeneralCompliance.Visible = false;

    if (DocumentSettings.HasSetting("Compression"))
      lblCompression.Text = Formatting.ReturnYesNoValue(Document.Compression);
    else
      trCompression.Visible = false;

    lblDiet.Text = Formatting.ReturnYesNoValue(Document.DietOrSupplements);
    lblDressingChanges.Text = Formatting.ReturnYesNoValue(Document.DressingChanges);
    lblExercise.Text = Formatting.ReturnYesNoValue(Document.Exercise);
    lblGlucoseControl.Text = Formatting.ReturnYesNoValue(Document.GlucoseControl);
    lblHBOVisits.Text = Formatting.ReturnYesNoValue(Document.HBOVisits);
    lblLimbElevation.Text = Formatting.ReturnYesNoValue(Document.LimbElevation);
    lblMedication.Text = Formatting.ReturnYesNoValue(Document.Medication);
    lblOffloadingProtection.Text = Formatting.ReturnYesNoValue(Document.OffLoadingOrProtection);
    lblSmokingCessation.Text = Formatting.ReturnYesNoValue(Document.SmokingCessation);
    lblWoundVisits.Text = Formatting.ReturnYesNoValue(Document.WoundVisits);
    lblTestCompletion.Text = Formatting.ReturnYesNoValue(Document.CompletionOfOrderedTestsOrStudies);
    lblOther.Text = Document.Other;

    if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
      tblLeft.Visible = !Methods.ControlIsEmpty(tblLeft);
      if (tblLeft.Visible)
      {
        trWound.Visible = Methods.DisplayAnswer(lblWoundVisits.Text);
        trHBO.Visible = Methods.DisplayAnswer(lblHBOVisits.Text);
        trGeneralCompliance.Visible = Methods.DisplayAnswer(lblGeneralCompliance.Text);
        trCompression.Visible = Methods.DisplayAnswer(lblCompression.Text);
        trDiet.Visible = Methods.DisplayAnswer(lblDiet.Text);
        trDressing.Visible = Methods.DisplayAnswer(lblDressingChanges.Text);
        trExcercise.Visible = Methods.DisplayAnswer(lblExercise.Text);
        trGlucoseControl.Visible = Methods.DisplayAnswer(lblGlucoseControl.Text);
      }

      tblRight.Visible = !Methods.ControlIsEmpty(tblRight);
      if (tblRight.Visible)
      {
        trLimb.Visible = Methods.DisplayAnswer(lblLimbElevation.Text);
        trMedication.Visible = Methods.DisplayAnswer(lblMedication.Text);
        trOffLoading.Visible = Methods.DisplayAnswer(lblOffloadingProtection.Text);
        trSmoking.Visible = Methods.DisplayAnswer(lblSmokingCessation.Text);
        trCompletion.Visible = Methods.DisplayAnswer(lblTestCompletion.Text);
        trOther.Visible = Methods.DisplayAnswer(lblOther.Text);
      }
    }
  }
}
