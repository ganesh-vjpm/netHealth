
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class AdultLanguageEvaluationDocumentModel : BaseDocumentModel
    {
        public int? AdultLanguageEvaluationId { get; set; }

        #region Expressive Language

        #region Verbal Expression
        public bool VerbalRepetitionEcholalic { get; set; }
        public bool VerbalRepetitionUnableToRepeat { get; set; }
        public bool VerbalRepetitionAbleToRepeat { get; set; }
        public bool VerbalRepetitionOther { get; set; }
        public string VerbalRepetitionOtherText { get; set; }
        public bool VerbalWordRetrievalNoEvidenceOfStrategyUse { get; set; }
        public bool VerbalWordRetrievalEvidenceOfStrategyUse { get; set; }
        public string VerbalWordRetrievalEvidenceOfStrategyUseText { get; set; }
        public bool VerbalWordRetrievalImpairsFluencyEfficiency { get; set; }
        public bool VerbalWordRetrievalImpairsEffectiveness { get; set; }
        public bool VerbalWordRetrievalHighLevelDifficulties { get; set; }
        public bool VerbalWordRetrievalUnimpaired { get; set; }
        public bool VerbalWordRetrievalOther { get; set; }
        public string VerbalWordRetrievalOtherText { get; set; }
        public bool VerbalFormulationFluent { get; set; }
        public bool VerbalFormulationNonFluent { get; set; }
        public bool VerbalFormulationAgrammatic { get; set; }
        public bool VerbalFormulationIntact { get; set; }
        public bool VerbalFormulationOther { get; set; }
        public string VerbalFormulationOtherText { get; set; }
        public bool VerbalOrganizationLacksCohesion { get; set; }
        public bool VerbalOrganizationLanguageOfConfusion { get; set; }
        public bool VerbalOrganizationNoImpairment { get; set; }
        public bool VerbalOrganizationOther { get; set; }
        public string VerbalOrganizationOtherText { get; set; }
        public bool VerbalPragmaticsPoorEyeContact { get; set; }
        public bool VerbalPragmaticsPoorBodyLanguage { get; set; }
        public bool VerbalPragmaticsPoorTurnTaking { get; set; }
        public bool VerbalPragmaticsPoorTopicManagement { get; set; }
        public bool VerbalPragmaticsRestrictedCommunicativeIntents { get; set; }
        public bool VerbalPragmaticsAppropriate { get; set; }
        public bool VerbalPragmaticsOther { get; set; }
        public string VerbalPragmaticsOtherText { get; set; }
        public bool VerbalBreakdownAutomatics { get; set; }
        public bool VerbalBreakdownWordLevel { get; set; }
        public bool VerbalBreakdownPhraseLevel { get; set; }
        public bool VerbalBreakdownSentenceLevel { get; set; }
        public bool VerbalBreakdownYesNoReliability { get; set; }
        public bool VerbalBreakdownConversation { get; set; }
        public bool VerbalBreakdownHighLevelAbstraction { get; set; }
        public bool VerbalBreakdownNone { get; set; }
        public bool VerbalBreakdownOther { get; set; }
        public string VerbalBreakdownOtherText { get; set; }
        public bool VerbalParaphasicLiteralPhonemic { get; set; }
        public bool VerbalParaphasicVerbalSemantic { get; set; }
        public bool VerbalParaphasicNeologistic { get; set; }
        public bool VerbalParaphasicJargon { get; set; }
        public bool VerbalParaphasicNone { get; set; }
        public bool VerbalParaphasicOther { get; set; }
        public string VerbalParaphasicOtherText { get; set; }
        public bool VerbalAwarenessUnaware { get; set; }
        public bool VerbalAwarenessInconsistentlyAware { get; set; }
        public bool VerbalAwarenessAwareCannotCorrect { get; set; }
        public bool VerbalAwarenessAwareEffectivelyCorrects { get; set; }
        public bool VerbalAwarenessOther { get; set; }
        public string VerbalAwarenessOtherText { get; set; }
        public bool VerbalInterferenceInattention { get; set; }
        public bool VerbalInterferenceThoughtDisorganization { get; set; }
        public bool VerbalInterferenceDisinhibition { get; set; }
        public bool VerbalInterferenceReasoningImpairment { get; set; }
        public bool VerbalInterferenceNone { get; set; }
        public bool VerbalInterferenceOther { get; set; }
        public string VerbalInterferenceOtherText { get; set; }
        public bool VerbalCuesImitationModeling { get; set; }
        public bool VerbalCuesPhoneticCueing { get; set; }
        public bool VerbalCuesVerbalPrompting { get; set; }
        public bool VerbalCuesWrittenPrompting { get; set; }
        public bool VerbalCuesGesturalPrompting { get; set; }
        public bool VerbalCuesCognitiveSupports { get; set; }
        public bool VerbalCuesDoesNotRespondToCues { get; set; }
        public bool VerbalCuesOther { get; set; }
        public string VerbalCuesOtherText { get; set; }
        public bool VerbalEffectivenessUsuallyEffective { get; set; }
        public bool VerbalEffectivenessEffectiveReducedEfficiency { get; set; }
        public bool VerbalEffectivenessEffectiveSupports { get; set; }
        public bool VerbalEffectivenessGenerallyNotEffective { get; set; }
        public bool VerbalEffectivenessNoExpressiveCommunication { get; set; }
        public bool VerbalEffectivenessOther { get; set; }
        public string VerbalEffectivenessOtherText { get; set; }
        [Display(Name = "Verbal Expression Comments")]
        public string VerbalExpressionComments { get; set; }
        #endregion

        #region Written Expression
        public bool WrittenMechanicsImpairedSpelling { get; set; }
        public bool WrittenMechanicsImpairedCapitalization { get; set; }
        public bool WrittenMechanicsImpairedPunctuation { get; set; }
        public bool WrittenMechanicsViolatesGrammarRules { get; set; }
        public bool WrittenMechanicsIntact { get; set; }
        public bool WrittenMechanicsOther { get; set; }
        public string WrittenMechanicsOtherText { get; set; }
        public bool WrittenWordRetrievalNoEvidenceOfStrategyUse { get; set; }
        public bool WrittenWordRetrievalEvidenceOfStrategyUse { get; set; }
        public string WrittenWordRetrievalEvidenceOfStrategyUseText { get; set; }
        public bool WrittenWordRetrievalImpairsFluencyEfficiency { get; set; }
        public bool WrittenWordRetrievalImpairsEffectiveness { get; set; }
        public bool WrittenWordRetrievalHighLevelDifficulties { get; set; }
        public bool WrittenWordRetrievalUnimpaired { get; set; }
        public bool WrittenWordRetrievalOther { get; set; }
        public string WrittenWordRetrievalOtherText { get; set; }
        public bool WrittenFormulationFluent { get; set; }
        public bool WrittenFormulationNonFluent { get; set; }
        public bool WrittenFormulationAgrammatic { get; set; }
        public bool WrittenFormulationIntact { get; set; }
        public bool WrittenFormulationOther { get; set; }
        public string WrittenFormulationOtherText { get; set; }
        public bool WrittenOrganizationLacksCohesion { get; set; }
        public bool WrittenOrganizationLanguageOfConfusion { get; set; }
        public bool WrittenOrganizationNoImpairment { get; set; }
        public bool WrittenOrganizationOther { get; set; }
        public string WrittenOrganizationOtherText { get; set; }
        public bool WrittenLegibilityIllegible { get; set; }
        public bool WrittenLegibilityImpairedLegible { get; set; }
        public bool WrittenLegibilityPhysicallyLaborious { get; set; }
        public bool WrittenLegibilityUsesNonDominantHand { get; set; }
        public bool WrittenLegibilityImpairedEfficiency { get; set; }
        public bool WrittenLegibilityLegibleNeat { get; set; }
        public bool WrittenLegibilityOther { get; set; }
        public string WrittenLegibilityOtherText { get; set; }
        public bool WrittenBreakdownCopying { get; set; }
        public bool WrittenBreakdownAutomatics { get; set; }
        public bool WrittenBreakdownDictation { get; set; }
        public bool WrittenBreakdownLetter { get; set; }
        public bool WrittenBreakdownWordLevel { get; set; }
        public bool WrittenBreakdownPhraseLevel { get; set; }
        public bool WrittenBreakdownSentenceLevel { get; set; }
        public bool WrittenBreakdownExpository { get; set; }
        public bool WrittenBreakdownHighLevelAbstraction { get; set; }
        public bool WrittenBreakdownNone { get; set; }
        public bool WrittenBreakdownOther { get; set; }
        public string WrittenBreakdownOtherText { get; set; }
        public bool WrittenParaphasicLiteralPhonemic { get; set; }
        public bool WrittenParaphasicWrittenSemantic { get; set; }
        public bool WrittenParaphasicNeologistic { get; set; }
        public bool WrittenParaphasicJargon { get; set; }
        public bool WrittenParaphasicNone { get; set; }
        public bool WrittenParaphasicOther { get; set; }
        public string WrittenParaphasicOtherText { get; set; }
        public bool WrittenAwarenessUnaware { get; set; }
        public bool WrittenAwarenessInconsistentlyAware { get; set; }
        public bool WrittenAwarenessAwareCannotCorrect { get; set; }
        public bool WrittenAwarenessAwareEffectivelyCorrects { get; set; }
        public bool WrittenAwarenessOther { get; set; }
        public string WrittenAwarenessOtherText { get; set; }
        public bool WrittenInterferenceInattention { get; set; }
        public bool WrittenInterferenceThoughtDisorganization { get; set; }
        public bool WrittenInterferenceReasoningImpairment { get; set; }
        public bool WrittenInterferenceNone { get; set; }
        public bool WrittenInterferenceOther { get; set; }
        public string WrittenInterferenceOtherText { get; set; }
        public bool WrittenCuesHandOverHand { get; set; }
        public bool WrittenCuesTracing { get; set; }
        public bool WrittenCuesCopying { get; set; }
        public bool WrittenCuesPhoneticCueing { get; set; }
        public bool WrittenCuesVerbalPrompting { get; set; }
        public bool WrittenCuesWrittenPrompting { get; set; }
        public bool WrittenCuesGesturalPrompting { get; set; }
        public bool WrittenCuesCognitiveSupports { get; set; }
        public bool WrittenCuesDoesNotRespondToCues { get; set; }
        public bool WrittenCuesOther { get; set; }
        public string WrittenCuesOtherText { get; set; }
        public bool WrittenEffectivenessUsuallyEffective { get; set; }
        public bool WrittenEffectivenessEffectiveReducedEfficiency { get; set; }
        public bool WrittenEffectivenessEffectiveSupports { get; set; }
        public bool WrittenEffectivenessGenerallyNotEffective { get; set; }
        public bool WrittenEffectivenessNoExpressiveCommunication { get; set; }
        public bool WrittenEffectivenessOther { get; set; }
        public string WrittenEffectivenessOtherText { get; set; }
        [Display(Name = "Written Expression Comments")]
        public string WrittenExpressionComments { get; set; }
        #endregion

        #endregion

        #region Augmentative and Alternative Communication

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
        #endregion

        #region Receptive Language

        #region Auditory Processing
        public bool AuditorySpeedReduced { get; set; }
        public bool AuditorySpeedAdequate { get; set; }
        public bool AuditorySpeedOther { get; set; }
        public string AuditorySpeedOtherText { get; set; }
        public bool AuditoryCapacityRestricted { get; set; }
        public bool AuditoryCapacitySufficient { get; set; }
        public bool AuditoryCapacityOther { get; set; }
        public string AuditoryCapacityOtherText { get; set; }
        public bool AuditoryBreakdownWordLevel { get; set; }
        public bool AuditoryBreakdownLexicalKnowledge { get; set; }
        public bool AuditoryBreakdownPhraseLevel { get; set; }
        public bool AuditoryBreakdownYesNoReliability { get; set; }
        public bool AuditoryBreakdownSentenceLevel { get; set; }
        public bool AuditoryBreakdownParagraphLevel { get; set; }
        public bool AuditoryBreakdownMultiParagraphLevel { get; set; }
        public bool AuditoryBreakdownConversation { get; set; }
        public bool AuditoryBreakdownGroupSettings { get; set; }
        public bool AuditoryBreakdownLectureMaterial { get; set; }
        public bool AuditoryBreakdownHighLevelInferential { get; set; }
        public bool AuditoryBreakdownFunctional { get; set; }
        public bool AuditoryBreakdownOther { get; set; }
        public string AuditoryBreakdownOtherText { get; set; }
        public bool AuditoryAwarenessUnaware { get; set; }
        public bool AuditoryAwarenessInconsistentlyAware { get; set; }
        public bool AuditoryAwarenessAwareCannotRepair { get; set; }
        public bool AuditoryAwarenessAwareEffectivelyRepairs { get; set; }
        public bool AuditoryAwarenessOther { get; set; }
        public string AuditoryAwarenessOtherText { get; set; }
        public bool AuditoryInterferenceInattention { get; set; }
        public bool AuditoryInterferenceCognitiveFatigue { get; set; }
        public bool AuditoryInterferenceProcessingSpeedDelays { get; set; }
        public bool AuditoryInterferenceRestrictedWorkingMemory { get; set; }
        public bool AuditoryInterferenceNewLearningChallenges { get; set; }
        public bool AuditoryInterferenceReasoningDifficulties { get; set; }
        public bool AuditoryInterferenceLacksStrategyUse { get; set; }
        public bool AuditoryInterferenceNone { get; set; }
        public bool AuditoryInterferenceOther { get; set; }
        public string AuditoryInterferenceOtherText { get; set; }
        public bool AuditoryCuesEnvironmentalPrompting { get; set; }
        public bool AuditoryCuesRepetition { get; set; }
        public bool AuditoryCuesLinguisticRestructuring { get; set; }
        public bool AuditoryCuesVerbalPrompting { get; set; }
        public bool AuditoryCuesWrittenPrompting { get; set; }
        public bool AuditoryCuesGesturalPrompting { get; set; }
        public bool AuditoryCuesCognitiveSupports { get; set; }
        public bool AuditoryCuesDoesNotRespondToCues { get; set; }
        public bool AuditoryCuesOther { get; set; }
        public string AuditoryCuesOtherText { get; set; }
        [Display(Name = "Auditory Processing Comments")]
        public string AuditoryProcessingComments { get; set; }
        #endregion

        #region Reading Comprehension
        public bool ReadingRateReduced { get; set; }
        public bool ReadingRateAdequate { get; set; }
        public bool ReadingRateOther { get; set; }
        public string ReadingRateOtherText { get; set; }
        public bool ReadingCapacityRestricted { get; set; }
        public bool ReadingCapacitySufficient { get; set; }
        public bool ReadingCapacityOther { get; set; }
        public string ReadingCapacityOtherText { get; set; }
        public bool ReadingBreakdownLetter { get; set; }
        public bool ReadingBreakdownWordLevel { get; set; }
        public bool ReadingBreakdownLexicalKnowledge { get; set; }
        public bool ReadingBreakdownPhraseLevel { get; set; }
        public bool ReadingBreakdownYesNoReliability { get; set; }
        public bool ReadingBreakdownSentenceLevel { get; set; }
        public bool ReadingBreakdownParagraphLevel { get; set; }
        public bool ReadingBreakdownMultiParagraphLevel { get; set; }
        public bool ReadingBreakdownPageLength { get; set; }
        public bool ReadingBreakdownBookLength { get; set; }
        public bool ReadingBreakdownHighLevelInferential { get; set; }
        public bool ReadingBreakdownFunctional { get; set; }
        public bool ReadingBreakdownOther { get; set; }
        public string ReadingBreakdownOtherText { get; set; }
        public bool ReadingAwarenessUnaware { get; set; }
        public bool ReadingAwarenessInconsistentlyAware { get; set; }
        public bool ReadingAwarenessAwareCannotRepair { get; set; }
        public bool ReadingAwarenessAwareEffectivelyRepairs { get; set; }
        public bool ReadingAwarenessOther { get; set; }
        public string ReadingAwarenessOtherText { get; set; }
        public bool ReadingInterferenceInattention { get; set; }
        public bool ReadingInterferenceCognitiveFatigue { get; set; }
        public bool ReadingInterferenceProcessingSpeedDelays { get; set; }
        public bool ReadingInterferenceRestrictedWorkingMemory { get; set; }
        public bool ReadingInterferenceNewLearningChallenges { get; set; }
        public bool ReadingInterferenceReasoningDifficulties { get; set; }
        public bool ReadingInterferenceLacksStrategyUse { get; set; }
        public bool ReadingInterferenceNone { get; set; }
        public bool ReadingInterferenceOther { get; set; }
        public string ReadingInterferenceOtherText { get; set; }
        public bool ReadingCuesRepetition { get; set; }
        public bool ReadingCuesLinguisticRestructuring { get; set; }
        public bool ReadingCuesVerbalPrompting { get; set; }
        public bool ReadingCuesWrittenPrompting { get; set; }
        public bool ReadingCuesGesturalPrompting { get; set; }
        public bool ReadingCuesCognitiveSupports { get; set; }
        public bool ReadingCuesDoesNotRespondToCues { get; set; }
        public bool ReadingCuesOther { get; set; }
        public string ReadingCuesOtherText { get; set; }
        [Display(Name = "Reading Comprehension Comments")]
        public string ReadingComprehensionComments { get; set; }
        #endregion

        #endregion

        #region Section Visibility Properties

        /// <summary>
        /// Determines if the entire Expressive Language section should be displayed
        /// </summary>
        public bool ShouldShowExpressiveLanguage => ShouldShowVerbalExpression || ShouldShowWrittenExpression;

        /// <summary>
        /// Determines if the Verbal Expression section should be displayed
        /// </summary>
        public bool ShouldShowVerbalExpression => 
            HasVerbalRepetitionData || HasVerbalWordRetrievalData || HasVerbalFormulationData || 
            HasVerbalOrganizationData || HasVerbalPragmaticsData || HasVerbalAdditionalCharacteristics ||
            !string.IsNullOrWhiteSpace(VerbalExpressionComments);

        /// <summary>
        /// Determines if the Written Expression section should be displayed
        /// </summary>
        public bool ShouldShowWrittenExpression =>
            HasWrittenMechanicsData || HasWrittenWordRetrievalData || HasWrittenFormulationData ||
            HasWrittenOrganizationData || HasWrittenLegibilityData || HasWrittenAdditionalCharacteristics ||
            !string.IsNullOrWhiteSpace(WrittenExpressionComments);

        /// <summary>
        /// Determines if the Verbal Additional Characteristics section should be displayed
        /// </summary>
        public bool ShouldShowVerbalAdditionalCharacteristics =>
            HasVerbalBreakdownData || HasVerbalParaphasicData || HasVerbalAwarenessData ||
            HasVerbalInterferenceData || HasVerbalCuesData || HasVerbalEffectivenessData;

        /// <summary>
        /// Determines if the Written Additional Characteristics section should be displayed
        /// </summary>
        public bool ShouldShowWrittenAdditionalCharacteristics =>
            HasWrittenBreakdownData || HasWrittenParaphasicData || HasWrittenAwarenessData ||
            HasWrittenInterferenceData || HasWrittenCuesData || HasWrittenEffectivenessData;

        /// <summary>
        /// Determines if the entire Augmentative and Alternative Communication section should be displayed
        /// </summary>
        public bool ShouldShowAugmentativeAndAlternative => 
            ShouldShowNoTech || ShouldShowLowTech || ShouldShowHighTech || 
            !string.IsNullOrWhiteSpace(AugmentativeComments);

        /// <summary>
        /// Determines if the No Tech section should be displayed
        /// </summary>
        public bool ShouldShowNoTech =>
            HasNoTechGesturesData || HasNoTechSignLanguageData || HasNoTechEyeGazeData || HasNoTechOtherData;

        /// <summary>
        /// Determines if the Low Tech section should be displayed
        /// </summary>
        public bool ShouldShowLowTech =>
            HasLowTechDrawingData || HasLowTechWritingData || HasLowTechAlphabetBoardData ||
            HasLowTechEyeGazeBoardData || HasLowTechPictureWordSystemData || HasLowTechVisualSchedulesData ||
            HasLowTechOtherData;

        /// <summary>
        /// Determines if the High Tech section should be displayed
        /// </summary>
        public bool ShouldShowHighTech =>
            HasHighTechVoiceAmplificationData || HasHighTechSimpleVoiceOutputData || HasHighTechSpeechSequencerData ||
            HasHighTechVoiceToTextData || HasHighTechOtherData;

        /// <summary>
        /// Determines if the entire Receptive Language section should be displayed
        /// </summary>
        public bool ShouldShowReceptiveLanguage => ShouldShowAuditoryProcessing || ShouldShowReadingComprehension;

        /// <summary>
        /// Determines if the Auditory Processing section should be displayed
        /// </summary>
        public bool ShouldShowAuditoryProcessing =>
            HasAuditorySpeedData || HasAuditoryCapacityData || HasAuditoryBreakdownData ||
            HasAuditoryAwarenessData || HasAuditoryInterferenceData || HasAuditoryCuesData ||
            !string.IsNullOrWhiteSpace(AuditoryProcessingComments);

        /// <summary>
        /// Determines if the Reading Comprehension section should be displayed
        /// </summary>
        public bool ShouldShowReadingComprehension =>
            HasReadingRateData || HasReadingCapacityData || HasReadingBreakdownData ||
            HasReadingAwarenessData || HasReadingInterferenceData || HasReadingCuesData ||
            !string.IsNullOrWhiteSpace(ReadingComprehensionComments);

        #endregion

        #region Private Helper Properties for Data Detection

        private bool HasVerbalRepetitionData => 
            VerbalRepetitionEcholalic || VerbalRepetitionUnableToRepeat || VerbalRepetitionAbleToRepeat || 
            VerbalRepetitionOther || !string.IsNullOrWhiteSpace(VerbalRepetitionOtherText);

        private bool HasVerbalWordRetrievalData =>
            VerbalWordRetrievalNoEvidenceOfStrategyUse || VerbalWordRetrievalEvidenceOfStrategyUse ||
            VerbalWordRetrievalImpairsFluencyEfficiency || VerbalWordRetrievalImpairsEffectiveness ||
            VerbalWordRetrievalHighLevelDifficulties || VerbalWordRetrievalUnimpaired || VerbalWordRetrievalOther ||
            !string.IsNullOrWhiteSpace(VerbalWordRetrievalEvidenceOfStrategyUseText) || !string.IsNullOrWhiteSpace(VerbalWordRetrievalOtherText);

        private bool HasVerbalFormulationData =>
            VerbalFormulationFluent || VerbalFormulationNonFluent || VerbalFormulationAgrammatic ||
            VerbalFormulationIntact || VerbalFormulationOther || !string.IsNullOrWhiteSpace(VerbalFormulationOtherText);

        private bool HasVerbalOrganizationData =>
            VerbalOrganizationLacksCohesion || VerbalOrganizationLanguageOfConfusion || VerbalOrganizationNoImpairment ||
            VerbalOrganizationOther || !string.IsNullOrWhiteSpace(VerbalOrganizationOtherText);

        private bool HasVerbalPragmaticsData =>
            VerbalPragmaticsPoorEyeContact || VerbalPragmaticsPoorBodyLanguage || VerbalPragmaticsPoorTurnTaking ||
            VerbalPragmaticsPoorTopicManagement || VerbalPragmaticsRestrictedCommunicativeIntents || VerbalPragmaticsAppropriate ||
            VerbalPragmaticsOther || !string.IsNullOrWhiteSpace(VerbalPragmaticsOtherText);

        private bool HasVerbalBreakdownData =>
            VerbalBreakdownAutomatics || VerbalBreakdownWordLevel || VerbalBreakdownPhraseLevel ||
            VerbalBreakdownSentenceLevel || VerbalBreakdownYesNoReliability || VerbalBreakdownConversation ||
            VerbalBreakdownHighLevelAbstraction || VerbalBreakdownNone || VerbalBreakdownOther ||
            !string.IsNullOrWhiteSpace(VerbalBreakdownOtherText);

        private bool HasVerbalParaphasicData =>
            VerbalParaphasicLiteralPhonemic || VerbalParaphasicVerbalSemantic || VerbalParaphasicNeologistic ||
            VerbalParaphasicJargon || VerbalParaphasicNone || VerbalParaphasicOther ||
            !string.IsNullOrWhiteSpace(VerbalParaphasicOtherText);

        private bool HasVerbalAwarenessData =>
            VerbalAwarenessUnaware || VerbalAwarenessInconsistentlyAware || VerbalAwarenessAwareCannotCorrect ||
            VerbalAwarenessAwareEffectivelyCorrects || VerbalAwarenessOther || !string.IsNullOrWhiteSpace(VerbalAwarenessOtherText);

        private bool HasVerbalInterferenceData =>
            VerbalInterferenceInattention || VerbalInterferenceThoughtDisorganization || VerbalInterferenceDisinhibition ||
            VerbalInterferenceReasoningImpairment || VerbalInterferenceNone || VerbalInterferenceOther ||
            !string.IsNullOrWhiteSpace(VerbalInterferenceOtherText);

        private bool HasVerbalCuesData =>
            VerbalCuesImitationModeling || VerbalCuesPhoneticCueing || VerbalCuesVerbalPrompting ||
            VerbalCuesWrittenPrompting || VerbalCuesGesturalPrompting || VerbalCuesCognitiveSupports ||
            VerbalCuesDoesNotRespondToCues || VerbalCuesOther || !string.IsNullOrWhiteSpace(VerbalCuesOtherText);

        private bool HasVerbalEffectivenessData =>
            VerbalEffectivenessUsuallyEffective || VerbalEffectivenessEffectiveReducedEfficiency || VerbalEffectivenessEffectiveSupports ||
            VerbalEffectivenessGenerallyNotEffective || VerbalEffectivenessNoExpressiveCommunication || VerbalEffectivenessOther ||
            !string.IsNullOrWhiteSpace(VerbalEffectivenessOtherText);

        private bool HasVerbalAdditionalCharacteristics =>
            HasVerbalBreakdownData || HasVerbalParaphasicData || HasVerbalAwarenessData ||
            HasVerbalInterferenceData || HasVerbalCuesData || HasVerbalEffectivenessData;

        // Written Expression Data Detection
        private bool HasWrittenMechanicsData =>
            WrittenMechanicsImpairedSpelling || WrittenMechanicsImpairedCapitalization || WrittenMechanicsImpairedPunctuation ||
            WrittenMechanicsViolatesGrammarRules || WrittenMechanicsIntact || WrittenMechanicsOther ||
            !string.IsNullOrWhiteSpace(WrittenMechanicsOtherText);

        private bool HasWrittenWordRetrievalData =>
            WrittenWordRetrievalNoEvidenceOfStrategyUse || WrittenWordRetrievalEvidenceOfStrategyUse ||
            WrittenWordRetrievalImpairsFluencyEfficiency || WrittenWordRetrievalImpairsEffectiveness ||
            WrittenWordRetrievalHighLevelDifficulties || WrittenWordRetrievalUnimpaired || WrittenWordRetrievalOther ||
            !string.IsNullOrWhiteSpace(WrittenWordRetrievalEvidenceOfStrategyUseText) || !string.IsNullOrWhiteSpace(WrittenWordRetrievalOtherText);

        private bool HasWrittenFormulationData =>
            WrittenFormulationFluent || WrittenFormulationNonFluent || WrittenFormulationAgrammatic ||
            WrittenFormulationIntact || WrittenFormulationOther || !string.IsNullOrWhiteSpace(WrittenFormulationOtherText);

        private bool HasWrittenOrganizationData =>
            WrittenOrganizationLacksCohesion || WrittenOrganizationLanguageOfConfusion || WrittenOrganizationNoImpairment ||
            WrittenOrganizationOther || !string.IsNullOrWhiteSpace(WrittenOrganizationOtherText);

        private bool HasWrittenLegibilityData =>
            WrittenLegibilityIllegible || WrittenLegibilityImpairedLegible || WrittenLegibilityPhysicallyLaborious ||
            WrittenLegibilityUsesNonDominantHand || WrittenLegibilityImpairedEfficiency || WrittenLegibilityLegibleNeat ||
            WrittenLegibilityOther || !string.IsNullOrWhiteSpace(WrittenLegibilityOtherText);

        private bool HasWrittenBreakdownData =>
            WrittenBreakdownCopying || WrittenBreakdownAutomatics || WrittenBreakdownDictation || WrittenBreakdownLetter ||
            WrittenBreakdownWordLevel || WrittenBreakdownPhraseLevel || WrittenBreakdownSentenceLevel ||
            WrittenBreakdownExpository || WrittenBreakdownHighLevelAbstraction || WrittenBreakdownNone ||
            WrittenBreakdownOther || !string.IsNullOrWhiteSpace(WrittenBreakdownOtherText);

        private bool HasWrittenParaphasicData =>
            WrittenParaphasicLiteralPhonemic || WrittenParaphasicWrittenSemantic || WrittenParaphasicNeologistic ||
            WrittenParaphasicJargon || WrittenParaphasicNone || WrittenParaphasicOther ||
            !string.IsNullOrWhiteSpace(WrittenParaphasicOtherText);

        private bool HasWrittenAwarenessData =>
            WrittenAwarenessUnaware || WrittenAwarenessInconsistentlyAware || WrittenAwarenessAwareCannotCorrect ||
            WrittenAwarenessAwareEffectivelyCorrects || WrittenAwarenessOther || !string.IsNullOrWhiteSpace(WrittenAwarenessOtherText);

        private bool HasWrittenInterferenceData =>
            WrittenInterferenceInattention || WrittenInterferenceThoughtDisorganization || WrittenInterferenceReasoningImpairment ||
            WrittenInterferenceNone || WrittenInterferenceOther || !string.IsNullOrWhiteSpace(WrittenInterferenceOtherText);

        private bool HasWrittenCuesData =>
            WrittenCuesHandOverHand || WrittenCuesTracing || WrittenCuesCopying || WrittenCuesPhoneticCueing ||
            WrittenCuesVerbalPrompting || WrittenCuesWrittenPrompting || WrittenCuesGesturalPrompting ||
            WrittenCuesCognitiveSupports || WrittenCuesDoesNotRespondToCues || WrittenCuesOther ||
            !string.IsNullOrWhiteSpace(WrittenCuesOtherText);

        private bool HasWrittenEffectivenessData =>
            WrittenEffectivenessUsuallyEffective || WrittenEffectivenessEffectiveReducedEfficiency || WrittenEffectivenessEffectiveSupports ||
            WrittenEffectivenessGenerallyNotEffective || WrittenEffectivenessNoExpressiveCommunication || WrittenEffectivenessOther ||
            !string.IsNullOrWhiteSpace(WrittenEffectivenessOtherText);

        private bool HasWrittenAdditionalCharacteristics =>
            HasWrittenBreakdownData || HasWrittenParaphasicData || HasWrittenAwarenessData ||
            HasWrittenInterferenceData || HasWrittenCuesData || HasWrittenEffectivenessData;

        // Augmentative and Alternative Communication Data Detection
        private bool HasNoTechGesturesData =>
            NoTechGesturesInitiatesEffectiveUse || NoTechGesturesEffectiveWithCues || NoTechGesturesFacilitatesVerbalProduction ||
            NoTechGesturesPotentialForDevelopment || NoTechGesturesOther || !string.IsNullOrWhiteSpace(NoTechGesturesOtherText);

        private bool HasNoTechSignLanguageData =>
            NoTechSignLanguageInitiatesEffectiveUse || NoTechSignLanguageEffectiveWithCues || NoTechSignLanguageFacilitatesVerbalProduction ||
            NoTechSignLanguagePotentialForDevelopment || NoTechSignLanguageOther || !string.IsNullOrWhiteSpace(NoTechSignLanguageOtherText);

        private bool HasNoTechEyeGazeData =>
            NoTechEyeGazeInitiatesEffectiveUse || NoTechEyeGazeEffectiveWithCues || NoTechEyeGazeFacilitatesVerbalProduction ||
            NoTechEyeGazePotentialForDevelopment || NoTechEyeGazeOther || !string.IsNullOrWhiteSpace(NoTechEyeGazeOtherText);

        private bool HasNoTechOtherData =>
            !string.IsNullOrWhiteSpace(NoTechOtherText) && (NoTechOtherInitiatesEffectiveUse || NoTechOtherEffectiveWithCues ||
            NoTechOtherFacilitatesVerbalProduction || NoTechOtherPotentialForDevelopment || NoTechOtherOther ||
            !string.IsNullOrWhiteSpace(NoTechOtherOtherText));

        private bool HasLowTechDrawingData =>
            LowTechDrawingInitiatesEffectiveUse || LowTechDrawingEffectiveWithCues || LowTechDrawingFacilitatesVerbalProduction ||
            LowTechDrawingPotentialForDevelopment || LowTechDrawingOther || !string.IsNullOrWhiteSpace(LowTechDrawingOtherText);

        private bool HasLowTechWritingData =>
            LowTechWritingInitiatesEffectiveUse || LowTechWritingEffectiveWithCues || LowTechWritingFacilitatesVerbalProduction ||
            LowTechWritingPotentialForDevelopment || LowTechWritingOther || !string.IsNullOrWhiteSpace(LowTechWritingOtherText);

        private bool HasLowTechAlphabetBoardData =>
            LowTechAlphabetBoardInitiatesEffectiveUse || LowTechAlphabetBoardEffectiveWithCues || LowTechAlphabetBoardFacilitatesVerbalProduction ||
            LowTechAlphabetBoardPotentialForDevelopment || LowTechAlphabetBoardOther || !string.IsNullOrWhiteSpace(LowTechAlphabetBoardOtherText);

        private bool HasLowTechEyeGazeBoardData =>
            LowTechEyeGazeBoardInitiatesEffectiveUse || LowTechEyeGazeBoardEffectiveWithCues || LowTechEyeGazeBoardFacilitatesVerbalProduction ||
            LowTechEyeGazeBoardPotentialForDevelopment || LowTechEyeGazeBoardOther || !string.IsNullOrWhiteSpace(LowTechEyeGazeBoardOtherText);

        private bool HasLowTechPictureWordSystemData =>
            LowTechPictureWordSystemInitiatesEffectiveUse || LowTechPictureWordSystemEffectiveWithCues || LowTechPictureWordSystemFacilitatesVerbalProduction ||
            LowTechPictureWordSystemPotentialForDevelopment || LowTechPictureWordSystemOther || !string.IsNullOrWhiteSpace(LowTechPictureWordSystemOtherText);

        private bool HasLowTechVisualSchedulesData =>
            LowTechVisualSchedulesInitiatesEffectiveUse || LowTechVisualSchedulesEffectiveWithCues || LowTechVisualSchedulesFacilitatesVerbalProduction ||
            LowTechVisualSchedulesPotentialForDevelopment || LowTechVisualSchedulesOther || !string.IsNullOrWhiteSpace(LowTechVisualSchedulesOtherText);

        private bool HasLowTechOtherData =>
            !string.IsNullOrWhiteSpace(LowTechOtherText) && (LowTechOtherInitiatesEffectiveUse || LowTechOtherEffectiveWithCues ||
            LowTechOtherFacilitatesVerbalProduction || LowTechOtherPotentialForDevelopment || LowTechOtherOther ||
            !string.IsNullOrWhiteSpace(LowTechOtherOtherText));

        private bool HasHighTechVoiceAmplificationData =>
            HighTechVoiceAmplificationInitiatesEffectiveUse || HighTechVoiceAmplificationEffectiveWithCues || HighTechVoiceAmplificationFacilitatesVerbalProduction ||
            HighTechVoiceAmplificationPotentialForDevelopment || HighTechVoiceAmplificationOther || !string.IsNullOrWhiteSpace(HighTechVoiceAmplificationOtherText);

        private bool HasHighTechSimpleVoiceOutputData =>
            HighTechSimpleVoiceOutputInitiatesEffectiveUse || HighTechSimpleVoiceOutputEffectiveWithCues || HighTechSimpleVoiceOutputFacilitatesVerbalProduction ||
            HighTechSimpleVoiceOutputPotentialForDevelopment || HighTechSimpleVoiceOutputOther || !string.IsNullOrWhiteSpace(HighTechSimpleVoiceOutputOtherText);

        private bool HasHighTechSpeechSequencerData =>
            HighTechSpeechSequencerInitiatesEffectiveUse || HighTechSpeechSequencerEffectiveWithCues || HighTechSpeechSequencerFacilitatesVerbalProduction ||
            HighTechSpeechSequencerPotentialForDevelopment || HighTechSpeechSequencerOther || !string.IsNullOrWhiteSpace(HighTechSpeechSequencerOtherText);

        private bool HasHighTechVoiceToTextData =>
            HighTechVoiceToTextInitiatesEffectiveUse || HighTechVoiceToTextEffectiveWithCues || HighTechVoiceToTextFacilitatesVerbalProduction ||
            HighTechVoiceToTextPotentialForDevelopment || HighTechVoiceToTextOther || !string.IsNullOrWhiteSpace(HighTechVoiceToTextOtherText);

        private bool HasHighTechOtherData =>
            !string.IsNullOrWhiteSpace(HighTechOtherText) && (HighTechOtherInitiatesEffectiveUse || HighTechOtherEffectiveWithCues ||
            HighTechOtherFacilitatesVerbalProduction || HighTechOtherPotentialForDevelopment || HighTechOtherOther ||
            !string.IsNullOrWhiteSpace(HighTechOtherOtherText));

        // Receptive Language Data Detection
        private bool HasAuditorySpeedData =>
            AuditorySpeedReduced || AuditorySpeedAdequate || AuditorySpeedOther || !string.IsNullOrWhiteSpace(AuditorySpeedOtherText);

        private bool HasAuditoryCapacityData =>
            AuditoryCapacityRestricted || AuditoryCapacitySufficient || AuditoryCapacityOther || !string.IsNullOrWhiteSpace(AuditoryCapacityOtherText);

        private bool HasAuditoryBreakdownData =>
            AuditoryBreakdownWordLevel || AuditoryBreakdownLexicalKnowledge || AuditoryBreakdownPhraseLevel ||
            AuditoryBreakdownYesNoReliability || AuditoryBreakdownSentenceLevel || AuditoryBreakdownParagraphLevel ||
            AuditoryBreakdownMultiParagraphLevel || AuditoryBreakdownConversation || AuditoryBreakdownGroupSettings ||
            AuditoryBreakdownLectureMaterial || AuditoryBreakdownHighLevelInferential || AuditoryBreakdownFunctional ||
            AuditoryBreakdownOther || !string.IsNullOrWhiteSpace(AuditoryBreakdownOtherText);

        private bool HasAuditoryAwarenessData =>
            AuditoryAwarenessUnaware || AuditoryAwarenessInconsistentlyAware || AuditoryAwarenessAwareCannotRepair ||
            AuditoryAwarenessAwareEffectivelyRepairs || AuditoryAwarenessOther || !string.IsNullOrWhiteSpace(AuditoryAwarenessOtherText);

        private bool HasAuditoryInterferenceData =>
            AuditoryInterferenceInattention || AuditoryInterferenceCognitiveFatigue || AuditoryInterferenceProcessingSpeedDelays ||
            AuditoryInterferenceRestrictedWorkingMemory || AuditoryInterferenceNewLearningChallenges || AuditoryInterferenceReasoningDifficulties ||
            AuditoryInterferenceLacksStrategyUse || AuditoryInterferenceNone || AuditoryInterferenceOther ||
            !string.IsNullOrWhiteSpace(AuditoryInterferenceOtherText);

        private bool HasAuditoryCuesData =>
            AuditoryCuesEnvironmentalPrompting || AuditoryCuesRepetition || AuditoryCuesLinguisticRestructuring ||
            AuditoryCuesVerbalPrompting || AuditoryCuesWrittenPrompting || AuditoryCuesGesturalPrompting ||
            AuditoryCuesCognitiveSupports || AuditoryCuesDoesNotRespondToCues || AuditoryCuesOther ||
            !string.IsNullOrWhiteSpace(AuditoryCuesOtherText);

        private bool HasReadingRateData =>
            ReadingRateReduced || ReadingRateAdequate || ReadingRateOther || !string.IsNullOrWhiteSpace(ReadingRateOtherText);

        private bool HasReadingCapacityData =>
            ReadingCapacityRestricted || ReadingCapacitySufficient || ReadingCapacityOther || !string.IsNullOrWhiteSpace(ReadingCapacityOtherText);

        private bool HasReadingBreakdownData =>
            ReadingBreakdownLetter || ReadingBreakdownWordLevel || ReadingBreakdownLexicalKnowledge ||
            ReadingBreakdownPhraseLevel || ReadingBreakdownYesNoReliability || ReadingBreakdownSentenceLevel ||
            ReadingBreakdownParagraphLevel || ReadingBreakdownMultiParagraphLevel || ReadingBreakdownPageLength ||
            ReadingBreakdownBookLength || ReadingBreakdownHighLevelInferential || ReadingBreakdownFunctional ||
            ReadingBreakdownOther || !string.IsNullOrWhiteSpace(ReadingBreakdownOtherText);

        private bool HasReadingAwarenessData =>
            ReadingAwarenessUnaware || ReadingAwarenessInconsistentlyAware || ReadingAwarenessAwareCannotRepair ||
            ReadingAwarenessAwareEffectivelyRepairs || ReadingAwarenessOther || !string.IsNullOrWhiteSpace(ReadingAwarenessOtherText);

        private bool HasReadingInterferenceData =>
            ReadingInterferenceInattention || ReadingInterferenceCognitiveFatigue || ReadingInterferenceProcessingSpeedDelays ||
            ReadingInterferenceRestrictedWorkingMemory || ReadingInterferenceNewLearningChallenges || ReadingInterferenceReasoningDifficulties ||
            ReadingInterferenceLacksStrategyUse || ReadingInterferenceNone || ReadingInterferenceOther ||
            !string.IsNullOrWhiteSpace(ReadingInterferenceOtherText);

        private bool HasReadingCuesData =>
            ReadingCuesRepetition || ReadingCuesLinguisticRestructuring || ReadingCuesVerbalPrompting ||
            ReadingCuesWrittenPrompting || ReadingCuesGesturalPrompting || ReadingCuesCognitiveSupports ||
            ReadingCuesDoesNotRespondToCues || ReadingCuesOther || !string.IsNullOrWhiteSpace(ReadingCuesOtherText);

        #endregion
    }
}
