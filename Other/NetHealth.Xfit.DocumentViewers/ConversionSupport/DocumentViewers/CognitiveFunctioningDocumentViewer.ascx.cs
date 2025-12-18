using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Collections.Generic;

public partial class DocumentViewers_CognitiveFunctioningDocumentViewer : DocumentViewer<CognitiveFunctioningDocument>
{
    public override void RenderViewer()
    {
        BindLabels();
    }

    private void BindLabels()
    {
        List<DocumentViewerField> FieldPropertiesList = new List<DocumentViewerField>()
        {
            new BooleanDocumentViewerField
            {
                TableRow = divIsOriented,
                Label = lblIsOriented,
                Data = Document.IsOriented
            },

            new OptionListDocumentViewerField
            {
                TableRow = divOrientationMethods,
                Label = lblOrientationMethods,
                Data = Document.OrientationMethods
            },

            new StringDocumentViewerField
            {
                TableRow = divOrientationComments,
                Label = lblOrientationComments,
                Data = Document.OrientationComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divAttentionSkillsWfl,
                Label = lblAttentionSkillsWfl,
                Data = Document.AttentionSkillsWfl
            },

            new StringDocumentViewerField
            {
                TableRow = divAttentionSkillsWflComments,
                Label = lblAttentionSkillsWflComments,
                Data = Document.AttentionSkillsWflComments
            },

            new OptionListDocumentViewerField
            {
                TableRow = divAttentionDeficitAreas,
                Label = lblAttentionDeficitAreas,
                Data = Document.AttentionDeficitAreas
            },

            new StringDocumentViewerField
            {
                TableRow = divAttentionDeficitComments,
                Label = lblAttentionDeficitComments,
                Data = Document.AttentionDeficitComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divHasEvidenceOfNeglect,
                Label = lblHasEvidenceOfNeglect,
                Data = Document.HasEvidenceOfNeglect
            },

            new StringDocumentViewerField
            {
                TableRow = divEvidenceOfNeglectComments,
                Label = lblEvidenceOfNeglectComments,
                Data = Document.EvidenceOfNeglectComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divMemorySkillsNewLearningWfl,
                Label = lblMemorySkillsNewLearningWfl,
                Data = Document.MemorySkillsNewLearningWfl
            },

            new StringDocumentViewerField
            {
                TableRow = divMemorySkillsNewLearningWflComments,
                Label = lblMemorySkillsNewLearningWflComments,
                Data = Document.MemorySkillsNewLearningWflComments
            },

            new OptionListDocumentViewerField
            {
                TableRow = divMemoryImpairmentAreas,
                Label = lblMemoryImpairmentAreas,
                Data = Document.MemoryImpairmentAreas
            },

            new BooleanDocumentViewerField
            {
                TableRow = divHasPostTraumaticAmnesia,
                Label = lblHasPostTraumaticAmnesia,
                Data = Document.HasPostTraumaticAmnesia
            },

            new StringDocumentViewerField
            {
                TableRow = divPostTraumaticAmnesiaComments,
                Label = lblPostTraumaticAmnesiaComments,
                Data = Document.PostTraumaticAmnesiaComments
            },

            new StringDocumentViewerField
            {
                TableRow = divMemoryImpairmentComments,
                Label = lblMemoryImpairmentComments,
                Data = Document.MemoryImpairmentComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divProblemSolvingReasoningWfl,
                Label = lblProblemSolvingReasoningWfl,
                Data = Document.ProblemSolvingReasoningWfl
            },

            new OptionListDocumentViewerField
            {
                TableRow = divProblemSolvingReasoningImpairmentAreas,
                Label = lblProblemSolvingReasoningImpairmentAreas,
                Data = Document.ProblemSolvingReasoningImpairmentAreas
            },

            new StringDocumentViewerField
            {
                TableRow = divProblemSolvingReasoningImpairmentComments,
                Label = lblProblemSolvingReasoningImpairmentComments,
                Data = Document.ProblemSolvingReasoningImpairmentComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divExecutiveFunctioningWfl,
                Label = lblExecutiveFunctioningWfl,
                Data = Document.ExecutiveFunctioningWfl
            },

            new StringDocumentViewerField
            {
                TableRow = divExecutiveFunctioningWflComments,
                Label = lblExecutiveFunctioningWflComments,
                Data = Document.ExecutiveFunctioningWflComments
            },

            new OptionListDocumentViewerField
            {
                TableRow = divTaskExecutionChallenges,
                Label = lblTaskExecutionChallenges,
                Data = Document.TaskExecutionChallenges
            },

            new OptionListDocumentViewerField
            {
                TableRow = divSelfKnowledgeRegulationChallenges,
                Label = lblSelfKnowledgeRegulationChallenges,
                Data = Document.SelfKnowledgeRegulationChallenges
            },

            new StringDocumentViewerField
            {
                TableRow = divExecutiveFunctioningComments,
                Label = lblExecutiveFunctioningComments,
                Data = Document.ExecutiveFunctioningComments
            },

            new StringDocumentViewerField
            {
                TableRow = divCognitiveFunctioningComments,
                Label = lblCognitiveFunctioningComments,
                Data = Document.CognitiveFunctioningComments
            },
             new StringDocumentViewerField
            {
                TableRow = divIsOrientedComments,
                Label = lblIsOrientedComments,
                Data = Document.IsOrientedComments
            },
              new StringDocumentViewerField
            {
                TableRow = divEvidenceOfOneSidedNeglectComments,
                Label = lblEvidenceOfOneSidedNeglectComments,
                Data = Document.EvidenceOfOneSidedNeglectComments
            },
               new StringDocumentViewerField
            {
                TableRow = divProblemSolvingReasoningWflComments,
                Label = lblProblemSolvingReasoningWflComments,
                Data = Document.ProblemSolvingReasoningWFLComments
            }
        };
        foreach (DocumentViewerField f in FieldPropertiesList)
        {
            f.BindLabelAndSetVisibility();
        }
        //setting heading to visible if any of the fields are filled out
        divCognitiveFunctioning.Visible = (lblIsOriented.Text.HasValue() || lblOrientationMethods.Text.HasValue() || lblAttentionSkillsWfl.Text.HasValue() ||
            lblOrientationComments.Text.HasValue() || lblAttentionSkillsWfl.Text.HasValue() || lblAttentionSkillsWflComments.Text.HasValue() ||
            lblAttentionDeficitAreas.Text.HasValue() || lblAttentionDeficitComments.Text.HasValue() || lblHasEvidenceOfNeglect.Text.HasValue() ||
            lblEvidenceOfNeglectComments.Text.HasValue() || lblMemorySkillsNewLearningWfl.Text.HasValue() || lblMemorySkillsNewLearningWflComments.Text.HasValue() ||
            lblMemoryImpairmentAreas.Text.HasValue() || lblHasPostTraumaticAmnesia.Text.HasValue() || lblPostTraumaticAmnesiaComments.Text.HasValue() ||
            lblMemoryImpairmentComments.Text.HasValue() || lblProblemSolvingReasoningWfl.Text.HasValue() ||
            lblProblemSolvingReasoningImpairmentAreas.Text.HasValue() || lblProblemSolvingReasoningImpairmentComments.Text.HasValue() ||
            lblExecutiveFunctioningWfl.Text.HasValue() || lblExecutiveFunctioningWflComments.Text.HasValue() || lblTaskExecutionChallenges.Text.HasValue() ||
            lblSelfKnowledgeRegulationChallenges.Text.HasValue() || lblExecutiveFunctioningComments.Text.HasValue() || lblCognitiveFunctioningComments.Text.HasValue() ||
            lblIsOrientedComments.Text.HasValue() || lblEvidenceOfOneSidedNeglectComments.Text.HasValue() || lblProblemSolvingReasoningWflComments.Text.HasValue());
    }
}