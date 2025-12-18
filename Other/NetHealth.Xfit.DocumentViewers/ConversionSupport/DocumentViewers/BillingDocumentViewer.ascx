<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_BillingDocumentViewer" Codebehind="BillingDocumentViewer.ascx.cs" %>
<div id="divDiagnosisHeader" runat="server" >
    <span class="bold" id="hDiagnosis" runat="server">Diagnosis</span>
    <table>
        <asp:Repeater runat="server" ID="rptDiagnoses" OnItemDataBound="rptDiagnoses_OnItemDataBound">
            <ItemTemplate>
                <tr>
                    <td style="padding-right: 10px;">
                        <asp:Label runat="server" ID="lblCode"></asp:Label>
                    </td>
                    <td style="padding-right: 10px;">
                        <asp:Label runat="server" ID="lblDescription"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblOnsetDate"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</div>
<div id="divDiagnosesBreak" runat="server">
</div>
<table>
    <tr id="trVisitStartTime" runat="server">
        <td style="font-weight: bold;">
            Visit Start Time&nbsp;
        </td>
        <td>
            <asp:Label ID="lblVisitStartTime" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trVisitEndTime" runat="server">
        <td style="font-weight: bold;">
            Visit End Time&nbsp;
        </td>
        <td>
            <asp:Label ID="lblVisitEndTime" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trVisitTimeZone" runat="server">
        <td style="font-weight: bold;">
            Time Zone&nbsp;
        </td>
        <td>
            <asp:Label ID="lblVisitTimeZone" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trVisitDuration" runat="server">
        <td style="font-weight: bold;">
            Visit Duration&nbsp;
        </td>
        <td>
            <asp:Label ID="lblVisitDuration" runat="server"></asp:Label>
        </td>
    </tr>
</table>
<div id="divTimeBreak" runat="server">
</div>
<span class="bold" id="hdrProcedures" runat="server">Procedures</span>
<asp:Repeater ID="rptProcedures" runat="server" OnItemDataBound="rptProcedures_ItemDataBound">
    <HeaderTemplate>
        <table>
            <tr>
                <td style="font-weight: bold; text-align: center;">
                    CPT
                </td>
                <td style="font-weight: bold; text-align: center; min-width: 100px;">
                    Export Code
                </td>
                <td style="font-weight: bold; width: 60%; padding-right: 10px; text-align: center;">
                    Intervention
                </td>
                <td style="font-weight: bold; padding-right: 5px; text-align: center;">
                    Modifier
                </td>
                <td style="font-weight: bold; padding-right: 5px; text-align: center;">
                    Minutes
                </td>
                <td style="font-weight: bold; padding-right: 5px; text-align: center;">
                    Units
                </td>
            </tr>
    </HeaderTemplate>
    <ItemTemplate>
        <tr>
            <td style="text-align: center;">
                <span style="white-space:nowrap;">
                    <asp:Label ID="lblCPT4Code" runat="server"></asp:Label><asp:Label ID="lblTimedProcedure" runat="server" CssClass="bold"> t </asp:Label>
                </span>
            </td>
            <td style="text-align: center;">
                <asp:Label ID="lblFacilityCPT4Code" runat="server"></asp:Label>
            </td>
            <td style="text-align:center;">
                <asp:Label ID="lblIntervention" runat="server"></asp:Label>
            </td>
            <td style="text-align: center;">
                <asp:Label ID="lblModifier" runat="server"></asp:Label>
            </td>
            <td style="text-align: center;">
                <asp:Label ID="lblMinutes" runat="server"></asp:Label>
            </td>
            <td style="text-align: center;">
                <asp:Label ID="lblUnits" runat="server"></asp:Label>
            </td>
        </tr>
    </ItemTemplate>
    <FooterTemplate>
        </table>
    </FooterTemplate>
</asp:Repeater>
<table id="tblTimedValues" runat="server" style="width:100%">
    <tr id="trTotalTimedMinutes" runat="server">
        <td style="width: 81%; text-align: right; padding-right: 10px;">Total Timed Minutes
        </td>
        <td>
            <asp:Label ID="lblTotalTimedMinutes" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trTotalTreatmentMinutes" runat="server">
        <td style="width: 81%; text-align: right; padding-right: 10px;">
            Total Treatment Minutes
        </td>
        <td>
            <asp:Label ID="lblTotalTreatmentMinutes" runat="server"></asp:Label>
        </td>
    </tr>
