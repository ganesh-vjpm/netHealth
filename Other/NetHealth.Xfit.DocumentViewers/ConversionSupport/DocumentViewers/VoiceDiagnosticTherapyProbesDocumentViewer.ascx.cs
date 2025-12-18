using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_VoiceDiagnosticTherapyProbesDocumentViewer : DocumentViewer<VoiceDiagnosticTherapyProbesDocument>
{
    public override void RenderViewer()
    {
        BindLabels();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }
    }

    private void BindLabels()
    {
        this.lblVegetativeVocalization.Text = Document.VegetativeVocalizationText;
        this.lblLoudnessAdjustment.Text = Document.LoudnessAdjustmentText;
        this.lblPitchAdjustment.Text = Document.PitchAdjustmentText;
        this.lblManualLaryngealManipulation.Text = Document.ManualLaryngealManipulationText;
        this.lblManualOrofacialManipulation.Text = Document.ManualOrofacialManipulationText;
        this.lblCuedSelfEvaluation.Text = Document.CuedSelfEvaluationText;
        this.lblEasyOnset.Text = Document.EasyOnsetText;
        this.lblShiftingToneFocus.Text = Document.ShiftingToneFocusText;
        this.lblHardGlottalOnset.Text = Document.HardGlottalOnsetText;
        this.lblPosturalAdjustment.Text = Document.PosturalAdjustmentText;
        this.lblBreathingPatternModification.Text = Document.BreathingPatternModificationText;
        this.lblPushPull.Text = Document.PushPullText;
        this.lblYawnSigh.Text = Document.YawnSighText;
        this.lblCuedRelaxation.Text = Document.CuedRelaxationText;
        this.lblChewingTechnique.Text = Document.ChewingTechniqueText;
        this.lblDiagnosticTherapyProbeComments.Text = Document.DiagnosticTherapyProbeComments;
    }

    private void HideAnswers()
    {
        if (!Document.VegetativeVocalizationText.HasValue())
            this.divVegetativeVocalization.Visible = false;

        if (!Document.LoudnessAdjustmentText.HasValue())
            this.divLoudnessAdjustment.Visible = false;

        if (!Document.PitchAdjustmentText.HasValue())
            this.divPitchAdjustment.Visible = false;

        if (!Document.ManualLaryngealManipulationText.HasValue())
            this.divManualLaryngealManipulation.Visible = false;

        if (!Document.ManualOrofacialManipulationText.HasValue())
            this.divManualOrofacialManipulation.Visible = false;

        if (!Document.CuedSelfEvaluationText.HasValue())
            this.divCuedSelfEvaluation.Visible = false;

        if (!Document.EasyOnsetText.HasValue())
            this.divEasyOnset.Visible = false;

        if (!Document.ShiftingToneFocusText.HasValue())
            this.divShiftingToneFocus.Visible = false;

        if (!Document.HardGlottalOnsetText.HasValue())
            this.divHardGlottalOnset.Visible = false;

        if (!Document.PosturalAdjustmentText.HasValue())
            this.divPosturalAdjustment.Visible = false;

        if (!Document.BreathingPatternModificationText.HasValue())
            this.divBreathingPatternModification.Visible = false;

        if (!Document.PushPullText.HasValue())
            this.divPushPull.Visible = false;

        if (!Document.YawnSighText.HasValue())
            this.divYawnSigh.Visible = false;

        if (!Document.CuedRelaxationText.HasValue())
            this.divCuedRelaxation.Visible = false;

        if (!Document.ChewingTechniqueText.HasValue())
            this.divChewingTechnique.Visible = false;

        if (!Document.DiagnosticTherapyProbeComments.HasValue())
            this.divDiagnosticTherapyProbeComments.Visible = false;

    }
}