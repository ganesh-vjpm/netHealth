<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_HandDocumentViewer" Codebehind="HandDocumentViewer.ascx.cs" %>
<%@ Register Src="../UserControls/JointObservationOverviewViewer.ascx" TagName="JointObservationOverviewViewer" TagPrefix="WoundExpert" %>
<%@ Register Src="~/UserControls/SpecialTestsViewer.ascx" TagPrefix="WoundExpert" TagName="SpecialTestsViewer" %>


<style>
    .borderTable td {
        border: 1px solid black;
        border-collapse: collapse;
    }
</style>

<%-- HAND: OVERVIEW START --%>

<WoundExpert:JointObservationOverviewViewer ID="jointObservationOverview" runat="server" JointDisplayName="Hand" />

<%-- HAND: OVERVIEW END --%>

<%-- HAND: RANGE OF MOTION START --%>
<div><span id="RangeofMotion" runat="server" class="bold">Range of Motion:</span></div>
<div style="padding-left:5px;">
    <span style="font-weight: bold;" id="spnFingerRangeOfMotionHeader" runat="server">Finger Range of Motion</span>

    <table>
        <tr>
            <td style="width: 50%; vertical-align: top;" id="tdRightHand" runat="server">
                <table class="borderTable" style="border-collapse: collapse;">
                    <tr id="trRightHeader" runat="server">
                        <td colspan="9" style="border: 0;">
                            <b>RIGHT</b>
                        </td>
                    </tr>
                    <tr id="trThumbHeaderRight" runat="server">
                        <td rowspan="2" style="font-weight: bold;">JOINT
                        </td>
                        <td colspan="2" style="text-align: center; font-weight: bold;">MPJ
                        </td>
                        <td colspan="2" style="text-align: center; font-weight: bold;">IPJ
                        </td>
                        <td rowspan="2" colspan="2" style="text-align: center; font-weight: bold;">RADIAL Abd
                        </td>
                        <td rowspan="2" colspan="2" style="text-align: center; font-weight: bold;">PALMAR Abd
                        </td>
                    </tr>
                    <tr id="trThumbHeader2Right" runat="server">
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                    </tr>
                    <tr>
                        <td colspan="9" id="trThumbRight" runat="server">
                            <b>THUMB</b>
                        </td>
                    </tr>
                    <tr id="trThumbInitialRight" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbInitialMpjAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbInitialMpjPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbInitialIpjAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbInitialIpjPromRight"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label runat="server" ID="lblThumbInitialRadialAbdRight"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label runat="server" ID="lblThumbInitialPalmarAbdRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trThumbCurrentRight" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbCurrentMpjAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbCurrentMpjPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbCurrentIpjAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbCurrentIpjPromRight"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label runat="server" ID="lblThumbCurrentRadialAbdRight"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label runat="server" ID="lblThumbCurrentPalmarAbdRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trThumbGoalRight" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbGoalMpjAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbGoalMpjPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbGoalIpjAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbGoalIpjPromRight"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label runat="server" ID="lblThumbGoalRadialAbdRight"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label runat="server" ID="lblThumbGoalPalmarAbdRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trFingerHeaderRight" runat="server">
                        <td rowspan="2"></td>
                        <td colspan="2" style="text-align: center; font-weight: bold;">MCP
                        </td>
                        <td colspan="2" style="text-align: center; font-weight: bold;">PIP
                        </td>
                        <td colspan="2" style="text-align: center; font-weight: bold;">DIP
                        </td>
                        <td colspan="2" style="text-align: center; font-weight: bold;">TOTAL MOTION
                        </td>
                    </tr>
                    <tr id="trFingerHeader2Right" runat="server">
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                    </tr>
                    <tr>
                        <td colspan="9" id="trIndexRight" runat="server">
                            <b>INDEX</b>
                        </td>
                    </tr>
                    <tr id="trIndexInitialRight" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialMcpAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialMcpPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialPipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialPipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialDipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialDipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialTotalMotionAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialTotalMotionPromRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trIndexCurrentRight" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentMcpAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentMcpPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentPipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentPipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentDipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentDipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentTotalMotionAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentTotalMotionPromRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trIndexGoalRight" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalMcpAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalMcpPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalPipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalPipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalDipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalDipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalTotalMotionAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalTotalMotionPromRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trMiddleRight" runat="server">
                        <td colspan="9">
                            <b>MIDDLE</b>
                        </td>
                    </tr>
                    <tr id="trMiddleInitialRight" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialMcpAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialMcpPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialPipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialPipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialDipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialDipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialTotalMotionAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialTotalMotionPromRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trMiddleCurrentRight" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentMcpAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentMcpPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentPipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentPipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentDipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentDipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentTotalMotionAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentTotalMotionPromRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trMiddleGoalRight" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalMcpAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalMcpPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalPipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalPipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalDipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalDipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalTotalMotionAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalTotalMotionPromRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trRingRight" runat="server">
                        <td colspan="9">
                            <b>RING</b>
                        </td>
                    </tr>
                    <tr id="trRingInitialRight" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialMcpAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialMcpPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialPipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialPipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialDipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialDipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialTotalMotionAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialTotalMotionPromRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trRingCurrentRight" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentMcpAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentMcpPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentPipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentPipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentDipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentDipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentTotalMotionAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentTotalMotionPromRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trRingGoalRight" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalMcpAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalMcpPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalPipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalPipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalDipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalDipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalTotalMotionAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalTotalMotionPromRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trSmallRight" runat="server">
                        <td colspan="9">
                            <b>SMALL</b>
                        </td>
                    </tr>
                    <tr id="trSmallInitialRight" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialMcpAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialMcpPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialPipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialPipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialDipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialDipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialTotalMotionAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialTotalMotionPromRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trSmallCurrentRight" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentMcpAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentMcpPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentPipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentPipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentDipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentDipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentTotalMotionAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentTotalMotionPromRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trSmallGoalRight" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalMcpAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalMcpPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalPipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalPipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalDipAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalDipPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalTotalMotionAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalTotalMotionPromRight"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
            <td style="width: 50%; vertical-align: top;" id="tdLeftHand" runat="server">
                <table class="borderTable" style="border-collapse: collapse;">
                    <tr id="trLeftHeader" runat="server">
                        <td colspan="9" style="border: 0;">
                            <b>LEFT</b>
                        </td>
                    </tr>
                    <tr id="trThumbHeaderLeft" runat="server">
                        <td rowspan="2" style="font-weight: bold;">JOINT
                        </td>
                        <td colspan="2" style="text-align: center; font-weight: bold;">MPJ
                        </td>
                        <td colspan="2" style="text-align: center; font-weight: bold;">IPJ
                        </td>
                        <td rowspan="2" colspan="2" style="text-align: center; font-weight: bold;">RADIAL Abd
                        </td>
                        <td rowspan="2" colspan="2" style="text-align: center; font-weight: bold;">PALMAR Abd
                        </td>
                    </tr>
                    <tr id="trThumbHeader2Left" runat="server">
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                    </tr>
                    <tr id="trThumbLeft" runat="server">
                        <td colspan="9">
                            <b>THUMB</b>
                        </td>
                    </tr>
                    <tr id="trThumbInitialLeft" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbInitialMpjAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbInitialMpjPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbInitialIpjAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbInitialIpjPromLeft"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label runat="server" ID="lblThumbInitialRadialAbdLeft"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label runat="server" ID="lblThumbInitialPalmarAbdLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trThumbCurrentLeft" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbCurrentMpjAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbCurrentMpjPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbCurrentIpjAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbCurrentIpjPromLeft"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label runat="server" ID="lblThumbCurrentRadialAbdLeft"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label runat="server" ID="lblThumbCurrentPalmarAbdLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trThumbGoalLeft" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbGoalMpjAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbGoalMpjPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbGoalIpjAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblThumbGoalIpjPromLeft"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label runat="server" ID="lblThumbGoalRadialAbdLeft"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label runat="server" ID="lblThumbGoalPalmarAbdLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trFingerHeaderLeft" runat="server">
                        <td rowspan="2"></td>
                        <td colspan="2" style="text-align: center; font-weight: bold;">MCP
                        </td>
                        <td colspan="2" style="text-align: center; font-weight: bold;">PIP
                        </td>
                        <td colspan="2" style="text-align: center; font-weight: bold;">DIP
                        </td>
                        <td colspan="2" style="text-align: center; font-weight: bold;">TOTAL MOTION
                        </td>
                    </tr>
                    <tr id="trFingerHeader2Left" runat="server">
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                    </tr>
                    <tr id="trIndexLeft" runat="server">
                        <td colspan="9">
                            <b>INDEX</b>
                        </td>
                    </tr>
                    <tr id="trIndexInitialLeft" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialMcpAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialMcpPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialPipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialPipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialDipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialDipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialTotalMotionAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexInitialTotalMotionPromLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trIndexCurrentLeft" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentMcpAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentMcpPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentPipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentPipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentDipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentDipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentTotalMotionAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexCurrentTotalMotionPromLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trIndexGoalLeft" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalMcpAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalMcpPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalPipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalPipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalDipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalDipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalTotalMotionAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblIndexGoalTotalMotionPromLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trMiddleLeft" runat="server">
                        <td colspan="9">
                            <b>MIDDLE</b>
                        </td>
                    </tr>
                    <tr id="trMiddleInitialLeft" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialMcpAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialMcpPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialPipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialPipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialDipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialDipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialTotalMotionAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleInitialTotalMotionPromLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trMiddleCurrentLeft" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentMcpAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentMcpPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentPipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentPipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentDipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentDipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentTotalMotionAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleCurrentTotalMotionPromLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trMiddleGoalLeft" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalMcpAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalMcpPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalPipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalPipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalDipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalDipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalTotalMotionAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblMiddleGoalTotalMotionPromLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trRingLeft" runat="server">
                        <td colspan="9">
                            <b>RING</b>
                        </td>
                    </tr>
                    <tr id="trRingInitialLeft" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialMcpAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialMcpPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialPipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialPipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialDipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialDipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialTotalMotionAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingInitialTotalMotionPromLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trRingCurrentLeft" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentMcpAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentMcpPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentPipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentPipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentDipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentDipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentTotalMotionAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingCurrentTotalMotionPromLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trRingGoalLeft" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalMcpAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalMcpPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalPipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalPipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalDipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalDipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalTotalMotionAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblRingGoalTotalMotionPromLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trSmallLeft" runat="server">
                        <td colspan="9">
                            <b>SMALL</b>
                        </td>
                    </tr>
                    <tr id="trSmallInitialLeft" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialMcpAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialMcpPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialPipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialPipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialDipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialDipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialTotalMotionAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallInitialTotalMotionPromLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trSmallCurrentLeft" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentMcpAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentMcpPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentPipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentPipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentDipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentDipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentTotalMotionAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallCurrentTotalMotionPromLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trSmallGoalLeft" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalMcpAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalMcpPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalPipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalPipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalDipAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalDipPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalTotalMotionAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblSmallGoalTotalMotionPromLeft"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

    <div id="divFlexion" runat="server">
        <table>
            <tr>
                <td>
                    <span style="font-weight: bold;" id="spnFlexionHeader">Distance to Palmar Crease/Composite Flexion</span>
                </td>
                <td style="padding-left: 25px;">
                    <asp:Label runat="server" ID="lblDistanceUnit"></asp:Label>
                </td>
            </tr>
        </table>
        <table style="width: 100%">
            <tr>
                <td style="width: 30%;" id="tdFlexionRight" runat="server">
                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                        <tr>
                            <td colspan="3" style="border: 0; font-weight: bold;">RIGHT
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: center; font-weight: bold;">JOINT
                            </td>
                            <td style="text-align: center; font-weight: bold;">AROM
                            </td>
                            <td style="text-align: center; font-weight: bold;">PROM
                            </td>
                        </tr>
                        <tr>
                            <td>Index
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionIndexAromRight"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionIndexPromRight"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>Middle
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionMiddleAromRight"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionMiddlePromRight"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>Ring
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionRingAromRight"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionRingPromRight"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>Small
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionSmallAromRight"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionSmallPromRight"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
                <td style="width: 5%;"></td>
                <td style="width: 30%;" id="tdFlexionLeft" runat="server">
                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                        <tr>
                            <td colspan="3" style="border: 0; font-weight: bold;">LEFT
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: center; font-weight: bold;">JOINT
                            </td>
                            <td style="text-align: center; font-weight: bold;">AROM
                            </td>
                            <td style="text-align: center; font-weight: bold;">PROM
                            </td>
                        </tr>
                        <tr>
                            <td>Index
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionIndexAromLeft"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionIndexPromLeft"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>Middle
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionMiddleAromLeft"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionMiddlePromLeft"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>Ring
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionRingAromLeft"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionRingPromLeft"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>Small
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionSmallAromLeft"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexionSmallPromLeft"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
                <td style="width: 35%;"></td>
            </tr>
        </table>
    </div>

    <div id="divOpposition" runat="server">
        <span style="font-weight: bold;" id="spnOppositionHeader">Opposition</span>
        <table>
            <tr>
                <td></td>
                <td style="font-weight: bold; text-align: left; width: 65px;" id="tdOppositionIndexHeader" runat="server">Index
                </td>
                <td style="font-weight: bold; text-align: left; width: 65px;" id="tdOppositionMiddleHeader" runat="server">Middle
                </td>
                <td style="font-weight: bold; text-align: left; width: 65px;" id="tdOppositionRingHeader" runat="server">Ring
                </td>
                <td style="font-weight: bold; text-align: left; width: 65px;" id="tdOppositionSmallHeader" runat="server">Small
                </td>
            </tr>
            <tr id="trOppositionRight" runat="server">
                <td style="padding-right: 15px;">Patient can touch right
                </td>
                <td id="tdOppositionIndexRight" runat="server">
                    <asp:Label runat="server" ID="lblOppositionIndexRight"></asp:Label>
                </td>
                <td id="tdOppositionMiddleRight" runat="server">
                    <asp:Label runat="server" ID="lblOppositionMiddleRight"></asp:Label>
                </td>
                <td id="tdOppositionRingRight" runat="server">
                    <asp:Label runat="server" ID="lblOppositionRingRight"></asp:Label>
                </td>
                <td id="tdOppositionSmallRight" runat="server">
                    <asp:Label runat="server" ID="lblOppositionSmallRight"></asp:Label>
                </td>
            </tr>
            <tr id="trOppositionLeft" runat="server">
                <td style="padding-right: 15px;">Patient can touch left
                </td>
                <td id="tdOppositionIndexLeft" runat="server" style="padding-right: 5px;">
                    <asp:Label runat="server" ID="lblOppositionIndexLeft"></asp:Label>
                </td>
                <td id="tdOppositionMiddleLeft" runat="server" style="padding-right: 5px;">
                    <asp:Label runat="server" ID="lblOppositionMiddleLeft"></asp:Label>
                </td>
                <td id="tdOppositionRingLeft" runat="server" style="padding-right: 5px;">
                    <asp:Label runat="server" ID="lblOppositionRingLeft"></asp:Label>
                </td>
                <td id="tdOppositionSmallLeft" runat="server" style="padding-right: 5px;">
                    <asp:Label runat="server" ID="lblOppositionSmallLeft"></asp:Label>
                </td>
            </tr>
        </table>
    </div>

    <table id="tblRangeOfMotionComments" runat="server">
        <tr>
            <td style="padding-right: 5px;">
                <b>Range of Motion Comments</b>
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblRangeOfMotionComments"></asp:Label>
            </td>
        </tr>
    </table>