</table>
<div id="divProceduresBreak" runat="server">
</div>
<div id="divFLR" runat="server">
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
                    Export Code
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
                    <asp:Label ID="lblActiveCategoryCurrentGCodeFacilityCode" runat="server" />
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
                    <asp:Label ID="lblActiveCategoryGoalGCodeFacilityCode" runat="server" />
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
                <td style="padding-right: 10px;" runat="server">
                    <asp:Label ID="lblActiveCategoryDischargeCodeFacilityCode" runat="server" />
                </td>
                <td style="padding-right: 10px;">
                    <asp:Label ID="lblActiveCategoryDischargeModifier" runat="server" />
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <asp:Label ID="lblActiveCategoryDeterminedBy" runat="server" />
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
    <asp:Repeater ID="rptFLRGCodeCategories" runat="server" OnItemDataBound="rptFLRGCodeCategories_ItemDataBound">
        <HeaderTemplate>
            <table>
                <tr>
                    <td colspan="3" style="font-weight: bold;">
                        Completed G Codes
                    </td>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td colspan="3">
                    <asp:Label ID="lblCompleteCategoryText" runat="server"></asp:Label>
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
                    Export Code
                </td>
                <td style="font-weight: bold; padding-right: 10px;">
                    Impaired, Limited, or Restricted
                </td>
            </tr>
            <tr id="trCompleteCodeCurrent" runat="server">
                <td style="padding-right: 10px; font-weight: bold;">
                    Current
                </td>
                <td style="padding-right: 10px;">
                    <asp:Label ID="lblCompleteCategoryCurrentGCode" runat="server" />
                </td>
                <td style="padding-right: 10px;">
                    <asp:Label ID="lblCompleteCategoryCurrentGCodeFacilityCode" runat="server" />
                </td>
                <td style="padding-right: 10px;">
                    <asp:Label ID="lblCompleteCategoryCurrentModifier" runat="server" />
                </td>
            </tr>
            <tr>
                <td style="padding-right: 10px; font-weight: bold;">
                    Goal
                </td>
                <td style="padding-right: 10px;">
                    <asp:Label ID="lblCompleteCategoryGoalGCode" runat="server" />
                </td>
                <td style="padding-right: 10px;">
                    <asp:Label ID="lblCompleteCategoryGoalGCodeFacilityCode" runat="server" />
                </td>
                <td style="padding-right: 10px;">
                    <asp:Label ID="lblCompleteCategoryGoalModifier" runat="server" />
                </td>
            </tr>
            <tr>
                <td style="padding-right: 10px; font-weight: bold;">
                    Discharge
                </td>
                <td style="padding-right: 10px;">
                    <asp:Label ID="lblCompleteCategoryDischargeCode" runat="server" />
                </td>
                <td style="padding-right: 10px;">
                    <asp:Label ID="lblCompleteCategoryDischargeCodeFacilityCode" runat="server" />
                </td>
                <td style="padding-right: 10px;">
                    <asp:Label ID="lblCompleteCategoryDischargeModifier" runat="server" />
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>
<div id="divFLRCategoriesBreak" runat="server">
</div>
<span class="bold" id="hdrPQRS" runat="server">Physician Quality Reporting System (PQRS)</span>
<table id="tblPQRS" runat="server">
    <tr id="trPQRS128" runat="server">
        <td style="border-bottom: 1px solid black;">
            <table>
                <tr>
                    <td>128 - Preventive Care and Screening: Body Mass Index (BMI) Screening and Follow-Up
                    </td>
                </tr>
                <tr>
                    <td style="padding-left: 20px;">
                        <asp:Label ID="lblPQRS128Text" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr id="trPQRS130" runat="server">
        <td style="border-bottom: 1px solid black;">
            <table>
                <tr>
                    <td>130 - Documentation of Current Medications in Medical Record
                    </td>
                </tr>
                <tr>
                    <td style="padding-left: 20px;">
                        <asp:Label ID="lblPQRS130Text" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr id="trPQRS131" runat="server">
        <td style="border-bottom: 1px solid black;">
            <table>
                <tr>
                    <td>131 - Pain Assessment and Follow-Up
                    </td>
                </tr>
                <tr>
                    <td style="padding-left: 20px;">
                        <asp:Label ID="lblPQRS131Text" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr id="trPQRS154" runat="server">
        <td style="border-bottom: 1px solid black;">
            <table>
                <tr>
                    <td>154 - Falls: Risk Assessment
                    </td>
                </tr>
                <tr>
                    <td style="padding-left: 20px;">
                        <asp:Label ID="lblPQRS154Text" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr id="trPQRS155" runat="server">
        <td style="border-bottom: 1px solid black;">
            <table>
                <tr>
                    <td>155 - Falls: Plan of Care
                    </td>
                </tr>
                <tr>
                    <td style="padding-left: 20px;">
                        <asp:Label ID="lblPQRS155Text" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr id="trPQRS182" runat="server">
        <td style="border-bottom: 1px solid black;">
            <table>
                <tr>
                    <td>182 - Functional Outcomes Assessment
                    </td>
                </tr>
                <tr>
                    <td style="padding-left: 20px;">
                        <asp:Label ID="lblPQRS182Text" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
