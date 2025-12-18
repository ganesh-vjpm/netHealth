<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_GaitAmbulationDocumentViewer" Codebehind="GaitAmbulationDocumentViewer.ascx.cs" %>
<style>
    .viewerTreatmentSection {
        padding-top: 10px;
        padding-left: 15px;
    }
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
<div id="divPTAOTAAmbulationTreatmentAssitant" runat="server" class="divPTAOTASection" visible="true">
    <span id="spanPTAOTAAssitant" runat="server"><%= PTAOTAAssitantLabel %></span>       
    <asp:Repeater runat="server"  ID="rptAmbulationTreatmentCpt4CodeGroupAssistant" OnItemDataBound="rptAmbulationTreatmentCpt4CodeGroupAssistant_OnItemDataBound">
        <HeaderTemplate>
            <table class="PTAOTA">
                <thead>
                    <tr>
                        <th class="PTAOTADescription"><%= PTAOTADescriptionHeader %></th>
                        <th class="PTAOTAMinutes" style="width:10%"><%= PTAOTAMinutesHeader %></th>
                    </tr>
                </thead>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <asp:Label ID="lblAmbulationTreatmentCpt4CodeGroupAssistantCPT4Description" runat="server"></asp:Label>
                </td>
                <td style="text-align: center; float: right;">
                    <asp:Label ID="lblAmbulationTreatmentCpt4CodeGroupAssistantNumberOfMinutes" runat="server"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>        
</div>
<div id="divPTAOTAAmbulationTreatment" runat="server" class="divPTAOTASection" visible="true">
    <span id="spnPTAOTAAmbulationTreatment" runat="server"><%= PTAOTALabel %></span>        
    <asp:Repeater runat="server" ID="rptAmbulationTreatmentCpt4CodeGroup" OnItemDataBound="rptAmbulationTreatmentCpt4CodeGroup_OnItemDataBound">
        <HeaderTemplate>
            <table class="PTAOTA">
                <thead>
                    <tr>
                        <th class="PTAOTADescription"><%= PTAOTADescriptionHeader %></th>
                        <th class="PTAOTAMinutes" style="width:10%"><%= PTAOTAMinutesHeader %></th>
                    </tr>
                </thead>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <asp:Label ID="lblAmbulationTreatmentCpt4CodeGroupCPT4Description" runat="server"></asp:Label>
                </td>
                <td style="text-align: center; float: right;">
                    <asp:Label ID="lblAmbulationTreatmentCpt4CodeGroupNumberOfMinutes" runat="server"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>            
</div>
<table id="tblGaitAmbulation" runat="server">
    <tr>
        <td colspan="3">
            <b>Device used during ambulation</b>
        </td>
        <td>
            <asp:Label ID="lblDevicesUsed" runat="server"></asp:Label>
        </td>
    </tr>
</table>

<table id="tblAmbulation" runat="server">
    <tr>
        <td colspan="3">
            <b> Ambulatory level of Function</b>
        </td>
    </tr>
    <tr>
        <td colspan="2">
        </td>
        <td style="width:33%; text-align:right" runat="server" id="tdDistance">
            Distance
        </td>
    </tr>
    <tr runat="server" id="trLevelSurfaces">
        <td>
            Level Surfaces:
        </td>
        <td style="width:33%; text-align:left">
            <asp:Label runat="server" ID="lblLevelSurfaces"></asp:Label>
        </td>
        <td style="width:33%; text-align:right" runat="server" id="tdLevelSurfacesDistace">
            <asp:Label runat="server" ID="lblLevelSurfacesDistace"></asp:Label>
        </td>
    </tr>
    <tr runat="server" id="trUnevenSurfaces">
        <td>
            Uneven Surfaces:
        </td>
        <td style="width:33%; text-align:left">
            <asp:Label runat="server" ID="lblUnevenSurfaces"></asp:Label>
        </td>
        <td style="width:33%; text-align:right" runat="server" id="tdUnevenSurfacesDistace">
            <asp:Label runat="server" ID="lblUnevenSurfacesDistace"></asp:Label>
        </td>
    </tr>
    <tr runat="server" id="trCurb">
        <td>
            Curb:
        </td>
        <td style="width:33%; text-align:left">
            <asp:Label runat="server" ID="lblCurb"></asp:Label>
        </td>
        <td style="width:33%; text-align:right" runat="server" id="tdCurbDistace">
            <asp:Label runat="server" ID="lblCurbDistace"></asp:Label>
        </td>
    </tr>
    <tr runat="server" id="trStairsWithoutRailing">
        <td>
            Stairs without Railing:
        </td>
        <td style="width:33%; text-align:left">
            <asp:Label runat="server" ID="lblStairsWithoutRailing"></asp:Label>
        </td>
        <td style="width:33%; text-align:right" runat="server" id="tdStairsWithoutRailingDistace">
            <asp:Label runat="server" ID="lblStairsWithoutRailingDistace"></asp:Label>
        </td>
    </tr>
    <tr runat="server" id="trStairsWithRailing">
        <td>
            Stairs with Railing:
        </td>
        <td style="width:33%; text-align:left">
            <asp:Label runat="server" ID="lblStairsWithRailing"></asp:Label>
        </td>
        <td style="width:33%; text-align:right" runat="server" id="tdStairsWithRailingDistace">
            <asp:Label runat="server" ID="lblStairsWithRailingDistace"></asp:Label>
        </td>
    </tr>
    <tr runat="server" id="trInclines">
        <td>
            Inclines:
        </td>
        <td style="width:33%; text-align:left">
            <asp:Label runat="server" ID="lblInclines"></asp:Label>
        </td>
        <td style="width:33%; text-align:right" runat="server" id="tdInclinesDistace">
            <asp:Label runat="server" ID="lblInclinesDistace"></asp:Label>
        </td>
    </tr>
</table>

<table id="tblAmbulationComments" runat="server">
    <tr>
        <td>
        <b>Ambulation Comments</b>
            </td>
    </tr>
    <tr>
        <td>
            <asp:Label runat="server" ID="lblAmbulationComments"></asp:Label>
        </td>
    </tr>
</table>

<table id="tblGaieAnalysis" runat="server">
    <tr>
        <td>
            <b>Gait Analysis</b>
        </td>
    </tr>
    <tr>
        <td>
            <asp:Label runat="server" ID="lblGaitAnalysis"></asp:Label>
        </td>
    </tr>
</table>

<table id="tblGaitSpeed" runat="server">
    <tr>
        <td>
            <b>Gait Speed (20' distance):</b>
        </td>
        <td>
            <asp:Label runat="server" ID="lblGaitSpeed"></asp:Label> ft/sec
        </td>
        <td colspan="2" style="text-align:center;">
            &nbsp;&nbsp;&nbsp;<asp:Label ID="lblAgenorm" runat="server"></asp:Label>
        </td>
    </tr>
</table>

<table id="tblGaitSpeedComments" runat="server">
    <tr>
        <td>
            <b>Gait Speed Comments</b>
        </td>
    </tr>
    <tr>
        <td>
            <asp:Label runat="server" ID="lblGaitSpeedComments"></asp:Label>
        </td>
    </tr>
</table>
