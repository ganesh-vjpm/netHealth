<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_BalanceDocumentViewer" Codebehind="BalanceDocumentViewer.ascx.cs" %>
<style> 
     .PTAOTA{        
        width: 100%;
        padding-left: 10px;
    } 
    .PTAOTAMinutes{        
        width: 10%;        
        text-align:right !important;
    }  
    .PTAOTADescription{        
        width: 90%;
        text-align:left !important;
    }
</style>

<div id="divPTAOTABalanceAssitant" runat="server" class="divPTAOTASection" visible="true">
    <span id="spanPTAOTAAssitant" runat="server"><%= PTAOTAAssitantLabel %></span>
    <asp:Repeater runat="server"  ID="rptBalanceCpt4CodeGroupAssistant" OnItemDataBound="rptBalanceCpt4CodeGroupAssistant_OnItemDataBound">                                      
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
                    <asp:Label ID="lblBalanceCpt4CodeGroupAssistantCPT4Description" runat="server"></asp:Label>
                </td>
                <td style="text-align: center; float: right;">
                    <asp:Label ID="lblBalanceCpt4CodeGroupAssistantNumberOfMinutes" runat="server"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>

<div id="divPTAOTABalance" runat="server" class="divPTAOTASection" visible="true">
    <span id="spnPTAOTABalance" runat="server"><%= PTAOTALabel %></span>        
    <asp:Repeater runat="server" ID="rptBalanceCpt4CodeGroup" OnItemDataBound="rptBalanceCpt4CodeGroup_OnItemDataBound">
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
                    <asp:Label ID="lblBalanceCpt4CodeGroupCPT4Description" runat="server"></asp:Label>
                </td>
                <td style="text-align: center; float: right;">
                    <asp:Label ID="lblBalanceCpt4CodeGroupNumberOfMinutes" runat="server"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>

<table id="tblBalance" runat="server">
    <tr>
        <td id="thSittingBalance" runat="server" style="width: 50%; font-weight: bold;">Sitting Balance</td>
        <td id="thStandingBalance" runat="server" style="width: 50%; font-weight: bold;">Standing Balance</td>
    </tr>
    <tr id="trSittingStandingLabels" runat="server">
        <td>
            <asp:Label runat="server" ID="lblSitting"></asp:Label>
        </td>
        <td>
            <asp:Label runat="server" ID="lblStanding"></asp:Label>
        </td>
    </tr>
</table>
<table id="tblBalanceComments" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">
            Balance Comments
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblBalanceComments"></asp:Label>
        </td>
    </tr>
</table>

<span class="bold" id="hdrSingleLimbStance" runat="server">Single Limb Stance</span>
<table id="tblSingleLimbStance" runat="server">
    <tr>
        <td id="tdSingleLimbStanceLeft1" runat="server" style="padding-left: 50px;">Left&nbsp;&nbsp;</td>
        <td id="tdSingleLimbStanceLeft2" runat="server"><asp:Label runat="server" ID="lblSingleLimbStanceLeft"></asp:Label> seconds</td>
        <td style="width:10%">&nbsp;</td>
        <td id="tdSingleLimbStanceRight1" runat="server">Right&nbsp;&nbsp;</td>
        <td id="tdSingleLimbStanceRight2" runat="server" style="padding-right: 25px;"><asp:Label runat="server" ID="lblSingleLimbStanceRight"></asp:Label> seconds</td>

    </tr>
</table>
<table id="tblSingleLimbStanceComments" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">
            Single Limb Stance Comments
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblSingleLimbStanceComments"></asp:Label>
        </td>
    </tr>
</table>

<span class="bold" id="hdrRomberg" runat="server">Romberg</span>
<table id="tblRomberg" runat="server">
    <tr>
        <td id="tdRombergEyesOpen1" runat="server" style="padding-left: 50px;">Eyes Open&nbsp;&nbsp;</td>
        <td id="tdRombergEyesOpen2" runat="server"><asp:Label runat="server" ID="lblRombergEyesOpen"></asp:Label> seconds</td>
        <td style="width:10%">&nbsp;</td>
        <td id="tdRombergEyesClosed1" runat="server">Eyes Closed&nbsp;&nbsp;</td>
        <td id="tdRombergEyesClosed2" runat="server" style="padding-right: 25px;"><asp:Label runat="server" ID="lblRombergEyesClosed"></asp:Label> seconds</td>

    </tr>
</table>
<table id="tblRombergComments" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">
            Romberg Comments
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblRombergComments"></asp:Label>
        </td>
    </tr>
</table>

