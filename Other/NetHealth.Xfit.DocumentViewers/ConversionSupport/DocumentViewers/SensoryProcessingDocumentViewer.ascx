<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_SensoryProcessingDocumentViewer" Codebehind="SensoryProcessingDocumentViewer.ascx.cs" %>
<style>
    .borderTable td {
        border: 1px solid black;
        border-collapse: collapse;
    }
     .PTAOTA {
        width: 100%;
        padding-left: 10px;
    }

    .PTAOTAMinutes {
        width: 10%;
        text-align: right !important;
    }

    .PTAOTADescription {
        width: 90%;
        text-align: left !important;
    }
</style>
<div id="divSensoryProcessing" runat="server">
    <hr />
    <h2>Sensory Processing</h2>
     <div id="divPTAOTASensoryProcessingAssitant" runat="server" class="divPTAOTASection" visible="true">
    <span id="spanPTAOTAAssitant" runat="server"><%= PTAOTAAssitantLabel %></span>
    <asp:Repeater runat="server" ID="rptSensoryProcessingCpt4CodeGroupAssistant" OnItemDataBound="rptSensoryProcessingCpt4CodeGroupAssistant_OnItemDataBound">
        <HeaderTemplate>
            <table class="PTAOTA">
                <thead>
                    <tr>
                        <th class="PTAOTADescription"><%= PTAOTADescriptionHeader %></th>
                        <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                    </tr>
                </thead>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <asp:Label ID="lblSensoryProcessingCpt4CodeGroupAssistantCPT4Description" runat="server"></asp:Label>
                </td>
                <td style="text-align: center; float: right;">
                    <asp:Label ID="lblSensoryProcessingCpt4CodeGroupAssistantNumberOfMinutes" runat="server"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>
