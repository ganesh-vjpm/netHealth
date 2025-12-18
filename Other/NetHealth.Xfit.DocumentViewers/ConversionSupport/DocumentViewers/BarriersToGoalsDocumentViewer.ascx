<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_BarriersToGoalsDocumentViewer" Codebehind="BarriersToGoalsDocumentViewer.ascx.cs" %>
<style>
    div.section {
        padding-left: 10px;
        width: 100%;
    }

    .goal-table {
        width: 100%;
    }

        .goal-table td:nth-child(1) {
            width: 20px;
            text-align: right;
            padding-right: 5px;
            font-weight: bold;
        }

        .goal-table td:nth-child(2) {
            width: 70%;
            text-align: left;
            padding-right: 15px;
        }

    .title {
        font-weight: bold;
        display: block;
    }

    .barriersToGoalsDocumentViewer ul.noPadding {
        padding-left: 0px;
    }

    .barriersToGoalsDocumentViewer li.gridMargins {
        margin-left: 0px;
        margin-right: 2px;
    }
</style>

<div class="barriersToGoalsDocumentViewer">
    <table id="tblProblemList" runat="server" width="100%">
        <tr>
            <td id="tdFpi" style="width: 33%; vertical-align: bottom" runat="server">
                <span class="title">Barriers to Independence (Functional Problems/Impairments)
                </span>
            </td>
            <td id="tdOutcome" style="width: 33%; vertical-align: bottom" runat="server">
                <span class="title">Factors that may Influence Outcome
                </span>
            </td>
            <td id="tdPos" style="width: 33%; vertical-align: bottom;" runat="server">
                <span class="title">Strengths/Positive Expectation for Improvement
                </span>
            </td>
        </tr>
        <tr>
            <td id="tdFunctionalProblemsImpairments" runat="server">
                <asp:Repeater ID="rptFunctionalProblemsImpairments" runat="server" OnItemDataBound="rptFunctionalProblemsImpairments_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trFunctionalProblemsImpairments" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblFunctionalProblemsImpairments" runat="server"></asp:Label></span>
                                <asp:Label runat="server" ID="lblFunctionalProblemsImpairmentsComment"></asp:Label>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>
            </td>
            <td id="tdOutcomeInfluencingFactors" runat="server">
                <asp:Repeater ID="rptOutcomeInfluencingFactors" runat="server" OnItemDataBound="rptOutcomeInfluencingFactors_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trOutcomeInfluencingFactors" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblOutcomeInfluencingFactors" runat="server"></asp:Label></span>
                                <asp:Label runat="server" ID="lblOutcomeInfluencingFactorsComment"></asp:Label>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>
            </td>
            <td id="tdStrengthPositiveExpectations" runat="server">
                <asp:Repeater ID="rptStrengthPositiveExpectations" runat="server" OnItemDataBound="rptStrengthPositiveExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trStrengthPositiveExpectations" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblStrengthPositiveExpectations" runat="server"></asp:Label></span>
                                <asp:Label runat="server" ID="lblStrengthPositiveExpectationsComment"></asp:Label>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>
            </td>
        </tr>
    </table>

    <span class="title" id="spnPatientCaregiverGoals" runat="server">Patient/Caregiver Goals</span>

    <div class="section" id="divPatientCaregiverGoals" runat="server">
        <asp:Repeater runat="server" ID="rptPatientCaregiverGoals" OnItemDataBound="rptPatientCaregiverGoals_OnItemDataBound">
            <HeaderTemplate>
                <table class="goal-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblCount"></asp:Label></td>
                    <td class="main-cell">
                        <div>
                            <asp:Label runat="server" ID="lblUnmodifiedGoalDescription"></asp:Label>
                        </div>
                        <asp:Label runat="server" ID="lblGoalDescription"></asp:Label>
                    </td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalStatus"></asp:Label>
                    </td>
                </tr>
                <tr id="trGoalComment" runat="server">
                    <td></td>
                    <td colspan="2" style="padding-left: 25px;">
                        <asp:Label runat="server" ID="lblGoalComment"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>

    <span class="title" id="spnClinicianEstablishedGoals" runat="server">Clinician Established Goals</span>
    <div class="section" id="divClinicianLongTermGoals" runat="server">
        <span id="Span2" runat="server" class="title">Long Term Goals</span>
        <asp:Repeater runat="server" ID="rptClinicianLongTermGoals" OnItemDataBound="rptClinicianLongTermGoals_OnItemDataBound">
            <HeaderTemplate>
                <table class="goal-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblCount"></asp:Label></td>
                    <td class="main-cell">
                        <div>
                            <asp:Label runat="server" ID="lblUnmodifiedGoalDescription"></asp:Label>
                        </div>
                        <asp:Label runat="server" ID="lblGoalDescription"></asp:Label>
                    </td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalStatus"></asp:Label>
                    </td>
                </tr>
                <tr id="trGoalComment" runat="server">
                    <td></td>
                    <td colspan="2" style="padding-left: 25px;">
                        <asp:Label runat="server" ID="lblGoalComment"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>

    <div class="section" id="divClinicianShortTermGoals" runat="server">
        <span id="Span1" runat="server" class="title">Short Term Goals</span>
        <asp:Repeater runat="server" ID="rptClinicianShortTermGoals" OnItemDataBound="rptClinicianShortTermGoals_OnItemDataBound">
            <HeaderTemplate>
                <table class="goal-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblCount"></asp:Label></td>
                    <td class="main-cell">
                        <div>
                            <asp:Label runat="server" ID="lblUnmodifiedGoalDescription"></asp:Label>
                        </div>
                        <asp:Label runat="server" ID="lblGoalDescription"></asp:Label>
                    </td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalStatus"></asp:Label>
                    </td>
                </tr>
                <tr id="trGoalComment" runat="server">
                    <td></td>
                    <td colspan="2" style="padding-left: 25px;">
                        <asp:Label runat="server" ID="lblGoalComment"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>

    <div id="divGoalComments" runat="server">
        <div class="title">Goal Comments</div>
        <asp:Label runat="server" ID="lblGoalComments"></asp:Label>
    </div>

    <span class="bold" id="hdrCompletedGoals" runat="server" style="border-bottom: none;">Completed Goals</span>

    <span class="title" id="spnCompletedPatientCaregiverGoals" runat="server">Patient/Caregiver Goals</span>

    <div class="section" id="divCompletedPatientCaregiverGoals" runat="server">
        <asp:Repeater runat="server" ID="rptCompletedPatientCaregiverGoals" OnItemDataBound="rptCompletedPatientCaregiverGoals_OnItemDataBound">
            <HeaderTemplate>
                <table class="goal-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr style="text-align: left;">
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblCount"></asp:Label></td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalDescription"></asp:Label>
                    </td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalStatus"></asp:Label>
                    </td>
                </tr>
                <tr id="trGoalComment" runat="server">
                    <td></td>
                    <td colspan="2" style="padding-left: 25px;">
                        <asp:Label runat="server" ID="lblGoalComment"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>

    <span class="title" id="spnCompletedClinicianEstablishedGoals" runat="server">Clinician Established Goals</span>

    <div class="section" id="divCompletedClinicianLongTermGoals" runat="server">
        <span id="Span3" runat="server" class="title">Long Term Goals</span>
        <asp:Repeater runat="server" ID="rptCompletedClinicianLongTermGoals" OnItemDataBound="rptCompletedClinicianLongTermGoals_OnItemDataBound">
            <HeaderTemplate>
                <table class="goal-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblCount"></asp:Label></td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalDescription"></asp:Label>
                    </td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalStatus"></asp:Label>
                    </td>
                </tr>
                <tr id="trGoalComment" runat="server">
                    <td></td>
                    <td colspan="2" style="padding-left: 25px;">
                        <asp:Label runat="server" ID="lblGoalComment"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>

    <div class="section" id="divCompletedClinicianShortTermGoals" runat="server">
        <span id="Span4" runat="server" class="title">Short Term Goals</span>
        <asp:Repeater runat="server" ID="rptCompletedClinicianShortTermGoals" OnItemDataBound="rptCompletedClinicianShortTermGoals_OnItemDataBound">
            <HeaderTemplate>
                <table class="goal-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblCount"></asp:Label></td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalDescription"></asp:Label>
                    </td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalStatus"></asp:Label>
                    </td>
                </tr>
                <tr id="trGoalComment" runat="server">
                    <td></td>
                    <td colspan="2" style="padding-left: 25px;">
                        <asp:Label runat="server" ID="lblGoalComment"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>

    <h2 id="hdrArchivedGoals" runat="server" style="border-bottom: none;">Archived Goals</h2>

    <span class="title" id="spnArchivedPatientCaregiverGoals" runat="server">Patient/Caregiver Goals</span>

    <div class="section" id="divArchivedPatientCaregiverGoals" runat="server">
        <asp:Repeater runat="server" ID="rptArchivedPatientCaregiverGoals" OnItemDataBound="rptArchivedPatientCaregiverGoals_OnItemDataBound">
            <HeaderTemplate>
                <table class="goal-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblCount"></asp:Label></td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalDescription"></asp:Label>
                    </td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalStatus"></asp:Label>
                    </td>
                </tr>
                <tr id="trGoalComment" runat="server">
                    <td></td>
                    <td colspan="2" style="padding-left: 25px;">
                        <asp:Label runat="server" ID="lblGoalComment"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>

    <span class="title" id="spnArchivedClinicianEstablishedGoals" runat="server">Clinician Established Goals</span>

    <div class="section" id="divArchivedClinicianLongTermGoals" runat="server">
        <span id="Span5" runat="server" class="title">Long Term Goals</span>
        <asp:Repeater runat="server" ID="rptArchivedClinicianLongTermGoals" OnItemDataBound="rptArchivedClinicianLongTermGoals_OnItemDataBound">
            <HeaderTemplate>
                <table class="goal-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblCount"></asp:Label></td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalDescription"></asp:Label>
                    </td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalStatus"></asp:Label>
                    </td>
                </tr>
                <tr id="trGoalComment" runat="server">
                    <td></td>
                    <td colspan="2" style="padding-left: 25px;">
                        <asp:Label runat="server" ID="lblGoalComment"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>

    <div class="section" id="divArchivedClinicianShortTermGoals" runat="server">
        <span id="Span6" runat="server" class="title">Short Term Goals</span>
        <asp:Repeater runat="server" ID="rptArchivedClinicianShortTermGoals" OnItemDataBound="rptArchivedClinicianShortTermGoals_OnItemDataBound">
            <HeaderTemplate>
                <table class="goal-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblCount"></asp:Label></td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalDescription"></asp:Label>
                    </td>
                    <td class="main-cell">
                        <asp:Label runat="server" ID="lblGoalStatus"></asp:Label>
                    </td>
                </tr>
                <tr id="trGoalComment" runat="server">
                    <td></td>
                    <td colspan="2" style="padding-left: 25px;">
                        <asp:Label runat="server" ID="lblGoalComment"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
</div>
