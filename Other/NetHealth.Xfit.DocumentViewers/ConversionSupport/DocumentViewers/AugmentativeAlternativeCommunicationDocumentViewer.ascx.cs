using System.Text;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_AugmentativeAlternativeCommunicationDocumentViewer : DocumentViewer<AugmentativeAlternativeCommunicationDocument>
{
    public override void RenderViewer()
    {
        BindLabels();
    }

    private void BindLabels()
    {
        #region No Tech

        this.BuildTechSection(divNoTechGestures, spnNoTechGestures, Document.NoTechGesturesInitiatesEffectiveUse,
            Document.NoTechGesturesEffectiveWithCues, Document.NoTechGesturesFacilitatesVerbalProduction,
            Document.NoTechGesturesPotentialForDevelopment, Document.NoTechGesturesOther, Document.NoTechGesturesOtherText);

        this.BuildTechSection(divNoTechSignLanguage, spnNoTechSignLanguage, Document.NoTechSignLanguageInitiatesEffectiveUse,
            Document.NoTechSignLanguageEffectiveWithCues, Document.NoTechSignLanguageFacilitatesVerbalProduction,
            Document.NoTechSignLanguagePotentialForDevelopment, Document.NoTechSignLanguageOther, Document.NoTechSignLanguageOtherText);

        this.BuildTechSection(divNoTechEyeGaze, spnNoTechEyeGaze, Document.NoTechEyeGazeInitiatesEffectiveUse,
            Document.NoTechEyeGazeEffectiveWithCues, Document.NoTechEyeGazeFacilitatesVerbalProduction,
            Document.NoTechEyeGazePotentialForDevelopment, Document.NoTechEyeGazeOther, Document.NoTechEyeGazeOtherText);

        this.BuildTechSection(divNoTechOther, spnNoTechOther, Document.NoTechOtherInitiatesEffectiveUse,
            Document.NoTechOtherEffectiveWithCues, Document.NoTechOtherFacilitatesVerbalProduction,
            Document.NoTechOtherPotentialForDevelopment, Document.NoTechOtherOther, Document.NoTechOtherOtherText,
            spnNoTechOtherLabel, Document.NoTechOtherText);

        divNoTech.Visible = divNoTechGestures.Visible ||
                            divNoTechSignLanguage.Visible ||
                            divNoTechEyeGaze.Visible ||
                            divNoTechOther.Visible;

        #endregion

        #region Low Tech

        this.BuildTechSection(divLowTechDrawing, spnLowTechDrawing, Document.LowTechDrawingInitiatesEffectiveUse,
            Document.LowTechDrawingEffectiveWithCues, Document.LowTechDrawingFacilitatesVerbalProduction,
            Document.LowTechDrawingPotentialForDevelopment, Document.LowTechDrawingOther, Document.LowTechDrawingOtherText);

        this.BuildTechSection(divLowTechWriting, spnLowTechWriting, Document.LowTechWritingInitiatesEffectiveUse,
            Document.LowTechWritingEffectiveWithCues, Document.LowTechWritingFacilitatesVerbalProduction,
            Document.LowTechWritingPotentialForDevelopment, Document.LowTechWritingOther, Document.LowTechWritingOtherText);

        this.BuildTechSection(divLowTechAlphabetBoard, spnLowTechAlphabetBoard, Document.LowTechAlphabetBoardInitiatesEffectiveUse,
            Document.LowTechAlphabetBoardEffectiveWithCues, Document.LowTechAlphabetBoardFacilitatesVerbalProduction,
            Document.LowTechAlphabetBoardPotentialForDevelopment, Document.LowTechAlphabetBoardOther, Document.LowTechAlphabetBoardOtherText);

        this.BuildTechSection(divLowTechEyeGazeBoard, spnLowTechEyeGazeBoard, Document.LowTechEyeGazeBoardInitiatesEffectiveUse,
            Document.LowTechEyeGazeBoardEffectiveWithCues, Document.LowTechEyeGazeBoardFacilitatesVerbalProduction,
            Document.LowTechEyeGazeBoardPotentialForDevelopment, Document.LowTechEyeGazeBoardOther, Document.LowTechEyeGazeBoardOtherText);

        this.BuildTechSection(divLowTechPictureWordSystem, spnLowTechPictureWordSystem, Document.LowTechPictureWordSystemInitiatesEffectiveUse,
            Document.LowTechPictureWordSystemEffectiveWithCues, Document.LowTechPictureWordSystemFacilitatesVerbalProduction,
            Document.LowTechPictureWordSystemPotentialForDevelopment, Document.LowTechPictureWordSystemOther, Document.LowTechPictureWordSystemOtherText);

        this.BuildTechSection(divLowTechVisualSchedules, spnLowTechVisualSchedules, Document.LowTechVisualSchedulesInitiatesEffectiveUse,
            Document.LowTechVisualSchedulesEffectiveWithCues, Document.LowTechVisualSchedulesFacilitatesVerbalProduction,
            Document.LowTechVisualSchedulesPotentialForDevelopment, Document.LowTechVisualSchedulesOther, Document.LowTechVisualSchedulesOtherText);

        this.BuildTechSection(divLowTechOther, spnLowTechOther, Document.LowTechOtherInitiatesEffectiveUse,
            Document.LowTechOtherEffectiveWithCues, Document.LowTechOtherFacilitatesVerbalProduction,
            Document.LowTechOtherPotentialForDevelopment, Document.LowTechOtherOther, Document.LowTechOtherOtherText,
            spnLowTechOtherLabel, Document.LowTechOtherText);

        divLowTech.Visible = divLowTechDrawing.Visible ||
                             divLowTechWriting.Visible ||
                             divLowTechAlphabetBoard.Visible ||
                             divLowTechEyeGazeBoard.Visible ||
                             divLowTechPictureWordSystem.Visible ||
                             divLowTechVisualSchedules.Visible ||
                             divLowTechOther.Visible;

        #endregion

        #region High Tech

        this.BuildTechSection(divHighTechVoiceAmplification, spnHighTechVoiceAmplification, Document.HighTechVoiceAmplificationInitiatesEffectiveUse,
            Document.HighTechVoiceAmplificationEffectiveWithCues, Document.HighTechVoiceAmplificationFacilitatesVerbalProduction,
            Document.HighTechVoiceAmplificationPotentialForDevelopment, Document.HighTechVoiceAmplificationOther, Document.HighTechVoiceAmplificationOtherText);

        this.BuildTechSection(divHighTechSimpleVoiceOutput, spnHighTechSimpleVoiceOutput, Document.HighTechSimpleVoiceOutputInitiatesEffectiveUse,
            Document.HighTechSimpleVoiceOutputEffectiveWithCues, Document.HighTechSimpleVoiceOutputFacilitatesVerbalProduction,
            Document.HighTechSimpleVoiceOutputPotentialForDevelopment, Document.HighTechSimpleVoiceOutputOther, Document.HighTechSimpleVoiceOutputOtherText);

        this.BuildTechSection(divHighTechSpeechSequencer, spnHighTechSpeechSequencer, Document.HighTechSpeechSequencerInitiatesEffectiveUse,
            Document.HighTechSpeechSequencerEffectiveWithCues, Document.HighTechSpeechSequencerFacilitatesVerbalProduction,
            Document.HighTechSpeechSequencerPotentialForDevelopment, Document.HighTechSpeechSequencerOther, Document.HighTechSpeechSequencerOtherText);

        this.BuildTechSection(divHighTechVoiceToText, spnHighTechVoiceToText, Document.HighTechVoiceToTextInitiatesEffectiveUse,
            Document.HighTechVoiceToTextEffectiveWithCues, Document.HighTechVoiceToTextFacilitatesVerbalProduction,
            Document.HighTechVoiceToTextPotentialForDevelopment, Document.HighTechVoiceToTextOther, Document.HighTechVoiceToTextOtherText);

        this.BuildTechSection(divHighTechOther, spnHighTechOther, Document.HighTechOtherInitiatesEffectiveUse,
            Document.HighTechOtherEffectiveWithCues, Document.HighTechOtherFacilitatesVerbalProduction,
            Document.HighTechOtherPotentialForDevelopment, Document.HighTechOtherOther, Document.HighTechOtherOtherText,
            spnHighTechOtherLabel, Document.HighTechOtherText);

        divHighTech.Visible = divHighTechVoiceAmplification.Visible ||
                              divHighTechSimpleVoiceOutput.Visible ||
                              divHighTechSpeechSequencer.Visible ||
                              divHighTechVoiceToText.Visible ||
                              divHighTechOther.Visible;

        #endregion


        if (Document.AugmentativeComments.HasValue())
        {
            spnAugmentativeComments.InnerText = Document.AugmentativeComments;
        }
        else
        {
            divAugmentativeComments.Visible = false;
        }


        divAugmentative.Visible = divNoTech.Visible ||
                                  divLowTech.Visible ||
                                  divHighTech.Visible ||
                                  divAugmentativeComments.Visible;
    }

    private void BuildTechSection(HtmlGenericControl div, HtmlGenericControl span, bool initiatesEffectiveUse,
        bool effectiveWithCues, bool facilitatesVerbalProduction, bool potentialForDevelopment, bool other,
        string otherText, HtmlGenericControl spanLabel = null, string label = null)
    {
        var sb = new StringBuilder();

        if (initiatesEffectiveUse)
        {
            sb.Append("Initiates effective use, ");
        }
        if (effectiveWithCues)
        {
            sb.Append("Effective with cues, ");
        }
        if (facilitatesVerbalProduction)
        {
            sb.Append("Facilitates verbal production, ");
        }
        if (potentialForDevelopment)
        {
            sb.Append("Potential for development to supplement verbal output, ");
        }
        if (other)
        {
            sb.Append(otherText.HasValue() ? otherText.Sanitize() : "Other");
        }

        if (sb.Length > 0)
        {
            if (spanLabel != null)
            {
                spanLabel.InnerText = label.HasValue() ? label.Sanitize() : "Other";
            }

            span.InnerText = sb.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            div.Visible = false;
        }
    }
}