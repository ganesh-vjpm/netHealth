<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_QuickDashOutcomeMeasureDocumentViewer" Codebehind="QuickDashOutcomeMeasureDocumentViewer.ascx.cs" %>
<style>
    .viewerQuickDash .permissionText {
        font-style: italic;
    }

    .viewerQuickDash .scoreTable {
        width: 100%;
        max-width: 100%;
    }

    .viewerQuickDash .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerQuickDash .scoreTable > tbody > tr > td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
    }

    .viewerQuickDash .scoreTable > tbody > tr > td:nth-child(3) {
        max-width: 150px;
    }

    .viewerQuickDash .scoreSummary {
        font-weight: bold;
        width: 100%;
        max-width: 100%;
        text-align: center;
    }

    .viewerQuickDash .scoreSummary tbody > tr > td:nth-child(1) {
        max-width: 150px;
    }

    .viewerQuickDash .scoreSummary tbody > tr > td:nth-child(3) {
        max-width: 280px;
    }


    .viewerQuickDash div.subSection {
        border-bottom: 1px solid black;
    }

    .viewerQuickDash td.subSection {
        font-weight: bold;
        font-style: italic;
    }
</style>

<div class="viewerQuickDash">
    <table class="scoreSummary">
        <tr>
            <td>QuickDASH Score</td>
            <td>Work Module Score</td>
            <td>Sport/Performing Arts Module Score</td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblManualQuickDashScore"></asp:Label>
                / 100
            </td>
            <td>
                <asp:Label runat="server" ID="lblManualWorkModuleScore"></asp:Label>
                / 100
            </td>
            <td>
                <asp:Label runat="server" ID="lblManualSportArtModuleScore"></asp:Label>
                / 100
            </td>
    </table>

    <div id="divQuickDashWorksheet" runat="server">
        <div class="subSection">
            <table style="width: 100%; padding-bottom: 0;">
                <tr>
                    <td class="subSection">QuickDASH
                    </td>
                    <td style="text-align: right; font-weight: bold;">QuickDASH Score &nbsp;&nbsp; 
                        <asp:Label runat="server" ID="lblQuickDashScore"></asp:Label>
                        / 100
                    </td>
                </tr>
            </table>
        </div>
        <table class="scoreTable">
            <tr>
                <td>1.</td>
                <td>Open a tight or new jar</td>
                <td>
                    <asp:Label ID="lblOpenJar1" runat="server" /></td>
            </tr>

            <tr>
                <td>2.</td>
                <td>Do heavy household chores</td>
                <td>
                    <asp:Label ID="lblHeavyHouseholdChores1" runat="server" />
                </td>
            </tr>


            <tr>
                <td>3.</td>
                <td>Carry a shopping bag or briefcase</td>
                <td>
                    <asp:Label ID="lblCarryBagBriefcase1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>4.</td>
                <td>Wash your back</td>
                <td>
                    <asp:Label ID="lblWashBack1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>5.</td>
                <td>Use a knife to cut food</td>
                <td>
                    <asp:Label ID="lblUseKnife1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>6.</td>
                <td>Recreational activities in which you take some force or impact through your arm, shoulder or hand</td>
                <td>
                    <asp:Label ID="lblRecreationalActivities1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>7.</td>
                <td>During the past week, to what extent has your arm, shoulder or hand problem interfered with your normal social activities with family, friends, neighbors or groups</td>
                <td>
                    <asp:Label ID="lblSocialActivities1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>8.</td>
                <td>During the past week, were you limited in your work or other regular daily activities as a result of your arm, shoulder or hand problem</td>
                <td>
                    <asp:Label ID="lblRegularDailyActivities1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>9.</td>
                <td>Severity of symptoms in the last week for arm, shoulder or hand pain</td>
                <td>
                    <asp:Label ID="lblArmShoulderHandPain1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>10.</td>
                <td>Severity of symptoms in the last week for tingling (pins and needles) in your arm, shoulder or hand</td>
                <td>
                    <asp:Label ID="lblTingling1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>11.</td>
                <td>During the past week, how much difficulty have you had sleeping because of the pain in your arm, shoulder or hand</td>
                <td class="quickdashRadioCell">
                    <asp:Label ID="lblDifficultySleeping1" runat="server" />
                </td>
            </tr>
        </table>
    </div>

    <div id="divWorkModuleWorksheet" runat="server">
        <div class="subSection">
            <table style="width: 100%; padding-bottom: 0;">
                <tr>
                    <td class="subSection">Work Module
                    </td>
                    <td style="text-align: right; font-weight: bold;">Work Module Score &nbsp;&nbsp; 
                        <asp:Label runat="server" ID="lblWorkModuleScore"></asp:Label>
                        / 100
                    </td>
                </tr>
            </table>
        </div>
        <table>
            <tr>
                <td>
                    <span style="font-weight: bold;">Please indicate what your job/work is</span> &nbsp;&nbsp; 
                <asp:Label runat="server" ID="lblWorkActivity"></asp:Label>
                </td>
            </tr>
            <tr>
                <td id="tdNoWorkActivity" runat="server">
                    I do not work. 
                </td>
            </tr>
        </table>
        <table class="scoreTable">
            <tr>
                <td colspan="3" style="font-weight: bold; text-align: left">Please select the option that best describes your physical ability in the past week
                </td>
            </tr>

            <tr>
                <td>1.</td>
                <td>Did you have any difficulty using your usual technique for your work</td>
                <td>
                    <asp:Label ID="lblWorkModuleUsualTechnique1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>2.</td>
                <td>Did you have any difficulty doing your usual work because of arm, shoulder or hand pain</td>
                <td>
                    <asp:Label ID="lblWorkModuleArmShoulderHandPain1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>3.</td>
                <td>Did you have any difficulty doing your work as well as you would like</td>
                <td>
                    <asp:Label ID="lblWorkModuleWorkWell1" runat="server" />
                </td>
            </tr>
            <tr>
                <td>4.</td>
                <td>Did you have any difficulty spending your usual amount of time doing your work</td>
                <td>
                    <asp:Label ID="lblWorkModuleUsualTimeDoingWork1" runat="server" />
                </td>
            </tr>
        </table>
    </div>

    <div id="divSportsWorksheet" runat="server">
        <div class="subSection">
            <table style="width: 100%; padding-bottom: 0;">
                <tr>
                    <td class="subSection">Sports/Performing Arts Module
                    </td>
                    <td style="text-align: right; font-weight: bold;">Sports/Performing Arts Module Score &nbsp;&nbsp; 
                        <asp:Label runat="server" ID="lblSportArtModuleScore"></asp:Label>
                        / 100
                    </td>
                </tr>
            </table>
        </div>
        <table style="width: 100%;">
            <tr>
                <td>
                    <span style="font-weight: bold;">Please indicate the sport or instrument which is most important to you</span> &nbsp;&nbsp;
                <asp:Label runat="server" ID="lblSportInstrumentPerformed"></asp:Label>
                </td>
            </tr>
            <tr>
                <td id="tdSportInstrumentNotPerformed" runat="server">
                    I do not play a sport or an instrument.
                </td>
            </tr>
        </table>
        <table class="scoreTable">
            <tr>
                <td colspan="3" style="font-weight: bold; text-align: left">Please select the option that best describes your physical ability in the past week.
                </td>
            </tr>

            <tr>
                <td>1.</td>
                <td>Did you have any difficulty using your usual technique for playing your instrument or sport</td>
                <td>
                    <asp:Label ID="lblSportArtUsualTechnique1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>2.</td>
                <td>Did you have any difficulty playing your musical instrument or sport because of arm, shoulder or hand pain</td>
                <td>
                    <asp:Label ID="lblSportArtArmShoulderHandPain1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>3.</td>
                <td>Did you have any difficulty playing your musical instrument or sport as well as you would like</td>
                <td>
                    <asp:Label ID="lblSportArtPlayingWell1" runat="server" />
                </td>
            </tr>

            <tr>
                <td>4.</td>
                <td>Did you have any difficulty spending your usual amount of time practicing or playing your instrument or sport</td>
                <td>
                    <asp:Label ID="lblSportArtUsualTimePracticing1" runat="server" />
                </td>
            </tr>
        </table>
    </div>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">QuickDASH Outcome Measure Comments</span>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblComments"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        &copy;Institute for Work Health 2006. All rights reserved.
    </div>
</div>
