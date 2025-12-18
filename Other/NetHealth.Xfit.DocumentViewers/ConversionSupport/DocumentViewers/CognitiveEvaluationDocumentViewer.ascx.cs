using System;
using System.Linq;
using System.Text;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_CognitiveEvaluationDocumentViewer : DocumentViewer<CognitiveEvaluationDocument>
{

    #region overrides

    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        lblOrientedTo.Text = Formatting.CheckboxAnswers(
            Document.OrientationSelf, Document.OrientationSelfText,
            Document.OrientationTime, Document.OrientationTimeText,
            Document.OrientationPlace, Document.OrientationPlaceText,
            Document.OrientationSituation, Document.OrientationSituationText,
            Document.OrientationTopographical, Document.OrientationTopographicalText,
            Document.OrientationCues, Document.OrientationCuesText,
            Document.OrientationReferences, Document.OrientationReferencesText,
            Document.OrientationExternal, Document.OrientationExternalText,
            Document.OrientationOther, Document.OrientationOtherText.Sanitize()
            );

        lblOrientationComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.OrientationComments).Sanitize();

        lblFocused.Text = Formatting.CheckboxAnswers(
            Document.FocusedUnable, Document.FocusedUnableText,
            Document.FocusedToTask, Document.FocusedToTaskText,
            Document.FocusedOther, Document.FocusedOtherText.Sanitize()
            );

        lblSustained.Text = Formatting.CheckboxAnswers(
            Document.SustainedRedirection, Document.SustainedRedirectionText,
            Document.SustainedInfrequentRedirection, Document.SustainedInfrequentRedirectionText,
            Document.SustainedRedirectSelf, Document.SustainedRedirectSelfText,
            Document.SustainedEndurance, Document.SustainedEnduranceText,
            Document.SustainedProficient, Document.SustainedProficientText,
            Document.SustainedOther, Document.SustainedOtherText.Sanitize()
            );

        var distractions = string.Empty;
        if (Document.SelectiveProneToDistractions == true &&
            (Document.SelectiveProneVisual == true ||
             Document.SelectiveProneAuditory == true ||
             Document.SelectiveProneInternal == true ||
             Document.SelectiveProneOther == true))
        {
            distractions = ": " +  Formatting.CheckboxAnswers(Document.SelectiveProneVisual, Document.SelectiveProneVisualText,
                Document.SelectiveProneAuditory, Document.SelectiveProneAuditoryText,
                Document.SelectiveProneInternal, Document.SelectiveProneInternalText,
                Document.SelectiveProneOther, Document.SelectiveProneOtherText.Sanitize());
        }
        lblSelective.Text = Formatting.CheckboxAnswers(
            Document.SelectiveProneToDistractions, Document.SelectiveProneToDistractionsText + distractions,
            Document.SelectiveMinimalDistractions, Document.SelectiveMinimalDistractionsText,
            Document.SelectiveOther, Document.SelectiveOtherText.Sanitize()
            );

        lblAlternating.Text = Formatting.CheckboxAnswers(
            Document.AlternatingPoor, Document.AlternatingPoorText,
            Document.AlternatingAccurate, Document.AlternatingAccurateText,
            Document.AlternatingProficient, Document.AlternatingProficientText,
            Document.AlternatingOther, Document.AlternatingOtherText.Sanitize()
            );

        var dividedTasksList = string.Empty;
        if (Document.DividedOnTasks == true && Document.DividedTasksList.HasValue())
        {
            dividedTasksList = ": " + Document.DividedTasksList.Sanitize();
        }
        lblDivided.Text = Formatting.CheckboxAnswers(
            Document.DividedOnTasks, Document.DividedOnTasksText + dividedTasksList,
            Document.DividedAccurateInefficient, Document.DividedAccurateInefficientText,
            Document.DividedAccurateEfficient, Document.DividedAccurateEfficientText,
            Document.DividedOther, Document.DividedOtherText.Sanitize()
            );

        if (Document.InfluencedNone == true)
            lblDynamicVariables.Text = Formatting.CheckboxAnswers(Document.InfluencedNone, "None");
        else if (Document.DynamicVariables.Any())
            lblDynamicVariables.Text = String.Join(", ", Document.DynamicVariables.Select(f => f.DynamicVariableName));

        lblChallenges.Text = Formatting.CheckboxAnswers(
            Document.ChallengesDeficiencies, Document.ChallengesDeficienciesText,
            Document.ChallengesMemory, Document.ChallengesMemoryText,
            Document.ChallengesProcessing, Document.ChallengesProcessingText,
            Document.ChallengesExternal, Document.ChallengesExternalText,
            Document.ChallengesComplexity, Document.ChallengesComplexityText,
            Document.ChallengesOther, Document.ChallengesOtherText.Sanitize()
            );
        lblAttentionalProcessesComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.AttentionalProcessesComments).Sanitize();

        lblRemote.Text = Formatting.CheckboxAnswers(
            Document.RemoteConfused, Document.RemoteConfusedText,
            Document.RemoteConfabulation, Document.RemoteConfabulationText,
            Document.RemoteIntactRecall, Document.RemoteIntactRecallText,
            Document.RemoteOther, Document.RemoteOtherText.Sanitize()
            );
        lblImmediate.Text = Formatting.CheckboxAnswers(
            Document.ImmediateDeficient, Document.ImmediateDeficientText,
            Document.ImmediateSufficient, Document.ImmediateSufficientText,
            Document.ImmediateOther, Document.ImmediateOtherText.Sanitize()
            );
        lblWorking.Text = Formatting.CheckboxAnswers(
            Document.WorkingDifficulty, Document.WorkingDifficultyText,
            Document.WorkingChallenges, Document.WorkingChallengesText,
            Document.WorkingVulnerable, Document.WorkingVulnerableText,
            Document.WorkingCapacity, Document.WorkingCapacityText,
            Document.WorkingOther, Document.WorkingOtherText.Sanitize()
            );
        lblEpisodic.Text = Formatting.CheckboxAnswers(
            Document.EpisodicAmnesia, Document.EpisodicAmnesiaText,
            Document.EpisodicPoorEvents, Document.EpisodicPoorEventsText,
            Document.EpisodicPoorRecall, Document.EpisodicPoorRecallText,
            Document.EpisodicIntactEvents, Document.EpisodicIntactEventsText,
            Document.EpisodicIntactRecall, Document.EpisodicIntactRecallText,
            Document.EpisodicOther, Document.EpisodicOtherText.Sanitize()
            );
        lblProcedural.Text = Formatting.CheckboxAnswers(
            Document.ProceduralRequiresCues, Document.ProceduralRequiresCuesText,
            Document.ProceduralWellPreserved, Document.ProceduralWellPreservedText,
            Document.ProceduralOther, Document.ProceduralOtherText.Sanitize()
            );
        lblSemantic.Text = Formatting.CheckboxAnswers(
            Document.SemanticReduced, Document.SemanticReducedText,
            Document.SemanticIntact, Document.SemanticIntactText,
            Document.SemanticOther, Document.SemanticOtherText.Sanitize()
            );
        lblProspective.Text = Formatting.CheckboxAnswers(
            Document.ProspectiveCompounded, Document.ProspectiveCompoundedText,
            Document.ProspectiveLacksStrategies, Document.ProspectiveLacksStrategiesText,
            Document.ProspectiveStrength, Document.ProspectiveStrengthText,
            Document.ProspectiveOther, Document.ProspectiveOtherText.Sanitize()
            );
        lblMemoryFunctionsOther.Text = Document.MemoryFunctionOther;
        lblDeficitscompoundedby.Text = Formatting.CheckboxAnswers(
            Document.Version == 1 ? Document.DeficitLimitations : Document.DeficitsLimitations, Document.DeficitsLimitationsText,
            Document.DeficitsDeficiencies, Document.DeficitsDeficienciesText,
            Document.DeficitsOther, Document.DeficitsOtherText.Sanitize()
            );
        lblOptimizations.Text = Formatting.CheckboxAnswers(
            Document.OptimizationsInput, Document.OptimizationsInputText,
            Document.OptimizationsVerbal, Document.OptimizationsVerbalText,
            Document.OptimizationsVisual, Document.OptimizationsVisualText,
            Document.OptimizationsImposedStrategies, Document.OptimizationsImposedStrategiesText,
            Document.OptimizationsBasicStrategy, Document.OptimizationsBasicStrategyText,
            Document.OptimizationsOther, Document.OptimizationsOtherText.Sanitize()
            );
        lblMemoryFunctionComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.MemoryFunctionComments).Sanitize();

        lblCapacity.Text = Formatting.CheckboxAnswers(
            Document.CapacityRestricted, Document.CapacityRestrictedText,
            Document.CapacitySufficient, Document.CapacitySufficientText,
            Document.CapacityOther, Document.CapacityOtherText.Sanitize()
            );
        lblEfficiency.Text = Formatting.CheckboxAnswers(
            Document.EfficiencyExposures, Document.EfficiencyExposuresText,
            Document.EfficiencyLimits, Document.EfficiencyLimitsText,
            Document.EfficiencyProficient, Document.EfficiencyProficientText,
            Document.EfficiencyOther, Document.EfficiencyOtherText.Sanitize()
            );
        
        lblEncoding.Text = Formatting.CheckboxAnswers(
            Document.EncodingLimitations, Document.EncodingLimitationsText,
            Document.EncodingDeficiencies, Document.EncodingDeficienciesText,
            Document.EncodingFunctions, string.Format("{0}{1}", Document.EncodingFunctionsText, GetAdditionalEncodingFunctions()),
            Document.EncodingExposures, Document.EncodingExposuresText,
            Document.EncodingEffects, Document.EncodingEffectsText,
            Document.EncodingInefficient, Document.EncodingInefficientText,
            Document.EncodingFunctional, Document.EncodingFunctionalText,
            Document.EncodingOther, Document.EncodingOtherText.Sanitize()
            );
        lblRetrieval.Text = Formatting.CheckboxAnswers(
            Document.RetrievalCues, Document.RetrievalCuesText,
            Document.RetrievalConfabulation, Document.RetrievalConfabulationText,
            Document.RetrievalInterference, Document.RetrievalInterferenceText,
            Document.RetrievalIntact, Document.RetrievalIntactText,
            Document.RetrievalOther, Document.RetrievalOtherText.Sanitize()
            );
        lblRecognition.Text = Formatting.CheckboxAnswers(
            Document.RecognitionFalsePositive, Document.RecognitionFalsePositiveText,
            Document.RecognitionSuperior, Document.RecognitionSuperiorText,
            Document.RecognitionEquivalent, Document.RecognitionEquivalentText,
            Document.RecognitionIntact, Document.RecognitionIntactText,
            Document.RecognitionOther, Document.RecognitionOtherText.Sanitize()
            );
        lblRetention.Text = Formatting.CheckboxAnswers(
            Document.RetentionForgetting, Document.RetentionForgettingText,
            Document.RetentionRecall, Document.RetentionRecallText,
            Document.RetentionReasonable, Document.RetentionReasonableText,
            Document.RetentionOther, Document.RetentionOtherText.Sanitize()
            );
        lblLearningOther.Text = Document.LearningOther;
        lblLearningOptimizations.Text = Formatting.CheckboxAnswers(
            Document.OptStrategiesEffects, Document.OptStrategiesEffectsText,
            Document.OptStrategiesOptimized, Document.OptStrategiesOptimizedText,
            Document.OptStrategiesVerbal, Document.OptStrategiesVerbalText,
            Document.OptStrategiesVisual, Document.OptStrategiesVisualText,
            Document.OptStrategiesResponds, Document.OptStrategiesRespondsText,
            Document.OptStrategiesBasic, Document.OptStrategiesBasicText,
            Document.OptStrategiesHigherLevel, Document.OptStrategiesHigherLevelText,
            Document.OptStrategiesOther, Document.OptStrategiesOtherText.Sanitize()
            );
        lblNewLearningAbilitiesComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.LearningComments).Sanitize();


        lblBasicReasoning.Text = Formatting.CheckboxAnswers(
            Document.ReasoningThinking, Document.ReasoningThinkingText,
            Document.ReasoningCategorization, Document.ReasoningCategorizationText,
            Document.ReasoningSequencing, Document.ReasoningSequencingText,
            Document.RecognitionIntact, Document.RecognitionIntactText,
            Document.ReasoningOther, Document.ReasoningOtherText.Sanitize()
            );
        lblCreativeThinking.Text = Formatting.CheckboxAnswers(
            Document.CreativeConcrete, Document.CreativeConcreteText,
            Document.CreativeHypotheses, Document.CreativeHypothesesText,
            Document.CreativeNoDeficits, Document.CreativeNoDeficitsText,
            Document.CreativeOther, Document.CreativeOtherText.Sanitize()
            );
        lblDecisionMaking.Text = Formatting.CheckboxAnswers(
            Document.DecisionSolutions, Document.DecisionSolutionsText,
            Document.DecisionJudgment, Document.DecisionJudgmentText,
            Document.DecisionReasonable, Document.DecisionReasonableText,
            Document.DecisionOther, Document.DecisionOtherText.Sanitize()
            );
        lblCriticalThinking.Text = Formatting.CheckboxAnswers(
            Document.CriticalHypothesis, Document.CriticalHypothesisText,
            Document.CriticalReasoning, Document.CriticalReasoningText,
            Document.CriticalStrongSkills, Document.CriticalStrongSkillsText,
            Document.CriticalOther, Document.CriticalOtherText.Sanitize()
            );
        lblHighLevelReasoningProcesses.Text = Formatting.CheckboxAnswers(
            Document.HighReasoningDeduction, Document.HighReasoningDeductionText,
            Document.HighReasoningImpaired, Document.HighReasoningImpairedText,
            Document.HighReasoningVerbal, Document.HighReasoningVerbalText,
            Document.HighReasoningVisual, Document.HighReasoningVisualText,
            Document.HighReasoningIntact, Document.HighReasoningIntactText,
            Document.HighReasoningOther, Document.HighReasoningOtherText.Sanitize()
            );
        lblConceptFormation.Text = Formatting.CheckboxAnswers(
            Document.ConceptRelationships, Document.ConceptRelationshipsText,
            Document.ConceptEfficient, Document.ConceptEfficientText,
            Document.ConceptOther, Document.ConceptOtherText.Sanitize()
            );
        lblCompoundedby.Text = Formatting.CheckboxAnswers(
            Document.CompoundedLimitations, Document.CompoundedLimitationsText,
            Document.CompoundedDeficiencies, Document.CompoundedDeficienciesText,
            Document.CompoundedDysfunction, Document.CompoundedDysfunctionText,
            Document.CompoundedMental, Document.CompoundedMentalText,
            Document.CompoundedDisorganization, Document.CompoundedDisorganizationText,
            Document.CompoundedOther, Document.CompoundedOtherText.Sanitize()
            );
        lblProblemSolvingComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ProblemSolvingComments).Sanitize();

        lblGoalSetting.Text = Formatting.CheckboxAnswers(
            Document.GoalUnrealistic, Document.GoalUnrealisticText,
            Document.GoalResources, Document.GoalResourcesText,
            Document.GoalRealistic, Document.GoalRealisticText,
            Document.GoalOther, Document.GoalOtherText.Sanitize()
            );
        lblOrganization.Text = Formatting.CheckboxAnswers(
            Document.OrganizationTasks, Document.OrganizationTasksText,
            Document.OrganizationSequencing, Document.OrganizationSequencingText,
            Document.OrganizationUnfamiliar, Document.OrganizationUnfamiliarText,
            Document.OrganizationOther, Document.OrganizationOtherText.Sanitize()
            );
        lblPlanning.Text = Formatting.CheckboxAnswers(
            Document.PlanningEstimation, Document.PlanningEstimationText,
            Document.PlanningTimeManagement, Document.PlanningTimeManagementText,
            Document.PlanningPoorPrioritization, Document.PlanningPoorPrioritizationText,
            Document.PlanningPrioritization, Document.PlanningPrioritizationText,
            Document.PlanningManagesTime, Document.PlanningManagesTimeText,
            Document.PlanningOther, Document.PlanningOtherText.Sanitize()
            );
        lblInitiation.Text = Formatting.CheckboxAnswers(
            Document.InitiationStarted, Document.InitiationStartedText,
            Document.InitiationProcrastinates, Document.InitiationProcrastinatesText,
            Document.InitiationSelfCare, Document.InitiationSelfCareText,
            Document.InitiationFamiliarTasks, Document.InitiationFamiliarTasksText,
            Document.InitiationOther, Document.InitiationOtherText.Sanitize()
            );
        lblSetMaintenance.Text = Formatting.CheckboxAnswers(
            Document.MaintenanceChallenges, Document.MaintenanceChallengesText,
            Document.MaintenanceDifficulty, Document.MaintenanceDifficultyText,
            Document.MaintenanceRestricted, Document.MaintenanceRestrictedText,
            Document.MaintenancePerseveration, Document.MaintenancePerseverationText,
            Document.MaintenanceEstablishesSet, Document.MaintenanceEstablishesSetText,
            Document.MaintenanceMaintainsSet, Document.MaintenanceMaintainsSetText,
            Document.MaintenanceShiftsSet, Document.MaintenanceShiftsSetText,
            Document.MaintenanceOther, Document.MaintenanceOtherText.Sanitize()
            );
        lblMentalFlexibility.Text = Formatting.CheckboxAnswers(
            Document.MentalDivergent, Document.MentalDivergentText,
            Document.MentalPerserveration, Document.MentalPerserverationText,
            Document.MentalPerspectives, Document.MentalPerspectivesText,
            Document.MentalTheory, Document.MentalTheoryText,
            Document.MentalFlexible, Document.MentalFlexibleText,
            Document.MentalOther, Document.MentalOtherText.Sanitize()
            );
        lblTaskExecutionOther.Text = Formatting.ReplaceLineBreaksForHTML(Document.TaskExecutionOther).Sanitize();
        lblTaskExecutionComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.TaskExecutionComments).Sanitize();

        lblResponseInhibition.Text = Formatting.CheckboxAnswers(
            Document.ResponseControl, Document.ResponseControlText,
            Document.ResponseBehaviors, Document.ResponseBehaviorsText,
            Document.ResponseJudgment, Document.ResponseJudgmentText,
            Document.ResponseEmotional, Document.ResponseEmotionalText,
            Document.ResponseSituation, Document.ResponseSituationText,
            Document.ResponseManages, Document.ResponseManagesText,
            Document.ResponseOther, Document.ResponseOtherText.Sanitize()
            );
        lblTaskPerseverance.Text = Formatting.CheckboxAnswers(
            Document.TaskPersistance, Document.TaskPersistanceText,
            Document.TaskFrustration, Document.TaskFrustrationText,
            Document.TaskManagement, Document.TaskManagementText,
            Document.TaskCompleting, Document.TaskCompletingText,
            Document.TaskOther, Document.TaskOtherText.Sanitize()
            );
        lblDeficitAwareness.Text = Formatting.CheckboxAnswers(
            Document.DeficitRecognize, Document.DeficitRecognizeText,
            Document.Version == 1 ? Document.DeficitsLimitations : Document.DeficitLimitations, Document.DeficitLimitationsText,
            Document.DeficitIntellectual, Document.DeficitIntellectualText,
            Document.DeficitEmerging, Document.DeficitEmergingText,
            Document.DeficitAnticipatory, Document.DeficitAnticipatoryText,
            Document.DeficitOther, Document.DeficitOtherText.Sanitize()
            );
        lblStrategicBehavior.Text = Formatting.CheckboxAnswers(
            Document.StrategicStrategies, Document.StrategicStrategiesText,
            Document.StrategicExecute, Document.StrategicExecuteText,
            Document.StrategicRestricted, Document.StrategicRestrictedText,
            Document.StrategicAdjusting, Document.StrategicAdjustingText,
            Document.StrategicResistant, Document.StrategicResistantText,
            Document.StrategicOther, Document.StrategicOtherText.Sanitize()
            );
        lblSelfMonitoring.Text = Formatting.CheckboxAnswers(
            Document.MonitoringErrors, Document.MonitoringErrorsText,
            Document.MonitoringDefensive, Document.MonitoringDefensiveText,
            Document.MonitoringAcknowledges, Document.MonitoringAcknowledgesText,
            Document.MonitoringCorrect, Document.MonitoringCorrectText,
            Document.MonitoringSelfCorrect, Document.MonitoringSelfCorrectText,
            Document.MonitoringSelfCorrectsError, Document.MonitoringSelfCorrectsErrorText,
            Document.MonitoringOther, Document.MonitoringOtherText.Sanitize()
            );
        lblSelfEvaluation.Text = Formatting.CheckboxAnswers(
            Document.EvaluationOverEstimates, Document.EvaluationOverEstimatesText,
            Document.EvaluationUnderEstimates, Document.EvaluationUnderEstimatesText,
            Document.EvaluationFeedback, Document.EvaluationFeedbackText,
            Document.EvaluationAssessment, Document.EvaluationAssessmentText,
            Document.EvaluationOther, Document.EvaluationOtherText.Sanitize()
            );
        lblSelfKnowledgeOther.Text = Formatting.ReplaceLineBreaksForHTML(Document.SelfKnowledgeOther).Sanitize();
        lblSelfKnowledgeComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SelfKnowledgeComments).Sanitize();

    }

    private void HideAnswers()
    {
        trOrientedTo.Visible = lblOrientedTo.Text.HasValue();
        trOrientationComments.Visible = lblOrientationComments.Text.HasValue();
        trOrientationSection.Visible =
            trOrientedTo.Visible ||
            trOrientationComments.Visible;

        trFocused.Visible = lblFocused.Text.HasValue();
        trSustained.Visible = lblSustained.Text.HasValue();
        trSelective.Visible = lblSelective.Text.HasValue();
        trAlternating.Visible = lblAlternating.Text.HasValue();
        trDivided.Visible = lblDivided.Text.HasValue();
        trDynamicVariables.Visible = lblDynamicVariables.Text.HasValue();
        trChallenges.Visible = lblChallenges.Text.HasValue();
        trAttentionalProcessesComments.Visible = lblAttentionalProcessesComments.Text.HasValue();
        trAttentionalProcessSection.Visible =
            trFocused.Visible ||
            trSustained.Visible ||
            trSelective.Visible ||
            trAlternating.Visible ||
            trDivided.Visible ||
            trDynamicVariables.Visible ||
            trChallenges.Visible ||
            trAttentionalProcessesComments.Visible;

        trRemote.Visible = lblRemote.Text.HasValue();
        trImmediate.Visible = lblImmediate.Text.HasValue();
        trWorking.Visible = lblWorking.Text.HasValue();
        trEpisodic.Visible = lblEpisodic.Text.HasValue();
        trProcedural.Visible = lblProcedural.Text.HasValue();
        trSemantic.Visible = lblSemantic.Text.HasValue();
        trProspective.Visible = lblProspective.Text.HasValue();
        trMemoryFunctionsOther.Visible = lblMemoryFunctionsOther.Text.HasValue();
        trDeficitscompoundedby.Visible = lblDeficitscompoundedby.Text.HasValue();
        trOptimizations.Visible = lblOptimizations.Text.HasValue();
        trMemoryFunctionComments.Visible = lblMemoryFunctionComments.Text.HasValue();
        trMemoryFunctionsSection.Visible =
            trRemote.Visible ||
            trImmediate.Visible ||
            trWorking.Visible ||
            trEpisodic.Visible ||
            trProcedural.Visible ||
            trSemantic.Visible ||
            trProspective.Visible ||
            trMemoryFunctionsOther.Visible ||
            trDeficitscompoundedby.Visible ||
            trOptimizations.Visible ||
            trMemoryFunctionComments.Visible;

        trCapacity.Visible = lblCapacity.Text.HasValue();
        trEfficiency.Visible = lblEfficiency.Text.HasValue();
        trEncoding.Visible = lblEncoding.Text.HasValue();
        trRetrieval.Visible = lblRetrieval.Text.HasValue();
        trRecognition.Visible = lblRecognition.Text.HasValue();
        trRetention.Visible = lblRetention.Text.HasValue();
        trLearningOther.Visible = lblLearningOther.Text.HasValue();
        trLearningOptimizations.Visible = lblLearningOptimizations.Text.HasValue();
        trNewLearningAbilitiesComments.Visible = lblNewLearningAbilitiesComments.Text.HasValue();
        trLearningAbilitiesSection.Visible =
            trCapacity.Visible ||
            trEfficiency.Visible ||
            trEncoding.Visible ||
            trRetrieval.Visible ||
            trRecognition.Visible ||
            trRetention.Visible ||
            trLearningOther.Visible ||
            trLearningOptimizations.Visible ||
            trNewLearningAbilitiesComments.Visible;

        trBasicReasoning.Visible = lblBasicReasoning.Text.HasValue();
        trCreativeThinking.Visible = lblCreativeThinking.Text.HasValue();
        trDecisionMaking.Visible = lblDecisionMaking.Text.HasValue();
        trCriticalThinking.Visible = lblCriticalThinking.Text.HasValue();
        trHighLevelReasoningProcesses.Visible = lblHighLevelReasoningProcesses.Text.HasValue();
        trConceptFormation.Visible = lblConceptFormation.Text.HasValue();
        trCompoundedby.Visible = lblCompoundedby.Text.HasValue();
        trProblemSolvingComments.Visible = lblProblemSolvingComments.Text.HasValue();
        trProblemSolvingSection.Visible =
            trBasicReasoning.Visible ||
            trCreativeThinking.Visible ||
            trDecisionMaking.Visible ||
            trCriticalThinking.Visible ||
            trHighLevelReasoningProcesses.Visible ||
            trConceptFormation.Visible ||
            trCompoundedby.Visible ||
            trProblemSolvingComments.Visible;

        trGoalSetting.Visible = lblGoalSetting.Text.HasValue();
        trOrganization.Visible = lblOrganization.Text.HasValue();
        trPlanning.Visible = lblPlanning.Text.HasValue();
        trInitiation.Visible = lblInitiation.Text.HasValue();
        trSetMaintenance.Visible = lblSetMaintenance.Text.HasValue();
        trMentalFlexibility.Visible = lblMentalFlexibility.Text.HasValue();
        trTaskExecutionOther.Visible = lblTaskExecutionOther.Text.HasValue();
        trTaskExecutionComments.Visible = lblTaskExecutionComments.Text.HasValue();
        trTaskExecution.Visible =
            trGoalSetting.Visible ||
            trOrganization.Visible ||
            trPlanning.Visible ||
            trInitiation.Visible ||
            trSetMaintenance.Visible ||
            trMentalFlexibility.Visible ||
            trTaskExecutionOther.Visible ||
            trTaskExecutionComments.Visible;

        trResponseInhibition.Visible = lblResponseInhibition.Text.HasValue();
        trTaskPerseverance.Visible = lblTaskPerseverance.Text.HasValue();
        trDeficitAwareness.Visible = lblDeficitAwareness.Text.HasValue();
        trStrategicBehavior.Visible = lblStrategicBehavior.Text.HasValue();
        trSelfMonitoring.Visible = lblSelfMonitoring.Text.HasValue();
        trSelfEvaluation.Visible = lblSelfEvaluation.Text.HasValue();
        trSelfKnowledgeOther.Visible = lblSelfKnowledgeOther.Text.HasValue();
        trSelfKnowledgeComments.Visible = lblSelfKnowledgeComments.Text.HasValue();
        trSelfKnowledgeSection.Visible =
            trResponseInhibition.Visible ||
            trTaskPerseverance.Visible ||
            trDeficitAwareness.Visible ||
            trStrategicBehavior.Visible ||
            trSelfMonitoring.Visible ||
            trSelfEvaluation.Visible ||
            trSelfKnowledgeOther.Visible ||
            trSelfKnowledgeComments.Visible;

        trExecutiveFunctionsSection.Visible =
            trTaskExecution.Visible ||
            trSelfKnowledgeSection.Visible;
    }

    private string GetAdditionalEncodingFunctions()
    {
        var encodingFunctionsAdditional = new StringBuilder();
        if (Document.EncodingFunctions == true &&
            (Document.EncodingFunctionsOrganization == true || Document.EncodingFunctionsStrategy == true))
        {
            encodingFunctionsAdditional.Append(" (");
            if (Document.EncodingFunctionsOrganization == true)
            {
                encodingFunctionsAdditional.Append(Document.EncodingFunctionsOrganizationText);
            }
            if (Document.EncodingFunctionsStrategy == true)
            {
                encodingFunctionsAdditional.AppendFormat("{0}{1}",
                    Document.EncodingFunctionsOrganization == true
                        ? ", "
                        : null, Document.EncodingFunctionsStrategyText);
            }
            encodingFunctionsAdditional.Append(")");
        }

        return encodingFunctionsAdditional.ToString();
    }

    #endregion
}