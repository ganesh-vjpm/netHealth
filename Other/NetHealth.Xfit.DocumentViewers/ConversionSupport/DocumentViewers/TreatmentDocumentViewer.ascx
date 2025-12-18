<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_TreatmentDocumentViewer" Codebehind="TreatmentDocumentViewer.ascx.cs" %>
<style>
    .viewerTreatment .viewerTreatmentSection {
        padding-top: 10px;
    }
     .viewerTreatment .viewerTreatmentSection .tableEducationArea {
         width: 100%;
         padding-left: 15px;
         border-bottom: 1px solid;
     }
    .viewerTreatment .viewerTreatmentSection .tableEducationArea thead td {
        text-align: left;
        font-weight: bold;
        padding-bottom: 10px;
    }
    .viewerTreatment .viewerTreatmentSection .tableEducationArea tbody td {
        padding-right: 10px;
        padding-bottom: 10px;
    }
    .viewerTreatment .viewerTreatmentSection table {
        width: 100%;
        padding-left: 15px;
    }
    .viewerTreatment .viewerTreatmentSection .viewerTreatmentSectionHeading {
        font-weight: bold;
        margin-top: 15px;
    }
    .divPTAOTASection{
        padding:0 0 5px 15px !important;
    }
    .PTAOTAMinutes{
        float:right;
    }
    .viewerTable tbody > tr > td:nth-child(1) {
        font-weight: bold;
        padding-left: 10px;
        padding-right: 10px;
        max-width: 200px;
   }
</style>
<div class="viewerTreatment">
    <table id="trCotreated" runat="server" class="viewerTable">
        <tr><td><asp:Label runat="server" ID="lblCotreatedText" /></td>
            <td><asp:Label runat="server" ID="lblCoTreated" /></td>
        </tr>
    </table>


<div class="viewerTreatmentSection" id="divTreatmentActivities" runat="server">
    <span id="spnTreatmentActivities" class="viewerTreatmentSectionHeading" runat="server">Treatment Activities</span>
    <asp:Repeater runat="server" ID="rptTreatmentActivities" OnItemDataBound="rptTreatmentActivities_OnItemDataBound">
        <ItemTemplate>
            <table>
                <thead>
                    <tr id="trGoalName" runat="server" colspan="3">
                        <td id="tdGoalName" style="font-weight: bold" colspan="3">
                            <asp:Label runat="server" ID="lblGoalName"></asp:Label>
                        </td>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td id="tdTreatmentActivities_TargetSkill_TreatmentTask" runat="server" style="width: 25%">
                            <table style="width: 100%">
                                <tr id="trTargetSkills" runat="server">
                                    <td style="padding-bottom: 20px">
                                        <table style="padding: 0px">
                                            <tr id="trTargetSkillHeader" runat="server">
                                                <td id="tdTargetSkillHeader">
                                                    <span style="font-weight: bold">Target Skill</span>
                                                </td>
                                            </tr>
                                            <asp:Repeater runat="server" ID="rptTreatmentActivities_TargetSkill" OnItemDataBound="rptTreatmentActivities_TargetSkill_OnItemDataBound">
                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblTreatmentActivities_TargetSkill" runat="server"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="trTreatmentTaskHeader" runat="server">
                                    <td id="tdTreatmentTaskHeader">
                                        <span style="font-weight: bold;">Treatment Task</span>
                                    </td>
                                </tr>
                                <tr id="trTreatmentTask" runat="server">
                                    <td>
                                        <asp:Label ID="lblTreatmentActivities_TreatmentTask" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td id="tdTreatmentActivities_Complexity_Cueing" runat="server" style="width: 25%">
                            <table style="width: 100%">
                                <tr id="trComplexity" runat="server">
                                    <td style="padding-bottom: 20px">
                                        <table style="padding: 0px">
                                            <tr id="trComplexityHeader" runat="server">
                                                <td>
                                                    <span style="font-weight: bold">Complexity</span>
                                                </td>
                                            </tr>
                                            <asp:Repeater runat="server" ID="rptTreatmentActivities_Complexity" OnItemDataBound="rptTreatmentActivities_Complexity_OnItemDataBound">
                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblTreatmentActivities_Complexity" runat="server"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="trCueingHeader" runat="server">
                                    <td>
                                        <span style="font-weight: bold">Cueing</span>
                                    </td>
                                </tr>
                                <asp:Repeater runat="server" ID="rptTreatmentActivities_Cueing" OnItemDataBound="rptTreatmentActivities_Cueing_OnItemDataBound">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblTreatmentActivities_Cueing" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </table>
                        </td>
                        <td id="tdTreatmentActivities_Performance_Comments_PlanForNextSession" runat="server" style="width: 50%">
                            <table style="width: 100%">
                                <tr id="trTreatmentActivities_PerformanceCommentsRow" runat="server">
                                    <td style="padding-bottom:20px;">
                                        <table style="padding: 0px">
                                            <tr id="trTreatmentActivities_PerformanceCommentsHeader" runat="server">
                                                <td>
                                                    <span style="font-weight: bold">Performance/Comments
                                                    </span>
                                                </td>
                                            </tr>
                                            <tr id="trTreatmentActivities_PerformanceCommentsScores" runat="server">
                                                <td>
                                                    <asp:Label ID="lblTreatmentActivities_Performance" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="trTreatmentActivities_PerformanceComments" runat="server">
                                                <td>
                                                    <asp:Label ID="lblTreatmentActivities_Comments" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="trTreatmentActivities_PlanForNextSession" runat="server">
                                    <td id="tdPlanForNextSessionHeader">
                                        <span style="font-weight: bold">Plan for Next Session</span>
                                    </td>
                                </tr>
                                <asp:Repeater runat="server" ID="rptTreatmentActivities_PlanForNextSession" OnItemDataBound="rptTreatmentActivities_PlanForNextSession_OnItemDataBound">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblTreatmentActivities_PlanForNextSession" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </table>
                        </td>
                    </tr>
                </tbody>
            </table>
        </ItemTemplate>
    </asp:Repeater>