<span class="bold" id="hdrSharpenedRomberg" runat="server">Sharpened Romberg</span>
<table id="tblSharpenedRomberg" runat="server">
    <tr id="trSharpenedRombergRight" runat="server">
        <td style="padding-left: 50px; padding-right: 10px; font-weight:bold;">Right in front&nbsp;&nbsp;</td>
        <td id="tdSharpenedRombergEyesOpenRight1" runat="server">Eyes Open&nbsp;&nbsp;</td>
        <td id="tdSharpenedRombergEyesOpenRight2" runat="server"><asp:Label runat="server" ID="lblSharpenedRombergEyesOpenRight"></asp:Label> seconds</td>
        <td style="width:10%">&nbsp;</td>
        <td id="tdSharpenedRombergEyesClosedRight1" runat="server" style="padding-right: 10px;">Eyes Closed&nbsp;&nbsp;</td>
        <td id="tdSharpenedRombergEyesClosedRight2" runat="server" style="padding-right: 25px;"><asp:Label runat="server" ID="lblSharpenedRombergEyesClosedRight"></asp:Label> seconds</td>
    </tr>
    <tr id="trSharpenedRombergLeft" runat="server">
        <td style="padding-left: 50px; padding-right: 10px; font-weight:bold;">Left in front&nbsp;&nbsp;</td>
        <td id="tdSharpenedRombergEyesOpenLeft1" runat="server">Eyes Open&nbsp;&nbsp;</td>
        <td id="tdSharpenedRombergEyesOpenLeft2" runat="server"><asp:Label runat="server" ID="lblSharpenedRombergEyesOpenLeft"></asp:Label> seconds</td>
        <td style="width:10%">&nbsp;</td>
        <td  id="tdSharpenedRombergEyesClosedLeft1" runat="server" style="padding-right: 10px;">Eyes Closed&nbsp;&nbsp;</td>
        <td  id="tdSharpenedRombergEyesClosedLeft2" runat="server" style="padding-right: 25px;"><asp:Label runat="server" ID="lblSharpenedRombergEyesClosedLeft"></asp:Label> seconds</td>
    </tr>
</table>
<table id="tblSharpenedRombergComments" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">
            Sharpened Romberg Comments
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblSharpenedRombergComments"></asp:Label>
        </td>
    </tr>
</table>

<table id="tblReactiveBalanceStrategyComments" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">
            Reactive Balance Strategy
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblReactiveBalanceStrategyComments"></asp:Label>
        </td>
    </tr>
</table>

<table id="tblTimedUpAndGo" runat="server">
    <tr id="trTimedUpAndGo" runat="server">
        <td style="font-weight:bold;padding-right: 15px">Timed Up and Go</td>
        <td><asp:Label runat="server" ID="lblTimedUpAndGo"></asp:Label> seconds</td>
    </tr>
    <tr id="trAssistiveDevice" runat="server">
        <td colspan="2" style="font-weight:bold;padding-left: 50px;">Assistive Device Used During Test&nbsp;&nbsp;</td>
        <td style="padding-left: 10px;"><asp:Label runat="server" ID="lblTimedUpAndGoAssistiveDeviceUsed"></asp:Label></td>
    </tr>
</table>

<table id="tblTimedUpAndGoComments" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">
            Timed Up and Go Comments
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblTimedUpAndGoComments"></asp:Label>
        </td>
    </tr>
</table>

<span class="bold" id="hdrModifiedCTSIB" runat="server">Modified CTSIB, Clinical Test of Sensory Interaction on Balance</span>
<table id="tblModifiedCTSIB" runat="server">
    <tr id="trModifiedCTSIBEyesOpen" runat="server">
        <td id="tdModifiedCTSIBEyesOpenFirmSurface1" runat="server" style="padding-left: 50px;">Eyes Open on Firm Surface&nbsp;&nbsp;</td>
        <td id="tdModifiedCTSIBEyesOpenFirmSurface2" runat="server"><asp:Label runat="server" ID="lblModifiedCTSIBEyesOpenFirmSurface"></asp:Label> seconds</td>
        <td style="width:10%">&nbsp;</td>
        <td id="tdModifiedCTSIBEyesOpenFoamSurface1" runat="server">Eyes Open on Foam&nbsp;&nbsp;</td>
        <td id="tdModifiedCTSIBEyesOpenFoamSurface2" runat="server" style="padding-right: 25px;"><asp:Label runat="server" ID="lblModifiedCTSIBEyesOpenFoamSurface"></asp:Label> seconds</td>
    </tr>
    <tr id="trModifiedCTSIBEyesClosed" runat="server">
        <td id="tdModifiedCTSIBEyesClosedFirmSurface1" runat="server" style="padding-left: 50px;">Eyes Closed on Firm Surface&nbsp;&nbsp;</td>
        <td id="tdModifiedCTSIBEyesClosedFirmSurface2" runat="server"><asp:Label runat="server" ID="lblModifiedCTSIBEyesClosedFirmSurface"></asp:Label> seconds</td>
        <td style="width:10%">&nbsp;</td>
        <td id="tdModifiedCTSIBEyesClosedFoamSurface1" runat="server">Eyes Closed on Foam Surface&nbsp;&nbsp;</td>
        <td id="tdModifiedCTSIBEyesClosedFoamSurface2" runat="server" style="padding-right: 25px;"><asp:Label runat="server" ID="lblModifiedCTSIBEyesClosedFoamSurface"></asp:Label> seconds</td>
    </tr>
</table>
<table id="tblComputerPlatformPosturographyComments" runat="server">
    <tr>
        <td style="padding-right: 5px; font-weight: bold;">
            Computer Platform Posturography Comments
        </td>
    </tr>
    <tr>
        <td style="padding-right: 5px;">
            <asp:Label runat="server" ID="lblComputerPlatformPosturographyComments"></asp:Label>
        </td>
    </tr>
</table>