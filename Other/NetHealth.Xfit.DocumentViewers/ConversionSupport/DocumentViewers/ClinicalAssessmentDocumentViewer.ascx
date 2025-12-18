<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ClinicalAssessmentDocumentViewer" Codebehind="ClinicalAssessmentDocumentViewer.ascx.cs" %>
<style>
    .padLeft10 {
        padding-left: 10px !important;
    }
</style>
<div id="divClinicalAssessment" runat="server">
    <hr />
    <h2>Clinical Assessment</h2>
    <div id="divClinicalAssessmentList" runat="server" style="padding-left: 10px;">
        <br />
        <asp:Repeater runat="server" ID="rptClinicalAssessment" OnItemDataBound="rptClinicalAssessment_OnItemDataBound">
            <HeaderTemplate>
                <table style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td class="padLeft10"></td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr id="trInjury">
                    <td class="padLeft10" runat="server">
                        <b>
                            <asp:Label runat="server" ID="lblInjury">Injury:</asp:Label></b>
                        <asp:Label runat="server" class="padLeft10" ID="lblInjuryValue"></asp:Label>
                    </td>
                </tr>
                <tr id="trCondition">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblCondition">Condition:</asp:Label></b>

                        <asp:Label runat="server" class="padLeft10" ID="lblConditionValue"></asp:Label>
                    </td>
                </tr>
                <tr id="trBodyPart">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblBodyPart"></asp:Label></b>

                        <asp:Label runat="server" class="padLeft10" ID="lblBodyPartValue"></asp:Label>
                    </td>
                </tr>
                <tr id="trCause">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblCause"></asp:Label></b>

                        <asp:Label runat="server" class="padLeft10" ID="lblCauseValue"></asp:Label>
                    </td>
                </tr>
                <tr id="trActivity">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblActivity"></asp:Label></b>

                        <asp:Label runat="server" class="padLeft10" ID="lblActivityValue"></asp:Label>
                    </td>
                </tr>
                <tr id="trLocation">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblLocation"></asp:Label></b>

                        <asp:Label runat="server" class="padLeft10" ID="lblLocationValue"></asp:Label>
                    </td>
                </tr>
                <tr id="trInjuryConditionNotes">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblInjuryConditionNotes"></asp:Label></b>

                        <asp:Label runat="server" class="padLeft10" ID="lblInjuryConditionNotesValue"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="padLeft10">
                        <hr />

                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr id="trInjury">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblInjury">Injury:</asp:Label></b>

                        <asp:Label runat="server" ID="lblInjuryValue"></asp:Label>
                    </td>
                </tr>
                <tr id="trCondition">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblCondition">Condition:</asp:Label></b>

                        <asp:Label runat="server" ID="lblConditionValue"></asp:Label>
                    </td>
                </tr>
                <tr id="trBodyPart">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblBodyPart">Body Part:</asp:Label></b>

                        <asp:Label runat="server" ID="lblBodyPartValue"></asp:Label>
                    </td>
                </tr>
                <tr id="trCause">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblCause"></asp:Label></b>

                        <asp:Label runat="server" ID="lblCauseValue"></asp:Label>
                    </td>
                </tr>
                <tr id="trActivity">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblActivity"></asp:Label></b>

                        <asp:Label runat="server" ID="lblActivityValue"></asp:Label>
                    </td>
                </tr>
                <tr id="trLocation">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblLocation"></asp:Label></b>

                        <asp:Label runat="server" ID="lblLocationValue"></asp:Label>
                    </td>
                </tr>
                <tr id="trInjuryConditionNotes">
                    <td class="padLeft10">
                        <b>
                            <asp:Label runat="server" ID="lblInjuryConditionNotes"></asp:Label></b>

                        <asp:Label runat="server" ID="lblInjuryConditionNotesValue"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="padLeft10">
                        <hr />
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
</div>