</div>
<%-- HAND: RANGE OF MOTION END --%>

<%-- HAND: STRENGTH & SENSITIVITY START --%>
<div id="StrengthSensibility" runat="server">
    <span class="bold">Strength & Sensibility:</span>
</div>
<div style="padding-left:5px;">
    <table id="tblSS" runat="server">
        <tr>
            <td><span style="font-weight: bold;" id="spnStrength">Strength&nbsp; &nbsp;&nbsp; &nbsp;</span></td>
            <td>
                <asp:Label runat="server" ID="lblStrengthUnit"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblStrength" runat="server">
        <tr>
            <td id="tdDynamometerRight" runat="server"><b>
                <asp:Label runat="server" ID="lblRight"></asp:Label></b></td>
            <td style="width: 5%;"></td>
            <td id="tdDynamometerLeft" runat="server"><b>
                <asp:Label runat="server" ID="lblLeft"></asp:Label></b></td>
        </tr>
        <tr>
            <td style="border: 0; vertical-align: top;">
                <table id="tblDynamometerRight" runat="server" class="borderTable" style="border-collapse: collapse;">
                    <tr style="border: 0; text-align: center; font-weight: bolder;">
                        <td>&nbsp;Dynamometer&nbsp;</td>
                        <td>&nbsp;Trial 1&nbsp;</td>
                        <td>&nbsp;Trial 2&nbsp;</td>
                        <td>&nbsp;Trial 3&nbsp;</td>
                        <td>&nbsp;Average&nbsp;</td>
                    </tr>
                    <tr id="trDynamometerRight1" runat="server">
                        <td>Position 1</td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight1Trial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight1Trial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight1Trial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight1Avg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerRight2" runat="server">
                        <td>Position 2</td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight2Trial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight2Trial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight2Trial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight2Avg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerRight3" runat="server">
                        <td>Position 3</td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight3Trial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight3Trial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight3Trial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight3Avg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerRight4" runat="server">
                        <td>Position 4</td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight4Trial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight4Trial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight4Trial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight4Avg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerRight5" runat="server">
                        <td>Position 5</td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight5Trial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight5Trial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight5Trial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPositionRight5Avg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerRight6" runat="server">
                        <td>Tip to Tip (2 Point)</td>
                        <td>
                            <asp:Label runat="server" ID="lblRightTipTopTrial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblRightTipTopTrial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblRightTipTopTrial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblRightTipTopAvg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerRight7" runat="server">
                        <td>Lateral Pinch</td>
                        <td>
                            <asp:Label runat="server" ID="lblRightLateralPinchTrial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblRightLateralPinchTrial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblRightLateralPinchTrial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblRightLateralPinchTrialAvg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerRight8" runat="server">
                        <td>3 Point Pinch</td>
                        <td>
                            <asp:Label runat="server" ID="lblRight3PtPinchTrial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblRight3PtPinchTrial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblRight3PtPinchTrial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblRight3PtPinchAvg"></asp:Label></td>
                    </tr>
                </table>
            </td>
            <td style="width: 5%;"></td>
            <td style="border: 0; vertical-align: top;">
                <table id="tblDynamometerLeft" runat="server" class="borderTable" style="border-collapse: collapse;">
                    <tr style="border: 0; text-align: center; font-weight: bolder;">
                        <td>&nbsp;Dynamometer&nbsp;</td>
                        <td>&nbsp;Trial 1&nbsp;</td>
                        <td>&nbsp;Trial 2&nbsp;</td>
                        <td>&nbsp;Trial 3&nbsp;</td>
                        <td>&nbsp;Average&nbsp;</td>
                    </tr>
                    <tr id="trDynamometerLeft1" runat="server">
                        <td>Position 1</td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition1Trial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition1Trial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition1Trial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition1Avg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerLeft2" runat="server">
                        <td>Position 2</td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition2Trial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition2Trial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition2Trial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition2Avg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerLeft3" runat="server">
                        <td>Position 3</td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition3Trial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition3Trial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition3Trial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition3Avg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerLeft4" runat="server">
                        <td>Position 4</td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition4Trial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition4Trial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition4Trial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition4Avg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerLeft5" runat="server">
                        <td>Position 5</td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition5Trial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition5Trial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition5Trial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftPosition5Avg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerLeft6" runat="server">
                        <td>Tip to Tip (2 Point)</td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftTipTopTrial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftTipTopTrial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftTipTopTrial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftTipTopAvg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerLeft7" runat="server">
                        <td>Lateral Pinch</td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftLateralPinchTrial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftLateralPinchTrial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftLateralPinchTrial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeftLateralPinchTrialAvg"></asp:Label></td>
                    </tr>
                    <tr id="trDynamometerLeft8" runat="server">
                        <td>3 Point Pinch</td>
                        <td>
                            <asp:Label runat="server" ID="lblLeft3PtPinchTrial1"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeft3PtPinchTrial2"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeft3PtPinchTrial3"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblLeft3PtPinchAvg"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <div id="divStrengthCommentsSection" runat="server">
        <strong>Strength Comments</strong><br />
        <div id="divRapidExchange" runat="server">
            <asp:Label runat="server" ID="lblRapidExchange"></asp:Label></div>
        <div id="divSubmaximalEffort" runat="server">
            <asp:Label runat="server" ID="lblSubmaximalEffort"></asp:Label></div>
        <div id="divStrengthComments" runat="server">
            <asp:Label runat="server" ID="lblStrengthComments"></asp:Label></div>
    </div>
    <table id="tblSensibility" runat="server">
        <tr>
            <td colspan="2"><b>Sensibility</b></td>
        </tr>
        <tr id="trDigiPad" runat="server">
            <td id="td2PtDigiPad" runat="server" colspan="2" style="text-align: left;">
                <b>Digit Pad - Two Point Discrimination</b></td>
            <td style="width: 5%"></td>
            <td id="tdMonoDigiPad" runat="server"><b>Digit Pad - Monofilament</b></td>
        </tr>
        <tr>
            <td id="tdtbl2PtDigiPad" runat="server" colspan="2" style="border: 0; vertical-align: top;">
                <table id="tbl2PtDigiPad" runat="server" class="borderTable" style="border-collapse: collapse; text-wrap: normal;">
                    <tr style="border: 0; text-align: center;">
                        <th>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</th>
                        <th>&nbsp;&nbsp;Right&nbsp;&nbsp;</th>
                        <th>&nbsp;&nbsp;Left&nbsp;&nbsp;</th>
                    </tr>
                    <tr id="trThumbRadial2Pt" runat="server">
                        <td><b>Thumb - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrThumbRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrThumbRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trThumbUlnar2Pt" runat="server">
                        <td><b>Thumb - Ulnar </b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrThumbUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrThumbUlnarLeft"></asp:Label></td>
                    </tr>
                    <tr id="trIndexRadial2Pt" runat="server">
                        <td><b>Index - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrIndexRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrIndexRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trIndexUlnar2Pt" runat="server">
                        <td><b>Index - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrIndexUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrIndexUlnarLeft"></asp:Label></td>
                    </tr>
                    <tr id="trMiddleRadial2Pt" runat="server">
                        <td><b>Middle - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrMiddleRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrMiddleRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trMiddleUlnar2Pt" runat="server">
                        <td><b>Middle - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrMiddleUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrMiddleUlnarLeft"></asp:Label></td>
                    </tr>
                    <tr id="trRingRadial2Pt" runat="server">
                        <td><b>Ring - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrRingRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrRingRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trRingUlnar2Pt" runat="server">
                        <td><b>Ring - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrRingUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrRingUlnarLeft"></asp:Label></td>
                    </tr>
                    <tr id="trSmallRadial2Pt" runat="server">
                        <td><b>Small - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrSmallRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrSmallRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trSmallUlnar2Pt" runat="server">
                        <td><b>Small - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrSmallUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrSmallUlnarLeft"></asp:Label></td>
                    </tr>
                    <tr id="trPalmarRadial2Pt" runat="server">
                        <td><b>Palmar - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrPalmarRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrPalmarRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trPalmarUlnar2Pt" runat="server">
                        <td><b>Palmar - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrPalmarUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrPalmarUlnarLeft"></asp:Label></td>
                    </tr>
                    <tr id="trDorsalRadial2Pt" runat="server">
                        <td><b>Dorsal - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrDorsalRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrDorsalRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trDorsalUlnar2Pt" runat="server">
                        <td><b>Dorsal - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrDorsalUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lbl2PtDescrDorsalUlnarLeft"></asp:Label></td>
                    </tr>
                </table>
            </td>
            <td style="width: 5%"></td>
            <td style="border: 0; vertical-align: top;">
                <table id="tblMonoDigiPad" runat="server" class="borderTable" style="border-collapse: collapse; text-wrap: normal;">
                    <tr style="border: 0; text-align: center">
                        <th>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</th>
                        <th>&nbsp;&nbsp;Right&nbsp;&nbsp;</th>
                        <th>&nbsp;&nbsp;Left&nbsp;&nbsp;</th>
                    </tr>
                    <tr id="trThumbRadialMonofila" runat="server">
                        <td><b>Thumb - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaThumbRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaThumbRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trThumbUlnarMonofila" runat="server">
                        <td><b>Thumb - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaThumbUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaThumbUlnarLeft"></asp:Label></td>
                    </tr>
                    <tr id="trIndexRadialMonofila" runat="server">
                        <td><b>Index - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaIndexRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaIndexRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trIndexUlnarMonofila" runat="server">
                        <td><b>Index - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaIndexUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaIndexUlnarLeft"></asp:Label></td>
                    </tr>
                    <tr id="trMiddleRadialMonofila" runat="server">
                        <td><b>Middle - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaMiddleRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaMiddleRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trMiddleUlnarMonofila" runat="server">
                        <td><b>Middle - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaMiddleUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaMiddleUlnarLeft"></asp:Label></td>
                    </tr>
                    <tr id="trRingRadialMonofila" runat="server">
                        <td><b>Ring - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaRingRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaRingRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trRingUlnarMonofila" runat="server">
                        <td><b>Ring - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaRingUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaRingUlnarLeft"></asp:Label></td>
                    </tr>
                    <tr id="trSmallRadialMonofila" runat="server">
                        <td><b>Small - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaSmallRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaSmallRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trSmallUlnarMonofila" runat="server">
                        <td><b>Small - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaSmallUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaSmallUlnarLeft"></asp:Label></td>
                    </tr>
                    <tr id="trPalmarRadialMonofila" runat="server">
                        <td><b>Palmar - Radial &nbsp;&nbsp;</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaPalmarRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaPalmarRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trPalmarUlnarMonofila" runat="server">
                        <td><b>Palmar - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaPalmarUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaPalmarUlnarLeft"></asp:Label></td>
                    </tr>
                    <tr id="trDorsalRadialMonofila" runat="server">
                        <td><b>Dorsal - Radial</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaDorsalRadialRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaDorsalRadialLeft"></asp:Label></td>
                    </tr>
                    <tr id="trDorsalUlnarMonofila" runat="server">
                        <td><b>Dorsal - Ulnar</b></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaDorsalUlnarRight"></asp:Label></td>
                        <td>&nbsp;<asp:Label runat="server" ID="lblMonofilaDorsalUlnarLeft"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

    <!--Begin by Kamran Ahmad for CLIN-2074 on 10/27-->
    <span style="font-weight: bold;" id="spnHandNerveHeader" runat="server">Specific Hand Nerve Testing</span>
    <%--<br />
    <br />--%>
    <table id="tblHandNerveTesting" runat="server" class="borderTable" style="border-spacing: 0; border-collapse: collapse;">
        <tr>
            <td style="text-align: center; font-weight: bold; border: none; padding-left: 0;">Nerve Distribution</td>
            <td style="text-align: center; font-weight: bold; border: none;" id="thLightTouch" runat="server">Light Touch</td>
            <td style="text-align: center; font-weight: bold; border: none;" id="thDeepPressure" runat="server">Deep Pressure</td>
            <td style="text-align: center; font-weight: bold; border: none;" id="thPinPrick" runat="server">Pin Prick</td>
            <td style="text-align: center; font-weight: bold; border: none; padding-right: 0;" id="thTemperature" runat="server">Temperature</td>
        </tr>
        <tr>
            <td></td>
            <td style="text-align: center;" id="tdLightTouchLR" runat="server">Right/Left</td>
            <td style="text-align: center;" id="tdDeepPressureLR" runat="server">Right/Left</td>
            <td style="text-align: center;" id="tdPinPrickLR" runat="server">Right/Left</td>
            <td style="text-align: center;" id="tdTemperatureLR" runat="server">Right/Left</td>
        </tr>
        <tr id="trRadial" runat="server">
            <td style="font-weight: bold; text-align: center;">Radial</td>
            <td id="tdRadialLightTouch" runat="server">
                <asp:Label runat="server" ID="lblHandNerveRadialLightTouchRight"></asp:Label>
                /
            <asp:Label runat="server" ID="lblHandNerveRadialLightTouchLeft"></asp:Label></td>
            <td id="tdRadialDeepPressure" runat="server">
                <asp:Label runat="server" ID="lblHandNerveRadialDeepPressureRight"></asp:Label>
                /
            <asp:Label runat="server" ID="lblHandNerveRadialDeepPressureLeft"></asp:Label></td>
            <td id="tdRadialPinPrick" runat="server">
                <asp:Label runat="server" ID="lblHandNerveRadialPinPrickRight"></asp:Label>
                /
            <asp:Label runat="server" ID="lblHandNerveRadialPinPrickLeft"></asp:Label></td>
            <td id="tdRadialTemperature" runat="server">
                <asp:Label runat="server" ID="lblHandNerveRadialTemperatureRight"></asp:Label>
                /
            <asp:Label runat="server" ID="lblHandNerveRadialTemperatureLeft"></asp:Label></td>
        </tr>
        <tr id="trMedian" runat="server">
            <td style="font-weight: bold; text-align: center;">Median</td>
            <td id="tdMedianLightTouch" runat="server">
                <asp:Label runat="server" ID="lblHandNerveMedianLightTouchRight"></asp:Label>
                /
            <asp:Label runat="server" ID="lblHandNerveMedianLightTouchLeft"></asp:Label></td>
            <td id="tdMedianDeepPressure" runat="server">
                <asp:Label runat="server" ID="lblHandNerveMedianDeepPressureRight"></asp:Label>
                /
            <asp:Label runat="server" ID="lblHandNerveMedianDeepPressureLeft"></asp:Label></td>
            <td id="tdMedianPinPrick" runat="server">
                <asp:Label runat="server" ID="lblHandNerveMedianPinPrickRight"></asp:Label>
                /
            <asp:Label runat="server" ID="lblHandNerveMedianPinPrickLeft"></asp:Label></td>
            <td id="tdMedianTemperature" runat="server">
                <asp:Label runat="server" ID="lblHandNerveMedianTemperatureRight"></asp:Label>
                /
            <asp:Label runat="server" ID="lblHandNerveMedianTemperatureLeft"></asp:Label></td>
        </tr>
        <tr id="trUlnar" runat="server">
            <td style="font-weight: bold; text-align: center;">Ulnar</td>
            <td id="tdUlnarLightTouch" runat="server">
                <asp:Label runat="server" ID="lblHandNerveUlnarLightTouchRight"></asp:Label>
                /
            <asp:Label runat="server" ID="lblHandNerveUlnarLightTouchLeft"></asp:Label></td>
            <td id="tdUlnarDeepPressure" runat="server">
                <asp:Label runat="server" ID="lblHandNerveUlnarDeepPressureRight"></asp:Label>
                /
            <asp:Label runat="server" ID="lblHandNerveUlnarDeepPressureLeft"></asp:Label></td>
            <td id="tdUlnarPinPrick" runat="server">
                <asp:Label runat="server" ID="lblHandNerveUlnarPinPrickRight"></asp:Label>
                /
            <asp:Label runat="server" ID="lblHandNerveUlnarPinPrickLeft"></asp:Label></td>
            <td id="tdUlnarTemperature" runat="server">
                <asp:Label runat="server" ID="lblHandNerveUlnarTemperatureRight"></asp:Label>
                /
            <asp:Label runat="server" ID="lblHandNerveUlnarTemperatureLeft"></asp:Label></td>
        </tr>

    </table>
    <%--<br />--%>
    <!--End by Kamran Ahmad for CLIN-2074 on 10/27-->
    <span id="spnSenseComments" runat="server"><strong>Sensibility Comments</strong></span><br />
    <asp:Label runat="server" ID="lblSensibilityComments"></asp:Label><br />
