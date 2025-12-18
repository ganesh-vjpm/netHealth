<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_SocialHistoryDocumentViewer" CodeBehind="SocialHistoryDocumentViewer.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgInfoObtained" runat="server" Title="Information Obtained From">
    <asp:Label ID="lblInformationObtained" runat="server" /><asp:Label ID="lblUnableToObtainDetail" runat="server"></asp:Label>
</WoundExpert:ContentGroup>

<div id="divUnableToDiscuss" runat="server" visible="false">
    <asp:Label ID="lblUnableToDiscussPlan" ClientIDMode="Static" runat="server" Text="Unable to discuss Advanced Care Plan:" />
    <asp:Label ID="lblUnableToDiscussPlanAnswer" ClientIDMode="Static" runat="server" />
    <br />
</div>
<div id="divPlanDiscussed" runat="server" visible="false">
    <asp:Label ID="lblDiscussPlan" runat="server" Text="Advanced Care Plan was discussed with the patient and/or surrogate decision maker:" />
    <asp:Label ID="lblDiscussPlanAnswer" runat="server" />
    <br />
</div>

<WoundExpert:ContentGroup ID="cgPastFamilyHistory" runat="server" Title="Social History" BodyCSSClass="cgBodyNoBGNoPad">
    <table id="tblPastFamilyHistory" runat="server" width="100%">
        <tr>
            <td id="tdMainPastFamilyHistory" runat="server" />
        </tr>
    </table>
</WoundExpert:ContentGroup>

<WoundExpert:ContentGroup ID="cgDepressionScreening" runat="server" Title="Depression Screening" BodyCSSClass="cgBodyNoBGNoPad" Visible="false">
    <table id="tblDepressionScreening" runat="server" width="100%">
        <tr id="trUnableToObtainDepressionScreening" runat="server">
            <td colspan="2">
                <asp:Label ID="lblDepressionUnableToObtain" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trHomeCare" runat="server">
            <td>
                Home Care Visit: 
            </td>
            <td id="tdHomeCareYes" runat="server">
                Yes
            </td>
        </tr>
        <tr id="trDepressionScreeningTool" runat="server">
            <td>
                Depression Screening Tool: 
            </td>
            <td>
                <asp:Label ID="lblDepressionScreeningTool" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trDateOfScreening" runat="server">
            <td>
                Date of Screening: 
            </td>
            <td>
                <asp:Label ID="lblDateOfScreening" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trDepressionDiagnosis" runat="server">
            <td>
                Positive/Negative for Depression:
            </td>
            <td>
                <asp:Label ID="lblDepressionDiagnosis" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trFollowUpPlan" runat="server">
            <td>
                Follow-Up Plan: 
            </td>
            <td>
                <asp:Label ID="lblFollowUpPlan" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</WoundExpert:ContentGroup>

<WoundExpert:ContentGroup ID="cgHrsnScreening" runat="server" Title="Social Driver of Health Screening" BodyCSSClass="cgBodyNoBGNoPad" Visible="false">
    <table id="tblHrsnScreening" runat="server" width="100%">
        <tr id="trUnableToObtainHrsnScreening" runat="server">
            <td>
                <asp:Label ID="lblUnableToObtainHrsnStatus" runat="server"></asp:Label>
            </td>
            <td>
                <asp:Label ID="lblUnableToObtainHrsnScreeningReason" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trHrsnScreeningTool" runat="server">
            <td>
                HRSN Screening Tool:
            </td>
            <td id="td1" runat="server">
                <asp:Label ID="lblHrsnScreeningTool" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trHrsnDateOfScreening" runat="server">
            <td>
                Date of Screening: 
            </td>
            <td>
                <asp:Label ID="lblHrsnScreenDate" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trHrsnPatientDiagnosis" runat="server">
            <td>
                Positive/Negative for HRSN:
            </td>
            <td>
                <asp:Label ID="lblHrsnPatientDiagnosis" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trHrsnFollowUpPlan" runat="server">
            <td>
                Follow-Up Plan: 
            </td>
            <td>
                <asp:Label ID="lblHrsnFollowUpPlan" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trHrsnFollowUpDate" runat="server">
            <td>
                Follow-Up Date: 
            </td>
            <td>
                <asp:Label ID="lblHrsnFollowUpDate" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</WoundExpert:ContentGroup>
