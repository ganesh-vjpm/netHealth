<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_MissedVisitReportDocumentViewer" Codebehind="MissedVisitReportDocumentViewer.ascx.cs" %>

<div id="divDiagnosis" runat="server">
    <div class="bold">Diagnoses</div>
    <table id="tblDiagnosis" width="100%">
        <tr>
            <th>Code</th>
            <th>Description</th>
            <th>Onset Date</th>
        </tr>
        <asp:Repeater runat="server" ID="rptDiagnoses" OnItemDataBound="rptDiagnoses_OnItemDataBound">
            <ItemTemplate>
                <tr>
                    <td style="text-align: left; padding-left: 20px;"><asp:Label runat="server" ID="lblDiagnosisCode"></asp:Label></td>
                    <td style="text-align: left; padding-left: 80px;"><asp:Label runat="server" ID="lblDiagnosisDescription"></asp:Label></td>
                    <td style="text-align: right; padding-right: 12px;"><asp:Label runat="server" ID="lblDiagnosisOnsetDate"></asp:Label></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</div>
<div id="divReasonForTreatment" runat="server">
    <span class="bold">Reason for Treatment: </span> <asp:Label runat="server" ID="lblReasonForTreatment"></asp:Label>
</div>
<div id="divMissedVisitDocumentation" runat="server">
    <div id="divCancelledReason" runat="server">
        <span class="bold">Patient did not receive therapy today for the following reason:</span> <asp:Label runat="server" ID="lblCancelledReason"></asp:Label>
    </div>
    <div id="divCancelledPlan" runat="server">
        <span class="bold">Plan:</span> <asp:Label runat="server" ID="lblCancelledPlan"></asp:Label>
    </div>
    <div id="divCancelledComment" runat="server">
        <span class="bold">Comments:</span> <asp:Label runat="server" ID="lblCancelledComment"></asp:Label>
    </div>
</div>