</div>
<%-- HAND: STRENGTH & SENSITIVITY END --%>

<%-- HAND: EDEMA & SPECIAL TESTS START --%>
<div id="EdemaSpecialTests" runat="server">
    <span class="bold">Edema & Special Tests:</span>
</div>
<div style="padding-left:5px;">
    <table id="tblEdemaDistanceUnit" runat="server">
        <tr>
            <td><span style="font-weight: bold;" id="spnEdema">Edema&nbsp; &nbsp;&nbsp; &nbsp;</span></td>
            <td>
                <asp:Label runat="server" ID="lblEdemaDistanceUnit"></asp:Label>
            </td>
        </tr>
    </table>
    <div id="divMetacarpal" runat="server">
        <label>
            <span><strong>Metacarpal Phalanges</strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span><span id="spnMetaRight" runat="server">Right&nbsp;&nbsp;<asp:Label runat="server" ID="lblMetacarpalRight"></asp:Label></span>
            <span id="spnMetaLeft" runat="server">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Left&nbsp;&nbsp;<asp:Label runat="server" ID="lblMetacarpalLeft"></asp:Label></span>
            <span id="spnMetaDiff" runat="server">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Difference&nbsp;&nbsp;<asp:Label runat="server" ID="lblMetacarpalDiff"></asp:Label></span>
        </label>
    </div>
    <table id="tblEdema" runat="server" style="width: 100%;">
        <tr>
            <td id="tdRight" runat="server" style="width: 50%;"><b>
                <asp:Label runat="server" ID="lblEdemaRight"></asp:Label></b></td>
            <td style="width: 10px;"></td>
            <td id="tdLeft" runat="server" style="width: 50%;"><b>
                <asp:Label runat="server" ID="lblEdemaLeft"></asp:Label></b></td>
        </tr>
        <tr>
            <td id="td1" runat="server" style="border: 0; vertical-align: top; width: 50%;">
                <table id="tblEdemaRight" runat="server" class="borderTable" style="border-collapse: collapse; width: 90%;">
                    <tr id="trEdemaRight" runat="server" style="border: 0; text-align: center; font-weight: bolder;">
                        <td>&nbsp;Site&nbsp;</td>
                        <td>&nbsp;Index&nbsp;</td>
                        <td>&nbsp;Middle&nbsp;</td>
                        <td>&nbsp;Ring&nbsp;</td>
                        <td>&nbsp;Small&nbsp;</td>
                        <td>&nbsp;Site&nbsp;</td>
                        <td>&nbsp;Thumb&nbsp;</td>
                    </tr>
                    <tr id="trP1Right" runat="server">
                        <td><b>P1(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblP1IndexRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP1MiddleRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP1RingRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP1SmallRight"></asp:Label></td>
                        <td style="text-align: center;">
                            <b>P1(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblP1ThumbRight"></asp:Label></td>
                    </tr>
                    <tr id="trPIPRight" runat="server">
                        <td><b>PIP(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblPIPIndexRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPIPMiddleRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPIPRingRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPIPSmallRight"></asp:Label></td>
                        <td style="text-align: center;">
                            <b>PIP(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblPIPThumbRight"></asp:Label></td>
                    </tr>
                    <tr id="trP2Right" runat="server">
                        <td><b>P2(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblP2IndexRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP2MiddleRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP2RingRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP2SmallRight"></asp:Label></td>
                        <td style="text-align: center;">
                            <b>P2(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblP2ThumbRight"></asp:Label></td>
                    </tr>
                    <tr id="trDIPRight" runat="server">
                        <td><b>DIP(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblDIPIndexRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblDIPMiddleRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblDIPRingRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblDIPSmallRight"></asp:Label></td>
                    </tr>
                    <tr id="trP3Right" runat="server">
                        <td><b>P3(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblP3IndexRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP3MiddleRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP3RingRight"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP3SmallRight"></asp:Label></td>
                    </tr>
                </table>
            </td>
            <td style="width: 10px;"></td>
            <td id="td2" runat="server" style="border: 0; vertical-align: top; width: 50%;">
                <table id="tblEdemaLeft" runat="server" class="borderTable" style="border-collapse: collapse; width: 90%;">
                    <tr id="trEdemaLeft" runat="server" style="border: 0; text-align: center; font-weight: bolder;">
                        <td>&nbsp;Site&nbsp;</td>
                        <td>&nbsp;Index&nbsp;</td>
                        <td>&nbsp;Middle&nbsp;</td>
                        <td>&nbsp;Ring&nbsp;</td>
                        <td>&nbsp;Small&nbsp;</td>
                        <td>&nbsp;Site&nbsp;</td>
                        <td>&nbsp;Thumb&nbsp;</td>
                    </tr>
                    <tr id="trP1Left" runat="server">
                        <td><b>P1(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblP1IndexLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP1MiddleLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP1RingLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP1SmallLeft"></asp:Label></td>
                        <td style="text-align: center;">
                            <b>P1(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblP1ThumbLeft"></asp:Label></td>
                    </tr>
                    <tr id="trPIPLeft" runat="server">
                        <td><b>PIP(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblPIPIndexLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPIPMiddleLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPIPRingLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPIPSmallLeft"></asp:Label></td>
                        <td style="text-align: center;">
                            <b>PIP(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblPIPThumbLeft"></asp:Label></td>
                    </tr>
                    <tr id="trP2Left" runat="server">
                        <td><b>P2(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblP2IndexLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP2MiddleLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP2RingLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP2SmallLeft"></asp:Label></td>
                        <td style="text-align: center;">
                            <b>P2(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblP2ThumbLeft"></asp:Label></td>
                    </tr>
                    <tr id="trDIPLeft" runat="server">
                        <td><b>DIP(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblDIPIndexLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblDIPMiddleLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblDIPRingLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblDIPSmallLeft"></asp:Label></td>
                    </tr>
                    <tr id="trP3Left" runat="server">
                        <td><b>P3(cm)</b></td>
                        <td>
                            <asp:Label runat="server" ID="lblP3IndexLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP3MiddleLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP3RingLeft"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblP3SmallLeft"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <div id="divVolumetricResults" runat="server">
        <label>
            <span><strong>Volumetric Displacement</strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span><span id="spnVolumetricRight" runat="server">Right&nbsp;&nbsp;<asp:Label runat="server" ID="lblVolumetricRight"></asp:Label>
                (ml)</span>
            <span id="spnVolumetricLeft" runat="server">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Left&nbsp;&nbsp;<asp:Label runat="server" ID="lblVolumetricLeft"></asp:Label>
                (ml)</span>
            <span id="spnVolumetricDiff" runat="server">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Difference&nbsp;&nbsp;<asp:Label runat="server" ID="lblVolumetricDiff"></asp:Label>
                (ml)</span>
        </label>
    </div>

    <div id="divDexterityComments" runat="server">
        <label>
            <span><strong>Dexterity and Coordination Test Results</strong></span><br />
            <asp:Label runat="server" ID="lblDexterityComments"></asp:Label>
        </label>
    </div>
    <span id="spnSplTests" runat="server" style="font-weight: bold;">Special Tests</span>
    <WoundExpert:SpecialTestsViewer runat="server" ID="specialTestsViewer" />
</div>
<%-- HAND: EDEMA & SPECIAL TESTS END --%>
