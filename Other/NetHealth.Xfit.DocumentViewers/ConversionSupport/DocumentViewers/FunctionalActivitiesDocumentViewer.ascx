<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_FunctionalActivitiesDocumentViewer" Codebehind="FunctionalActivitiesDocumentViewer.ascx.cs" %>

<style>
    .headerTable td {
        height: 100px;
        border-bottom: 1px solid black;
        vertical-align: bottom;
        text-align: center;
    }
    .headerTable2 td {
        height: 40px;
        border-bottom: 1px solid black;
        vertical-align: bottom;
        text-align: center;
    }
    .headerTable3 td {
        border-bottom: 1px solid;
        vertical-align: top;
        text-align: center;
    }
</style>

<WoundExpert:ContentGroup ID="cgFotoSurveyResponses" runat="server" Title="FOTO Survey Responses">
    <div style="padding-left: 20px;">
        <asp:Repeater runat="server" ID="rptFotoEpisodes" OnItemDataBound="rptFotoEpisodes_OnItemDataBound">
            <ItemTemplate>
                <WoundExpert:ContentGroup ID="cgFotoEpisode" runat="server">
                    <asp:Repeater runat="server" ID="rptFotoSurveys" OnItemDataBound="rptFotoSurveys_OnItemDataBound">
                        <HeaderTemplate>                            
                            <table width="80%">
                        </HeaderTemplate>
                        <ItemTemplate>
                                <tr>
                                    <td colspan="3" style="font-weight: bold;">
                                        <asp:Label runat="server" ID="lblSurveyQuestion"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label runat="server" ID="lblInitialSurvey"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label runat="server" ID="lblCurrentSurvey"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label runat="server" ID="lblPredictedGoal"></asp:Label>
                                    </td>
                                </tr>    
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </WoundExpert:ContentGroup>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</WoundExpert:ContentGroup>


<table id="tblHeader" runat="server" class="headerTable" style="border-collapse: collapse; width: 100% !important;">
    <tr>
        <td style="font-size: 9.5px !important; width: 10% !important;">
            Dependent<br />(0)
        </td>
        <td style="font-size: 9px !important; width: 10% !important;">
            Maximal<br />Assistance<br />(1)
        </td>
        <td style="font-size: 9px !important; width: 10% !important;">
            Moderate to<br />Maximal<br />Assistance<br />(2)
        </td>
        <td style="font-size: 9px !important; width: 10% !important;">
            Moderate<br />Assistance<br />(3)
        </td>
        <td style="font-size: 9px !important; width: 10% !important;">
            Minimal to<br />Moderate<br />Assistance<br />(4)
        </td>
        <td style="font-size: 9px !important; width: 10% !important;">
            Minimal<br />Assistance<br />(5)
        </td>
        <td style="font-size: 9px !important; width: 10% !important;">
            Supervision<br />(6)
        </td>
        <td style="font-size: 9px !important; width: 10% !important;">
            Cues<br />(7)
        </td>
        <td style="font-size: 9px !important; width: 10% !important;">
            Modified<br />Independent<br />(8)
        </td>
        <td style="font-size: 9px !important; width: 10% !important;">
            Independent<br />(9)
        </td>
    </tr>
</table>

<asp:Repeater runat="server" ID="rptFunctionalActivities" OnItemDataBound="rptFunctionalActivities_OnItemDataBound">
    <HeaderTemplate>
        <table style="width: 100% !important;border-collapse: collapse;" class="headerTable3">
            <tr>
                <td style="width: 60%; font-weight: bold; text-align: center; border:none;">
                    Functional Problems
                </td>
                <td style="width: 10%; font-weight: bold; text-align: center; border:none;">
                    Prior
                </td>
                <td style="width: 10%; font-weight: bold; text-align: center; border:none;">
                    Initial
                </td>
                <td style="width: 10%; font-weight: bold; text-align: center; border:none;">
                    Current
                </td>
                <td style="width: 10%; font-weight: bold; text-align: center; border:none;">
                    Goal
                </td>
            </tr>
    </HeaderTemplate>
    <ItemTemplate>
        <tr>
            <td style="text-align: right; padding-right: 20px;">
                <asp:Label runat="server" ID="lblFunctionalProblem"></asp:Label>
            </td>
            <td style="text-align: center;">
                <asp:Label runat="server" ID="lblPrior"></asp:Label>
            </td>
            <td style="text-align: center;">
                <asp:Label runat="server" ID="lblInitial"></asp:Label>
            </td>
            <td style="text-align: center;">
                <asp:Label runat="server" ID="lblCurrent"></asp:Label>
            </td>
            <td style="text-align: center;">
                <asp:Label runat="server" ID="lblGoal"></asp:Label>
            </td>
        </tr>
    </ItemTemplate>
    <FooterTemplate>
        </table>
    </FooterTemplate>
</asp:Repeater>

<table id="tblSection2" runat="server" class="headerTable2" style="border-collapse: collapse;  width: 100% !important">
    <tr>
        <td style="font-size: 9px !important; width: 16.6% !important;">
            Unable<br /> (0)
        </td>
        <td style="font-size: 9px !important; width: 16.6% !important;">
            Extreme Difficulty<br />(1)
        </td>
        <td style="font-size: 9px !important; width: 16.6% !important;">
            Severe Difficulty<br />(2)
        </td>
        <td style="font-size: 9px !important; width: 16.6% !important;">
            Moderate Difficulty<br />(3)
        </td>
        <td style="font-size: 9px !important; width: 16.6% !important;">
            A Little Difficulty<br />(4)
        </td>
        <td style="font-size: 9px !important; width: 16.6% !important;">
            No Difficulty<br />(5)
        </td>
    </tr>
</table>

<asp:Repeater runat="server" ID="rptFunctionalActivitiesSection2" OnItemDataBound="rptFunctionalActivitiesSection2_OnItemDataBound">
    <HeaderTemplate>
        <table style="width: 100%;border-collapse: collapse;" class="headerTable3">
            <tr>
                <tr>
                    <td style="width: 60%; font-weight: bold; text-align: center; border:none;">
                        Functional Problems
                    </td>
                    <td style="width: 10%; font-weight: bold; text-align: center; border:none;">
                        Prior
                    </td>
                    <td style="width: 10%; font-weight: bold; text-align: center; border:none;">
                        Initial
                    </td>
                    <td style="width: 10%; font-weight: bold; text-align: center; border:none;">
                        Current
                    </td>
                    <td style="width: 10%; font-weight: bold; text-align: center; border:none;">
                        Goal
                    </td>
                </tr>
            </tr>
    </HeaderTemplate>
    <ItemTemplate>
        <tr>
            <td style="text-align: right; padding-right: 20px;">
                <asp:Label runat="server" ID="lblFunctionalProblem"></asp:Label>
            </td>
            <td style="text-align: center;">
                <asp:Label runat="server" ID="lblPrior"></asp:Label>
            </td>
            <td style="text-align: center;">
                <asp:Label runat="server" ID="lblInitial"></asp:Label>
            </td>
            <td style="text-align: center;">
                <asp:Label runat="server" ID="lblCurrent"></asp:Label>
            </td>
            <td style="text-align: center;">
                <asp:Label runat="server" ID="lblGoal"></asp:Label>
            </td>
        </tr>
    </ItemTemplate>
    <FooterTemplate>
        </table>
    </FooterTemplate>
</asp:Repeater>

<table id="tblFunctionalActivityComments" runat="server" style="padding-top: 20px;">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">Functional Activity Comments
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblFunctionalActivityComments"></asp:Label>
        </td>
    </tr>
</table>