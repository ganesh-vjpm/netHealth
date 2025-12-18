<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_CoordinationTestDocumentViewer" CodeBehind="CoordinationTestDocumentViewer.ascx.cs" %>
<style>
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
<table id="tblWithinFunctionalLimit" runat="server" style="width: 100%;">
    <tr>
        <td>
            <br />
        </td>
    </tr>
    <tr>
        <td style="font-weight: bold;">Coordination: </td>
    </tr>
    <tr>
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblWithinFunctionalLimit" Text="Within Functional Limits"></asp:Label>
        </td>
    </tr>
</table>

<div id="divPTAOTACoordinationAssitant" runat="server" class="divPTAOTASection" visible="true">
    <span id="spanPTAOTAAssitant" runat="server"><%= PTAOTAAssitantLabel %></span>
    <asp:Repeater runat="server" ID="rptCoordinationCpt4CodeGroupAssistant" OnItemDataBound="rptCoordinationCpt4CodeGroupAssistant_OnItemDataBound">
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
                    <asp:Label ID="lblCoordinationCpt4CodeGroupAssistantCPT4Description" runat="server"></asp:Label>
                </td>
                <td style="text-align: center; float: right;">
                    <asp:Label ID="lblCoordinationCpt4CodeGroupAssistantNumberOfMinutes" runat="server"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>
<div id="divPTAOTACoordination" runat="server" class="divPTAOTASection" visible="true">
    <span id="spnPTAOTACoordination" runat="server"><%= PTAOTALabel %></span>
    <asp:Repeater runat="server" ID="rptCoordinationCpt4CodeGroup" OnItemDataBound="rptCoordinationCpt4CodeGroup_OnItemDataBound">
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
                    <asp:Label ID="lblCoordinationCpt4CodeGroupCPT4Description" runat="server"></asp:Label>
                </td>
                <td style="text-align: center; float: right;">
                    <asp:Label ID="lblCoordinationCpt4CodeGroupNumberOfMinutes" runat="server"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>

<table id="tblFinger" runat="server" style="width: 100%;">
    <tr>
        <td style="font-weight: bold;">Finger to Nose Pointing</td>
    </tr>
    <tr id="trFingerNoseRight" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblFingerNoseRight"></asp:Label>
        </td>
    </tr>
    <tr id="trFingerNoseLeft" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblFingerNoseLeft"></asp:Label>
        </td>
    </tr>
</table>
<table id="tblReach" runat="server" style="width: 100%;">
    <tr>
        <td style="font-weight: bold;">Reach Overhead and Return to Horizontal</td>
    </tr>
    <tr id="trReachOverheadRight" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblReachOverheadRight"></asp:Label>
        </td>
    </tr>
    <tr id="trReachOverheadLeft" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblReachOverheadLeft"></asp:Label>
        </td>
    </tr>
</table>
<table id="tblRapid" runat="server" style="width: 100%;">
    <tr>
        <td style="font-weight: bold;">Rapid Alternating Movements</td>
    </tr>
    <tr id="trRapidRightForearm" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblRapidRightForearm"></asp:Label>
        </td>
    </tr>
    <tr id="trRapidLeftForearm" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblRapidLeftForearm"></asp:Label>
        </td>
    </tr>
    <tr id="trRapidRightIndex" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblRapidRightindex"></asp:Label>
        </td>
    </tr>
    <tr id="trRapidLeftIndex" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblRapidLeftindex"></asp:Label>
        </td>
    </tr>
    <tr id="trRapidRightToe" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblRapidRightToe"></asp:Label>
        </td>
    </tr>
    <tr id="trRapidLeftToe" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblRapidLeftToe"></asp:Label>
        </td>
    </tr>
</table>
<table id="tblFigure8" runat="server" style="width: 100%;">
    <tr>
        <td style="font-weight: bold;">Figure 8 Tracing in Supine</td>
    </tr>
    <tr id="trFigure8SupineRight" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblFigure8SupineRight"></asp:Label>
        </td>
    </tr>
    <tr id="trFigure8SupineLeft" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblFigure8SupineLeft"></asp:Label>
        </td>
    </tr>
</table>
<table id="tblHeel" runat="server" style="width: 100%;">
    <tr>
        <td style="font-weight: bold;">Heel Shin Sliding</td>
    </tr>
    <tr id="trHeelShinSlidingRight" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblHeelShinSlidingRight"></asp:Label>
        </td>
    </tr>
    <tr id="trHeelShinSlidingLeft" runat="server">
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblHeelShinSlidingLeft"></asp:Label>
        </td>
    </tr>
</table>
<table id="tblComments" runat="server" style="width: 100%;">
    <tr>
        <td style="font-weight: bold;">Coordination Comments</td>
    </tr>
    <tr>
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblComments"></asp:Label>
        </td>
    </tr>
</table>