</div>

<div class="viewerTreatmentSection" id="divExercises" runat="server">
    <span id="spnExercises" runat="server" class="viewerTreatmentSectionHeading">Exercise & Other Interventions</span>
    <div id="divPTAOTAExerciseAssitant" runat="server"  class="divPTAOTASection" visible="false">
        <span id="spanPTAOTAAssitant" runat="server"><%= PTAOTAAssitantLabel %></span>
        <asp:Repeater runat="server" ID="rptExerciseCpt4CodeGroupAssistant" OnItemDataBound="rptExerciseCpt4CodeGroupAssistant_OnItemDataBound">
            <HeaderTemplate>
                <table>
                    <thead>
                       <tr>
                            <th style="text-align:left;"><%= PTAOTADescriptionHeader %></th>
                            <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                       </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>
                    <tr>
                        <td>
                            <asp:Label ID="lblExerciseCpt4CodeGroupAssistantCPT4Description" runat="server"></asp:Label>
                        </td>
                         <td style="text-align:center;float:right;">
                            <asp:Label ID="lblExerciseCpt4CodeGroupAssistantNumberOfMinutes" runat="server"></asp:Label>
                        </td>
                    </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
     <div id="divPTAOTAExercise" runat="server"  class="divPTAOTASection" visible="false">
        <span id="spnPTAOTAExercise" runat="server"><%= PTAOTALabel %></span>
        <asp:Repeater runat="server" ID="rptExerciseCpt4CodeGroup" OnItemDataBound="rptExerciseCpt4CodeGroup_OnItemDataBound">
            <HeaderTemplate>
                <table>
                    <thead>
                       <tr>
                            <th style="text-align:left;"><%= PTAOTADescriptionHeader %></th>
                            <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                       </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>
                    <tr>
                        <td>
                            <asp:Label ID="lblExerciseCpt4CodeGroupCPT4Description" runat="server"></asp:Label>
                        </td>
                         <td style="text-align:center;float:right;">
                            <asp:Label ID="lblExerciseCpt4CodeGroupNumberOfMinutes" runat="server"></asp:Label>
                        </td>
                    </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
    <asp:Repeater runat="server" ID="rptExercises" OnItemDataBound="rptExercises_OnItemDataBound">
        <HeaderTemplate>
            <table>
                <tr>
                    <td style="font-weight: bold;">Exercise&#47;Intervention
                    </td>
                    <td id="tdSideHeader" runat="server" style="font-weight: bold;">Side(s)
                    </td>
                    <td style="font-weight: bold; padding-left: 5px">Parameters
                    </td>
                    <td style="font-weight: bold; text-align: right;">Sets/
                    </td>
                    <td style="font-weight: bold; text-align: left">Reps
                    </td>
                    <td style="font-weight: bold; padding-left: 5px">Therapy Setting
                    </td>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <asp:Label runat="server" ID="lblExerciseText"></asp:Label>
                </td>
                <td id="tdSide" runat="server">
                    <asp:Label runat="server" ID="lblSide"></asp:Label>
                </td>
                <td style="padding-left: 5px">
                    <asp:Label runat="server" ID="lblParameters"></asp:Label>
                </td>
                <td style="text-align: right;">
                    <asp:Label runat="server" ID="lblSets"></asp:Label>/
                </td>
                <td style="text-align: left;">
                    <asp:Label runat="server" ID="lblReps"></asp:Label>
                </td>
                <td style="padding-left: 5px">
                    <asp:Label runat="server" ID="lblPerformed"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
    <table id="tblExerciseComments" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Exercise&#47;Intervention Comments
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblExerciseComments"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div id="divFunctionalTraining" class="viewerTreatmentSection" runat="server">
    <span id="spnFunctionalTraining" runat="server" class="viewerTreatmentSectionHeading">Functional Training</span>
    <div id="divPTAOTAFunctionalTrainingAssitant" runat="server"  class="divPTAOTASection" visible="false">
        <span id="spanPTAOTAFunctionalTrainingAssitant" runat="server"><%= PTAOTAAssitantLabel %></span>
        <asp:Repeater runat="server" ID="rptFunctionalTrainingCpt4CodeGroupAssistant" OnItemDataBound="rptFunctionalTrainingCpt4CodeGroupAssistant_OnItemDataBound">
            <HeaderTemplate>
                <table>
                    <thead>
                       <tr>
                            <th style="text-align:left;"><%= PTAOTADescriptionHeader %></th>
                            <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                       </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>
                    <tr>
                        <td>
                            <asp:Label ID="lblFunctionalTrainingCpt4CodeGroupAssistantCPT4Description" runat="server"></asp:Label>
                        </td>
                         <td style="text-align:center;float:right;">
                            <asp:Label ID="lblFunctionalTrainingCpt4CodeGroupAssistantNumberOfMinutes" runat="server"></asp:Label>
                        </td>
                    </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
     <div id="divPTAOTAFunctionalTraining" runat="server"  class="divPTAOTASection" visible="false">
        <span id="spanPTAOTAFunctionalTraining" runat="server"><%= PTAOTALabel %></span>
        <asp:Repeater runat="server" ID="rptFunctionalTrainingCpt4CodeGroup" OnItemDataBound="rptFunctionalTrainingCpt4CodeGroup_OnItemDataBound">
            <HeaderTemplate>
                <table>
                    <thead>
                       <tr>
                            <th style="text-align:left;"><%= PTAOTADescriptionHeader %></th>
                            <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                       </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>
                    <tr>
                        <td>
                            <asp:Label ID="lblFunctionalTrainingCpt4CodeGroupCPT4Description" runat="server"></asp:Label>
                        </td>
                         <td style="text-align:center;float:right;">
                            <asp:Label ID="lblFunctionalTrainingCpt4CodeGroupNumberOfMinutes" runat="server"></asp:Label>
                        </td>
                    </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
    <table id="tblFunctionalTrainingFocus" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Functional Training Focus
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblFunctionalTrainingFocus"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblFunctionalTrainingComments" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Functional Training Comments
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblFunctionalTrainingComments"></asp:Label>
            </td>
        </tr>
    </table>