<div id="divPTAOTASensoryProcessing" runat="server" class="divPTAOTASection" visible="true">
    <span id="spnPTAOTASensoryProcessing" runat="server"><%= PTAOTALabel %></span>
    <asp:Repeater runat="server" ID="rptSensoryProcessingCpt4CodeGroup" OnItemDataBound="rptSensoryProcessingCpt4CodeGroup_OnItemDataBound">
        <HeaderTemplate>
            <table class="PTAOTA">
                <thead>
                    <tr>
                        <th class="PTAOTADescription"><%= PTAOTADescriptionHeader %></th>
                        <th class="PTAOTAMinutes"><%= PTAOTAMinutesHeader %></th>
                    </tr>
                </thead>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <asp:Label ID="lblSensoryProcessingCpt4CodeGroupCPT4Description" runat="server"></asp:Label>
                </td>
                <td style="text-align: center; float: right;">
                    <asp:Label ID="lblSensoryProcessingCpt4CodeGroupNumberOfMinutes" runat="server"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>
        <br />
    <%--Sensory Tolerance--%>
    <div id="divSensoryToleranceList" runat="server" style="padding-left: 25px;">
        <br />
        <asp:Repeater runat="server" ID="rptSensoryTolerance" OnItemDataBound="rptSensoryTolerance_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 50%; padding-left: 10px;">
                            <b>Sensory Tolerance</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblSensoryTolerance"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblSensoryTolerance"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
    <div id="divSensoryToleranceComments" runat="server" style="padding-left: 35px;">
        <label>
            <span><strong>Sensory Tolerance Comments</strong></span><br />
            <asp:Label runat="server" ID="lblSensoryToleranceComments"></asp:Label>
        </label>
        <br />
    </div>

    <%--Praxis/Motor Planning--%>
    <div id="divPraxisMotorPlanningList" runat="server" style="padding-left: 25px;">
        <br />
        <asp:Repeater runat="server" ID="rptPraxisMotorPlanning" OnItemDataBound="rptPraxisMotorPlanning_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 50%; padding-left: 10px;">
                            <b>Praxis/Motor Planning</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblPraxisMotorPlanning"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblPraxisMotorPlanning"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
    <div id="divPraxisMotorPlanningComments" runat="server" style="padding-left: 35px;">
        <label>
            <span><strong>Praxis/Motor Planning Comments</strong></span><br />
            <asp:Label runat="server" ID="lblPraxisMotorPlanningComments"></asp:Label>
        </label>
        <br />
    </div>

    <%--Vestibular Function--%>
    <div id="divVestibularFunctionList" runat="server" style="padding-left: 25px;">
        <br />
        <asp:Repeater runat="server" ID="rptVestibularFunction" OnItemDataBound="rptVestibularFunction_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 50%; padding-left: 10px;">
                            <b>Vestibular Function</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblVestibularFunction"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblVestibularFunction"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
    <div id="divVestibularFunctionComments" runat="server" style="padding-left: 35px;">
        <label>
            <span><strong>Vestibular Function Comments</strong></span><br />
            <asp:Label runat="server" ID="lblVestibularFunctionComments"></asp:Label>
        </label>
        <br />
    </div>

    <%--Kinesthesia/Body Awareness--%>
    <div id="divKinesthesiaBodyAwarenessList" runat="server" style="padding-left: 25px;">
        <br />
        <asp:Repeater runat="server" ID="rptKinesthesiaBodyAwareness" OnItemDataBound="rptKinesthesiaBodyAwareness_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 50%; padding-left: 10px;">
                            <b>Kinesthesia/Body Awareness</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblKinesthesiaBodyAwareness"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblKinesthesiaBodyAwareness"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
    <div id="divKinesthesiaBodyAwarenessComments" runat="server" style="padding-left: 35px;">
        <label>
            <span><strong>Kinesthesia/Body Awareness Comments</strong></span><br />
            <asp:Label runat="server" ID="lblKinesthesiaBodyAwarenessComments"></asp:Label>
        </label>
        <br />
    </div>

    <%--Bilateral Integration--%>
    <div id="divBilateralIntegrationList" runat="server" style="padding-left: 25px;">
        <br />
        <asp:Repeater runat="server" ID="rptBilateralIntegration" OnItemDataBound="rptBilateralIntegration_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 50%; padding-left: 10px;">
                            <b>Bilateral Integration</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblBilateralIntegration"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblBilateralIntegration"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
    <div id="divBilateralIntegrationComments" runat="server" style="padding-left: 35px;">
        <label>
            <span><strong>Bilateral Integration Comments</strong></span><br />
            <asp:Label runat="server" ID="lblBilateralIntegrationComments"></asp:Label>
        </label>
        <br />
    </div>

    <%--Registration of Sensory Input--%>
    <div id="divRegistrationofSensoryInputList" runat="server" style="padding-left: 25px;">
        <br />
        <asp:Repeater runat="server" ID="rptRegistrationofSensoryInput" OnItemDataBound="rptRegistrationofSensoryInput_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 50%; padding-left: 10px;">
                            <b>Registration of Sensory Input</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblRegistrationofSensoryInput"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblRegistrationofSensoryInput"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
    <div id="divRegistrationofSensoryInputComments" runat="server" style="padding-left: 35px;">
        <label>
            <span><strong>Registration of Sensory Input Comments</strong></span><br />
            <asp:Label runat="server" ID="lblRegistrationofSensoryInputComments"></asp:Label>
        </label>
        <br />
    </div>

    <%--Auditory Processing--%>
    <div id="divAuditoryProcessingList" runat="server" style="padding-left: 25px;">
        <br />
        <asp:Repeater runat="server" ID="rptAuditoryProcessing" OnItemDataBound="rptAuditoryProcessing_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 50%; padding-left: 10px;">
                            <b>Auditory Processing</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblAuditoryProcessing"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblAuditoryProcessing"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
    <div id="divAuditoryProcessingComments" runat="server" style="padding-left: 35px;">
        <label>
            <span><strong>Auditory Processing Comments</strong></span><br />
            <asp:Label runat="server" ID="lblAuditoryProcessingComments"></asp:Label>
        </label>
        <br />
    </div>

    <%--Proprioception--%>
    <div id="divProprioceptionList" runat="server" style="padding-left: 25px;">
        <br />
        <asp:Repeater runat="server" ID="rptProprioception" OnItemDataBound="rptProprioception_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 50%; padding-left: 10px;">
                            <b>Proprioception</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblProprioception"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblProprioception"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
    <div id="divProprioceptionComments" runat="server" style="padding-left: 35px;">
        <label>
            <span><strong>Proprioception Comments</strong></span><br />
            <asp:Label runat="server" ID="lblProprioceptionComments"></asp:Label>
        </label>
        <br />
    </div>

    <%--Self-Regulation/Arousal--%>
    <div id="divSelfRegulationArousalList" runat="server" style="padding-left: 25px;">
        <br />
        <asp:Repeater runat="server" ID="rptSelfRegulationArousal" OnItemDataBound="rptSelfRegulationArousal_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 50%; padding-left: 10px;">
                            <b>Self-Regulation/Arousal</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblSelfRegulationArousal"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblSelfRegulationArousal"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
    <div id="divSelfRegulationArousalComments" runat="server" style="padding-left: 35px;">
        <label>
            <span><strong>Self-Regulation/Arousal Comments</strong></span><br />
            <asp:Label runat="server" ID="lblSelfRegulationArousalComments"></asp:Label>
        </label>
        <br />
    </div>

    <%--Self-Stimulatory Behaviors--%>
    <div id="divSelfStimulatoryBehaviorsList" runat="server" style="padding-left: 25px;">
        <br />
        <asp:Repeater runat="server" ID="rptSelfStimulatoryBehaviors" OnItemDataBound="rptSelfStimulatoryBehaviors_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 50%; padding-left: 10px;">
                            <b>Self-Stimulatory Behaviors</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblSelfStimulatoryBehaviors"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblSelfStimulatoryBehaviors"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
    <div id="divSelfStimulatoryBehaviorsComments" runat="server" style="padding-left: 35px;">
        <label>
            <span><strong>Self-Stimulatory Behaviors Comments</strong></span><br />
            <asp:Label runat="server" ID="lblSelfStimulatoryBehaviorsComments"></asp:Label>
        </label>
    </div>

    <div id="divSensoryProcessingComments" runat="server" style="padding-top: 15px; padding-left: 10px">
        <label>
            <span><strong>Sensory Processing Comments</strong></span><br />
            <asp:Label runat="server" ID="lblSensoryProcessingComments"></asp:Label>
        </label>
        <br />
    </div>
</div>
