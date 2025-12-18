<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_CognitiveEvaluationDocumentViewer" Codebehind="CognitiveEvaluationDocumentViewer.ascx.cs" %>
<style>
    .viewerCognitiveEvaluation table > tbody > tr > th {
        color: rgb(85,85,85);
        font-weight: bold;
        font-size: 15px !important;
        text-align: left;
        padding-top: 10px;
        border-bottom: 1px solid rgb(153,153,153);
    }

    .viewerCognitiveEvaluation table > tbody > tr > td {
        padding-bottom: 10px;
    }

        .viewerCognitiveEvaluation table > tbody > tr > td:nth-child(1) {
            font-weight: bold;
            padding-left: 10px;
            padding-right: 10px;
            max-width: 200px;
        }

        .viewerCognitiveEvaluation table > tbody > tr.d0 > td:nth-child(1) {
            font-weight: bold;
            padding-left: 25px;
            padding-right: 10px;
            max-width: 200px;
        }
        
        

        
</style>

<div class="viewerCognitiveEvaluation">
    <table style="width: 100%">
        <tr id="trOrientationSection" runat="server">
            <th colspan="2">Orientation</th>
        </tr>
        <tr id="trOrientedTo" runat="server">
            <td>Oriented to</td>
            <td>
                <asp:Label ID="lblOrientedTo" runat="server"></asp:Label></td>
        </tr>
        <tr id="trOrientationComments" runat="server">
            <td>Orientation Comments</td>
            <td>
                <asp:Label ID="lblOrientationComments" runat="server"></asp:Label></td>
        </tr>

        <tr id="trAttentionalProcessSection" runat="server">
            <th colspan="2">Attentional Process</th>
        </tr>
        <tr id="trFocused" runat="server">
            <td>Focused</td>
            <td>
                <asp:Label ID="lblFocused" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSustained" runat="server">
            <td>Sustained</td>
            <td>
                <asp:Label ID="lblSustained" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSelective" runat="server">
            <td>Selective</td>
            <td>
                <asp:Label ID="lblSelective" runat="server"></asp:Label></td>
        </tr>
        <tr id="trAlternating" runat="server">
            <td>Alternating</td>
            <td>
                <asp:Label ID="lblAlternating" runat="server"></asp:Label></td>
        </tr>
        <tr id="trDivided" runat="server">
            <td>Divided</td>
            <td>
                <asp:Label ID="lblDivided" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trDynamicVariables" runat="server">
            <td>Influenced by dynamic variables</td>
            <td>
                <asp:Label ID="lblDynamicVariables" runat="server"></asp:Label></td>
        </tr>
        <tr id="trChallenges" runat="server">
            <td>Challenges compounded by</td>
            <td>
                <asp:Label ID="lblChallenges" runat="server"></asp:Label></td>
        </tr>
        <tr id="trAttentionalProcessesComments" runat="server">
            <td>Attentional Processes Comments</td>
            <td>
                <asp:Label ID="lblAttentionalProcessesComments" runat="server"></asp:Label></td>
        </tr>


        <tr id="trMemoryFunctionsSection" runat="server">
            <th colspan="2">Memory Functions</th>
        </tr>
        <tr id="trRemote" runat="server">
            <td>Remote</td>
            <td>
                <asp:Label ID="lblRemote" runat="server"></asp:Label></td>
        </tr>
        <tr id="trImmediate" runat="server">
            <td>Immediate</td>
            <td>
                <asp:Label ID="lblImmediate" runat="server"></asp:Label></td>
        </tr>
        <tr id="trWorking" runat="server">
            <td>Working</td>
            <td>
                <asp:Label ID="lblWorking" runat="server"></asp:Label></td>
        </tr>
        <tr id="trEpisodic" runat="server">
            <td>Episodic</td>
            <td>
                <asp:Label ID="lblEpisodic" runat="server"></asp:Label></td>
        </tr>
        <tr id="trProcedural" runat="server">
            <td>Procedural</td>
            <td>
                <asp:Label ID="lblProcedural" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSemantic" runat="server">
            <td>Semantic</td>
            <td>
                <asp:Label ID="lblSemantic" runat="server"></asp:Label></td>
        </tr>
        <tr id="trProspective" runat="server">
            <td>Prospective</td>
            <td>
                <asp:Label ID="lblProspective" runat="server"></asp:Label></td>
        </tr>
        <tr id="trMemoryFunctionsOther" runat="server">
            <td>Other</td>
            <td>
                <asp:Label ID="lblMemoryFunctionsOther" runat="server"></asp:Label></td>
        </tr>
        <tr id="trDeficitscompoundedby" runat="server">
            <td>Deficits compounded by</td>
            <td>
                <asp:Label ID="lblDeficitscompoundedby" runat="server"></asp:Label></td>
        </tr>
        <tr id="trOptimizations" runat="server">
            <td>Optimizations / Strategies</td>
            <td>
                <asp:Label ID="lblOptimizations" runat="server"></asp:Label></td>
        </tr>
        <tr id="trMemoryFunctionComments" runat="server">
            <td>Memory Function Comments</td>
            <td>
                <asp:Label ID="lblMemoryFunctionComments" runat="server"></asp:Label></td>
        </tr>


        <tr id="trLearningAbilitiesSection" runat="server">
            <th colspan="2">New Learning Abilities</th>
        </tr>
        <tr id="trCapacity" runat="server">
            <td>Capacity</td>
            <td>
                <asp:Label ID="lblCapacity" runat="server"></asp:Label></td>
        </tr>
        <tr id="trEfficiency" runat="server">
            <td>Efficiency</td>
            <td>
                <asp:Label ID="lblEfficiency" runat="server"></asp:Label></td>
        </tr>
        <tr id="trEncoding" runat="server">
            <td>Encoding</td>
            <td>
                <asp:Label ID="lblEncoding" runat="server"></asp:Label></td>
        </tr>
        <tr id="trRetrieval" runat="server">
            <td>Retrieval</td>
            <td>
                <asp:Label ID="lblRetrieval" runat="server"></asp:Label></td>
        </tr>
        <tr id="trRecognition" runat="server">
            <td>Recognition</td>
            <td>
                <asp:Label ID="lblRecognition" runat="server"></asp:Label></td>
        </tr>
        <tr id="trRetention" runat="server">
            <td>Retention</td>
            <td>
                <asp:Label ID="lblRetention" runat="server"></asp:Label></td>
        </tr>
        <tr id="trLearningOther" runat="server">
            <td>Other</td>
            <td>
                <asp:Label ID="lblLearningOther" runat="server"></asp:Label></td>
        </tr>
        <tr id="trLearningOptimizations" runat="server">
            <td>Optimizations / Strategies</td>
            <td>
                <asp:Label ID="lblLearningOptimizations" runat="server"></asp:Label></td>
        </tr>
        <tr id="trNewLearningAbilitiesComments" runat="server">
            <td>New Learning Abilities Comments</td>
            <td>
                <asp:Label ID="lblNewLearningAbilitiesComments" runat="server"></asp:Label></td>
        </tr>


        <tr id="trProblemSolvingSection" runat="server">
            <th colspan="2">Problem Solving/Reasoning/Concept Formation</th>
        </tr>
        <tr id="trBasicReasoning" runat="server">
            <td>Basic Reasoning</td>
            <td>
                <asp:Label ID="lblBasicReasoning" runat="server"></asp:Label></td>
        </tr>
        <tr id="trCreativeThinking" runat="server">
            <td>Creative Thinking</td>
            <td>
                <asp:Label ID="lblCreativeThinking" runat="server"></asp:Label></td>
        </tr>
        <tr id="trDecisionMaking" runat="server">
            <td>Decision Making</td>
            <td>
                <asp:Label ID="lblDecisionMaking" runat="server"></asp:Label></td>
        </tr>
        <tr id="trCriticalThinking" runat="server">
            <td>Critical Thinking</td>
            <td>
                <asp:Label ID="lblCriticalThinking" runat="server"></asp:Label></td>
        </tr>
        <tr id="trHighLevelReasoningProcesses" runat="server">
            <td>High Level Reasoning Processes</td>
            <td>
                <asp:Label ID="lblHighLevelReasoningProcesses" runat="server"></asp:Label></td>
        </tr>
        <tr id="trConceptFormation" runat="server">
            <td>Concept Formation</td>
            <td>
                <asp:Label ID="lblConceptFormation" runat="server"></asp:Label></td>
        </tr>
        <tr id="trCompoundedby" runat="server">
            <td>Compounded by</td>
            <td>
                <asp:Label ID="lblCompoundedby" runat="server"></asp:Label></td>
        </tr>
        <tr id="trProblemSolvingComments" runat="server">
            <td>Problem Solving/Reasoning/Concept Formation Comments</td>
            <td>
                <asp:Label ID="lblProblemSolvingComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trExecutiveFunctionsSection" runat="server">
            <th colspan="2">Executive Functions</th>
        </tr>
        <tr id="trTaskExecution" runat="server">
            <td>Task Execution</td>
        </tr>
        <tr id="trGoalSetting" runat="server" class="d0">
            <td>Goal Setting</td>
            <td>
                <asp:Label ID="lblGoalSetting" runat="server"></asp:Label></td>
        </tr>
        <tr id="trOrganization" runat="server" class="d0">
            <td>Organization</td>
            <td>
                <asp:Label ID="lblOrganization" runat="server"></asp:Label></td>
        </tr>
        <tr id="trPlanning" runat="server" class="d0">
            <td>Planning</td>
            <td>
                <asp:Label ID="lblPlanning" runat="server"></asp:Label></td>
        </tr>
        <tr id="trInitiation" runat="server" class="d0">
            <td>Initiation</td>
            <td>
                <asp:Label ID="lblInitiation" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSetMaintenance" runat="server"  class="d0">
            <td>Set Maintenance</td>
            <td>
                <asp:Label ID="lblSetMaintenance" runat="server"></asp:Label></td>
        </tr>
        <tr id="trMentalFlexibility" runat="server" class="d0">
            <td>Mental Flexibility</td>
            <td>
                <asp:Label ID="lblMentalFlexibility" runat="server"></asp:Label></td>
        </tr>
        <tr id="trTaskExecutionOther" runat="server" class="d0">
            <td>Other</td>
            <td>
                <asp:Label ID="lblTaskExecutionOther" runat="server"></asp:Label></td>
        </tr>
        <tr id="trTaskExecutionComments" runat="server" class="d0">
            <td>Task Execution Comments</td>
            <td>
                <asp:Label ID="lblTaskExecutionComments" runat="server"></asp:Label></td>
        </tr>
        <tr></tr>


        <tr id="trSelfKnowledgeSection" runat="server">
            <td><br />Self-Knowledge and Regulation</td>
        </tr>
        <tr id="trResponseInhibition" runat="server" class="d0">
            <td>Response Inhibition</td>
            <td>
                <asp:Label ID="lblResponseInhibition" runat="server"></asp:Label></td>
        </tr>
        <tr id="trTaskPerseverance" runat="server" class="d0">
            <td>Task Perseverance</td>
            <td>
                <asp:Label ID="lblTaskPerseverance" runat="server"></asp:Label></td>
        </tr>
        <tr id="trDeficitAwareness" runat="server" class="d0">
            <td>Deficit Awareness</td>
            <td>
                <asp:Label ID="lblDeficitAwareness" runat="server"></asp:Label></td>
        </tr>
        <tr id="trStrategicBehavior" runat="server" class="d0">
            <td>Strategic Behavior</td>
            <td>
                <asp:Label ID="lblStrategicBehavior" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSelfMonitoring" runat="server" class="d0">
            <td>Self-Monitoring</td>
            <td>
                <asp:Label ID="lblSelfMonitoring" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSelfEvaluation" runat="server" class="d0">
            <td>Self-Evaluation</td>
            <td>
                <asp:Label ID="lblSelfEvaluation" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSelfKnowledgeOther" runat="server" class="d0">
            <td>Other</td>
            <td>
                <asp:Label ID="lblSelfKnowledgeOther" runat="server"></asp:Label></td>
        </tr>
        <tr id="trSelfKnowledgeComments" runat="server" class="d0">
            <td>Self-Knowledge and Regulation Comments</td>
            <td>
                <asp:Label ID="lblSelfKnowledgeComments" runat="server"></asp:Label></td>
        </tr>
    </table>
</div>