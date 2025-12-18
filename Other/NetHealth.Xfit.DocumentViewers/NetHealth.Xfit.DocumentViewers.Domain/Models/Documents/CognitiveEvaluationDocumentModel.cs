using System;
using System.Collections.Generic;


using System.Linq;



using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class CognitiveEvaluationDocumentModel : BaseDocumentModel
    {
        public int? Version { get; set; }
        public int? CognitiveEvaluationId { get; set; }

        #region Orientation
        public bool? OrientationAll { get; set; }
        public bool? OrientationSelf { get; set; }
        public string OrientationSelfText { get; set; }
        public bool? OrientationTime { get; set; }
        public string OrientationTimeText { get; set; }
        public bool? OrientationPlace { get; set; }
        public string OrientationPlaceText { get; set; }
        public bool? OrientationSituation { get; set; }
        public string OrientationSituationText { get; set; }
        public bool? OrientationTopographical { get; set; }
        public string OrientationTopographicalText { get; set; }
        public bool? OrientationCues { get; set; }
        public string OrientationCuesText { get; set; }
        public bool? OrientationReferences { get; set; }
        public string OrientationReferencesText { get; set; }
        public bool? OrientationExternal { get; set; }
        public string OrientationExternalText { get; set; }
        public bool? OrientationOther { get; set; }
        public string OrientationOtherText { get; set; }
        [Display(Name = "Orientation Comments")]
        public string OrientationComments { get; set; }

        #endregion

        #region AttentionalProcess
        public bool? FocusedUnable { get; set; }
        public string FocusedUnableText { get; set; }
        public bool? FocusedToTask { get; set; }
        public string FocusedToTaskText { get; set; }
        public bool? FocusedOther { get; set; }
        public string FocusedOtherText { get; set; }
        public bool? SustainedRedirection { get; set; }
        public string SustainedRedirectionText { get; set; }
        public bool? SustainedInfrequentRedirection { get; set; }
        public string SustainedInfrequentRedirectionText { get; set; }
        public bool? SustainedRedirectSelf { get; set; }
        public string SustainedRedirectSelfText { get; set; }
        public bool? SustainedEndurance { get; set; }
        public string SustainedEnduranceText { get; set; }
        public bool? SustainedProficient { get; set; }
        public string SustainedProficientText { get; set; }
        public bool? SustainedOther { get; set; }
        public string SustainedOtherText { get; set; }
        public bool? SelectiveProneToDistractions { get; set; }
        public string SelectiveProneToDistractionsText { get; set; }
        public bool? SelectiveProneVisual { get; set; }
        public string SelectiveProneVisualText { get; set; }
        public bool? SelectiveProneAuditory { get; set; }
        public string SelectiveProneAuditoryText { get; set; }
        public bool? SelectiveProneInternal { get; set; }
        public string SelectiveProneInternalText { get; set; }
        public bool? SelectiveProneOther { get; set; }
        public string SelectiveProneOtherText { get; set; }
        public bool? SelectiveMinimalDistractions { get; set; }
        public string SelectiveMinimalDistractionsText { get; set; }
        public bool? SelectiveOther { get; set; }
        public string SelectiveOtherText { get; set; }
        public bool? AlternatingPoor { get; set; }
        public string AlternatingPoorText { get; set; }
        public bool? AlternatingAccurate { get; set; }
        public string AlternatingAccurateText { get; set; }
        public bool? AlternatingProficient { get; set; }
        public string AlternatingProficientText { get; set; }
        public bool? AlternatingOther { get; set; }
        public string AlternatingOtherText { get; set; }
        public bool? DividedOnTasks { get; set; }
        public string DividedOnTasksText { get; set; }
        public string DividedTasksList { get; set; }
        public bool? DividedAccurateInefficient { get; set; }
        public string DividedAccurateInefficientText { get; set; }
        public bool? DividedAccurateEfficient { get; set; }
        public string DividedAccurateEfficientText { get; set; }
        public bool? DividedOther { get; set; }
        public string DividedOtherText { get; set; }
        public bool? InfluencedNone { get; set; }
        public string InfluencedNoneText { get; set; }
        public bool? ChallengesDeficiencies { get; set; }
        public string ChallengesDeficienciesText { get; set; }
        public bool? ChallengesMemory { get; set; }
        public string ChallengesMemoryText { get; set; }
        public bool? ChallengesProcessing { get; set; }
        public string ChallengesProcessingText { get; set; }
        public bool? ChallengesExternal { get; set; }
        public string ChallengesExternalText { get; set; }
        public bool? ChallengesComplexity { get; set; }
        public string ChallengesComplexityText { get; set; }
        public bool? ChallengesOther { get; set; }
        public string ChallengesOtherText { get; set; }
        [Display(Name = "Attentional Processes Comments")]
        public string AttentionalProcessesComments { get; set; }
        public List<DynamicVariableModel> DynamicVariables { get; set; }
        #endregion

        #region Memory Functions
        public bool? RemoteConfused { get; set; }
        public string RemoteConfusedText { get; set; }
        public bool? RemoteConfabulation { get; set; }
        public string RemoteConfabulationText { get; set; }
        public bool? RemoteIntactRecall { get; set; }
        public string RemoteIntactRecallText { get; set; }
        public bool? RemoteOther { get; set; }
        public string RemoteOtherText { get; set; }
        public bool? ImmediateDeficient { get; set; }
        public string ImmediateDeficientText { get; set; }
        public bool? ImmediateSufficient { get; set; }
        public string ImmediateSufficientText { get; set; }
        public bool? ImmediateOther { get; set; }
        public string ImmediateOtherText { get; set; }
        public bool? WorkingDifficulty { get; set; }
        public string WorkingDifficultyText { get; set; }
        public bool? WorkingChallenges { get; set; }
        public string WorkingChallengesText { get; set; }
        public bool? WorkingVulnerable { get; set; }
        public string WorkingVulnerableText { get; set; }
        public bool? WorkingCapacity { get; set; }
        public string WorkingCapacityText { get; set; }
        public bool? WorkingOther { get; set; }
        public string WorkingOtherText { get; set; }
        public bool? EpisodicAmnesia { get; set; }
        public string EpisodicAmnesiaText { get; set; }
        public bool? EpisodicPoorEvents { get; set; }
        public string EpisodicPoorEventsText { get; set; }
        public bool? EpisodicPoorRecall { get; set; }
        public string EpisodicPoorRecallText { get; set; }
        public bool? EpisodicIntactEvents { get; set; }
        public string EpisodicIntactEventsText { get; set; }
        public bool? EpisodicIntactRecall { get; set; }
        public string EpisodicIntactRecallText { get; set; }
        public bool? EpisodicOther { get; set; }
        public string EpisodicOtherText { get; set; }
        public bool? ProceduralRequiresCues { get; set; }
        public string ProceduralRequiresCuesText { get; set; }
        public bool? ProceduralWellPreserved { get; set; }
        public string ProceduralWellPreservedText { get; set; }
        public bool? ProceduralOther { get; set; }
        public string ProceduralOtherText { get; set; }
        public bool? SemanticReduced { get; set; }
        public string SemanticReducedText { get; set; }
        public bool? SemanticIntact { get; set; }
        public string SemanticIntactText { get; set; }
        public bool? SemanticOther { get; set; }
        public string SemanticOtherText { get; set; }
        public bool? ProspectiveCompounded { get; set; }
        public string ProspectiveCompoundedText { get; set; }
        public bool? ProspectiveLacksStrategies { get; set; }
        public string ProspectiveLacksStrategiesText { get; set; }
        public bool? ProspectiveStrength { get; set; }
        public string ProspectiveStrengthText { get; set; }
        public bool? ProspectiveOther { get; set; }
        public string ProspectiveOtherText { get; set; }
        public string MemoryFunctionOther { get; set; }
        public bool? DeficitsLimitations { get; set; }
        public string DeficitsLimitationsText { get; set; }
        public bool? DeficitsDeficiencies { get; set; }
        public string DeficitsDeficienciesText { get; set; }
        public bool? DeficitsOther { get; set; }
        public string DeficitsOtherText { get; set; }
        public bool? OptimizationsInput { get; set; }
        public string OptimizationsInputText { get; set; }
        public bool? OptimizationsVerbal { get; set; }
        public string OptimizationsVerbalText { get; set; }
        public bool? OptimizationsVisual { get; set; }
        public string OptimizationsVisualText { get; set; }
        public bool? OptimizationsImposedStrategies { get; set; }
        public string OptimizationsImposedStrategiesText { get; set; }
        public bool? OptimizationsBasicStrategy { get; set; }
        public string OptimizationsBasicStrategyText { get; set; }
        public bool? OptimizationsOther { get; set; }
        public string OptimizationsOtherText { get; set; }
        [Display(Name = "Memory Functions Comments")]
        public string MemoryFunctionComments { get; set; }

        #endregion

        #region New Learning Abilities
        public bool? CapacityRestricted { get; set; }
        public string CapacityRestrictedText { get; set; }
        public bool? CapacitySufficient { get; set; }
        public string CapacitySufficientText { get; set; }
        public bool? CapacityOther { get; set; }
        public string CapacityOtherText { get; set; }
        public bool? EfficiencyExposures { get; set; }
        public string EfficiencyExposuresText { get; set; }
        public bool? EfficiencyLimits { get; set; }
        public string EfficiencyLimitsText { get; set; }
        public bool? EfficiencyProficient { get; set; }
        public string EfficiencyProficientText { get; set; }
        public bool? EfficiencyOther { get; set; }
        public string EfficiencyOtherText { get; set; }
        public bool? EncodingLimitations { get; set; }
        public string EncodingLimitationsText { get; set; }
        public bool? EncodingDeficiencies { get; set; }
        public string EncodingDeficienciesText { get; set; }
        public bool? EncodingFunctions { get; set; }
        public string EncodingFunctionsText { get; set; }
        public bool? EncodingFunctionsOrganization { get; set; }
        public string EncodingFunctionsOrganizationText { get; set; }
        public bool? EncodingFunctionsStrategy { get; set; }
        public string EncodingFunctionsStrategyText { get; set; }
        public bool? EncodingExposures { get; set; }
        public string EncodingExposuresText { get; set; }
        public bool? EncodingEffects { get; set; }
        public string EncodingEffectsText { get; set; }
        public bool? EncodingInefficient { get; set; }
        public string EncodingInefficientText { get; set; }
        public bool? EncodingFunctional { get; set; }
        public string EncodingFunctionalText { get; set; }
        public bool? EncodingOther { get; set; }
        public string EncodingOtherText { get; set; }
        public bool? RetrievalCues { get; set; }
        public string RetrievalCuesText { get; set; }
        public bool? RetrievalConfabulation { get; set; }
        public string RetrievalConfabulationText { get; set; }
        public bool? RetrievalInterference { get; set; }
        public string RetrievalInterferenceText { get; set; }
        public bool? RetrievalIntact { get; set; }
        public string RetrievalIntactText { get; set; }
        public bool? RetrievalOther { get; set; }
        public string RetrievalOtherText { get; set; }
        public bool? RecognitionFalsePositive { get; set; }
        public string RecognitionFalsePositiveText { get; set; }
        public bool? RecognitionSuperior { get; set; }
        public string RecognitionSuperiorText { get; set; }
        public bool? RecognitionEquivalent { get; set; }
        public string RecognitionEquivalentText { get; set; }
        public bool? RecognitionIntact { get; set; }
        public string RecognitionIntactText { get; set; }
        public bool? RecognitionOther { get; set; }
        public string RecognitionOtherText { get; set; }
        public bool? RetentionForgetting { get; set; }
        public string RetentionForgettingText { get; set; }
        public bool? RetentionRecall { get; set; }
        public string RetentionRecallText { get; set; }
        public bool? RetentionReasonable { get; set; }
        public string RetentionReasonableText { get; set; }
        public bool? RetentionOther { get; set; }
        public string RetentionOtherText { get; set; }
        public string LearningOther { get; set; }
        public bool? OptStrategiesEffects { get; set; }
        public string OptStrategiesEffectsText { get; set; }
        public bool? OptStrategiesOptimized { get; set; }
        public string OptStrategiesOptimizedText { get; set; }
        public bool? OptStrategiesVerbal { get; set; }
        public string OptStrategiesVerbalText { get; set; }
        public bool? OptStrategiesVisual { get; set; }
        public string OptStrategiesVisualText { get; set; }
        public bool? OptStrategiesResponds { get; set; }
        public string OptStrategiesRespondsText { get; set; }
        public bool? OptStrategiesBasic { get; set; }
        public string OptStrategiesBasicText { get; set; }
        public bool? OptStrategiesHigherLevel { get; set; }
        public string OptStrategiesHigherLevelText { get; set; }
        public bool? OptStrategiesOther { get; set; }
        public string OptStrategiesOtherText { get; set; }
        [Display(Name = "New Learning Abilities Comments")]
        public string LearningComments { get; set; }

        #endregion

        #region Problem Solving
        public bool? ReasoningThinking { get; set; }
        public string ReasoningThinkingText { get; set; }
        public bool? ReasoningCategorization { get; set; }
        public string ReasoningCategorizationText { get; set; }
        public bool? ReasoningSequencing { get; set; }
        public string ReasoningSequencingText { get; set; }
        public bool? ReasoningIntact { get; set; }
        public string ReasoningIntactText { get; set; }
        public bool? ReasoningOther { get; set; }
        public string ReasoningOtherText { get; set; }
        public bool? CreativeConcrete { get; set; }
        public string CreativeConcreteText { get; set; }
        public bool? CreativeHypotheses { get; set; }
        public string CreativeHypothesesText { get; set; }
        public bool? CreativeNoDeficits { get; set; }
        public string CreativeNoDeficitsText { get; set; }
        public bool? CreativeOther { get; set; }
        public string CreativeOtherText { get; set; }
        public bool? DecisionSolutions { get; set; }
        public string DecisionSolutionsText { get; set; }
        public bool? DecisionJudgment { get; set; }
        public string DecisionJudgmentText { get; set; }
        public bool? DecisionReasonable { get; set; }
        public string DecisionReasonableText { get; set; }
        public bool? DecisionOther { get; set; }
        public string DecisionOtherText { get; set; }
        public bool? CriticalHypothesis { get; set; }
        public string CriticalHypothesisText { get; set; }
        public bool? CriticalReasoning { get; set; }
        public string CriticalReasoningText { get; set; }
        public bool? CriticalStrongSkills { get; set; }
        public string CriticalStrongSkillsText { get; set; }
        public bool? CriticalOther { get; set; }
        public string CriticalOtherText { get; set; }
        public bool? HighReasoningDeduction { get; set; }
        public string HighReasoningDeductionText { get; set; }
        public bool? HighReasoningImpaired { get; set; }
        public string HighReasoningImpairedText { get; set; }
        public bool? HighReasoningVerbal { get; set; }
        public string HighReasoningVerbalText { get; set; }
        public bool? HighReasoningVisual { get; set; }
        public string HighReasoningVisualText { get; set; }
        public bool? HighReasoningIntact { get; set; }
        public string HighReasoningIntactText { get; set; }
        public bool? HighReasoningOther { get; set; }
        public string HighReasoningOtherText { get; set; }
        public bool? ConceptRelationships { get; set; }
        public string ConceptRelationshipsText { get; set; }
        public bool? ConceptEfficient { get; set; }
        public string ConceptEfficientText { get; set; }
        public bool? ConceptOther { get; set; }
        public string ConceptOtherText { get; set; }
        public bool? CompoundedLimitations { get; set; }
        public string CompoundedLimitationsText { get; set; }
        public bool? CompoundedDeficiencies { get; set; }
        public string CompoundedDeficienciesText { get; set; }
        public bool? CompoundedDysfunction { get; set; }
        public string CompoundedDysfunctionText { get; set; }
        public bool? CompoundedMental { get; set; }
        public string CompoundedMentalText { get; set; }
        public bool? CompoundedDisorganization { get; set; }
        public string CompoundedDisorganizationText { get; set; }
        public bool? CompoundedOther { get; set; }
        public string CompoundedOtherText { get; set; }
        [Display(Name = "Problem Solving/Reasoning/Concept Formation Comments")]
        public string ProblemSolvingComments { get; set; }
        #endregion

        #region Executive Functions
        public bool? GoalUnrealistic { get; set; }
        public string GoalUnrealisticText { get; set; }
        public bool? GoalResources { get; set; }
        public string GoalResourcesText { get; set; }
        public bool? GoalRealistic { get; set; }
        public string GoalRealisticText { get; set; }
        public bool? GoalOther { get; set; }
        public string GoalOtherText { get; set; }
        public bool? OrganizationTasks { get; set; }
        public string OrganizationTasksText { get; set; }
        public bool? OrganizationSequencing { get; set; }
        public string OrganizationSequencingText { get; set; }
        public bool? OrganizationUnfamiliar { get; set; }
        public string OrganizationUnfamiliarText { get; set; }
        public bool? OrganizationOther { get; set; }
        public string OrganizationOtherText { get; set; }
        public bool? PlanningEstimation { get; set; }
        public string PlanningEstimationText { get; set; }
        public bool? PlanningTimeManagement { get; set; }
        public string PlanningTimeManagementText { get; set; }
        public bool? PlanningPoorPrioritization { get; set; }
        public string PlanningPoorPrioritizationText { get; set; }
        public bool? PlanningPrioritization { get; set; }
        public string PlanningPrioritizationText { get; set; }
        public bool? PlanningManagesTime { get; set; }
        public string PlanningManagesTimeText { get; set; }
        public bool? PlanningOther { get; set; }
        public string PlanningOtherText { get; set; }
        public bool? InitiationStarted { get; set; }
        public string InitiationStartedText { get; set; }
        public bool? InitiationProcrastinates { get; set; }
        public string InitiationProcrastinatesText { get; set; }
        public bool? InitiationSelfCare { get; set; }
        public string InitiationSelfCareText { get; set; }
        public bool? InitiationFamiliarTasks { get; set; }
        public string InitiationFamiliarTasksText { get; set; }
        public bool? InitiationOther { get; set; }
        public string InitiationOtherText { get; set; }
        public bool? MaintenanceChallenges { get; set; }
        public string MaintenanceChallengesText { get; set; }
        public bool? MaintenanceDifficulty { get; set; }
        public string MaintenanceDifficultyText { get; set; }
        public bool? MaintenanceRestricted { get; set; }
        public string MaintenanceRestrictedText { get; set; }
        public bool? MaintenancePerseveration { get; set; }
        public string MaintenancePerseverationText { get; set; }
        public bool? MaintenanceEstablishesSet { get; set; }
        public string MaintenanceEstablishesSetText { get; set; }
        public bool? MaintenanceMaintainsSet { get; set; }
        public string MaintenanceMaintainsSetText { get; set; }
        public bool? MaintenanceShiftsSet { get; set; }
        public string MaintenanceShiftsSetText { get; set; }
        public bool? MaintenanceOther { get; set; }
        public string MaintenanceOtherText { get; set; }
        public bool? MentalDivergent { get; set; }
        public string MentalDivergentText { get; set; }
        public bool? MentalPerserveration { get; set; }
        public string MentalPerserverationText { get; set; }
        public bool? MentalPerspectives { get; set; }
        public string MentalPerspectivesText { get; set; }
        public bool? MentalTheory { get; set; }
        public string MentalTheoryText { get; set; }
        public bool? MentalFlexible { get; set; }
        public string MentalFlexibleText { get; set; }
        public bool? MentalOther { get; set; }
        public string MentalOtherText { get; set; }
        public string TaskExecutionOther { get; set; }
        [Display(Name = "Task Execution Comments")]
        public string TaskExecutionComments { get; set; }
        public bool? ResponseControl { get; set; }
        public string ResponseControlText { get; set; }
        public bool? ResponseBehaviors { get; set; }
        public string ResponseBehaviorsText { get; set; }
        public bool? ResponseJudgment { get; set; }
        public string ResponseJudgmentText { get; set; }
        public bool? ResponseEmotional { get; set; }
        public string ResponseEmotionalText { get; set; }
        public bool? ResponseSituation { get; set; }
        public string ResponseSituationText { get; set; }
        public bool? ResponseManages { get; set; }
        public string ResponseManagesText { get; set; }
        public bool? ResponseOther { get; set; }
        public string ResponseOtherText { get; set; }
        public bool? TaskPersistance { get; set; }
        public string TaskPersistanceText { get; set; }
        public bool? TaskManagement { get; set; }
        public string TaskManagementText { get; set; }
        public bool? TaskFrustration { get; set; }
        public string TaskFrustrationText { get; set; }
        public bool? TaskCompleting { get; set; }
        public string TaskCompletingText { get; set; }
        public bool? TaskOther { get; set; }
        public string TaskOtherText { get; set; }
        public bool? DeficitRecognize { get; set; }
        public string DeficitRecognizeText { get; set; }
        public bool? DeficitLimitations { get; set; }
        public string DeficitLimitationsText { get; set; }
        public bool? DeficitIntellectual { get; set; }
        public string DeficitIntellectualText { get; set; }
        public bool? DeficitEmerging { get; set; }
        public string DeficitEmergingText { get; set; }
        public bool? DeficitAnticipatory { get; set; }
        public string DeficitAnticipatoryText { get; set; }
        public bool? DeficitOther { get; set; }
        public string DeficitOtherText { get; set; }
        public bool? StrategicStrategies { get; set; }
        public string StrategicStrategiesText { get; set; }
        public bool? StrategicExecute { get; set; }
        public string StrategicExecuteText { get; set; }
        public bool? StrategicRestricted { get; set; }
        public string StrategicRestrictedText { get; set; }
        public bool? StrategicAdjusting { get; set; }
        public string StrategicAdjustingText { get; set; }
        public bool? StrategicResistant { get; set; }
        public string StrategicResistantText { get; set; }
        public bool? StrategicOther { get; set; }
        public string StrategicOtherText { get; set; }
        public bool? MonitoringErrors { get; set; }
        public string MonitoringErrorsText { get; set; }
        public bool? MonitoringDefensive { get; set; }
        public string MonitoringDefensiveText { get; set; }
        public bool? MonitoringAcknowledges { get; set; }
        public string MonitoringAcknowledgesText { get; set; }
        public bool? MonitoringCorrect { get; set; }
        public string MonitoringCorrectText { get; set; }
        public bool? MonitoringSelfCorrect { get; set; }
        public string MonitoringSelfCorrectText { get; set; }
        public bool? MonitoringSelfCorrectsError { get; set; }
        public string MonitoringSelfCorrectsErrorText { get; set; }
        public bool? MonitoringOther { get; set; }
        public string MonitoringOtherText { get; set; }
        public bool? EvaluationOverEstimates { get; set; }
        public string EvaluationOverEstimatesText { get; set; }
        public bool? EvaluationUnderEstimates { get; set; }
        public string EvaluationUnderEstimatesText { get; set; }
        public bool? EvaluationFeedback { get; set; }
        public string EvaluationFeedbackText { get; set; }
        public bool? EvaluationAssessment { get; set; }
        public string EvaluationAssessmentText { get; set; }
        public bool? EvaluationOther { get; set; }
        public string EvaluationOtherText { get; set; }
        public string SelfKnowledgeOther { get; set; }
        [Display(Name = "Self-Knowledge and Regulation Comments")]
        public string SelfKnowledgeComments { get; set; }

        #endregion

        public CognitiveEvaluationDocumentModel()
        {
            #region Orientation
            OrientationOtherText = string.Empty;
            OrientationComments = string.Empty;
            #endregion

            #region Attentional Process
            FocusedOtherText = string.Empty;
            SustainedOtherText = string.Empty;
            AlternatingOtherText = string.Empty;
            DividedTasksList = string.Empty;
            DividedOtherText = string.Empty;
            ChallengesOtherText = string.Empty;
            AttentionalProcessesComments = string.Empty;

            DynamicVariables = new List<DynamicVariableModel>();
            #endregion

            #region Memory Functions
            RemoteOtherText = string.Empty;
            ImmediateOtherText = string.Empty;
            WorkingOtherText = string.Empty;
            EpisodicOtherText = string.Empty;
            ProceduralOtherText = string.Empty;
            SemanticOtherText = string.Empty;
            ProspectiveOtherText = string.Empty;
            MemoryFunctionOther = string.Empty;
            DeficitsOtherText = string.Empty;
            OptimizationsOtherText = string.Empty;
            MemoryFunctionComments = string.Empty;
            #endregion

            #region New Learning Abilities
            CapacityOtherText = string.Empty;
            EfficiencyOtherText = string.Empty;
            EncodingOtherText = string.Empty;
            RetrievalOtherText = string.Empty;
            RecognitionOtherText = string.Empty;
            RetentionOtherText = string.Empty;
            LearningOther = string.Empty;
            OptStrategiesOtherText = string.Empty;
            LearningComments = string.Empty;

            #endregion

            #region Problem Solving
            ReasoningOtherText = string.Empty;
            CreativeOtherText = string.Empty;
            DecisionOtherText = string.Empty;
            CriticalOtherText = string.Empty;
            HighReasoningOtherText = string.Empty;
            ConceptOtherText = string.Empty;
            CompoundedOtherText = string.Empty;
            ProblemSolvingComments = string.Empty;
            #endregion

            #region Executive Functions
            GoalOtherText = string.Empty;
            OrganizationOtherText = string.Empty;
            PlanningOtherText = string.Empty;
            InitiationOtherText = string.Empty;
            MaintenanceOtherText = string.Empty;
            MentalOtherText = string.Empty;
            TaskExecutionOther = string.Empty;
            TaskExecutionComments = string.Empty;
            ResponseOtherText = string.Empty;
            TaskOtherText = string.Empty;
            DeficitOtherText = string.Empty;
            StrategicOtherText = string.Empty;
            MonitoringOtherText = string.Empty;
            EvaluationOtherText = string.Empty;
            SelfKnowledgeOther = string.Empty;
            SelfKnowledgeComments = string.Empty;

            #endregion


        }

        #region Section Visibility Helper Methods

        /// <summary>
        /// Determines if the Orientation section should be visible
        /// </summary>
        public bool ShouldShowOrientationSection()
        {
            return HasOrientationData() || !string.IsNullOrWhiteSpace(OrientationComments);
        }

        /// <summary>
        /// Determines if the Attentional Process section should be visible
        /// </summary>
        public bool ShouldShowAttentionalProcessSection()
        {
            return HasFocusedData() || HasSustainedData() || HasSelectiveData() || 
                   HasAlternatingData() || HasDividedData() || HasDynamicVariablesData() || 
                   HasChallengesData() || !string.IsNullOrWhiteSpace(AttentionalProcessesComments);
        }

        /// <summary>
        /// Determines if the Memory Functions section should be visible
        /// </summary>
        public bool ShouldShowMemoryFunctionsSection()
        {
            return HasRemoteData() || HasImmediateData() || HasWorkingData() || 
                   HasEpisodicData() || HasProceduralData() || HasSemanticData() || 
                   HasProspectiveData() || !string.IsNullOrWhiteSpace(MemoryFunctionOther) ||
                   HasDeficitsData() || HasOptimizationsData() || 
                   !string.IsNullOrWhiteSpace(MemoryFunctionComments);
        }

        /// <summary>
        /// Determines if the New Learning Abilities section should be visible
        /// </summary>
        public bool ShouldShowNewLearningAbilitiesSection()
        {
            return HasCapacityData() || HasEfficiencyData() || HasEncodingData() || 
                   HasRetrievalData() || HasRecognitionData() || HasRetentionData() || 
                   !string.IsNullOrWhiteSpace(LearningOther) || HasLearningOptimizationsData() || 
                   !string.IsNullOrWhiteSpace(LearningComments);
        }

        /// <summary>
        /// Determines if the Problem Solving section should be visible
        /// </summary>
        public bool ShouldShowProblemSolvingSection()
        {
            return HasBasicReasoningData() || HasCreativeThinkingData() || HasDecisionMakingData() || 
                   HasCriticalThinkingData() || HasHighLevelReasoningData() || HasConceptFormationData() || 
                   HasCompoundedByData() || !string.IsNullOrWhiteSpace(ProblemSolvingComments);
        }

        /// <summary>
        /// Determines if the Executive Functions section should be visible
        /// </summary>
        public bool ShouldShowExecutiveFunctionsSection()
        {
            return ShouldShowTaskExecutionSubsection() || ShouldShowSelfKnowledgeSubsection();
        }

        /// <summary>
        /// Determines if the Task Execution subsection should be visible
        /// </summary>
        public bool ShouldShowTaskExecutionSubsection()
        {
            return HasGoalSettingData() || HasOrganizationTasksData() || HasPlanningData() || 
                   HasInitiationData() || HasSetMaintenanceData() || HasMentalFlexibilityData() || 
                   !string.IsNullOrWhiteSpace(TaskExecutionOther) || !string.IsNullOrWhiteSpace(TaskExecutionComments);
        }

        /// <summary>
        /// Determines if the Self-Knowledge and Regulation subsection should be visible
        /// </summary>
        public bool ShouldShowSelfKnowledgeSubsection()
        {
            return HasResponseInhibitionData() || HasTaskPerseveranceData() || HasDeficitAwarenessData() || 
                   HasStrategicBehaviorData() || HasSelfMonitoringData() || HasSelfEvaluationData() || 
                   !string.IsNullOrWhiteSpace(SelfKnowledgeOther) || !string.IsNullOrWhiteSpace(SelfKnowledgeComments);
        }

        #region Private Helper Methods for Data Checking

        private bool HasOrientationData()
        {
            return OrientationAll == true || OrientationSelf == true || OrientationTime == true || 
                   OrientationPlace == true || OrientationSituation == true || OrientationTopographical == true || 
                   OrientationCues == true || OrientationReferences == true || OrientationExternal == true || 
                   OrientationOther == true;
        }

        private bool HasFocusedData()
        {
            return FocusedUnable == true || FocusedToTask == true || FocusedOther == true;
        }

        private bool HasSustainedData()
        {
            return SustainedRedirection == true || SustainedInfrequentRedirection == true || 
                   SustainedRedirectSelf == true || SustainedEndurance == true || SustainedProficient == true || 
                   SustainedOther == true;
        }

        private bool HasSelectiveData()
        {
            return SelectiveProneToDistractions == true || SelectiveMinimalDistractions == true || 
                   SelectiveOther == true;
        }

        private bool HasAlternatingData()
        {
            return AlternatingPoor == true || AlternatingAccurate == true || AlternatingProficient == true || 
                   AlternatingOther == true;
        }

        private bool HasDividedData()
        {
            return DividedOnTasks == true || DividedAccurateInefficient == true || 
                   DividedAccurateEfficient == true || DividedOther == true;
        }

        private bool HasDynamicVariablesData()
        {
            return InfluencedNone == true || (DynamicVariables?.Any() == true);
        }

        private bool HasChallengesData()
        {
            return ChallengesDeficiencies == true || ChallengesMemory == true || ChallengesProcessing == true || 
                   ChallengesExternal == true || ChallengesComplexity == true || ChallengesOther == true;
        }

        private bool HasRemoteData()
        {
            return RemoteConfused == true || RemoteConfabulation == true || RemoteIntactRecall == true || 
                   RemoteOther == true;
        }

        private bool HasImmediateData()
        {
            return ImmediateDeficient == true || ImmediateSufficient == true || ImmediateOther == true;
        }

        private bool HasWorkingData()
        {
            return WorkingDifficulty == true || WorkingChallenges == true || WorkingVulnerable == true || 
                   WorkingCapacity == true || WorkingOther == true;
        }

        private bool HasEpisodicData()
        {
            return EpisodicAmnesia == true || EpisodicPoorEvents == true || EpisodicPoorRecall == true || 
                   EpisodicIntactEvents == true || EpisodicIntactRecall == true || EpisodicOther == true;
        }

        private bool HasProceduralData()
        {
            return ProceduralRequiresCues == true || ProceduralWellPreserved == true || ProceduralOther == true;
        }

        private bool HasSemanticData()
        {
            return SemanticReduced == true || SemanticIntact == true || SemanticOther == true;
        }

        private bool HasProspectiveData()
        {
            return ProspectiveCompounded == true || ProspectiveLacksStrategies == true || 
                   ProspectiveStrength == true || ProspectiveOther == true;
        }

        private bool HasDeficitsData()
        {
            return DeficitsLimitations == true || DeficitsDeficiencies == true || DeficitsOther == true;
        }

        private bool HasOptimizationsData()
        {
            return OptimizationsInput == true || OptimizationsVerbal == true || OptimizationsVisual == true || 
                   OptimizationsImposedStrategies == true || OptimizationsBasicStrategy == true || 
                   OptimizationsOther == true;
        }

        private bool HasCapacityData()
        {
            return CapacityRestricted == true || CapacitySufficient == true || CapacityOther == true;
        }

        private bool HasEfficiencyData()
        {
            return EfficiencyExposures == true || EfficiencyLimits == true || EfficiencyProficient == true || 
                   EfficiencyOther == true;
        }

        private bool HasEncodingData()
        {
            return EncodingLimitations == true || EncodingDeficiencies == true || EncodingFunctions == true || 
                   EncodingExposures == true || EncodingEffects == true || EncodingInefficient == true || 
                   EncodingFunctional == true || EncodingOther == true;
        }

        private bool HasRetrievalData()
        {
            return RetrievalCues == true || RetrievalConfabulation == true || RetrievalInterference == true || 
                   RetrievalIntact == true || RetrievalOther == true;
        }

        private bool HasRecognitionData()
        {
            return RecognitionFalsePositive == true || RecognitionSuperior == true || 
                   RecognitionEquivalent == true || RecognitionIntact == true || RecognitionOther == true;
        }

        private bool HasRetentionData()
        {
            return RetentionForgetting == true || RetentionRecall == true || RetentionReasonable == true || 
                   RetentionOther == true;
        }

        private bool HasLearningOptimizationsData()
        {
            return OptStrategiesEffects == true || OptStrategiesOptimized == true || OptStrategiesVerbal == true || 
                   OptStrategiesVisual == true || OptStrategiesResponds == true || OptStrategiesBasic == true || 
                   OptStrategiesHigherLevel == true || OptStrategiesOther == true;
        }

        private bool HasBasicReasoningData()
        {
            return ReasoningThinking == true || ReasoningCategorization == true || ReasoningSequencing == true || 
                   ReasoningIntact == true || ReasoningOther == true;
        }

        private bool HasCreativeThinkingData()
        {
            return CreativeConcrete == true || CreativeHypotheses == true || CreativeNoDeficits == true || 
                   CreativeOther == true;
        }

        private bool HasDecisionMakingData()
        {
            return DecisionSolutions == true || DecisionJudgment == true || DecisionReasonable == true || 
                   DecisionOther == true;
        }

        private bool HasCriticalThinkingData()
        {
            return CriticalHypothesis == true || CriticalReasoning == true || CriticalStrongSkills == true || 
                   CriticalOther == true;
        }

        private bool HasHighLevelReasoningData()
        {
            return HighReasoningDeduction == true || HighReasoningImpaired == true || HighReasoningVerbal == true || 
                   HighReasoningVisual == true || HighReasoningIntact == true || HighReasoningOther == true;
        }

        private bool HasConceptFormationData()
        {
            return ConceptRelationships == true || ConceptEfficient == true || ConceptOther == true;
        }

        private bool HasCompoundedByData()
        {
            return CompoundedLimitations == true || CompoundedDeficiencies == true || CompoundedDysfunction == true || 
                   CompoundedMental == true || CompoundedDisorganization == true || CompoundedOther == true;
        }

        private bool HasGoalSettingData()
        {
            return GoalUnrealistic == true || GoalResources == true || GoalRealistic == true || GoalOther == true;
        }

        private bool HasOrganizationTasksData()
        {
            return OrganizationTasks == true || OrganizationSequencing == true || OrganizationUnfamiliar == true || 
                   OrganizationOther == true;
        }

        private bool HasPlanningData()
        {
            return PlanningEstimation == true || PlanningTimeManagement == true || PlanningPoorPrioritization == true || 
                   PlanningPrioritization == true || PlanningManagesTime == true || PlanningOther == true;
        }

        private bool HasInitiationData()
        {
            return InitiationStarted == true || InitiationProcrastinates == true || InitiationSelfCare == true || 
                   InitiationFamiliarTasks == true || InitiationOther == true;
        }

        private bool HasSetMaintenanceData()
        {
            return MaintenanceChallenges == true || MaintenanceDifficulty == true || MaintenanceRestricted == true || 
                   MaintenancePerseveration == true || MaintenanceOther == true;
        }

        private bool HasMentalFlexibilityData()
        {
            return MentalDivergent == true || MentalPerserveration == true || MentalPerspectives == true || 
                   MentalTheory == true || MentalFlexible == true || MentalOther == true;
        }

        private bool HasResponseInhibitionData()
        {
            return ResponseControl == true || ResponseBehaviors == true || ResponseJudgment == true || 
                   ResponseEmotional == true || ResponseSituation == true || ResponseManages == true || 
                   ResponseOther == true;
        }

        private bool HasTaskPerseveranceData()
        {
            return TaskPersistance == true || TaskManagement == true || TaskFrustration == true || 
                   TaskCompleting == true || TaskOther == true;
        }

        private bool HasDeficitAwarenessData()
        {
            return DeficitRecognize == true || DeficitLimitations == true || DeficitIntellectual == true || 
                   DeficitEmerging == true || DeficitAnticipatory == true || DeficitOther == true;
        }

        private bool HasStrategicBehaviorData()
        {
            return StrategicStrategies == true || StrategicExecute == true || StrategicRestricted == true || 
                   StrategicAdjusting == true || StrategicResistant == true || StrategicOther == true;
        }

        private bool HasSelfMonitoringData()
        {
            return MonitoringErrors == true || MonitoringDefensive == true || MonitoringAcknowledges == true || 
                   MonitoringCorrect == true || MonitoringSelfCorrect == true || MonitoringSelfCorrectsError == true || 
                   MonitoringOther == true;
        }

        private bool HasSelfEvaluationData()
        {
            return EvaluationOverEstimates == true || EvaluationUnderEstimates == true || EvaluationFeedback == true || 
                   EvaluationAssessment == true || EvaluationOther == true;
        }

        #endregion

        #region Version-Specific Logic

        // Helper methods to get the correct property based on version
        public bool? GetDeficitLimitationsValue()
        {
            return Version == 1 ? DeficitLimitations : DeficitsLimitations;
        }

        public string GetDeficitLimitationsText()
        {
            return Version == 1 ? DeficitLimitationsText : DeficitsLimitationsText;
        }

        #endregion

        #endregion
    }


    public class DynamicVariableModel
    {
        public int? DynamicVariableId { get; set; }
        public int? ParentInstanceId { get; set; }
        public string DynamicVariableName { get; set; }
        public int? DynamicVariableCode { get; set; }
    }

}
