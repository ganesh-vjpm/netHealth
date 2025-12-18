<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_AssessmentDocumentViewer" Codebehind="AssessmentDocumentViewer.ascx.cs" %>
<style>
    
     .mainTable {
         width: 100%;
     }

    .mainTable th {
        text-align: left;
    }

    .mainTable tr td:nth-child(1) {
        text-align: left;
        width: 80%;
        padding-left: 20px;
    }

    .mainTable tr td:nth-child(2) {
        text-align: left;
        width: 20%;
        padding-left: 7px;
    }
</style>


<div id="divDiagnosisHeader" runat="server" >
    <table class="mainTable">
        <tr>
            <th>Diagnosis</th>
            <th id="thOnsetDate" runat="server">Onset Date</th>
        </tr>
        <asp:Repeater runat="server" ID="rptDiagnoses" OnItemDataBound="rptDiagnoses_OnItemDataBound">
            <ItemTemplate>
                <tr>
                    <td>
                        <asp:Label runat="server" ID="lblDescription"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblOnsetDate"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Label runat="server" ID="lblComment"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</div>

<div id="divAssessmentAnalysis" runat="server">
    <div class="bold">Assessment</div>
    <div><asp:Label runat="server" ID="lblAssessmentAnalysis"></asp:Label></div>
</div>

<div id="divProgressReportingDates" runat="server" visible="false">
    <span class="bold">Progress Reporting Period </span>
    From <asp:Label runat="server" ID="lblProgressReportingStartDate"></asp:Label>
    To <asp:Label runat="server" ID="lblProgressReportingEndDate"></asp:Label>    
</div>

<span class="bold" id="hdrFLRCategories" runat="server">Functional Limitation Reporting</span>

<asp:Repeater ID="rptFLRGCodeActiveCategories" runat="server" OnItemDataBound="rptFLRGCodeActiveCategories_ItemDataBound">
    <HeaderTemplate>
        <table style="width: 100%;">
    </HeaderTemplate>
    <ItemTemplate>
        <tr>
            <td colspan="2" style="font-weight: bold;">G Code Category
            </td>
            <td>
                <asp:Label ID="lblActiveCategoryText" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="font-weight: bold; padding-right: 10px;">
                Status
            </td>
            <td style="font-weight: bold; padding-right: 10px;">
                G-Code
            </td>
            <td style="font-weight: bold; padding-right: 10px;">
                Impaired, Limited, or Restricted
            </td>
        </tr>
        <tr id="trActiveCodeCurrent" runat="server">
            <td style="padding-right: 10px; font-weight: bold;">
                Current
            </td>
            <td style="padding-right: 10px;">
                <asp:Label ID="lblActiveCategoryCurrentGCode" runat="server" />
            </td>
            <td style="padding-right: 10px;">
                <asp:Label ID="lblActiveCategoryCurrentModifier" runat="server" />
            </td>
        </tr>
        <tr>
            <td style="padding-right: 10px; font-weight: bold;">
                Goal
            </td>
            <td style="padding-right: 10px;">
                <asp:Label ID="lblActiveCategoryGoalGCode" runat="server" />
            </td>
            <td style="padding-right: 10px;">
                <asp:Label ID="lblActiveCategoryGoalModifier" runat="server" />
            </td>
        </tr>
        <tr id="trActiveCodeDischarge" runat="server">
            <td style="padding-right: 10px; font-weight: bold;">
                Discharge
            </td>
            <td style="padding-right: 10px;">
                <asp:Label ID="lblActiveCategoryDischargeCode" runat="server" />
            </td>
            <td style="padding-right: 10px;">
                <asp:Label ID="lblActiveCategoryDischargeModifier" runat="server" />
            </td>
        </tr>
        <tr id="trDeterminedBy" runat="server">
            <td colspan="5">
                Disability level determined by <asp:Label ID="lblActiveCategoryDeterminedBy" runat="server" />
            </td>
        </tr>
        <tr id="trImportedFromFOTO" visible="false" runat="server">
            <td colspan="5">
                Imported from FOTO
            </td>
        </tr>
    </ItemTemplate>
    <FooterTemplate>
        </table>
    </FooterTemplate>
</asp:Repeater>

<table id="tblFLRComments" runat="server">
    <tr>
        <td style="font-weight: bold;">Functional Limitation Reporting (FLR) Comments
        </td>
    </tr>
    <tr>
        <td>
            <asp:Label runat="server" ID="lblFLRComments"></asp:Label>
        </td>
    </tr>
</table>

<div id="divPrognosis" runat="server">
    <div class="bold">Prognosis</div>
    <div><asp:Label runat="server" ID="lblPrognosis"></asp:Label></div>
</div>

<div id="divSafetyConcernsTypes" runat="server" visible="false">
    <div class="bold">Safety Concerns</div>
    <div id="divCognitive" style="padding-left: 10px" runat="server" visible="false">
        <div class="bold">Cognitive</div>
        <div><asp:Label runat="server" ID="lblCognitive"></asp:Label></div>
    </div>
    <div id="divLanguage" style="padding-left: 10px" runat="server" visible="false">
        <div class="bold">Language</div>
        <div><asp:Label runat="server" ID="lblLanguage"></asp:Label></div>
    </div>
    <div id="divSpeech" style="padding-left: 10px" runat="server" visible="false">
        <div class="bold">Speech</div>
        <div><asp:Label runat="server" ID="lblSpeech"></asp:Label></div>
    </div>
    <div id="divSwallowing" style="padding-left: 10px" runat="server" visible="false">
        <div class="bold">Swallowing</div>
        <div><asp:Label runat="server" ID="lblSwallowing"></asp:Label></div>
    </div>
    <div id="divVoice" style="padding-left: 10px" runat="server" visible="false">
        <div class="bold">Voice</div>
        <div><asp:Label runat="server" ID="lblVoice"></asp:Label></div>
    </div>
</div>

<div id="divSafetyConcerns" runat="server">
    <div class="bold">Safety Concerns Comments</div>
    <div><asp:Label runat="server" ID="lblSafetyConcerns"></asp:Label></div>
</div>

<div id="divPatientAdherence" runat="server">
    <div class="bold">Patient Adherence</div>
    <div><asp:Label runat="server" ID="lblPatientAdherence"></asp:Label></div>
</div>

<div id="divPainLevel" runat="server">
    <div class="bold">Pain Level</div>
    <div><asp:Label runat="server" ID="lblPainLevel"></asp:Label></div>
</div>