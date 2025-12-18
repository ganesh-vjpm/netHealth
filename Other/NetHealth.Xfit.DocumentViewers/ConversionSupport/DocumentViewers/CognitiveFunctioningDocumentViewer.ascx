<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CognitiveFunctioningDocumentViewer.ascx.cs" Inherits="DocumentViewers_CognitiveFunctioningDocumentViewer" %>
<style type="text/css">
    dt.sectionTitle {
        border-bottom: 1px solid #DDD;
        margin-top: 15px;
        margin-bottom: 5px;
        font-size: 16px;
        font-weight: bold;
    }

    .cognitiveFunctioningDocumentViewer dt {
        font-weight: bold;
    }
</style>

<div class="cognitiveFunctioningDocumentViewer">
    <dl>
        <dt id="divCognitiveFunctioning" class="sectionTitle" runat="server">Acute Cognitive Evaluation</dt>

        <dt id="divIsOriented" runat="server">Oriented X4</dt>
        <dd>
            <asp:Label ID="lblIsOriented" runat="server"></asp:Label>
        </dd>
        <dt id="divIsOrientedComments" runat="server">Oriented X4 Comments</dt>
        <dd>
            <asp:Label ID="lblIsOrientedComments" runat="server" />
        </dd>

        <dt id="divOrientationMethods" runat="server">Oriented To</dt>
        <dd>
            <asp:Label ID="lblOrientationMethods" runat="server"></asp:Label></dd>

        <dt id="divOrientationComments" runat="server">Orientation Comments</dt>
        <dd>
            <asp:Label ID="lblOrientationComments" runat="server"></asp:Label></dd>

        <dt id="divAttentionSkillsWfl" runat="server">Attention Skills: WFL</dt>
        <dd>
            <asp:Label ID="lblAttentionSkillsWfl" runat="server"></asp:Label></dd>

        <dt id="divAttentionSkillsWflComments" runat="server">Attention Skills: WFL Comments</dt>
        <dd>
            <asp:Label ID="lblAttentionSkillsWflComments" runat="server"></asp:Label></dd>

        <dt id="divAttentionDeficitAreas" runat="server">Attention Deficits Noted In</dt>
        <dd>
            <asp:Label ID="lblAttentionDeficitAreas" runat="server"></asp:Label></dd>

        <dt id="divAttentionDeficitComments" runat="server">Attention Skills Comments</dt>
        <dd>
            <asp:Label ID="lblAttentionDeficitComments" runat="server"></asp:Label></dd>

        <dt id="divHasEvidenceOfNeglect" runat="server">Evidence Of Neglect</dt>
        <dd>
            <asp:Label ID="lblHasEvidenceOfNeglect" runat="server"></asp:Label></dd>

        <dt id="divEvidenceOfNeglectComments" runat="server">Evidence Of One-Sided Neglect Comments</dt>
        <dd>
            <asp:Label ID="lblEvidenceOfNeglectComments" runat="server"></asp:Label></dd>

         <dt id="divEvidenceOfOneSidedNeglectComments" runat="server">Evidence Of One-Sided Neglect Comments</dt>
        <dd>
            <asp:Label ID="lblEvidenceOfOneSidedNeglectComments" runat="server"></asp:Label></dd>


        <dt id="divMemorySkillsNewLearningWfl" runat="server">Memory/New Learning Skills: WFL</dt>
        <dd>
            <asp:Label ID="lblMemorySkillsNewLearningWfl" runat="server"></asp:Label></dd>
        <dt id="divMemorySkillsNewLearningWflComments" runat="server">Memory/New Learning Skills: WFL Comments</dt>
        <dd>
            <asp:Label ID="lblMemorySkillsNewLearningWflComments" runat="server"></asp:Label></dd>
        <dt id="divMemoryImpairmentAreas" runat="server">Memory Impairment Evident In</dt>
        <dd>
            <asp:Label ID="lblMemoryImpairmentAreas" runat="server"></asp:Label></dd>

        <dt id="divHasPostTraumaticAmnesia" runat="server">Post-Traumatic Amnesia Present</dt>
        <dd>
            <asp:Label ID="lblHasPostTraumaticAmnesia" runat="server"></asp:Label></dd>

        <dt id="divPostTraumaticAmnesiaComments" runat="server">Post-Traumatic Amnesia Comments</dt>
        <dd>
            <asp:Label ID="lblPostTraumaticAmnesiaComments" runat="server"></asp:Label></dd>

        <dt id="divMemoryImpairmentComments" runat="server">Memory/New Learning Skills Comments</dt>
        <dd>
            <asp:Label ID="lblMemoryImpairmentComments" runat="server"></asp:Label></dd>

        <dt id="divProblemSolvingReasoningWfl" runat="server">Problem Solving/Reasoning Abilities: WFL</dt>
        <dd>
            <asp:Label ID="lblProblemSolvingReasoningWfl" runat="server"></asp:Label></dd>

         <dt id="divProblemSolvingReasoningWflComments" runat="server">Problem Solving/Reasoning Abilities: WFL Comments</dt>
         <dd>
            <asp:Label ID="lblProblemSolvingReasoningWflComments" runat="server"></asp:Label></dd>

        <dt id="divProblemSolvingReasoningImpairmentAreas" runat="server">Impairments in Problem Solving/Reasoning Noted In</dt>
        <dd>
            <asp:Label ID="lblProblemSolvingReasoningImpairmentAreas" runat="server"></asp:Label></dd>

        <dt id="divProblemSolvingReasoningImpairmentComments" runat="server">Problem Solving/Reasoning Abilities Comments</dt>
            <dd>
                <asp:Label ID="lblProblemSolvingReasoningImpairmentComments" runat="server"></asp:Label></dd>

        <dt id="divExecutiveFunctioningWfl" runat="server">Executive Functioning: WFL</dt>
            <dd>
                <asp:Label ID="lblExecutiveFunctioningWfl" runat="server"></asp:Label></dd>
        <dt id="divExecutiveFunctioningWflComments" runat="server">Executive Functioning: WFL Comments</dt>
        <dd>
            <asp:Label ID="lblExecutiveFunctioningWflComments" runat="server"></asp:Label></dd>
        <dt id="divTaskExecutionChallenges" runat="server">Observed Challenges in Task Execution</dt>
            <dd>
                <asp:Label ID="lblTaskExecutionChallenges" runat="server"></asp:Label></dd>
        
        <dt id="divSelfKnowledgeRegulationChallenges" runat="server">Observed Challenges in Self-Knowledge and Regulation</dt>
            <dd>
                <asp:Label ID="lblSelfKnowledgeRegulationChallenges" runat="server"></asp:Label></dd>
        
        <dt id="divExecutiveFunctioningComments" runat="server">Executive Functioning Comments</dt>
            <dd>
                <asp:Label ID="lblExecutiveFunctioningComments" runat="server"></asp:Label></dd>
        
        <dt id="divCognitiveFunctioningComments" runat="server">Cognitive Evaluation Comments</dt>
            <dd>
                <asp:Label ID="lblCognitiveFunctioningComments" runat="server"></asp:Label></dd>
        
    </dl>
</div>
