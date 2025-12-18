using System.Text;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_AdultLanguageEvaluationDocumentViewer : DocumentViewer<AdultLanguageEvaluationDocument>
{
    public override void RenderViewer()
    {
        BindLabels();
    }

    private void BindLabels()
    {
        #region Expressive Language

        #region Verbal Expression

        var sbVerbalRepetition = new StringBuilder();

        if (Document.VerbalRepetitionEcholalic)
            sbVerbalRepetition.Append("Echolalic, ");
        if (Document.VerbalRepetitionUnableToRepeat)
            sbVerbalRepetition.Append("Unable to Repeat, ");
        if (Document.VerbalRepetitionAbleToRepeat)
            sbVerbalRepetition.Append("Able to Repeat, ");
        if (Document.VerbalRepetitionOther)
        {
            sbVerbalRepetition.Append(
                Document.VerbalRepetitionOtherText.HasValue()
                    ? Document.VerbalRepetitionOtherText.Sanitize()
                    : "Other");
        }

        if (sbVerbalRepetition.Length > 0)
        {
            spnVerbalRepetition.InnerText = sbVerbalRepetition.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divVerbalRepetition.Visible = false;
        }


        var sbVerbalWordRetrieval = new StringBuilder();

        if (Document.VerbalWordRetrievalNoEvidenceOfStrategyUse)
            sbVerbalWordRetrieval.Append("No evidence of strategy use, ");
        if (Document.VerbalWordRetrievalEvidenceOfStrategyUse)
        {
            sbVerbalWordRetrieval.AppendFormat("Evidence of strategy use{0}, ",
                Document.VerbalWordRetrievalEvidenceOfStrategyUseText.HasValue()
                    ? " (" + Document.VerbalWordRetrievalEvidenceOfStrategyUseText + ")"
                    : null);
        }
        if (Document.VerbalWordRetrievalImpairsFluencyEfficiency)
            sbVerbalWordRetrieval.Append("Impairs fluency/efficiency, ");
        if (Document.VerbalWordRetrievalImpairsEffectiveness)
            sbVerbalWordRetrieval.Append("Impairs effectiveness, ");
        if (Document.VerbalWordRetrievalHighLevelDifficulties)
            sbVerbalWordRetrieval.Append("High level retrieval difficulties, ");
        if (Document.VerbalWordRetrievalUnimpaired)
            sbVerbalWordRetrieval.Append("Unimpaired, ");
        if (Document.VerbalWordRetrievalOther)
        {
            sbVerbalWordRetrieval.Append(
                Document.VerbalWordRetrievalOtherText.HasValue()
                    ? Document.VerbalWordRetrievalOtherText.Sanitize()
                    : "Other");
        }

        if (sbVerbalWordRetrieval.Length > 0)
        {
            spnVerbalWordRetrieval.InnerText = sbVerbalWordRetrieval.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divVerbalWordRetrieval.Visible = false;
        }


        var sbVerbalFormulation = new StringBuilder();

        if (Document.VerbalFormulationFluent)
            sbVerbalFormulation.Append("Fluent, ");
        if (Document.VerbalFormulationNonFluent)
            sbVerbalFormulation.Append("Non-Fluent, ");
        if (Document.VerbalFormulationAgrammatic)
            sbVerbalFormulation.Append("Agrammatic, ");
        if (Document.VerbalFormulationIntact)
            sbVerbalFormulation.Append("Intact, ");
        if (Document.VerbalFormulationOther)
        {
            sbVerbalFormulation.Append(
                Document.VerbalFormulationOtherText.HasValue()
                    ? Document.VerbalFormulationOtherText.Sanitize()
                    : "Other");
        }

        if (sbVerbalFormulation.Length > 0)
        {
            spnVerbalFormulation.InnerText = sbVerbalFormulation.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divVerbalFormulation.Visible = false;
        }


        var sbVerbalOrganization = new StringBuilder();

        if (Document.VerbalOrganizationLacksCohesion)
            sbVerbalOrganization.Append("Lacks cohesion, ");
        if (Document.VerbalOrganizationLanguageOfConfusion)
            sbVerbalOrganization.Append("Language of Confusion, ");
        if (Document.VerbalOrganizationNoImpairment)
            sbVerbalOrganization.Append("No impairment, ");
        if (Document.VerbalOrganizationOther)
        {
            sbVerbalOrganization.Append(
                Document.VerbalOrganizationOtherText.HasValue()
                    ? Document.VerbalOrganizationOtherText.Sanitize()
                    : "Other");
        }

        if (sbVerbalOrganization.Length > 0)
        {
            spnVerbalOrganization.InnerText = sbVerbalOrganization.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divVerbalOrganization.Visible = false;
        }


        var sbVerbalPragmatics = new StringBuilder();

        if (Document.VerbalPragmaticsPoorEyeContact)
            sbVerbalPragmatics.Append("Poor eye contact, ");
        if (Document.VerbalPragmaticsPoorBodyLanguage)
            sbVerbalPragmatics.Append("Poor body language, ");
        if (Document.VerbalPragmaticsPoorTurnTaking)
            sbVerbalPragmatics.Append("Poor turn-taking, ");
        if (Document.VerbalPragmaticsPoorTopicManagement)
            sbVerbalPragmatics.Append("Poor topic management, ");
        if (Document.VerbalPragmaticsRestrictedCommunicativeIntents)
            sbVerbalPragmatics.Append("Restricted communicative intents, ");
        if (Document.VerbalPragmaticsAppropriate)
            sbVerbalPragmatics.Append("Appropriate, ");
        if (Document.VerbalPragmaticsOther)
        {
            sbVerbalPragmatics.Append(
                Document.VerbalPragmaticsOtherText.HasValue()
                    ? Document.VerbalPragmaticsOtherText.Sanitize()
                    : "Other");
        }

        if (sbVerbalPragmatics.Length > 0)
        {
            spnVerbalPragmatics.InnerText = sbVerbalPragmatics.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divVerbalPragmatics.Visible = false;
        }


        var sbVerbalBreakdown = new StringBuilder();

        if (Document.VerbalBreakdownAutomatics)
            sbVerbalBreakdown.Append("Automatics, ");
        if (Document.VerbalBreakdownWordLevel)
            sbVerbalBreakdown.Append("Word level, ");
        if (Document.VerbalBreakdownPhraseLevel)
            sbVerbalBreakdown.Append("Phrase level, ");
        if (Document.VerbalBreakdownSentenceLevel)
            sbVerbalBreakdown.Append("Sentence level, ");
        if (Document.VerbalBreakdownYesNoReliability)
            sbVerbalBreakdown.Append("Yes/No reliability, ");
        if (Document.VerbalBreakdownConversation)
            sbVerbalBreakdown.Append("Conversation, ");
        if (Document.VerbalBreakdownHighLevelAbstraction)
            sbVerbalBreakdown.Append("High level/abstraction, ");
        if (Document.VerbalBreakdownNone)
            sbVerbalBreakdown.Append("None, ");
        if (Document.VerbalBreakdownOther)
        {
            sbVerbalBreakdown.Append(
                Document.VerbalBreakdownOtherText.HasValue()
                    ? Document.VerbalBreakdownOtherText.Sanitize()
                    : "Other");
        }

        if (sbVerbalBreakdown.Length > 0)
        {
            spnVerbalBreakdown.InnerText = sbVerbalBreakdown.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divVerbalBreakdown.Visible = false;
        }


        var sbVerbalParaphasic = new StringBuilder();

        if (Document.VerbalParaphasicLiteralPhonemic)
            sbVerbalParaphasic.Append("Literal/phonemic, ");
        if (Document.VerbalParaphasicVerbalSemantic)
            sbVerbalParaphasic.Append("Verbal/semantic, ");
        if (Document.VerbalParaphasicNeologistic)
            sbVerbalParaphasic.Append("Neologistic, ");
        if (Document.VerbalParaphasicJargon)
            sbVerbalParaphasic.Append("Jargon, ");
        if (Document.VerbalParaphasicNone)
            sbVerbalParaphasic.Append("None, ");
        if (Document.VerbalParaphasicOther)
        {
            sbVerbalParaphasic.Append(
                Document.VerbalParaphasicOtherText.HasValue()
                    ? Document.VerbalParaphasicOtherText.Sanitize()
                    : "Other");
        }

        if (sbVerbalParaphasic.Length > 0)
        {
            spnVerbalParaphasic.InnerText = sbVerbalParaphasic.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divVerbalParaphasic.Visible = false;
        }


        var sbVerbalAwareness = new StringBuilder();

        if (Document.VerbalAwarenessUnaware)
            sbVerbalAwareness.Append("Unaware, ");
        if (Document.VerbalAwarenessInconsistentlyAware)
            sbVerbalAwareness.Append("Inconsistently aware, ");
        if (Document.VerbalAwarenessAwareCannotCorrect)
            sbVerbalAwareness.Append("Aware but cannot self-correct, ");
        if (Document.VerbalAwarenessAwareEffectivelyCorrects)
            sbVerbalAwareness.Append("Aware and effectively self-corrects, ");
        if (Document.VerbalAwarenessOther)
        {
            sbVerbalAwareness.Append(
                Document.VerbalAwarenessOtherText.HasValue()
                    ? Document.VerbalAwarenessOtherText.Sanitize()
                    : "Other");
        }

        if (sbVerbalAwareness.Length > 0)
        {
            spnVerbalAwareness.InnerText = sbVerbalAwareness.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divVerbalAwareness.Visible = false;
        }


        var sbVerbalInterference = new StringBuilder();

        if (Document.VerbalInterferenceInattention)
            sbVerbalInterference.Append("Inattention, ");
        if (Document.VerbalInterferenceThoughtDisorganization)
            sbVerbalInterference.Append("Thought disorganization, ");
        if (Document.VerbalInterferenceDisinhibition)
            sbVerbalInterference.Append("Disinhibition, ");
        if (Document.VerbalInterferenceReasoningImpairment)
            sbVerbalInterference.Append("Reasoning impairment, ");
        if (Document.VerbalInterferenceNone)
            sbVerbalInterference.Append("None, ");
        if (Document.VerbalInterferenceOther)
        {
            sbVerbalInterference.Append(
                Document.VerbalInterferenceOtherText.HasValue()
                    ? Document.VerbalInterferenceOtherText.Sanitize()
                    : "Other");
        }

        if (sbVerbalInterference.Length > 0)
        {
            spnVerbalInterference.InnerText = sbVerbalInterference.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divVerbalInterference.Visible = false;
        }


        var sbVerbalCues = new StringBuilder();

        if (Document.VerbalCuesImitationModeling)
            sbVerbalCues.Append("Imitation/modeling, ");
        if (Document.VerbalCuesPhoneticCueing)
            sbVerbalCues.Append("Phonetic cueing, ");
        if (Document.VerbalCuesVerbalPrompting)
            sbVerbalCues.Append("Verbal prompting, ");
        if (Document.VerbalCuesWrittenPrompting)
            sbVerbalCues.Append("Written prompting, ");
        if (Document.VerbalCuesGesturalPrompting)
            sbVerbalCues.Append("Gestural prompting, ");
        if (Document.VerbalCuesCognitiveSupports)
            sbVerbalCues.Append("Cognitive supports, ");
        if (Document.VerbalCuesDoesNotRespondToCues)
            sbVerbalCues.Append("Does not respond to cues/prompting, ");
        if (Document.VerbalCuesOther)
        {
            sbVerbalCues.Append(
                Document.VerbalCuesOtherText.HasValue()
                    ? Document.VerbalCuesOtherText.Sanitize()
                    : "Other");
        }

        if (sbVerbalCues.Length > 0)
        {
            spnVerbalCues.InnerText = sbVerbalCues.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divVerbalCues.Visible = false;
        }


        var sbVerbalEffectiveness = new StringBuilder();

        if (Document.VerbalEffectivenessUsuallyEffective)
            sbVerbalEffectiveness.Append("Usually effective, ");
        if (Document.VerbalEffectivenessEffectiveReducedEfficiency)
            sbVerbalEffectiveness.Append("Effective with reduced efficiency, ");
        if (Document.VerbalEffectivenessEffectiveSupports)
            sbVerbalEffectiveness.Append("Effective with supports, ");
        if (Document.VerbalEffectivenessGenerallyNotEffective)
            sbVerbalEffectiveness.Append("Generally not effective, ");
        if (Document.VerbalEffectivenessNoExpressiveCommunication)
            sbVerbalEffectiveness.Append("No functional means of expressive communication, ");
        if (Document.VerbalEffectivenessOther)
        {
            sbVerbalEffectiveness.Append(
                Document.VerbalEffectivenessOtherText.HasValue()
                    ? Document.VerbalEffectivenessOtherText.Sanitize()
                    : "Other");
        }

        if (sbVerbalEffectiveness.Length > 0)
        {
            spnVerbalEffectiveness.InnerText = sbVerbalEffectiveness.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divVerbalEffectiveness.Visible = false;
        }


        if (Document.VerbalExpressionComments.HasValue())
        {
            spnVerbalExpressionComments.InnerText = Document.VerbalExpressionComments;
        }
        else
        {
            divVerbalExpressionComments.Visible = false;
        }


        divVerbalAdditional.Visible = divVerbalBreakdown.Visible ||
                                      divVerbalParaphasic.Visible ||
                                      divVerbalAwareness.Visible ||
                                      divVerbalInterference.Visible ||
                                      divVerbalCues.Visible ||
                                      divVerbalEffectiveness.Visible;

        divVerbalExpression.Visible = divVerbalRepetition.Visible ||
                                      divVerbalWordRetrieval.Visible ||
                                      divVerbalFormulation.Visible ||
                                      divVerbalOrganization.Visible ||
                                      divVerbalPragmatics.Visible ||
                                      divVerbalAdditional.Visible ||
                                      divVerbalExpressionComments.Visible;

        #endregion

        #region Written Expression

        var sbWrittenMechanics = new StringBuilder();

        if (Document.WrittenMechanicsImpairedSpelling)
            sbWrittenMechanics.Append("Impaired spelling, ");
        if (Document.WrittenMechanicsImpairedCapitalization)
            sbWrittenMechanics.Append("Impaired capitalization, ");
        if (Document.WrittenMechanicsImpairedPunctuation)
            sbWrittenMechanics.Append("Impaired punctuation, ");
        if (Document.WrittenMechanicsViolatesGrammarRules)
            sbWrittenMechanics.Append("Violates grammar rules, ");
        if (Document.WrittenMechanicsIntact)
            sbWrittenMechanics.Append("Intact, ");
        if (Document.WrittenMechanicsOther)
        {
            sbWrittenMechanics.Append(
                Document.WrittenMechanicsOtherText.HasValue()
                    ? Document.WrittenMechanicsOtherText.Sanitize()
                    : "Other");
        }

        if (sbWrittenMechanics.Length > 0)
        {
            spnWrittenMechanics.InnerText = sbWrittenMechanics.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divWrittenMechanics.Visible = false;
        }


        var sbWrittenWordRetrieval = new StringBuilder();

        if (Document.WrittenWordRetrievalNoEvidenceOfStrategyUse)
            sbWrittenWordRetrieval.Append("No evidence of strategy use, ");
        if (Document.WrittenWordRetrievalEvidenceOfStrategyUse)
        {
            sbWrittenWordRetrieval.AppendFormat("Evidence of strategy use{0}, ",
                Document.WrittenWordRetrievalEvidenceOfStrategyUseText.HasValue()
                    ? " (" + Document.WrittenWordRetrievalEvidenceOfStrategyUseText + ")"
                    : null);
        }
        if (Document.WrittenWordRetrievalImpairsFluencyEfficiency)
            sbWrittenWordRetrieval.Append("Impairs fluency/efficiency, ");
        if (Document.WrittenWordRetrievalImpairsEffectiveness)
            sbWrittenWordRetrieval.Append("Impairs effectiveness, ");
        if (Document.WrittenWordRetrievalHighLevelDifficulties)
            sbWrittenWordRetrieval.Append("High level retrieval difficulties, ");
        if (Document.WrittenWordRetrievalUnimpaired)
            sbWrittenWordRetrieval.Append("Unimpaired, ");
        if (Document.WrittenWordRetrievalOther)
        {
            sbWrittenWordRetrieval.Append(
                Document.WrittenWordRetrievalOtherText.HasValue()
                    ? Document.WrittenWordRetrievalOtherText.Sanitize()
                    : "Other");
        }

        if (sbWrittenWordRetrieval.Length > 0)
        {
            spnWrittenWordRetrieval.InnerText = sbWrittenWordRetrieval.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divWrittenWordRetrieval.Visible = false;
        }


        var sbWrittenFormulation = new StringBuilder();

        if (Document.WrittenFormulationFluent)
            sbWrittenFormulation.Append("Fluent, ");
        if (Document.WrittenFormulationNonFluent)
            sbWrittenFormulation.Append("Non-Fluent, ");
        if (Document.WrittenFormulationAgrammatic)
            sbWrittenFormulation.Append("Agrammatic, ");
        if (Document.WrittenFormulationIntact)
            sbWrittenFormulation.Append("Intact, ");
        if (Document.WrittenFormulationOther)
        {
            sbWrittenFormulation.Append(
                Document.WrittenFormulationOtherText.HasValue()
                    ? Document.WrittenFormulationOtherText.Sanitize()
                    : "Other");
        }

        if (sbWrittenFormulation.Length > 0)
        {
            spnWrittenFormulation.InnerText = sbWrittenFormulation.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divWrittenFormulation.Visible = false;
        }


        var sbWrittenOrganization = new StringBuilder();

        if (Document.WrittenOrganizationLacksCohesion)
            sbWrittenOrganization.Append("Lacks cohesion, ");
        if (Document.WrittenOrganizationLanguageOfConfusion)
            sbWrittenOrganization.Append("Language of Confusion, ");
        if (Document.WrittenOrganizationNoImpairment)
            sbWrittenOrganization.Append("No impairment, ");
        if (Document.WrittenOrganizationOther)
        {
            sbWrittenOrganization.Append(
                Document.WrittenOrganizationOtherText.HasValue()
                    ? Document.WrittenOrganizationOtherText.Sanitize()
                    : "Other");
        }

        if (sbWrittenOrganization.Length > 0)
        {
            spnWrittenOrganization.InnerText = sbWrittenOrganization.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divWrittenOrganization.Visible = false;
        }


        var sbWrittenLegibility = new StringBuilder();

        if (Document.WrittenLegibilityIllegible)
            sbWrittenLegibility.Append("Illegible, ");
        if (Document.WrittenLegibilityImpairedLegible)
            sbWrittenLegibility.Append("Impaired but legible, ");
        if (Document.WrittenLegibilityPhysicallyLaborious)
            sbWrittenLegibility.Append("Physically laborious, ");
        if (Document.WrittenLegibilityUsesNonDominantHand)
            sbWrittenLegibility.Append("Uses non-dominant hand, ");
        if (Document.WrittenLegibilityImpairedEfficiency)
            sbWrittenLegibility.Append("Impaired efficiency, ");
        if (Document.WrittenLegibilityLegibleNeat)
            sbWrittenLegibility.Append("Legible and neat, ");
        if (Document.WrittenLegibilityOther)
        {
            sbWrittenLegibility.Append(
                Document.WrittenLegibilityOtherText.HasValue()
                    ? Document.WrittenLegibilityOtherText.Sanitize()
                    : "Other");
        }

        if (sbWrittenLegibility.Length > 0)
        {
            spnWrittenLegibility.InnerText = sbWrittenLegibility.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divWrittenLegibility.Visible = false;
        }


        var sbWrittenBreakdown = new StringBuilder();

        if (Document.WrittenBreakdownCopying)
            sbWrittenBreakdown.Append("Copying, ");
        if (Document.WrittenBreakdownAutomatics)
            sbWrittenBreakdown.Append("Automatics, ");
        if (Document.WrittenBreakdownDictation)
            sbWrittenBreakdown.Append("Dictation, ");
        if (Document.WrittenBreakdownLetter)
            sbWrittenBreakdown.Append("Letter, ");
        if (Document.WrittenBreakdownWordLevel)
            sbWrittenBreakdown.Append("Word level, ");
        if (Document.WrittenBreakdownPhraseLevel)
            sbWrittenBreakdown.Append("Phrase level, ");
        if (Document.WrittenBreakdownSentenceLevel)
            sbWrittenBreakdown.Append("Sentence level, ");
        if (Document.WrittenBreakdownExpository)
            sbWrittenBreakdown.Append("Expository, ");
        if (Document.WrittenBreakdownHighLevelAbstraction)
            sbWrittenBreakdown.Append("High level/abstraction, ");
        if (Document.WrittenBreakdownNone)
            sbWrittenBreakdown.Append("None, ");
        if (Document.WrittenBreakdownOther)
        {
            sbWrittenBreakdown.Append(
                Document.WrittenBreakdownOtherText.HasValue()
                    ? Document.WrittenBreakdownOtherText.Sanitize()
                    : "Other");
        }

        if (sbWrittenBreakdown.Length > 0)
        {
            spnWrittenBreakdown.InnerText = sbWrittenBreakdown.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divWrittenBreakdown.Visible = false;
        }


        var sbWrittenParaphasic = new StringBuilder();

        if (Document.WrittenParaphasicLiteralPhonemic)
            sbWrittenParaphasic.Append("Literal/phonemic, ");
        if (Document.WrittenParaphasicWrittenSemantic)
            sbWrittenParaphasic.Append("Verbal/semantic, ");
        if (Document.WrittenParaphasicNeologistic)
            sbWrittenParaphasic.Append("Neologistic, ");
        if (Document.WrittenParaphasicJargon)
            sbWrittenParaphasic.Append("Jargon, ");
        if (Document.WrittenParaphasicNone)
            sbWrittenParaphasic.Append("None, ");
        if (Document.WrittenParaphasicOther)
        {
            sbWrittenParaphasic.Append(
                Document.WrittenParaphasicOtherText.HasValue()
                    ? Document.WrittenParaphasicOtherText.Sanitize()
                    : "Other");
        }

        if (sbWrittenParaphasic.Length > 0)
        {
            spnWrittenParaphasic.InnerText = sbWrittenParaphasic.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divWrittenParaphasic.Visible = false;
        }


        var sbWrittenAwareness = new StringBuilder();

        if (Document.WrittenAwarenessUnaware)
            sbWrittenAwareness.Append("Unaware, ");
        if (Document.WrittenAwarenessInconsistentlyAware)
            sbWrittenAwareness.Append("Inconsistently aware, ");
        if (Document.WrittenAwarenessAwareCannotCorrect)
            sbWrittenAwareness.Append("Aware but cannot self-correct, ");
        if (Document.WrittenAwarenessAwareEffectivelyCorrects)
            sbWrittenAwareness.Append("Aware and effectively self-corrects, ");
        if (Document.WrittenAwarenessOther)
        {
            sbWrittenAwareness.Append(
                Document.WrittenAwarenessOtherText.HasValue()
                    ? Document.WrittenAwarenessOtherText.Sanitize()
                    : "Other");
        }

        if (sbWrittenAwareness.Length > 0)
        {
            spnWrittenAwareness.InnerText = sbWrittenAwareness.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divWrittenAwareness.Visible = false;
        }


        var sbWrittenInterference = new StringBuilder();

        if (Document.WrittenInterferenceInattention)
            sbWrittenInterference.Append("Inattention, ");
        if (Document.WrittenInterferenceThoughtDisorganization)
            sbWrittenInterference.Append("Thought disorganization, ");
        if (Document.WrittenInterferenceReasoningImpairment)
            sbWrittenInterference.Append("Reasoning impairment, ");
        if (Document.WrittenInterferenceNone)
            sbWrittenInterference.Append("None, ");
        if (Document.WrittenInterferenceOther)
        {
            sbWrittenInterference.Append(
                Document.WrittenInterferenceOtherText.HasValue()
                    ? Document.WrittenInterferenceOtherText.Sanitize()
                    : "Other");
        }

        if (sbWrittenInterference.Length > 0)
        {
            spnWrittenInterference.InnerText = sbWrittenInterference.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divWrittenInterference.Visible = false;
        }


        var sbWrittenCues = new StringBuilder();

        if (Document.WrittenCuesHandOverHand)
            sbWrittenCues.Append("Hand over hand, ");
        if (Document.WrittenCuesTracing)
            sbWrittenCues.Append("Tracing, ");
        if (Document.WrittenCuesCopying)
            sbWrittenCues.Append("Copying, ");
        if (Document.WrittenCuesPhoneticCueing)
            sbWrittenCues.Append("Phonetic cueing, ");
        if (Document.WrittenCuesVerbalPrompting)
            sbWrittenCues.Append("Verbal prompting, ");
        if (Document.WrittenCuesWrittenPrompting)
            sbWrittenCues.Append("Written prompting, ");
        if (Document.WrittenCuesGesturalPrompting)
            sbWrittenCues.Append("Gestural prompting, ");
        if (Document.WrittenCuesCognitiveSupports)
            sbWrittenCues.Append("Cognitive supports, ");
        if (Document.WrittenCuesDoesNotRespondToCues)
            sbWrittenCues.Append("Does not respond to cues/prompting, ");
        if (Document.WrittenCuesOther)
        {
            sbWrittenCues.Append(
                Document.WrittenCuesOtherText.HasValue()
                    ? Document.WrittenCuesOtherText.Sanitize()
                    : "Other");
        }

        if (sbWrittenCues.Length > 0)
        {
            spnWrittenCues.InnerText = sbWrittenCues.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divWrittenCues.Visible = false;
        }


        var sbWrittenEffectiveness = new StringBuilder();

        if (Document.WrittenEffectivenessUsuallyEffective)
            sbWrittenEffectiveness.Append("Usually effective, ");
        if (Document.WrittenEffectivenessEffectiveReducedEfficiency)
            sbWrittenEffectiveness.Append("Effective with reduced efficiency, ");
        if (Document.WrittenEffectivenessEffectiveSupports)
            sbWrittenEffectiveness.Append("Effective with supports, ");
        if (Document.WrittenEffectivenessGenerallyNotEffective)
            sbWrittenEffectiveness.Append("Generally not effective, ");
        if (Document.WrittenEffectivenessNoExpressiveCommunication)
            sbWrittenEffectiveness.Append("No functional means of expressive communication, ");
        if (Document.WrittenEffectivenessOther)
        {
            sbWrittenEffectiveness.Append(
                Document.WrittenEffectivenessOtherText.HasValue()
                    ? Document.WrittenEffectivenessOtherText.Sanitize()
                    : "Other");
        }

        if (sbWrittenEffectiveness.Length > 0)
        {
            spnWrittenEffectiveness.InnerText = sbWrittenEffectiveness.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divWrittenEffectiveness.Visible = false;
        }


        if (Document.WrittenExpressionComments.HasValue())
        {
            spnWrittenExpressionComments.InnerText = Document.WrittenExpressionComments;
        }
        else
        {
            divWrittenExpressionComments.Visible = false;
        }

        divWrittenAdditional.Visible = divWrittenBreakdown.Visible ||
                                       divWrittenParaphasic.Visible ||
                                       divWrittenAwareness.Visible ||
                                       divWrittenInterference.Visible ||
                                       divWrittenCues.Visible ||
                                       divWrittenEffectiveness.Visible;

        divWrittenExpression.Visible = divWrittenMechanics.Visible ||
                                       divWrittenWordRetrieval.Visible ||
                                       divWrittenFormulation.Visible ||
                                       divWrittenOrganization.Visible ||
                                       divWrittenLegibility.Visible ||
                                       divWrittenAdditional.Visible ||
                                       divWrittenExpressionComments.Visible;

        #endregion


        divExpressiveLanguage.Visible = divWrittenExpression.Visible ||
                                        divVerbalExpression.Visible;

        #endregion

        #region Augentative and Alternative Communication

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

        #endregion

        #region Receptive Language

        #region Auditory Processing

        var sbAuditorySpeed = new StringBuilder();

        if (Document.AuditorySpeedReduced)
            sbAuditorySpeed.Append("Reduced, ");
        if (Document.AuditorySpeedAdequate)
            sbAuditorySpeed.Append("Adequate for daily demands, ");
        if (Document.AuditorySpeedOther)
        {
            sbAuditorySpeed.Append(
                Document.AuditorySpeedOtherText.HasValue()
                    ? Document.AuditorySpeedOtherText.Sanitize()
                    : "Other");
        }

        if (sbAuditorySpeed.Length > 0)
        {
            spnAuditorySpeed.InnerText = sbAuditorySpeed.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divAuditorySpeed.Visible = false;
        }


        var sbAuditoryCapacity = new StringBuilder();

        if (Document.AuditoryCapacityRestricted)
            sbAuditoryCapacity.Append("Restricted, ");
        if (Document.AuditoryCapacitySufficient)
            sbAuditoryCapacity.Append("Sufficient for daily demands, ");
        if (Document.AuditoryCapacityOther)
        {
            sbAuditoryCapacity.Append(
                Document.AuditoryCapacityOtherText.HasValue()
                    ? Document.AuditoryCapacityOtherText.Sanitize()
                    : "Other");
        }

        if (sbAuditoryCapacity.Length > 0)
        {
            spnAuditoryCapacity.InnerText = sbAuditoryCapacity.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divAuditoryCapacity.Visible = false;
        }


        var sbAuditoryBreakdown = new StringBuilder();

        if (Document.AuditoryBreakdownWordLevel)
            sbAuditoryBreakdown.Append("Word level, ");
        if (Document.AuditoryBreakdownLexicalKnowledge)
            sbAuditoryBreakdown.Append("Lexical knowledge, ");
        if (Document.AuditoryBreakdownPhraseLevel)
            sbAuditoryBreakdown.Append("Phrase level, ");
        if (Document.AuditoryBreakdownYesNoReliability)
            sbAuditoryBreakdown.Append("Yes/No reliability, ");
        if (Document.AuditoryBreakdownSentenceLevel)
            sbAuditoryBreakdown.Append("Sentence level, ");
        if (Document.AuditoryBreakdownParagraphLevel)
            sbAuditoryBreakdown.Append("Paragraph level, ");
        if (Document.AuditoryBreakdownMultiParagraphLevel)
            sbAuditoryBreakdown.Append("Multi-paragraph level, ");
        if (Document.AuditoryBreakdownConversation)
            sbAuditoryBreakdown.Append("Conversation, ");
        if (Document.AuditoryBreakdownGroupSettings)
            sbAuditoryBreakdown.Append("Group settings, ");
        if (Document.AuditoryBreakdownLectureMaterial)
            sbAuditoryBreakdown.Append("Lecture material, ");
        if (Document.AuditoryBreakdownHighLevelInferential)
            sbAuditoryBreakdown.Append("High level/inferential, ");
        if (Document.AuditoryBreakdownFunctional)
            sbAuditoryBreakdown.Append("Functional for daily demands, ");
        if (Document.AuditoryBreakdownOther)
        {
            sbAuditoryBreakdown.Append(
                Document.AuditoryBreakdownOtherText.HasValue()
                    ? Document.AuditoryBreakdownOtherText.Sanitize()
                    : "Other");
        }

        if (sbAuditoryBreakdown.Length > 0)
        {
            spnAuditoryBreakdown.InnerText = sbAuditoryBreakdown.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divAuditoryBreakdown.Visible = false;
        }


        var sbAuditoryAwareness = new StringBuilder();

        if (Document.AuditoryAwarenessUnaware)
            sbAuditoryAwareness.Append("Unaware, ");
        if (Document.AuditoryAwarenessInconsistentlyAware)
            sbAuditoryAwareness.Append("Inconsistently aware, ");
        if (Document.AuditoryAwarenessAwareCannotRepair)
            sbAuditoryAwareness.Append("Aware but cannot repair, ");
        if (Document.AuditoryAwarenessAwareEffectivelyRepairs)
            sbAuditoryAwareness.Append("Aware and effectively repairs, ");
        if (Document.AuditoryAwarenessOther)
        {
            sbAuditoryAwareness.Append(
                Document.AuditoryAwarenessOtherText.HasValue()
                    ? Document.AuditoryAwarenessOtherText.Sanitize()
                    : "Other");
        }

        if (sbAuditoryAwareness.Length > 0)
        {
            spnAuditoryAwareness.InnerText = sbAuditoryAwareness.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divAuditoryAwareness.Visible = false;
        }


        var sbAuditoryInterference = new StringBuilder();

        if (Document.AuditoryInterferenceInattention)
            sbAuditoryInterference.Append("Inattention, ");
        if (Document.AuditoryInterferenceCognitiveFatigue)
            sbAuditoryInterference.Append("Cognitive fatigue, ");
        if (Document.AuditoryInterferenceProcessingSpeedDelays)
            sbAuditoryInterference.Append("Processing speed delays, ");
        if (Document.AuditoryInterferenceRestrictedWorkingMemory)
            sbAuditoryInterference.Append("Restricted working memory, ");
        if (Document.AuditoryInterferenceNewLearningChallenges)
            sbAuditoryInterference.Append("New learning challenges, ");
        if (Document.AuditoryInterferenceReasoningDifficulties)
            sbAuditoryInterference.Append("Reasoning difficulties, ");
        if (Document.AuditoryInterferenceLacksStrategyUse)
            sbAuditoryInterference.Append("Lacks strategy use, ");
        if (Document.AuditoryInterferenceNone)
            sbAuditoryInterference.Append("None, ");
        if (Document.AuditoryInterferenceOther)
        {
            sbAuditoryInterference.Append(
                Document.AuditoryInterferenceOtherText.HasValue()
                    ? Document.AuditoryInterferenceOtherText.Sanitize()
                    : "Other");
        }

        if (sbAuditoryInterference.Length > 0)
        {
            spnAuditoryInterference.InnerText = sbAuditoryInterference.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divAuditoryInterference.Visible = false;
        }


        var sbAuditoryCues = new StringBuilder();

        if (Document.AuditoryCuesEnvironmentalPrompting)
            sbAuditoryCues.Append("Environmental prompting, ");
        if (Document.AuditoryCuesRepetition)
            sbAuditoryCues.Append("Repetition, ");
        if (Document.AuditoryCuesLinguisticRestructuring)
            sbAuditoryCues.Append("Linguistic restructuring, ");
        if (Document.AuditoryCuesVerbalPrompting)
            sbAuditoryCues.Append("Verbal prompting, ");
        if (Document.AuditoryCuesWrittenPrompting)
            sbAuditoryCues.Append("Written prompting, ");
        if (Document.AuditoryCuesGesturalPrompting)
            sbAuditoryCues.Append("Gestural Prompting, ");
        if (Document.AuditoryCuesCognitiveSupports)
            sbAuditoryCues.Append("Cognitive supports, ");
        if (Document.AuditoryCuesDoesNotRespondToCues)
            sbAuditoryCues.Append("Does not respond to cues/prompting, ");
        if (Document.AuditoryCuesOther)
        {
            sbAuditoryCues.Append(
                Document.AuditoryCuesOtherText.HasValue()
                    ? Document.AuditoryCuesOtherText.Sanitize()
                    : "Other");
        }

        if (sbAuditoryCues.Length > 0)
        {
            spnAuditoryCues.InnerText = sbAuditoryCues.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divAuditoryCues.Visible = false;
        }


        if (Document.AuditoryProcessingComments.HasValue())
        {
            spnAuditoryProcessingComments.InnerText = Document.AuditoryProcessingComments;
        }
        else
        {
            divAuditoryProcessingComments.Visible = false;
        }

        divAuditoryProcessing.Visible = divAuditorySpeed.Visible ||
                                        divAuditoryCapacity.Visible ||
                                        divAuditoryBreakdown.Visible ||
                                        divAuditoryAwareness.Visible ||
                                        divAuditoryInterference.Visible ||
                                        divAuditoryCues.Visible ||
                                        divAuditoryProcessingComments.Visible;

        #endregion

        #region Reading Comprehension

        var sbReadingRate = new StringBuilder();

        if (Document.ReadingRateReduced)
            sbReadingRate.Append("Reduced, ");
        if (Document.ReadingRateAdequate)
            sbReadingRate.Append("Adequate for daily demands, ");
        if (Document.ReadingRateOther)
        {
            sbReadingRate.Append(
                Document.ReadingRateOtherText.HasValue()
                    ? Document.ReadingRateOtherText.Sanitize()
                    : "Other");
        }

        if (sbReadingRate.Length > 0)
        {
            spnReadingRate.InnerText = sbReadingRate.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divReadingRate.Visible = false;
        }


        var sbReadingCapacity = new StringBuilder();

        if (Document.ReadingCapacityRestricted)
            sbReadingCapacity.Append("Restricted, ");
        if (Document.ReadingCapacitySufficient)
            sbReadingCapacity.Append("Sufficient for daily demands, ");
        if (Document.ReadingCapacityOther)
        {
            sbReadingCapacity.Append(
                Document.ReadingCapacityOtherText.HasValue()
                    ? Document.ReadingCapacityOtherText.Sanitize()
                    : "Other");
        }

        if (sbReadingCapacity.Length > 0)
        {
            spnReadingCapacity.InnerText = sbReadingCapacity.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divReadingCapacity.Visible = false;
        }


        var sbReadingBreakdown = new StringBuilder();

        if (Document.ReadingBreakdownLetter)
            sbReadingBreakdown.Append("Letter, ");
        if (Document.ReadingBreakdownWordLevel)
            sbReadingBreakdown.Append("Word level, ");
        if (Document.ReadingBreakdownLexicalKnowledge)
            sbReadingBreakdown.Append("Lexical knowledge, ");
        if (Document.ReadingBreakdownPhraseLevel)
            sbReadingBreakdown.Append("Phrase level, ");
        if (Document.ReadingBreakdownYesNoReliability)
            sbReadingBreakdown.Append("Yes/No reliability, ");
        if (Document.ReadingBreakdownSentenceLevel)
            sbReadingBreakdown.Append("Sentence level, ");
        if (Document.ReadingBreakdownParagraphLevel)
            sbReadingBreakdown.Append("Paragraph level, ");
        if (Document.ReadingBreakdownMultiParagraphLevel)
            sbReadingBreakdown.Append("Multi-paragraph level, ");
        if (Document.ReadingBreakdownPageLength)
            sbReadingBreakdown.Append("Page length, ");
        if (Document.ReadingBreakdownBookLength)
            sbReadingBreakdown.Append("Book length, ");
        if (Document.ReadingBreakdownHighLevelInferential)
            sbReadingBreakdown.Append("High level/inferential, ");
        if (Document.ReadingBreakdownFunctional)
            sbReadingBreakdown.Append("Functional for daily demands, ");
        if (Document.ReadingBreakdownOther)
        {
            sbReadingBreakdown.Append(
                Document.ReadingBreakdownOtherText.HasValue()
                    ? Document.ReadingBreakdownOtherText.Sanitize()
                    : "Other");
        }

        if (sbReadingBreakdown.Length > 0)
        {
            spnReadingBreakdown.InnerText = sbReadingBreakdown.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divReadingBreakdown.Visible = false;
        }


        var sbReadingAwareness = new StringBuilder();

        if (Document.ReadingAwarenessUnaware)
            sbReadingAwareness.Append("Unaware, ");
        if (Document.ReadingAwarenessInconsistentlyAware)
            sbReadingAwareness.Append("Inconsistently aware, ");
        if (Document.ReadingAwarenessAwareCannotRepair)
            sbReadingAwareness.Append("Aware but cannot repair, ");
        if (Document.ReadingAwarenessAwareEffectivelyRepairs)
            sbReadingAwareness.Append("Aware and effectively repairs, ");
        if (Document.ReadingAwarenessOther)
        {
            sbReadingAwareness.Append(
                Document.ReadingAwarenessOtherText.HasValue()
                    ? Document.ReadingAwarenessOtherText.Sanitize()
                    : "Other");
        }

        if (sbReadingAwareness.Length > 0)
        {
            spnReadingAwareness.InnerText = sbReadingAwareness.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divReadingAwareness.Visible = false;
        }


        var sbReadingInterference = new StringBuilder();

        if (Document.ReadingInterferenceInattention)
            sbReadingInterference.Append("Inattention, ");
        if (Document.ReadingInterferenceCognitiveFatigue)
            sbReadingInterference.Append("Cognitive fatigue, ");
        if (Document.ReadingInterferenceProcessingSpeedDelays)
            sbReadingInterference.Append("Processing speed delays, ");
        if (Document.ReadingInterferenceRestrictedWorkingMemory)
            sbReadingInterference.Append("Restricted working memory, ");
        if (Document.ReadingInterferenceNewLearningChallenges)
            sbReadingInterference.Append("New learning challenges, ");
        if (Document.ReadingInterferenceReasoningDifficulties)
            sbReadingInterference.Append("Reasoning difficulties, ");
        if (Document.ReadingInterferenceLacksStrategyUse)
            sbReadingInterference.Append("Lacks strategy use, ");
        if (Document.ReadingInterferenceNone)
            sbReadingInterference.Append("None, ");
        if (Document.ReadingInterferenceOther)
        {
            sbReadingInterference.Append(
                Document.ReadingInterferenceOtherText.HasValue()
                    ? Document.ReadingInterferenceOtherText.Sanitize()
                    : "Other");
        }

        if (sbReadingInterference.Length > 0)
        {
            spnReadingInterference.InnerText = sbReadingInterference.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divReadingInterference.Visible = false;
        }


        var sbReadingCues = new StringBuilder();

        if (Document.ReadingCuesRepetition)
            sbReadingCues.Append("Repetition, ");
        if (Document.ReadingCuesLinguisticRestructuring)
            sbReadingCues.Append("Linguistic restructuring, ");
        if (Document.ReadingCuesVerbalPrompting)
            sbReadingCues.Append("Verbal prompting, ");
        if (Document.ReadingCuesWrittenPrompting)
            sbReadingCues.Append("Written prompting, ");
        if (Document.ReadingCuesGesturalPrompting)
            sbReadingCues.Append("Gestural Prompting, ");
        if (Document.ReadingCuesCognitiveSupports)
            sbReadingCues.Append("Cognitive supports, ");
        if (Document.ReadingCuesDoesNotRespondToCues)
            sbReadingCues.Append("Does not respond to cues/prompting, ");
        if (Document.ReadingCuesOther)
        {
            sbReadingCues.Append(
                Document.ReadingCuesOtherText.HasValue()
                    ? Document.ReadingCuesOtherText.Sanitize()
                    : "Other");
        }

        if (sbReadingCues.Length > 0)
        {
            spnReadingCues.InnerText = sbReadingCues.ToString().Trim().Trim(',').Trim();
        }
        else
        {
            divReadingCues.Visible = false;
        }


        if (Document.ReadingComprehensionComments.HasValue())
        {
            spnReadingComprehensionComments.InnerText = Document.ReadingComprehensionComments;
        }
        else
        {
            divReadingComprehensionComments.Visible = false;
        }

        divReadingComprehension.Visible = divReadingRate.Visible ||
                                          divReadingCapacity.Visible ||
                                          divReadingBreakdown.Visible ||
                                          divReadingAwareness.Visible ||
                                          divReadingInterference.Visible ||
                                          divReadingCues.Visible ||
                                          divReadingComprehensionComments.Visible;

        #endregion


        divReceptiveLanguage.Visible = divAuditoryProcessing.Visible ||
                                       divReadingComprehension.Visible;

        #endregion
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