</div>

<div id="divManualTherapy" class="viewerTreatmentSection" runat="server">
    <span id="spnManualTherapy" runat="server" class="viewerTreatmentSectionHeading">Manual Therapy</span>
    <div id="divPTAOTAManualTherapyAssitant" runat="server"  class="divPTAOTASection" visible="false">
        <span id="spanPTAOTAManualTherapyAssitant" runat="server"><%= PTAOTAAssitantLabel %></span>
        <asp:Repeater runat="server" ID="rptManualTherapyCpt4CodeGroupAssistant" OnItemDataBound="rptManualTherapyCpt4CodeGroupAssistant_OnItemDataBound">
            <HeaderTemplate>
                <table>
                    <thead>
                       <tr>
                            <th style="text-align:left;"><%= PTAOTADescriptionHeader %></th>
                            <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                       </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>
                    <tr>
                        <td>
                            <asp:Label ID="lblManualTherapyCpt4CodeGroupAssistantCPT4Description" runat="server"></asp:Label>
                        </td>
                         <td style="text-align:center;float:right;">
                            <asp:Label ID="lblManualTherapyCpt4CodeGroupAssistantNumberOfMinutes" runat="server"></asp:Label>
                        </td>
                    </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
     <div id="divPTAOTAManualTherapy" runat="server"  class="divPTAOTASection" visible="false">
        <span id="spnPTAOTAManualTherapy" runat="server"><%= PTAOTALabel %></span>
        <asp:Repeater runat="server" ID="rptManualTherapyCpt4CodeGroup" OnItemDataBound="rptManualTherapyCpt4CodeGroup_OnItemDataBound">
            <HeaderTemplate>
                <table>
                    <thead>
                       <tr>
                            <th style="text-align:left;"><%= PTAOTADescriptionHeader %></th>
                            <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                       </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>
                    <tr>
                        <td>
                            <asp:Label ID="lblManualTherapyCpt4CodeGroupCPT4Description" runat="server"></asp:Label>
                        </td>
                         <td style="text-align:center;float:right;">
                            <asp:Label ID="lblManualTherapyCpt4CodeGroupNumberOfMinutes" runat="server"></asp:Label>
                        </td>
                    </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
    <table id="tblSoftTissueDeepTissueMobilization" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Soft Tissue/Deep Tissue Mobilization
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblSoftTissueDeepTissueMobilization"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblMyofascialRelease" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Myofascial Release
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblMyofascialRelease"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblJointMobilization" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Joint Mobilization
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblJointMobilization"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblPositionalReleaseTherapy" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Positional Release Therapy
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblPositionalReleaseTherapy"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblMuscleEnergy" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Muscle Energy
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblMuscleEnergy"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblCraniosacralTherapy" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Craniosacral Therapy
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblCraniosacralTherapy"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblDryNeedling" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Dry Needling
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblDryNeedling"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div id="divModalities" class="viewerTreatmentSection" runat="server">
    <span id="spnModalities" runat="server" class="viewerTreatmentSectionHeading">Modality</span>
    <div id="divPTAOTAModalitiesAssitant" runat="server"  class="divPTAOTASection" visible="false">
        <span id="spanPTAOTAModalitiesAssitant" runat="server"><%= PTAOTAAssitantLabel %></span>
        <asp:Repeater runat="server" ID="rptModalitiesCpt4CodeGroupAssistant" OnItemDataBound="rptModalitiesCpt4CodeGroupAssistant_OnItemDataBound">
            <HeaderTemplate>
                <table>
                    <thead>
                       <tr>
                            <th style="text-align:left;"><%= PTAOTADescriptionHeader %></th>
                            <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                       </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>
                    <tr>
                        <td>
                            <asp:Label ID="lblModalitiesCpt4CodeGroupAssistantCPT4Description" runat="server"></asp:Label>
                        </td>
                         <td style="text-align:center;float:right;">
                            <asp:Label ID="lblModalitiesCpt4CodeGroupAssistantNumberOfMinutes" runat="server"></asp:Label>
                        </td>
                    </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
     <div id="divPTAOTAModalities" runat="server"  class="divPTAOTASection" visible="false">
        <span id="spnPTAOTAModalities" runat="server"><%= PTAOTALabel %></span>
        <asp:Repeater runat="server" ID="rptModalitiesCpt4CodeGroup" OnItemDataBound="rptModalitiesCpt4CodeGroup_OnItemDataBound">
            <HeaderTemplate>
                <table>
                    <thead>
                       <tr>
                            <th style="text-align:left;"><%= PTAOTADescriptionHeader %></th>
                            <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                       </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>
                    <tr>
                        <td>
                            <asp:Label ID="lblModalitiesCpt4CodeGroupCPT4Description" runat="server"></asp:Label>
                        </td>
                         <td style="text-align:center;float:right;">
                            <asp:Label ID="lblModalitiesCpt4CodeGroupNumberOfMinutes" runat="server"></asp:Label>
                        </td>
                    </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
    <asp:Repeater runat="server" ID="rptModalities" OnItemDataBound="rptModalities_OnItemDataBound">
        <HeaderTemplate>
            <table>
                <tr>
                    <td style="font-weight: bold;">Modality
                    </td>
                    <td style="font-weight: bold; min-width: 60px; padding-left: 10px">Side(s)
                    </td>
                    <td style="font-weight: bold;">Parameters
                    </td>
                    <td style="font-weight: bold;">Tolerance/Response
                    </td>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <asp:Label runat="server" ID="lblModalitiesText"></asp:Label>
                </td>
                <td style="min-width: 60px; padding-left: 10px">
                    <asp:Label runat="server" ID="lblModalitiesSide"></asp:Label>
                </td>
                <td>
                    <asp:Label runat="server" ID="lblLocationsDuration"></asp:Label>
                </td>
                <td>
                    <asp:Label runat="server" ID="lblToleranceResponse"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
    <table id="tblModalityComments" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Modality Comments
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblModalityComments"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div class="viewerTreatmentSection" id="divEducation" runat="server">
    <span id="spnEducation" runat="server" class="viewerTreatmentSectionHeading">Education<br /></span>
    <!-- Deprecated after 12.10.2016 release. Replaced with rptEducation -->
     <div id="divPTAOTAEducationAssitant" runat="server"  class="divPTAOTASection" visible="false">
        <span id="spanPTAOTAEducationAssitant" runat="server"><%= PTAOTAAssitantLabel %></span>
        <asp:Repeater runat="server" ID="rptEducationCpt4CodeGroupAssistant" OnItemDataBound="rptEducationCpt4CodeGroupAssistant_OnItemDataBound">
            <HeaderTemplate>
                <table>
                    <thead>
                       <tr>
                            <th style="text-align:left;"><%= PTAOTADescriptionHeader %></th>
                            <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                       </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>
                    <tr>
                        <td>
                            <asp:Label ID="lblEducationCpt4CodeGroupAssistantCPT4Description" runat="server"></asp:Label>
                        </td>
                         <td style="text-align:center;float:right;">
                            <asp:Label ID="lblEducationCpt4CodeGroupAssistantNumberOfMinutes" runat="server"></asp:Label>
                        </td>
                    </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
     <div id="divPTAOTAEducation" runat="server"  class="divPTAOTASection" visible="false">
        <span id="spnPTAOTAEducation" runat="server"><%= PTAOTALabel %></span>
        <asp:Repeater runat="server" ID="rptEducationCpt4CodeGroup" OnItemDataBound="rptEducationCpt4CodeGroup_OnItemDataBound">
            <HeaderTemplate>
                <table>
                    <thead>
                       <tr>
                            <th style="text-align:left;"><%= PTAOTADescriptionHeader %></th>
                            <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                       </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>
                    <tr>
                        <td>
                            <asp:Label ID="lblEducationCpt4CodeGroupCPT4Description" runat="server"></asp:Label>
                        </td>
                         <td style="text-align:center;float:right;">
                            <asp:Label ID="lblEducationCpt4CodeGroupNumberOfMinutes" runat="server"></asp:Label>
                        </td>
                    </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
    <table id="tblEducation" runat="server" style="width: 75%;">
        <tr>
            <td style="font-weight: bold; width: 50%;">Education Topics Addressed</td>
            <td style="font-weight: bold; width: 50%;">Addressed with</td>
        </tr>
        <tr id="trAssistivieDeviceUse" runat="server">
            <td>Assistive device use</td>
            <td>
                <asp:Label runat="server" ID="lblAssistivieDeviceUse"></asp:Label></td>
        </tr>
        <tr id="trDiseaseProcessProgression" runat="server">
            <td>Disease process/progression</td>
            <td>
                <asp:Label runat="server" ID="lblDiseaseProcessProgression"></asp:Label></td>
        </tr>
        <tr id="trHomeExerciseProgram" runat="server">
            <td>Home exercise program</td>
            <td>
                <asp:Label runat="server" ID="lblHomeExerciseProgram"></asp:Label></td>
        </tr>
        <tr id="trOrthoticSplineCareAndUse" runat="server">
            <td>Orthotic/splint care and use</td>
            <td>
                <asp:Label runat="server" ID="lblOrthoticSplineCareAndUse"></asp:Label></td>
        </tr>
        <tr id="trPainManagementTechniques" runat="server">
            <td>Pain management techniques</td>
            <td>
                <asp:Label runat="server" ID="lblPainManagementTechniques"></asp:Label></td>
        </tr>
        <tr id="trProstheticCareAndUse" runat="server">
            <td>Prosthetic care and use</td>
            <td>
                <asp:Label runat="server" ID="lblProstheticCareAndUse"></asp:Label></td>
        </tr>
        <tr id="trSafetyMeasures" runat="server">
            <td>Safety measures</td>
            <td>
                <asp:Label runat="server" ID="lblSafetyMeasures"></asp:Label></td>
        </tr>
        <tr id="trOtherEducationTopic" runat="server">
            <td>
                <asp:Label runat="server" ID="lblOtherEducationTopicTitle"></asp:Label></td>
            <td>
                <asp:Label runat="server" ID="lblOtherEducationTopic"></asp:Label></td>
        </tr>
    </table>
    <!-- -->

    <asp:Repeater ID="rptEducation" runat="server" OnItemDataBound="rptEducation_OnItemDataBound">
        <ItemTemplate>
            <asp:Label id="lblEducationArea" runat="server" style="padding-left: 15px; font-weight: bold;"></asp:Label>
            <asp:Repeater ID="rptEducationArea" runat="server" OnItemDataBound="rptEducationArea_OnItemDataBound">
                <HeaderTemplate>
                    <table class="tableEducationArea" id="tblEducationAreaItems">
                        <thead>
                            <td></td>
                            <td>Recipient</td>
                            <td>Mode of Presentation</td>
                            <td>Response to Education</td>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
                <ItemTemplate>
                    <tr>
                    <td style="width: 200px;"><asp:Label runat="server" ID="lblEducationAreaItem"></asp:Label></td>
                    <td style="width: 100px;"><asp:Label runat="server" ID="lblEducationAreaItemRecipient"></asp:Label></td>
                    <td style="width: 100px;"><asp:Label runat="server" ID="lblEducationAreaItemModeOfPresentation"></asp:Label></td>
                    <td><asp:Label runat="server" ID="lblEducationAreaItemResponseToEducation"></asp:Label></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </ItemTemplate>
    </asp:Repeater>
    <table id="tblEducationComments" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Education Comments
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblEducationComments"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div id="divHomeProgramsAssignmentsGiven" class="viewerTreatmentSection" runat="server">
    <span id="spnHomeProgramsAssignmentsGiven" runat="server" class="viewerTreatmentSectionHeading">Home Programs/Assignments Given</span>
    <table id="tblHomeProgramsAssignmentsGiven" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Home Programs/Assignments Given Comments
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblHomeProgramsAssignmentsGiven"></asp:Label>
            </td>
        </tr>
    </table>
