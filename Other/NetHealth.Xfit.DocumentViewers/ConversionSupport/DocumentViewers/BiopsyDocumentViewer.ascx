<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_BiopsyDocumentViewer" Codebehind="BiopsyDocumentViewer.ascx.cs" %>
<table style="width: 100%;" class="vtAllTD">
    <tr>
        <td style="width: 246px;">
            Biopsy Performed for:
        </td>
        <td>
            <asp:Label ID="lblPerformedOnWound" runat="server" />
        </td>
    </tr>
    <tr id="trPerformedBy" runat="server">
        <td>
            Performed By:
        </td>
        <td>
            <asp:Label ID="lblPerformedBy" runat="server" />
        </td>
    </tr>        
    <tr id="trProcedureType" runat="server">
         <td>
            <asp:Label ID="lblProcedureType" runat="server" />
        </td>
        <td>
            <asp:Label ID="lblProcedureTypeValue" runat="server" />
        </td>
    </tr>
    <tr id="divTissuePunchUsed" runat="server" >
        <td>
            Tissue Punch:
        </td>
        <td>
            <asp:Label ID="lblTissuePunchUsed" runat="server" />
        </td>
    </tr>
    <tr id="divTissuePunchSize" runat="server" >
        <td class="subItem">
            Size (mm):
        </td>
        <td>
            <asp:Label ID="lblTissuePunchSize" runat="server" />
        </td>
    </tr>
    <tr id="divSentToPathology" runat="server" >
        <td>
            Specimen Sent To Pathology:
        </td>
        <td>
            <asp:Label ID="lblSentToPathology" runat="server" />
        </td>
    </tr>
    <tr id="divTimeOutTaken" runat="server" >
        <td>
            Time-Out Taken:
        </td>
        <td>
            <asp:Label ID="lblTimeOutTaken" runat="server" />
        </td>
    </tr>
    <tr id="divPainControl" runat="server" >
        <td>
            Pain Control:
        </td>
        <td>
            <asp:Label ID="lblPainControl" runat="server" />
        </td>
    </tr>           
    <tr id="divBiopsyInstrument" runat="server" >
        <td>
            Instrument:
        </td>
        <td>
            <asp:Label ID="lblInstrument" runat="server" />
        </td>
    </tr>
    <tr id="divBleeding" runat="server" >
        <td>
            Bleeding:
        </td>
        <td>
            <asp:Label ID="lblBleeding" runat="server" />
        </td>
    </tr>
    <tr id="divHemostasisAchieved" runat="server" >
        <td>
            Hemostasis Achieved:
        </td>
        <td>
            <asp:Label ID="lblHemostasisAchieved" runat="server" />
        </td>
    </tr>
    <tr id="divProcPain" runat="server" >
        <td>
            Procedural Pain:
        </td>
        <td>
            <asp:Label ID="lblProceduralPain" runat="server" />
        </td>
    </tr>
    <tr id="divPostProcPain" runat="server" >
        <td>
            Post Procedural Pain:
        </td>
        <td>
            <asp:Label ID="lblPostProceduralPain" runat="server" />
        </td>
    </tr>
    <tr id="divTreatmentResponse" runat="server" >
        <td>
            Response to Treatment:
        </td>
        <td>
            <asp:Label ID="lblTreatmentResponse" runat="server" />
        </td>
    </tr>
    <tr id="divTreatmentResponseReason" runat="server" >
        <td class="subItem vt">
            Comments:
        </td>
        <td>
            <asp:Label ID="lblNegativeTreatmentResponseReason" runat="server" />
        </td>
    </tr>
</table>