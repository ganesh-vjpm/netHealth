<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_NeuromotorSystemDocumentViewer" Codebehind="NeuromotorSystemDocumentViewer.ascx.cs" %>

<style>
    .borderTable td {
        border: 1px solid black;
        border-collapse: collapse;
    }

    .divider {
        height: 3px;
        background-color: black;
    }

    td.medicalConcernsLeftColumn {
        width: 35%;
    }

    div.section {
        width: 100%;
    }

    .tblStaticRepeatedMotion td {
        vertical-align: top;
    }

    .tblMotionInitial th, .tblMotionRepeated th {
        padding: 0 5px 8px 5px !important;
    }

    .tblMotionInitial td, .tblMotionInitial th, .tblMotionRepeated td, .tblMotionRepeated th {
        text-align: center;
    }

    .tblMotionInitial td, .tblMotionRepeated td {
        height: 1.5em;
    }

    .tblMotionInitial td:first-child {
        text-align: right;
    }

    .ROM-TwoCells {
        width: 45%;
        vertical-align: top;
    }

    .ROM-table {
        width: 100%;
        border-collapse: collapse;
    }

    .ROM-table td:nth-child(1) {
        width: 150px;
    }

</style>

<div class="section" id="divMyotomes" runat="server">
    <span id="spnMyotomes" runat="server" style="font-weight: bold;">Myotomes</span>
    <asp:Repeater runat="server" ID="rptMyotomes" OnItemDataBound="rptMyotomes_OnItemDataBound">
        <HeaderTemplate>
            <table style="width: 100%;">
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="width: 15%;">
                    <asp:Label runat="server" ID="lblSpinalLevelText"></asp:Label>
                </td>
                <td style="width: 85%;">
                    <asp:Label runat="server" ID="lblResponseText"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>

<div class="section" id="divDeepTendonReflexes" runat="server">
    <span id="spnDeepTendonReflexes" runat="server" style="font-weight: bold;">Deep Tendon Reflexes</span>

    <asp:Repeater runat="server" ID="rptDeepTendonReflexes" OnItemDataBound="rptDeepTendonReflexes_OnItemDataBound">
        <HeaderTemplate>
            <table style="width: 100%;">
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="width: 20%;">
                    <asp:Label runat="server" ID="lblSpinalLevelText"></asp:Label>
                </td>
                <td style="width: 80%;">
                    <asp:Label runat="server" ID="lblResponseText"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>

<div class="section" id="divMuscleTone" runat="server">
    <span id="spnMuscleTone" runat="server" style="font-weight: bold;">Muscle Tone</span>

    <asp:Repeater runat="server" ID="rptMuscleTone" OnItemDataBound="rptMuscleTone_OnItemDataBound">
        <HeaderTemplate>
            <table style="width: 100%;">
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="width: 20%;">
                    <asp:Label runat="server" ID="lblSpinalLevelText"></asp:Label>
                </td>
                <td style="width: 80%;">
                    <asp:Label runat="server" ID="lblResponseText"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>

<div class="section" id="divBabinskiReflex" runat="server">
    <table style="width: 50%;">
        <tr>
            <td style="font-weight: bold; width: 50%;">
                Babinski Reflex
            </td>
            <td style="font-weight: bold; width: 25%;" id="tdBabinskiAbsentHeader" runat="server">
                Absent
            </td>
            <td style="font-weight: bold; width: 25%;" id="tdBabinskiPresentHeader" runat="server">
                Present
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td id="tdBabinskiAbsent" runat="server">
                <asp:Label runat="server" ID="lblBabinskiReflexAbsentCode"></asp:Label>
            </td>
            <td id="tdBabinskiPresent" runat="server">
                <asp:Label runat="server" ID="lblBabinskiReflexPresentCode"></asp:Label>
            </td>
        </tr>
    </table>
</div>

<div class="section" id="divMotorDisturbance" runat="server">
    <span id="spnMotorDisturbance" style="font-weight: bold;">Motor Disturbance</span>
    <br />
    <div><asp:Label runat="server" ID="lblMotorDisturbance"></asp:Label></div>
</div>

<div class="section" id="divEyeDominance" runat="server">
    <span id="spnEyeDominance" style="font-weight: bold;">Eye Dominance</span>
    <br />
    <div><asp:Label runat="server" ID="lblEyeDominance"></asp:Label></div>
</div>

<div class="section" id="divNeuromotorComments" runat="server">
    <span id="spnNeuromotorComments" style="font-weight: bold;">Neuromotor Comments</span>
    <br />
    <div><asp:Label runat="server" ID="lblNeuromotorComments"></asp:Label></div>
</div>