</div>

    <asp:Repeater runat="server" ID="rptrTreatmentGoalAgreement" OnItemDataBound="rptrTreatmentGoalAgreement_ItemDataBound">
        <HeaderTemplate>
            <table>
            <tr id="trTreatmentplanReviewed" runat="server">
                <td><b>Treatment plan was reviewed with:</b>
                    <asp:Label ID="lblTreatmentplanReviewed" runat="server"></asp:Label></td>
             </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <span>Goal agreement was</span>
                    <span><%# DataBinder.Eval(Container.DataItem, "Status") %></span>
                    <span>from the</span>
                    <span><%# DataBinder.Eval(Container.DataItem, "ReviewedWith") %>.</span>
                </td>
            </tr>
         </ItemTemplate>
         <FooterTemplate></table></FooterTemplate>
    </asp:Repeater>
    <br />
    <table class="viewerTable">
        <tr id="trGoalAgreementComments" runat="server"><td>Treatment Plan and Goal Agreement Comments:</td><td><asp:Label runat="server" ID="lblGoalAgreementComments" /></td></tr>
        <tr id="trPatientReturnedTo" runat="server"><td>Patient returned to:</td><td><asp:Label runat="server" ID="lblPatientReturnedTo" /></td></tr>
        <tr id="trPatientLeftWith" runat="server"><td>Patient Left with:</td><td><asp:Label runat="server" ID="lblPatientLeftWith" /></td></tr>
        <tr id="trNeedsWithinReach" runat="server"><td>Needs within reach:</td><td><asp:Label runat="server" ID="lblNeedsWithinReach" /></td></tr>
        <tr id="trNurseInformedStatus" runat="server"><td>Nurse informed status:</td><td><asp:Label runat="server" ID="lblNurseInformedStatus" /></td></tr>
    </table>
</div>