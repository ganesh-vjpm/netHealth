

using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class AugmentativeAlternativeCommunicationDocumentModel : BaseDocumentModel
    {
        public int? AugmentativeAlternativeCommunicationId { get; set; }

        #region No Tech
        public bool NoTechGesturesInitiatesEffectiveUse { get; set; }
        public bool NoTechGesturesEffectiveWithCues { get; set; }
        public bool NoTechGesturesFacilitatesVerbalProduction { get; set; }
        public bool NoTechGesturesPotentialForDevelopment { get; set; }
        public bool NoTechGesturesOther { get; set; }
        public string NoTechGesturesOtherText { get; set; }
        public bool NoTechSignLanguageInitiatesEffectiveUse { get; set; }
        public bool NoTechSignLanguageEffectiveWithCues { get; set; }
        public bool NoTechSignLanguageFacilitatesVerbalProduction { get; set; }
        public bool NoTechSignLanguagePotentialForDevelopment { get; set; }
        public bool NoTechSignLanguageOther { get; set; }
        public string NoTechSignLanguageOtherText { get; set; }
        public bool NoTechEyeGazeInitiatesEffectiveUse { get; set; }
        public bool NoTechEyeGazeEffectiveWithCues { get; set; }
        public bool NoTechEyeGazeFacilitatesVerbalProduction { get; set; }
        public bool NoTechEyeGazePotentialForDevelopment { get; set; }
        public bool NoTechEyeGazeOther { get; set; }
        public string NoTechEyeGazeOtherText { get; set; }
        public bool NoTechOtherInitiatesEffectiveUse { get; set; }
        public bool NoTechOtherEffectiveWithCues { get; set; }
        public bool NoTechOtherFacilitatesVerbalProduction { get; set; }
        public bool NoTechOtherPotentialForDevelopment { get; set; }
        public bool NoTechOtherOther { get; set; }
        public string NoTechOtherOtherText { get; set; }
        public string NoTechOtherText { get; set; }
        #endregion

        #region Low Tech
        public bool LowTechDrawingInitiatesEffectiveUse { get; set; }
        public bool LowTechDrawingEffectiveWithCues { get; set; }
        public bool LowTechDrawingFacilitatesVerbalProduction { get; set; }
        public bool LowTechDrawingPotentialForDevelopment { get; set; }
        public bool LowTechDrawingOther { get; set; }
        public string LowTechDrawingOtherText { get; set; }
        public bool LowTechWritingInitiatesEffectiveUse { get; set; }
        public bool LowTechWritingEffectiveWithCues { get; set; }
        public bool LowTechWritingFacilitatesVerbalProduction { get; set; }
        public bool LowTechWritingPotentialForDevelopment { get; set; }
        public bool LowTechWritingOther { get; set; }
        public string LowTechWritingOtherText { get; set; }
        public bool LowTechAlphabetBoardInitiatesEffectiveUse { get; set; }
        public bool LowTechAlphabetBoardEffectiveWithCues { get; set; }
        public bool LowTechAlphabetBoardFacilitatesVerbalProduction { get; set; }
        public bool LowTechAlphabetBoardPotentialForDevelopment { get; set; }
        public bool LowTechAlphabetBoardOther { get; set; }
        public string LowTechAlphabetBoardOtherText { get; set; }
        public bool LowTechEyeGazeBoardInitiatesEffectiveUse { get; set; }
        public bool LowTechEyeGazeBoardEffectiveWithCues { get; set; }
        public bool LowTechEyeGazeBoardFacilitatesVerbalProduction { get; set; }
        public bool LowTechEyeGazeBoardPotentialForDevelopment { get; set; }
        public bool LowTechEyeGazeBoardOther { get; set; }
        public string LowTechEyeGazeBoardOtherText { get; set; }
        public bool LowTechPictureWordSystemInitiatesEffectiveUse { get; set; }
        public bool LowTechPictureWordSystemEffectiveWithCues { get; set; }
        public bool LowTechPictureWordSystemFacilitatesVerbalProduction { get; set; }
        public bool LowTechPictureWordSystemPotentialForDevelopment { get; set; }
        public bool LowTechPictureWordSystemOther { get; set; }
        public string LowTechPictureWordSystemOtherText { get; set; }
        public bool LowTechVisualSchedulesInitiatesEffectiveUse { get; set; }
        public bool LowTechVisualSchedulesEffectiveWithCues { get; set; }
        public bool LowTechVisualSchedulesFacilitatesVerbalProduction { get; set; }
        public bool LowTechVisualSchedulesPotentialForDevelopment { get; set; }
        public bool LowTechVisualSchedulesOther { get; set; }
        public string LowTechVisualSchedulesOtherText { get; set; }
        public bool LowTechOtherInitiatesEffectiveUse { get; set; }
        public bool LowTechOtherEffectiveWithCues { get; set; }
        public bool LowTechOtherFacilitatesVerbalProduction { get; set; }
        public bool LowTechOtherPotentialForDevelopment { get; set; }
        public bool LowTechOtherOther { get; set; }
        public string LowTechOtherOtherText { get; set; }
        public string LowTechOtherText { get; set; }
        #endregion

        #region High Tech
        public bool HighTechVoiceAmplificationInitiatesEffectiveUse { get; set; }
        public bool HighTechVoiceAmplificationEffectiveWithCues { get; set; }
        public bool HighTechVoiceAmplificationFacilitatesVerbalProduction { get; set; }
        public bool HighTechVoiceAmplificationPotentialForDevelopment { get; set; }
        public bool HighTechVoiceAmplificationOther { get; set; }
        public string HighTechVoiceAmplificationOtherText { get; set; }
        public bool HighTechSimpleVoiceOutputInitiatesEffectiveUse { get; set; }
        public bool HighTechSimpleVoiceOutputEffectiveWithCues { get; set; }
        public bool HighTechSimpleVoiceOutputFacilitatesVerbalProduction { get; set; }
        public bool HighTechSimpleVoiceOutputPotentialForDevelopment { get; set; }
        public bool HighTechSimpleVoiceOutputOther { get; set; }
        public string HighTechSimpleVoiceOutputOtherText { get; set; }
        public bool HighTechSpeechSequencerInitiatesEffectiveUse { get; set; }
        public bool HighTechSpeechSequencerEffectiveWithCues { get; set; }
        public bool HighTechSpeechSequencerFacilitatesVerbalProduction { get; set; }
        public bool HighTechSpeechSequencerPotentialForDevelopment { get; set; }
        public bool HighTechSpeechSequencerOther { get; set; }
        public string HighTechSpeechSequencerOtherText { get; set; }
        public bool HighTechVoiceToTextInitiatesEffectiveUse { get; set; }
        public bool HighTechVoiceToTextEffectiveWithCues { get; set; }
        public bool HighTechVoiceToTextFacilitatesVerbalProduction { get; set; }
        public bool HighTechVoiceToTextPotentialForDevelopment { get; set; }
        public bool HighTechVoiceToTextOther { get; set; }
        public string HighTechVoiceToTextOtherText { get; set; }
        public bool HighTechOtherInitiatesEffectiveUse { get; set; }
        public bool HighTechOtherEffectiveWithCues { get; set; }
        public bool HighTechOtherFacilitatesVerbalProduction { get; set; }
        public bool HighTechOtherPotentialForDevelopment { get; set; }
        public bool HighTechOtherOther { get; set; }
        public string HighTechOtherOtherText { get; set; }
        public string HighTechOtherText { get; set; }
        #endregion

        [Display(Name = "Augmentative and Alternative Comments")]
        public string AugmentativeComments { get; set; }

        #region Visibility Properties

        // Main section visibility
        public bool ShouldShowAugmentativeAndAlternative => ShouldShowNoTech || ShouldShowLowTech || ShouldShowHighTech || !string.IsNullOrWhiteSpace(AugmentativeComments);

        // Section visibility
        public bool ShouldShowNoTech => HasNoTechGesturesData || HasNoTechSignLanguageData || HasNoTechEyeGazeData || HasNoTechOtherData;
        public bool ShouldShowLowTech => HasLowTechDrawingData || HasLowTechWritingData || HasLowTechAlphabetBoardData || 
                                         HasLowTechEyeGazeBoardData || HasLowTechPictureWordSystemData || HasLowTechVisualSchedulesData || HasLowTechOtherData;
        public bool ShouldShowHighTech => HasHighTechVoiceAmplificationData || HasHighTechSimpleVoiceOutputData || HasHighTechSpeechSequencerData || 
                                          HasHighTechVoiceToTextData || HasHighTechOtherData;

        // Private helper methods for data detection
        private bool HasNoTechGesturesData => NoTechGesturesInitiatesEffectiveUse || NoTechGesturesEffectiveWithCues || 
                                             NoTechGesturesFacilitatesVerbalProduction || NoTechGesturesPotentialForDevelopment || 
                                             NoTechGesturesOther || !string.IsNullOrWhiteSpace(NoTechGesturesOtherText);

        private bool HasNoTechSignLanguageData => NoTechSignLanguageInitiatesEffectiveUse || NoTechSignLanguageEffectiveWithCues || 
                                                 NoTechSignLanguageFacilitatesVerbalProduction || NoTechSignLanguagePotentialForDevelopment || 
                                                 NoTechSignLanguageOther || !string.IsNullOrWhiteSpace(NoTechSignLanguageOtherText);

        private bool HasNoTechEyeGazeData => NoTechEyeGazeInitiatesEffectiveUse || NoTechEyeGazeEffectiveWithCues || 
                                            NoTechEyeGazeFacilitatesVerbalProduction || NoTechEyeGazePotentialForDevelopment || 
                                            NoTechEyeGazeOther || !string.IsNullOrWhiteSpace(NoTechEyeGazeOtherText);

        private bool HasNoTechOtherData => (NoTechOtherInitiatesEffectiveUse || NoTechOtherEffectiveWithCues || 
                                           NoTechOtherFacilitatesVerbalProduction || NoTechOtherPotentialForDevelopment || 
                                           NoTechOtherOther || !string.IsNullOrWhiteSpace(NoTechOtherOtherText)) && 
                                           !string.IsNullOrWhiteSpace(NoTechOtherText);

        private bool HasLowTechDrawingData => LowTechDrawingInitiatesEffectiveUse || LowTechDrawingEffectiveWithCues || 
                                             LowTechDrawingFacilitatesVerbalProduction || LowTechDrawingPotentialForDevelopment || 
                                             LowTechDrawingOther || !string.IsNullOrWhiteSpace(LowTechDrawingOtherText);

        private bool HasLowTechWritingData => LowTechWritingInitiatesEffectiveUse || LowTechWritingEffectiveWithCues || 
                                             LowTechWritingFacilitatesVerbalProduction || LowTechWritingPotentialForDevelopment || 
                                             LowTechWritingOther || !string.IsNullOrWhiteSpace(LowTechWritingOtherText);

        private bool HasLowTechAlphabetBoardData => LowTechAlphabetBoardInitiatesEffectiveUse || LowTechAlphabetBoardEffectiveWithCues || 
                                                   LowTechAlphabetBoardFacilitatesVerbalProduction || LowTechAlphabetBoardPotentialForDevelopment || 
                                                   LowTechAlphabetBoardOther || !string.IsNullOrWhiteSpace(LowTechAlphabetBoardOtherText);

        private bool HasLowTechEyeGazeBoardData => LowTechEyeGazeBoardInitiatesEffectiveUse || LowTechEyeGazeBoardEffectiveWithCues || 
                                                  LowTechEyeGazeBoardFacilitatesVerbalProduction || LowTechEyeGazeBoardPotentialForDevelopment || 
                                                  LowTechEyeGazeBoardOther || !string.IsNullOrWhiteSpace(LowTechEyeGazeBoardOtherText);

        private bool HasLowTechPictureWordSystemData => LowTechPictureWordSystemInitiatesEffectiveUse || LowTechPictureWordSystemEffectiveWithCues || 
                                                       LowTechPictureWordSystemFacilitatesVerbalProduction || LowTechPictureWordSystemPotentialForDevelopment || 
                                                       LowTechPictureWordSystemOther || !string.IsNullOrWhiteSpace(LowTechPictureWordSystemOtherText);

        private bool HasLowTechVisualSchedulesData => LowTechVisualSchedulesInitiatesEffectiveUse || LowTechVisualSchedulesEffectiveWithCues || 
                                                     LowTechVisualSchedulesFacilitatesVerbalProduction || LowTechVisualSchedulesPotentialForDevelopment || 
                                                     LowTechVisualSchedulesOther || !string.IsNullOrWhiteSpace(LowTechVisualSchedulesOtherText);

        private bool HasLowTechOtherData => (LowTechOtherInitiatesEffectiveUse || LowTechOtherEffectiveWithCues || 
                                            LowTechOtherFacilitatesVerbalProduction || LowTechOtherPotentialForDevelopment || 
                                            LowTechOtherOther || !string.IsNullOrWhiteSpace(LowTechOtherOtherText)) && 
                                            !string.IsNullOrWhiteSpace(LowTechOtherText);

        private bool HasHighTechVoiceAmplificationData => HighTechVoiceAmplificationInitiatesEffectiveUse || HighTechVoiceAmplificationEffectiveWithCues || 
                                                         HighTechVoiceAmplificationFacilitatesVerbalProduction || HighTechVoiceAmplificationPotentialForDevelopment || 
                                                         HighTechVoiceAmplificationOther || !string.IsNullOrWhiteSpace(HighTechVoiceAmplificationOtherText);

        private bool HasHighTechSimpleVoiceOutputData => HighTechSimpleVoiceOutputInitiatesEffectiveUse || HighTechSimpleVoiceOutputEffectiveWithCues || 
                                                        HighTechSimpleVoiceOutputFacilitatesVerbalProduction || HighTechSimpleVoiceOutputPotentialForDevelopment || 
                                                        HighTechSimpleVoiceOutputOther || !string.IsNullOrWhiteSpace(HighTechSimpleVoiceOutputOtherText);

        private bool HasHighTechSpeechSequencerData => HighTechSpeechSequencerInitiatesEffectiveUse || HighTechSpeechSequencerEffectiveWithCues || 
                                                      HighTechSpeechSequencerFacilitatesVerbalProduction || HighTechSpeechSequencerPotentialForDevelopment || 
                                                      HighTechSpeechSequencerOther || !string.IsNullOrWhiteSpace(HighTechSpeechSequencerOtherText);

        private bool HasHighTechVoiceToTextData => HighTechVoiceToTextInitiatesEffectiveUse || HighTechVoiceToTextEffectiveWithCues || 
                                                  HighTechVoiceToTextFacilitatesVerbalProduction || HighTechVoiceToTextPotentialForDevelopment || 
                                                  HighTechVoiceToTextOther || !string.IsNullOrWhiteSpace(HighTechVoiceToTextOtherText);

        private bool HasHighTechOtherData => (HighTechOtherInitiatesEffectiveUse || HighTechOtherEffectiveWithCues || 
                                             HighTechOtherFacilitatesVerbalProduction || HighTechOtherPotentialForDevelopment || 
                                             HighTechOtherOther || !string.IsNullOrWhiteSpace(HighTechOtherOtherText)) && 
                                             !string.IsNullOrWhiteSpace(HighTechOtherText);

        #endregion
    }
}
